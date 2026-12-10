using Common;

using DataLayer.MetaData;
using DataLayer.Model;
using DataLayer.ResponseModel;

using log4net;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DataLayer.Services
{
    public class IPadDBServices
    {
        #region Contructor
        public IPadDBServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(IPadDBServices));
        //Int32 intSkip = 0;
        //Double totalpage = 0;
        //Double Reminder = 0;
        // static string strMainPath = HttpContext.Current.Server.MapPath("~/Content/UserFiles/");


        static string strMainPath = Convert.ToString(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault()) + @"\Content\UserFiles\"; /*changes for paths*/
        static string strMainPartialPath = Convert.ToString(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault()) + @"\Content\UserPartialSyncFiles\"; /*changes for paths*/
        static string strMainUserCustDocPath = Convert.ToString(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault()) + @"\Content\CustomerZip\"; /*changes for paths*/

        static string strSqlLitePath = Convert.ToString(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault()) + @"\Content\NewUserFiles\"; /*changes for paths*/

        //Int32 Slot = 100000;
        int PageSize = 30;
        //Convert.ToInt32(Configuration.Configuration.Instance.DefaultPagingLot());
        #endregion

        #region Get Last Sync Date from SQLite File
        public string GetConfigurationValue(string key, string sQLiteconnString)
        {
            using (SQLiteConnection conn = new SQLiteConnection(sQLiteconnString))
            {
                try
                {
                    conn.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(string.Format("select KEYValue from Configuration where KEYName = '{0}'", key), conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (reader[0] != null)
                                    return reader[0].ToString();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Info("Error while getting key" + key + " Error - " + ex.Message.ToString());
                    log.Error(ex);
                }
            }
            return null;
        }
        #endregion

        #region "Make DB File User Wise"
        public void MakeTrimmedDBFile(UserMaster objUserMaster, DateTime dtUpdate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                dbml.Configuration.AutoDetectChangesEnabled = false;
                string strTempSqliteFilePath = string.Concat(strMainPath, "temp", objUserMaster.UserID, ".sqlite");
                DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                DateTime dt2YearOlderDate = dtCurrentUTC.AddYears(-2);
                #region Copy DRLBlank.sqlite to user.sqlite file based on
                System.IO.File.Copy(strMainPath + "DRLBlank.sqlite", strTempSqliteFilePath, true);
                #endregion

                string sqliteconnString = @"data source=" + strTempSqliteFilePath;
                string sQLconnString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();

                #region UserActivityType
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS UserActivityType",
                    "CREATE TABLE UserActivityType (Id INTEGER PRIMARY KEY, Name TEXT,DisplayOrder INTEGER, IsActive INTEGER,CreatedDate TEXT,UpdatedDate TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.UserActivityTypes.ToList()
                       .Select(u => $@"INSERT INTO UserActivityType (Id , Name ,DisplayOrder , IsActive ,CreatedDate ,UpdatedDate ) 
                                VALUES ({u.Id}, '{u.Name}','{u.DisplayOrder}',{(u.IsActive ? 1 : 0)}
                                ,'{u.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}')")
                       );
                    log.Info(string.Format("UserId - {0}; UserActivityType Completed; Total Records - {1}", objUserMaster.UserID, dbml.UserActivityTypes.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " UserActivityType  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region CustomerActivityType
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS CustomerActivityType",
                    @"CREATE TABLE CustomerActivityType (Id INTEGER PRIMARY KEY, Name TEXT
                    ,DisplayOrder INTEGER, IsActive INTEGER,CreatedDate TEXT,UpdatedDate TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.CustomerActivityTypes.ToList()
                       .Select(u => $@"INSERT INTO CustomerActivityType (Id , Name ,DisplayOrder , IsActive ,CreatedDate ,UpdatedDate ) 
                                VALUES ({u.Id}, '{u.Name}','{u.DisplayOrder}',{(u.IsActive ? 1 : 0)}
                                ,'{u.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}')")
                       );
                    log.Info(string.Format("UserId - {0}; CustomerActivityType Completed; Total Records - {1}", objUserMaster.UserID, dbml.CustomerActivityTypes.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " CustomerActivityType  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region CustomerDocumentType
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS CustomerDocumentType",
                    @"CREATE TABLE CustomerDocumentType (Id INTEGER PRIMARY KEY, Name TEXT
                    ,DisplayOrder INTEGER, IsActive INTEGER,CreatedDate TEXT,UpdatedDate TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.CustomerDocumentTypes.ToList()
                       .Select(u => $@"INSERT INTO CustomerDocumentType (Id , Name ,DisplayOrder , IsActive ,CreatedDate ,UpdatedDate ) 
                                VALUES ({u.Id}, '{u.Name}','{u.DisplayOrder}',{(u.IsActive ? 1 : 0)}
                                ,'{u.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}')")
                       );
                    log.Info(string.Format("UserId - {0}; CustomerDocumentType Completed; Total Records - {1}", objUserMaster.UserID, dbml.CustomerDocumentTypes.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " CustomerDocumentType  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region AVP Master
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS AVPMaster",
                    @"CREATE TABLE AVPMaster (AVPID INTEGER PRIMARY KEY, AVPName TEXT,UpdateDate TEXT,IsActive INTEGER, IsDeleted INTEGER)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.AVPMasters.ToList()
                       .Select(u => $@"INSERT INTO AVPMaster (AVPID , AVPName ,UpdateDate, IsActive, IsDeleted) 
                                VALUES ({u.AVPID}, '{u.AVPName}','{u.UpdateDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}', {(u.IsActive ? 1 : 0)}, {(u.IsDeleted ? 1 : 0)})
                                ")
                       );
                    log.Info(string.Format("UserId - {0}; AVP Master Completed; Total Records - {1}", objUserMaster.UserID, dbml.AVPMasters.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " AVP Master  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region BD Master
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS BDMaster",
                    @"CREATE TABLE BDMaster (BDID INTEGER PRIMARY KEY, BDName TEXT
                    ,UpdateDate TEXT,Approver INTEGER,IsActive INTEGER, IsDeleted INTEGER)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.BDMasters.ToList()
                       .Select(u => $@"INSERT INTO BDMaster (BDID , BDName ,UpdateDate,Approver, IsActive,IsDeleted) 
                                VALUES ({u.BDID}, '{u.BDName}'
                                ,'{u.UpdateDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}',{(u.Approver ? 1 : 0)}, {(u.IsActive ? 1 : 0)}, {(u.IsDeleted ? 1 : 0)})
                                ")
                       );
                    log.Info(string.Format("UserId - {0}; BDMaster Completed; Total Records - {1}", objUserMaster.UserID, dbml.BDMasters.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " BDMaster  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region Map Classification
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS MapClassification",
                    @"CREATE TABLE MapClassification (Id INTEGER PRIMARY KEY, AccountClassificationId INTEGER
                    ,IsActive INTEGER,DisplayOrder INTEGER,UpdatedDate TEXT,MapPinImageName TEXT,HexColorCode TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.MapClassifications.ToList()
                       .Select(u => $@"INSERT INTO MapClassification (Id, AccountClassificationId, IsActive, DisplayOrder, UpdatedDate, MapPinImageName, HexColorCode) 
                                VALUES ({u.Id}, {u.AccountClassificationId}
                                ,{(u.IsActive ? 1 : 0)}, {u.DisplayOrder}
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{Library.CheckEscape(u.MapPinImageName)}'
                                ,'{Library.CheckEscape(u.HexColorCode)}')
                                ")
                       );
                    log.Info(string.Format("UserId - {0}; MapClassification Completed; Total Records - {1}", objUserMaster.UserID, dbml.MapClassifications.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " MapClassification  - " + ex);
                    log.Error(ex);
                }
                #endregion


                using (SQLiteConnection connSQLite = new SQLiteConnection(sqliteconnString))
                {
                    ResponseModel.Services.LoginServicePaging objLoginServicePaging = new ResponseModel.Services.LoginServicePaging();
                    int itemCount = 0;

                    #region "Get Categories"                   
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT CategoryID,CategoryName,ParentCategoryID,CategoryStatus,ImageFilePath, PromoID,LangID,Priority,UpdatedDate,ERPCategoryId FROM CategoryMaster WITH (NOLOCK) where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);
                                connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into CategoryMaster(CategoryID, CategoryName, ParentCategoryID, CategoryStatus, ImageFileName, PromoID, LangID, Priority, UpdateDate, ErpcategoryID, LocalFilePath) values ("
                                            + string.Format("{0},'{1}',{2},{3},'{4}',{5},{6},{7},'{8}',{9},'{10}')", reader.GetInt64(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt64(2), reader.GetInt32(3), Library.CheckEscape(reader.GetString(4)), reader.GetInt32(5), reader.GetInt32(6)
                                                                        , reader.GetInt32(7), reader.GetDateTime(8).ToString(Common.StatusErrorResponses.ResponseDateFormat), reader.GetInt32(9), Library.CheckEscape(reader.GetString(4)));
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }

                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Category Error - " + ex.Message.ToString());
                                log.Error(ex.Message);
                            }
                        }

                    }

                    #endregion
                    log.Info(string.Format("UserId - {0}; Category Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Brands"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT BrandIStyleID,ParentID,Status,UpdatedDate,ISNULL(ImageFilePath,'') AS ImageFilePath,BrandStyleName,LangID,Priority,PromoID,Description,IsDeleted,IsPopOrder,SortOrder FROM BrandStyleMaster with(nolock) where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and IsBrand=1 order by BrandIStyleID", connSQL);
                                connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string ImageFilePath = "";
                                        if (reader.GetString(4) != null)
                                        {
                                            ImageFilePath = Convert.ToString(!string.IsNullOrEmpty(reader.GetString(4)) ? reader.GetString(4) : "");
                                        }

                                        string Description = "";
                                        if (!reader.IsDBNull(9))
                                        {
                                            Description = reader.GetString(9);
                                        }

                                        bool isDeleted = false;
                                        if (!reader.IsDBNull(10))
                                        {
                                            isDeleted = reader.GetBoolean(10);
                                        }

                                        bool IsPopOrder = false;
                                        if (!reader.IsDBNull(11))
                                        {
                                            IsPopOrder = reader.GetBoolean(11);
                                        }

                                        int SortOrder = 0;
                                        if (!reader.IsDBNull(12))
                                        {
                                            SortOrder = reader.GetInt32(12);
                                        }

                                        string BrandStyleName = Convert.ToString(reader.GetString(5));

                                        insert.CommandText = "INSERT OR REPLACE into [BrandData]([BrandId],[CatId],[Status],[UpdateDate],[ImageFileName],[BrandName],[LanguageId],[Priority],[PromoId],[LocalFilePath],[Description],[IsDeleted],[IsPopOrder],[SortOrder]) values ("
                                            + string.Format("{0},{1},{2},'{3}','{4}','{5}',{6},{7},{8},'{9}','{10}',{11},{12},{13})", reader.GetInt64(0), reader.GetInt64(1), reader.GetInt32(2), reader.GetDateTime(3), Library.CheckEscape(ImageFilePath), Library.CheckEscape(BrandStyleName), reader.GetInt32(6)
                                                                        , reader.GetInt32(7), reader.GetInt32(8), Library.CheckEscape(ImageFilePath), Library.CheckEscape(Description), isDeleted ? 1 : 0, IsPopOrder ? 1 : 0, SortOrder);
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }

                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Brand Error - " + ex.Message.ToString());
                                log.Error(ex.Message);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Brand Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Styles"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT StyleID,StyleName,ParentID,Status,PromoID,LangID,Priority,UpdatedDate FROM StyleMaster WITH (NOLOCK) where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' order by StyleID", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string StyleName = Convert.ToString(reader.GetString(1));

                                        insert.CommandText = "INSERT OR REPLACE into StyleData(styleid, catid, status, UpdateDate, stylename, priority, languageid, promoid) values ("
                                            + string.Format("{0},{1},{2},'{3}','{4}',{5},{6},{7})", reader.GetInt64(0), reader.GetInt64(2),
                                            reader.GetInt32(3), reader.GetDateTime(7), Library.CheckEscape(StyleName), reader.GetInt32(6), reader.GetInt32(5)
                                            , reader.GetInt32(4));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();

                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Style Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Style Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "User Roles"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT RoleID, RoleName, UpdatedDate FROM RoleMaster WITH (NOLOCK) where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string RoleName = Convert.ToString(reader.GetString(1));

                                        insert.CommandText = "INSERT OR REPLACE into RoleMaster(RoleID, RoleName, UpdateDate) values("
                                            + string.Format("{0},'{1}','{2}')", reader.GetInt32(0), Library.CheckEscape(RoleName), reader.GetDateTime(2));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Role Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Role Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Users For Login"
                    List<UserMasterEntity> lstUsers = objLoginServicePaging.GetLoginUsers(objUserMaster, dtUpdate, dtCurrentUTC, true);
                    itemCount = 0;
                    if (lstUsers != null && lstUsers.Count > 0)
                    {
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                foreach (UserMasterEntity obj in lstUsers)
                                {
                                    insert.CommandText = string.Format("INSERT OR REPLACE into UserMaster(userid, Firstname, LastName, EmailID, ContactNo, Location, UserName, PIN," +
                                        "RoleID, TerritoryID, SellerRepresentativeTobaccoPermitNo, ManagerID, ImportedFrom," +
                                        "CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ZoneId, RegionId, IsExported, DefTerritoryId,BDID,AVPID,IsInActive,IsDeleted)"
                                                        + " values ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}',{8},'{9}','{10}',{11},'{12}','{13}','{14}','{15}','{16}',{17},{18},1,{19},{20},{21},{22},{23})",
                                                     obj.UserID, Library.CheckEscape(obj.FirstName), Library.CheckEscape(obj.LastName), Library.CheckEscape(obj.EmailID), Library.CheckEscape(obj.ContactNo), Library.CheckEscape(obj.Location), Library.CheckEscape(obj.UserName), Library.CheckEscape(obj.PIN),
                                                     obj.RoleID, Library.CheckEscape(obj.TerritoryID),
                                                     Library.CheckEscape(obj.SellerRepresentativeTobaccoPermitNo), obj.ManagerID, obj.ImportedFrom,
                                                     obj.CreateDate, obj.CreatedBy, obj.UpdateDate, obj.UpdatedBy,
                                                     obj.ZoneID, obj.RegionID, obj.DefTerritoryId, obj.BDID, obj.AVPID,
                                                     obj.IsInActive,obj.IsDeleted);

                                    insert.ExecuteNonQuery();
                                    itemCount++;
                                }
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Users Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; lstUsers Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get UserTaxStatement"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT DeviceUserTaxStatementID,UserID,Title,[Description],IsDeleted,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy FROM UserTaxStatement WITH (NOLOCK) where UserID=" + objUserMaster.UserID + " and UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string Title = Convert.ToString(reader.GetString(2));
                                        string Description = Convert.ToString(reader.GetString(3));

                                        insert.CommandText = "INSERT OR REPLACE into UserTaxStatement(DeviceUserTaxStatementID, UserID, Title, Description, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy) values("
                                            + string.Format("'{0}',{1},'{2}','{3}',{4},{5},'{6}','{7}','{8}','{9}')", reader.GetString(0), reader.GetInt64(1), Library.CheckEscape(Title), Library.CheckEscape(Description), 1, reader.GetBoolean(4) ? 1 : 0, reader.GetDateTime(5), reader.GetInt64(6), reader.GetDateTime(7), reader.GetInt64(8));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " lstUserTaxStatement Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; lstUserTaxStatement Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Products"
                    try
                    {
                        List<ProductMasterEntity> lstProducts = objLoginServicePaging.GetProducts(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        itemCount = 0;
                        if (lstProducts != null && lstProducts.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (ProductMasterEntity obj in lstProducts)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into ProductMaster(ProductID, ProductName, Description, Price, ImportedFrom, DistributionRecordedDate, CreatedDate," +
                                            "UpdatedDate, Status, LangID, Quantity,isDistributed, isTobbaco, ProductType, CatId, BrandId, StyleId, UOM, IsDeleted,SRCHoneySellable,SRCHoneyReturnable,SRCCanIOrder" +
                                            ",CustomerID)"
                                                            + " values ({0},'{1}','{2}',{3},'{4}','{5}','{6}','{7}',{8},{9},1,0,{10},{11},{12},{13},{14},'{15}',{16},{17},{18},{19},'{20}')",
                                                         obj.ProductID, Library.CheckEscape(obj.ProductName), Library.CheckEscape(obj.Description), obj.Price, obj.ImportedFrom,
                                                         obj.DistributionDateTime, obj.CreatedDateTime, obj.UpdateDate,
                                                         obj.status, obj.LangID, ((obj.IsTobbacoProduct != null && obj.IsTobbacoProduct.Value) ? 1 : 0), (obj.IsPromotional ? 1 : 0), obj.CatID,
                                                         obj.BrandID, obj.StyleID, Library.CheckEscape(obj.UOM), obj.IsDeleted, ((obj.SRCHoneySellable == false) ? 0 : 1),
                                                         ((obj.SRCHoneyReturnable == false) ? 0 : 1), ((obj.SRCCanIOrder == false) ? 0 : 1), obj.CustomerID
                                                         );

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Products Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Products Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Products Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Product Document"
                    try
                    {
                        List<ProductDocumentConcateEntity> lstProductDocuments = objLoginServicePaging.GetProductAddionalDocumentLogin(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        itemCount = 0;
                        if (lstProductDocuments != null && lstProductDocuments.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (ProductDocumentConcateEntity obj in lstProductDocuments)
                                    {
                                        using (SQLiteCommand delCommand = new SQLiteCommand(connSQLite))
                                        {
                                            delCommand.CommandText = string.Format("DELETE FROM ProductAdditionalDocument WHERE ProductID = {0}", obj.ProductID);
                                            delCommand.ExecuteNonQuery();
                                        }

                                        insert.CommandText = string.Format("INSERT OR REPLACE into ProductAdditionalDocument(ProductAdditionalDocumentID, ProductID, DocumentFileName, ImportedFrom, DocumentType," +
                                                     "LangID, Priority, UpdatedDate, LocalFilePath, Status)"
                                                            + " values ('{0}',{1},'{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')",
                                                         obj.ProductAdditionalDocumentID, obj.ProductID, Library.CheckEscape(obj.DocumentFileName), obj.ImportedFrom,
                                                         Library.CheckEscape(obj.DocumentType), obj.LangID, obj.Priority, obj.UpdatedDate,
                                                          Library.CheckEscape(obj.DocumentFileName), obj.Status);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Products Documents Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Products Documents Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Products Documents Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "States"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT StateID,StateCode,TaxStatement,UpdateDate FROM StateMaster WITH (NOLOCK) where  UpdateDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string StateName = !Convert.IsDBNull(reader[1]) ? Convert.ToString(reader.GetString(1)) : "";
                                        string TaxStatement = !Convert.IsDBNull(reader[2]) ? Convert.ToString(reader.GetString(2)) : "";

                                        insert.CommandText = "INSERT OR REPLACE into StateMaster(StateName, StateID, CustomStatement, UpdateDate) values ("
                                            + string.Format("'{0}',{1},'{2}','{3}')", Library.CheckEscape(StateName), reader.GetInt32(0), TaxStatement, reader.GetDateTime(3));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " States Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; States Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "City Master"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT CityID,CityName,StateID,UpdateDate FROM CityMaster WITH (NOLOCK) where UpdateDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into CityMaster(CityID, CityName, StateId, UpdateDate) values ("
                                            + string.Format("{0},'{1}',{2},'{3}')", reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2), reader.GetDateTime(3));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " City Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; City Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Zones"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT ZoneID,ZoneName,UpdateDate,AVPID FROM ZoneMaster WITH (NOLOCK) where [IsActive] = 1 AND [IsDeleted] = 0 AND UpdateDate > '"
                                    + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    int? avpId;
                                    while (reader.Read())
                                    {
                                        // Handle NULL for AVPID when reading
                                        avpId = reader.IsDBNull(reader.GetOrdinal("AVPID"))
                                                     ? (int?)null
                                                     : reader.GetInt32(reader.GetOrdinal("AVPID"));

                                        insert.CommandText = $@"INSERT OR REPLACE into ZoneMaster(ZoneID, ZoneName, UpdateDate,{(avpId.HasValue ? "AVPID," : "")} IsActive,IsDeleted) 
                                        values ({reader.GetInt32(0)},'{Library.CheckEscape(reader.GetString(1))}','{reader.GetDateTime(2)}'
                                        ,{(avpId.HasValue ? $"{avpId}," : "")} 1,0)";

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Zone Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Zone Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Regions"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT RegionID,Regioname,ZoneID,UpdateDate FROM RegionMaster WITH (NOLOCK) WHERE [IsActive] = 1 AND [IsDeleted] = 0 AND UpdateDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into RegionMaster(RegionID, Regioname, ZoneID, UpdateDate) values("
                                            + string.Format("{0},'{1}',{2},'{3}')", reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2), reader.GetDateTime(3));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Regions Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Regions Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Territory Master"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT TerritoryID, TerritoryName, RegionID,BDID, UpdateDate FROM TerritoryMaster WITH (NOLOCK) WHERE [IsActive] = 1 AND [IsDeleted] = 0"
                                    , connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    int? bdId;
                                    while (reader.Read())
                                    {
                                        string territoryNumber = Library.CheckEscape(reader.GetString(1).ToString());

                                        if (!String.IsNullOrEmpty(territoryNumber))
                                        {
                                            if (territoryNumber.Contains("Territory"))
                                            {
                                                territoryNumber = territoryNumber.Remove(0, 9);
                                                territoryNumber = territoryNumber.Trim();

                                            }
                                        }
                                        // Handle NULL for AVPID when reading
                                        bdId = reader.IsDBNull(reader.GetOrdinal("BDID"))
                                                     ? (int?)null
                                                     : reader.GetInt32(reader.GetOrdinal("BDID"));

                                        insert.CommandText = $@"INSERT OR REPLACE into TerritoryMaster(TerritoryID, TerritoryName, RegionID,{(bdId.HasValue ? "BDID," : "")} UpdateDate, IsActive, IsDeleted, TerritoryNumber) 
                                    values( {reader.GetInt32(0)},'{Library.CheckEscape(reader.GetString(1))}',{reader.GetInt32(2)},{(bdId.HasValue ? $"{bdId}," : "")} '{reader.GetDateTime(4)}',1,0,'{territoryNumber}')";


                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Territory Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Territory Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customers"
                    List<CustomerMasterEntity> lstCustomer = null;
                    try
                    {
                        itemCount = 0;
                        lstCustomer = objLoginServicePaging.GetCustomers(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstCustomer != null && lstCustomer.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerMasterEntity objCustomer in lstCustomer)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into CustomerMaster(CustomerID, CustomerName, AccountType, DistributorID," +
                                       " AccountResponsibility, Fax, Phone, EmailID, Team, TerritoryID," +
                                       " Broker, AssociaatedInternalSalesGuy, AccountClassification," +
                                       " Buyer, StoreCount, SupplyChainID, ManagerName, GeneralComments, ImportedFrom, DeviceCustomerID," +
                                       " IsExported, PhysicalAddress, PhysicalAddressCityID, PhysicalAddressStateID," +
                                       " PhysicalAddressZipCode, MailingAddress, MailingAddressCityID, MailingAddressStateID, MailingAddressZipID, ShippingAddress," +
                                       " ShippingAddressCityID, ShippingAddressStateID, ShippingAddressZipCode, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, RegionId, ZoneId, CreatePermanent," +
                                       " CustomerNumber, CopiedFields, Rank, isDeleted, Latitude, Longitude, YTD_CurrentYear, YTD_LastYear, YTD_CasesCurrentYear, YTD_CasesLastYear," +
                                       " PercentVarianceYTD, PercentVarianceMTD, AssignUserId, StateTobaccoLicense, RetailerLicense, RetailerSalesTaxCertificate, TaxStatement," +
                                       " ContactName,ContactRole,ContactEmail,ContactPhone,LastCallActivityDate,Cslyr,Target,Csytd,CSNeeded,Qualified,EarnedPoints," +
                                       " BonusPoints,NetPoints,NeededPoint,BuyType,TradeType,KeyAccountManagerName,VripOrTravel,VripYear,TravelYear," +
                                       " IsParent,Parent,Awards,Next,City,State,Rebate,PayerName,ParentName,ActivityComment,IsAssociatedCustomer,ActivityCreator,OrderDeliveryWeekDays)"
                                       + " values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                       + "'{10}','{11}','{12}','{13}','{14}',{15},'{16}','{17}','{18}','{19}',"
                                       + "{20},'{21}','{22}',{23},'{24}','{25}','{26}',{27},'{28}','{29}',"
                                       + "'{30}',{31},'{32}','{33}','{34}','{35}','{36}',{37},{38},{39},"
                                       + "'{40}',{41},'{42}',{43},'{44}','{45}','{46}','{47}','{48}','{49}',"
                                       + "'{50}','{51}','{52}','{53}','{54}','{55}','{56}',"
                                       + "'{57}','{58}','{59}','{60}', '{61}', {62}, {63}, {64},{65},'{66}',{67},{68},{69},"
                                       + "{70},'{71}','{72}','{73}','{74}','{75}','{76}','{77}','{78}',"
                                       + "'{79}','{80}','{81}','{82}','{83}','{84}','{85}','{86}','{87}','{88}','{89}')",
                                       objCustomer.CustomerID, Library.CheckEscape(objCustomer.CustomerName), objCustomer.AccountType, Library.CheckEscape(objCustomer.DistributorID), Library.CheckEscape(objCustomer.AccountResponsibility), objCustomer.Fax, Library.CheckEscape(objCustomer.Phone), Library.CheckEscape(objCustomer.EmailID), objCustomer.Team, objCustomer.TerritoryID,
                                       Library.CheckEscape(objCustomer.Broker), objCustomer.AssociatedInternalSalesGuy, objCustomer.AccountClassification, Library.CheckEscape(objCustomer.Buyer), objCustomer.StoreCount, objCustomer.SupplyChainID, Library.CheckEscape(objCustomer.ManagerName), Library.CheckEscape(objCustomer.NoteDescription), objCustomer.ImportedFrom, Library.CheckEscape(objCustomer.DeviceCustomerID),
                                       1, Library.CheckEscape(objCustomer.PhysicalAddress), Library.CheckEscape(objCustomer.PhysicalAddressCityID), objCustomer.PhysicalAddressStateID, Library.CheckEscape(objCustomer.PhysicalAddressZipCode), Library.CheckEscape(objCustomer.MailingAddress), Library.CheckEscape(objCustomer.MailingAddressCityID), objCustomer.MailingAddressStateID, Library.CheckEscape(objCustomer.MailingAddressZipCode), Library.CheckEscape(objCustomer.ShippingAddress),
                                       Library.CheckEscape(objCustomer.ShippingAddressCityID), objCustomer.ShippingAddressStateID, Library.CheckEscape(objCustomer.ShippingAddressZipCode), objCustomer.CreateDate, objCustomer.CreatedBy, objCustomer.Updatedate, objCustomer.UpdatedBy, objCustomer.RegionID, objCustomer.ZoneID,
                                       (objCustomer.IsCreatePermanent == null ? 0 : (objCustomer.IsCreatePermanent == true ? 1 : 0)), objCustomer.CustomerNumber, 0, objCustomer.ranking, (objCustomer.deleted == null ? 0 : (objCustomer.deleted == true ? 1 : 0)), objCustomer.Latitude, objCustomer.Longitude, objCustomer.YTDCurrentYear, objCustomer.YTDCasesLastYear, objCustomer.YTDCasesCurrentYear, objCustomer.YTDCasesLastYear,
                                       objCustomer.VarianceYTD, objCustomer.VarianceMTD, objCustomer.AssignUserId, Library.CheckEscape(objCustomer.StateTobaccoLicense), Library.CheckEscape(objCustomer.RetailerLicense), Library.CheckEscape(objCustomer.RetailerSalesTaxCertificate), Library.CheckEscape(objCustomer.TaxStatement),
                                       Library.CheckEscape(objCustomer.ContactName), Library.CheckEscape(objCustomer.ContactRole), Library.CheckEscape(objCustomer.ContactEmail), Library.CheckEscape(objCustomer.ContactPhone), objCustomer.LastCallActivityDate,
                                        objCustomer.Cslyr ?? 0, objCustomer.Target ?? 0, objCustomer.Csytd ?? 0, objCustomer.CSNeeded ?? 0, string.IsNullOrEmpty(objCustomer.Qualified) ? "" : objCustomer.Qualified, objCustomer.EarnedPoints ?? 0, objCustomer.BonusPoints ?? 0,
                                        objCustomer.NetPoints ?? 0, objCustomer.NeededPoint ?? 0, string.IsNullOrEmpty(objCustomer.BuyType) ? "" : objCustomer.BuyType, string.IsNullOrEmpty(objCustomer.TradeType) ? "" : objCustomer.TradeType, string.IsNullOrEmpty(objCustomer.KeyAccountManagerName) ? "" : objCustomer.KeyAccountManagerName,
                                        (objCustomer.VripOrTravel == null ? 0 : (objCustomer.VripOrTravel == true ? 1 : 0)), string.IsNullOrEmpty(objCustomer.VripYear) ? "" : objCustomer.VripYear, string.IsNullOrEmpty(objCustomer.TravelYear) ? "" : objCustomer.TravelYear,
                                        (objCustomer.IsParent == true ? 1 : 0), objCustomer.Parent, string.IsNullOrEmpty(objCustomer.Awards) ? "" : objCustomer.Awards, string.IsNullOrEmpty(objCustomer.Next) ? "" : objCustomer.Next, string.IsNullOrEmpty(objCustomer.City) ? "" : objCustomer.City,
                                        string.IsNullOrEmpty(objCustomer.State) ? "" : objCustomer.State, objCustomer.Rebate ?? 0,
                                        Library.CheckEscape(objCustomer.PayerName), Library.CheckEscape(objCustomer.ParentName),
                                        Library.CheckEscape(objCustomer.ActivityComment), (objCustomer.IsAssociatedCustomer ? 1 : 0),
                                        Library.CheckEscape(objCustomer.ActivityCreator), Library.CheckEscape(objCustomer.OrderDeliveryWeekDays)
                                        );  //Added Isparent & parent fields data in sqlite file
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    log.Info(string.Format("Command text error : " + insert.CommandText));
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Customers Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }

                        }
                        else
                        {
                            log.Info("UserID - " + objUserMaster.UserID + " Customer not found for this user");
                        }

                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Customers Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; CustomerMaster Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customer Additional Document"
                    try
                    {
                        List<CustomerDocumentEntity> CustomerDocs = objLoginServicePaging.GetCustomerDocsLogin(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        itemCount = 0;
                        if (CustomerDocs != null && CustomerDocs.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerDocumentEntity objCustomerDocument in CustomerDocs)
                                    {
                                        using (SQLiteCommand delCommand = new SQLiteCommand(connSQLite))
                                        {
                                            delCommand.CommandText = string.Format("DELETE FROM CustomerDocument WHERE CustomerDocumentID = {0}", objCustomerDocument.CustomerDocumentID);
                                            delCommand.ExecuteNonQuery();
                                        }

                                        insert.CommandText = string.Format("INSERT OR REPLACE INTO CustomerDocument(CustomerDocumentID, CustomerID, OriginalFileName, CustomerDocumentName, ImportedFrom," +
                                                   " IsExported, CreateDateTime, UpdateDateTime, CustomerDocDesc, CustomerDocType, DeviceDocID, IsDelete,IsPublishedToChild)" // added ne field IsPublishedToChild
                                                   + "values ({0},{1},'{2}','{3}',0,1,'{4}','{5}','{6}','{7}','{8}',{9},'{10}')",
                                                   objCustomerDocument.CustomerDocumentID, objCustomerDocument.CustomerID, objCustomerDocument.OriginalFileName,
                                                   objCustomerDocument.CustomerDocumentName, objCustomerDocument.ResponseCreateDateTime, objCustomerDocument.ResponseUpdateDateTime, Library.CheckEscape(objCustomerDocument.Description), objCustomerDocument.DocumentType,
                                                   objCustomerDocument.DeviceDocumentID, objCustomerDocument.IsDelete, objCustomerDocument.IsPublishedToChild);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Customer Documents Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Customer Documents Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; CustomerDocument Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Contacts"
                    try
                    {
                        itemCount = 0;
                        List<ContactMasterEntity> lstContact = objLoginServicePaging.GetContacts(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstContact != null && lstContact.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (ContactMasterEntity objContact in lstContact)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into ContactMaster(ContactID, DeviceContactID,"
                                        + "DeviceCustomerID, ImportedFrom, IsExported, IsDeleted,"
                                        + "CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ContactName, "
                                        + "ContactRole, ContactEmail,ContactPhone,ContactFax,RankID,PositionID,FirstName,LastName,ContactCellPhone,ContactNote)"
                                        + " values ({0}, '{1}', '{2}', '{3}', {4}, {5}, '{6}', '{7}', '{8}', '{9}', '{10}', '{11}',"
                                        + " '{12}', '{13}', '{14}', {15}, {16}, '{17}', '{18}', '{19}', '{20}')",
                                        objContact.ContactID, Library.CheckEscape(objContact.DeviceContactID),
                                        string.IsNullOrEmpty(objContact.DeviceCustomerID) ? objContact.CustomerID.ToString() : objContact.DeviceCustomerID, objContact.ImportedFrom, 1,
                                        (objContact.IsDeleted == true ? 1 : 0),
                                        objContact.CreateDate, objContact.CreatedBy, objContact.Updatedate,
                                        objContact.UpdatedBy, Library.CheckEscape(objContact.ContactName), Library.CheckEscape(objContact.ContactRole),
                                        Library.CheckEscape(objContact.ContactEmail), Library.CheckEscape(objContact.ContactPhone), Library.CheckEscape(objContact.ContactFax), objContact.RankID, objContact.PositionID,
                                        Library.CheckEscape(objContact.FirstName), Library.CheckEscape(objContact.LastName),
                                        Library.CheckEscape(objContact.ContactCellPhone), Library.CheckEscape(objContact.ContactNote));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Contacts Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Contacts Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; ContactMaster Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customer Distributors"
                    try
                    {
                        itemCount = 0;
                        List<CustomerDistributorEntity> lstCustomerDistributor = objLoginServicePaging.GetCustomerDistributor(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstCustomerDistributor != null && lstCustomerDistributor.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerDistributorEntity objCustomerDistributor in lstCustomerDistributor)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into CustomerDistributor(CustomerDistributorID,DistributorID, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy,DeviceCustomerID,DistributorPriority)"
                                        + "values ({0},{1},1,{2},'{3}',{4},'{5}',{6},'{7}',{8})",
                                        objCustomerDistributor.CustomerDistributorID, objCustomerDistributor.DistributorID, (objCustomerDistributor.IsDeleted == null ? 0 : (objCustomerDistributor.IsDeleted == true ? 1 : 0))
                                        , objCustomerDistributor.CreatedDate, objCustomerDistributor.CreatedBy, string.IsNullOrEmpty(objCustomerDistributor.UpdatedDate) ? "" : objCustomerDistributor.UpdatedDate
                                        , objCustomerDistributor.UpdatedBy, string.IsNullOrEmpty(objCustomerDistributor.DeviceCustomerID) ? "" : objCustomerDistributor.DeviceCustomerID, objCustomerDistributor.DistributorPriority);//added DistributorPriority column 
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " CustomerDistributors Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " CustomerDistributors Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; CustomerDistributor Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Orders"
                    try
                    {
                        itemCount = 0;
                        List<OrderMasterEntity> lstOrderMasters = objLoginServicePaging.GetOrders(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstOrderMasters != null && lstOrderMasters.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (OrderMasterEntity objOrder in lstOrderMasters)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into OrderMaster(OrderID, CustomerID, CustomerDistributorID, DeviceOrderID, DeviceCustomerID, SalesType, ImportedFrom, IsExported, OrderAddress, OrderCityId," +
                                        " OrderZipCode, RetailerLicense, RetailerSalesTaxCertificate, RepublicSalesRepository, CustomStatement, CustomerShippingCityID, CustomerShippingZipCode, PrebookShipDate, CustomerSignatureFileName, CustomerComment," +
                                        " EmailRecipients, IsOrderEmailSent, IsOrderConfirmed, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ZoneId, RegionId, TerritoryId," +
                                        " OrderMasterSellerRepTobacco, OrderMasterSellerName, CustomerName, DeviceDistId, StateTobaccoLicence, GrandTotal, CustomerShippingStateID, OrderDate, InvoiceNumber, CustomerParentID," +
                                        " OrderStateID, OpenOrderStatus, PrintName, PurchaseOrderNumber, IsVoided, [IsDownload],TransactionId,TransactionStatus,TenderID,AuthResultCode,ReceiptNumber," +
                                        "CreatedAt,CardBrand,CCLastFourDigit, ShippingCompany, TrackingNumber, TrackingURL,RetailDistributorNumber)"
                                        + "values ({0},{1},{2},'{3}','{4}','{5}',{6},{7},'{8}','{9}',"
                                        + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}',"
                                        + "'{20}',{21},{22},'{23}','{24}','{25}','{26}',{27},{28},{29},"
                                        + "'{30}','{31}','{32}','{33}','{34}','{35}',{36},'{37}','{38}',{39},"
                                        + "{40},{41},'{42}','{43}',{44},{45},'{46}','{47}','{48}','{49}','{50}','{51}','{52}','{53}', '{54}','{55}','{56}','{57}')",
                                        objOrder.OrderID, objOrder.CustomerID, objOrder.CustomerDistributorID, objOrder.DeviceOrderID, objOrder.DeviceCustomerID, objOrder.SalesType, 0, 1, Library.CheckEscape(objOrder.OrderAddress), Library.CheckEscape(objOrder.OrderCityID),
                                        Library.CheckEscape(objOrder.OrderZipCode), Library.CheckEscape(objOrder.RetailerLicense), Library.CheckEscape(objOrder.RetailerSalesTaxCertificate), Library.CheckEscape(objOrder.RepublicSalesRepository), Library.CheckEscape(objOrder.CustomStatement), Library.CheckEscape(objOrder.CustomerShippingCityID), Library.CheckEscape(objOrder.CustomerShippingZipCode), objOrder.PrebookShipDate, Library.CheckEscape(objOrder.CustomerSignatureFileName), Library.CheckEscape(objOrder.CustomerComment),
                                        objOrder.EmailRecipients, (objOrder.IsOrderEmailSent == true ? 1 : 0), (objOrder.IsOrderConfirmed == true ? 1 : 0), objOrder.CreateDate, objOrder.CreatedBy, objOrder.UpdateDate, objOrder.UpdatedBy, objOrder.ZoneID, objOrder.RegionID, objOrder.TerritoryID,
                                        Library.CheckEscape(objOrder.SellerRepTobaccoPermitNo), Library.CheckEscape(objOrder.SellerName), Library.CheckEscape(objOrder.CustomerName), Library.CheckEscape(objOrder.DeviceDistributorID), Library.CheckEscape(objOrder.StateTobaccoLicense), objOrder.GrandTotal, (objOrder.CustomerShippingStateID == null ? 0 : objOrder.CustomerShippingStateID), objOrder.OrderDate, Library.CheckEscape(objOrder.InvoiceNumber), objOrder.CustomerParentID,
                                        (objOrder.OrderStateID == null ? 0 : objOrder.OrderStateID), (objOrder.OpenOrderstatus == null ? 0 : (objOrder.OpenOrderstatus == true ? 1 : 0)), Library.CheckEscape(objOrder.PrintName), Library.CheckEscape(objOrder.PurchaseOrderNumber), objOrder.IsVoided, 0, Library.CheckEscape(objOrder.TransactionId), Library.CheckEscape(objOrder.TransactionStatus), Library.CheckEscape(objOrder.TenderID), Library.CheckEscape(objOrder.AuthResultCode), Library.CheckEscape(objOrder.ReceiptNumber), objOrder.CreatedAt, Library.CheckEscape(objOrder.CardBrand), Library.CheckEscape(objOrder.CCLastFourDigit), Library.CheckEscape(objOrder.ShippingCompany), Library.CheckEscape(objOrder.TrackingNumber), Library.CheckEscape(objOrder.TrackingURL), Library.CheckEscape(objOrder.RetailDistributorNumber));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Orders Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Orders Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Orders Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Order Details"
                    try
                    {
                        itemCount = 0;
                        List<OrderDetailsEntity> lstOrderDetails = objLoginServicePaging.GetOrdersDetails(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstOrderDetails != null && lstOrderDetails.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (OrderDetailsEntity objOrderDetails in lstOrderDetails)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into OrderDetail(OrderDetailId, OrderId, CategoryId, CategoryName, BrandId, BrandName, StyleId, StyleName,"
                                        + "ProductId, ProductName, isTobbaco, ProductDescription, Quantity, Price, CreatedDate, UpdatedDate, Unit,"
                                        + "Total, DeviceOrderID, CreditRequest)"
                                        + "values ({0},{1},{2},NULL,{3},NULL,{4},NULL,{5},NULL,"
                                        + "NULL,NULL,{6},{7},'{8}','{9}','{10}',0,'{11}','{12}')",
                                         objOrderDetails.OrderDetailID, objOrderDetails.OrderId, objOrderDetails.CategoryID, objOrderDetails.BrandIStyleID, objOrderDetails.StyleID
                                         , objOrderDetails.ProductID, objOrderDetails.Quantity, objOrderDetails.Price, objOrderDetails.CreateDate, objOrderDetails.UpdateDate,
                                         Library.CheckEscape(objOrderDetails.Units), objOrderDetails.DeviceOrderId, objOrderDetails.CreditRequest);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Order Details Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Order Details Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Order Details Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Call Activity"
                    try
                    {
                        itemCount = 0;
                        // AK updated function to add 2 columns for total car sales and grand total in sqlite file. dt 19-9-2021
                        List<CallActivityEntity> lstCallActivity = objLoginServicePaging.GetCallActivity(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstCallActivity != null && lstCallActivity.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                string strSQliteCommandtext = "";
                                try
                                {
                                    foreach (CallActivityEntity objCallActivity in lstCallActivity)
                                    {
                                        if (objCallActivity.ConsumerActivationEngagement != null)
                                        {
                                            strSQliteCommandtext = string.Format("INSERT OR REPLACE into CallActivityList(CallActivityID, CustomerID, UserID, ActivityType, Objective, Result, Comments, CreatedDate,"
                                            + "UpdateDate, CallDate, OrderID, SalesPerson, GratisProduct, CallActivityDeviceID, IsExported, isDeleted, CustomerIDERP, Hours,"
                                            + "TerritoryID, TerritoryName, IsVoided, WholesaleInvoiceFilePath,[IsDownload],[IsVoidedSync],CarSaleSold,GrandTotal,ConsumerActivationEngagement" +
                                            ",MarketsVisited,CallsMadeVsGoal,NewCustomerAcquisitions,KeyWinsSummary,ChallengesAndFeedback,NextCyclePlan,NextWeekPlan)"
                                            + "values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                            + "'{10}',NULL,'{11}','{12}',1,{13},'CustomerIDERP','{14}',{15},'{16}',{17},'{18}',{19},{20},'{21}',{22},'{23}','{24}','{25}','{26}','{27}','{28}','{29}','{30}')",
                                             objCallActivity.CallActivityID, objCallActivity.CustomerDeviceId, objCallActivity.UserID, Library.CheckEscape(objCallActivity.ActivityType), Library.CheckEscape(objCallActivity.Objective)
                                             , Library.CheckEscape(objCallActivity.Result), Library.CheckEscape(objCallActivity.Comments), objCallActivity.CreateDate
                                               , objCallActivity.UpdateDate, objCallActivity.CallDate, objCallActivity.OrderDeviceID, Library.CheckEscape(objCallActivity.GratisProductUsed)
                                               , objCallActivity.DeviceCallActivityID, (objCallActivity.IsDeleted == null ? 0 : (objCallActivity.IsDeleted == true ? 1 : 0))
                                               , objCallActivity.Hours, string.IsNullOrWhiteSpace(objCallActivity.TerritoryId) ? "0" : objCallActivity.TerritoryId, objCallActivity.TerritoryName, objCallActivity.IsVoided, objCallActivity.WholesaleInvoiceFilePath, 0, 1,
                                                 objCallActivity.CarSalesSold, objCallActivity.Amount, objCallActivity.ConsumerActivationEngagement.ToString(),
                                                Library.CheckEscape(objCallActivity?.MarketsVisited),
                                                Library.CheckEscape(objCallActivity?.CallsMadeVsGoal),
                                                Library.CheckEscape(objCallActivity?.NewCustomerAcquisitions),
                                                Library.CheckEscape(objCallActivity?.KeyWinsSummary),
                                                Library.CheckEscape(objCallActivity?.ChallengesAndFeedback),
                                                Library.CheckEscape(objCallActivity?.NextCyclePlan),
                                                Library.CheckEscape(objCallActivity?.NextWeekPlan));
                                        }
                                        else
                                        {
                                            strSQliteCommandtext = string.Format("INSERT OR REPLACE into CallActivityList(CallActivityID, CustomerID, UserID, ActivityType, Objective, Result, Comments, CreatedDate,"
                                            + "UpdateDate, CallDate, OrderID, SalesPerson, GratisProduct, CallActivityDeviceID, IsExported, isDeleted, CustomerIDERP, Hours,"
                                            + "TerritoryID, TerritoryName, IsVoided, WholesaleInvoiceFilePath,[IsDownload],[IsVoidedSync],CarSaleSold,GrandTotal" +
                                            ",MarketsVisited,CallsMadeVsGoal,NewCustomerAcquisitions,KeyWinsSummary,ChallengesAndFeedback,NextCyclePlan,NextWeekPlan)"
                                            + "values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                            + "'{10}',NULL,'{11}','{12}',1,{13},'CustomerIDERP','{14}',{15},'{16}',{17},'{18}',{19},{20},'{21}',{22},'{23}','{24}','{25}','{26}','{27}','{28}','{29}')",
                                            objCallActivity.CallActivityID, objCallActivity.CustomerDeviceId, objCallActivity.UserID, Library.CheckEscape(objCallActivity.ActivityType), Library.CheckEscape(objCallActivity.Objective)
                                            , Library.CheckEscape(objCallActivity.Result), Library.CheckEscape(objCallActivity.Comments), objCallActivity.CreateDate
                                            , objCallActivity.UpdateDate, objCallActivity.CallDate, objCallActivity.OrderDeviceID, Library.CheckEscape(objCallActivity.GratisProductUsed)
                                            , objCallActivity.DeviceCallActivityID, (objCallActivity.IsDeleted == null ? 0 : (objCallActivity.IsDeleted == true ? 1 : 0))
                                            , objCallActivity.Hours, string.IsNullOrWhiteSpace(objCallActivity.TerritoryId) ? "0" : objCallActivity.TerritoryId, objCallActivity.TerritoryName, objCallActivity.IsVoided, objCallActivity.WholesaleInvoiceFilePath, 0, 1,
                                            objCallActivity.CarSalesSold, objCallActivity.Amount,
                                            Library.CheckEscape(objCallActivity?.MarketsVisited),
                                            Library.CheckEscape(objCallActivity?.CallsMadeVsGoal),
                                            Library.CheckEscape(objCallActivity?.NewCustomerAcquisitions),
                                            Library.CheckEscape(objCallActivity?.KeyWinsSummary),
                                            Library.CheckEscape(objCallActivity?.ChallengesAndFeedback),
                                            Library.CheckEscape(objCallActivity?.NextCyclePlan),
                                            Library.CheckEscape(objCallActivity?.NextWeekPlan));
                                        }
                                        insert.CommandText = strSQliteCommandtext;
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Call Activity Error - SQL: " + strSQliteCommandtext);
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Call Activity Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; CallActivityList Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Schedule Routes"
                    try
                    {
                        itemCount = 0;
                        List<ScheduleRoutesEntity> lstSchedules = objLoginServicePaging.GetScheduleRoutesLogin(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstSchedules != null && lstSchedules.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (ScheduleRoutesEntity objScheduleRoutes in lstSchedules)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into ScheduledRoutes(RouteName, StreetName, RouteId, StartDate, EndDate, UpdatedDate, UserId, Longitude, Latitude,"
                                        + "Zipcode, AddressName, RouteType, CityId, RouteBrief, HouseNo, City, StateProvinceRegion, Country, IsExported, CreatedDate, CreatedBy, ImportedFrom,"
                                        + "UpdatedBy, CustomerId, DeviceRouteId, IsDeleted, idAssignToTSM)"
                                        + "values ('{0}','{1}',{2},'{3}','{4}','{5}',{6},'{7}','{8}','{9}',"
                                        + "'{10}','{11}',0,'{12}','{13}','{14}',NULL,NULL,1,'{15}',"
                                        + "'{16}','0','{17}',0,'{18}',{19},{20})",
                                        Library.CheckEscape(objScheduleRoutes.RouteName), Library.CheckEscape(objScheduleRoutes.StreetName), objScheduleRoutes.RouteID, objScheduleRoutes.StartDate
                                        , objScheduleRoutes.EndDate, objScheduleRoutes.UpdateDate
                                        , objScheduleRoutes.UserID, objScheduleRoutes.Longitude, objScheduleRoutes.Latitude, Library.CheckEscape(objScheduleRoutes.ZipCode)
                                        , Library.CheckEscape(objScheduleRoutes.AddressName), Library.CheckEscape(objScheduleRoutes.RouteType), Library.CheckEscape(objScheduleRoutes.RouteDescription)
                                        , Library.CheckEscape(objScheduleRoutes.HouseNumber), Library.CheckEscape(objScheduleRoutes.CityID), objScheduleRoutes.CreatedDate, objScheduleRoutes.UserID,
                                        objScheduleRoutes.UserID, objScheduleRoutes.DeviceRouteID, (objScheduleRoutes.IsDeleted == null ? 0 : (objScheduleRoutes.IsDeleted == true ? 1 : 0)), objScheduleRoutes.AssignTSMID);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Schedule Routes Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Schedule Routes Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Schedule Routes Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Route Station"
                    itemCount = 0;
                    List<RouteStationEntity> lstRouteStation = objLoginServicePaging.GetRouteStations(objUserMaster, dt2YearOlderDate, dtCurrentUTC);
                    if (lstRouteStation != null && lstRouteStation.Count > 0)
                    {
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                foreach (RouteStationEntity objRoute in lstRouteStation)
                                {
                                    insert.CommandText = string.Format("INSERT OR REPLACE into RouteStations(UserId, RouteStationId, RouteId, CustomerId, DeviceRouteId) "
                                    + "values ({0},{1},{2},{3},'{4}')",
                                    objRoute.UserID, objRoute.RouteStationID, objRoute.RouteId, objRoute.CustomerID, objRoute.DeviceRouteId);

                                    insert.ExecuteNonQuery();
                                    itemCount++;
                                }
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Route Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Route Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customer Product"
                    try
                    {
                        itemCount = 0;
                        List<CustomerProductEntity> lstCustomerproducts = objLoginServicePaging.GetCustomerProduct(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstCustomerproducts != null && lstCustomerproducts.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerProductEntity objCustomerProduct in lstCustomerproducts)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into ProductDistribution(ID, ProductId, DistributionDate, CustomerId, CustomerProductID, UpdateDate, isExported, IsDeleted)"
                                                            + "values ({0},{1},'{2}',{3},'{4}','{5}',1,{6})",
                                                            objCustomerProduct.CustomerProductID, objCustomerProduct.ProductID, objCustomerProduct.LastDistributionRecordDate, objCustomerProduct.CustomerID,
                                                            objCustomerProduct.CustomerProductID, objCustomerProduct.UpdateDate, objCustomerProduct.IsDeleted);
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Customer Products Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Customer Products Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Customer Product Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Supply Chain"
                    try
                    {
                        itemCount = 0;
                        List<SupplyChainEntity> lstSupplyChain = objLoginServicePaging.GetSupplyChainData(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstSupplyChain != null && lstSupplyChain.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (SupplyChainEntity objSupply in lstSupplyChain)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into SupplyChain(supplychainid, customerid, customerparentid, customername, createdate, updatedate, distributorid)"
                                        + "values ({0},{1},{2},'{3}','{4}','{5}','{6}')",
                                         objSupply.SupplyChainID, objSupply.CustomerID, objSupply.CustomerParentID, Library.CheckEscape(objSupply.CustomerName)
                                           , objSupply.CreateDate, objSupply.UpdateDate, Library.CheckEscape(objSupply.DistributorID));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Supply Chain Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Supply Chain Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Supply Chain Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Account Classification"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT AccountClassificationID,AccountClassificationName,CustomerType FROM AccountClassificationTypeMaster where UpdateDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into Classification(AccountClassificationId, AccountClassificationName, CustomerType) values("
                                            + string.Format("{0},'{1}',{2})", reader.GetInt64(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Account Classification Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Account Classification Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Distributor Master"
                    try
                    {
                        itemCount = 0;
                        List<DistributorCustomerMasterEntity> lstDistributor = objLoginServicePaging.GetDistributorCustomerData(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstDistributor != null && lstDistributor.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (DistributorCustomerMasterEntity objDistributor in lstDistributor)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into DistributorMaster(CustomerID, CustomerName, AccountType, DistributorID, AccountResponsibility, Fax, Phone, EmailID, Team, TerritoryID,"
                                       + " Broker, AssociaatedInternalSalesGuy, AccountClassification, Buyer, ContactName, ContactRole, ContactEmail, ContactPhone, StoreCount, SupplyChainID,"
                                       + " ManagerName, GeneralComments, ImportedFrom, DeviceCustomerID, IsExported, PhysicalAddress, PhysicalAddressCityID, PhysicalAddressStateID, PhysicalAddressZipCode, MailingAddress,"
                                       + " MailingAddressCityID, MailingAddressStateID, MailingAddressZipID, ShippingAddress, ShippingAddressCityID, ShippingAddressStateID, ShippingAddressZipCode, CreatedDate, CreatedBy, UpdatedDate,"
                                       + " UpdatedBy, RegionId, ZoneId, CreatePermanent, CustomerNumber, CopiedFields, Rank, isDeleted, Latitude, Longitude,"
                                       + " YTD_CurrentYear, YTD_LastYear, YTD_CasesCurrentYear, YTD_CasesLastYear, PercentVarianceYTD, PercentVarianceMTD, AssignUserId,"
                                       + " StateTobaccoLicense, RetailerLicense, RetailerSalesTaxCertificate,BuyType,IsPayer)"
                                       + "values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                       + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}',{19},"
                                       + "'{20}','{21}','{22}','{23}',{24},'{25}','{26}',{27},'{28}','{29}',"
                                       + "'{30}',{31},'{32}','{33}','{34}',{35},'{36}','{37}','{38}','{39}',"
                                       + "'{40}',{41},{42},{43},'{44}',{45},'{46}',{47},'{48}','{49}',"
                                       + "'{50}','{51}','{52}','{53}','{54}','{55}','{56}','{57}','{58}','{59}','{60}',{61})",
                                       objDistributor.CustomerID, Library.CheckEscape(objDistributor.CustomerName), objDistributor.AccountType, Library.CheckEscape(objDistributor.DistributorID), Library.CheckEscape(objDistributor.AccountResponsibility), objDistributor.Fax, Library.CheckEscape(objDistributor.Phone), Library.CheckEscape(objDistributor.EmailID), objDistributor.Team, objDistributor.TerritoryID,
                                       Library.CheckEscape(objDistributor.Broker), objDistributor.AssociatedInternalSalesGuy, objDistributor.AccountClassification, Library.CheckEscape(objDistributor.Buyer), "", "", "", "", objDistributor.StoreCount, objDistributor.SupplyChainID,
                                       Library.CheckEscape(objDistributor.ManagerName), Library.CheckEscape(objDistributor.GeneralComments), objDistributor.ImportedFrom, Library.CheckEscape(objDistributor.DeviceCustomerID), 1, Library.CheckEscape(objDistributor.PhysicalAddress), Library.CheckEscape(objDistributor.PhysicalAddressCityID), objDistributor.PhysicalAddressStateID, Library.CheckEscape(objDistributor.PhysicalAddressZipCode), Library.CheckEscape(objDistributor.MailingAddress),
                                       Library.CheckEscape(objDistributor.MailingAddressCityID), objDistributor.MailingAddressStateID, Library.CheckEscape(objDistributor.MailingAddressZipCode), Library.CheckEscape(objDistributor.ShippingAddress), Library.CheckEscape(objDistributor.ShippingAddressCityID), objDistributor.ShippingAddressStateID, Library.CheckEscape(objDistributor.ShippingAddressZipCode), objDistributor.CreateDate, objDistributor.CreatedBy, objDistributor.Updatedate,
                                       objDistributor.UpdatedBy, objDistributor.RegionID, objDistributor.ZoneID, (objDistributor.IsCreatePermanent == null ? 0 : (objDistributor.IsCreatePermanent == true ? 1 : 0)), objDistributor.CustomerNumber, 0, objDistributor.ranking, (objDistributor.deleted == null ? 0 : (objDistributor.deleted == true ? 1 : 0)), objDistributor.Latitude, objDistributor.Longitude,
                                       objDistributor.YTDCurrentYear, objDistributor.YTDCasesLastYear, objDistributor.YTDCasesCurrentYear, objDistributor.YTDCasesLastYear, objDistributor.VarianceYTD, objDistributor.VarianceMTD, objDistributor.AssignUserId, Library.CheckEscape(objDistributor.StateTobaccoLicense), Library.CheckEscape(objDistributor.RetailerLicense)
                                       , Library.CheckEscape(objDistributor.RetailerSalesTaxCertificate), objDistributor.BuyType, (objDistributor.IsPayer == true ? 1 : 0));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Distributors Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Distributors Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Distributor Master Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "RankMaster"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT RankID,Rank,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy FROM RankMaster where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into RankMaster(RankID,Rank,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy) values("
                                            + string.Format("{0},'{1}','{2}',{3},'{4}',{5})", reader.GetInt64(0), Library.CheckEscape(reader.GetString(1)), Library.CheckEscape(reader.GetDateTime(2).ToString()), reader.GetInt64(3), Library.CheckEscape(reader.GetDateTime(4).ToString()), reader.GetInt64(5));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " RankMaster Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Rank Master Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "PositionMaster"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT PositionID,Position,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy FROM PositionMaster where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into PositionMaster(PositionID,Position,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy) values("
                                            + string.Format("{0},'{1}','{2}',{3},'{4}',{5})", reader.GetInt64(0), Library.CheckEscape(reader.GetString(1)), Library.CheckEscape(reader.GetDateTime(2).ToString()), reader.GetInt64(3), Library.CheckEscape(reader.GetDateTime(4).ToString()), reader.GetInt64(5));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " PositionMaster Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Position Master Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Configuration Master"
                    try
                    {
                        itemCount = 0;
                        using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    SqlCommand query = new SqlCommand("SELECT ConfigID, KEYName, KEYValue FROM Configuration", connSQL);
                                    connSQL.Open();
                                    using (SqlDataReader reader = query.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            if (reader.GetInt32(0) != 1)
                                                insert.CommandText = "INSERT OR REPLACE into Configuration(ConfigID, KEYName, KEYValue) values ("
                                                    + string.Format("{0},'{1}','{2}')", reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), Library.CheckEscape(reader.GetString(2)));
                                            else
                                                insert.CommandText = "INSERT OR REPLACE into Configuration(ConfigID, KEYName, KEYValue) values ("
                                                + string.Format("{0},'{1}','{2}')", reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), dtCurrentUTC);
                                            insert.ExecuteNonQuery();
                                            itemCount++;
                                        }
                                    }

                                    connSQL.Close();
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    connSQL.Close();
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Configuration Error - " + ex.Message.ToString());
                                    log.Error(ex.Message);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Configuration Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Configuration Master Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region Delete Customer from territory change logic
                    if (dtUpdate != new DateTime(1900, 1, 1))
                    {
                        string customerIDsRemove = string.Empty;
                        string deviceCustomerIDsRemove = string.Empty;
                        List<CustomerIDModel> customeridsModelList =
                            objLoginServicePaging.GetCustomersRemoveList(objUserMaster, dtUpdate, dtCurrentUTC);
                        foreach (var item in customeridsModelList)
                        {
                            if (item.CustomerID > 0 && !string.IsNullOrEmpty(item.DeviceCustomerID))
                            {
                                customerIDsRemove += item.CustomerID.ToString() + ",";
                                deviceCustomerIDsRemove += "'" + item.DeviceCustomerID.ToString() + "',";
                            }
                        }
                        if (!string.IsNullOrEmpty(customerIDsRemove) && !string.IsNullOrEmpty(deviceCustomerIDsRemove))
                        {
                            customerIDsRemove = customerIDsRemove.Remove(customerIDsRemove.LastIndexOf(','));
                            deviceCustomerIDsRemove =
                                deviceCustomerIDsRemove.Remove(deviceCustomerIDsRemove.LastIndexOf(','));

                            #region Delete old territory changes customer documents

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecustdocscmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcustdocs = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecustdocscmd.CommandText =
                                        string.Format("DELETE FROM CustomerDocument WHERE CustomerID IN ({0})",
                                            customerIDsRemove);
                                    deletecustdocscmd.ExecuteNonQuery();

                                    txcustdocs.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcustdocs.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes customer product

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecustproductcmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcustproduct = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecustproductcmd.CommandText =
                                        string.Format("DELETE FROM OrderMaster WHERE CustomerID IN ({0})", customerIDsRemove);
                                    deletecustproductcmd.ExecuteNonQuery();

                                    txcustproduct.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcustproduct.Rollback();
                                    connSQLite.Close();
                                }
                            }

                            #endregion

                            #region Delete old territory changes call activty

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecallactivitycmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcallactivity = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecallactivitycmd.CommandText =
                                        string.Format("DELETE FROM CallActivityList WHERE CustomerID IN ({0})",
                                            deviceCustomerIDsRemove);
                                    deletecallactivitycmd.ExecuteNonQuery();

                                    txcallactivity.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcallactivity.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes orderdetail

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deleteorderdetailcmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txorderdetail = connSQLite.BeginTransaction();

                                try
                                {
                                    deleteorderdetailcmd.CommandText =
                                        string.Format(
                                            "DELETE FROM OrderDetail WHERE OrderID IN (SELECT OrderID FROM OrderMaster WHERE CustomerID IN ({0}))",
                                            customerIDsRemove);
                                    deleteorderdetailcmd.ExecuteNonQuery();

                                    txorderdetail.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txorderdetail.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes order

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deleteordermastercmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txordermaster = connSQLite.BeginTransaction();

                                try
                                {
                                    deleteordermastercmd.CommandText =
                                        string.Format("DELETE FROM ProductDistribution WHERE CustomerID IN ({0})",
                                            customerIDsRemove);
                                    deleteordermastercmd.ExecuteNonQuery();

                                    txordermaster.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txordermaster.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes RouteStations

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deleteroutestationscmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txroutestations = connSQLite.BeginTransaction();

                                try
                                {
                                    deleteroutestationscmd.CommandText =
                                        string.Format("DELETE FROM RouteStations WHERE CustomerID IN ({0})",
                                            customerIDsRemove);
                                    deleteroutestationscmd.ExecuteNonQuery();

                                    txroutestations.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txroutestations.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes Contacts

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecontactscmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcontacts = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecontactscmd.CommandText =
                                        string.Format("DELETE FROM ContactMaster WHERE DeviceCustomerID IN ({0})",
                                            deviceCustomerIDsRemove);
                                    deletecontactscmd.ExecuteNonQuery();

                                    txcontacts.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcontacts.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes Customer Distributors

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecustdiscmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcustdis = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecustdiscmd.CommandText =
                                        string.Format("DELETE FROM CustomerDistributor WHERE DeviceCustomerID IN ({0})",
                                            deviceCustomerIDsRemove);
                                    deletecustdiscmd.ExecuteNonQuery();

                                    txcustdis.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcustdis.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes customers

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecustomercmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcustomer = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecustomercmd.CommandText =
                                        string.Format("DELETE FROM CustomerMaster WHERE CustomerID IN ({0})",
                                            customerIDsRemove);
                                    deletecustomercmd.ExecuteNonQuery();

                                    txcustomer.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcustomer.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                        }
                    }
                    #endregion

                    #region "Order History Email"
                    try
                    {
                        itemCount = 0;
                        List<OrderHistoryEmailEntity> lstOrderHistoryEmail = objLoginServicePaging.GetOrderHistoryEmail(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstOrderHistoryEmail != null && lstOrderHistoryEmail.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (OrderHistoryEmailEntity objOrderHistory in lstOrderHistoryEmail)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into OrderHistoryEmail(Id,DeviceOrderID, EmailID, MemoField, IsEmailSent, UpdateDate, DeviceOrderEmailID, IsExported, UserID)"
                                        + "values ({0},'{1}','{2}','{3}',{4},'{5}','{6}',1,{7})",
                                        objOrderHistory.Id, objOrderHistory.DeviceOrderID ?? null, string.IsNullOrEmpty(objOrderHistory.EmailID) ? "" : objOrderHistory.EmailID, string.IsNullOrEmpty(objOrderHistory.MemoField) ? "" : objOrderHistory.MemoField.Replace("'", "''"), (objOrderHistory.IsEmailSent == true ? 1 : 0), string.IsNullOrEmpty(objOrderHistory.UpdatedDate) ? "" : objOrderHistory.UpdatedDate, string.IsNullOrEmpty(objOrderHistory.DeviceOrderEmailID) ? "" : objOrderHistory.DeviceOrderEmailID, objOrderHistory.UserID ?? null);
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    LogError(objUserMaster.UserID, "OrderHistoryEmail", ex.Message.ToString(), insert.CommandText);
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Order History Email Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Order History Email Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customer Distributor"
                    try
                    {
                        itemCount = 0;
                        List<CustomerDistributorEntity> lstCustomerDistributor = objLoginServicePaging.GetCustomerDistributor(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstCustomerDistributor != null && lstCustomerDistributor.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerDistributorEntity objCustomerDistributor in lstCustomerDistributor)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into CustomerDistributor(CustomerDistributorID,DistributorID, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy,DeviceCustomerID,DistributorPriority)"
                                        + "values ({0},{1},1,{2},'{3}',{4},'{5}',{6},'{7}',{8})",
                                        objCustomerDistributor.CustomerDistributorID, objCustomerDistributor.DistributorID, (objCustomerDistributor.IsDeleted == null ? 0 : (objCustomerDistributor.IsDeleted == true ? 1 : 0)), objCustomerDistributor.CreatedDate, objCustomerDistributor.CreatedBy,
                                        string.IsNullOrEmpty(objCustomerDistributor.UpdatedDate) ? "" : objCustomerDistributor.UpdatedDate, objCustomerDistributor.UpdatedBy, string.IsNullOrEmpty(objCustomerDistributor.DeviceCustomerID) ? "" : objCustomerDistributor.DeviceCustomerID,
                                        objCustomerDistributor.DistributorPriority);//added DistributorPriority column );
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    LogError(objUserMaster.UserID, "CustomerDistributor", ex.Message.ToString(), insert.CommandText);
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Customer Distributor Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Customer Distributor Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "LnkRackItems"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT ID, BrandIStyleID, ProductID, IsDeleted, Status, SortOrder FROM LnkRackItems WHERE UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        bool isDeleted = false;

                                        if (!reader.IsDBNull(3))
                                        {
                                            isDeleted = reader.GetBoolean(3);
                                        }

                                        bool Status = false;
                                        if (!reader.IsDBNull(4))
                                        {
                                            Status = reader.GetBoolean(4);
                                        }

                                        int SortOrder = 0;
                                        if (!reader.IsDBNull(5))
                                        {
                                            SortOrder = reader.GetInt32(5);
                                        }

                                        insert.CommandText = "INSERT OR REPLACE INTO LnkRackItems (ID, BrandId, ProductID, IsDeleted, Status, SortOrder) VALUES("
                                            + string.Format("{0}, {1}, {2}, {3}, {4}, {5})", reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2), isDeleted ? 1 : 0, Status ? 1 : 0, SortOrder);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                LogError(objUserMaster.UserID, "LnkRackItems", ex.Message.ToString(), insert.CommandText);
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; LnkRackItems Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "LnkPopItems"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT ID, BrandIStyleID, ProductID, IsDeleted,Hierarchy1,Hierarchy2,Hierarchy3,Hierarchy4,Hierarchy5 FROM LnkPopItems WHERE UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        bool isDeleted = false;
                                        if (!reader.IsDBNull(3))
                                        {
                                            isDeleted = reader.GetBoolean(3);
                                        }
                                        Int64 Hierarchy1 = 0;
                                        if (!reader.IsDBNull(4))
                                        {
                                            Hierarchy1 = reader.GetInt64(4);
                                        }
                                        Int64 Hierarchy2 = 0;
                                        if (!reader.IsDBNull(5))
                                        {
                                            Hierarchy2 = reader.GetInt64(5);
                                        }
                                        Int64 Hierarchy3 = 0;
                                        if (!reader.IsDBNull(6))
                                        {
                                            Hierarchy3 = reader.GetInt64(6);
                                        }
                                        Int64 Hierarchy4 = 0;
                                        if (!reader.IsDBNull(7))
                                        {
                                            Hierarchy4 = reader.GetInt64(7);
                                        }
                                        Int64 Hierarchy5 = 0;
                                        if (!reader.IsDBNull(8))
                                        {
                                            Hierarchy5 = reader.GetInt64(8);
                                        }

                                        insert.CommandText = "INSERT OR REPLACE INTO LnkPopItems (ID, BrandId, ProductID, IsDeleted, Hierarchy1, Hierarchy2, Hierarchy3, Hierarchy4, Hierarchy5) VALUES("
                                            + string.Format("{0}, {1}, {2}, {3},{4},{5},{6},{7},{8})", reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2), isDeleted ? 1 : 0, Hierarchy1, Hierarchy2, Hierarchy3, Hierarchy4, Hierarchy5);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                LogError(objUserMaster.UserID, "LnkPopItems", ex.Message.ToString(), insert.CommandText);
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; LnkPopItems Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Promotion"
                    string connString = ConfigurationManager.ConnectionStrings["DRLRepublicPromoAndContractADO"].ToString();
                    using (SqlConnection connSQL = new SqlConnection(connString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT PromotionID, PromotionType,Convert(VARCHAR,StartDate,101) as StartDate,Convert(VARCHAR,EndDate,101) as EndDate,[1stPaymentID],[1stPaymentAmount],[2ndPaymentID] ,[2ndPaymentAmount],CustomerID FROM [PaymentRequest].[vHoneyPromotions] with(nolock) where PromotionType in ('TDS', 'Promotion', 'Trade Show', 'Ad Request', 'Tradeshow Request') and StartDate >= DATEADD(YEAR,-2,GETUTCDATE()) order by StartDate  desc", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into PromotionMaster" +
                                      "(PromotionId,PromotionPlanType" +
                                      ",StartDate,EndDate,FirstPaymentID" +
                                      ",FirstPaymentAmount,SecondPaymentID ,SecondPaymentAmount,CustomerID" +
                                      ")values("
                                       + string.Format("{0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}'" +
                                       ")",
                                        reader.GetInt32(0), Library.CheckEscape(reader.GetString(1))
                                       , reader.IsDBNull(2) ? "" : reader.GetString(2), reader.IsDBNull(3) ? "" : reader.GetString(3), reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString()
                                       , reader.IsDBNull(5) ? "" : reader.GetDecimal(5).ToString(), reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? null : reader.GetDecimal(7).ToString()
                                       , reader.IsDBNull(8) ? "" : reader.GetInt64(8).ToString()
                                        );

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Promotion Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Promotion Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Contract"
                    using (SqlConnection connSQL = new SqlConnection(connString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT PromotionID,PromotionType,Convert(VARCHAR,StartDate,101) as StartDate,NumberOfPayments,[1stPaymentID],[1stPaymentAmount],[2ndPaymentID] ,[2ndPaymentAmount],[3rdPaymentID],[3rdPaymentAmount],[4thPaymentID],[4thPaymentAmount],CustomerID FROM [PaymentRequest].[vHoneyPromotions] with(nolock) where PromotionType not in ('TDS', 'Promotion', 'Trade Show', 'Ad Request', 'Tradeshow Request') and StartDate >= DATEADD(YEAR,-2,GETUTCDATE()) order by StartDate  desc", connSQL);
                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into ContractMaster" +
                                     "(ContractID,ContractPlanType,ContractYear,NumberOfPayments" +
                                     ",FirstPaymentID,FirstPaymentAmount,SecondPaymentID ,SecondPaymentAmount" +
                                     ",ThirdPaymentID,ThirdPaymentAmount,FourthPaymentID ,FourthPaymentAmount,CustomerID" +
                                     ")values("
                                          + string.Format("{0},'{1}','{2}','{3}','{4}'" +
                                          ",'{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')",
                                           reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)),
                                           reader.IsDBNull(2) ? "" : reader.GetString(2).ToString(),
                                           //AK prod issue 18082020.
                                           reader.IsDBNull(3) ? "" : reader.GetInt32(3).ToString()
                                          , reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString(), reader.IsDBNull(5) ? "" : reader.GetDecimal(5).ToString()
                                          , reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? "" : reader.GetDecimal(7).ToString()
                                          , reader.IsDBNull(8) ? "" : reader.GetInt32(8).ToString(), reader.IsDBNull(9) ? "" : reader.GetDecimal(9).ToString()
                                         , reader.IsDBNull(10) ? "" : reader.GetInt32(10).ToString(), reader.IsDBNull(11) ? "" : reader.GetDecimal(11).ToString()
                                         , reader.IsDBNull(12) ? "" : reader.GetInt64(12).ToString()
                                         );
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Contract Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Contract Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "PromoContract"
                    using (SqlConnection connSQL = new SqlConnection(connString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT top 1 PromotionID,PromotionType, year(StartDate ),'Promotion' FROM [PaymentRequest].[vHoneyPromotions] where PromotionType  in ('TDS','Promotion','Trade Show','Ad Request','Tradeshow Request') and StartDate >= DATEADD(YEAR,-2,GETUTCDATE()) order by (StartDate) desc", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData" +
                                            "(ProgramID, ProgramName" +
                                            ", ProgramYear, ProgramType" +
                                            ")"
                                            + " values ({0},'{1}'" +
                                            ",{2},'{3}'" +
                                            ")",
                                              reader.GetInt32(0), Library.CheckEscape(reader.GetString(1))
                                              , reader.GetInt32(2)
                                              , Library.CheckEscape(reader.GetString(3))
                                      );
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " PromoContract Error 1 - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }

                    using (SqlConnection connSQL = new SqlConnection(connString))
                    {
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT top 1 PromotionID,PromotionType, year(StartDate ),'Contract' FROM [PaymentRequest].[vHoneyPromotions] where PromotionType not in ('TDS','Promotion','Trade Show','Ad Request','Tradeshow Request') " +
                                    " and StartDate >= DATEADD(YEAR, -2, GETUTCDATE())   order by (StartDate) desc", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    itemCount++;
                                    while (reader.Read())
                                    {

                                        insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData" +
                                            "(ProgramID, ProgramName,ProgramYear, ProgramType)"
                                        + " values ({0},'{1}',{2},'{3}')",
                                        reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2), Library.CheckEscape(reader.GetString(3))
                                      );
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " PromoContract Error 2 - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }

                    #endregion
                    log.Info(string.Format("UserId - {0}; ContractAndPromotion top 1 Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "VripANDTravelData"
                    List<Vrip> lstvrips = new List<Vrip>();
                    List<Travel> lsttravel = new List<Travel>();

                    //lstvrips = (from x in dbml.Vrips
                    //            orderby x.Year descending
                    //            select x).ToList();
                    lstvrips = dbml.Vrips.Where(x => x.UpdatedDate >= dt2YearOlderDate).OrderByDescending(x => x.Year).ToList();
                    var VripData = lstvrips.FirstOrDefault();


                    //lsttravel = (from x in dbml.Travels
                    //             orderby x.Year descending
                    //             select x).ToList();
                    lsttravel = dbml.Travels.Where(x => x.UpdatedDate >= dt2YearOlderDate).OrderByDescending(x => x.Year).ToList();
                    var TravelData = lsttravel.FirstOrDefault();

                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                if (TravelData != null)
                                {
                                    insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData(ProgramID, ProgramName, ProgramYear, ProgramType)"
                                     + " values ({0},'{1}',{2},'{3}')",
                                        TravelData.TravelID, TravelData.Name, TravelData.Year, "Travel");
                                    insert.ExecuteNonQuery();
                                    itemCount++;
                                }

                                if (VripData != null)
                                {
                                    insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData(ProgramID, ProgramName, ProgramYear, ProgramType)"
                                 + " values ({0},'{1}',{2},'{3}')",
                                      VripData.VripID, VripData.VripName, VripData.Year, "Vrip");
                                    insert.ExecuteNonQuery();
                                    itemCount++;
                                }

                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " VripTravelData Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; VripTravelData Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region VripMaster Table
                    try
                    {
                        using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                        {
                            itemCount = 0;
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    SqlCommand query = new SqlCommand(
                                        string.Format("SELECT VripID,VripName,CustomerID,Cslyr,Target,Csytd,CSNeeded,Qualified,Rebate,Year,CreatedDate,UpdatedDate FROM Vrip WHERE UpdatedDate>='{0}'", dt2YearOlderDate.ToString(Common.StatusErrorResponses.ResponseDateFormat)), connSQL);

                                    if (connSQL.State == ConnectionState.Closed)
                                        connSQL.Open();
                                    using (SqlDataReader reader = query.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {

                                            insert.CommandText = string.Format("INSERT OR REPLACE into VripMaster" +
                                                                        "(VripID,VripName,CustomerID,Cslyr,Target," +
                                                                        "Csytd,CSNeeded,Qualified,Rebate,Year,CreatedDate,UpdatedDate)"
                                                + " values ({0},'{1}','{2}','{3}','{4}'," +
                                                "'{5}','{6}','{7}','{8}','{9}','{10}','{11}'" +
                                                ")",
                                                  reader.GetInt64(0), reader.IsDBNull(1) ? "" : reader.GetString(1), reader.IsDBNull(2) ? "" : reader.GetInt64(2).ToString(), reader.IsDBNull(3) ? "" : reader.GetInt32(3).ToString(), reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString(), reader.IsDBNull(5) ? "" : reader.GetDecimal(5).ToString(), reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? "" : reader.GetString(7), reader.IsDBNull(8) ? "" : reader.GetDecimal(8).ToString(), reader.IsDBNull(9) ? "" : reader.GetString(9), reader.IsDBNull(10) ? "" : reader.GetDateTime(10).ToString(), reader.IsDBNull(11) ? "" : reader.GetDateTime(11).ToString()
                                          );
                                            insert.ExecuteNonQuery();
                                            itemCount++;
                                        }
                                    }
                                    connSQL.Close();
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    connSQL.Close();
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " VripMaster Error - " + ex.Message.ToString());
                                    log.Error(ex.Message);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " VripMaster Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; VripMaster Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region TravelMaster Table
                    try
                    {
                        #region Insert into SqlLite TravelMaster table added by centric 24 Aug 2022
                        itemCount = 0;
                        if (lstCustomer != null && lstCustomer.Any())
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();
                            IEnumerable<long> customers = lstCustomer.Select(x => x.CustomerID).Distinct();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (var custId in customers)
                                    {
                                        IEnumerable<Travel> dbTravels = dbml.Travels
                                            .Where(x => (x.CustomerID.HasValue ? (x.CustomerID.Value == custId) : true) && x.UpdatedDate >= dt2YearOlderDate);

                                        if (dbTravels != null && dbTravels.Any())
                                        {
                                            foreach (var item in dbTravels)
                                            {
                                                insert.CommandText = string.Format("INSERT OR REPLACE into TravelMaster                                                                                     (TravelID,Name,CustomerID,NeededPoint ,EarnedPoints,BonusPoints,NetPoints,Year,Awards,Next,City,State)"
                                                + " VALUES ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}' )",
                                                  item.TravelID, item.Name, (item.CustomerID.HasValue ? item.CustomerID.Value.ToString() : ""),
                                                  (item.NeededPoint.HasValue ? item.NeededPoint.Value.ToString() : ""),
                                                  (item.EarnedPoints.HasValue ? item.EarnedPoints.Value.ToString() : ""),
                                                 (item.BonusPoints.HasValue ? item.BonusPoints.Value.ToString() : ""),
                                                  (item.NetPoints.HasValue ? item.NetPoints.Value.ToString() : ""), item.Year, item.Awards, item.Next, item.City, item.State);
                                                insert.ExecuteNonQuery();
                                                itemCount++;
                                            }
                                        }
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info(string.Format("UserID - {0} TravelMAster Error - {1}", objUserMaster.UserID, ex.Message));
                                    log.Error(ex.Message);
                                }
                            }
                        }
                        #endregion

                        #region Previous Code
                        //log.Info(string.Format("TravelMaster data Started {0}", objUserMaster.UserID));
                        //using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                        //{
                        //    if (connSQLite.State == ConnectionState.Closed)
                        //        connSQLite.Open();

                        //    using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        //    {
                        //        SQLiteTransaction tx = connSQLite.BeginTransaction();

                        //        try
                        //        {
                        //            SqlCommand query = new SqlCommand("select TravelID,Name,CustomerID,NeededPoint ,EarnedPoints,BonusPoints,NetPoints,Year,Awards,Next,City,State from Travel ", connSQL);

                        //            if (connSQL.State == ConnectionState.Closed)
                        //                connSQL.Open();
                        //            using (SqlDataReader reader = query.ExecuteReader())
                        //            {
                        //                while (reader.Read())
                        //                {

                        //                    insert.CommandText = string.Format("INSERT OR REPLACE into TravelMaster" +
                        //                                                        "(TravelID,Name,CustomerID,NeededPoint ,EarnedPoints,BonusPoints,NetPoints,Year,Awards,Next,City,State)"
                        //                        + " values ({0},'{1}','{2}','{3}','{4}'," +
                        //                        "'{5}','{6}','{7}','{8}','{9}','{10}','{11}'" +
                        //                        ")",
                        //                          reader.GetInt64(0), reader.IsDBNull(1) ? "" : reader.GetString(1), reader.IsDBNull(2) ? "" : reader.GetInt64(2).ToString(), reader.IsDBNull(3) ? "" : reader.GetInt32(3).ToString(), reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString(), reader.IsDBNull(5) ? "" : reader.GetInt32(5).ToString(), reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? "" : reader.GetString(7), reader.IsDBNull(8) ? "" : reader.GetString(8), reader.IsDBNull(9) ? "" : reader.GetString(9), reader.IsDBNull(10) ? "" : reader.GetString(10), reader.IsDBNull(11) ? "" : reader.GetString(11)
                        //                  );
                        //                    insert.ExecuteNonQuery();
                        //                }
                        //            }
                        //            connSQL.Close();
                        //            tx.Commit();
                        //            connSQLite.Close();
                        //            log.Info(string.Format("TravelMAster data entered {0}", objUserMaster.UserID));
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            connSQL.Close();
                        //            tx.Rollback();
                        //            connSQLite.Close();
                        //            //log.Info("UserID - " + objUserMaster.UserID + " TravelMAster Error - " + ex.Message.ToString());
                        //            log.Info(string.Format("UserID - {0} TravelMAster Error - {1}", objUserMaster.UserID, ex.Message));
                        //            log.Error(ex.Message);
                        //        }
                        //    }

                        //}
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        //log.Info("UserID - " + objUserMaster.UserID + " TravelMAster Error - " + ex.Message.ToString());
                        log.Info(string.Format("UserID - {0} TravelMAster Error - {1}", objUserMaster.UserID, ex.Message));
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; TravelMaster Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Favorites"
                    try
                    {
                        List<GetFavorite_Result> lstFavorite = objLoginServicePaging.GetFavorites(objUserMaster, dt2YearOlderDate, dtCurrentUTC);
                        itemCount = 0;
                        if (lstFavorite != null && lstFavorite.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (GetFavorite_Result objFavorite in lstFavorite)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into Favorite(FavoriteID,CategoryId, CategoryName, BrandId, BrandName, StyleId, StyleName, ProductId, ProductName, " +
                                            "ProductDescription, DistributionRecord, Price, isTobbaco, CreatedDate, UpdatedDate,IsExported,Userid,isDeleted)"
                                        + "values ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                        + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')",
                                      objFavorite.FavoriteID, objFavorite.CatID, Library.CheckEscape(objFavorite.CategoryName), objFavorite.BrandID, Library.CheckEscape(objFavorite.BrandName), objFavorite.StyleID,
                                        Library.CheckEscape(objFavorite.StyleName), objFavorite.ProductID, Library.CheckEscape(objFavorite.ProductName),
                                        Library.CheckEscape(objFavorite.ProductDescription), objFavorite.DistributionRecord, objFavorite.Price, objFavorite.IsTobbaco, objFavorite.CreatedDate,
                                        objFavorite.UpdatedDate, 1, objUserMaster.UserID, Convert.ToInt32(objFavorite.IsDeleted));

                                        if (insert.ExecuteNonQuery() > 0) itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Favorites Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }

                        }

                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Favorites Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Favorite Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    if (connSQLite.State == ConnectionState.Open)
                        connSQLite.Close();
                }

                try
                {
                    string dbZipfileName = null;
                    log.Info($"UserId - {objUserMaster.UserID}; User Started CreateDBZipFile");
                    dbZipfileName = CreateDBZipFile(objUserMaster.UserID, strTempSqliteFilePath);
                    log.Info($"UserId - {objUserMaster.UserID}; User Completed CreateDBZipFile");

                    #region Update UserMaster with FileName
                    dbml.ChangeSQLiteFileNames(objUserMaster.UserID, dbZipfileName + ".zip", dtCurrentUTC);
                    #endregion

                    #region Delete Older User file
                    try
                    {
                        foreach (string fileName in Directory.GetFiles(strMainPath, objUserMaster.UserID + "_*"))
                        {
                            if (!fileName.Contains(dbZipfileName))
                                System.IO.File.Delete(fileName);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("No ZIP File found for the UserID - " + objUserMaster.UserID + " Extract Error - " + ex.Message);
                        log.Error(ex);
                    }
                    #endregion


                    // Copy DB file to other users based on role
                    UserServices objUserServices = new UserServices();
                    // Define a dictionary mapping role IDs to a function that returns the list of users to copy to
                    var copyRoles = new Dictionary<int, Func<UserMaster, List<UserMaster>>>()
                    {
                        // National roles: copy to all other national users
                        { 5, (currentUser) => objUserServices.GetActiveUsers(x => x.UserID != currentUser.UserID && (x.RoleID == 5 || x.RoleID == 6 || x.RoleID == 17)) },
                        { 6, (currentUser) => objUserServices.GetActiveUsers(x => x.UserID != currentUser.UserID && (x.RoleID == 5 || x.RoleID == 6 || x.RoleID == 17)) },
                        { 17, (currentUser) => objUserServices.GetActiveUsers(x => x.UserID != currentUser.UserID && (x.RoleID == 5 || x.RoleID == 6 || x.RoleID == 17)) },
                        //// Region Manager: copy to all BD managers of same region
                        //{ 2, (currentUser) => objUserServices.GetActiveUsers(x => x.BDID>0
                        //&& x.RegionID==currentUser.RegionID && x.RoleID == 18
                        //&& (dbml.BDMasters.Any(y=> y.BDID ==x.BDID && y.Approver))) }
                    };

                    // Check if the current user's role requires copying
                    if (copyRoles.ContainsKey(objUserMaster.RoleID))
                    {
                        var usersToCopy = copyRoles[objUserMaster.RoleID](objUserMaster);
                        if (usersToCopy.Count > 0)
                        {
                            foreach (UserMaster um in usersToCopy)
                            {
                                if (um == null) continue;

                                log.Info($"UserId - {um.UserID}; Copying DB file for role {objUserMaster.RoleID}");
                                string copyDBFileName = CreateDBZipFile(um.UserID, string.Concat(strMainPath, dbZipfileName, ".zip"));
                                log.Info($"UserId - {um.UserID}; Completed {copyDBFileName}.zip file");

                                // Update UserMaster with FileName
                                dbml.ChangeSQLiteFileNames(um.UserID, copyDBFileName + ".zip", dtCurrentUTC);

                                // Delete Older User file
                                try
                                {
                                    foreach (string fn in Directory.GetFiles(strMainPath, um.UserID + "_*"))
                                        if (!fn.Contains(copyDBFileName))
                                            System.IO.File.Delete(fn);
                                }
                                catch (Exception ex)
                                {
                                    log.Info("No ZIP File found for the UserID - " + um.UserID + " Extract Error - " + ex.Message);
                                    log.Error(ex);
                                }
                            }
                        }
                    }

                    System.IO.File.Delete(strTempSqliteFilePath);
                }
                catch (Exception ex)
                {
                    log.Error("MakeTrimmedDBFile  - ", ex);
                }
            }
        }
        public void MakeTrimmedDBFilePartialCodeTest(UserMaster objUserMaster, DateTime dtUpdate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                dbml.Configuration.AutoDetectChangesEnabled = false;
                // If the user is a BD Approver (RoleID == 18) and their BDID matches an approver in BDMasters,
                // and there is already an RM (RoleID == 2) in the same region,
                // then do not generate a SQLite file for this BD Approver.
                if (objUserMaster.BDID > 0 && objUserMaster.RoleID == 18 && dbml.BDMasters.Any(y => y.BDID == objUserMaster.BDID && y.Approver))
                {
                    // Check if BD Approver exists in the same region where RM already exists
                    if (dbml.UserMasters.Any(x => x.RegionID == objUserMaster.RegionID && x.RoleID == 2))
                    {
                        log.Info($"UserId - {objUserMaster.UserID}; Don't generate SQLLite file for BD Approver");
                        // don't generate SQLLite file for BD Approver
                        return;
                    }
                }

                string strTempSqliteFilePath = string.Concat(strMainPath, "temp", objUserMaster.UserID, ".sqlite");
                DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                DateTime dt2YearOlderDate = dtCurrentUTC.AddYears(-2);
                #region Copy DRLBlank.sqlite to user.sqlite file based on
                System.IO.File.Copy(strMainPath + "DRLBlank.sqlite", strTempSqliteFilePath, true);
                #endregion

                string sqliteconnString = @"data source=" + strTempSqliteFilePath;
                string sQLconnString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();

                #region Map Classification
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS MapClassification",
                    @"CREATE TABLE MapClassification (Id INTEGER PRIMARY KEY, AccountClassificationId INTEGER
                    ,IsActive INTEGER,DisplayOrder INTEGER,UpdatedDate TEXT,MapPinImageName TEXT,HexColorCode TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.MapClassifications.ToList()
                       .Select(u => $@"INSERT INTO MapClassification (Id, AccountClassificationId, IsActive, DisplayOrder, UpdatedDate, MapPinImageName, HexColorCode) 
                                VALUES ({u.Id}, {u.AccountClassificationId}
                                ,{(u.IsActive ? 1 : 0)}, {u.DisplayOrder}
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{Library.CheckEscape(u.MapPinImageName)}'
                                ,'{Library.CheckEscape(u.HexColorCode)}')
                                ")
                       );
                    log.Info(string.Format("UserId - {0}; MapClassification Completed; Total Records - {1}", objUserMaster.UserID, dbml.MapClassifications.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " MapClassification  - " + ex);
                    log.Error(ex);
                }
                #endregion

                using (SQLiteConnection connSQLite = new SQLiteConnection(sqliteconnString))
                {
                    ResponseModel.Services.LoginServicePaging objLoginServicePaging = new ResponseModel.Services.LoginServicePaging();
                    int itemCount = 0;

                    #region "Get Zones"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT ZoneID,ZoneName,UpdateDate,AVPID FROM ZoneMaster WITH (NOLOCK) where [IsActive] = 1 AND [IsDeleted] = 0 AND UpdateDate > '"
                                    + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    int? avpId;
                                    while (reader.Read())
                                    {
                                        // Handle NULL for AVPID when reading
                                        avpId = reader.IsDBNull(reader.GetOrdinal("AVPID"))
                                                     ? (int?)null
                                                     : reader.GetInt32(reader.GetOrdinal("AVPID"));

                                        insert.CommandText = $@"INSERT OR REPLACE into ZoneMaster(ZoneID, ZoneName, UpdateDate,{(avpId.HasValue ? "AVPID," : "")} IsActive,IsDeleted) 
                                        values ({reader.GetInt32(0)},'{Library.CheckEscape(reader.GetString(1))}','{reader.GetDateTime(2)}'
                                        ,{(avpId.HasValue ? $"{avpId}," : "")} 1,0)";

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Zone Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Zone Completed; Total Records - {1}", objUserMaster.UserID, itemCount));


                    #region "Territory Master"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT TerritoryID, TerritoryName, RegionID,BDID, UpdateDate FROM TerritoryMaster WITH (NOLOCK) WHERE [IsActive] = 1 AND [IsDeleted] = 0"
                                    , connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    int? bdId;
                                    while (reader.Read())
                                    {
                                        string territoryNumber = Library.CheckEscape(reader.GetString(1).ToString());

                                        if (!String.IsNullOrEmpty(territoryNumber))
                                        {
                                            if (territoryNumber.Contains("Territory"))
                                            {
                                                territoryNumber = territoryNumber.Remove(0, 9);
                                                territoryNumber = territoryNumber.Trim();

                                            }
                                        }
                                        // Handle NULL for AVPID when reading
                                        bdId = reader.IsDBNull(reader.GetOrdinal("BDID"))
                                                     ? (int?)null
                                                     : reader.GetInt32(reader.GetOrdinal("BDID"));

                                        insert.CommandText = $@"INSERT OR REPLACE into TerritoryMaster(TerritoryID, TerritoryName, RegionID,{(bdId.HasValue ? "BDID," : "")} UpdateDate, IsActive, IsDeleted, TerritoryNumber) 
                                    values( {reader.GetInt32(0)},'{Library.CheckEscape(reader.GetString(1))}',{reader.GetInt32(2)},{(bdId.HasValue ? $"{bdId}," : "")} '{reader.GetDateTime(4)}',1,0,'{territoryNumber}')";


                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Territory Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Territory Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    if (connSQLite.State == ConnectionState.Open)
                        connSQLite.Close();
                }

                try
                {
                    string dbZipfileName = null;
                    log.Info($"UserId - {objUserMaster.UserID}; User Started CreateDBZipFile");
                    //dbZipfileName = CreateDBZipFile(objUserMaster.UserID, strTempSqliteFilePath);
                    log.Info($"UserId - {objUserMaster.UserID}; User Completed CreateDBZipFile");

                    //System.IO.File.Delete(strTempSqliteFilePath);
                }
                catch (Exception ex)
                {
                    log.Error("MakeTrimmedDBFile  - ", ex);
                }

            }

        }
        public void MakeTrimmedDBFileFullCodeTest(UserMaster objUserMaster, DateTime dtUpdate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                dbml.Configuration.AutoDetectChangesEnabled = false;
                string strTempSqliteFilePath = string.Concat(strMainPath, "temp", objUserMaster.UserID, ".sqlite");
                DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                DateTime dt2YearOlderDate = dtCurrentUTC.AddYears(-2);
                #region Copy DRLBlank.sqlite to user.sqlite file based on
                System.IO.File.Copy(strMainPath + "DRLBlank.sqlite", strTempSqliteFilePath, true);
                #endregion

                string sqliteconnString = @"data source=" + strTempSqliteFilePath;
                string sQLconnString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();

                #region UserActivityType
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS UserActivityType",
                    "CREATE TABLE UserActivityType (Id INTEGER PRIMARY KEY, Name TEXT,DisplayOrder INTEGER, IsActive INTEGER,CreatedDate TEXT,UpdatedDate TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.UserActivityTypes.ToList()
                       .Select(u => $@"INSERT INTO UserActivityType (Id , Name ,DisplayOrder , IsActive ,CreatedDate ,UpdatedDate ) 
                                VALUES ({u.Id}, '{u.Name}','{u.DisplayOrder}',{(u.IsActive ? 1 : 0)}
                                ,'{u.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}')")
                       );
                    log.Info(string.Format("UserId - {0}; UserActivityType Completed; Total Records - {1}", objUserMaster.UserID, dbml.UserActivityTypes.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " UserActivityType  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region CustomerActivityType
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS CustomerActivityType",
                    @"CREATE TABLE CustomerActivityType (Id INTEGER PRIMARY KEY, Name TEXT
                    ,DisplayOrder INTEGER, IsActive INTEGER,CreatedDate TEXT,UpdatedDate TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.CustomerActivityTypes.ToList()
                       .Select(u => $@"INSERT INTO CustomerActivityType (Id , Name ,DisplayOrder , IsActive ,CreatedDate ,UpdatedDate ) 
                                VALUES ({u.Id}, '{u.Name}','{u.DisplayOrder}',{(u.IsActive ? 1 : 0)}
                                ,'{u.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}')")
                       );
                    log.Info(string.Format("UserId - {0}; CustomerActivityType Completed; Total Records - {1}", objUserMaster.UserID, dbml.CustomerActivityTypes.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " CustomerActivityType  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region CustomerDocumentType
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS CustomerDocumentType",
                    @"CREATE TABLE CustomerDocumentType (Id INTEGER PRIMARY KEY, Name TEXT
                    ,DisplayOrder INTEGER, IsActive INTEGER,CreatedDate TEXT,UpdatedDate TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.CustomerDocumentTypes.ToList()
                       .Select(u => $@"INSERT INTO CustomerDocumentType (Id , Name ,DisplayOrder , IsActive ,CreatedDate ,UpdatedDate ) 
                                VALUES ({u.Id}, '{u.Name}','{u.DisplayOrder}',{(u.IsActive ? 1 : 0)}
                                ,'{u.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}')")
                       );
                    log.Info(string.Format("UserId - {0}; CustomerDocumentType Completed; Total Records - {1}", objUserMaster.UserID, dbml.CustomerDocumentTypes.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " CustomerDocumentType  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region AVP Master
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS AVPMaster",
                    @"CREATE TABLE AVPMaster (AVPID INTEGER PRIMARY KEY, AVPName TEXT,UpdateDate TEXT,IsActive INTEGER, IsDeleted INTEGER)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.AVPMasters.ToList()
                       .Select(u => $@"INSERT INTO AVPMaster (AVPID , AVPName ,UpdateDate, IsActive, IsDeleted) 
                                VALUES ({u.AVPID}, '{u.AVPName}','{u.UpdateDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}', {(u.IsActive ? 1 : 0)}, {(u.IsDeleted ? 1 : 0)})
                                ")
                       );
                    log.Info(string.Format("UserId - {0}; AVP Master Completed; Total Records - {1}", objUserMaster.UserID, dbml.AVPMasters.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " AVP Master  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region BD Master
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS BDMaster",
                    @"CREATE TABLE BDMaster (BDID INTEGER PRIMARY KEY, BDName TEXT
                    ,UpdateDate TEXT,Approver INTEGER,IsActive INTEGER, IsDeleted INTEGER)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.BDMasters.ToList()
                       .Select(u => $@"INSERT INTO BDMaster (BDID , BDName ,UpdateDate,Approver, IsActive,IsDeleted) 
                                VALUES ({u.BDID}, '{u.BDName}'
                                ,'{u.UpdateDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}',{(u.Approver ? 1 : 0)}, {(u.IsActive ? 1 : 0)}, {(u.IsDeleted ? 1 : 0)})
                                ")
                       );
                    log.Info(string.Format("UserId - {0}; BDMaster Completed; Total Records - {1}", objUserMaster.UserID, dbml.BDMasters.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " BDMaster  - " + ex);
                    log.Error(ex);
                }
                #endregion

                #region Map Classification
                try
                {
                    ExecuteSQLiteInTransaction(sqliteconnString, new string[]
                    {
                    "DROP TABLE IF EXISTS MapClassification",
                    @"CREATE TABLE MapClassification (Id INTEGER PRIMARY KEY, AccountClassificationId INTEGER
                    ,IsActive INTEGER,DisplayOrder INTEGER,UpdatedDate TEXT,MapPinImageName TEXT,HexColorCode TEXT)"
                    });

                    ExecuteSQLiteInTransaction(sqliteconnString,
                       dbml.MapClassifications.ToList()
                       .Select(u => $@"INSERT INTO MapClassification (Id, AccountClassificationId, IsActive, DisplayOrder, UpdatedDate, MapPinImageName, HexColorCode) 
                                VALUES ({u.Id}, {u.AccountClassificationId}
                                ,{(u.IsActive ? 1 : 0)}, {u.DisplayOrder}
                                ,'{u.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")}'
                                ,'{Library.CheckEscape(u.MapPinImageName)}'
                                ,'{Library.CheckEscape(u.HexColorCode)}')
                                ")
                       );
                    log.Info(string.Format("UserId - {0}; MapClassification Completed; Total Records - {1}", objUserMaster.UserID, dbml.MapClassifications.Count()));
                }
                catch (Exception ex)
                {
                    log.Info("UserID - " + objUserMaster.UserID + " MapClassification  - " + ex);
                    log.Error(ex);
                }
                #endregion


                using (SQLiteConnection connSQLite = new SQLiteConnection(sqliteconnString))
                {
                    ResponseModel.Services.LoginServicePaging objLoginServicePaging = new ResponseModel.Services.LoginServicePaging();
                    int itemCount = 0;

                    #region "Get Categories"                   
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT CategoryID,CategoryName,ParentCategoryID,CategoryStatus,ImageFilePath, PromoID,LangID,Priority,UpdatedDate,ERPCategoryId FROM CategoryMaster WITH (NOLOCK) where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);
                                connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into CategoryMaster(CategoryID, CategoryName, ParentCategoryID, CategoryStatus, ImageFileName, PromoID, LangID, Priority, UpdateDate, ErpcategoryID, LocalFilePath) values ("
                                            + string.Format("{0},'{1}',{2},{3},'{4}',{5},{6},{7},'{8}',{9},'{10}')", reader.GetInt64(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt64(2), reader.GetInt32(3), Library.CheckEscape(reader.GetString(4)), reader.GetInt32(5), reader.GetInt32(6)
                                                                        , reader.GetInt32(7), reader.GetDateTime(8).ToString(Common.StatusErrorResponses.ResponseDateFormat), reader.GetInt32(9), Library.CheckEscape(reader.GetString(4)));
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }

                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Category Error - " + ex.Message.ToString());
                                log.Error(ex.Message);
                            }
                        }

                    }

                    #endregion
                    log.Info(string.Format("UserId - {0}; Category Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Brands"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT BrandIStyleID,ParentID,Status,UpdatedDate,ISNULL(ImageFilePath,'') AS ImageFilePath,BrandStyleName,LangID,Priority,PromoID,Description,IsDeleted,IsPopOrder,SortOrder FROM BrandStyleMaster with(nolock) where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and IsBrand=1 order by BrandIStyleID", connSQL);
                                connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string ImageFilePath = "";
                                        if (reader.GetString(4) != null)
                                        {
                                            ImageFilePath = Convert.ToString(!string.IsNullOrEmpty(reader.GetString(4)) ? reader.GetString(4) : "");
                                        }

                                        string Description = "";
                                        if (!reader.IsDBNull(9))
                                        {
                                            Description = reader.GetString(9);
                                        }

                                        bool isDeleted = false;
                                        if (!reader.IsDBNull(10))
                                        {
                                            isDeleted = reader.GetBoolean(10);
                                        }

                                        bool IsPopOrder = false;
                                        if (!reader.IsDBNull(11))
                                        {
                                            IsPopOrder = reader.GetBoolean(11);
                                        }

                                        int SortOrder = 0;
                                        if (!reader.IsDBNull(12))
                                        {
                                            SortOrder = reader.GetInt32(12);
                                        }

                                        string BrandStyleName = Convert.ToString(reader.GetString(5));

                                        insert.CommandText = "INSERT OR REPLACE into [BrandData]([BrandId],[CatId],[Status],[UpdateDate],[ImageFileName],[BrandName],[LanguageId],[Priority],[PromoId],[LocalFilePath],[Description],[IsDeleted],[IsPopOrder],[SortOrder]) values ("
                                            + string.Format("{0},{1},{2},'{3}','{4}','{5}',{6},{7},{8},'{9}','{10}',{11},{12},{13})", reader.GetInt64(0), reader.GetInt64(1), reader.GetInt32(2), reader.GetDateTime(3), Library.CheckEscape(ImageFilePath), Library.CheckEscape(BrandStyleName), reader.GetInt32(6)
                                                                        , reader.GetInt32(7), reader.GetInt32(8), Library.CheckEscape(ImageFilePath), Library.CheckEscape(Description), isDeleted ? 1 : 0, IsPopOrder ? 1 : 0, SortOrder);
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }

                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Brand Error - " + ex.Message.ToString());
                                log.Error(ex.Message);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Brand Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Styles"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT StyleID,StyleName,ParentID,Status,PromoID,LangID,Priority,UpdatedDate FROM StyleMaster WITH (NOLOCK) where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' order by StyleID", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string StyleName = Convert.ToString(reader.GetString(1));

                                        insert.CommandText = "INSERT OR REPLACE into StyleData(styleid, catid, status, UpdateDate, stylename, priority, languageid, promoid) values ("
                                            + string.Format("{0},{1},{2},'{3}','{4}',{5},{6},{7})", reader.GetInt64(0), reader.GetInt64(2),
                                            reader.GetInt32(3), reader.GetDateTime(7), Library.CheckEscape(StyleName), reader.GetInt32(6), reader.GetInt32(5)
                                            , reader.GetInt32(4));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();

                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Style Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Style Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "User Roles"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT RoleID, RoleName, UpdatedDate FROM RoleMaster WITH (NOLOCK) where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string RoleName = Convert.ToString(reader.GetString(1));

                                        insert.CommandText = "INSERT OR REPLACE into RoleMaster(RoleID, RoleName, UpdateDate) values("
                                            + string.Format("{0},'{1}','{2}')", reader.GetInt32(0), Library.CheckEscape(RoleName), reader.GetDateTime(2));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Role Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Role Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Users For Login"
                    List<UserMasterEntity> lstUsers = objLoginServicePaging.GetLoginUsers(objUserMaster, dtUpdate, dtCurrentUTC, true);
                    itemCount = 0;
                    if (lstUsers != null && lstUsers.Count > 0)
                    {
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                foreach (UserMasterEntity obj in lstUsers)
                                {
                                    insert.CommandText = string.Format("INSERT OR REPLACE into UserMaster(userid, Firstname, LastName, EmailID, ContactNo, Location, UserName, PIN," +
                                        "RoleID, TerritoryID, SellerRepresentativeTobaccoPermitNo, ManagerID, ImportedFrom," +
                                        "CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ZoneId, RegionId, IsExported, DefTerritoryId,BDID,AVPID,IsInActive,IsDeleted)"
                                                        + " values ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}',{8},'{9}','{10}',{11},'{12}','{13}','{14}','{15}','{16}',{17},{18},1,{19},{20},{21},{22},{23})",
                                                     obj.UserID, Library.CheckEscape(obj.FirstName), Library.CheckEscape(obj.LastName), Library.CheckEscape(obj.EmailID), Library.CheckEscape(obj.ContactNo), Library.CheckEscape(obj.Location), Library.CheckEscape(obj.UserName), Library.CheckEscape(obj.PIN),
                                                     obj.RoleID, Library.CheckEscape(obj.TerritoryID),
                                                     Library.CheckEscape(obj.SellerRepresentativeTobaccoPermitNo), obj.ManagerID, obj.ImportedFrom,
                                                     obj.CreateDate, obj.CreatedBy, obj.UpdateDate, obj.UpdatedBy,
                                                     obj.ZoneID, obj.RegionID, obj.DefTerritoryId, obj.BDID, obj.AVPID,
                                                     obj.IsInActive, obj.IsDeleted);

                                    insert.ExecuteNonQuery();
                                    itemCount++;
                                }
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Users Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; lstUsers Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get UserTaxStatement"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT DeviceUserTaxStatementID,UserID,Title,[Description],IsDeleted,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy FROM UserTaxStatement WITH (NOLOCK) where UserID=" + objUserMaster.UserID + " and UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string Title = Convert.ToString(reader.GetString(2));
                                        string Description = Convert.ToString(reader.GetString(3));

                                        insert.CommandText = "INSERT OR REPLACE into UserTaxStatement(DeviceUserTaxStatementID, UserID, Title, Description, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy) values("
                                            + string.Format("'{0}',{1},'{2}','{3}',{4},{5},'{6}','{7}','{8}','{9}')", reader.GetString(0), reader.GetInt64(1), Library.CheckEscape(Title), Library.CheckEscape(Description), 1, reader.GetBoolean(4) ? 1 : 0, reader.GetDateTime(5), reader.GetInt64(6), reader.GetDateTime(7), reader.GetInt64(8));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " lstUserTaxStatement Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; lstUserTaxStatement Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Products"
                    try
                    {
                        List<ProductMasterEntity> lstProducts = objLoginServicePaging.GetProducts(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        itemCount = 0;
                        if (lstProducts != null && lstProducts.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (ProductMasterEntity obj in lstProducts)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into ProductMaster(ProductID, ProductName, Description, Price, ImportedFrom, DistributionRecordedDate, CreatedDate," +
                                            "UpdatedDate, Status, LangID, Quantity,isDistributed, isTobbaco, ProductType, CatId, BrandId, StyleId, UOM, IsDeleted,SRCHoneySellable,SRCHoneyReturnable,SRCCanIOrder" +
                                            ",CustomerID)"
                                                            + " values ({0},'{1}','{2}',{3},'{4}','{5}','{6}','{7}',{8},{9},1,0,{10},{11},{12},{13},{14},'{15}',{16},{17},{18},{19},'{20}')",
                                                         obj.ProductID, Library.CheckEscape(obj.ProductName), Library.CheckEscape(obj.Description), obj.Price, obj.ImportedFrom,
                                                         obj.DistributionDateTime, obj.CreatedDateTime, obj.UpdateDate,
                                                         obj.status, obj.LangID, ((obj.IsTobbacoProduct != null && obj.IsTobbacoProduct.Value) ? 1 : 0), (obj.IsPromotional ? 1 : 0), obj.CatID,
                                                         obj.BrandID, obj.StyleID, Library.CheckEscape(obj.UOM), obj.IsDeleted, ((obj.SRCHoneySellable == false) ? 0 : 1),
                                                         ((obj.SRCHoneyReturnable == false) ? 0 : 1), ((obj.SRCCanIOrder == false) ? 0 : 1), obj.CustomerID
                                                         );

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Products Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Products Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Products Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Product Document"
                    try
                    {
                        List<ProductDocumentConcateEntity> lstProductDocuments = objLoginServicePaging.GetProductAddionalDocumentLogin(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        itemCount = 0;
                        if (lstProductDocuments != null && lstProductDocuments.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (ProductDocumentConcateEntity obj in lstProductDocuments)
                                    {
                                        using (SQLiteCommand delCommand = new SQLiteCommand(connSQLite))
                                        {
                                            delCommand.CommandText = string.Format("DELETE FROM ProductAdditionalDocument WHERE ProductID = {0}", obj.ProductID);
                                            delCommand.ExecuteNonQuery();
                                        }

                                        insert.CommandText = string.Format("INSERT OR REPLACE into ProductAdditionalDocument(ProductAdditionalDocumentID, ProductID, DocumentFileName, ImportedFrom, DocumentType," +
                                                     "LangID, Priority, UpdatedDate, LocalFilePath, Status)"
                                                            + " values ('{0}',{1},'{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}')",
                                                         obj.ProductAdditionalDocumentID, obj.ProductID, Library.CheckEscape(obj.DocumentFileName), obj.ImportedFrom,
                                                         Library.CheckEscape(obj.DocumentType), obj.LangID, obj.Priority, obj.UpdatedDate,
                                                          Library.CheckEscape(obj.DocumentFileName), obj.Status);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Products Documents Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Products Documents Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Products Documents Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "States"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT StateID,StateCode,TaxStatement,UpdateDate FROM StateMaster WITH (NOLOCK) where  UpdateDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string StateName = !Convert.IsDBNull(reader[1]) ? Convert.ToString(reader.GetString(1)) : "";
                                        string TaxStatement = !Convert.IsDBNull(reader[2]) ? Convert.ToString(reader.GetString(2)) : "";

                                        insert.CommandText = "INSERT OR REPLACE into StateMaster(StateName, StateID, CustomStatement, UpdateDate) values ("
                                            + string.Format("'{0}',{1},'{2}','{3}')", Library.CheckEscape(StateName), reader.GetInt32(0), TaxStatement, reader.GetDateTime(3));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " States Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; States Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "City Master"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT CityID,CityName,StateID,UpdateDate FROM CityMaster WITH (NOLOCK) where UpdateDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into CityMaster(CityID, CityName, StateId, UpdateDate) values ("
                                            + string.Format("{0},'{1}',{2},'{3}')", reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2), reader.GetDateTime(3));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " City Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; City Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Zones"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT ZoneID,ZoneName,UpdateDate,AVPID FROM ZoneMaster WITH (NOLOCK) where [IsActive] = 1 AND [IsDeleted] = 0 AND UpdateDate > '"
                                    + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    int? avpId;
                                    while (reader.Read())
                                    {
                                        // Handle NULL for AVPID when reading
                                        avpId = reader.IsDBNull(reader.GetOrdinal("AVPID"))
                                                     ? (int?)null
                                                     : reader.GetInt32(reader.GetOrdinal("AVPID"));

                                        insert.CommandText = $@"INSERT OR REPLACE into ZoneMaster(ZoneID, ZoneName, UpdateDate,{(avpId.HasValue ? "AVPID," : "")} IsActive,IsDeleted) 
                                        values ({reader.GetInt32(0)},'{Library.CheckEscape(reader.GetString(1))}','{reader.GetDateTime(2)}'
                                        ,{(avpId.HasValue ? $"{avpId}," : "")} 1,0)";

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Zone Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Zone Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Regions"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT RegionID,Regioname,ZoneID,UpdateDate FROM RegionMaster WITH (NOLOCK) WHERE [IsActive] = 1 AND [IsDeleted] = 0 AND UpdateDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into RegionMaster(RegionID, Regioname, ZoneID, UpdateDate) values("
                                            + string.Format("{0},'{1}',{2},'{3}')", reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2), reader.GetDateTime(3));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Regions Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Regions Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Territory Master"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT TerritoryID, TerritoryName, RegionID,BDID, UpdateDate FROM TerritoryMaster WITH (NOLOCK) WHERE [IsActive] = 1 AND [IsDeleted] = 0"
                                    , connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    int? bdId;
                                    while (reader.Read())
                                    {
                                        string territoryNumber = Library.CheckEscape(reader.GetString(1).ToString());

                                        if (!String.IsNullOrEmpty(territoryNumber))
                                        {
                                            if (territoryNumber.Contains("Territory"))
                                            {
                                                territoryNumber = territoryNumber.Remove(0, 9);
                                                territoryNumber = territoryNumber.Trim();

                                            }
                                        }
                                        // Handle NULL for AVPID when reading
                                        bdId = reader.IsDBNull(reader.GetOrdinal("BDID"))
                                                     ? (int?)null
                                                     : reader.GetInt32(reader.GetOrdinal("BDID"));

                                        insert.CommandText = $@"INSERT OR REPLACE into TerritoryMaster(TerritoryID, TerritoryName, RegionID,{(bdId.HasValue ? "BDID," : "")} UpdateDate, IsActive, IsDeleted, TerritoryNumber) 
                                    values( {reader.GetInt32(0)},'{Library.CheckEscape(reader.GetString(1))}',{reader.GetInt32(2)},{(bdId.HasValue ? $"{bdId}," : "")} '{reader.GetDateTime(4)}',1,0,'{territoryNumber}')";


                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Territory Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }

                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Territory Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customers"
                    List<CustomerMasterEntity> lstCustomer = null;
                    try
                    {
                        itemCount = 0;
                        lstCustomer = objLoginServicePaging.GetCustomers(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstCustomer != null && lstCustomer.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerMasterEntity objCustomer in lstCustomer)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into CustomerMaster(CustomerID, CustomerName, AccountType, DistributorID," +
                                       " AccountResponsibility, Fax, Phone, EmailID, Team, TerritoryID," +
                                       " Broker, AssociaatedInternalSalesGuy, AccountClassification," +
                                       " Buyer, StoreCount, SupplyChainID, ManagerName, GeneralComments, ImportedFrom, DeviceCustomerID," +
                                       " IsExported, PhysicalAddress, PhysicalAddressCityID, PhysicalAddressStateID," +
                                       " PhysicalAddressZipCode, MailingAddress, MailingAddressCityID, MailingAddressStateID, MailingAddressZipID, ShippingAddress," +
                                       " ShippingAddressCityID, ShippingAddressStateID, ShippingAddressZipCode, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, RegionId, ZoneId, CreatePermanent," +
                                       " CustomerNumber, CopiedFields, Rank, isDeleted, Latitude, Longitude, YTD_CurrentYear, YTD_LastYear, YTD_CasesCurrentYear, YTD_CasesLastYear," +
                                       " PercentVarianceYTD, PercentVarianceMTD, AssignUserId, StateTobaccoLicense, RetailerLicense, RetailerSalesTaxCertificate, TaxStatement," +
                                       " ContactName,ContactRole,ContactEmail,ContactPhone,LastCallActivityDate,Cslyr,Target,Csytd,CSNeeded,Qualified,EarnedPoints," +
                                       " BonusPoints,NetPoints,NeededPoint,BuyType,TradeType,KeyAccountManagerName,VripOrTravel,VripYear,TravelYear," +
                                       " IsParent,Parent,Awards,Next,City,State,Rebate,PayerName,ParentName,ActivityComment,IsAssociatedCustomer,ActivityCreator,OrderDeliveryWeekDays)"
                                       + " values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                       + "'{10}','{11}','{12}','{13}','{14}',{15},'{16}','{17}','{18}','{19}',"
                                       + "{20},'{21}','{22}',{23},'{24}','{25}','{26}',{27},'{28}','{29}',"
                                       + "'{30}',{31},'{32}','{33}','{34}','{35}','{36}',{37},{38},{39},"
                                       + "'{40}',{41},'{42}',{43},'{44}','{45}','{46}','{47}','{48}','{49}',"
                                       + "'{50}','{51}','{52}','{53}','{54}','{55}','{56}',"
                                       + "'{57}','{58}','{59}','{60}', '{61}', {62}, {63}, {64},{65},'{66}',{67},{68},{69},"
                                       + "{70},'{71}','{72}','{73}','{74}','{75}','{76}','{77}','{78}',"
                                       + "'{79}','{80}','{81}','{82}','{83}','{84}','{85}','{86}','{87}','{88}','{89}')",
                                       objCustomer.CustomerID, Library.CheckEscape(objCustomer.CustomerName), objCustomer.AccountType, Library.CheckEscape(objCustomer.DistributorID), Library.CheckEscape(objCustomer.AccountResponsibility), objCustomer.Fax, Library.CheckEscape(objCustomer.Phone), Library.CheckEscape(objCustomer.EmailID), objCustomer.Team, objCustomer.TerritoryID,
                                       Library.CheckEscape(objCustomer.Broker), objCustomer.AssociatedInternalSalesGuy, objCustomer.AccountClassification, Library.CheckEscape(objCustomer.Buyer), objCustomer.StoreCount, objCustomer.SupplyChainID, Library.CheckEscape(objCustomer.ManagerName), Library.CheckEscape(objCustomer.NoteDescription), objCustomer.ImportedFrom, Library.CheckEscape(objCustomer.DeviceCustomerID),
                                       1, Library.CheckEscape(objCustomer.PhysicalAddress), Library.CheckEscape(objCustomer.PhysicalAddressCityID), objCustomer.PhysicalAddressStateID, Library.CheckEscape(objCustomer.PhysicalAddressZipCode), Library.CheckEscape(objCustomer.MailingAddress), Library.CheckEscape(objCustomer.MailingAddressCityID), objCustomer.MailingAddressStateID, Library.CheckEscape(objCustomer.MailingAddressZipCode), Library.CheckEscape(objCustomer.ShippingAddress),
                                       Library.CheckEscape(objCustomer.ShippingAddressCityID), objCustomer.ShippingAddressStateID, Library.CheckEscape(objCustomer.ShippingAddressZipCode), objCustomer.CreateDate, objCustomer.CreatedBy, objCustomer.Updatedate, objCustomer.UpdatedBy, objCustomer.RegionID, objCustomer.ZoneID,
                                       (objCustomer.IsCreatePermanent == null ? 0 : (objCustomer.IsCreatePermanent == true ? 1 : 0)), objCustomer.CustomerNumber, 0, objCustomer.ranking, (objCustomer.deleted == null ? 0 : (objCustomer.deleted == true ? 1 : 0)), objCustomer.Latitude, objCustomer.Longitude, objCustomer.YTDCurrentYear, objCustomer.YTDCasesLastYear, objCustomer.YTDCasesCurrentYear, objCustomer.YTDCasesLastYear,
                                       objCustomer.VarianceYTD, objCustomer.VarianceMTD, objCustomer.AssignUserId, Library.CheckEscape(objCustomer.StateTobaccoLicense), Library.CheckEscape(objCustomer.RetailerLicense), Library.CheckEscape(objCustomer.RetailerSalesTaxCertificate), Library.CheckEscape(objCustomer.TaxStatement),
                                       Library.CheckEscape(objCustomer.ContactName), Library.CheckEscape(objCustomer.ContactRole), Library.CheckEscape(objCustomer.ContactEmail), Library.CheckEscape(objCustomer.ContactPhone), objCustomer.LastCallActivityDate,
                                        objCustomer.Cslyr ?? 0, objCustomer.Target ?? 0, objCustomer.Csytd ?? 0, objCustomer.CSNeeded ?? 0, string.IsNullOrEmpty(objCustomer.Qualified) ? "" : objCustomer.Qualified, objCustomer.EarnedPoints ?? 0, objCustomer.BonusPoints ?? 0,
                                        objCustomer.NetPoints ?? 0, objCustomer.NeededPoint ?? 0, string.IsNullOrEmpty(objCustomer.BuyType) ? "" : objCustomer.BuyType, string.IsNullOrEmpty(objCustomer.TradeType) ? "" : objCustomer.TradeType, string.IsNullOrEmpty(objCustomer.KeyAccountManagerName) ? "" : objCustomer.KeyAccountManagerName,
                                        (objCustomer.VripOrTravel == null ? 0 : (objCustomer.VripOrTravel == true ? 1 : 0)), string.IsNullOrEmpty(objCustomer.VripYear) ? "" : objCustomer.VripYear, string.IsNullOrEmpty(objCustomer.TravelYear) ? "" : objCustomer.TravelYear,
                                        (objCustomer.IsParent == true ? 1 : 0), objCustomer.Parent, string.IsNullOrEmpty(objCustomer.Awards) ? "" : objCustomer.Awards, string.IsNullOrEmpty(objCustomer.Next) ? "" : objCustomer.Next, string.IsNullOrEmpty(objCustomer.City) ? "" : objCustomer.City,
                                        string.IsNullOrEmpty(objCustomer.State) ? "" : objCustomer.State, objCustomer.Rebate ?? 0,
                                        Library.CheckEscape(objCustomer.PayerName), Library.CheckEscape(objCustomer.ParentName),
                                        Library.CheckEscape(objCustomer.ActivityComment), (objCustomer.IsAssociatedCustomer ? 1 : 0),
                                        Library.CheckEscape(objCustomer.ActivityCreator), Library.CheckEscape(objCustomer.OrderDeliveryWeekDays)
                                        );  //Added Isparent & parent fields data in sqlite file
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    log.Info(string.Format("Command text error : " + insert.CommandText));
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Customers Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }

                        }
                        else
                        {
                            log.Info("UserID - " + objUserMaster.UserID + " Customer not found for this user");
                        }

                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Customers Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; CustomerMaster Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customer Additional Document"
                    try
                    {
                        List<CustomerDocumentEntity> CustomerDocs = objLoginServicePaging.GetCustomerDocsLogin(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        itemCount = 0;
                        if (CustomerDocs != null && CustomerDocs.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerDocumentEntity objCustomerDocument in CustomerDocs)
                                    {
                                        using (SQLiteCommand delCommand = new SQLiteCommand(connSQLite))
                                        {
                                            delCommand.CommandText = string.Format("DELETE FROM CustomerDocument WHERE CustomerDocumentID = {0}", objCustomerDocument.CustomerDocumentID);
                                            delCommand.ExecuteNonQuery();
                                        }

                                        insert.CommandText = string.Format("INSERT OR REPLACE INTO CustomerDocument(CustomerDocumentID, CustomerID, OriginalFileName, CustomerDocumentName, ImportedFrom," +
                                                   " IsExported, CreateDateTime, UpdateDateTime, CustomerDocDesc, CustomerDocType, DeviceDocID, IsDelete,IsPublishedToChild)" // added ne field IsPublishedToChild
                                                   + "values ({0},{1},'{2}','{3}',0,1,'{4}','{5}','{6}','{7}','{8}',{9},'{10}')",
                                                   objCustomerDocument.CustomerDocumentID, objCustomerDocument.CustomerID, objCustomerDocument.OriginalFileName,
                                                   objCustomerDocument.CustomerDocumentName, objCustomerDocument.ResponseCreateDateTime, objCustomerDocument.ResponseUpdateDateTime, Library.CheckEscape(objCustomerDocument.Description), objCustomerDocument.DocumentType,
                                                   objCustomerDocument.DeviceDocumentID, objCustomerDocument.IsDelete, objCustomerDocument.IsPublishedToChild);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Customer Documents Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Customer Documents Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; CustomerDocument Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Contacts"
                    try
                    {
                        itemCount = 0;
                        List<ContactMasterEntity> lstContact = objLoginServicePaging.GetContacts(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstContact != null && lstContact.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (ContactMasterEntity objContact in lstContact)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into ContactMaster(ContactID, DeviceContactID,"
                                        + "DeviceCustomerID, ImportedFrom, IsExported, IsDeleted,"
                                        + "CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ContactName, "
                                        + "ContactRole, ContactEmail,ContactPhone,ContactFax,RankID,PositionID,FirstName,LastName,ContactCellPhone,ContactNote)"
                                        + " values ({0}, '{1}', '{2}', '{3}', {4}, {5}, '{6}', '{7}', '{8}', '{9}', '{10}', '{11}',"
                                        + " '{12}', '{13}', '{14}', {15}, {16}, '{17}', '{18}', '{19}', '{20}')",
                                        objContact.ContactID, Library.CheckEscape(objContact.DeviceContactID),
                                        string.IsNullOrEmpty(objContact.DeviceCustomerID) ? objContact.CustomerID.ToString() : objContact.DeviceCustomerID, objContact.ImportedFrom, 1,
                                        (objContact.IsDeleted == true ? 1 : 0),
                                        objContact.CreateDate, objContact.CreatedBy, objContact.Updatedate,
                                        objContact.UpdatedBy, Library.CheckEscape(objContact.ContactName), Library.CheckEscape(objContact.ContactRole),
                                        Library.CheckEscape(objContact.ContactEmail), Library.CheckEscape(objContact.ContactPhone), Library.CheckEscape(objContact.ContactFax), objContact.RankID, objContact.PositionID,
                                        Library.CheckEscape(objContact.FirstName), Library.CheckEscape(objContact.LastName),
                                        Library.CheckEscape(objContact.ContactCellPhone), Library.CheckEscape(objContact.ContactNote));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Contacts Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Contacts Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; ContactMaster Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customer Distributors"
                    try
                    {
                        itemCount = 0;
                        List<CustomerDistributorEntity> lstCustomerDistributor = objLoginServicePaging.GetCustomerDistributor(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstCustomerDistributor != null && lstCustomerDistributor.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerDistributorEntity objCustomerDistributor in lstCustomerDistributor)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into CustomerDistributor(CustomerDistributorID,DistributorID, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy,DeviceCustomerID,DistributorPriority)"
                                        + "values ({0},{1},1,{2},'{3}',{4},'{5}',{6},'{7}',{8})",
                                        objCustomerDistributor.CustomerDistributorID, objCustomerDistributor.DistributorID, (objCustomerDistributor.IsDeleted == null ? 0 : (objCustomerDistributor.IsDeleted == true ? 1 : 0))
                                        , objCustomerDistributor.CreatedDate, objCustomerDistributor.CreatedBy, string.IsNullOrEmpty(objCustomerDistributor.UpdatedDate) ? "" : objCustomerDistributor.UpdatedDate
                                        , objCustomerDistributor.UpdatedBy, string.IsNullOrEmpty(objCustomerDistributor.DeviceCustomerID) ? "" : objCustomerDistributor.DeviceCustomerID, objCustomerDistributor.DistributorPriority);//added DistributorPriority column 
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " CustomerDistributors Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " CustomerDistributors Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; CustomerDistributor Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Orders"
                    try
                    {
                        itemCount = 0;
                        List<OrderMasterEntity> lstOrderMasters = objLoginServicePaging.GetOrders(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstOrderMasters != null && lstOrderMasters.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (OrderMasterEntity objOrder in lstOrderMasters)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into OrderMaster(OrderID, CustomerID, CustomerDistributorID, DeviceOrderID, DeviceCustomerID, SalesType, ImportedFrom, IsExported, OrderAddress, OrderCityId," +
                                        " OrderZipCode, RetailerLicense, RetailerSalesTaxCertificate, RepublicSalesRepository, CustomStatement, CustomerShippingCityID, CustomerShippingZipCode, PrebookShipDate, CustomerSignatureFileName, CustomerComment," +
                                        " EmailRecipients, IsOrderEmailSent, IsOrderConfirmed, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ZoneId, RegionId, TerritoryId," +
                                        " OrderMasterSellerRepTobacco, OrderMasterSellerName, CustomerName, DeviceDistId, StateTobaccoLicence, GrandTotal, CustomerShippingStateID, OrderDate, InvoiceNumber, CustomerParentID," +
                                        " OrderStateID, OpenOrderStatus, PrintName, PurchaseOrderNumber, IsVoided, [IsDownload],TransactionId,TransactionStatus,TenderID,AuthResultCode,ReceiptNumber," +
                                        "CreatedAt,CardBrand,CCLastFourDigit, ShippingCompany, TrackingNumber, TrackingURL,RetailDistributorNumber)"
                                        + "values ({0},{1},{2},'{3}','{4}','{5}',{6},{7},'{8}','{9}',"
                                        + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}',"
                                        + "'{20}',{21},{22},'{23}','{24}','{25}','{26}',{27},{28},{29},"
                                        + "'{30}','{31}','{32}','{33}','{34}','{35}',{36},'{37}','{38}',{39},"
                                        + "{40},{41},'{42}','{43}',{44},{45},'{46}','{47}','{48}','{49}','{50}','{51}','{52}','{53}', '{54}','{55}','{56}','{57}')",
                                        objOrder.OrderID, objOrder.CustomerID, objOrder.CustomerDistributorID, objOrder.DeviceOrderID, objOrder.DeviceCustomerID, objOrder.SalesType, 0, 1, Library.CheckEscape(objOrder.OrderAddress), Library.CheckEscape(objOrder.OrderCityID),
                                        Library.CheckEscape(objOrder.OrderZipCode), Library.CheckEscape(objOrder.RetailerLicense), Library.CheckEscape(objOrder.RetailerSalesTaxCertificate), Library.CheckEscape(objOrder.RepublicSalesRepository), Library.CheckEscape(objOrder.CustomStatement), Library.CheckEscape(objOrder.CustomerShippingCityID), Library.CheckEscape(objOrder.CustomerShippingZipCode), objOrder.PrebookShipDate, Library.CheckEscape(objOrder.CustomerSignatureFileName), Library.CheckEscape(objOrder.CustomerComment),
                                        objOrder.EmailRecipients, (objOrder.IsOrderEmailSent == true ? 1 : 0), (objOrder.IsOrderConfirmed == true ? 1 : 0), objOrder.CreateDate, objOrder.CreatedBy, objOrder.UpdateDate, objOrder.UpdatedBy, objOrder.ZoneID, objOrder.RegionID, objOrder.TerritoryID,
                                        Library.CheckEscape(objOrder.SellerRepTobaccoPermitNo), Library.CheckEscape(objOrder.SellerName), Library.CheckEscape(objOrder.CustomerName), Library.CheckEscape(objOrder.DeviceDistributorID), Library.CheckEscape(objOrder.StateTobaccoLicense), objOrder.GrandTotal, (objOrder.CustomerShippingStateID == null ? 0 : objOrder.CustomerShippingStateID), objOrder.OrderDate, Library.CheckEscape(objOrder.InvoiceNumber), objOrder.CustomerParentID,
                                        (objOrder.OrderStateID == null ? 0 : objOrder.OrderStateID), (objOrder.OpenOrderstatus == null ? 0 : (objOrder.OpenOrderstatus == true ? 1 : 0)), Library.CheckEscape(objOrder.PrintName), Library.CheckEscape(objOrder.PurchaseOrderNumber), objOrder.IsVoided, 0, Library.CheckEscape(objOrder.TransactionId), Library.CheckEscape(objOrder.TransactionStatus), Library.CheckEscape(objOrder.TenderID), Library.CheckEscape(objOrder.AuthResultCode), Library.CheckEscape(objOrder.ReceiptNumber), objOrder.CreatedAt, Library.CheckEscape(objOrder.CardBrand), Library.CheckEscape(objOrder.CCLastFourDigit), Library.CheckEscape(objOrder.ShippingCompany), Library.CheckEscape(objOrder.TrackingNumber), Library.CheckEscape(objOrder.TrackingURL), Library.CheckEscape(objOrder.RetailDistributorNumber));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Orders Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Orders Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Orders Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Order Details"
                    try
                    {
                        itemCount = 0;
                        List<OrderDetailsEntity> lstOrderDetails = objLoginServicePaging.GetOrdersDetails(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstOrderDetails != null && lstOrderDetails.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (OrderDetailsEntity objOrderDetails in lstOrderDetails)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into OrderDetail(OrderDetailId, OrderId, CategoryId, CategoryName, BrandId, BrandName, StyleId, StyleName,"
                                        + "ProductId, ProductName, isTobbaco, ProductDescription, Quantity, Price, CreatedDate, UpdatedDate, Unit,"
                                        + "Total, DeviceOrderID, CreditRequest)"
                                        + "values ({0},{1},{2},NULL,{3},NULL,{4},NULL,{5},NULL,"
                                        + "NULL,NULL,{6},{7},'{8}','{9}','{10}',0,'{11}','{12}')",
                                         objOrderDetails.OrderDetailID, objOrderDetails.OrderId, objOrderDetails.CategoryID, objOrderDetails.BrandIStyleID, objOrderDetails.StyleID
                                         , objOrderDetails.ProductID, objOrderDetails.Quantity, objOrderDetails.Price, objOrderDetails.CreateDate, objOrderDetails.UpdateDate,
                                         Library.CheckEscape(objOrderDetails.Units), objOrderDetails.DeviceOrderId, objOrderDetails.CreditRequest);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Order Details Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Order Details Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Order Details Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Get Call Activity"
                    try
                    {
                        itemCount = 0;
                        // AK updated function to add 2 columns for total car sales and grand total in sqlite file. dt 19-9-2021
                        List<CallActivityEntity> lstCallActivity = objLoginServicePaging.GetCallActivity(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstCallActivity != null && lstCallActivity.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                string strSQliteCommandtext = "";
                                try
                                {
                                    foreach (CallActivityEntity objCallActivity in lstCallActivity)
                                    {
                                        if (objCallActivity.ConsumerActivationEngagement != null)
                                        {
                                            strSQliteCommandtext = string.Format("INSERT OR REPLACE into CallActivityList(CallActivityID, CustomerID, UserID, ActivityType, Objective, Result, Comments, CreatedDate,"
                                            + "UpdateDate, CallDate, OrderID, SalesPerson, GratisProduct, CallActivityDeviceID, IsExported, isDeleted, CustomerIDERP, Hours,"
                                            + "TerritoryID, TerritoryName, IsVoided, WholesaleInvoiceFilePath,[IsDownload],[IsVoidedSync],CarSaleSold,GrandTotal,ConsumerActivationEngagement" +
                                            ",MarketsVisited,CallsMadeVsGoal,NewCustomerAcquisitions,KeyWinsSummary,ChallengesAndFeedback,NextCyclePlan,NextWeekPlan)"
                                            + "values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                            + "'{10}',NULL,'{11}','{12}',1,{13},'CustomerIDERP','{14}',{15},'{16}',{17},'{18}',{19},{20},'{21}',{22},'{23}','{24}','{25}','{26}','{27}','{28}','{29}','{30}')",
                                             objCallActivity.CallActivityID, objCallActivity.CustomerDeviceId, objCallActivity.UserID, Library.CheckEscape(objCallActivity.ActivityType), Library.CheckEscape(objCallActivity.Objective)
                                             , Library.CheckEscape(objCallActivity.Result), Library.CheckEscape(objCallActivity.Comments), objCallActivity.CreateDate
                                               , objCallActivity.UpdateDate, objCallActivity.CallDate, objCallActivity.OrderDeviceID, Library.CheckEscape(objCallActivity.GratisProductUsed)
                                               , objCallActivity.DeviceCallActivityID, (objCallActivity.IsDeleted == null ? 0 : (objCallActivity.IsDeleted == true ? 1 : 0))
                                               , objCallActivity.Hours, string.IsNullOrWhiteSpace(objCallActivity.TerritoryId) ? "0" : objCallActivity.TerritoryId, objCallActivity.TerritoryName, objCallActivity.IsVoided, objCallActivity.WholesaleInvoiceFilePath, 0, 1,
                                                 objCallActivity.CarSalesSold, objCallActivity.Amount, objCallActivity.ConsumerActivationEngagement.ToString(),
                                                Library.CheckEscape(objCallActivity?.MarketsVisited),
                                                Library.CheckEscape(objCallActivity?.CallsMadeVsGoal),
                                                Library.CheckEscape(objCallActivity?.NewCustomerAcquisitions),
                                                Library.CheckEscape(objCallActivity?.KeyWinsSummary),
                                                Library.CheckEscape(objCallActivity?.ChallengesAndFeedback),
                                                Library.CheckEscape(objCallActivity?.NextCyclePlan),
                                                Library.CheckEscape(objCallActivity?.NextWeekPlan));
                                        }
                                        else
                                        {
                                            strSQliteCommandtext = string.Format("INSERT OR REPLACE into CallActivityList(CallActivityID, CustomerID, UserID, ActivityType, Objective, Result, Comments, CreatedDate,"
                                            + "UpdateDate, CallDate, OrderID, SalesPerson, GratisProduct, CallActivityDeviceID, IsExported, isDeleted, CustomerIDERP, Hours,"
                                            + "TerritoryID, TerritoryName, IsVoided, WholesaleInvoiceFilePath,[IsDownload],[IsVoidedSync],CarSaleSold,GrandTotal" +
                                            ",MarketsVisited,CallsMadeVsGoal,NewCustomerAcquisitions,KeyWinsSummary,ChallengesAndFeedback,NextCyclePlan,NextWeekPlan)"
                                            + "values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                            + "'{10}',NULL,'{11}','{12}',1,{13},'CustomerIDERP','{14}',{15},'{16}',{17},'{18}',{19},{20},'{21}',{22},'{23}','{24}','{25}','{26}','{27}','{28}','{29}')",
                                            objCallActivity.CallActivityID, objCallActivity.CustomerDeviceId, objCallActivity.UserID, Library.CheckEscape(objCallActivity.ActivityType), Library.CheckEscape(objCallActivity.Objective)
                                            , Library.CheckEscape(objCallActivity.Result), Library.CheckEscape(objCallActivity.Comments), objCallActivity.CreateDate
                                            , objCallActivity.UpdateDate, objCallActivity.CallDate, objCallActivity.OrderDeviceID, Library.CheckEscape(objCallActivity.GratisProductUsed)
                                            , objCallActivity.DeviceCallActivityID, (objCallActivity.IsDeleted == null ? 0 : (objCallActivity.IsDeleted == true ? 1 : 0))
                                            , objCallActivity.Hours, string.IsNullOrWhiteSpace(objCallActivity.TerritoryId) ? "0" : objCallActivity.TerritoryId, objCallActivity.TerritoryName, objCallActivity.IsVoided, objCallActivity.WholesaleInvoiceFilePath, 0, 1,
                                            objCallActivity.CarSalesSold, objCallActivity.Amount,
                                            Library.CheckEscape(objCallActivity?.MarketsVisited),
                                            Library.CheckEscape(objCallActivity?.CallsMadeVsGoal),
                                            Library.CheckEscape(objCallActivity?.NewCustomerAcquisitions),
                                            Library.CheckEscape(objCallActivity?.KeyWinsSummary),
                                            Library.CheckEscape(objCallActivity?.ChallengesAndFeedback),
                                            Library.CheckEscape(objCallActivity?.NextCyclePlan),
                                            Library.CheckEscape(objCallActivity?.NextWeekPlan));
                                        }
                                        insert.CommandText = strSQliteCommandtext;
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Call Activity Error - SQL: " + strSQliteCommandtext);
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Call Activity Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; CallActivityList Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Schedule Routes"
                    try
                    {
                        itemCount = 0;
                        List<ScheduleRoutesEntity> lstSchedules = objLoginServicePaging.GetScheduleRoutesLogin(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstSchedules != null && lstSchedules.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (ScheduleRoutesEntity objScheduleRoutes in lstSchedules)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into ScheduledRoutes(RouteName, StreetName, RouteId, StartDate, EndDate, UpdatedDate, UserId, Longitude, Latitude,"
                                        + "Zipcode, AddressName, RouteType, CityId, RouteBrief, HouseNo, City, StateProvinceRegion, Country, IsExported, CreatedDate, CreatedBy, ImportedFrom,"
                                        + "UpdatedBy, CustomerId, DeviceRouteId, IsDeleted, idAssignToTSM)"
                                        + "values ('{0}','{1}',{2},'{3}','{4}','{5}',{6},'{7}','{8}','{9}',"
                                        + "'{10}','{11}',0,'{12}','{13}','{14}',NULL,NULL,1,'{15}',"
                                        + "'{16}','0','{17}',0,'{18}',{19},{20})",
                                        Library.CheckEscape(objScheduleRoutes.RouteName), Library.CheckEscape(objScheduleRoutes.StreetName), objScheduleRoutes.RouteID, objScheduleRoutes.StartDate
                                        , objScheduleRoutes.EndDate, objScheduleRoutes.UpdateDate
                                        , objScheduleRoutes.UserID, objScheduleRoutes.Longitude, objScheduleRoutes.Latitude, Library.CheckEscape(objScheduleRoutes.ZipCode)
                                        , Library.CheckEscape(objScheduleRoutes.AddressName), Library.CheckEscape(objScheduleRoutes.RouteType), Library.CheckEscape(objScheduleRoutes.RouteDescription)
                                        , Library.CheckEscape(objScheduleRoutes.HouseNumber), Library.CheckEscape(objScheduleRoutes.CityID), objScheduleRoutes.CreatedDate, objScheduleRoutes.UserID,
                                        objScheduleRoutes.UserID, objScheduleRoutes.DeviceRouteID, (objScheduleRoutes.IsDeleted == null ? 0 : (objScheduleRoutes.IsDeleted == true ? 1 : 0)), objScheduleRoutes.AssignTSMID);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Schedule Routes Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Schedule Routes Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Schedule Routes Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Route Station"
                    itemCount = 0;
                    List<RouteStationEntity> lstRouteStation = objLoginServicePaging.GetRouteStations(objUserMaster, dt2YearOlderDate, dtCurrentUTC);
                    if (lstRouteStation != null && lstRouteStation.Count > 0)
                    {
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();

                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                foreach (RouteStationEntity objRoute in lstRouteStation)
                                {
                                    insert.CommandText = string.Format("INSERT OR REPLACE into RouteStations(UserId, RouteStationId, RouteId, CustomerId, DeviceRouteId) "
                                    + "values ({0},{1},{2},{3},'{4}')",
                                    objRoute.UserID, objRoute.RouteStationID, objRoute.RouteId, objRoute.CustomerID, objRoute.DeviceRouteId);

                                    insert.ExecuteNonQuery();
                                    itemCount++;
                                }
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Route Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Route Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customer Product"
                    try
                    {
                        itemCount = 0;
                        List<CustomerProductEntity> lstCustomerproducts = objLoginServicePaging.GetCustomerProduct(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstCustomerproducts != null && lstCustomerproducts.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerProductEntity objCustomerProduct in lstCustomerproducts)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into ProductDistribution(ID, ProductId, DistributionDate, CustomerId, CustomerProductID, UpdateDate, isExported, IsDeleted)"
                                                            + "values ({0},{1},'{2}',{3},'{4}','{5}',1,{6})",
                                                            objCustomerProduct.CustomerProductID, objCustomerProduct.ProductID, objCustomerProduct.LastDistributionRecordDate, objCustomerProduct.CustomerID,
                                                            objCustomerProduct.CustomerProductID, objCustomerProduct.UpdateDate, objCustomerProduct.IsDeleted);
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Customer Products Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Customer Products Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Customer Product Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Supply Chain"
                    try
                    {
                        itemCount = 0;
                        List<SupplyChainEntity> lstSupplyChain = objLoginServicePaging.GetSupplyChainData(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstSupplyChain != null && lstSupplyChain.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (SupplyChainEntity objSupply in lstSupplyChain)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into SupplyChain(supplychainid, customerid, customerparentid, customername, createdate, updatedate, distributorid)"
                                        + "values ({0},{1},{2},'{3}','{4}','{5}','{6}')",
                                         objSupply.SupplyChainID, objSupply.CustomerID, objSupply.CustomerParentID, Library.CheckEscape(objSupply.CustomerName)
                                           , objSupply.CreateDate, objSupply.UpdateDate, Library.CheckEscape(objSupply.DistributorID));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Supply Chain Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Supply Chain Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Supply Chain Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Account Classification"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT AccountClassificationID,AccountClassificationName,CustomerType FROM AccountClassificationTypeMaster where UpdateDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdateDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into Classification(AccountClassificationId, AccountClassificationName, CustomerType) values("
                                            + string.Format("{0},'{1}',{2})", reader.GetInt64(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " Account Classification Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Account Classification Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Distributor Master"
                    try
                    {
                        itemCount = 0;
                        List<DistributorCustomerMasterEntity> lstDistributor = objLoginServicePaging.GetDistributorCustomerData(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstDistributor != null && lstDistributor.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (DistributorCustomerMasterEntity objDistributor in lstDistributor)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into DistributorMaster(CustomerID, CustomerName, AccountType, DistributorID, AccountResponsibility, Fax, Phone, EmailID, Team, TerritoryID,"
                                       + " Broker, AssociaatedInternalSalesGuy, AccountClassification, Buyer, ContactName, ContactRole, ContactEmail, ContactPhone, StoreCount, SupplyChainID,"
                                       + " ManagerName, GeneralComments, ImportedFrom, DeviceCustomerID, IsExported, PhysicalAddress, PhysicalAddressCityID, PhysicalAddressStateID, PhysicalAddressZipCode, MailingAddress,"
                                       + " MailingAddressCityID, MailingAddressStateID, MailingAddressZipID, ShippingAddress, ShippingAddressCityID, ShippingAddressStateID, ShippingAddressZipCode, CreatedDate, CreatedBy, UpdatedDate,"
                                       + " UpdatedBy, RegionId, ZoneId, CreatePermanent, CustomerNumber, CopiedFields, Rank, isDeleted, Latitude, Longitude,"
                                       + " YTD_CurrentYear, YTD_LastYear, YTD_CasesCurrentYear, YTD_CasesLastYear, PercentVarianceYTD, PercentVarianceMTD, AssignUserId,"
                                       + " StateTobaccoLicense, RetailerLicense, RetailerSalesTaxCertificate,BuyType,IsPayer)"
                                       + "values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                       + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}',{19},"
                                       + "'{20}','{21}','{22}','{23}',{24},'{25}','{26}',{27},'{28}','{29}',"
                                       + "'{30}',{31},'{32}','{33}','{34}',{35},'{36}','{37}','{38}','{39}',"
                                       + "'{40}',{41},{42},{43},'{44}',{45},'{46}',{47},'{48}','{49}',"
                                       + "'{50}','{51}','{52}','{53}','{54}','{55}','{56}','{57}','{58}','{59}','{60}',{61})",
                                       objDistributor.CustomerID, Library.CheckEscape(objDistributor.CustomerName), objDistributor.AccountType, Library.CheckEscape(objDistributor.DistributorID), Library.CheckEscape(objDistributor.AccountResponsibility), objDistributor.Fax, Library.CheckEscape(objDistributor.Phone), Library.CheckEscape(objDistributor.EmailID), objDistributor.Team, objDistributor.TerritoryID,
                                       Library.CheckEscape(objDistributor.Broker), objDistributor.AssociatedInternalSalesGuy, objDistributor.AccountClassification, Library.CheckEscape(objDistributor.Buyer), "", "", "", "", objDistributor.StoreCount, objDistributor.SupplyChainID,
                                       Library.CheckEscape(objDistributor.ManagerName), Library.CheckEscape(objDistributor.GeneralComments), objDistributor.ImportedFrom, Library.CheckEscape(objDistributor.DeviceCustomerID), 1, Library.CheckEscape(objDistributor.PhysicalAddress), Library.CheckEscape(objDistributor.PhysicalAddressCityID), objDistributor.PhysicalAddressStateID, Library.CheckEscape(objDistributor.PhysicalAddressZipCode), Library.CheckEscape(objDistributor.MailingAddress),
                                       Library.CheckEscape(objDistributor.MailingAddressCityID), objDistributor.MailingAddressStateID, Library.CheckEscape(objDistributor.MailingAddressZipCode), Library.CheckEscape(objDistributor.ShippingAddress), Library.CheckEscape(objDistributor.ShippingAddressCityID), objDistributor.ShippingAddressStateID, Library.CheckEscape(objDistributor.ShippingAddressZipCode), objDistributor.CreateDate, objDistributor.CreatedBy, objDistributor.Updatedate,
                                       objDistributor.UpdatedBy, objDistributor.RegionID, objDistributor.ZoneID, (objDistributor.IsCreatePermanent == null ? 0 : (objDistributor.IsCreatePermanent == true ? 1 : 0)), objDistributor.CustomerNumber, 0, objDistributor.ranking, (objDistributor.deleted == null ? 0 : (objDistributor.deleted == true ? 1 : 0)), objDistributor.Latitude, objDistributor.Longitude,
                                       objDistributor.YTDCurrentYear, objDistributor.YTDCasesLastYear, objDistributor.YTDCasesCurrentYear, objDistributor.YTDCasesLastYear, objDistributor.VarianceYTD, objDistributor.VarianceMTD, objDistributor.AssignUserId, Library.CheckEscape(objDistributor.StateTobaccoLicense), Library.CheckEscape(objDistributor.RetailerLicense)
                                       , Library.CheckEscape(objDistributor.RetailerSalesTaxCertificate), objDistributor.BuyType, (objDistributor.IsPayer == true ? 1 : 0));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Distributors Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Distributors Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Distributor Master Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "RankMaster"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT RankID,Rank,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy FROM RankMaster where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into RankMaster(RankID,Rank,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy) values("
                                            + string.Format("{0},'{1}','{2}',{3},'{4}',{5})", reader.GetInt64(0), Library.CheckEscape(reader.GetString(1)), Library.CheckEscape(reader.GetDateTime(2).ToString()), reader.GetInt64(3), Library.CheckEscape(reader.GetDateTime(4).ToString()), reader.GetInt64(5));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " RankMaster Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Rank Master Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "PositionMaster"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT PositionID,Position,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy FROM PositionMaster where UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        insert.CommandText = "INSERT OR REPLACE into PositionMaster(PositionID,Position,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy) values("
                                            + string.Format("{0},'{1}','{2}',{3},'{4}',{5})", reader.GetInt64(0), Library.CheckEscape(reader.GetString(1)), Library.CheckEscape(reader.GetDateTime(2).ToString()), reader.GetInt64(3), Library.CheckEscape(reader.GetDateTime(4).ToString()), reader.GetInt64(5));

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                log.Info("UserID - " + objUserMaster.UserID + " PositionMaster Error - " + ex.Message.ToString());
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Position Master Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Configuration Master"
                    try
                    {
                        itemCount = 0;
                        using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    SqlCommand query = new SqlCommand("SELECT ConfigID, KEYName, KEYValue FROM Configuration", connSQL);
                                    connSQL.Open();
                                    using (SqlDataReader reader = query.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            if (reader.GetInt32(0) != 1)
                                                insert.CommandText = "INSERT OR REPLACE into Configuration(ConfigID, KEYName, KEYValue) values ("
                                                    + string.Format("{0},'{1}','{2}')", reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), Library.CheckEscape(reader.GetString(2)));
                                            else
                                                insert.CommandText = "INSERT OR REPLACE into Configuration(ConfigID, KEYName, KEYValue) values ("
                                                + string.Format("{0},'{1}','{2}')", reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), dtCurrentUTC);
                                            insert.ExecuteNonQuery();
                                            itemCount++;
                                        }
                                    }

                                    connSQL.Close();
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    connSQL.Close();
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Configuration Error - " + ex.Message.ToString());
                                    log.Error(ex.Message);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Configuration Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Configuration Master Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region Delete Customer from territory change logic
                    if (dtUpdate != new DateTime(1900, 1, 1))
                    {
                        string customerIDsRemove = string.Empty;
                        string deviceCustomerIDsRemove = string.Empty;
                        List<CustomerIDModel> customeridsModelList =
                            objLoginServicePaging.GetCustomersRemoveList(objUserMaster, dtUpdate, dtCurrentUTC);
                        foreach (var item in customeridsModelList)
                        {
                            if (item.CustomerID > 0 && !string.IsNullOrEmpty(item.DeviceCustomerID))
                            {
                                customerIDsRemove += item.CustomerID.ToString() + ",";
                                deviceCustomerIDsRemove += "'" + item.DeviceCustomerID.ToString() + "',";
                            }
                        }
                        if (!string.IsNullOrEmpty(customerIDsRemove) && !string.IsNullOrEmpty(deviceCustomerIDsRemove))
                        {
                            customerIDsRemove = customerIDsRemove.Remove(customerIDsRemove.LastIndexOf(','));
                            deviceCustomerIDsRemove =
                                deviceCustomerIDsRemove.Remove(deviceCustomerIDsRemove.LastIndexOf(','));

                            #region Delete old territory changes customer documents

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecustdocscmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcustdocs = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecustdocscmd.CommandText =
                                        string.Format("DELETE FROM CustomerDocument WHERE CustomerID IN ({0})",
                                            customerIDsRemove);
                                    deletecustdocscmd.ExecuteNonQuery();

                                    txcustdocs.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcustdocs.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes customer product

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecustproductcmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcustproduct = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecustproductcmd.CommandText =
                                        string.Format("DELETE FROM OrderMaster WHERE CustomerID IN ({0})", customerIDsRemove);
                                    deletecustproductcmd.ExecuteNonQuery();

                                    txcustproduct.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcustproduct.Rollback();
                                    connSQLite.Close();
                                }
                            }

                            #endregion

                            #region Delete old territory changes call activty

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecallactivitycmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcallactivity = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecallactivitycmd.CommandText =
                                        string.Format("DELETE FROM CallActivityList WHERE CustomerID IN ({0})",
                                            deviceCustomerIDsRemove);
                                    deletecallactivitycmd.ExecuteNonQuery();

                                    txcallactivity.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcallactivity.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes orderdetail

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deleteorderdetailcmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txorderdetail = connSQLite.BeginTransaction();

                                try
                                {
                                    deleteorderdetailcmd.CommandText =
                                        string.Format(
                                            "DELETE FROM OrderDetail WHERE OrderID IN (SELECT OrderID FROM OrderMaster WHERE CustomerID IN ({0}))",
                                            customerIDsRemove);
                                    deleteorderdetailcmd.ExecuteNonQuery();

                                    txorderdetail.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txorderdetail.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes order

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deleteordermastercmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txordermaster = connSQLite.BeginTransaction();

                                try
                                {
                                    deleteordermastercmd.CommandText =
                                        string.Format("DELETE FROM ProductDistribution WHERE CustomerID IN ({0})",
                                            customerIDsRemove);
                                    deleteordermastercmd.ExecuteNonQuery();

                                    txordermaster.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txordermaster.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes RouteStations

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deleteroutestationscmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txroutestations = connSQLite.BeginTransaction();

                                try
                                {
                                    deleteroutestationscmd.CommandText =
                                        string.Format("DELETE FROM RouteStations WHERE CustomerID IN ({0})",
                                            customerIDsRemove);
                                    deleteroutestationscmd.ExecuteNonQuery();

                                    txroutestations.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txroutestations.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes Contacts

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecontactscmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcontacts = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecontactscmd.CommandText =
                                        string.Format("DELETE FROM ContactMaster WHERE DeviceCustomerID IN ({0})",
                                            deviceCustomerIDsRemove);
                                    deletecontactscmd.ExecuteNonQuery();

                                    txcontacts.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcontacts.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes Customer Distributors

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecustdiscmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcustdis = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecustdiscmd.CommandText =
                                        string.Format("DELETE FROM CustomerDistributor WHERE DeviceCustomerID IN ({0})",
                                            deviceCustomerIDsRemove);
                                    deletecustdiscmd.ExecuteNonQuery();

                                    txcustdis.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcustdis.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                            #region Delete old territory changes customers

                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand deletecustomercmd = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction txcustomer = connSQLite.BeginTransaction();

                                try
                                {
                                    deletecustomercmd.CommandText =
                                        string.Format("DELETE FROM CustomerMaster WHERE CustomerID IN ({0})",
                                            customerIDsRemove);
                                    deletecustomercmd.ExecuteNonQuery();

                                    txcustomer.Commit();
                                    connSQLite.Close();
                                }
                                catch
                                {
                                    txcustomer.Rollback();
                                    connSQLite.Close();
                                }
                            }


                            #endregion

                        }
                    }
                    #endregion

                    #region "Order History Email"
                    try
                    {
                        itemCount = 0;
                        List<OrderHistoryEmailEntity> lstOrderHistoryEmail = objLoginServicePaging.GetOrderHistoryEmail(objUserMaster, dt2YearOlderDate, dtCurrentUTC, true);
                        if (lstOrderHistoryEmail != null && lstOrderHistoryEmail.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (OrderHistoryEmailEntity objOrderHistory in lstOrderHistoryEmail)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into OrderHistoryEmail(Id,DeviceOrderID, EmailID, MemoField, IsEmailSent, UpdateDate, DeviceOrderEmailID, IsExported, UserID)"
                                        + "values ({0},'{1}','{2}','{3}',{4},'{5}','{6}',1,{7})",
                                        objOrderHistory.Id, objOrderHistory.DeviceOrderID ?? null, string.IsNullOrEmpty(objOrderHistory.EmailID) ? "" : objOrderHistory.EmailID, string.IsNullOrEmpty(objOrderHistory.MemoField) ? "" : objOrderHistory.MemoField.Replace("'", "''"), (objOrderHistory.IsEmailSent == true ? 1 : 0), string.IsNullOrEmpty(objOrderHistory.UpdatedDate) ? "" : objOrderHistory.UpdatedDate, string.IsNullOrEmpty(objOrderHistory.DeviceOrderEmailID) ? "" : objOrderHistory.DeviceOrderEmailID, objOrderHistory.UserID ?? null);
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    LogError(objUserMaster.UserID, "OrderHistoryEmail", ex.Message.ToString(), insert.CommandText);
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Order History Email Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Order History Email Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Customer Distributor"
                    try
                    {
                        itemCount = 0;
                        List<CustomerDistributorEntity> lstCustomerDistributor = objLoginServicePaging.GetCustomerDistributor(objUserMaster, dtUpdate, dtCurrentUTC, true);
                        if (lstCustomerDistributor != null && lstCustomerDistributor.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (CustomerDistributorEntity objCustomerDistributor in lstCustomerDistributor)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into CustomerDistributor(CustomerDistributorID,DistributorID, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy,DeviceCustomerID,DistributorPriority)"
                                        + "values ({0},{1},1,{2},'{3}',{4},'{5}',{6},'{7}',{8})",
                                        objCustomerDistributor.CustomerDistributorID, objCustomerDistributor.DistributorID, (objCustomerDistributor.IsDeleted == null ? 0 : (objCustomerDistributor.IsDeleted == true ? 1 : 0)), objCustomerDistributor.CreatedDate, objCustomerDistributor.CreatedBy,
                                        string.IsNullOrEmpty(objCustomerDistributor.UpdatedDate) ? "" : objCustomerDistributor.UpdatedDate, objCustomerDistributor.UpdatedBy, string.IsNullOrEmpty(objCustomerDistributor.DeviceCustomerID) ? "" : objCustomerDistributor.DeviceCustomerID,
                                        objCustomerDistributor.DistributorPriority);//added DistributorPriority column );
                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    LogError(objUserMaster.UserID, "CustomerDistributor", ex.Message.ToString(), insert.CommandText);
                                    log.Error(ex);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Customer Distributor Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Customer Distributor Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "LnkRackItems"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT ID, BrandIStyleID, ProductID, IsDeleted, Status, SortOrder FROM LnkRackItems WHERE UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        bool isDeleted = false;

                                        if (!reader.IsDBNull(3))
                                        {
                                            isDeleted = reader.GetBoolean(3);
                                        }

                                        bool Status = false;
                                        if (!reader.IsDBNull(4))
                                        {
                                            Status = reader.GetBoolean(4);
                                        }

                                        int SortOrder = 0;
                                        if (!reader.IsDBNull(5))
                                        {
                                            SortOrder = reader.GetInt32(5);
                                        }

                                        insert.CommandText = "INSERT OR REPLACE INTO LnkRackItems (ID, BrandId, ProductID, IsDeleted, Status, SortOrder) VALUES("
                                            + string.Format("{0}, {1}, {2}, {3}, {4}, {5})", reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2), isDeleted ? 1 : 0, Status ? 1 : 0, SortOrder);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                LogError(objUserMaster.UserID, "LnkRackItems", ex.Message.ToString(), insert.CommandText);
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; LnkRackItems Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "LnkPopItems"
                    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    {
                        itemCount = 0;
                        if (connSQLite.State == ConnectionState.Closed)
                            connSQLite.Open();
                        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                        {
                            SQLiteTransaction tx = connSQLite.BeginTransaction();
                            try
                            {
                                SqlCommand query = new SqlCommand("SELECT ID, BrandIStyleID, ProductID, IsDeleted,Hierarchy1,Hierarchy2,Hierarchy3,Hierarchy4,Hierarchy5 FROM LnkPopItems WHERE UpdatedDate > '" + dtUpdate.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "' and UpdatedDate <= '" + dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat) + "'", connSQL);

                                if (connSQL.State == ConnectionState.Closed)
                                    connSQL.Open();
                                using (SqlDataReader reader = query.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        bool isDeleted = false;
                                        if (!reader.IsDBNull(3))
                                        {
                                            isDeleted = reader.GetBoolean(3);
                                        }
                                        Int64 Hierarchy1 = 0;
                                        if (!reader.IsDBNull(4))
                                        {
                                            Hierarchy1 = reader.GetInt64(4);
                                        }
                                        Int64 Hierarchy2 = 0;
                                        if (!reader.IsDBNull(5))
                                        {
                                            Hierarchy2 = reader.GetInt64(5);
                                        }
                                        Int64 Hierarchy3 = 0;
                                        if (!reader.IsDBNull(6))
                                        {
                                            Hierarchy3 = reader.GetInt64(6);
                                        }
                                        Int64 Hierarchy4 = 0;
                                        if (!reader.IsDBNull(7))
                                        {
                                            Hierarchy4 = reader.GetInt64(7);
                                        }
                                        Int64 Hierarchy5 = 0;
                                        if (!reader.IsDBNull(8))
                                        {
                                            Hierarchy5 = reader.GetInt64(8);
                                        }

                                        insert.CommandText = "INSERT OR REPLACE INTO LnkPopItems (ID, BrandId, ProductID, IsDeleted, Hierarchy1, Hierarchy2, Hierarchy3, Hierarchy4, Hierarchy5) VALUES("
                                            + string.Format("{0}, {1}, {2}, {3},{4},{5},{6},{7},{8})", reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2), isDeleted ? 1 : 0, Hierarchy1, Hierarchy2, Hierarchy3, Hierarchy4, Hierarchy5);

                                        insert.ExecuteNonQuery();
                                        itemCount++;
                                    }
                                }
                                connSQL.Close();
                                tx.Commit();
                                connSQLite.Close();
                            }
                            catch (Exception ex)
                            {
                                connSQL.Close();
                                tx.Rollback();
                                connSQLite.Close();
                                LogError(objUserMaster.UserID, "LnkPopItems", ex.Message.ToString(), insert.CommandText);
                                log.Error(ex);
                            }
                        }
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; LnkPopItems Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    //#region "Promotion"
                    //string connString = ConfigurationManager.ConnectionStrings["DRLRepublicPromoAndContractADO"].ToString();
                    //using (SqlConnection connSQL = new SqlConnection(connString))
                    //{
                    //    itemCount = 0;
                    //    if (connSQLite.State == ConnectionState.Closed)
                    //        connSQLite.Open();
                    //    using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                    //    {
                    //        SQLiteTransaction tx = connSQLite.BeginTransaction();
                    //        try
                    //        {
                    //            SqlCommand query = new SqlCommand("SELECT PromotionID, PromotionType,Convert(VARCHAR,StartDate,101) as StartDate,Convert(VARCHAR,EndDate,101) as EndDate,[1stPaymentID],[1stPaymentAmount],[2ndPaymentID] ,[2ndPaymentAmount],CustomerID FROM [PaymentRequest].[vHoneyPromotions] with(nolock) where PromotionType in ('TDS', 'Promotion', 'Trade Show', 'Ad Request', 'Tradeshow Request') and StartDate >= DATEADD(YEAR,-2,GETUTCDATE()) order by StartDate  desc", connSQL);

                    //            if (connSQL.State == ConnectionState.Closed)
                    //                connSQL.Open();
                    //            using (SqlDataReader reader = query.ExecuteReader())
                    //            {
                    //                while (reader.Read())
                    //                {
                    //                    insert.CommandText = "INSERT OR REPLACE into PromotionMaster" +
                    //                  "(PromotionId,PromotionPlanType" +
                    //                  ",StartDate,EndDate,FirstPaymentID" +
                    //                  ",FirstPaymentAmount,SecondPaymentID ,SecondPaymentAmount,CustomerID" +
                    //                  ")values("
                    //                   + string.Format("{0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}'" +
                    //                   ")",
                    //                    reader.GetInt32(0), Library.CheckEscape(reader.GetString(1))
                    //                   , reader.IsDBNull(2) ? "" : reader.GetString(2), reader.IsDBNull(3) ? "" : reader.GetString(3), reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString()
                    //                   , reader.IsDBNull(5) ? "" : reader.GetDecimal(5).ToString(), reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? null : reader.GetDecimal(7).ToString()
                    //                   , reader.IsDBNull(8) ? "" : reader.GetInt64(8).ToString()
                    //                    );

                    //                    insert.ExecuteNonQuery();
                    //                    itemCount++;
                    //                }
                    //            }
                    //            connSQL.Close();
                    //            tx.Commit();
                    //            connSQLite.Close();
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            connSQL.Close();
                    //            tx.Rollback();
                    //            connSQLite.Close();
                    //            log.Info("UserID - " + objUserMaster.UserID + " Promotion Error - " + ex.Message.ToString());
                    //            log.Error(ex);
                    //        }
                    //    }
                    //}
                    //#endregion
                    //log.Info(string.Format("UserId - {0}; Promotion Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    //#region "Contract"
                    //using (SqlConnection connSQL = new SqlConnection(connString))
                    //{
                    //    itemCount = 0;
                    //    if (connSQLite.State == ConnectionState.Closed)
                    //        connSQLite.Open();
                    //    using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                    //    {
                    //        SQLiteTransaction tx = connSQLite.BeginTransaction();
                    //        try
                    //        {
                    //            SqlCommand query = new SqlCommand("SELECT PromotionID,PromotionType,Convert(VARCHAR,StartDate,101) as StartDate,NumberOfPayments,[1stPaymentID],[1stPaymentAmount],[2ndPaymentID] ,[2ndPaymentAmount],[3rdPaymentID],[3rdPaymentAmount],[4thPaymentID],[4thPaymentAmount],CustomerID FROM [PaymentRequest].[vHoneyPromotions] with(nolock) where PromotionType not in ('TDS', 'Promotion', 'Trade Show', 'Ad Request', 'Tradeshow Request') and StartDate >= DATEADD(YEAR,-2,GETUTCDATE()) order by StartDate  desc", connSQL);
                    //            if (connSQL.State == ConnectionState.Closed)
                    //                connSQL.Open();
                    //            using (SqlDataReader reader = query.ExecuteReader())
                    //            {
                    //                while (reader.Read())
                    //                {
                    //                    insert.CommandText = "INSERT OR REPLACE into ContractMaster" +
                    //                 "(ContractID,ContractPlanType,ContractYear,NumberOfPayments" +
                    //                 ",FirstPaymentID,FirstPaymentAmount,SecondPaymentID ,SecondPaymentAmount" +
                    //                 ",ThirdPaymentID,ThirdPaymentAmount,FourthPaymentID ,FourthPaymentAmount,CustomerID" +
                    //                 ")values("
                    //                      + string.Format("{0},'{1}','{2}','{3}','{4}'" +
                    //                      ",'{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')",
                    //                       reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)),
                    //                       reader.IsDBNull(2) ? "" : reader.GetString(2).ToString(),
                    //                       //AK prod issue 18082020.
                    //                       reader.IsDBNull(3) ? "" : reader.GetInt32(3).ToString()
                    //                      , reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString(), reader.IsDBNull(5) ? "" : reader.GetDecimal(5).ToString()
                    //                      , reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? "" : reader.GetDecimal(7).ToString()
                    //                      , reader.IsDBNull(8) ? "" : reader.GetInt32(8).ToString(), reader.IsDBNull(9) ? "" : reader.GetDecimal(9).ToString()
                    //                     , reader.IsDBNull(10) ? "" : reader.GetInt32(10).ToString(), reader.IsDBNull(11) ? "" : reader.GetDecimal(11).ToString()
                    //                     , reader.IsDBNull(12) ? "" : reader.GetInt64(12).ToString()
                    //                     );
                    //                    insert.ExecuteNonQuery();
                    //                    itemCount++;
                    //                }
                    //            }
                    //            connSQL.Close();
                    //            tx.Commit();
                    //            connSQLite.Close();
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            connSQL.Close();
                    //            tx.Rollback();
                    //            connSQLite.Close();
                    //            log.Info("UserID - " + objUserMaster.UserID + " Contract Error - " + ex.Message.ToString());
                    //            log.Error(ex);
                    //        }
                    //    }
                    //}
                    //#endregion
                    //log.Info(string.Format("UserId - {0}; Contract Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    //#region "PromoContract"
                    //using (SqlConnection connSQL = new SqlConnection(connString))
                    //{
                    //    itemCount = 0;
                    //    if (connSQLite.State == ConnectionState.Closed)
                    //        connSQLite.Open();
                    //    using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                    //    {
                    //        SQLiteTransaction tx = connSQLite.BeginTransaction();
                    //        try
                    //        {
                    //            SqlCommand query = new SqlCommand("SELECT top 1 PromotionID,PromotionType, year(StartDate ),'Promotion' FROM [PaymentRequest].[vHoneyPromotions] where PromotionType  in ('TDS','Promotion','Trade Show','Ad Request','Tradeshow Request') and StartDate >= DATEADD(YEAR,-2,GETUTCDATE()) order by (StartDate) desc", connSQL);

                    //            if (connSQL.State == ConnectionState.Closed)
                    //                connSQL.Open();
                    //            using (SqlDataReader reader = query.ExecuteReader())
                    //            {
                    //                while (reader.Read())
                    //                {
                    //                    insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData" +
                    //                        "(ProgramID, ProgramName" +
                    //                        ", ProgramYear, ProgramType" +
                    //                        ")"
                    //                        + " values ({0},'{1}'" +
                    //                        ",{2},'{3}'" +
                    //                        ")",
                    //                          reader.GetInt32(0), Library.CheckEscape(reader.GetString(1))
                    //                          , reader.GetInt32(2)
                    //                          , Library.CheckEscape(reader.GetString(3))
                    //                  );
                    //                    insert.ExecuteNonQuery();
                    //                    itemCount++;
                    //                }
                    //            }
                    //            connSQL.Close();
                    //            tx.Commit();
                    //            connSQLite.Close();
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            connSQL.Close();
                    //            tx.Rollback();
                    //            connSQLite.Close();
                    //            log.Info("UserID - " + objUserMaster.UserID + " PromoContract Error 1 - " + ex.Message.ToString());
                    //            log.Error(ex);
                    //        }
                    //    }
                    //}

                    //using (SqlConnection connSQL = new SqlConnection(connString))
                    //{
                    //    if (connSQLite.State == ConnectionState.Closed)
                    //        connSQLite.Open();
                    //    using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                    //    {
                    //        SQLiteTransaction tx = connSQLite.BeginTransaction();
                    //        try
                    //        {
                    //            SqlCommand query = new SqlCommand("SELECT top 1 PromotionID,PromotionType, year(StartDate ),'Contract' FROM [PaymentRequest].[vHoneyPromotions] where PromotionType not in ('TDS','Promotion','Trade Show','Ad Request','Tradeshow Request') " +
                    //                " and StartDate >= DATEADD(YEAR, -2, GETUTCDATE())   order by (StartDate) desc", connSQL);

                    //            if (connSQL.State == ConnectionState.Closed)
                    //                connSQL.Open();
                    //            using (SqlDataReader reader = query.ExecuteReader())
                    //            {
                    //                itemCount++;
                    //                while (reader.Read())
                    //                {

                    //                    insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData" +
                    //                        "(ProgramID, ProgramName,ProgramYear, ProgramType)"
                    //                    + " values ({0},'{1}',{2},'{3}')",
                    //                    reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2), Library.CheckEscape(reader.GetString(3))
                    //                  );
                    //                    insert.ExecuteNonQuery();
                    //                    itemCount++;
                    //                }
                    //            }
                    //            connSQL.Close();
                    //            tx.Commit();
                    //            connSQLite.Close();
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            connSQL.Close();
                    //            tx.Rollback();
                    //            connSQLite.Close();
                    //            log.Info("UserID - " + objUserMaster.UserID + " PromoContract Error 2 - " + ex.Message.ToString());
                    //            log.Error(ex);
                    //        }
                    //    }
                    //}

                    //#endregion
                    //log.Info(string.Format("UserId - {0}; ContractAndPromotion top 1 Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    //#region "VripANDTravelData"
                    //List<Vrip> lstvrips = new List<Vrip>();
                    //List<Travel> lsttravel = new List<Travel>();

                    ////lstvrips = (from x in dbml.Vrips
                    ////            orderby x.Year descending
                    ////            select x).ToList();
                    //lstvrips = dbml.Vrips.Where(x => x.UpdatedDate >= dt2YearOlderDate).OrderByDescending(x => x.Year).ToList();
                    //var VripData = lstvrips.FirstOrDefault();


                    ////lsttravel = (from x in dbml.Travels
                    ////             orderby x.Year descending
                    ////             select x).ToList();
                    //lsttravel = dbml.Travels.Where(x => x.UpdatedDate >= dt2YearOlderDate).OrderByDescending(x => x.Year).ToList();
                    //var TravelData = lsttravel.FirstOrDefault();

                    //using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    //{
                    //    itemCount = 0;
                    //    if (connSQLite.State == ConnectionState.Closed)
                    //        connSQLite.Open();
                    //    using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                    //    {
                    //        SQLiteTransaction tx = connSQLite.BeginTransaction();
                    //        try
                    //        {
                    //            if (TravelData != null)
                    //            {
                    //                insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData(ProgramID, ProgramName, ProgramYear, ProgramType)"
                    //                 + " values ({0},'{1}',{2},'{3}')",
                    //                    TravelData.TravelID, TravelData.Name, TravelData.Year, "Travel");
                    //                insert.ExecuteNonQuery();
                    //                itemCount++;
                    //            }

                    //            if (VripData != null)
                    //            {
                    //                insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData(ProgramID, ProgramName, ProgramYear, ProgramType)"
                    //             + " values ({0},'{1}',{2},'{3}')",
                    //                  VripData.VripID, VripData.VripName, VripData.Year, "Vrip");
                    //                insert.ExecuteNonQuery();
                    //                itemCount++;
                    //            }

                    //            tx.Commit();
                    //            connSQLite.Close();
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            tx.Rollback();
                    //            connSQLite.Close();
                    //            log.Info("UserID - " + objUserMaster.UserID + " VripTravelData Error - " + ex.Message.ToString());
                    //            log.Error(ex);
                    //        }
                    //    }
                    //}
                    //#endregion
                    //log.Info(string.Format("UserId - {0}; VripTravelData Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    //#region VripMaster Table
                    //try
                    //{
                    //    using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    //    {
                    //        itemCount = 0;
                    //        if (connSQLite.State == ConnectionState.Closed)
                    //            connSQLite.Open();

                    //        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                    //        {
                    //            SQLiteTransaction tx = connSQLite.BeginTransaction();
                    //            try
                    //            {
                    //                SqlCommand query = new SqlCommand(
                    //                    string.Format("SELECT VripID,VripName,CustomerID,Cslyr,Target,Csytd,CSNeeded,Qualified,Rebate,Year,CreatedDate,UpdatedDate FROM Vrip WHERE UpdatedDate>='{0}'", dt2YearOlderDate.ToString(Common.StatusErrorResponses.ResponseDateFormat)), connSQL);

                    //                if (connSQL.State == ConnectionState.Closed)
                    //                    connSQL.Open();
                    //                using (SqlDataReader reader = query.ExecuteReader())
                    //                {
                    //                    while (reader.Read())
                    //                    {

                    //                        insert.CommandText = string.Format("INSERT OR REPLACE into VripMaster" +
                    //                                                    "(VripID,VripName,CustomerID,Cslyr,Target," +
                    //                                                    "Csytd,CSNeeded,Qualified,Rebate,Year,CreatedDate,UpdatedDate)"
                    //                            + " values ({0},'{1}','{2}','{3}','{4}'," +
                    //                            "'{5}','{6}','{7}','{8}','{9}','{10}','{11}'" +
                    //                            ")",
                    //                              reader.GetInt64(0), reader.IsDBNull(1) ? "" : reader.GetString(1), reader.IsDBNull(2) ? "" : reader.GetInt64(2).ToString(), reader.IsDBNull(3) ? "" : reader.GetInt32(3).ToString(), reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString(), reader.IsDBNull(5) ? "" : reader.GetDecimal(5).ToString(), reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? "" : reader.GetString(7), reader.IsDBNull(8) ? "" : reader.GetDecimal(8).ToString(), reader.IsDBNull(9) ? "" : reader.GetString(9), reader.IsDBNull(10) ? "" : reader.GetDateTime(10).ToString(), reader.IsDBNull(11) ? "" : reader.GetDateTime(11).ToString()
                    //                      );
                    //                        insert.ExecuteNonQuery();
                    //                        itemCount++;
                    //                    }
                    //                }
                    //                connSQL.Close();
                    //                tx.Commit();
                    //                connSQLite.Close();
                    //            }
                    //            catch (Exception ex)
                    //            {
                    //                connSQL.Close();
                    //                tx.Rollback();
                    //                connSQLite.Close();
                    //                log.Info("UserID - " + objUserMaster.UserID + " VripMaster Error - " + ex.Message.ToString());
                    //                log.Error(ex.Message);
                    //            }
                    //        }
                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    log.Info("UserID - " + objUserMaster.UserID + " VripMaster Error - " + ex.Message.ToString());
                    //    log.Error(ex);
                    //}
                    //#endregion
                    //log.Info(string.Format("UserId - {0}; VripMaster Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    //#region TravelMaster Table
                    //try
                    //{
                    //    #region Insert into SqlLite TravelMaster table added by centric 24 Aug 2022
                    //    itemCount = 0;
                    //    if (lstCustomer != null && lstCustomer.Any())
                    //    {
                    //        if (connSQLite.State == ConnectionState.Closed)
                    //            connSQLite.Open();
                    //        IEnumerable<long> customers = lstCustomer.Select(x => x.CustomerID).Distinct();

                    //        using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                    //        {
                    //            SQLiteTransaction tx = connSQLite.BeginTransaction();
                    //            try
                    //            {
                    //                foreach (var custId in customers)
                    //                {
                    //                    IEnumerable<Travel> dbTravels = dbml.Travels
                    //                        .Where(x => (x.CustomerID.HasValue ? (x.CustomerID.Value == custId) : true) && x.UpdatedDate >= dt2YearOlderDate);

                    //                    if (dbTravels != null && dbTravels.Any())
                    //                    {
                    //                        foreach (var item in dbTravels)
                    //                        {
                    //                            insert.CommandText = string.Format("INSERT OR REPLACE into TravelMaster                                                                                     (TravelID,Name,CustomerID,NeededPoint ,EarnedPoints,BonusPoints,NetPoints,Year,Awards,Next,City,State)"
                    //                            + " VALUES ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}' )",
                    //                              item.TravelID, item.Name, (item.CustomerID.HasValue ? item.CustomerID.Value.ToString() : ""),
                    //                              (item.NeededPoint.HasValue ? item.NeededPoint.Value.ToString() : ""),
                    //                              (item.EarnedPoints.HasValue ? item.EarnedPoints.Value.ToString() : ""),
                    //                             (item.BonusPoints.HasValue ? item.BonusPoints.Value.ToString() : ""),
                    //                              (item.NetPoints.HasValue ? item.NetPoints.Value.ToString() : ""), item.Year, item.Awards, item.Next, item.City, item.State);
                    //                            insert.ExecuteNonQuery();
                    //                            itemCount++;
                    //                        }
                    //                    }
                    //                }
                    //                tx.Commit();
                    //                connSQLite.Close();
                    //            }
                    //            catch (Exception ex)
                    //            {
                    //                tx.Rollback();
                    //                connSQLite.Close();
                    //                log.Info(string.Format("UserID - {0} TravelMAster Error - {1}", objUserMaster.UserID, ex.Message));
                    //                log.Error(ex.Message);
                    //            }
                    //        }
                    //    }
                    //    #endregion

                    //    #region Previous Code
                    //    //log.Info(string.Format("TravelMaster data Started {0}", objUserMaster.UserID));
                    //    //using (SqlConnection connSQL = new SqlConnection(sQLconnString))
                    //    //{
                    //    //    if (connSQLite.State == ConnectionState.Closed)
                    //    //        connSQLite.Open();

                    //    //    using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                    //    //    {
                    //    //        SQLiteTransaction tx = connSQLite.BeginTransaction();

                    //    //        try
                    //    //        {
                    //    //            SqlCommand query = new SqlCommand("select TravelID,Name,CustomerID,NeededPoint ,EarnedPoints,BonusPoints,NetPoints,Year,Awards,Next,City,State from Travel ", connSQL);

                    //    //            if (connSQL.State == ConnectionState.Closed)
                    //    //                connSQL.Open();
                    //    //            using (SqlDataReader reader = query.ExecuteReader())
                    //    //            {
                    //    //                while (reader.Read())
                    //    //                {

                    //    //                    insert.CommandText = string.Format("INSERT OR REPLACE into TravelMaster" +
                    //    //                                                        "(TravelID,Name,CustomerID,NeededPoint ,EarnedPoints,BonusPoints,NetPoints,Year,Awards,Next,City,State)"
                    //    //                        + " values ({0},'{1}','{2}','{3}','{4}'," +
                    //    //                        "'{5}','{6}','{7}','{8}','{9}','{10}','{11}'" +
                    //    //                        ")",
                    //    //                          reader.GetInt64(0), reader.IsDBNull(1) ? "" : reader.GetString(1), reader.IsDBNull(2) ? "" : reader.GetInt64(2).ToString(), reader.IsDBNull(3) ? "" : reader.GetInt32(3).ToString(), reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString(), reader.IsDBNull(5) ? "" : reader.GetInt32(5).ToString(), reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? "" : reader.GetString(7), reader.IsDBNull(8) ? "" : reader.GetString(8), reader.IsDBNull(9) ? "" : reader.GetString(9), reader.IsDBNull(10) ? "" : reader.GetString(10), reader.IsDBNull(11) ? "" : reader.GetString(11)
                    //    //                  );
                    //    //                    insert.ExecuteNonQuery();
                    //    //                }
                    //    //            }
                    //    //            connSQL.Close();
                    //    //            tx.Commit();
                    //    //            connSQLite.Close();
                    //    //            log.Info(string.Format("TravelMAster data entered {0}", objUserMaster.UserID));
                    //    //        }
                    //    //        catch (Exception ex)
                    //    //        {
                    //    //            connSQL.Close();
                    //    //            tx.Rollback();
                    //    //            connSQLite.Close();
                    //    //            //log.Info("UserID - " + objUserMaster.UserID + " TravelMAster Error - " + ex.Message.ToString());
                    //    //            log.Info(string.Format("UserID - {0} TravelMAster Error - {1}", objUserMaster.UserID, ex.Message));
                    //    //            log.Error(ex.Message);
                    //    //        }
                    //    //    }

                    //    //}
                    //    #endregion
                    //}
                    //catch (Exception ex)
                    //{
                    //    //log.Info("UserID - " + objUserMaster.UserID + " TravelMAster Error - " + ex.Message.ToString());
                    //    log.Info(string.Format("UserID - {0} TravelMAster Error - {1}", objUserMaster.UserID, ex.Message));
                    //    log.Error(ex);
                    //}
                    //#endregion
                    //log.Info(string.Format("UserId - {0}; TravelMaster Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    #region "Favorites"
                    try
                    {
                        List<GetFavorite_Result> lstFavorite = objLoginServicePaging.GetFavorites(objUserMaster, dt2YearOlderDate, dtCurrentUTC);
                        itemCount = 0;
                        if (lstFavorite != null && lstFavorite.Count > 0)
                        {
                            if (connSQLite.State == ConnectionState.Closed)
                                connSQLite.Open();

                            using (SQLiteCommand insert = new SQLiteCommand(connSQLite))
                            {
                                SQLiteTransaction tx = connSQLite.BeginTransaction();
                                try
                                {
                                    foreach (GetFavorite_Result objFavorite in lstFavorite)
                                    {
                                        insert.CommandText = string.Format("INSERT OR REPLACE into Favorite(FavoriteID,CategoryId, CategoryName, BrandId, BrandName, StyleId, StyleName, ProductId, ProductName, " +
                                            "ProductDescription, DistributionRecord, Price, isTobbaco, CreatedDate, UpdatedDate,IsExported,Userid,isDeleted)"
                                        + "values ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                        + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')",
                                      objFavorite.FavoriteID, objFavorite.CatID, Library.CheckEscape(objFavorite.CategoryName), objFavorite.BrandID, Library.CheckEscape(objFavorite.BrandName), objFavorite.StyleID,
                                        Library.CheckEscape(objFavorite.StyleName), objFavorite.ProductID, Library.CheckEscape(objFavorite.ProductName),
                                        Library.CheckEscape(objFavorite.ProductDescription), objFavorite.DistributionRecord, objFavorite.Price, objFavorite.IsTobbaco, objFavorite.CreatedDate,
                                        objFavorite.UpdatedDate, 1, objUserMaster.UserID, Convert.ToInt32(objFavorite.IsDeleted));

                                        if (insert.ExecuteNonQuery() > 0) itemCount++;
                                    }
                                    tx.Commit();
                                    connSQLite.Close();
                                }
                                catch (Exception ex)
                                {
                                    tx.Rollback();
                                    connSQLite.Close();
                                    log.Info("UserID - " + objUserMaster.UserID + " Favorites Error - " + ex.Message.ToString());
                                    log.Error(ex);
                                }
                            }

                        }

                    }
                    catch (Exception ex)
                    {
                        log.Info("UserID - " + objUserMaster.UserID + " Favorites Error - " + ex.Message.ToString());
                        log.Error(ex);
                    }
                    #endregion
                    log.Info(string.Format("UserId - {0}; Favorite Completed; Total Records - {1}", objUserMaster.UserID, itemCount));

                    if (connSQLite.State == ConnectionState.Open)
                        connSQLite.Close();
                }

                try
                {
                    string dbZipfileName = null;
                    log.Info($"UserId - {objUserMaster.UserID}; User Started CreateDBZipFile");
                    dbZipfileName = CreateDBZipFile(objUserMaster.UserID, strTempSqliteFilePath);
                    log.Info($"UserId - {objUserMaster.UserID}; User Completed CreateDBZipFile");

                    #region Update UserMaster with FileName
                    //dbml.ChangeSQLiteFileNames(objUserMaster.UserID, dbZipfileName + ".zip", dtCurrentUTC);
                    #endregion

                    #region Delete Older User file
                    try
                    {
                        foreach (string fileName in Directory.GetFiles(strMainPath, objUserMaster.UserID + "_*"))
                        {
                            if (!fileName.Contains(dbZipfileName))
                                System.IO.File.Delete(fileName);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("No ZIP File found for the UserID - " + objUserMaster.UserID + " Extract Error - " + ex.Message);
                        log.Error(ex);
                    }
                    #endregion


                    // Copy DB file to other users based on role
                    UserServices objUserServices = new UserServices();
                    // Define a dictionary mapping role IDs to a function that returns the list of users to copy to
                    var copyRoles = new Dictionary<int, Func<UserMaster, List<UserMaster>>>()
                    {
                        // National roles: copy to all other national users
                        { 5, (currentUser) => objUserServices.GetActiveUsers(x => x.UserID != currentUser.UserID && (x.RoleID == 5 || x.RoleID == 6 || x.RoleID == 17)) },
                        { 6, (currentUser) => objUserServices.GetActiveUsers(x => x.UserID != currentUser.UserID && (x.RoleID == 5 || x.RoleID == 6 || x.RoleID == 17)) },
                        { 17, (currentUser) => objUserServices.GetActiveUsers(x => x.UserID != currentUser.UserID && (x.RoleID == 5 || x.RoleID == 6 || x.RoleID == 17)) },
                        //// Region Manager: copy to all BD managers of same region
                        //{ 2, (currentUser) => objUserServices.GetActiveUsers(x => x.BDID>0
                        //&& x.RegionID==currentUser.RegionID && x.RoleID == 18
                        //&& (dbml.BDMasters.Any(y=> y.BDID ==x.BDID && y.Approver))) }
                    };

                    // Check if the current user's role requires copying
                    if (copyRoles.ContainsKey(objUserMaster.RoleID))
                    {
                        var usersToCopy = copyRoles[objUserMaster.RoleID](objUserMaster);
                        if (usersToCopy.Count > 0)
                        {
                            foreach (UserMaster um in usersToCopy)
                            {
                                if (um == null) continue;

                                log.Info($"UserId - {um.UserID}; Copying DB file for role {objUserMaster.RoleID}");
                                string copyDBFileName = CreateDBZipFile(um.UserID, string.Concat(strMainPath, dbZipfileName, ".zip"));
                                log.Info($"UserId - {um.UserID}; Completed {copyDBFileName}.zip file");

                                // Update UserMaster with FileName
                                dbml.ChangeSQLiteFileNames(um.UserID, copyDBFileName + ".zip", dtCurrentUTC);

                                // Delete Older User file
                                try
                                {
                                    foreach (string fn in Directory.GetFiles(strMainPath, um.UserID + "_*"))
                                        if (!fn.Contains(copyDBFileName))
                                            System.IO.File.Delete(fn);
                                }
                                catch (Exception ex)
                                {
                                    log.Info("No ZIP File found for the UserID - " + um.UserID + " Extract Error - " + ex.Message);
                                    log.Error(ex);
                                }
                            }
                        }
                    }

                    //System.IO.File.Delete(strTempSqliteFilePath);
                }
                catch (Exception ex)
                {
                    log.Error("MakeTrimmedDBFile  - ", ex);
                }
            }

        }

        private void LogError(long userID, string type, string message, string commandText = null)
        {
            string errorMessage = string.Format("UserID - {0}; Error for - {1}; Message - {2};", userID, type, message);
            if (!string.IsNullOrWhiteSpace(commandText))
            {
                errorMessage += string.Format("SQL - {0}", commandText);
            }
            log.Error(errorMessage);
        }

        #endregion

        #region Make National User DB file
        private void ExecuteSQLiteInTransaction(string sqliteconnString, IEnumerable<string> commands)
        {
            // Establish connection
            using (SQLiteConnection sqLiteConnection = new SQLiteConnection(sqliteconnString))
            {
                sqLiteConnection.Open();

                // Begin a transaction
                using (var transaction = sqLiteConnection.BeginTransaction())
                {
                    try
                    {
                        foreach (string query in commands)
                        {
                            // Create a SQLite command
                            using (SQLiteCommand sqLiteCommand = sqLiteConnection.CreateCommand())
                            {
                                sqLiteCommand.Transaction = transaction;

                                // Set the command text
                                sqLiteCommand.CommandText = query;
                                // Execute the command
                                sqLiteCommand.ExecuteNonQuery();
                            }
                        }
                        // Commit the transaction if all commands succeed
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // Rollback the transaction if there's an error
                        transaction.Rollback();
                        throw ex;
                    }
                }
            }
        }
        private string CreateDBZipFile(long userId, string sourceFilePath)
        {
            string destinationFileName = userId + "_" + Guid.NewGuid().ToString();
            string destinationFilePath = string.Concat(strMainPath, destinationFileName);

            string extensionName = sourceFilePath.Substring(sourceFilePath.IndexOf(".") + 1);
            switch (extensionName)
            {
                case "sqlite":
                    destinationFilePath = string.Concat(destinationFilePath, ".sqlite");
                    System.IO.File.Copy(sourceFilePath, destinationFilePath, true);
                    using (ZipArchive zip = ZipFile.Open(strMainPath + destinationFileName + ".zip", ZipArchiveMode.Create))
                    {
                        zip.CreateEntryFromFile(destinationFilePath, "DRL.sqlite");
                    }
                    // Sqllite File After Zip Creation
                    System.IO.File.Delete(destinationFilePath);
                    // Only Exists now
                    //destinationFilePath = destinationFilePath.Replace("sqlite", "zip");
                    break;
                case "zip":
                    destinationFilePath = string.Concat(destinationFilePath, ".zip");
                    System.IO.File.Copy(sourceFilePath, destinationFilePath, true);
                    break;
                default:
                    break;
            }

            return destinationFileName;
        }

        #endregion

        #region "Make Partial DB File User Wise"
        public string MakePartialDBFile(LoginResponse objLoginResponse, long UserID, string VersionNumber)
        {
            string NewFileName = Guid.NewGuid().ToString() + "_" + UserID;
            System.IO.File.Copy(strMainPath + "DRLBlank.sqlite", strMainPartialPath + NewFileName + ".sqlite", true);

            string connStr = @"data source=" + strMainPartialPath + NewFileName + ".sqlite";
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {


                #region "Get Categories"
                if (objLoginResponse.lstcat != null && objLoginResponse.lstcat.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (CategoryMasterEntity obj in objLoginResponse.lstcat)
                        {
                            insert.CommandText = "INSERT OR REPLACE into CategoryMaster(CategoryID, CategoryName, ParentCategoryID, CategoryStatus, ImageFileName, PromoID, LangID, Priority, UpdateDate, ErpcategoryID, LocalFilePath, [IsDownload]) values ("
                                        + string.Format("{0},'{1}',{2},{3},'{4}',{5},{6},{7},'{8}',{9},'{10}',0)",
                                        obj.CategoryID, Library.CheckEscape(obj.Categoryname), obj.ParentCategoryID,
                                        obj.status, Library.CheckEscape(obj.ImageFileName), obj.PromoID, obj.LangID,
                                        obj.Priority, obj.UpdateDate, obj.ERPCategoryID, Library.CheckEscape(obj.ImageFileName)
                                        );

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "CategoryMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Category Completed");

                #region "Get Brands"
                if (objLoginResponse.lstBrand != null && objLoginResponse.lstBrand.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (BrandMasterEntity obj in objLoginResponse.lstBrand)
                        {
                            insert.CommandText = "INSERT OR REPLACE into [BrandData]([BrandId],[CatId],[Status],[UpdateDate],[ImageFileName],[BrandName],[LanguageId],[Priority],[PromoId],[LocalFilePath],[IsDownload],[Description],[IsDeleted],[IsPopOrder],[SortOrder]) values ("
                                        + string.Format("{0},{1},{2},'{3}','{4}','{5}',{6},{7},{8},'{9}',0,'{10}',{11},{12},{13})",
                                        obj.BrandID, obj.CategoryID, obj.status, obj.UpdateDate,
                                        Library.CheckEscape(obj.ImageFileName), Library.CheckEscape(obj.BrandName),
                                        obj.LangID, obj.Priority, obj.PromoID, Library.CheckEscape(obj.ImageFileName), Library.CheckEscape(obj.Description), (obj.IsDeleted == null ? 0 : (obj.IsDeleted == true ? 1 : 0)), (obj.IsPopOrder == null ? 0 : (obj.IsPopOrder == true ? 1 : 0)), Convert.ToInt32(obj.SortOrder));

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "BrandData", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Brand Completed");

                #region "Styles"
                if (objLoginResponse.lstStyle != null && objLoginResponse.lstStyle.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (BrandMasterEntity obj in objLoginResponse.lstStyle)
                        {
                            insert.CommandText = "INSERT OR REPLACE into StyleData(styleid, catid, status, UpdateDate, stylename, priority, languageid, promoid) values ("
                                        + string.Format("{0},{1},{2},'{3}','{4}',{5},{6},{7})",
                                        obj.StyleID, obj.BrandID, obj.status, obj.UpdateDate,
                                        Library.CheckEscape(obj.StyleName), obj.Priority, obj.LangID, obj.PromoID);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial StyleData", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Style Completed");

                #region "User Roles"
                if (objLoginResponse.lstRole != null && objLoginResponse.lstRole.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (RoleMasterEntity obj in objLoginResponse.lstRole)
                        {
                            insert.CommandText = "INSERT OR REPLACE into RoleMaster(RoleID, RoleName, UpdateDate) values("
                                        + string.Format("{0},'{1}','{2}')", obj.RoleID, Library.CheckEscape(obj.RoleName), obj.Updateddate);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial RoleMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Role Completed");

                #region "Get Users For Login"
                if (objLoginResponse.lstuser != null && objLoginResponse.lstuser.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (UserMasterEntity obj in objLoginResponse.lstuser)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into UserMaster(userid, Firstname, LastName, EmailID, ContactNo, Location, UserName, PIN," +
                                    "RoleID, TerritoryID, SellerRepresentativeTobaccoPermitNo, ManagerID, ImportedFrom," +
                                    "CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ZoneId, RegionId, IsExported, DefTerritoryId)" +
                                     " values ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}',{8},'{9}','{10}',{11},'{12}','{13}','{14}','{15}','{16}',{17},{18},1,{19})",
                                     obj.UserID, Library.CheckEscape(obj.FirstName), Library.CheckEscape(obj.LastName), Library.CheckEscape(obj.EmailID), Library.CheckEscape(obj.ContactNo), Library.CheckEscape(obj.Location), Library.CheckEscape(obj.UserName), Library.CheckEscape(obj.PIN),
                                     obj.RoleID, Library.CheckEscape(obj.TerritoryID),
                                     Library.CheckEscape(obj.SellerRepresentativeTobaccoPermitNo), obj.ManagerID, obj.ImportedFrom,
                                     obj.CreateDate, obj.CreatedBy, obj.UpdateDate, obj.UpdatedBy,
                                     obj.ZoneID, obj.RegionID, obj.DefTerritoryId);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial UserMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("lstUsers Completed");

                #region "Get UserTaxStatement"
                if (objLoginResponse.lstUserTaxStatement != null && objLoginResponse.lstUserTaxStatement.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (UserTaxStatementEntity obj in objLoginResponse.lstUserTaxStatement)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into UserTaxStatement(DeviceUserTaxStatementID, UserID, Title, Description, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy)" +
                                     " values ('{0}',{1},'{2}','{3}',{4},{5},'{6}','{7}','{8}','{9}')",
                                     obj.DeviceUserTaxStatementID, obj.UserID, Library.CheckEscape(obj.Title), Library.CheckEscape(obj.Description), obj.IsExported, obj.IsDeleted, obj.CreatedDate, obj.CreatedBy, obj.CreatedDate, obj.CreatedBy);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial UserTaxStatement", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("lstUserTaxStatement Completed");

                #region "Get Products"
                if (objLoginResponse.lstProduct != null && objLoginResponse.lstProduct.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (ProductMasterEntity obj in objLoginResponse.lstProduct)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into ProductMaster(ProductID, ProductName, Description, Price, ImportedFrom, DistributionRecordedDate, CreatedDate," +
                                    "UpdatedDate, Status, LangID, Quantity,isDistributed, isTobbaco, ProductType, CatId, BrandId, StyleId, UOM, IsDeleted,SRCHoneySellable,SRCHoneyReturnable,SRCCanIOrder)" +
                                    " values ({0},'{1}','{2}',{3},'{4}','{5}','{6}','{7}',{8},{9},1,0,{10},{11},{12},{13},{14},'{15}',{16},{17},{18},{19})",
                                    obj.ProductID, Library.CheckEscape(obj.ProductName), Library.CheckEscape(obj.Description), obj.Price, obj.ImportedFrom,
                                    obj.DistributionDateTime, obj.CreatedDateTime, obj.UpdateDate,
                                    obj.status, obj.LangID, ((obj.IsTobbacoProduct != null && obj.IsTobbacoProduct.Value) ? 1 : 0), (obj.IsPromotional ? 1 : 0), obj.CatID,
                                    obj.BrandID, obj.StyleID, Library.CheckEscape(obj.UOM), obj.IsDeleted,
                                   ((obj.SRCHoneySellable == false) ? 0 : 1), ((obj.SRCHoneyReturnable == false) ? 0 : 1),
                                   ((obj.SRCCanIOrder == false) ? 0 : 1));


                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial ProductMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Products Completed");

                #region "Get Product Document"
                if (objLoginResponse.lstProductDocument != null && objLoginResponse.lstProductDocument.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (ProductDocumentConcateEntity obj in objLoginResponse.lstProductDocument)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into ProductAdditionalDocument(ProductAdditionalDocumentID, ProductID, DocumentFileName, ImportedFrom, DocumentType," +
                                                 "LangID, Priority, UpdatedDate, LocalFilePath, Status, [IsDownload])"
                                                        + " values ('{0}',{1},'{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}', 0)",
                                                     obj.ProductAdditionalDocumentID, obj.ProductID, Library.CheckEscape(obj.DocumentFileName), obj.ImportedFrom,
                                                     Library.CheckEscape(obj.DocumentType), obj.LangID, obj.Priority, obj.UpdatedDate,
                                                      Library.CheckEscape(obj.DocumentFileName), obj.Status);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial ProductAdditionalDocument", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Products Documents Completed");

                #region "States"
                if (objLoginResponse.lstState != null && objLoginResponse.lstState.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (StateMasterEntity obj in objLoginResponse.lstState)
                        {
                            insert.CommandText = "INSERT OR REPLACE into StateMaster(StateName, StateID, CustomStatement, UpdateDate) values ("
                                + string.Format("'{0}',{1},'{3}','{2}')", Library.CheckEscape(obj.StateName), obj.StateID, obj.CustomStatement, obj.Updateddate);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial StateMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("States Completed");

                #region "City Master"
                if (objLoginResponse.lstCity != null && objLoginResponse.lstCity.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (CityMasterEntity obj in objLoginResponse.lstCity)
                        {
                            insert.CommandText = "INSERT OR REPLACE into CityMaster(CityID, CityName, StateId, UpdateDate) values ("
                            + string.Format("{0},'{1}',{2},'{3}')", obj.CityID, Library.CheckEscape(obj.CityName), obj.StateID, obj.Updateddate);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial CityMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("City Completed");

                #region "Get Zones"
                if (objLoginResponse.lstZone != null && objLoginResponse.lstZone.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (ZoneMasterEntity obj in objLoginResponse.lstZone)
                        {
                            insert.CommandText = "INSERT OR REPLACE into ZoneMaster(ZoneID, ZoneName, UpdateDate) values ("
                                        + string.Format("{0},'{1}','{2}')", obj.ZoneID, Library.CheckEscape(obj.ZoneName), obj.UpdatedDate);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial ZoneMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Zone Completed");

                #region "Get Regions"
                if (objLoginResponse.lstRegion != null && objLoginResponse.lstRegion.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (RegionMasterEntity obj in objLoginResponse.lstRegion)
                        {
                            insert.CommandText = "INSERT OR REPLACE into RegionMaster(RegionID, Regioname, ZoneID, UpdateDate) values("
                                        + string.Format("{0},'{1}',{2},'{3}')", obj.RegionID, Library.CheckEscape(obj.RegionName), obj.ZoneID, obj.Updateddate);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial RegionMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Regions Completed");

                #region "Territory Master"
                if (objLoginResponse.lstTerritoty != null && objLoginResponse.lstTerritoty.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (TerritoryMasterEntity obj in objLoginResponse.lstTerritoty)
                        {
                            string territoryNumber = Library.CheckEscape(obj.TerritoryName);
                            if (!String.IsNullOrEmpty(territoryNumber))
                            {
                                if (territoryNumber.Contains("Territory"))
                                {
                                    territoryNumber = territoryNumber.Remove(0, 9);
                                    territoryNumber = territoryNumber.Trim();

                                }
                            }

                            insert.CommandText = "INSERT OR REPLACE into TerritoryMaster(TerritoryID, TerritoryName, RegionID, UpdateDate,TerritoryNumber) values("
                                        + string.Format("{0},'{1}',{2},'{3}','{4}')", obj.TerritoryID, Library.CheckEscape(obj.TerritoryName), obj.RegionID, obj.UpdatedDate, territoryNumber);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial TerritoryMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Territoty Completed");

                #region "Customers"
                if (objLoginResponse.lstCustomer != null && objLoginResponse.lstCustomer.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (CustomerMasterEntity objCustomer in objLoginResponse.lstCustomer)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into CustomerMaster(CustomerID, CustomerName, AccountType, DistributorID, AccountResponsibility, Fax, Phone, EmailID, Team, TerritoryID," +
                                   " Broker, AssociaatedInternalSalesGuy, AccountClassification, Buyer, StoreCount, SupplyChainID, ManagerName, GeneralComments, ImportedFrom, DeviceCustomerID," +
                                   " IsExported, PhysicalAddress, PhysicalAddressCityID, PhysicalAddressStateID, PhysicalAddressZipCode, MailingAddress, MailingAddressCityID, MailingAddressStateID, MailingAddressZipID, ShippingAddress," +
                                   " ShippingAddressCityID, ShippingAddressStateID, ShippingAddressZipCode, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, RegionId, ZoneId, CreatePermanent," +
                                   " CustomerNumber, CopiedFields, Rank, isDeleted, Latitude, Longitude, YTD_CurrentYear, YTD_LastYear, YTD_CasesCurrentYear, YTD_CasesLastYear," +
                                   " PercentVarianceYTD, PercentVarianceMTD, AssignUserId, StateTobaccoLicense, RetailerLicense, RetailerSalesTaxCertificate, TaxStatement," +
                                   " ContactName,ContactRole,ContactEmail,ContactPhone,LastCallActivityDate,Cslyr,Target,Csytd,CSNeeded,Qualified,EarnedPoints,BonusPoints,NetPoints,NeededPoint,BuyType,TradeType,KeyAccountManagerName,VripOrTravel,VripYear,TravelYear," +
                                   " IsParent,Parent,Awards,Next,City,State,Rebate,PayerName,ParentName)"
                                   + " values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                   + "'{10}','{11}','{12}','{13}','{14}',{15},'{16}','{17}','{18}','{19}',"
                                   + "{20},'{21}','{22}',{23},'{24}','{25}','{26}',{27},'{28}','{29}',"
                                   + "'{30}',{31},'{32}','{33}','{34}','{35}','{36}',{37},{38},{39},"
                                   + "'{40}',{41},'{42}',{43},'{44}','{45}','{46}','{47}','{48}','{49}',"
                                   + "'{50}','{51}','{52}','{53}','{54}','{55}','{56}',"
                                   + "'{57}','{58}','{59}','{60}', '{61}', {62}, {63}, {64},{65},'{66}',{67},{68},{69},{70},'{71}','{72}','{73}','{74}','{75}','{76}','{77}','{78}',"
                                   + "'{79}','{80}','{81}','{82}','{83}','{84}','{85}')",
                                   objCustomer.CustomerID, Library.CheckEscape(objCustomer.CustomerName), objCustomer.AccountType, Library.CheckEscape(objCustomer.DistributorID), Library.CheckEscape(objCustomer.AccountResponsibility), objCustomer.Fax, Library.CheckEscape(objCustomer.Phone), Library.CheckEscape(objCustomer.EmailID), objCustomer.Team, objCustomer.TerritoryID,
                                   Library.CheckEscape(objCustomer.Broker), objCustomer.AssociatedInternalSalesGuy, objCustomer.AccountClassification, Library.CheckEscape(objCustomer.Buyer), objCustomer.StoreCount, objCustomer.SupplyChainID, Library.CheckEscape(objCustomer.ManagerName), Library.CheckEscape(objCustomer.NoteDescription), objCustomer.ImportedFrom, Library.CheckEscape(objCustomer.DeviceCustomerID),
                                   1, Library.CheckEscape(objCustomer.PhysicalAddress), Library.CheckEscape(objCustomer.PhysicalAddressCityID), objCustomer.PhysicalAddressStateID, Library.CheckEscape(objCustomer.PhysicalAddressZipCode), Library.CheckEscape(objCustomer.MailingAddress), Library.CheckEscape(objCustomer.MailingAddressCityID), objCustomer.MailingAddressStateID, Library.CheckEscape(objCustomer.MailingAddressZipCode), Library.CheckEscape(objCustomer.ShippingAddress),
                                   Library.CheckEscape(objCustomer.ShippingAddressCityID), objCustomer.ShippingAddressStateID, Library.CheckEscape(objCustomer.ShippingAddressZipCode), objCustomer.CreateDate, objCustomer.CreatedBy, objCustomer.Updatedate, objCustomer.UpdatedBy, objCustomer.RegionID, objCustomer.ZoneID,
                                   (objCustomer.IsCreatePermanent == null ? 0 : (objCustomer.IsCreatePermanent == true ? 1 : 0)), objCustomer.CustomerNumber, 0, objCustomer.ranking, (objCustomer.deleted == null ? 0 : (objCustomer.deleted == true ? 1 : 0)), objCustomer.Latitude, objCustomer.Longitude, objCustomer.YTDCurrentYear, objCustomer.YTDCasesLastYear, objCustomer.YTDCasesCurrentYear, objCustomer.YTDCasesLastYear,
                                   objCustomer.VarianceYTD, objCustomer.VarianceMTD, objCustomer.AssignUserId, Library.CheckEscape(objCustomer.StateTobaccoLicense), Library.CheckEscape(objCustomer.RetailerLicense), Library.CheckEscape(objCustomer.RetailerSalesTaxCertificate), Library.CheckEscape(objCustomer.TaxStatement),
                                   Library.CheckEscape(objCustomer.ContactName), Library.CheckEscape(objCustomer.ContactRole), Library.CheckEscape(objCustomer.ContactEmail), Library.CheckEscape(objCustomer.ContactPhone), objCustomer.LastCallActivityDate,
                                    objCustomer.Cslyr ?? 0, objCustomer.Target ?? 0, objCustomer.Csytd ?? 0, objCustomer.CSNeeded ?? 0, string.IsNullOrEmpty(objCustomer.Qualified) ? "" : objCustomer.Qualified, objCustomer.EarnedPoints ?? 0, objCustomer.BonusPoints ?? 0, objCustomer.NetPoints ?? 0, objCustomer.NeededPoint ?? 0, string.IsNullOrEmpty(objCustomer.BuyType) ? "" : objCustomer.BuyType, string.IsNullOrEmpty(objCustomer.TradeType) ? "" : objCustomer.TradeType,
                                    string.IsNullOrEmpty(objCustomer.KeyAccountManagerName) ? "" : objCustomer.KeyAccountManagerName, (objCustomer.VripOrTravel == null ? 0 : (objCustomer.VripOrTravel == true ? 1 : 0)), string.IsNullOrEmpty(objCustomer.VripYear) ? "" : objCustomer.VripYear, string.IsNullOrEmpty(objCustomer.TravelYear) ? "" : objCustomer.TravelYear,
                                    (objCustomer.IsParent == true ? 1 : 0), objCustomer.Parent, string.IsNullOrEmpty(objCustomer.Awards) ? "" : objCustomer.Awards, string.IsNullOrEmpty(objCustomer.Next) ? "" : objCustomer.Next, string.IsNullOrEmpty(objCustomer.City) ? "" : objCustomer.City, string.IsNullOrEmpty(objCustomer.State) ? "" : objCustomer.State, (objCustomer.Rebate) ?? 0,
                                    Library.CheckEscape(objCustomer.PayerName), Library.CheckEscape(objCustomer.ParentName)
                                    );  //Added Isparent & parent fields data in sqlite file
                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial CustomerMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("GetCustomerData Completed partial");

                #region "Customer Additional Document"
                if (objLoginResponse.lstCustomerDocs != null && objLoginResponse.lstCustomerDocs.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (CustomerDocumentEntity objCustomerDocument in objLoginResponse.lstCustomerDocs)
                        {
                            string[] strDocumentArray = objCustomerDocument.CustomerDocumentName.Split('|');
                            string[] strResponseCreateDateTime = objCustomerDocument.ResponseCreateDateTime.Split('|');
                            string[] strResponseUpdateTime = objCustomerDocument.ResponseUpdateDateTime.Split('|');
                            string[] strDocumentType = objCustomerDocument.DocumentType.Split('|');
                            string[] strDeviceDocId = objCustomerDocument.DeviceDocumentID.Split('|');
                            string[] CustomerDocumentIDConcate = objCustomerDocument.CustomerDocumentIDConcate.Split('|');
                            string[] IsDeletes = objCustomerDocument.IsDelete.Split('|');
                            string[] IsPublishedToChilds = objCustomerDocument.IsPublishedToChild.Split('|');

                            string temp = string.Empty;
                            foreach (string s in CustomerDocumentIDConcate)
                            {
                                temp += "|";

                            }

                            string[] CustomerDocumentDesConcate = !string.IsNullOrEmpty(objCustomerDocument.Description) ? objCustomerDocument.Description.Split('|') : temp.Split('|');

                            int Counter = 0;
                            foreach (string strFile in strDocumentArray)
                            {
                                if (!string.IsNullOrEmpty(strFile))
                                {
                                    try
                                    {
                                        string IsDelete = !string.IsNullOrEmpty(IsDeletes[Counter].ToString()) ? IsDeletes[Counter].ToLower().ToString() == "false" ? "0" : "1" : "0";
                                        string IsPublishedToChild = !string.IsNullOrEmpty(IsPublishedToChilds[Counter].ToString()) ? IsPublishedToChilds[Counter].ToLower().ToString() == "false" ? "0" : "1" : "0";

                                        insert.CommandText = string.Format("INSERT OR REPLACE into CustomerDocument(CustomerDocumentID, CustomerID, OriginalFileName, CustomerDocumentName, ImportedFrom," +
                                                  " IsExported, CreateDateTime, UpdateDateTime, CustomerDocDesc, CustomerDocType, DeviceDocID, IsDelete,IsPublishedToChild)"
                                                  + "values ({0},{1},'{2}','{3}',0,1,'{4}','{5}','{6}','{7}','{8}',{9},'{10}')",
                                                  CustomerDocumentIDConcate[Counter], objCustomerDocument.CustomerID, strFile, strFile, strResponseCreateDateTime[Counter], strResponseUpdateTime[Counter],
                                                  Library.CheckEscape(CustomerDocumentDesConcate[Counter]), strDocumentType[Counter], strDeviceDocId[Counter], IsDelete, IsPublishedToChild);

                                        insert.ExecuteNonQuery();
                                    }
                                    catch (Exception ex)
                                    {
                                        log.Error(ex);
                                    }
                                    finally
                                    {
                                        Counter++;
                                    }
                                }
                            }
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial CustomerDocument", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("GetCustomerData Documents Completed");

                #region "Contacts"
                if (objLoginResponse.lstContact != null && objLoginResponse.lstContact.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (ContactMasterEntity objContact in objLoginResponse.lstContact)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into ContactMaster(ContactID, DeviceContactID,"
                                    + "DeviceCustomerID, ImportedFrom, IsExported, IsDeleted,"
                                    + "CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ContactName, "
                                    + "ContactRole, ContactEmail,ContactPhone,ContactFax,RankID,PositionID,FirstName,LastName,ContactCellPhone,ContactNote)"
                                    + " values ({0}, '{1}', '{2}', '{3}', {4}, {5}, '{6}', '{7}', '{8}', '{9}', '{10}', '{11}',"
                                    + " '{12}', '{13}', '{14}', {15}, {16}, '{17}', '{18}', '{19}', '{20}')",
                                    objContact.ContactID, Library.CheckEscape(objContact.DeviceContactID),
                                    objContact.DeviceCustomerID, objContact.ImportedFrom, 1,
                                    (objContact.IsDeleted == true ? 1 : 0),
                                    objContact.CreateDate, objContact.CreatedBy, objContact.Updatedate,
                                    objContact.UpdatedBy, Library.CheckEscape(objContact.ContactName), Library.CheckEscape(objContact.ContactRole),
                                    Library.CheckEscape(objContact.ContactEmail), Library.CheckEscape(objContact.ContactPhone),
                                    Library.CheckEscape(objContact.ContactFax), objContact.RankID, objContact.PositionID,
                                    Library.CheckEscape(objContact.FirstName), Library.CheckEscape(objContact.LastName),
                                    Library.CheckEscape(objContact.ContactCellPhone),
                                    Library.CheckEscape(objContact.ContactNote));

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial ContactMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("GetContactData Completed");

                #region Commented
                ////TODO-Merge
                //#region "Customer Distributors"
                //if (objLoginResponse.lstCustomerDistributors != null && objLoginResponse.lstCustomerDistributors.Count > 0)
                //{
                //    if (conn.State == ConnectionState.Closed)
                //        conn.Open();

                //    SQLiteCommand insert = new SQLiteCommand(conn);
                //    SQLiteTransaction tx = conn.BeginTransaction();

                //    try
                //    {
                //        foreach (CustomerDistributorEntity objCustomerDistributor in objLoginResponse.lstCustomerDistributors)
                //        {
                //            insert.CommandText = string.Format("INSERT OR REPLACE into CustomerDistributor(DeviceCustomerID, DeviceDistributorID, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy)"
                //                    + " values ('{0}','{1}',{2},{3},'{4}','{5}','{6}','{7}')",
                //                    objCustomerDistributor.DeviceCustomerID, objCustomerDistributor.DeviceDistributorID, objCustomerDistributor.IsExported ? 1 : 0, objCustomerDistributor.IsDeleted ? 1 : 0,
                //                    objCustomerDistributor.CreateDate, objCustomerDistributor.CreatedBy, objCustomerDistributor.Updatedate, objCustomerDistributor.UpdatedBy);

                //            insert.ExecuteNonQuery();
                //        }
                //        tx.Commit();
                //        conn.Close();
                //    }
                //    catch (Exception ex)
                //    {
                //        tx.Rollback();
                //        conn.Close();
                //        log.Error(ex);
                //    }

                //    tx.Dispose();
                //    insert.Dispose();
                //}
                //#endregion
                //log.Info("GetCustomerDistributorData Completed");
                #endregion

                #region "Orders"
                if (objLoginResponse.lstOrders != null && objLoginResponse.lstOrders.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (OrderMasterEntity objOrder in objLoginResponse.lstOrders)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into OrderMaster(OrderID, CustomerID, CustomerDistributorID, DeviceOrderID, DeviceCustomerID, SalesType, ImportedFrom, IsExported, OrderAddress, OrderCityId," +
                                     " OrderZipCode, RetailerLicense, RetailerSalesTaxCertificate, RepublicSalesRepository, CustomStatement, CustomerShippingCityID, CustomerShippingZipCode, PrebookShipDate, CustomerSignatureFileName, CustomerComment," +
                                     " EmailRecipients, IsOrderEmailSent, IsOrderConfirmed, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, ZoneId, RegionId, TerritoryId," +
                                     " OrderMasterSellerRepTobacco, OrderMasterSellerName, CustomerName, DeviceDistId, StateTobaccoLicence, GrandTotal, CustomerShippingStateID, OrderDate, InvoiceNumber, CustomerParentID," +
                                     " OrderStateID, OpenOrderStatus, PrintName, PurchaseOrderNumber, IsVoided, [IsDownload],TransactionId,TransactionStatus,TenderID,AuthResultCode,ReceiptNumber,CreatedAt,CardBrand,CCLastFourDigit, ShippingCompany, TrackingNumber, TrackingURL)"
                                     + "values ({0},{1},{2},'{3}','{4}','{5}',{6},{7},'{8}','{9}',"
                                     + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}',"
                                     + "'{20}',{21},{22},'{23}','{24}','{25}','{26}',{27},{28},{29},"
                                     + "'{30}','{31}','{32}','{33}','{34}','{35}',{36},'{37}','{38}',{39},"
                                     + "{40},{41},'{42}','{43}',{44},{45},'{46}','{47}','{48}','{49}','{50}','{51}','{52}','{53}', '{54}','{55}','{56}')",
                                     objOrder.OrderID, objOrder.CustomerID, objOrder.CustomerDistributorID, objOrder.DeviceOrderID, objOrder.DeviceCustomerID, objOrder.SalesType, 0, 1, Library.CheckEscape(objOrder.OrderAddress), Library.CheckEscape(objOrder.OrderCityID),
                                     Library.CheckEscape(objOrder.OrderZipCode), Library.CheckEscape(objOrder.RetailerLicense), Library.CheckEscape(objOrder.RetailerSalesTaxCertificate), Library.CheckEscape(objOrder.RepublicSalesRepository), Library.CheckEscape(objOrder.CustomStatement), Library.CheckEscape(objOrder.CustomerShippingCityID), Library.CheckEscape(objOrder.CustomerShippingZipCode), objOrder.PrebookShipDate, Library.CheckEscape(objOrder.CustomerSignatureFileName), Library.CheckEscape(objOrder.CustomerComment),
                                     objOrder.EmailRecipients, (objOrder.IsOrderEmailSent == true ? 1 : 0), (objOrder.IsOrderConfirmed == true ? 1 : 0), objOrder.CreateDate, objOrder.CreatedBy, objOrder.UpdateDate, objOrder.UpdatedBy, objOrder.ZoneID, objOrder.RegionID, objOrder.TerritoryID,
                                     Library.CheckEscape(objOrder.SellerRepTobaccoPermitNo), Library.CheckEscape(objOrder.SellerName), Library.CheckEscape(objOrder.CustomerName), Library.CheckEscape(objOrder.DeviceDistributorID), Library.CheckEscape(objOrder.StateTobaccoLicense), objOrder.GrandTotal, (objOrder.CustomerShippingStateID == null ? 0 : objOrder.CustomerShippingStateID), objOrder.OrderDate, Library.CheckEscape(objOrder.InvoiceNumber), objOrder.CustomerParentID,
                                     (objOrder.OrderStateID == null ? 0 : objOrder.OrderStateID), (objOrder.OpenOrderstatus == null ? 0 : (objOrder.OpenOrderstatus == true ? 1 : 0)), Library.CheckEscape(objOrder.PrintName), Library.CheckEscape(objOrder.PurchaseOrderNumber), objOrder.IsVoided, 0, Library.CheckEscape(objOrder.TransactionId), Library.CheckEscape(objOrder.TransactionStatus), Library.CheckEscape(objOrder.TenderID), Library.CheckEscape(objOrder.AuthResultCode), Library.CheckEscape(objOrder.ReceiptNumber), objOrder.CreatedAt, Library.CheckEscape(objOrder.CardBrand), Library.CheckEscape(objOrder.CCLastFourDigit), Library.CheckEscape(objOrder.ShippingCompany), Library.CheckEscape(objOrder.TrackingNumber), Library.CheckEscape(objOrder.TrackingURL));

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial OrderMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Orders Completed");

                #region "Order Details"
                if (objLoginResponse.lstOrdersDetails != null && objLoginResponse.lstOrdersDetails.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (OrderDetailsEntity objOrderDetails in objLoginResponse.lstOrdersDetails)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into OrderDetail(OrderDetailId, OrderId, CategoryId, CategoryName, BrandId, BrandName, StyleId, StyleName,"
                                    + "ProductId, ProductName, isTobbaco, ProductDescription, Quantity, Price, CreatedDate, UpdatedDate, Unit,"
                                    + "Total, DeviceOrderID, CreditRequest)"
                                    + "values ({0},{1},{2},NULL,{3},NULL,{4},NULL,{5},NULL,"
                                    + "NULL,NULL,{6},{7},'{8}','{9}','{10}',0,'{11}','{12}')",
                                     objOrderDetails.OrderDetailID, objOrderDetails.OrderId, objOrderDetails.CategoryID, objOrderDetails.BrandIStyleID, objOrderDetails.StyleID
                                     , objOrderDetails.ProductID, objOrderDetails.Quantity, objOrderDetails.Price, objOrderDetails.CreateDate, objOrderDetails.UpdateDate,
                                     Library.CheckEscape(objOrderDetails.Units), objOrderDetails.DeviceOrderId, objOrderDetails.CreditRequest);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial OrderDetail", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Order Details Completed");

                #region "Get Call Activity"
                if (objLoginResponse.lstCallActivity != null && objLoginResponse.lstCallActivity.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        //updated function to add total car sales sold and amount value in db - AK 19-9-21
                        foreach (CallActivityEntity objCallActivity in objLoginResponse.lstCallActivity)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into CallActivityList(CallActivityID, CustomerID, UserID, ActivityType, Objective, Result, Comments, CreatedDate,"
                                   + "UpdateDate, CallDate, OrderID, SalesPerson, GratisProduct, CallActivityDeviceID, IsExported, isDeleted, CustomerIDERP, Hours,"
                                   + "TerritoryID, TerritoryName, IsVoided, WholesaleInvoiceFilePath, IsDownload, IsVoidedSync,CarSaleSold,GrandTotal)"
                                   + "values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                   + "'{10}',NULL,'{11}','{12}',1,{13},'CustomerIDERP','{14}',{15},'{16}',{17},'{18}',{19},{20},'{21}',{22})",
                                    objCallActivity.CallActivityID, objCallActivity.CustomerDeviceId, objCallActivity.UserID, Library.CheckEscape(objCallActivity.ActivityType), Library.CheckEscape(objCallActivity.Objective)
                                    , Library.CheckEscape(objCallActivity.Result), Library.CheckEscape(objCallActivity.Comments), objCallActivity.CreateDate
                                    , objCallActivity.UpdateDate, objCallActivity.CallDate, objCallActivity.OrderDeviceID, Library.CheckEscape(objCallActivity.GratisProductUsed)
                                    , objCallActivity.DeviceCallActivityID, (objCallActivity.IsDeleted == null ? 0 : (objCallActivity.IsDeleted == true ? 1 : 0))
                                    , objCallActivity.Hours, string.IsNullOrWhiteSpace(objCallActivity.TerritoryId) ? "0" : objCallActivity.TerritoryId, objCallActivity.TerritoryName, objCallActivity.IsVoided, objCallActivity.WholesaleInvoiceFilePath, 0, 1,
                                    objCallActivity.CarSalesSold, objCallActivity.Amount);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial CallActivityList", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Get Call Activity Completed");

                #region "Schedule Routes"
                if (objLoginResponse.lstSchedules != null && objLoginResponse.lstSchedules.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (ScheduleRoutesEntity objScheduleRoutes in objLoginResponse.lstSchedules)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into ScheduledRoutes(RouteName, StreetName, RouteId, StartDate, EndDate, UpdatedDate, UserId, Longitude, Latitude,"
                                      + "Zipcode, AddressName, RouteType, CityId, RouteBrief, HouseNo, City, StateProvinceRegion, Country, IsExported, CreatedDate, CreatedBy, ImportedFrom,"
                                      + "UpdatedBy, CustomerId, DeviceRouteId, IsDeleted, idAssignToTSM)"
                                      + "values ('{0}','{1}',{2},'{3}','{4}','{5}',{6},'{7}','{8}','{9}',"
                                      + "'{10}','{11}',0,'{12}','{13}','{14}',NULL,NULL,1,'{15}',"
                                      + "'{16}','0','{17}',0,'{18}',{19},{20})",
                                      Library.CheckEscape(objScheduleRoutes.RouteName), Library.CheckEscape(objScheduleRoutes.StreetName), objScheduleRoutes.RouteID, objScheduleRoutes.StartDate
                                      , objScheduleRoutes.EndDate, objScheduleRoutes.UpdateDate
                                      , objScheduleRoutes.UserID, objScheduleRoutes.Longitude, objScheduleRoutes.Latitude, Library.CheckEscape(objScheduleRoutes.ZipCode)
                                      , Library.CheckEscape(objScheduleRoutes.AddressName), Library.CheckEscape(objScheduleRoutes.RouteType), Library.CheckEscape(objScheduleRoutes.RouteDescription)
                                      , Library.CheckEscape(objScheduleRoutes.HouseNumber), Library.CheckEscape(objScheduleRoutes.CityID), objScheduleRoutes.CreatedDate, objScheduleRoutes.UserID,
                                      objScheduleRoutes.UserID, objScheduleRoutes.DeviceRouteID, (objScheduleRoutes.IsDeleted == null ? 0 : (objScheduleRoutes.IsDeleted == true ? 1 : 0)), objScheduleRoutes.AssignTSMID);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial ScheduledRoutes", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Schedule Routes Completed");

                #region "Route Station"
                if (objLoginResponse.lstRouteStation != null && objLoginResponse.lstRouteStation.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (RouteStationEntity objRoute in objLoginResponse.lstRouteStation)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into RouteStations(UserId, RouteStationId, RouteId, CustomerId, DeviceRouteId) "
                                 + "values ({0},{1},{2},{3},'{4}')",
                                 objRoute.UserID, objRoute.RouteStationID, objRoute.RouteId, objRoute.CustomerID, objRoute.DeviceRouteId);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial RouteStations", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Route Completed");

                #region "Customer Product"
                if (objLoginResponse.lstCustomerproducts != null && objLoginResponse.lstCustomerproducts.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (CustomerProductEntity objCustomerProduct in objLoginResponse.lstCustomerproducts)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into ProductDistribution(ID, ProductId, DistributionDate, CustomerId, CustomerProductID, UpdateDate, isExported, IsDeleted)"
                            + "values ({0},{1},'{2}',{3},'{4}','{5}',1,{6})",
                            objCustomerProduct.CustomerProductID, objCustomerProduct.ProductID, objCustomerProduct.LastDistributionRecordDate, objCustomerProduct.CustomerID,
                            objCustomerProduct.CustomerProductID, objCustomerProduct.UpdateDate, objCustomerProduct.IsDeleted);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial ProductDistribution", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }
                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Customer Product Completed");

                #region "Supply Chain"
                if (objLoginResponse.lstSupplyChain != null && objLoginResponse.lstSupplyChain.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (SupplyChainEntity objSupply in objLoginResponse.lstSupplyChain)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into SupplyChain(supplychainid, customerid, customerparentid, customername, createdate, updatedate, distributorid)" +
                            "values ({0},{1},{2},'{3}','{4}','{5}','{6}')",
                            objSupply.SupplyChainID, objSupply.CustomerID, objSupply.CustomerParentID, Library.CheckEscape(objSupply.CustomerName),
                            objSupply.CreateDate, objSupply.UpdateDate, Library.CheckEscape(objSupply.DistributorID));

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial SupplyChain", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Supply Chain Completed");

                #region "Account Classification"
                if (objLoginResponse.lstAccountClassificationTypeMaster != null && objLoginResponse.lstAccountClassificationTypeMaster.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (AccountClassificationTypeMasterEntity objAccount in objLoginResponse.lstAccountClassificationTypeMaster)
                        {
                            insert.CommandText = "INSERT OR REPLACE into Classification(AccountClassificationId, AccountClassificationName, CustomerType) values(" +
                                        string.Format("{0},'{1}',{2})", objAccount.AccountClassificationID, Library.CheckEscape(objAccount.AccountClassificationName),
                                        objAccount.CustomerType);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial Classification", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Account Classification Completed");

                #region "RankMaster"
                if (objLoginResponse.lstRanks != null && objLoginResponse.lstRanks.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (RankMasterEntity objRank in objLoginResponse.lstRanks)
                        {
                            insert.CommandText = "INSERT OR REPLACE into RankMaster(RankID,Rank,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy) values("
                                       + string.Format("{0},'{1}','{2}',{3},'{4}',{5})", objRank.RankID, objRank.Rank, objRank.CreatedDate, objRank.CreatedBy, objRank.UpdatedDate, objRank.UpdatedBy);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial RankMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("RankMaster Completed");

                #region "PositionMaster"
                if (objLoginResponse.lstPositions != null && objLoginResponse.lstPositions.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (PositionMasterEntity objPosition in objLoginResponse.lstPositions)
                        {
                            insert.CommandText = "INSERT OR REPLACE into PositionMaster(PositionID,Position,CreatedDate,CreatedBy,UpdatedDate,UpdatedBy) values("
                                       + string.Format("{0},'{1}','{2}',{3},'{4}',{5})", objPosition.PositionID, objPosition.Position, objPosition.CreatedDate, objPosition.CreatedBy, objPosition.UpdatedDate, objPosition.UpdatedBy);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial PositionMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("PositionMaster Completed");

                #region "Distributor Master"
                if (objLoginResponse.lstDistributor != null && objLoginResponse.lstDistributor.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (DistributorCustomerMasterEntity objDistributor in objLoginResponse.lstDistributor)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into DistributorMaster(CustomerID, CustomerName, AccountType, DistributorID, AccountResponsibility, Fax, Phone, EmailID, Team, TerritoryID,"
                                   + " Broker, AssociaatedInternalSalesGuy, AccountClassification, Buyer, ContactName, ContactRole, ContactEmail, ContactPhone, StoreCount, SupplyChainID,"
                                   + " ManagerName, GeneralComments, ImportedFrom, DeviceCustomerID, IsExported, PhysicalAddress, PhysicalAddressCityID, PhysicalAddressStateID, PhysicalAddressZipCode, MailingAddress,"
                                   + " MailingAddressCityID, MailingAddressStateID, MailingAddressZipID, ShippingAddress, ShippingAddressCityID, ShippingAddressStateID, ShippingAddressZipCode, CreatedDate, CreatedBy, UpdatedDate,"
                                   + " UpdatedBy, RegionId, ZoneId, CreatePermanent, CustomerNumber, CopiedFields, Rank, isDeleted, Latitude, Longitude,"
                                   + " YTD_CurrentYear, YTD_LastYear, YTD_CasesCurrentYear, YTD_CasesLastYear, PercentVarianceYTD, PercentVarianceMTD, AssignUserId, StateTobaccoLicense, RetailerLicense, RetailerSalesTaxCertificate,BuyType)"
                                   + "values ({0},'{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                   + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}',{19},"
                                   + "'{20}','{21}','{22}','{23}',{24},'{25}','{26}',{27},'{28}','{29}',"
                                   + "'{30}',{31},'{32}','{33}','{34}',{35},'{36}','{37}','{38}','{39}',"
                                   + "'{40}',{41},{42},{43},'{44}',{45},'{46}',{47},'{48}','{49}',"
                                   + "'{50}','{51}','{52}','{53}','{54}','{55}','{56}','{57}','{58}','{59}','{60}')",
                                   objDistributor.CustomerID, Library.CheckEscape(objDistributor.CustomerName), objDistributor.AccountType, Library.CheckEscape(objDistributor.DistributorID), Library.CheckEscape(objDistributor.AccountResponsibility), objDistributor.Fax, Library.CheckEscape(objDistributor.Phone), Library.CheckEscape(objDistributor.EmailID), objDistributor.Team, objDistributor.TerritoryID,
                                   Library.CheckEscape(objDistributor.Broker), objDistributor.AssociatedInternalSalesGuy, objDistributor.AccountClassification, Library.CheckEscape(objDistributor.Buyer), "", "", "", "", objDistributor.StoreCount, objDistributor.SupplyChainID,
                                   Library.CheckEscape(objDistributor.ManagerName), Library.CheckEscape(objDistributor.GeneralComments), objDistributor.ImportedFrom, Library.CheckEscape(objDistributor.DeviceCustomerID), 1, Library.CheckEscape(objDistributor.PhysicalAddress), Library.CheckEscape(objDistributor.PhysicalAddressCityID), objDistributor.PhysicalAddressStateID, Library.CheckEscape(objDistributor.PhysicalAddressZipCode), Library.CheckEscape(objDistributor.MailingAddress),
                                   Library.CheckEscape(objDistributor.MailingAddressCityID), objDistributor.MailingAddressStateID, Library.CheckEscape(objDistributor.MailingAddressZipCode), Library.CheckEscape(objDistributor.ShippingAddress), Library.CheckEscape(objDistributor.ShippingAddressCityID), objDistributor.ShippingAddressStateID, Library.CheckEscape(objDistributor.ShippingAddressZipCode), objDistributor.CreateDate, objDistributor.CreatedBy, objDistributor.Updatedate,
                                   objDistributor.UpdatedBy, objDistributor.RegionID, objDistributor.ZoneID, (objDistributor.IsCreatePermanent == null ? 0 : (objDistributor.IsCreatePermanent == true ? 1 : 0)), objDistributor.CustomerNumber, 0, objDistributor.ranking, (objDistributor.deleted == null ? 0 : (objDistributor.deleted == true ? 1 : 0)), objDistributor.Latitude, objDistributor.Longitude,
                                   objDistributor.YTDCurrentYear, objDistributor.YTDCasesLastYear, objDistributor.YTDCasesCurrentYear, objDistributor.YTDCasesLastYear, objDistributor.VarianceYTD, objDistributor.VarianceMTD, objDistributor.AssignUserId, Library.CheckEscape(objDistributor.StateTobaccoLicense), Library.CheckEscape(objDistributor.RetailerLicense), Library.CheckEscape(objDistributor.RetailerSalesTaxCertificate), objDistributor.BuyType);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial DistributorMaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Distributor Master Completed");

                #region "Configuration Master"
                if (objLoginResponse.lstConfigurationM != null && objLoginResponse.lstConfigurationM.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (ConfigurationEntity obj in objLoginResponse.lstConfigurationM)
                        {
                            insert.CommandText = "INSERT OR REPLACE into Configuration(ConfigID, KEYName, KEYValue) values ("
                                    + string.Format("{0},'{1}','{2}')", obj.ConfigID, obj.KEYName, obj.KEYValue);
                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial Configuration", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Configuration Master Completed");

                #region "Order History Email"

                if (objLoginResponse.lstOrderHistoryEmail != null && objLoginResponse.lstOrderHistoryEmail.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (OrderHistoryEmailEntity objOrderHistory in objLoginResponse.lstOrderHistoryEmail)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into OrderHistoryEmail(Id,DeviceOrderID, EmailID, MemoField, IsEmailSent, UpdateDate, DeviceOrderEmailID, IsExported, UserID)"
                                    + "values ({0},'{1}','{2}','{3}',{4},'{5}','{6}',1,{7})",
                                    objOrderHistory.Id, objOrderHistory.DeviceOrderID ?? null, string.IsNullOrEmpty(objOrderHistory.EmailID) ? "" : objOrderHistory.EmailID, string.IsNullOrEmpty(objOrderHistory.MemoField) ? "" : objOrderHistory.MemoField, (objOrderHistory.IsEmailSent == true ? 1 : 0), string.IsNullOrEmpty(objOrderHistory.UpdatedDate) ? "" : objOrderHistory.UpdatedDate, string.IsNullOrEmpty(objOrderHistory.DeviceOrderEmailID) ? "" : objOrderHistory.DeviceOrderEmailID, objOrderHistory.UserID ?? null);
                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial OrderHistoryEmail", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }

                #endregion
                log.Info("Order History Email Completed");

                #region "Customer Distributors"

                if (objLoginResponse.lstCustomerDistributor != null && objLoginResponse.lstCustomerDistributor.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (CustomerDistributorEntity objCustomerDistributor in objLoginResponse.lstCustomerDistributor)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into CustomerDistributor(CustomerDistributorID,DistributorID, IsExported, IsDeleted, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy,DeviceCustomerID,DistributorPriority)"
                                   + "values ({0},{1},1,{2},'{3}',{4},'{5}',{6},'{7}',{8})",
                                   objCustomerDistributor.CustomerDistributorID, objCustomerDistributor.DistributorID, (objCustomerDistributor.IsDeleted == null ? 0 : (objCustomerDistributor.IsDeleted == true ? 1 : 0)), objCustomerDistributor.CreatedDate,
                                   objCustomerDistributor.CreatedBy, string.IsNullOrEmpty(objCustomerDistributor.UpdatedDate) ? "" : objCustomerDistributor.UpdatedDate, objCustomerDistributor.UpdatedBy,
                                   string.IsNullOrEmpty(objCustomerDistributor.DeviceCustomerID) ? "" : objCustomerDistributor.DeviceCustomerID, objCustomerDistributor.DistributorPriority);//added DistributorPriority column 
                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial CustomerDistributor", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }

                #endregion
                log.Info("Customer Distributor Completed");

                #region "LnkRackItems"

                if (objLoginResponse.LnkRackItems != null && objLoginResponse.LnkRackItems.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (MetaData.LnkRackItems ritem in objLoginResponse.LnkRackItems)
                        {
                            insert.CommandText = "INSERT OR REPLACE INTO LnkRackItems (ID, BrandId, ProductID, IsDeleted, Status, SortOrder) VALUES("
                                       + string.Format("{0}, {1}, {2} ,{3}, {4}, {5})", ritem.ID, ritem.BrandIStyleID, ritem.ProductID, (ritem.IsDeleted == null ? 0 : (ritem.IsDeleted == true ? 1 : 0)), (ritem.Status == null ? 0 : (ritem.Status == true ? 1 : 0)), Convert.ToInt32(ritem.SortOrder));

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial LnkRackItems", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }

                #endregion
                log.Info("LnkRackItems Completed");

                #region "LnkPopItems"

                if (objLoginResponse.LnkPopItems != null && objLoginResponse.LnkPopItems.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (MetaData.LnkPopItems ritem in objLoginResponse.LnkPopItems)
                        {
                            insert.CommandText = "INSERT OR REPLACE INTO LnkPopItems(ID, BrandId, ProductID, IsDeleted, Hierarchy1, Hierarchy2, Hierarchy3, Hierarchy4, Hierarchy5) VALUES("
                                       + string.Format("{0}, {1}, {2} ,{3},{4},{5},{6},{7},{8})", ritem.ID, ritem.BrandIStyleID, ritem.ProductID, (ritem.IsDeleted == null ? 0 : (ritem.IsDeleted == true ? 1 : 0)), ritem.Hierarchy1, ritem.Hierarchy2, ritem.Hierarchy3, ritem.Hierarchy4, ritem.Hierarchy5);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial LnkPopItems", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }

                #endregion
                log.Info("LnkPopItems Completed");

                #region "Promotion"
                string connString = ConfigurationManager.ConnectionStrings["DRLRepublicPromoAndContractADO"].ToString();

                using (SqlConnection connSQL = new SqlConnection(connString))
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        SqlCommand query = new SqlCommand("SELECT PromotionID, PromotionType, Convert(VARCHAR,StartDate,101) as StartDate,Convert(VARCHAR,EndDate,101) as EndDate,[1stPaymentID],[1stPaymentAmount],[2ndPaymentID] ,[2ndPaymentAmount],CustomerID FROM [PaymentRequest].[vHoneyPromotions] with(nolock) where PromotionType in ('TDS', 'Promotion', 'Trade Show', 'Ad Request', 'Tradeshow Request') and StartDate >= DATEADD(YEAR, -2, DATEADD(YY, DATEDIFF(YY,0,GETUTCDATE()), 0)) order by StartDate  desc", connSQL);

                        if (connSQL.State == ConnectionState.Closed)
                            connSQL.Open();
                        using (SqlDataReader reader = query.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                insert.CommandText = "INSERT OR REPLACE into PromotionMaster" +
                              "(PromotionId,PromotionPlanType" +
                              ",StartDate,EndDate,FirstPaymentID" +
                              ",FirstPaymentAmount,SecondPaymentID ,SecondPaymentAmount,CustomerID" +
                              ")values("
                               + string.Format("{0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}'" +
                               ")",
                                reader.GetInt32(0), Library.CheckEscape(reader.GetString(1))
                               , reader.IsDBNull(3) ? "" : reader.GetString(2), reader.IsDBNull(3) ? null : reader.GetString(3).ToString(), reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString()
                               , reader.IsDBNull(5) ? "" : reader.GetDecimal(5).ToString(), reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? null : reader.GetDecimal(7).ToString()
                               , reader.IsDBNull(8) ? "" : reader.GetInt64(8).ToString()
                                );

                                insert.ExecuteNonQuery();
                            }
                        }
                        connSQL.Close();
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        connSQL.Close();
                        LogError(UserID, "Partial Promotion", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Promotion Completed");

                #region "Contract"

                using (SqlConnection connSQL = new SqlConnection(connString))
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        SqlCommand query = new SqlCommand("SELECT PromotionID,PromotionType,Convert(VARCHAR,StartDate,101) as StartDate,NumberOfPayments,[1stPaymentID],[1stPaymentAmount],[2ndPaymentID] ,[2ndPaymentAmount],[3rdPaymentID],[3rdPaymentAmount],[4thPaymentID],[4thPaymentAmount],CustomerID FROM [PaymentRequest].[vHoneyPromotions] with(nolock) where PromotionType not in ('TDS', 'Promotion', 'Trade Show', 'Ad Request', 'Tradeshow Request') and StartDate >= DATEADD(YEAR, -2, DATEADD(YY, DATEDIFF(YY,0,GETUTCDATE()), 0)) order by StartDate  desc", connSQL);

                        if (connSQL.State == ConnectionState.Closed)
                            connSQL.Open();
                        using (SqlDataReader reader = query.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                insert.CommandText = "INSERT OR REPLACE into ContractMaster" +
                             "(ContractID,ContractPlanType,ContractYear,NumberOfPayments" +
                             ",FirstPaymentID,FirstPaymentAmount,SecondPaymentID ,SecondPaymentAmount" +
                             ",ThirdPaymentID,ThirdPaymentAmount,FourthPaymentID ,FourthPaymentAmount,CustomerID" +
                             ")values("
                                  + string.Format("{0},'{1}','{2}','{3}','{4}'" +
                                  ",'{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')",
                                   reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)),
                                   reader.IsDBNull(2) ? "" : reader.GetString(2),
                                   // AK Changes 18082020 prod issue.
                                   reader.IsDBNull(3) ? "" : reader.GetInt32(3).ToString()
                                   , reader.IsDBNull(4) ? "" : reader.GetInt32(4).ToString(), reader.IsDBNull(5) ? "" : reader.GetDecimal(5).ToString()
                                  , reader.IsDBNull(6) ? "" : reader.GetInt32(6).ToString(), reader.IsDBNull(7) ? "" : reader.GetDecimal(7).ToString()
                                  , reader.IsDBNull(8) ? "" : reader.GetInt32(8).ToString(), reader.IsDBNull(9) ? "" : reader.GetDecimal(9).ToString()
                                 , reader.IsDBNull(10) ? "" : reader.GetInt32(10).ToString(), reader.IsDBNull(11) ? "" : reader.GetDecimal(11).ToString()
                                 , reader.IsDBNull(12) ? "" : reader.GetInt64(12).ToString());
                                insert.ExecuteNonQuery();
                            }
                        }
                        connSQL.Close();
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        connSQL.Close();
                        LogError(UserID, "Partial ContractProgram", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }
                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Contract Completed");

                #region "VripTravel"

                if (objLoginResponse.ListTravel != null && objLoginResponse.ListVrip != null)
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        var Traveldata = objLoginResponse.ListTravel.FirstOrDefault();

                        if (Traveldata != null)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData(ProgramID, ProgramName, ProgramYear, ProgramType)"
                                     + " values ({0},'{1}',{2},'{3}')",
                                        Traveldata.TravelID, Traveldata.TravelerName, Traveldata.Year, "Travel");
                            insert.ExecuteNonQuery();
                        }

                        var Vripdata = objLoginResponse.ListVrip.FirstOrDefault();

                        if (Vripdata != null)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData(ProgramID, ProgramName, ProgramYear, ProgramType)"
                         + " values ({0},'{1}',{2},'{3}')",
                              Vripdata.VripID, Vripdata.VripName, Vripdata.Year, "Vrip");
                            insert.ExecuteNonQuery();
                        }

                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial VripTravelData", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }

                #endregion
                log.Info("VripTravel Completed");

                #region "PromoContract"

                using (SqlConnection connSQL = new SqlConnection(connString))
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        SqlCommand query = new SqlCommand("SELECT top 1 PromotionID,PromotionType, year(StartDate ),'Promotion' FROM [PaymentRequest].[vHoneyPromotions] where PromotionType  in ('TDS','Promotion','Trade Show','Ad Request','Tradeshow Request') order by (StartDate) desc", connSQL);

                        if (connSQL.State == ConnectionState.Closed)
                            connSQL.Open();
                        using (SqlDataReader reader = query.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData" +
                                    "(ProgramID, ProgramName, ProgramYear, ProgramType)"
                                 + " values ({0},'{1}',{2},'{3}')",
                              reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2), Library.CheckEscape(reader.GetString(3))
                              );
                                insert.ExecuteNonQuery();
                            }
                        }
                        connSQL.Close();
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        connSQL.Close();
                        LogError(UserID, "Partial Promotion Top data", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }
                    tx.Dispose();
                    insert.Dispose();
                }

                using (SqlConnection connSQL = new SqlConnection(connString))
                {

                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        SqlCommand query = new SqlCommand("SELECT top 1 PromotionID,PromotionType, year(StartDate ),'Contract' FROM [PaymentRequest].[vHoneyPromotions] where PromotionType not in ('TDS','Promotion','Trade Show','Ad Request','Tradeshow Request') order by (StartDate) desc", connSQL);

                        if (connSQL.State == ConnectionState.Closed)
                            connSQL.Open();
                        using (SqlDataReader reader = query.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                insert.CommandText = string.Format("INSERT OR REPLACE into VripTravelData" +
                                    "(ProgramID, ProgramName,ProgramYear, ProgramType)"
                                + " values ({0},'{1}',{2},'{3}')",
                                reader.GetInt32(0), Library.CheckEscape(reader.GetString(1)), reader.GetInt32(2), Library.CheckEscape(reader.GetString(3))
                              );
                                insert.ExecuteNonQuery();
                            }
                        }
                        connSQL.Close();
                        tx.Commit();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        connSQL.Close();
                        LogError(UserID, "Partial ContractProgram top data", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }
                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("PromoAndContract Completed");

                #region VripMaster Table


                if (objLoginResponse.ListVrip != null && objLoginResponse.ListVrip.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (VripEntity reader in objLoginResponse.ListVrip)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into VripMaster" +
                                                                    "(VripID,VripName,CustomerID,Cslyr,Target," +
                                                                    "Csytd,CSNeeded,Qualified,Rebate,Year,CreatedDate,UpdatedDate)"
                                            + " values ({0},'{1}','{2}','{3}','{4}'," +
                                            "'{5}','{6}','{7}','{8}','{9}','{10}','{11}'" +
                                            ")",
                                              reader.VripID, reader.VripName, reader.CustomerID.ToString(), reader.CSLYR.ToString(), reader.Target.ToString(), reader.CSYTD.ToString(), reader.CSNeeded.ToString(), reader.Qualified, reader.Rebate.ToString(), reader.Year, reader.CreatedDateTime, reader.UpdatedDateTime
                                      );

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial Vripmaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }


                #endregion
                log.Info("VripMaster Completed");

                #region TravelMaster Table

                if (objLoginResponse.ListTravel != null && objLoginResponse.ListTravel.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (TravelEntity reader in objLoginResponse.ListTravel)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into TravelMaster" +
                                                                                "(TravelID,Name,CustomerID,NeededPoint ,EarnedPoints,BonusPoints,NetPoints,Year,Awards,Next,City,State)"
                                                + " values ({0},'{1}','{2}','{3}','{4}'," +
                                                "'{5}','{6}','{7}','{8}','{9}','{10}','{11}'" +
                                                ")",
                                                  reader.TravelID, reader.TravelerName, reader.CustomerID.ToString(), reader.NeededPoint.ToString(), reader.EarnedPoints.ToString(), reader.BonusPoints.ToString(), reader.NetPoints.ToString(), reader.Year, reader.Awards, reader.Next, reader.City, reader.State);

                            insert.ExecuteNonQuery();
                        }
                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial travelmaster", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }

                #endregion
                log.Info("TravelMaster Completed");

                #region "Favorites"
                if (objLoginResponse.ListFavoriteEntity != null && objLoginResponse.ListFavoriteEntity.Any())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SQLiteCommand insert = new SQLiteCommand(conn);
                    SQLiteTransaction tx = conn.BeginTransaction();

                    try
                    {
                        foreach (GetFavorite_Result objFavorite in objLoginResponse.ListFavoriteEntity)
                        {
                            insert.CommandText = string.Format("INSERT OR REPLACE into Favorite(FavoriteId,CategoryId, CategoryName, BrandId, BrandName, StyleId, StyleName, ProductId, ProductName," +
                                " ProductDescription, DistributionRecord, Price, isTobbaco, CreatedDate, UpdatedDate, IsExported,UserId,isDeleted)"
                                     + "values ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',"
                                     + "'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')",
                                    objFavorite.FavoriteID, objFavorite.CatID, Library.CheckEscape(objFavorite.CategoryName), objFavorite.BrandID, Library.CheckEscape(objFavorite.BrandName), objFavorite.StyleID,
                                     Library.CheckEscape(objFavorite.StyleName), objFavorite.ProductID, Library.CheckEscape(objFavorite.ProductName),
                                     Library.CheckEscape(objFavorite.ProductDescription), objFavorite.DistributionRecord, objFavorite.Price, objFavorite.IsTobbaco,
                                     objFavorite.CreatedDate, objFavorite.UpdatedDate, 1, UserID.ToString(), Convert.ToInt32(objFavorite.IsDeleted));

                            insert.ExecuteNonQuery();
                        }


                        tx.Commit();
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        conn.Close();
                        LogError(UserID, "Partial Favorites", ex.Message.ToString(), insert.CommandText);
                        log.Error(ex);
                    }

                    tx.Dispose();
                    insert.Dispose();
                }
                #endregion
                log.Info("Favorites Completed");

                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn.Dispose();
            }

            using (ZipArchive zip = ZipFile.Open(strMainPartialPath + NewFileName + ".zip", ZipArchiveMode.Create))
            {
                zip.CreateEntryFromFile(strMainPartialPath + NewFileName + ".sqlite", "DRL.sqlite");
            }

            double _VersionNumber = 0;
            double.TryParse(VersionNumber.Replace(".", ""), out _VersionNumber);
            if (_VersionNumber >= Convert.ToDouble(ConfigurationManager.AppSettings["VersionNumber"].ToString()))
            {
                NewFileName = NewFileName + ".zip";
            }
            else
            {
                NewFileName = NewFileName + ".sqlite";
            }

            return NewFileName;
        }
        #endregion

        #region DeleteUserSyncFile
        public bool DeleteUserSyncFile(string FileName)
        {
            bool result = false;
            try
            {
                DirectoryInfo d = new DirectoryInfo(strMainPartialPath);
                foreach (FileInfo file in d.GetFiles())
                {
                    try
                    {
                        if (file.Name.ToLower() == FileName)
                        {
                            file.Delete();
                            result = true;
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
            return result;
        }
        #endregion

        #region DeleteFiles
        public void DeleteFiles()
        {
            DirectoryInfo d = new DirectoryInfo(strMainPath);//Assuming Test is your Folder
                                                             //FileInfo[] Files = d.GetFiles("*.sqlite"); //Getting Text files
            FileInfo[] Files = d.GetFiles(); //Getting Text files
            string str = "";
            int hours = -48;
            List<string> lstfiles = new List<string>();
            List<string> lstOldFiles = new List<string>();
            List<string> lstFinalfiles = new List<string>();

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                lstfiles = (from x in dbml.UserMasters
                            select x.UserFileName).ToList();

                lstOldFiles = (from x in dbml.UserOldSQLiteFiles
                               select x.LastFileName).ToList();
            }
            try
            {
                hours = Convert.ToInt32(ConfigurationManager.AppSettings.GetValues("FileDeleteHours").FirstOrDefault());
                lstfiles.AddRange(lstOldFiles);
                log.Info("total : " + lstfiles.Count.ToString());
            }
            catch (Exception ex)
            {
                log.Error("DeleteFiles" + ex);
            }

            foreach (var item in lstfiles)
            {
                if (item != null)
                {
                    if (item.Split('.').Length > 1)
                        lstFinalfiles.Add(item.Split('.')[0]);
                    else
                        lstFinalfiles.Add(item);
                }
            }

            foreach (FileInfo file in Files)
            {
                string tmpFileName = string.Empty;
                if (file.Name.Split('.').Length > 1)
                    tmpFileName = file.Name.Split('.')[0];
                else
                    tmpFileName = file.Name;

                if (!file.Name.ToLower().Contains("blank") && file.LastWriteTime < DateTime.Now.AddHours(hours) && (lstFinalfiles.Where(p => p.Contains(tmpFileName)).Count() == 0))
                {
                    try
                    {
                        System.IO.File.Delete(strMainPath + file.Name);
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }
            }

        }
        public void DeleteSqlLiteFiles()
        {
            DirectoryInfo d = new DirectoryInfo(strSqlLitePath);//Assuming Test is your Folder
                                                                //FileInfo[] Files = d.GetFiles("*.sqlite"); //Getting Text files
            FileInfo[] Files = d.GetFiles(); //Getting Text files
            string str = "";
            int hours = -48;
            List<string> lstfiles = new List<string>();
            List<string> lstOldFiles = new List<string>();
            List<string> lstFinalfiles = new List<string>();

            //using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            //{
            //    lstfiles = (from x in dbml.UserMasters
            //                select x.UserFileName).ToList();

            //    lstOldFiles = (from x in dbml.UserOldSQLiteFiles
            //                   select x.LastFileName).ToList();
            //}
            //try
            //{
            //    hours = Convert.ToInt32(ConfigurationManager.AppSettings.GetValues("FileDeleteHours").FirstOrDefault());
            //    lstfiles.AddRange(lstOldFiles);
            //    log.Info("total : " + lstfiles.Count.ToString());
            //}
            //catch (Exception ex)
            //{
            //    log.Error("DeleteFiles" + ex);
            //}

            //foreach (var item in lstfiles)
            //{
            //    if (item != null)
            //    {
            //        if (item.Split('.').Length > 1)
            //            lstFinalfiles.Add(item.Split('.')[0]);
            //        else
            //            lstFinalfiles.Add(item);
            //    }
            //}

            foreach (FileInfo file in Files)
            {
                string tmpFileName = string.Empty;
                if (file.Name.Split('.').Length > 1)
                    tmpFileName = file.Name.Split('.')[0];
                else
                    tmpFileName = file.Name;

                if (!file.Name.ToLower().Contains("blank") && file.LastWriteTime < DateTime.Now.AddHours(hours) && (lstFinalfiles.Where(p => p.Contains(tmpFileName)).Count() == 0))
                {
                    try
                    {
                        System.IO.File.Delete(strSqlLitePath + file.Name);
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }
            }

        }
        #endregion

        #region DeleteAllFiles
        public void DeleteAllFiles()
        {
            DirectoryInfo d = new DirectoryInfo(strMainPath);
            FileInfo[] Files = d.GetFiles();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    var objConfigurations = (from x in dbml.Configurations
                                             where x.KEYName == "SqliteTableStructureChange"
                                             select x).FirstOrDefault();
                    if (objConfigurations != null && objConfigurations.KEYValue != "" && objConfigurations.KEYValue == "1")
                    {
                        log.Info("Delete All File Started");
                        string fileName = "log_" + System.DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".txt";
                        string path = strMainPath + fileName;
                        if (!File.Exists(path))
                        {
                            using (StreamWriter sw = File.CreateText(path))
                            {
                                foreach (FileInfo file in Files)
                                {

                                    if (!file.Name.ToLower().Contains("blank"))
                                    {
                                        try
                                        {
                                            System.IO.File.Delete(strMainPath + file.Name);
                                        }
                                        catch (Exception ex)
                                        {

                                            sw.WriteLine("Error in delete file for SQLite table structure change " + file.Name + " - " + ex);
                                            log.Error("Error in delete file for SQLite table structure change " + file.Name + " - " + ex);
                                        }
                                    }
                                }
                            }
                        }
                        objConfigurations.KEYValue = "0";
                        dbml.SaveChanges();
                        log.Info("Delete All File Completed");
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

        }

        public void DeleteAllSqlLiteFiles()
        {
            DirectoryInfo d = new DirectoryInfo(strSqlLitePath);
            FileInfo[] Files = d.GetFiles();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    var objConfigurations = (from x in dbml.Configurations
                                             where x.KEYName == "SqliteTableStructureChange"
                                             select x).FirstOrDefault();
                    if (objConfigurations != null && objConfigurations.KEYValue != "" && objConfigurations.KEYValue == "1")
                    {
                        log.Info("Delete All File Started");
                        string fileName = "log_" + System.DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".txt";
                        string path = strSqlLitePath + fileName;
                        if (!File.Exists(path))
                        {
                            using (StreamWriter sw = File.CreateText(path))
                            {
                                foreach (FileInfo file in Files)
                                {

                                    if (!file.Name.ToLower().Contains("blank"))
                                    {
                                        try
                                        {
                                            System.IO.File.Delete(strSqlLitePath + file.Name);
                                        }
                                        catch (Exception ex)
                                        {

                                            sw.WriteLine("Error in delete file for SQLite table structure change " + file.Name + " - " + ex);
                                            log.Error("Error in delete file for SQLite table structure change " + file.Name + " - " + ex);
                                        }
                                    }
                                }
                            }
                        }
                        objConfigurations.KEYValue = "0";
                        //dbml.SaveChanges();
                        log.Info("Delete All File Completed");
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

        }
        #endregion

        #region DeleteUserSyncFileService
        public void DeleteUserSyncFileService(DateTime FileCreateddate)
        {
            try
            {
                DirectoryInfo d = new DirectoryInfo(strMainPartialPath);
                foreach (FileInfo file in d.GetFiles().Where(p => p.CreationTimeUtc <= FileCreateddate))
                {
                    try
                    {
                        file.Delete();
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }
        #endregion

        #region DeleteUserCustDocumentsFileService
        public void DeleteUserCustDocumentsFileService(DateTime FileCreateddate)
        {
            try
            {
                DirectoryInfo d = new DirectoryInfo(strMainUserCustDocPath);

                foreach (DirectoryInfo dir in d.GetDirectories().Where(p => p.CreationTimeUtc <= FileCreateddate))
                {
                    dir.Delete(true);
                }

                foreach (FileInfo file in d.GetFiles().Where(p => p.CreationTimeUtc <= FileCreateddate))
                {
                    try
                    {
                        using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                        {
                            UserMaster objUserMaster = dbml.UserMasters.Where(x => x.DocumentZIPFilePath.Contains(file.Name)).FirstOrDefault();
                            if (objUserMaster == null)
                            {
                                file.Delete();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }
        #endregion

        #region ReplaceInsertStatement
        private string ReplaceInsertStatement(bool IsLastSync)
        {
            return IsLastSync ? "INSERT OR REPLACE" : "INSERT";
        }
        #endregion

        #region FillLastCallActivityDate
        public void FillLastCallActivityDate()
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString()))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    log.Info("Start Execution SQL Procedure dbo.DRL_FillLastActivityCallDateOfCustomer");
                    using (SqlCommand command = new SqlCommand("dbo.DRL_FillLastActivityCallDateOfCustomer", connection, transaction))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        // Execute the stored procedure
                        command.ExecuteNonQuery();

                        // Commit the transaction
                        transaction.Commit();
                        Debug.WriteLine("Transaction committed successfully.");
                    }
                    log.Info("End Execution SQL Procedure dbo.DRL_FillLastActivityCallDateOfCustomer");
                }
                catch (Exception ex)
                {
                    // Rollback transaction in case of an error
                    transaction.Rollback();
                    Debug.WriteLine("Transaction rolled back due to an error: " + ex.Message);
                    log.Error(ex);
                }
            }
        }
        #endregion
    }
}

