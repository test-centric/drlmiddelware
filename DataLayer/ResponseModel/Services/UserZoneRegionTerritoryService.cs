using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DataLayer.MetaData;
using DataLayer.Model;
using DataLayer.ResponseModel;
using log4net;
using Newtonsoft.Json;
using Common.Extension;
using System.Globalization;
using System.Data;
using System.IO.Compression;
using System.Data.SqlClient;
using System.ComponentModel;

namespace DataLayer.Services
{
    public class UserZoneRegionTerritoryService
    {

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(UserZoneRegionTerritoryService));
        List<string> lstSuccess = new List<string>();
        List<string> lstError = new List<string>();
        #endregion

        #region Update KeyAccountManager Customer
        public List<UserMaster> GetAllUsers()
        {
            List<UserMaster> str = null;
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    str = (from cust in dbml.UserMasters
                           select cust).ToList();
                }
            }
            catch (Exception ex)
            {
                log.Error("GetAllUsers" + ex.Message);

            }
            return str;
        }

        public List<UserMasterCustomEntity> GetUserAccountKeys()
        {
            List<UserMasterCustomEntity> str = null;
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    str = (from cust in dbml.UserMasters
                           select new UserMasterCustomEntity() { Sugar_UserId = cust.Sugar_UserId, UserID = cust.UserID }).ToList();
                }
            }
            catch (Exception ex)
            {
                log.Error("GetAllUsers" + ex.Message);

            }
            return str;
        }

        public void UpdateKeyAccountManager(List<String> customerids, long UserId)
        {

            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    //Add logic for KEY ACCOUNT MANAGER
                    if (customerids != null && customerids.Count() > 0 && UserId > 0)
                    {
                        dbml.AddUserCustomer(UserId, customerids.ToComma(x => x));
                    }
                    else
                    {
                        var KAMUSER = (from KAM in dbml.UserCustomers
                                       where KAM.UserId == UserId
                                       select KAM).FirstOrDefault();
                        if (KAMUSER != null)
                        {
                            var UpdateUser = (from USER in dbml.UserMasters where USER.UserID == UserId select USER).FirstOrDefault();

                            if (UpdateUser != null)
                            {
                                if (!string.IsNullOrEmpty(KAMUSER.CustomerId))
                                {
                                    string[] arrcustomerids = KAMUSER.CustomerId.Split(',');

                                    if (arrcustomerids.Length > 0)
                                    {
                                        DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                                        for (int Update_cnt = 0; Update_cnt < arrcustomerids.Length; Update_cnt++)
                                        {
                                            long customerid = 0;
                                            long.TryParse(arrcustomerids[Update_cnt], out customerid);

                                            if (customerid > 0)
                                            {
                                                var UpdateCustomer = (from CUST in dbml.CustomerMasters where CUST.CustomerID == customerid select CUST).FirstOrDefault();
                                                if (UpdateCustomer != null)
                                                {
                                                    UpdateCustomer.UpdatedDate = dtCurrentUTC;
                                                }
                                            }
                                        }

                                        UpdateUser.CustomerTerritoryChangeDate = dtCurrentUTC; //new DateTime(dtCurrentUTC.Year, dtCurrentUTC.Month, dtCurrentUTC.Day, dtCurrentUTC.Hour, dtCurrentUTC.Minute, 0);
                                    }
                                }
                            }

                            dbml.UserCustomers.Remove(KAMUSER);
                            dbml.SaveChanges();
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                log.Error("UpdateKeyAccountManager:" + ex);
            }
        }
        #endregion
        
        #region "Get LAst Update Date For User"
        public DateTime GetLastSyncDate(string strServicename)
        {
            return UpdateSyncDate.GetSyncDate(Common.ServiceName.User);
        }
        #endregion

        #region "Get LAst Update Date For User"
        public DateTime GetLastSyncDateContact(string strServicename)
        {
            return UpdateSyncDate.GetSyncDate(Common.ServiceName.Contact);
        }
        #endregion

        #region "Get LAst Update Date For User"
        public DateTime GetLastSyncDateNote(string strServicename)
        {
            return UpdateSyncDate.GetSyncDate(Common.ServiceName.Note);
        }
        #endregion

        #region "Update Sugar Customer Ids"
        public void UpdateSugarCustomerId(Int64 CustomerId, string strSugarCustomerId, bool isDelete, bool UpdateDate = false, bool IsExport = false)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                CustomerMaster objCustomerMaster = (from x in dbml.CustomerMasters
                                                    where x.CustomerID == CustomerId
                                                    select x).FirstOrDefault();

                if (UpdateDate)
                {
                    objCustomerMaster.UpdatedDate = Common.Library.GetCurrentCSTTime();
                }

                objCustomerMaster.IsExported = true;
                if (!string.IsNullOrWhiteSpace(strSugarCustomerId))
                {
                    objCustomerMaster.SugarCustomerId = strSugarCustomerId;
                }
                objCustomerMaster.IsDeleted = isDelete;
                dbml.SaveChanges();
            }
        }
        #endregion

        #region "Update Sugar Contact Ids"
        public void UpdateSugarContactId(Int64 ContactID, string strSugarContactId, bool isDelete = false, bool UpdateDate = false, bool IsExport = false)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                ContactMaster objContactMaster = (from x in dbml.ContactMasters
                                                  where x.ContactID == ContactID
                                                  select x).FirstOrDefault();

                if (UpdateDate)
                {
                    objContactMaster.UpdatedDate = Common.Library.GetCurrentCSTTime();
                }

                objContactMaster.IsExported = true;
                objContactMaster.SugarContactId = strSugarContactId;
                objContactMaster.IsDeleted = isDelete;
                dbml.SaveChanges();
            }
        }
        #endregion

        #region "Update Sugar Note Ids"
        public void UpdateSugarNoteId(Int64 NoteID, string strSugarNoteId, bool isDelete = false, bool UpdateDate = false, bool IsExport = false)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                NoteMaster objNoteMaster = (from x in dbml.NoteMasters
                                            where x.NoteID == NoteID
                                            select x).FirstOrDefault();

                if (UpdateDate)
                {
                    objNoteMaster.UpdatedDate = Common.Library.GetCurrentCSTTime();
                }

                objNoteMaster.IsExported = true;
                objNoteMaster.SugarNoteId = strSugarNoteId;
                objNoteMaster.IsDeleted = isDelete;
                dbml.SaveChanges();
            }
        }
        #endregion

        #region "Update Users Update Date"
        public void SetSyncDate(DateTime? lastSyncDate = null)
        {
            UpdateSyncDate.SetCurrentSyncDate(Common.ServiceName.User, lastSyncDate);
        }

        public void SetDocumentSyncDate(DateTime? lastSyncDate = null)
        {
            UpdateSyncDate.SetCurrentSyncDate(Common.ServiceName.CustomerDocument, lastSyncDate);
        }
        #endregion

        #region "Update Contact/Note Update Date"
        public void SetSyncDate(string objServiceName, DateTime? syncDate = null)
        {
            UpdateSyncDate.SetCurrentSyncDate(objServiceName, syncDate);
        }
        #endregion

        private void DoCustomerDocumentZIPFile_DoWork(object sender, DoWorkEventArgs e)
        {
            UserMaster objUser = e.Argument as UserMaster;
            if (objUser != null)
            {
                string MainZipFilePath = string.Empty;
                string connectionString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();
                DateTime dtCurrentUTC = new DateTime();
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                }
                List<string> lstDocs = new List<string>();
                int PageSize = Convert.ToInt32(Configuration.Configuration.Instance.DefaultPagingLot());
                Double totalpage = 0;

                DataTable _dtTable = new DataTable();
                List<string> lstMain = new List<string>();
                List<string> lstPagingMain = new List<string>();

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster _UserMaster = dbml.UserMasters.Where(p => p.UserID == objUser.UserID).FirstOrDefault();

                    if (_UserMaster != null)
                    {
                        MainZipFilePath = _UserMaster.DocumentZIPFilePath;

                        _UserMaster.DocumentZIPFilePath = null;
                        dbml.SaveChanges();
                    }
                }

                try
                {
                    SqlParameter[] parameters = new SqlParameter[8];
                    parameters[0] = new SqlParameter("@UserID", objUser.UserID);
                    parameters[1] = new SqlParameter("@RoleID", objUser.RoleID);
                    parameters[2] = new SqlParameter("@SyncMode", true);
                    parameters[3] = new SqlParameter("@LoginDate", new DateTime(1900, 1, 1));
                    parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentUTC);
                    if (PageSize != 0)
                        parameters[5] = new SqlParameter("@PageSize", PageSize);
                    else
                        parameters[5] = new SqlParameter("@PageSize", null);
                    parameters[6] = new SqlParameter("@PageNo", 1);
                    parameters[7] = new SqlParameter("@TotalPage", totalpage);
                    parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                    parameters[7].Direction = ParameterDirection.Output;

                    DataSet ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerDocs", parameters);
                    int IntTotalPages = Convert.ToInt32(parameters[7].Value);

                    for (int counterpaging = 1; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        if (counterpaging != 1)
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserId", objUser.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUser.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", true);
                            parameters[3] = new SqlParameter("@LoginDate", new DateTime(1900, 1, 1));
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentUTC);
                            if (PageSize != 0)
                                parameters[5] = new SqlParameter("@PageSize", PageSize);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", totalpage);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;

                            ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerDocs", parameters);
                        }

                        try
                        {
                            if (ds != null && ds.Tables.Count > 0)
                            {
                                _dtTable = ds.Tables[0];
                                lstPagingMain = _dtTable.AsEnumerable().Select(r => r.Field<string>("OriginalFileName")).ToList();

                                if (lstPagingMain != null && lstPagingMain.Count > 0)
                                {
                                    lstMain.AddRange(lstPagingMain);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                            {
                                UserMaster _UserMaster = dbml.UserMasters.Where(p => p.UserID == objUser.UserID).FirstOrDefault();

                                if (_UserMaster != null)
                                {
                                    _UserMaster.DocumentZIPFilePath = MainZipFilePath;
                                    dbml.SaveChanges();
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                    {
                        UserMaster _UserMaster = dbml.UserMasters.Where(p => p.UserID == objUser.UserID).FirstOrDefault();

                        if (_UserMaster != null)
                        {
                            _UserMaster.DocumentZIPFilePath = MainZipFilePath;
                            dbml.SaveChanges();
                        }
                    }
                }

                try
                {
                    if (lstMain.Count > 0)
                    {
                        string strMainpath = Convert.ToString(ConfigurationManager.AppSettings["ServicePath"].ToString());
                        string strCustomerMainPath = @"\Content\Customer\";
                        string strCustomerZIPPath = @"\Content\CustomerZip\";

                        string NewFileName = objUser.UserID + "_" + Guid.NewGuid().ToString();

                        strCustomerZIPPath += NewFileName;
                        if (!System.IO.Directory.Exists(strMainpath + strCustomerZIPPath))
                            System.IO.Directory.CreateDirectory(strMainpath + strCustomerZIPPath);
                        else
                        {
                            System.IO.Directory.Delete(strMainpath + strCustomerZIPPath, true);
                            System.IO.Directory.CreateDirectory(strMainpath + strCustomerZIPPath);
                        }

                        bool IsSingleFile_Flag = false;

                        for (int _cnt = 0; _cnt < lstMain.Count; _cnt++)
                        {
                            try
                            {
                                string[] arrFileName = lstMain[_cnt].Split('/');
                                string FileName = arrFileName[arrFileName.Length - 1];
                                File.Copy(strMainpath + strCustomerMainPath + FileName,
                                    strMainpath + strCustomerZIPPath + "\\" + FileName, true);
                                IsSingleFile_Flag = true;
                            }
                            catch (Exception)
                            {
                            }
                        }

                        if (IsSingleFile_Flag)
                        {
                            ZipFile.CreateFromDirectory(strMainpath + strCustomerZIPPath,
                                strMainpath + strCustomerZIPPath + ".zip", CompressionLevel.Optimal, false);
                            //ZipFile.CreateFromDirectory(strMainpath + @"\Content\SRCZIPTest", strMainpath + @"\Content\SRCZIPTest" + ".zip", CompressionLevel.Optimal, false);

                            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                            {
                                UserMaster _UserMaster =
                                    dbml.UserMasters.Where(p => p.UserID == objUser.UserID).FirstOrDefault();

                                if (_UserMaster != null)
                                {
                                    _UserMaster.DocumentZIPFilePath = NewFileName + ".zip";
                                    dbml.SaveChanges();
                                }
                            }
                        }
                    }
                    else
                    {
                        using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                        {
                            UserMaster _UserMaster = dbml.UserMasters.Where(p => p.UserID == objUser.UserID).FirstOrDefault();

                            if (_UserMaster != null)
                            {
                                _UserMaster.DocumentZIPFilePath = "-1";
                                dbml.SaveChanges();
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                    {
                        UserMaster _UserMaster = dbml.UserMasters.Where(p => p.UserID == objUser.UserID).FirstOrDefault();

                        if (_UserMaster != null)
                        {
                            _UserMaster.DocumentZIPFilePath = MainZipFilePath;
                            dbml.SaveChanges();
                        }
                    }
                }

            }
        }
    }
}
