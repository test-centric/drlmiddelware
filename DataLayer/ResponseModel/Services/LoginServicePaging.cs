using Common.Extension;

using DataLayer.MetaData;
using DataLayer.Model;
using DataLayer.Services;

using log4net;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel.Services
{

    public class LoginServicePaging
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();
        Int64 DefaultPagingLot = Convert.ToInt64(ConfigurationManager.AppSettings["DefaultPagingLot"].ToString());
        Int64 CallActivityPagingLot = Convert.ToInt64(ConfigurationManager.AppSettings["CallActivityPagingLot"].ToString());

        private static readonly ILog log = LogManager.GetLogger(typeof(LoginServicePaging));

        public LoginServicePaging()
        {
            LogFactory.Configure();
        }

        #region Get LoginUsers
        public List<UserMasterEntity> GetLoginUsers(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<UserMasterEntity> lstLoginUsersEntity = new List<UserMasterEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);

                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetLoginUsers", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);

                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;

                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetLoginUsers", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error("LoginServicePaging GetLoginUsers " + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetLoginUsers_Result> lstLoginUsers = DataAccessHelper.ConvertToList<GetLoginUsers_Result>(dt);
                    if (lstLoginUsers != null && lstLoginUsers.Count > 0)
                    {
                        lstLoginUsersEntity = (from x in lstLoginUsers
                                               select new UserMasterEntity
                                               {
                                                   UserID = x.UserID,
                                                   UserName = x.UserName,
                                                   RoleID = x.RoleID,
                                                   FirstName = x.FirstName,
                                                   LastName = x.LastName,
                                                   EmailID = x.EmailID,
                                                   ContactNo = x.ContactNo,
                                                   CreatedBy = x.CreatedBy,
                                                   CreateDate = x.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                   ImportedFrom = x.ImportedFrom,
                                                   Location = x.Location,
                                                   ManagerID = x.ManagerID,
                                                   PIN = x.PIN,
                                                   SellerRepresentativeTobaccoPermitNo = x.SellerRepresentativeTobaccoPermitNo,
                                                   TerritoryID = (x.RoleID == (int)Common.Library.UserRole.RegionManager || x.RoleID == (int)Common.Library.UserRole.ZoneManager) ? (x.DefTerritoryId != null ? x.DefTerritoryId.ToString() + "," + x.TerritoryID : x.TerritoryID) : x.TerritoryID,
                                                   DefTerritoryId = x.DefTerritoryId != null ? x.DefTerritoryId : 0,
                                                   UpdatedBy = x.UpdatedBy,
                                                   UpdatedDate = x.UpdatedDate,
                                                   ZoneID = x.ZoneID,
                                                   RegionID = x.RegionID,
                                                   BDID = x.BDID,
                                                   AVPID = x.AVPID,
                                                   IsInActive = x.IsInActive ? 1 : 0,
                                                   IsDeleted = x.IsDeleted ? 1 : 0
                                               }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetLoginUsers " + ex.Message.ToString());
            }
            return lstLoginUsersEntity;
        }


        public async Task<IEnumerable<UserMasterEntity>> GetLoginUsersAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<UserMasterEntity> entities = new List<UserMasterEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);

                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;
                #endregion

                int i; UserMasterEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetLoginUsers", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new UserMasterEntity();
                        i = 0;
                        /**
                         * UserID,UserName,RoleID,FirstName,LastName,EmailID,ContactNo,CreatedBy,CreatedDate,ImportedFrom,
Location,ManagerID,PIN,SellerRepresentativeTobaccoPermitNo,TerritoryID,UpdatedBy,
UpdatedDate,ZoneID,RegionID,DefTerritoryId
                         */
                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UserID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UserName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RoleID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.FirstName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.LastName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.EmailID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactNo = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.CreateDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ImportedFrom = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Location = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ManagerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PIN = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.SellerRepresentativeTobaccoPermitNo = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TerritoryID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedDate = await reader.GetFieldValueAsync<DateTime>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ZoneID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RegionID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DefTerritoryId = await reader.GetFieldValueAsync<int>(i); }


                        if (entity.RoleID == (int)Common.Library.UserRole.RegionManager || entity.RoleID == (int)Common.Library.UserRole.ZoneManager)
                        {
                            if (entity.DefTerritoryId != null)
                            {
                                entity.TerritoryID = $"{entity.DefTerritoryId},{entity.TerritoryID}";
                            }
                        }
                        #endregion

                        entities.Add(entity);
                    }
                    );
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetLoginUsers " + ex.Message.ToString());
            }
            return entities;
        }
        #endregion

        #region Get Products
        public List<ProductMasterEntity> GetProducts(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<ProductMasterEntity> lstProductsEntity = new List<ProductMasterEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@TerritoryId", objUserMaster.TerritoryID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);

                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetProductsRoleWise", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {

                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@TerritoryId", objUserMaster.TerritoryID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;

                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetProductsRoleWise", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error("LoginServicePaging GetProductsRoleWise " + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetProductsRoleWise_Result> lstProducts = DataAccessHelper.ConvertToList<GetProductsRoleWise_Result>(dt);
                    if (lstProducts != null && lstProducts.Count > 0)
                    {
                        lstProductsEntity = (from pro in lstProducts
                                             select new ProductMasterEntity
                                             {
                                                 ProductID = pro.ProductID,
                                                 ProductName = pro.ProductName,
                                                 CreatedDateTime = pro.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                 Description = pro.Description,
                                                 ImportedFrom = pro.ImportedFrom,
                                                 IsPromotional = pro.IsPromotional,
                                                 Price = pro.Price,
                                                 status = pro.Status,
                                                 UpdateDate = pro.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                 LangID = pro.LangID,
                                                 StyleID = pro.StyleID,
                                                 BrandID = pro.BrandID,
                                                 CatID = pro.CatID,
                                                 IsTobbacoProduct = pro.IsTobbacoProduct,
                                                 UOM = pro.UOM != null ? pro.UOM : string.Empty,
                                                 IsDeleted = pro.IsDeleted ? 1 : 0,
                                                 SRCHoneySellable = Convert.ToBoolean(pro.SRCHoneySellable),
                                                 SRCHoneyReturnable = Convert.ToBoolean(pro.SRCHoneyReturnable),
                                                 SRCCanIOrder = Convert.ToBoolean(pro.SRCCanIOrder),
                                                 CustomerID = pro.CustomerID
                                             }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetProductsRoleWise " + ex.Message.ToString());
            }
            return lstProductsEntity;
        }

        public async Task<IEnumerable<ProductMasterEntity>> GetProductsAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<ProductMasterEntity> entities = new List<ProductMasterEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@TerritoryId", objUserMaster.TerritoryID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);

                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;
                #endregion

                int i; ProductMasterEntity productMasterEntity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetProductsRoleWise", parameters,
                    async (SqlDataReader reader) =>
                    {
                        productMasterEntity = new ProductMasterEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.ProductID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.ProductName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.StyleID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.Description = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.Price = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.IsPromotional = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.ImportedFrom = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.DistributionRecordedDate = await reader.GetFieldValueAsync<DateTime>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { //productMasterEntity.CreatedDate = reader.GetDateTime(i);
                            productMasterEntity.CreatedDateTime = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { //productMasterEntity.UpdatedDate = reader.GetDateTime(i);
                            productMasterEntity.UpdateDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.status = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.LangID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.UOM = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.IsTobbacoProduct = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.BrandID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.CatID = await reader.GetFieldValueAsync<long>(i); ; }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.IsDeleted = await reader.GetFieldValueAsync<bool>(i) ? 1 : 0; }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.SRCHoneyReturnable = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.SRCHoneySellable = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { productMasterEntity.SRCCanIOrder = await reader.GetFieldValueAsync<bool>(i); }
                        #endregion

                        entities.Add(productMasterEntity);
                    }
                    );
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetProductsAsync " + ex.Message.ToString());
            }
            return entities;
        }
        #endregion

        #region Get Products Additional Document
        public List<ProductDocumentConcateEntity> GetProductAddionalDocumentLogin(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<ProductDocumentConcateEntity> lstProductDocumentConcateEntity = new List<ProductDocumentConcateEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@TerritoryId", objUserMaster.TerritoryID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetProductAddionalDocumentLogin", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {

                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@TerritoryId", objUserMaster.TerritoryID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;

                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetProductAddionalDocumentLogin", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error("LoginServicePaging GetProductAddionalDocumentLogin " + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetProductAddionalDocumentLogin_Result> lstProductAddionalDocuments = DataAccessHelper.ConvertToList<GetProductAddionalDocumentLogin_Result>(dt);
                    if (lstProductAddionalDocuments != null && lstProductAddionalDocuments.Count > 0)
                    {
                        lstProductDocumentConcateEntity = (from producument in lstProductAddionalDocuments
                                                           select new ProductDocumentConcateEntity
                                                           {
                                                               ProductID = producument.Productid,
                                                               DocumentFileName = producument.DocumentFilePath,
                                                               DocumentType = producument.DocumentType,
                                                               ImportedFrom = producument.ImportedFrom,
                                                               LangID = producument.LangID,
                                                               Priority = producument.Priority,
                                                               UpdatedDate = producument.UpdatedDateTime,
                                                               ProductAdditionalDocumentID = producument.ProductAdditionalDocumentID,
                                                               Status = producument.Status
                                                           }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetProductAddionalDocumentLogin " + ex.Message.ToString());
            }
            return lstProductDocumentConcateEntity;
        }

        public async Task<IEnumerable<ProductDocumentConcateEntity>> GetProductAddionalDocumentLoginAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<ProductDocumentConcateEntity> entities = new List<ProductDocumentConcateEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@TerritoryId", objUserMaster.TerritoryID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;
                #endregion

                int i; ProductDocumentConcateEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetProductAddionalDocumentLogin", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new ProductDocumentConcateEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ProductID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ProductAdditionalDocumentID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DocumentFileName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ImportedFrom = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DocumentType = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.LangID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Priority = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedDate = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Status = await reader.GetFieldValueAsync<string>(i); }

                        #endregion

                        entities.Add(entity);
                    }
                    );
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :-Error>> GetProductAddionalDocumentLogin ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Customers
        public List<CustomerMasterEntity> GetCustomers(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<CustomerMasterEntity> lstCustomerEntity = new List<CustomerMasterEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[10];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@SearchText", null);
                if (DefaultPagingLot != 0)
                    parameters[4] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[4] = new SqlParameter("@PageSize", null);
                parameters[5] = new SqlParameter("@PageNo", 1);
                parameters[6] = new SqlParameter("@Orderby", null);
                parameters[7] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[8] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                parameters[9] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[9].Direction = ParameterDirection.Output;
                parameters[9].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerDataSqlite", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[9].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[10];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@SearchText", null);
                            if (DefaultPagingLot != 0)
                                parameters[4] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[4] = new SqlParameter("@PageSize", null);
                            parameters[5] = new SqlParameter("@PageNo", counterpaging);
                            parameters[6] = new SqlParameter("@Orderby", null);
                            parameters[7] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[8] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            parameters[9] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[9].Direction = ParameterDirection.Output;
                            parameters[9].Value = 0;

                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerDataSqlite", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCustomerDataSqlite 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetCustomerDataSqlite_Result> lstCustomer = DataAccessHelper.ConvertToList<GetCustomerDataSqlite_Result>(dt);
                    if (lstCustomer != null && lstCustomer.Count > 0)
                    {
                        lstCustomerEntity = (from cust in lstCustomer
                                             select new CustomerMasterEntity
                                             {
                                                 CustomerID = cust.CustomerID,
                                                 CustomerName = cust.CustomerName,
                                                 AccountType = cust.AccountType,
                                                 DistributorID = cust.CustomerDistConcate,
                                                 AccountResponsibility = cust.AccountResponsibility,
                                                 Fax = cust.Fax,
                                                 Phone = cust.Phone,
                                                 EmailID = cust.EmailID,
                                                 Team = cust.Team,
                                                 TerritoryID = cust.TerritoryID,
                                                 Broker = cust.Broker,
                                                 AssociatedInternalSalesGuy = cust.AssociatedInternalSalesGuy != null ? cust.AssociatedInternalSalesGuy : string.Empty,
                                                 AssignUserId = cust.AssignUserId != null ? cust.AssignUserId : string.Empty,
                                                 StoreCount = cust.StoreCount,
                                                 SupplyChainID = cust.SupplyChainID,
                                                 ManagerName = cust.ManagerName,
                                                 NoteDescription = cust.GeneralComments,
                                                 DeviceCustomerID = cust.DeviceCustomerID,
                                                 PhysicalAddress = cust.PhysicalAddress,
                                                 PhysicalAddressCityID = cust.PhysicalAddressCity,
                                                 PhysicalAddressStateID = cust.PhysicalAddressStateID,
                                                 PhysicalAddressZipCode = cust.PhysicalAddressZipCode,
                                                 MailingAddress = cust.MailingAddress,
                                                 MailingAddressCityID = cust.MailingAddressCity,
                                                 MailingAddressStateID = cust.MailingAddressStateID,
                                                 MailingAddressZipCode = cust.MailingAddressZipCode,
                                                 ShippingAddress = cust.ShippingAddress,
                                                 ShippingAddressCityID = cust.ShippingAddressCity,
                                                 ShippingAddressStateID = cust.ShippingAddressStateID,
                                                 ShippingAddressZipCode = cust.ShippingAddressZipCode,
                                                 CreateDate = cust.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                 CreatedBy = cust.CreatedBy,
                                                 Updatedate = cust.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                 UpdatedBy = cust.UpdatedBy,
                                                 ZoneID = cust.ZoneID,
                                                 RegionID = cust.RegionID,
                                                 IsCreatePermanent = cust.isCreatePermanent,
                                                 CustomerNumber = cust.CustomerNumber == null ? "" : Convert.ToString(cust.CustomerNumber).Trim(),
                                                 AccountClassification = cust.AccountClassification != null ? cust.AccountClassification.Value : 0,
                                                 ranking = cust.ranking,
                                                 deleted = cust.IsDeleted,
                                                 Buyer = cust.Buyer,
                                                 Longitude = cust.Longitude,
                                                 Latitude = cust.Latitude,
                                                 YTDCurrentYear = cust.YTDCurrentYear,
                                                 YTDLastYear = cust.YTDLastYear,
                                                 YTDCasesCurrentYear = cust.YTDCasesCurrentYear,
                                                 YTDCasesLastYear = cust.YTDCasesLastYear,
                                                 VarianceYTD = cust.VarianceYTD,
                                                 VarianceMTD = cust.VarianceMTD,
                                                 StateTobaccoLicense = cust.StateTobaccoLicense,
                                                 RetailerLicense = cust.RetailerLicense,
                                                 RetailerSalesTaxCertificate = cust.RetailerSalesTaxCertificate,
                                                 TaxStatement = cust.TaxStatement,
                                                 ContactName = cust.ContactName,
                                                 ContactEmail = cust.ContactEmail,
                                                 ContactPhone = cust.ContactPhone,
                                                 ContactRole = cust.ContactRole,
                                                 IsExported = true,

                                                 //Vrif Column                                                 
                                                 Cslyr = (cust.AccountType == 2) ? 0 : cust.Cslyr,
                                                 Target = (cust.AccountType == 2) ? 0 : cust.Target,
                                                 Csytd = (cust.AccountType == 2) ? 0 : cust.Csytd,
                                                 CSNeeded = (cust.AccountType == 2) ? 0 : cust.CSNeeded,
                                                 VripYear = string.IsNullOrEmpty(cust.VripYear) ? "" : cust.VripYear,

                                                 //Travel Column
                                                 EarnedPoints = (cust.AccountType == 2) ? 0 : cust.EarnedPoints,
                                                 BonusPoints = (cust.AccountType == 2) ? 0 : cust.BonusPoints,
                                                 TravelYear = string.IsNullOrEmpty(cust.TravelYear) ? "" : cust.TravelYear,

                                                 //Qualified = cust.Qualified,
                                                 NetPoints = (cust.AccountType == 2) ? 0 : cust.NetPoints,
                                                 NeededPoint = (cust.AccountType == 2) ? 0 : cust.NeededPoint,

                                                 //Vrip Or Travel Flag set
                                                 VripOrTravel = SetVripOrTravel(cust.AccountType, cust.Cslyr, cust.Target, cust.Csytd, cust.CSNeeded, cust.EarnedPoints, cust.BonusPoints,
                                                 cust.NetPoints, cust.NeededPoint),

                                                 //BuyType = cust.BuyType,
                                                 //TradeType = cust.TradeType,
                                                 LastCallActivityDate = (cust.CallDate.HasValue ? cust.CallDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : ""),

                                                 //Key Account Manager 
                                                 KeyAccountManagerName = cust.KeyAccountMngr,

                                                 //added two fields 
                                                 IsParent = cust.isParent,
                                                 Parent = cust.Parent,

                                                 Awards = cust.Awards,
                                                 Next = cust.Next,
                                                 City = cust.City,
                                                 State = cust.State,
                                                 Rebate = cust.Rebate,

                                                 //payer for dstributor iD
                                                 //Payer = cust.Payer,
                                                 PayerName = cust.PayerName,
                                                 ParentName = cust.ParentName,
                                                 ActivityComment = cust.ActivityComment,
                                                 ActivityCreator = cust.ActivityCreator,
                                                 IsAssociatedCustomer = cust.IsAssociatedCustomer,
                                                 OrderDeliveryWeekDays = cust.OrderDeliveryWeekDays

                                             }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCustomerDataSqlite 2 ", objUserMaster.UserID) + ex.Message.ToString());
            }
            return lstCustomerEntity;
        }

        public async Task<IEnumerable<CustomerMasterEntity>> GetCustomersAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<CustomerMasterEntity> entities = new List<CustomerMasterEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                #endregion
                int i; CustomerMasterEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetCustomerDataSqlite", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new CustomerMasterEntity();
                        i = 1;

                        #region Fields
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.RowNo = await reader.GetFieldValueAsync<long>(i); }
                        //i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AccountType = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceCustomerID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DistributorID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceDistributorCustomerID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AccountResponsibility = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AccountClassification = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Fax = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Phone = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.EmailID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Team = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ZoneID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RegionID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TerritoryID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Broker = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AssociatedInternalSalesGuy = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AssignUserId = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Buyer = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StoreCount = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.SupplyChainID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ManagerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.GeneralComments = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ImportedFrom = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsExported = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PhysicalAddress = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PhysicalAddressCityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PhysicalAddressStateID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PhysicalAddressZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MailingAddress = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MailingAddressCityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MailingAddressStateID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MailingAddressZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingAddress = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingAddressCityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingAddressStateID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingAddressZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreateDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Updatedate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.SugarCustomerId = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsCreatePermanent = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ranking = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.deleted = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Latitude = await reader.GetFieldValueAsync<double>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Longitude = await reader.GetFieldValueAsync<double>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.YTDCurrentYear = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.YTDLastYear = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.YTDCasesCurrentYear = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.YTDCasesLastYear = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.VarianceYTD = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.VarianceMTD = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.CustomerDistConcate = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StateTobaccoLicense = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RetailerLicense = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RetailerSalesTaxCertificate = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TaxStatement = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactEmail = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactRole = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactPhone = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.LastCallActivityDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Cslyr = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Target = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Csytd = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CSNeeded = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.VripYear = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.NeededPoint = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.EarnedPoints = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.BonusPoints = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.NetPoints = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TravelYear = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsParent = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Parent = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.KeyAccountManagerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Rebate = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Awards = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Next = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.City = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.State = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Payer = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PayerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ParentName = await reader.GetFieldValueAsync<string>(i); }


                        //Vrif Column                                                 
                        entity.Cslyr = (entity.AccountType == 2) ? 0 : entity.Cslyr;
                        entity.Target = (entity.AccountType == 2) ? 0 : entity.Target;
                        entity.Csytd = (entity.AccountType == 2) ? 0 : entity.Csytd;
                        entity.CSNeeded = (entity.AccountType == 2) ? 0 : entity.CSNeeded;

                        //Travel Column
                        entity.EarnedPoints = (entity.AccountType == 2) ? 0 : entity.EarnedPoints;
                        entity.BonusPoints = (entity.AccountType == 2) ? 0 : entity.BonusPoints;

                        //Qualified = cust.Qualified,
                        entity.NetPoints = (entity.AccountType == 2) ? 0 : entity.NetPoints;
                        entity.NeededPoint = (entity.AccountType == 2) ? 0 : entity.NeededPoint;

                        //Vrip Or Travel Flag set
                        entity.VripOrTravel = SetVripOrTravel(entity.AccountType, entity.Cslyr, entity.Target, entity.Csytd, entity.CSNeeded, entity.EarnedPoints, entity.BonusPoints, entity.NetPoints, entity.NeededPoint);


                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetCustomersAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        private bool SetVripOrTravel(long accountTypeId, int? cslyr, int? target, decimal? csytd, int? cSNeeded, int? earnedPoints, int? bonusPoints, int? netPoints, int? neededPoint)
        {
            bool setFalg = false;

            if (accountTypeId == 1)
            {
                //int? setecslyr = (cslyr == 2) ? 0 : cslyr; int? setTarget = target; decimal? setCsytd = csytd; int? setcSNeeded = cSNeeded; int? setEarnedPoints = earnedPoints;
                //int? setBonusPoints = bonusPoints; int? setNetPoints = netPoints; int? setNeededPoint = neededPoint;

                if ((cslyr == null && target == null && csytd == null && cSNeeded == null) &&
                    (earnedPoints == null && bonusPoints == null && netPoints == null && neededPoint == null))
                {
                    setFalg = false;
                }
                else
                {
                    setFalg = true;
                }
            }
            else if (accountTypeId == 2)
            {
                setFalg = false;
            }
            return setFalg;
        }
        #endregion

        #region Get Customer Docs
        public List<CustomerDocumentEntity> GetCustomerDocsLogin(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<CustomerDocumentEntity> lstCustomerDocsEntity = new List<CustomerDocumentEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@LoginDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerDocsLogin", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {

                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@LoginDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;
                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerDocsLogin", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCustomerDocsLogin", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetCustomerDocsLogin_Result> lstCustomerDocs = DataAccessHelper.ConvertToList<GetCustomerDocsLogin_Result>(dt);
                    if (lstCustomerDocs != null && lstCustomerDocs.Count > 0)
                    {
                        lstCustomerDocsEntity = (from custdoc in lstCustomerDocs
                                                 select new CustomerDocumentEntity
                                                 {
                                                     CustomerID = custdoc.CustomerID,
                                                     CustomerDocumentName = custdoc.CustomerDocumentPath,
                                                     ResponseCreateDateTime = custdoc.CreateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                     ResponseUpdateDateTime = custdoc.UpdateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                     CustomerDocumentID = custdoc.CustomerDocumentID,
                                                     OriginalFileName = custdoc.OriginalFileName,
                                                     DocumentType = custdoc.DocumentType,
                                                     DeviceDocumentID = custdoc.DeviceDocumentID,
                                                     Description = custdoc.Description,
                                                     IsDelete = custdoc.IsDelete ? "1" : "0",
                                                     IsPublishedToChild = custdoc.IsPublishedToChild ? "1" : "0"
                                                 }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCustomerDocsLogin ", objUserMaster.UserID) + ex.Message.ToString());
            }
            return lstCustomerDocsEntity;
        }

        public async Task<IEnumerable<CustomerDocumentEntity>> GetCustomerDocsLoginAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<CustomerDocumentEntity> entities = new List<CustomerDocumentEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@LoginDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                #endregion
                int i; CustomerDocumentEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetCustomerDocsLogin", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new CustomerDocumentEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerDocumentIDConcate = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OriginalFileName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerDocumentName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.ImportedFrom = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ResponseUpdateDateTime = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ResponseCreateDateTime = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceDocumentID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsDelete = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DocumentType = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Description = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsPublishedToChild = await reader.GetFieldValueAsync<string>(i); }

                        #endregion

                        entities.Add(entity);
                    }
                    , 2);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetCustomerDocsLoginAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Orders
        public List<OrderMasterEntity> GetOrders(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<OrderMasterEntity> lstOrderMasters = new List<OrderMasterEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerOrdersForUser", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;


                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerOrdersForUser", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetOrders 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetCustomerOrdersForUser_Result> lstOrders = DataAccessHelper.ConvertToList<GetCustomerOrdersForUser_Result>(dt);
                    if (lstOrders != null && lstOrders.Count > 0)
                    {
                        lstOrderMasters = (from order in lstOrders
                                           select new OrderMasterEntity
                                           {
                                               OrderID = order.OrderID,
                                               CustomerID = order.CustomerID,
                                               CustomerDistributorID = order.CustomerDistributorID.HasValue ? order.CustomerDistributorID.Value : 0,
                                               CreatedBy = order.CreatedBy,
                                               CreateDate = order.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                               CustomerShippingCityID = order.CustomerShippingCityID,
                                               CustomerShippingStateID = order.CustomerShippingStateID,
                                               CustomerShippingZipCode = order.CustomerShippingZipCode,
                                               CustomerSignatureFileName = order.CustomerSignatureFilePath,
                                               CustomStatement = order.CustomStatement,
                                               CustomerComment = order.CustomerComment,
                                               StateTobaccoLicense = order.StateTobaccoLicense,
                                               DeviceOrderID = order.DeviceOrderID,
                                               DeviceCustomerID = order.DeviceCustomerID,
                                               DeviceDistributorID = order.CustomerDeviceDistributorID,
                                               EmailRecipients = order.EmailRecipients,
                                               IsOrderConfirmed = order.IsOrderConfirmed,
                                               IsOrderEmailSent = order.IsOrderEmailSent,
                                               OrderAddress = order.OrderAddress,
                                               OrderCityID = order.OrderCityId,
                                               OrderZipCode = order.OrderZipCode,
                                               PrebookShipDate = order.PrebookShipDate.HasValue ? order.PrebookShipDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : "",
                                               RepublicSalesRepository = order.RepublicSalesRepository,
                                               RetailerLicense = order.RetailerLicense,
                                               RetailerSalesTaxCertificate = order.RetailerSalesTaxCertificate,
                                               SalesType = order.SalesType,
                                               UpdatedBy = order.UpdatedBy.Value,
                                               UpdateDate = order.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                               CustomerName = Convert.ToString(order.CustomerName),
                                               SellerName = Convert.ToString(order.SellerName),
                                               SellerRepTobaccoPermitNo = Convert.ToString(order.SellerRepTobaccoPermitNo),
                                               ZoneID = order.ZoneID,
                                               RegionID = order.RegionID,
                                               TerritoryID = order.TerritoryID,
                                               OpenOrderstatus = order.OpenOrderstatus,
                                               InvoiceNumber = order.InvoiceNumber,
                                               CustomerParentID = order.CustomerDistributorID.HasValue ? order.CustomerDistributorID.Value : 0,
                                               OrderNumber = order.OrderNumber,
                                               OrderDate = order.OrderDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                               GrandTotal = order.GrandTotal != decimal.Zero ? order.GrandTotal.ToString("0.00") : "0.00",
                                               OrderStateID = order.OrderStateId,
                                               PurchaseOrderNumber = order.PurchaseOrderNumber != null ? order.PurchaseOrderNumber : string.Empty,
                                               PrintName = !string.IsNullOrEmpty(order.PrintName) ? order.PrintName : string.Empty,
                                               IsVoided = order.IsVoided ? 1 : 0,
                                               TransactionId = order.TransactionId,
                                               TransactionStatus = order.TransactionStatus,
                                               TenderID = order.TenderID,
                                               AuthResultCode = order.AuthResultCode,
                                               ReceiptNumber = order.ReceiptNumber,
                                               CreatedAt = order.CreatedAt.HasValue ? order.CreatedAt.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : "",
                                               CardBrand = order.CardBrand,
                                               CCLastFourDigit = order.CCLastFourDigit,
                                               ShippingCompany = order.ShippingCompany,
                                               TrackingNumber = order.TrackingNumber,
                                               TrackingURL = order.TrackingURL,
                                               RetailDistributorNumber = order.RetailDistributorNumber
                                           }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetOrders 2 ", objUserMaster.UserID) + ex.Message.ToString());

            }
            return lstOrderMasters;
        }

        public async Task<IEnumerable<OrderMasterEntity>> GetOrdersAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<OrderMasterEntity> entities = new List<OrderMasterEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; OrderMasterEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetCustomerOrdersForUser", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new OrderMasterEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceOrderID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceCustomerID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerDistributorID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceDistributorID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.SalesType = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ImportedFrom = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsExported = (await reader.GetFieldValueAsync<bool>(i)) ? 1 : 0; }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.SellerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.SellerRepTobaccoPermitNo = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderAddress = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderCityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RetailerLicense = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RetailerSalesTaxCertificate = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RepublicSalesRepository = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomStatement = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerShippingCityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerShippingZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.PrebookShipDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerSignatureFileName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerComment = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.EmailRecipients = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsOrderEmailSent = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsOrderConfirmed = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.CreateDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.UpdateDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ZoneID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RegionID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TerritoryID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.SugarCRMOrderID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OpenOrderstatus = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.InvoiceNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderStateID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerShippingStateID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StateTobaccoLicense = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            decimal grandTotal = await reader.GetFieldValueAsync<decimal>(i);
                            entity.GrandTotal = grandTotal != decimal.Zero ? grandTotal.ToString("0.00") : "0.00";
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.OrderDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PurchaseOrderNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PrintName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsVoided = (await reader.GetFieldValueAsync<bool>(i)) ? 1 : 0; }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TransactionId = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TransactionStatus = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TenderID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AuthResultCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ReceiptNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.CreatedAt = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CardBrand = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CCLastFourDigit = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingCompany = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TrackingNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TrackingURL = await reader.GetFieldValueAsync<string>(i); }


                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetOrdersAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Order Details
        public List<OrderDetailsEntity> GetOrdersDetails(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<OrderDetailsEntity> lstOrderDetails = new List<OrderDetailsEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", 1);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;


                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerOrdersDetailsForUser", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", 1);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;


                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerOrdersDetailsForUser", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {

                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetOrdersDetails 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetCustomerOrdersDetailsForUser_Result> lstOrders = DataAccessHelper.ConvertToList<GetCustomerOrdersDetailsForUser_Result>(dt);
                    if (lstOrders != null && lstOrders.Count > 0)
                    {
                        lstOrderDetails = (from orderDetail in lstOrders
                                           select new OrderDetailsEntity
                                           {
                                               BrandIStyleID = orderDetail.BrandIStyleID,
                                               CategoryID = orderDetail.CategoryID,
                                               CreateDate = orderDetail.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                               OrderDetailID = orderDetail.OrderDetailID,
                                               OrderId = orderDetail.OrderId,
                                               Price = orderDetail.Price == null ? 0 : orderDetail.Price.Value,
                                               ProductID = orderDetail.ProductID,
                                               Quantity = orderDetail.Quantity,
                                               UpdateDate = orderDetail.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                               DeviceOrderId = orderDetail.DeviceOrderID,
                                               StyleID = orderDetail.StyleID,
                                               Units = orderDetail.Units.GetNullToEmpty(),
                                               CreditRequest = orderDetail.CreditRequest
                                           }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetOrdersDetails 2 ", objUserMaster.UserID) + ex.Message.ToString());

            }
            return lstOrderDetails;
        }

        public async Task<IEnumerable<OrderDetailsEntity>> GetOrdersDetailsAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<OrderDetailsEntity> entities = new List<OrderDetailsEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; OrderDetailsEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetCustomerOrdersDetailsForUser", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new OrderDetailsEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderDetailID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderId = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CategoryID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.BrandIStyleID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ProductID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Quantity = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Price = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.CreateDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.UpdateDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StyleID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Units = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceOrderId = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreditRequest = await reader.GetFieldValueAsync<string>(i); }

                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetOrdersDetailsAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Call Activity
        public List<CallActivityEntity> GetCallActivity(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<CallActivityEntity> lstCallActivity = new List<CallActivityEntity>();
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCallActivityLogin", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);

                if (ds != null && ds.Tables != null && ds.Tables[0] != null)
                {
                    dt.Merge(ds.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", 1);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;


                            ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCallActivityLogin", parameters);
                            dt.Merge(ds.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCallActivity 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetCallActivityLogin_Result> lstCallActivityMain = DataAccessHelper.ConvertToList<GetCallActivityLogin_Result>(dt);
                    if (lstCallActivityMain != null && lstCallActivityMain.Count > 0)
                    {

                        lstCallActivity = (from callactivity in lstCallActivityMain
                                           select new CallActivityEntity
                                           {
                                               ActivityType = callactivity.ActivityType,
                                               CallActivityID = callactivity.CallActivityId,
                                               CallDate = callactivity.CallDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                               Comments = callactivity.Comments,
                                               CreateDate = callactivity.CreateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                               CustomerID = callactivity.CustomerID,
                                               Objective = callactivity.Objective,
                                               Result = callactivity.Result,
                                               UserID = callactivity.UserId,
                                               UpdateDate = callactivity.UpdateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                               OrderDeviceID = callactivity.DeviceOrderid == null ? string.Empty : callactivity.DeviceOrderid,
                                               GratisProductUsed = callactivity.GratisProductUsed,
                                               IsDeleted = callactivity.IsDeleted,
                                               DeviceCallActivityID = callactivity.DeviceCallActivityID,
                                               CustomerDeviceId = String.IsNullOrEmpty(callactivity.DeviceCustomerID) ? string.Empty : callactivity.DeviceCustomerID,
                                               Hours = callactivity.Hours,
                                               TerritoryId = callactivity.TerritoryId,
                                               TerritoryName = callactivity.TerritoryName,
                                               IsVoided = callactivity.IsVoided ? 1 : 0,
                                               WholesaleInvoiceFilePath = callactivity.WholesaleInvoiceFilePath,
                                               CarSalesSold = String.IsNullOrEmpty(callactivity.CarSalesSold) ? string.Empty : callactivity.CarSalesSold,
                                               Amount = callactivity.Amount.HasValue ? Convert.ToDecimal(callactivity.Amount) : 0,
                                               ConsumerActivationEngagement = callactivity.ConsumerActivationEngagement,
                                               MarketsVisited = callactivity?.MarketsVisited,
                                               CallsMadeVsGoal = callactivity?.CallsMadeVsGoal,
                                               NewCustomerAcquisitions = callactivity?.NewCustomerAcquisitions,
                                               KeyWinsSummary = callactivity?.KeyWinsSummary,
                                               ChallengesAndFeedback = callactivity?.ChallengesAndFeedback,
                                               NextCyclePlan = callactivity?.NextCyclePlan,
                                               NextWeekPlan = callactivity?.NextWeekPlan
                                           }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCallActivity 2 ", objUserMaster.UserID) + ex.Message.ToString());

            }
            return lstCallActivity;
        }

        public async Task<IEnumerable<CallActivityEntity>> GetCallActivityAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<CallActivityEntity> entities = new List<CallActivityEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; CallActivityEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetCallActivityLogin", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new CallActivityEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CallActivityID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceCallActivityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceCustomerID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UserID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.CallDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ActivityType = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsThisAccountFromYourList = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.GratisProductUsed = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CarSalesSold = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Amount = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Objective = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Result = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Comments = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ImportedFrom = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.IsExported = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.CreateDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.UpdateDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.SugarCallActivityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.OrderID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceOrderID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Hours = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsDeleted = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.WholesaleInvoiceFilePath = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsVoided = (await reader.GetFieldValueAsync<bool>(i)) ? 1 : 0; }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TerritoryId = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TerritoryName = await reader.GetFieldValueAsync<string>(i); }

                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetCallActivityAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }
        #endregion

        #region Get Routes
        public List<ScheduleRoutesEntity> GetScheduleRoutesLogin(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<ScheduleRoutesEntity> lstSchedules = new List<ScheduleRoutesEntity>();
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetScheduleRoutesLogin", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);

                if (ds != null && ds.Tables != null && ds.Tables[0] != null)
                {
                    dt.Merge(ds.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", 1);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;


                            ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetScheduleRoutesLogin", parameters);
                            dt.Merge(ds.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error("LoginServicePaging GetScheduleRoutesLogin " + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetScheduleRoutesLogin_Result> lstScheduleRoutes = DataAccessHelper.ConvertToList<GetScheduleRoutesLogin_Result>(dt);
                    if (lstScheduleRoutes != null && lstScheduleRoutes.Count > 0)
                    {
                        lstSchedules = (from schedules in lstScheduleRoutes
                                        select new ScheduleRoutesEntity
                                        {
                                            AddressName = schedules.AddressName,
                                            CityID = schedules.City,
                                            HouseNumber = schedules.HouseNumber,
                                            Latitude = schedules.Latitude,
                                            Longitude = schedules.Longitude,
                                            //PlannedDate = schedules.PlannedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                            RouteDescription = schedules.RouteDescription,
                                            RouteID = schedules.RouteID,
                                            RouteName = schedules.RouteName,
                                            RouteType = schedules.RouteType,
                                            StreetName = schedules.StreetName,
                                            UpdatedDate = schedules.UpdateDate,
                                            UserID = schedules.UserID,
                                            AssignTSMID = schedules.AssignTSMID,
                                            ZipCode = schedules.ZipCode,
                                            IsDeleted = schedules.IsDeleted,
                                            DeviceRouteID = schedules.DeviceRouteID,
                                            CreatedDate = schedules.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                            UpdateDate = schedules.UpdateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                            StartDate = schedules.StartDate != null ? schedules.StartDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : string.Empty,
                                            EndDate = schedules.EndDate != null ? schedules.EndDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : string.Empty
                                        }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetScheduleRoutesLogin " + ex.Message.ToString());

            }
            return lstSchedules;
        }

        public async Task<IEnumerable<ScheduleRoutesEntity>> GetScheduleRoutesLoginAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<ScheduleRoutesEntity> entities = new List<ScheduleRoutesEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; ScheduleRoutesEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetScheduleRoutesLogin", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new ScheduleRoutesEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AddressName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.HouseNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Latitude = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Longitude = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.PlannedDate = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RouteDescription = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RouteID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RouteName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RouteType = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StreetName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedDate = await reader.GetFieldValueAsync<DateTime>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UserID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AssignTSMID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsDeleted = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceRouteID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.CreatedDate = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StartDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.EndDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }

                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetScheduleRoutesLoginAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Route Stations
        public List<RouteStationEntity> GetRouteStations(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<RouteStationEntity> lstRouteStation = new List<RouteStationEntity>();

            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetUserRouteData", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);

                if (ds != null && ds.Tables != null && ds.Tables[0] != null)
                {
                    dt.Merge(ds.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", 1);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;

                            ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetUserRouteData", parameters);
                            dt.Merge(ds.Tables[0]);
                        }
                        catch (Exception ex)
                        {
                            log.Error("LoginServicePaging GetRouteStations " + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetUserRouteData_Result> lstUserRoutes = DataAccessHelper.ConvertToList<GetUserRouteData_Result>(dt);
                    if (lstUserRoutes != null && lstUserRoutes.Count > 0)
                    {
                        lstRouteStation = (from routestation in lstUserRoutes
                                           select new RouteStationEntity
                                           {
                                               RouteStationID = routestation.RouteStationID,
                                               RouteId = routestation.RouteId,
                                               DeviceRouteId = routestation.DeviceRouteID,
                                               UserID = routestation.UserID,
                                               CustomerID = routestation.CustomerID
                                           }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetRouteStations " + ex.Message.ToString());

            }
            return lstRouteStation;
        }

        public async Task<IEnumerable<RouteStationEntity>> GetRouteStationsAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<RouteStationEntity> entities = new List<RouteStationEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; RouteStationEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetUserRouteData", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new RouteStationEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RouteStationID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RouteId = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceRouteId = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UserID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }


                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetRouteStationsAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Customer Product
        public List<CustomerProductEntity> GetCustomerProduct(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<CustomerProductEntity> lstCustomerProductData = new List<CustomerProductEntity>();

            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerProductData", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);

                if (ds != null && ds.Tables != null && ds.Tables[0] != null)
                {
                    dt.Merge(ds.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", 1);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;

                            ds = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerProductData", parameters);
                            dt.Merge(ds.Tables[0]);
                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCustomerProduct 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetCustomerProductData_Result> lstCustomerProducts = DataAccessHelper.ConvertToList<GetCustomerProductData_Result>(dt);
                    if (lstCustomerProducts != null && lstCustomerProducts.Count > 0)
                    {
                        lstCustomerProductData = (from customerproduct in lstCustomerProducts
                                                  select new CustomerProductEntity
                                                  {
                                                      CustomerProductID = customerproduct.CustomerProductID,
                                                      CustomerID = customerproduct.CustomerID,
                                                      ProductID = customerproduct.ProductID,
                                                      LastDistributionRecordDate = customerproduct.LastDistributionRecordDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                      UpdateDate = customerproduct.UpdateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                      IsDeleted = customerproduct.IsDeleted ? 1 : 0
                                                  }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCustomerProduct 2 ", objUserMaster.UserID) + ex.Message.ToString());
            }
            return lstCustomerProductData;
        }

        public async Task<IEnumerable<CustomerProductEntity>> GetCustomerProductAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<CustomerProductEntity> entities = new List<CustomerProductEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserId", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@LastUpdaetDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; CustomerProductEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetCustomerProductData", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new CustomerProductEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerProductID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ProductID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.LastDistributionRecordDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdateDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsDeleted = (await reader.GetFieldValueAsync<bool>(i)) ? 1 : 0; }

                        #endregion

                        entities.Add(entity);
                    }
                    , 2);

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetCustomerProductAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Supply Chain Data
        public List<SupplyChainEntity> GetSupplyChainData(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<SupplyChainEntity> lstSupplyChainDataEntity = new List<SupplyChainEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetSupplyChainData", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {

                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", 1);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;
                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetSupplyChainData", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetSupplyChainData 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetSupplyChainData_Result> lstSupplyChainData = DataAccessHelper.ConvertToList<GetSupplyChainData_Result>(dt);
                    if (lstSupplyChainData != null && lstSupplyChainData.Count > 0)
                    {
                        lstSupplyChainDataEntity = (from supplychain in lstSupplyChainData
                                                    select new SupplyChainEntity
                                                    {
                                                        SupplyChainID = supplychain.SupplyChainID,
                                                        CustomerID = supplychain.CustomerID,
                                                        CustomerParentID = supplychain.CustomerParentID,
                                                        CreateDate = supplychain.CreateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                        UpdateDate = supplychain.UpdateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                        CustomerName = supplychain.CustomerName,
                                                        DistributorID = supplychain.CustomerDistConcate
                                                    }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetSupplyChainData 2 ", objUserMaster.UserID) + ex.Message.ToString());
            }
            return lstSupplyChainDataEntity;
        }

        public async Task<IEnumerable<SupplyChainEntity>> GetSupplyChainDataAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<SupplyChainEntity> entities = new List<SupplyChainEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; SupplyChainEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetSupplyChainData", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new SupplyChainEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.SupplyChainID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerParentID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreateDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdateDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.IsExport = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DistributorID = await reader.GetFieldValueAsync<string>(i); }

                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetSupplyChainDataAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Distributor Customer Data
        public List<DistributorCustomerMasterEntity> GetDistributorCustomerData(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<DistributorCustomerMasterEntity> lstDisCustDataEntity = new List<DistributorCustomerMasterEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[6];
                parameters[0] = new SqlParameter("@SyncMode", Syncmode);
                parameters[1] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[2] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[3] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[3] = new SqlParameter("@PageSize", null);
                parameters[4] = new SqlParameter("@PageNo", 1);
                parameters[5] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[5].Direction = ParameterDirection.Output;
                parameters[5].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetDistributorCustomerData", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[5].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {

                            parameters = new SqlParameter[6];
                            parameters[0] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[1] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[2] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[3] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[3] = new SqlParameter("@PageSize", null);
                            parameters[4] = new SqlParameter("@PageNo", counterpaging);
                            parameters[5] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[5].Direction = ParameterDirection.Output;
                            parameters[5].Value = 0;
                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetDistributorCustomerData", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error("LoginServicePaging GetDistributorCustomerData " + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetDistributorCustomerData_Result> lstDisCustData = DataAccessHelper.ConvertToList<GetDistributorCustomerData_Result>(dt);
                    if (lstDisCustData != null && lstDisCustData.Count > 0)
                    {
                        lstDisCustDataEntity = (from cust in lstDisCustData
                                                select new DistributorCustomerMasterEntity
                                                {
                                                    CustomerID = cust.CustomerID,
                                                    CustomerName = cust.CustomerName,
                                                    AccountType = cust.AccountType,
                                                    DistributorID = cust.CustomerDistConcate,
                                                    AccountResponsibility = cust.AccountResponsibility,
                                                    Fax = cust.Fax,
                                                    Phone = cust.Phone,
                                                    EmailID = cust.EmailID,
                                                    Team = cust.Team,
                                                    TerritoryID = cust.TerritoryID,
                                                    Broker = cust.Broker,
                                                    AssociatedInternalSalesGuy = cust.AssociatedInternalSalesGuy != null ? cust.AssociatedInternalSalesGuy : string.Empty,
                                                    AssignUserId = cust.AssignUserId != null ? cust.AssignUserId : string.Empty,
                                                    StoreCount = cust.StoreCount,
                                                    SupplyChainID = cust.SupplyChainID,
                                                    ManagerName = cust.ManagerName,
                                                    GeneralComments = cust.GeneralComments,
                                                    DeviceCustomerID = cust.DeviceCustomerID,
                                                    PhysicalAddress = cust.PhysicalAddress,
                                                    PhysicalAddressCityID = cust.PhysicalAddressCity,
                                                    PhysicalAddressStateID = cust.PhysicalAddressStateID,
                                                    PhysicalAddressZipCode = cust.PhysicalAddressZipCode,
                                                    MailingAddress = cust.MailingAddress,
                                                    MailingAddressCityID = cust.MailingAddressCity,
                                                    MailingAddressStateID = cust.MailingAddressStateID,
                                                    MailingAddressZipCode = cust.MailingAddressZipCode,
                                                    ShippingAddress = cust.ShippingAddress,
                                                    ShippingAddressCityID = cust.ShippingAddressCity,
                                                    ShippingAddressStateID = cust.ShippingAddressStateID,
                                                    ShippingAddressZipCode = cust.ShippingAddressZipCode,
                                                    CreateDate = cust.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                    CreatedBy = cust.CreatedBy,
                                                    Updatedate = cust.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                    UpdatedBy = cust.UpdatedBy,
                                                    ZoneID = cust.ZoneID,
                                                    RegionID = cust.RegionID,
                                                    IsCreatePermanent = cust.isCreatePermanent,
                                                    CustomerNumber = cust.CustomerNumber == null ? "" : Convert.ToString(cust.CustomerNumber).Trim(),
                                                    AccountClassification = cust.AccountClassification != null ? cust.AccountClassification.Value : 0,
                                                    ranking = cust.ranking,
                                                    deleted = cust.IsDeleted,
                                                    Buyer = cust.Buyer,
                                                    Longitude = cust.Longitude,
                                                    Latitude = cust.Latitude,
                                                    YTDCurrentYear = cust.YTDCurrentYear,
                                                    YTDLastYear = cust.YTDLastYear,
                                                    YTDCasesCurrentYear = cust.YTDCasesCurrentYear,
                                                    YTDCasesLastYear = cust.YTDCasesLastYear,
                                                    VarianceYTD = cust.VarianceYTD,
                                                    VarianceMTD = cust.VarianceMTD,
                                                    StateTobaccoLicense = cust.StateTobaccoLicense,
                                                    RetailerLicense = cust.RetailerLicense,
                                                    RetailerSalesTaxCertificate = cust.RetailerSalesTaxCertificate,
                                                    BuyType = cust.BuyType,
                                                    IsPayer = cust.IsPayer
                                                }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetDistributorCustomerData " + ex.Message.ToString());
            }
            return lstDisCustDataEntity;
        }

        public async Task<IEnumerable<DistributorCustomerMasterEntity>> GetDistributorCustomerDataAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<DistributorCustomerMasterEntity> entities = new List<DistributorCustomerMasterEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[3];
                parameters[0] = new SqlParameter("@SyncMode", Syncmode);
                parameters[1] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[2] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                #endregion
                int i; DistributorCustomerMasterEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetDistributorCustomerData", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new DistributorCustomerMasterEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerNumber = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AccountType = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceCustomerID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DistributorID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceDistributorCustomerID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AccountResponsibility = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AccountClassification = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Fax = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Phone = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.EmailID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Team = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ZoneID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RegionID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.TerritoryID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Broker = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AssociatedInternalSalesGuy = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.AssignUserId = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Buyer = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StoreCount = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.SupplyChainID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ManagerName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.GeneralComments = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ImportedFrom = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsExported = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PhysicalAddress = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PhysicalAddressCityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PhysicalAddressStateID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PhysicalAddressZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MailingAddress = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MailingAddressCityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MailingAddressStateID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MailingAddressZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingAddress = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingAddressCityID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingAddressStateID = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ShippingAddressZipCode = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { //entity.CreatedDate = await reader.GetFieldValueAsync<DateTime>(i);
                            entity.CreateDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreatedBy = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { //entity.UpdatedDate = await reader.GetFieldValueAsync<DateTime>(i);
                            entity.Updatedate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.SugarCustomerId = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsCreatePermanent = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ranking = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        //if (!await reader.IsDBNullAsync(i))
                        //{ entity.IsDeleted = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Latitude = await reader.GetFieldValueAsync<double>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Longitude = await reader.GetFieldValueAsync<double>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.YTDCurrentYear = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.YTDLastYear = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.YTDCasesCurrentYear = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.YTDCasesLastYear = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.VarianceYTD = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.VarianceMTD = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DistributorID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StateTobaccoLicense = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RetailerLicense = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RetailerSalesTaxCertificate = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.BuyType = await reader.GetFieldValueAsync<string>(i); }

                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetDistributorCustomerDataAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Contacts
        public List<ContactMasterEntity> GetContacts(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<ContactMasterEntity> lstContactEntity = new List<ContactMasterEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[10];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@SearchText", null);
                if (DefaultPagingLot != 0)
                    parameters[4] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[4] = new SqlParameter("@PageSize", null);
                parameters[5] = new SqlParameter("@PageNo", 1);
                parameters[6] = new SqlParameter("@Orderby", null);
                parameters[7] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[8] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                parameters[9] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[9].Direction = ParameterDirection.Output;
                parameters[9].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetContactData", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[9].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[10];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@SearchText", null);
                            if (DefaultPagingLot != 0)
                                parameters[4] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[4] = new SqlParameter("@PageSize", null);
                            parameters[5] = new SqlParameter("@PageNo", counterpaging);
                            parameters[6] = new SqlParameter("@Orderby", null);
                            parameters[7] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[8] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            parameters[9] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[9].Direction = ParameterDirection.Output;
                            parameters[9].Value = 0;

                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetContactData", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetContactData 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetContactData_Result> lstContact = DataAccessHelper.ConvertToList<GetContactData_Result>(dt);
                    if (lstContact != null && lstContact.Count > 0)
                    {
                        lstContactEntity = (from cont in lstContact
                                            select new ContactMasterEntity
                                            {
                                                ContactID = cont.ContactID,
                                                DeviceContactID = cont.DeviceContactID,
                                                DeviceCustomerID = cont.DeviceCustomerID,
                                                CustomerID = cont.CustomerID,
                                                ContactName = cont.ContactName,
                                                ContactRole = cont.ContactRole,
                                                ContactPhone = cont.ContactPhone,
                                                ContactEmail = cont.ContactEmail,
                                                ContactFax = cont.ContactFax,
                                                CreateDate = cont.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                CreatedBy = cont.CreatedBy,
                                                Updatedate = cont.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                UpdatedBy = cont.UpdatedBy,
                                                IsDeleted = cont.IsDeleted,
                                                ImportedFrom = cont.ImportedFrom,
                                                IsExported = true,
                                                RankID = cont.RankID,
                                                PositionID = cont.PositionID,
                                                FirstName = cont.FirstName,
                                                LastName = cont.LastName,
                                                ContactCellPhone = cont.ContactCellPhone,
                                                ContactNote = cont.ContactNote
                                            }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetContactData 2 ", objUserMaster.UserID) + ex.Message.ToString());
            }
            return lstContactEntity;
        }
        public async Task<IEnumerable<ContactMasterEntity>> GetContactsAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<ContactMasterEntity> entities = new List<ContactMasterEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; ContactMasterEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetContactData", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new ContactMasterEntity();
                        i = 1;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceContactID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceCustomerID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactPhone = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactRole = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactEmail = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactFax = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ImportedFrom = await reader.GetFieldValueAsync<int>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.CreateDate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        {
                            entity.Updatedate = (await reader.GetFieldValueAsync<DateTime>(i))
                            .ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsDeleted = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.RankID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.PositionID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.FirstName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.LastName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactCellPhone = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ContactNote = await reader.GetFieldValueAsync<string>(i); }

                        entity.IsExported = true;

                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- Error>> GetCustomerDistributorAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Order History Email
        public List<OrderHistoryEmailEntity> GetOrderHistoryEmail(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<OrderHistoryEmailEntity> lstOrderHistoryEmail = new List<OrderHistoryEmailEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetOrdersHistoryEmail", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;


                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetOrdersHistoryEmail", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetOrderHistoryEmail 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetOrdersHistoryEmail_Result> lstOrderHistory = DataAccessHelper.ConvertToList<GetOrdersHistoryEmail_Result>(dt);
                    if (lstOrderHistory != null && lstOrderHistory.Count > 0)
                    {
                        lstOrderHistoryEmail = (from orderHistory in lstOrderHistory
                                                select new OrderHistoryEmailEntity
                                                {
                                                    Id = orderHistory.Id,
                                                    DeviceOrderID = orderHistory.DeviceOrderID,
                                                    EmailID = orderHistory.EmailID,
                                                    MemoField = orderHistory.MemoField,
                                                    IsEmailSent = orderHistory.IsEmailSent ?? false,
                                                    UpdatedDate = Convert.ToString(orderHistory.UpdateDate),
                                                    DeviceOrderEmailID = orderHistory.DeviceOrderEmailID,
                                                    UserID = orderHistory.UserID
                                                }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetOrderHistoryEmail 2 ", objUserMaster.UserID) + ex.Message.ToString());
            }
            return lstOrderHistoryEmail;
        }

        public async Task<IEnumerable<OrderHistoryEmailEntity>> GetOrderHistoryEmailAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<OrderHistoryEmailEntity> entities = new List<OrderHistoryEmailEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[5];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                #endregion
                int i; OrderHistoryEmailEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetOrdersHistoryEmail", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new OrderHistoryEmailEntity();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Id = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceOrderID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.EmailID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.MemoField = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsEmailSent = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceOrderEmailID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UserID = await reader.GetFieldValueAsync<long>(i); }



                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :-Error>> GetOrderHistoryEmailAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }


        #endregion

        #region "Customer Distributors"

        public List<CustomerDistributorEntity> GetCustomerDistributor(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            List<CustomerDistributorEntity> lstCustomerDistributor = new List<CustomerDistributorEntity>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", 1);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerDistributorData", parameters);
                int IntTotalPages = Convert.ToInt32(parameters[7].Value);
                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                    for (int counterpaging = 2; counterpaging <= IntTotalPages; counterpaging++)
                    {
                        try
                        {
                            parameters = new SqlParameter[8];
                            parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                            parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                            parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                            parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                            parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                            if (DefaultPagingLot != 0)
                                parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                            else
                                parameters[5] = new SqlParameter("@PageSize", null);
                            parameters[6] = new SqlParameter("@PageNo", counterpaging);
                            parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                            parameters[7].Direction = ParameterDirection.Output;
                            parameters[7].Value = 0;

                            ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomerDistributorData", parameters);
                            dt.Merge(ds2.Tables[0]);

                        }
                        catch (Exception ex)
                        {
                            log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCustomerDistributor 1 ", objUserMaster.UserID) + ex.Message.ToString());
                        }
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetCustomerDistributorData_Result> lstCustomerDistributorData = DataAccessHelper.ConvertToList<GetCustomerDistributorData_Result>(dt);
                    if (lstCustomerDistributorData != null && lstCustomerDistributorData.Count > 0)
                    {
                        lstCustomerDistributor = (from customerDist in lstCustomerDistributorData
                                                  select new CustomerDistributorEntity
                                                  {
                                                      CustomerDistributorID = customerDist.CustomerDistributorID,
                                                      IsExported = Convert.ToBoolean(customerDist.IsExported),
                                                      DeviceCustomerID = customerDist.DeviceCustomerID,
                                                      DistributorID = customerDist.DistributorID,
                                                      IsDeleted = Convert.ToBoolean(customerDist.IsDeleted),
                                                      CreatedDate = Convert.ToString(customerDist.CreatedDate),
                                                      CreatedBy = customerDist.CreatedBy,
                                                      UpdatedDate = Convert.ToString(customerDist.UpdatedDate),
                                                      UpdatedBy = customerDist.UpdatedBy,
                                                      DistributorPriority = customerDist.DistributorPriority == null ? 0 : customerDist.DistributorPriority

                                                  }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging GetCustomerDistributor 2 ", objUserMaster.UserID) + ex.Message.ToString());

            }
            return lstCustomerDistributor;
        }

        public async Task<IEnumerable<CustomerDistributorEntity>> GetCustomerDistributorAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            ICollection<CustomerDistributorEntity> entities = new List<CustomerDistributorEntity>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[8];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.RoleID);
                parameters[2] = new SqlParameter("@SyncMode", Syncmode);
                parameters[3] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[4] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                if (DefaultPagingLot != 0)
                    parameters[5] = new SqlParameter("@PageSize", DefaultPagingLot);
                else
                    parameters[5] = new SqlParameter("@PageSize", null);
                parameters[6] = new SqlParameter("@PageNo", null);
                parameters[7] = new SqlParameter("@TotalPage", SqlDbType.Int);
                parameters[7].Direction = ParameterDirection.Output;
                parameters[7].Value = 0;
                #endregion
                int i; CustomerDistributorEntity entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetCustomerDistributorData", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new CustomerDistributorEntity();
                        i = 0;
                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CustomerDistributorID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DistributorID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsExported = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsDeleted = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreatedDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedDate = (await reader.GetFieldValueAsync<DateTime>(i)).ToString(Common.StatusErrorResponses.ResponseDateFormat); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedBy = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DeviceCustomerID = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DistributorPriority = await reader.GetFieldValueAsync<int>(i); }


                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :-Error GetCustomerDistributorAsync ", objUserMaster.UserID), ex);
            }
            return entities;
        }

        #endregion

        #region Get Customers Remove List
        public List<CustomerIDModel> GetCustomersRemoveList(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC)
        {
            List<CustomerIDModel> lstCustomerIDModelEntity = new List<CustomerIDModel>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[3];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[2] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetCustomersRemoveList", parameters);

                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<CustomerIDModel> lstCustomerIDModel = DataAccessHelper.ConvertToList<CustomerIDModel>(dt);
                    if (lstCustomerIDModel != null && lstCustomerIDModel.Count > 0)
                    {
                        lstCustomerIDModelEntity = (from cust in lstCustomerIDModel
                                                    select new CustomerIDModel
                                                    {
                                                        CustomerID = cust.CustomerID,
                                                        DeviceCustomerID = cust.DeviceCustomerID
                                                    }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetCustomersRemoveList " + ex.Message.ToString());
            }
            return lstCustomerIDModelEntity;
        }
        #endregion

        #region Get Schedule Remove List

        public List<RouteIDModel> GetSchedulesRemoveList(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC)
        {
            List<RouteIDModel> lstRouteIDModelEntity = new List<RouteIDModel>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[4];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@RoleID", objUserMaster.UserID);
                parameters[2] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[3] = new SqlParameter("@CurrentUTC", dtCurrentCTC);

                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetDeletedScheduleRoutesID", parameters);

                DataTable dt = new DataTable();
                if (ds2 != null && ds2.Tables != null && ds2.Tables[0] != null)
                {
                    dt.Merge(ds2.Tables[0]);
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<RouteIDModel> lstRouteIDModel = DataAccessHelper.ConvertToList<RouteIDModel>(dt);
                    if (lstRouteIDModel != null && lstRouteIDModel.Count > 0)
                    {
                        lstRouteIDModelEntity = (from route in lstRouteIDModel
                                                 select new RouteIDModel
                                                 {
                                                     RouteID = route.RouteID,
                                                     DeviceRouteID = route.DeviceRouteID
                                                 }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LoginServicePaging GetCustomersRemoveList " + ex.Message.ToString());
            }
            return lstRouteIDModelEntity;
        }
        #endregion

        #region Get Favorites
        public List<GetFavorite_Result> GetFavorites(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC)
        {
            List<GetFavorite_Result> lstFavoriteEntity = new List<GetFavorite_Result>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[3];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[2] = new SqlParameter("@CurrentUTC", dtCurrentCTC);


                DataSet ds2 = SqlHelper.ExecuteDataset(connectionString, CommandType.StoredProcedure, "GetFavorite", parameters);
                //int IntTotalPages = Convert.ToInt32(parameters[9].Value);
                DataTable dt = new DataTable();
                dt.Merge(ds2.Tables[0]);

                if (dt != null && dt.Rows.Count > 0)
                {
                    List<GetFavorite_Result> lstFavorites = DataAccessHelper.ConvertToList<GetFavorite_Result>(dt);
                    if (lstFavorites != null && lstFavorites.Count > 0)
                    {
                        lstFavoriteEntity = (from fav in lstFavorites
                                             select new GetFavorite_Result
                                             {
                                                 FavoriteID = fav.FavoriteID,
                                                 CatID = fav.CatID,
                                                 CategoryName = fav.CategoryName,
                                                 BrandID = fav.BrandID,
                                                 BrandName = fav.BrandName,
                                                 StyleID = fav.StyleID,
                                                 StyleName = fav.StyleName,
                                                 ProductID = fav.ProductID,
                                                 ProductName = fav.ProductName,
                                                 ProductDescription = fav.ProductDescription,
                                                 DistributionRecord = fav.DistributionRecord,
                                                 Price = fav.Price,
                                                 IsTobbaco = fav.IsTobbaco,
                                                 CreatedDate = fav.CreatedDate,
                                                 UpdatedDate = fav.UpdatedDate,
                                                 IsDeleted = fav.IsDeleted,
                                                 IsExported = "1",
                                             }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging Get Favorites error ", objUserMaster.UserID) + ex.Message.ToString() + ex.InnerException.ToString());
            }
            return lstFavoriteEntity;
        }

        public async Task<IEnumerable<GetFavorite_Result>> GetFavoritesAsync(UserMaster objUserMaster, DateTime dtUpdateDate, DateTime dtCurrentCTC)
        {
            ICollection<GetFavorite_Result> entities = new List<GetFavorite_Result>();
            try
            {
                #region Parameter
                SqlParameter[] parameters = new SqlParameter[3];
                parameters[0] = new SqlParameter("@UserID", objUserMaster.UserID);
                parameters[1] = new SqlParameter("@UpdateDate", dtUpdateDate);
                parameters[2] = new SqlParameter("@CurrentUTC", dtCurrentCTC);
                #endregion
                int i; GetFavorite_Result entity = null;
                await SqlHelper.ExecuteDRAsync(connectionString,
                    CommandType.StoredProcedure, "GetFavorite", parameters,
                    async (SqlDataReader reader) =>
                    {
                        entity = new GetFavorite_Result();
                        i = 0;

                        #region Fields
                        if (!await reader.IsDBNullAsync(i))
                        { entity.FavoriteID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CatID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CategoryName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.BrandID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.BrandName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StyleID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.StyleName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ProductID = await reader.GetFieldValueAsync<long>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ProductName = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.ProductDescription = await reader.GetFieldValueAsync<string>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.DistributionRecord = await reader.GetFieldValueAsync<DateTime>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.Price = await reader.GetFieldValueAsync<decimal>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsTobbaco = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.CreatedDate = await reader.GetFieldValueAsync<DateTime>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.UpdatedDate = await reader.GetFieldValueAsync<DateTime>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsDeleted = await reader.GetFieldValueAsync<bool>(i); }
                        i++;
                        if (!await reader.IsDBNullAsync(i))
                        { entity.IsExported = await reader.GetFieldValueAsync<string>(i); }

                        #endregion

                        entities.Add(entity);
                    }
                    );

            }
            catch (Exception ex)
            {
                log.Error(string.Format("UserID: {0} :- LoginServicePaging Get Favorites error ", objUserMaster.UserID), ex);
            }
            return entities;
        }
        #endregion
    }
}