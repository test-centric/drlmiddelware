using System;
using System.Collections.Generic;
using System.Linq;
using DataLayer.Model;
using DataLayer.ResponseModel;
using DataLayer.MetaData;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using log4net;
using DataLayer.ResponseModel.Services;
using System.Text;

namespace DataLayer.Services
{
    public class ProductService
    {
        #region Contructor
        public ProductService()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(ProductService));
        #endregion

        #region "Get Products"
        public ProductResponse GetProducts(ProductUserMasterEntity objProductUserMasterEntity)
        {
            ProductResponse objProductResponse = new ProductResponse();
            try
            {

                #region "Request Validation"
                if (string.IsNullOrEmpty(objProductUserMasterEntity.UserName))
                {
                    objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductResponse;
                }

                if (string.IsNullOrEmpty(objProductUserMasterEntity.PIN))
                {
                    objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductResponse;
                }

                if (string.IsNullOrEmpty(objProductUserMasterEntity.UpdateDate))
                    objProductUserMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                else
                {
                    CultureInfo us = new CultureInfo("en-US");
                    try
                    {
                        objProductUserMasterEntity.UpdatedDate = DateTime.ParseExact(objProductUserMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);

                        if (objProductUserMasterEntity.UpdatedDate > Common.Library.GetCurrentCSTTime())
                        {
                            objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                            objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                            return objProductResponse;
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                        objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                        return objProductResponse;
                    }
                }

                #endregion

                string strUserName = Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        System.Data.Entity.Core.Objects.ObjectParameter parameter = new ObjectParameter("TotalPage", typeof(int));

                        List<ProductUserMasterEntity> lstProducts = new List<ProductUserMasterEntity>();
                        //List<ProductUserMasterEntity> lstProducts = (from pro in dbml.GetProductCataLogData(objUserMaster.UserID, 0, objProductUserMasterEntity.BrandIStyleID , objProductUserMasterEntity.IsPromotionalSearch, Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.SearchText)),objProductUserMasterEntity.ProductID, objProductUserMasterEntity.PageSize, objProductUserMasterEntity.PageNo, "productidasc", parameter)
                        //                                             where pro.UpdatedDate > objProductUserMasterEntity.UpdatedDate
                        //                                             select new ProductUserMasterEntity
                        //                                             {
                        //                                                 ProductID = pro.ProductID,
                        //                                                 ProductName = pro.ProductName,
                        //                                                 CreatedDateTime = pro.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                                                 Description = pro.Description,
                        //                                                 DistributionDateTime = pro.DistributionDate == null ? "" : pro.DistributionDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                                                 ImportedFrom = pro.ImportedFrom.Value,
                        //                                                 IsPromotional = pro.IsPromotional,
                        //                                                 Price = pro.Price,
                        //                                                 status = pro.Status,
                        //                                                 UpdateDate = pro.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                                                 Distribution = pro.Distribution
                        //                                             }).ToList();

                        objProductResponse.lstProducts = lstProducts;


                        if (lstProducts != null)
                        {
                            foreach (ProductUserMasterEntity obj in lstProducts)
                            {
                                List<ProductDocumentEntity> lstProductDocuments = (from producument in dbml.GetProductsDocuments(objUserMaster.TerritoryID)
                                                                                   where producument.UpdatedDate > objProductUserMasterEntity.UpdatedDate
                                                                                   && producument.ProductID == obj.ProductID.Value
                                                                                   select new ProductDocumentEntity
                                                                                   {
                                                                                       ProductAdditionalDocumentID = producument.ProductAdditionalDocumentID,
                                                                                       DocumentFileName = producument.DocumentFilePath,
                                                                                       ImportedFrom = producument.ImportedFrom,
                                                                                       ProductID = producument.ProductID,
                                                                                       UpdatedDate = producument.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                                                       DocumentType = producument.DocumentType,
                                                                                       LangID = producument.LangID,
                                                                                       Priority = producument.Priority,
                                                                                   }).ToList();
                                obj.lstProDocument = lstProductDocuments;

                            }
                        }
                    }
                    else
                    {
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objProductResponse;
                    }
                }
                objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                objProductResponse.ErrorMsg = string.Empty;
                return objProductResponse;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objProductResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objProductResponse;

            }
        }
        #endregion

        #region "Get Product Details"

        public ProductResponse GetProductsDetails(ProductUserMasterEntity objProductUserMasterEntity)
        {
            ProductResponse objProductResponse = new ProductResponse();
            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.PIN.ToLower().Trim()));

                #region "Request Validation"
                if (string.IsNullOrEmpty(objProductUserMasterEntity.UserName))
                {
                    objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductResponse;
                }

                if (string.IsNullOrEmpty(objProductUserMasterEntity.PIN))
                {
                    objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductResponse;
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null && objProductUserMasterEntity.ProductID != null && objProductUserMasterEntity.ProductID != 0)
                    {
                        System.Data.Entity.Core.Objects.ObjectParameter parameter = new ObjectParameter("TotalPage", typeof(int));

                        List<ProductUserMasterEntity> lstProducts = (from pro in dbml.GetProductCataLogData(objUserMaster.UserID, 0, null, null, null, objProductUserMasterEntity.ProductID, 10, 1, "productiddesc", parameter)
                                                                     select new ProductUserMasterEntity
                                                                     {
                                                                         ProductID = pro.ProductID,
                                                                         ProductName = pro.ProductName,
                                                                         CreatedDate = pro.CreatedDate,
                                                                         Description = pro.Description,
                                                                         DistributionRecordedDate = pro.DistributionRecordedDate,
                                                                         ImportedFrom = pro.ImportedFrom,
                                                                         IsPromotional = pro.IsPromotional,
                                                                         Price = pro.Price,
                                                                         status = pro.Status,
                                                                         //BrandIStyleID = pro.BrandIStyleID,
                                                                         UpdateDate = pro.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                                                                     }).ToList();

                        objProductResponse.lstProducts = lstProducts;

                        //foreach (ProductUserMasterEntity obj in lstProducts)
                        //{
                        //    obj.ProductFactSheetImageStream = obj.FactSheetImageOrPDFName != null ? Common.Library.GetFileByteStream(obj.FactSheetImageOrPDFName, (int)Common.Library.FileType.Product) : string.Empty;
                        //    obj.ImpImageNameStream = obj.ImpImageName != null ? Common.Library.GetFileByteStream(obj.ImpImageName, (int)Common.Library.FileType.Product) : string.Empty;
                        //    obj.RetailImageStream = obj.RetailImageNam != null ? Common.Library.GetFileByteStream(obj.RetailImageNam, (int)Common.Library.FileType.Product) : string.Empty;

                        //}

                        //List<ProductUserDocumentEntity> lstProductDocuments = (from producument in dbml.ProductAdditionalDocuments
                        //                                                       join pro in dbml.ProductMasters on producument.ProductID equals pro.ProductID
                        //                                                       join prorolelink in dbml.ProductRoleLinks on pro.ProductID equals prorolelink.ProductID
                        //                                                       where prorolelink.RoleID == objUserMaster.RoleID && prorolelink.Status == true
                        //                                                       select new ProductUserDocumentEntity
                        //                                                       {
                        //                                                           ProductAdditionalDocumentID = producument.ProductAdditionalDocumentID,
                        //                                                           DocumentFileName = producument.DocumentFileName,
                        //                                                           ImportedFrom = producument.ImportedFrom,
                        //                                                           ProductID = pro.ProductID,
                        //                                                           DocumentType = producument.DocumentType
                        //                                                           // DocumentStream = producument.DocumentFileName != null ? Common.Library.GetFileByteStream(producument.DocumentFileName, (int)Common.Library.FileType.Product) : string.Empty,
                        //                                                       }).ToList();

                        //objProductResponse.lstProductsAddDocs = lstProductDocuments;

                        //foreach (ProductUserDocumentEntity obj in lstProductDocuments)
                        //{
                        //    obj.DocumentStream = obj.DocumentFileName != null ? Common.Library.GetFileByteStream(obj.DocumentFileName, (int)Common.Library.FileType.Product) : string.Empty;
                        //}
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objProductResponse.ErrorMsg = string.Empty;
                        return objProductResponse;
                    }
                    else if (objUserMaster != null && (objProductUserMasterEntity.ProductID == 0 || objProductUserMasterEntity.ProductID == null))
                    {
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ProductIDRequired;
                        return objProductResponse;
                    }
                    else if (objUserMaster == null)
                    {
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objProductResponse;
                    }
                    else
                    {
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg;
                        return objProductResponse;
                    }
                }

            }
            catch (Exception ex)
            {
                log.Error(ex);
                objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objProductResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objProductResponse;
            }

        }
        #endregion

        #region "Product Email"


        public ProductResponse SendProductEmail(ProductUserMasterEntity objProductUserMasterEntity)
        {
            ProductResponse objProductResponse = new ProductResponse();
            try
            {

                #region "Request Validation"
                if (string.IsNullOrEmpty(objProductUserMasterEntity.UserName))
                {
                    objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductResponse;
                }

                if (string.IsNullOrEmpty(objProductUserMasterEntity.PIN))
                {
                    objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductResponse;
                }

                if (string.IsNullOrEmpty(objProductUserMasterEntity.CustomerEmailIds))
                {
                    objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerEmailIdsRequired;
                    objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductResponse;
                }
                #endregion

                string strUserName = Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null && objProductUserMasterEntity.ProductID != null && objProductUserMasterEntity.ProductID != 0)
                    {
                        System.Data.Entity.Core.Objects.ObjectParameter parameter = new ObjectParameter("TotalPage", typeof(int));

                        List<ProductUserMasterEntity> lstProducts = (from pro in dbml.GetProductCataLogData(objUserMaster.UserID, 0, null, null, null, objProductUserMasterEntity.ProductID, 10, 1, "productiddesc", parameter)
                                                                     select new ProductUserMasterEntity
                                                                     {
                                                                         ProductID = pro.ProductID,
                                                                         ProductName = pro.ProductName,
                                                                         CreatedDateTime = pro.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                                         Description = pro.Description,
                                                                         ImportedFrom = pro.ImportedFrom,
                                                                         IsPromotional = pro.IsPromotional,
                                                                         Price = pro.Price,
                                                                         status = pro.Status,
                                                                         //BrandIStyleID = pro.BrandIStyleID,
                                                                         UpdateDate = pro.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                                                                     }).ToList();
                        //here
                        objProductResponse.lstProducts = lstProducts;




                        foreach (ProductUserMasterEntity obj in lstProducts)
                        {
                            List<ProductDocumentEntity> lstProductDocuments = (from producument in dbml.GetProductsDocuments(objUserMaster.TerritoryID)
                                                                               where producument.UpdatedDate > objProductUserMasterEntity.UpdatedDate
                                                                               && producument.ProductID == obj.ProductID.Value
                                                                               select new ProductDocumentEntity
                                                                               {
                                                                                   ProductAdditionalDocumentID = producument.ProductAdditionalDocumentID,
                                                                                   DocumentFileName = producument.DocumentFilePath,
                                                                                   ImportedFrom = producument.ImportedFrom,
                                                                                   ProductID = producument.ProductID,
                                                                                   UpdatedDate = producument.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                                                   DocumentType = producument.DocumentType,
                                                                                   LangID = producument.LangID,
                                                                                   Priority = producument.Priority,
                                                                               }).ToList();
                            obj.lstProDocument = lstProductDocuments;

                        }
                        //here


                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objProductResponse.ErrorMsg = string.Empty;
                        return objProductResponse;
                    }
                    else if (objUserMaster != null && (objProductUserMasterEntity.ProductID == 0 || objProductUserMasterEntity.ProductID == null))
                    {
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ProductIDRequired;
                        return objProductResponse;
                    }
                    else if (objUserMaster == null)
                    {
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objProductResponse;
                    }
                    else
                    {
                        objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg;
                        return objProductResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objProductResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objProductResponse;
            }
        }
        #endregion

        #region "Get Products Login"
        public List<ProductMasterEntity> GetProductsLogin(UserMaster objUserMaster, DateTime dtStartDate, DateTime dtCurrentUTC)
        {

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<ProductMasterEntity> lstProducts = (from pro in dbml.GetProductsRoleWise(objUserMaster.TerritoryID, objUserMaster.RoleID, false, dtStartDate, dtCurrentUTC, null, null, null)
                                                         select new ProductMasterEntity
                                                         {
                                                             ProductID = pro.ProductID,
                                                             ProductName = pro.ProductName,
                                                             CreatedDate = pro.CreatedDate,
                                                             Description = pro.Description,
                                                             //DistributionRecordedDate = pro.DistributionRecordedDate,
                                                             ImportedFrom = pro.ImportedFrom,
                                                             IsPromotional = pro.IsPromotional,
                                                             Price = pro.Price,
                                                             status = pro.Status,
                                                             UpdatedDate = pro.UpdatedDate,
                                                             LangID = pro.LangID,
                                                             StyleID = pro.StyleID,
                                                             BrandID = pro.BrandID,
                                                             CatID = pro.CatID,
                                                             IsTobbacoProduct = pro.IsTobbacoProduct

                                                         }).ToList();

                //here
                lstProducts = (from pro in lstProducts
                               select new ProductMasterEntity
                               {
                                   ProductID = pro.ProductID,
                                   ProductName = pro.ProductName,
                                   CreatedDateTime = pro.CreatedDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                   Description = pro.Description,
                                   ImportedFrom = pro.ImportedFrom,
                                   IsPromotional = pro.IsPromotional,
                                   Price = pro.Price,
                                   status = pro.status,
                                   UpdateDate = pro.UpdatedDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                   LangID = pro.LangID,
                                   StyleID = pro.StyleID,
                                   BrandID = pro.BrandID,
                                   CatID = pro.CatID,
                                   IsTobbacoProduct = pro.IsTobbacoProduct
                               }).ToList();

                return lstProducts;
            }

        }
        #endregion

        #region "Get Products Documents Login"
        public List<ProductDocumentConcateEntity> GetProductDocumentsLogin(UserMaster objUserMaster, DateTime dtStartDate, DateTime dtCurrentCST)
        {

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                List<ProductDocumentConcateEntity> lstProductDocuments = (from producument in dbml.GetProductAddionalDocumentLogin(objUserMaster.TerritoryID, objUserMaster.RoleID, false, dtStartDate, dtCurrentCST, null, null, null)
                                                                          select new ProductDocumentConcateEntity
                                                                          {
                                                                              ProductID = producument.Productid,
                                                                              DocumentFileName = producument.DocumentFilePath,
                                                                              DocumentType = producument.DocumentType,
                                                                              ImportedFrom = producument.ImportedFrom,
                                                                              LangID = producument.LangID,
                                                                              Priority = producument.Priority,
                                                                              UpdatedDate = producument.UpdatedDateTime,
                                                                              ProductAdditionalDocumentID = producument.ProductAdditionalDocumentID
                                                                          }).ToList();

                return lstProductDocuments;
            }
        }
        #endregion

        #region "Get New Products Documents"
        public ProductDocsResponse GetNewProductDocuments(UserMasterEntity objUserMasterEntity)
        {
            ProductDocsResponse objProductDocsResponse = new ProductDocsResponse();

            try
            {
                #region "Request Validation"
                //if (string.IsNullOrEmpty(objUserMasterEntity.VersionNumber))
                //{
                //    objProductDocsResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //    objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //    return objProductDocsResponse;
                //}
                //else
                //{
                //    if (objUserMasterEntity.VersionNumber.ToString().Trim() != "4" && objUserMasterEntity.VersionNumber.ToString().Trim() != ConfigurationManager.AppSettings["VersionNumber"].ToString()) //ConfigurationManager.AppSettings["VersionNumber"]
                //    {
                //        objProductDocsResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //        objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //        return objProductDocsResponse;
                //    }
                //}

                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objProductDocsResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductDocsResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objProductDocsResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductDocsResponse;
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                    DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());

                    if (string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                        objUserMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                    else
                    {
                        CultureInfo us = new CultureInfo("en-US");
                        try
                        {
                            objUserMasterEntity.UpdatedDate = DateTime.ParseExact(objUserMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);

                            if (objUserMasterEntity.UpdatedDate > dtCurrentUTC)
                            {
                                objProductDocsResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                                #region Audit IPAD Sync Logs
                                try
                                {
                                    IPADSyncData objIPADSyncData = new IPADSyncData();
                                    objIPADSyncData.UserId = 0;
                                    if (objUserMasterEntity.UpdatedDate == DateTime.MinValue)
                                        objIPADSyncData.IsPartialSync = false;
                                    else
                                        objIPADSyncData.IsPartialSync = true;

                                    if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                                        objIPADSyncData.PartialSyncFromDateTimeSendByIPAD = objUserMasterEntity.UpdatedDate;

                                    objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                                    objIPADSyncData.LoginUserName = strUserName;
                                    objIPADSyncData.LoginPassword = strPassword;
                                    objIPADSyncData.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                    objIPADSyncData.VersionNumber = objUserMasterEntity.VersionNumber;
                                    CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                }
                                #endregion

                                return objProductDocsResponse;
                            }
                        }
                        catch
                        {
                            objProductDocsResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                            objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate);
                            #endregion

                            return objProductDocsResponse;
                        }
                    }

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objProductDocsResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objProductDocsResponse;
                        }

                        System.Data.Entity.Core.Objects.ObjectParameter parameter1 = new ObjectParameter("TotalPage", typeof(int));

                        objProductDocsResponse.objConfigurationM = new ConfigurationMasterEntity();
                        objProductDocsResponse.objConfigurationM.FTPPath = dbml.Configurations.Where(p => p.KEYName == "ftppath").FirstOrDefault().KEYValue.ToString();
                        objProductDocsResponse.objConfigurationM.FTPUserName = dbml.Configurations.Where(p => p.KEYName == "ftpusername").FirstOrDefault().KEYValue.ToString();
                        objProductDocsResponse.objConfigurationM.FTPPassword = dbml.Configurations.Where(p => p.KEYName == "ftppassword").FirstOrDefault().KEYValue.ToString();
                        objProductDocsResponse.objConfigurationM.SRCZIPFilePath = dbml.Configurations.Where(p => p.KEYName == "SRCZIPFilePath").FirstOrDefault().KEYValue.ToString();
                        objProductDocsResponse.objConfigurationM.SRCZIPFileDate = dbml.Configurations.Where(p => p.KEYName == "SRCZIPFileDate").FirstOrDefault().KEYValue.ToString();

                        #region Configuration Masters
                        objProductDocsResponse.lstConfigurationM = new List<ConfigurationEntity>();
                        var lstConfigurations = dbml.Configurations.ToList();
                        foreach (var item in lstConfigurations)
                        {
                            ConfigurationEntity objConfigurationEntity = new ConfigurationEntity();
                            objConfigurationEntity.ConfigID = item.ConfigID;
                            objConfigurationEntity.KEYName = item.KEYName;
                            if (objConfigurationEntity.ConfigID != 1)
                                objConfigurationEntity.KEYValue = item.KEYValue;
                            else
                                objConfigurationEntity.KEYValue = dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat);

                            objProductDocsResponse.lstConfigurationM.Add(objConfigurationEntity);
                        }
                        #endregion

                        #region "Get Categories"
                        List<CategoryMasterEntity> lstCats = (from x in dbml.CategoryMasters
                                                              where x.UpdatedDate > objUserMasterEntity.UpdatedDate
                                                              && x.UpdatedDate <= dtCurrentUTC
                                                              select new CategoryMasterEntity
                                                              {
                                                                  CategoryID = x.CategoryID,
                                                                  Categoryname = x.CategoryName,
                                                                  ParentCategoryID = x.ParentCategoryID,
                                                                  status = x.CategoryStatus,
                                                                  ImageFileName = x.ImageFilePath,
                                                                  PromoID = x.PromoID,
                                                                  LangID = x.LangID,
                                                                  Priority = x.Priority,
                                                                  UpdatedDate = x.UpdatedDate,
                                                                  ERPCategoryID = x.ERPCategoryID == null ? 0 : x.ERPCategoryID.Value
                                                              }).ToList();



                        lstCats = (from x in lstCats
                                   select new CategoryMasterEntity
                                   {
                                       CategoryID = x.CategoryID,
                                       Categoryname = x.Categoryname,
                                       ParentCategoryID = x.ParentCategoryID,
                                       status = x.status,
                                       ImageFileName = x.ImageFileName,
                                       PromoID = x.PromoID,
                                       LangID = x.LangID,
                                       Priority = x.Priority,
                                       UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                       ERPCategoryID = x.ERPCategoryID
                                   }).ToList();

                        //here
                        objProductDocsResponse.lstcat = lstCats;
                        #endregion

                        #region "Get Brands"
                        List<BrandMasterEntity> lstBrands = (from x in dbml.BrandStyleMasters
                                                             where x.UpdatedDate > objUserMasterEntity.UpdatedDate
                                                             && x.UpdatedDate <= dtCurrentUTC
                                                             && x.IsBrand == true
                                                             orderby x.BrandIStyleID
                                                             select new BrandMasterEntity
                                                             {
                                                                 BrandID = x.BrandIStyleID,
                                                                 BrandName = x.BrandStyleName,
                                                                 CategoryID = x.ParentID,
                                                                 ImageFileName = x.ImageFilePath,
                                                                 status = x.Status,
                                                                 PromoID = x.PromoID,
                                                                 LangID = x.LangID,
                                                                 Priority = x.Priority,
                                                                 UpdatedDate = x.UpdatedDate,
                                                                 Description = x.Description,
                                                                 IsDeleted = x.IsDeleted,
                                                                 IsPopOrder = x.IsPopOrder,
                                                                 SortOrder = x.SortOrder
                                                             }).ToList();

                        lstBrands = (from x in lstBrands
                                     select new BrandMasterEntity
                                     {
                                         BrandID = x.BrandID,
                                         BrandName = x.BrandName,
                                         CategoryID = x.CategoryID,
                                         ImageFileName = x.ImageFileName,
                                         status = x.status,
                                         PromoID = x.PromoID,
                                         LangID = x.LangID,
                                         Priority = x.Priority,
                                         UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                         Description = x.Description,
                                         IsDeleted = x.IsDeleted,
                                         IsPopOrder = x.IsPopOrder,
                                         SortOrder = x.SortOrder
                                     }).ToList();

                        objProductDocsResponse.lstBrand = lstBrands;

                        #endregion

                        #region "Get Products Documents"
                        List<ProductDocumentConcateEntity> lstProductDocuments = (from producument in dbml.GetProductAddionalDocumentLogin(objUserMaster.TerritoryID, objUserMaster.RoleID, false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1)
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

                        objProductDocsResponse.lstProductDocument = lstProductDocuments;
                        #endregion

                        objProductDocsResponse.ErrorMsg = string.Empty;
                        objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        Int64 intProductDocuments = 0;
                        if (objProductDocsResponse.lstProductDocument != null)
                        {
                            string strProduct = string.Join(",", from item in objProductDocsResponse.lstProductDocument select item.ProductAdditionalDocumentID);
                            string[] words = strProduct.Split('|');

                            if (words != null && words.Length > 0)
                                intProductDocuments = words.Length - 1;
                        }

                        #region Audit IPAD Sync Logs
                        try
                        {
                            IPADSyncData objIPADSyncData = new IPADSyncData();
                            objIPADSyncData.UserId = objUserMaster.UserID;
                            objIPADSyncData.IsPartialSync = false;
                            if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                                objIPADSyncData.PartialSyncFromDateTimeSendByIPAD = objUserMasterEntity.UpdatedDate;
                            objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                            if (lstProductDocuments != null) objIPADSyncData.LoginProductDocument = intProductDocuments;
                            objIPADSyncData.VersionNumber = objUserMasterEntity.VersionNumber;
                            objIPADSyncData.SuccessMsg = "New Product Documents call";
                            CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion

                        return objProductDocsResponse;
                    }
                    else
                    {
                        objProductDocsResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objProductDocsResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                        try
                        {
                            #region Audit IPAD Sync Logs
                            IPADSyncData objIPADSyncData = new IPADSyncData();
                            objIPADSyncData.UserId = 0;
                            if (objUserMasterEntity.UpdatedDate == DateTime.MinValue)
                                objIPADSyncData.IsPartialSync = false;
                            else
                                objIPADSyncData.IsPartialSync = true;

                            if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                                objIPADSyncData.PartialSyncFromDateTimeSendByIPAD = objUserMasterEntity.UpdatedDate;

                            objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                            objIPADSyncData.LoginUserName = strUserName;
                            objIPADSyncData.LoginPassword = strPassword;
                            objIPADSyncData.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                            objIPADSyncData.VersionNumber = objUserMasterEntity.VersionNumber;

                            CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                            #endregion
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }

                    }
                }
                return objProductDocsResponse;
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, ex.Message.ToString(), objUserMasterEntity.VersionNumber);
                #endregion

            }
            return objProductDocsResponse;
        }
        #endregion

        #region "Add Favorite"
        public FavoriteResponse AddEditFavorite(List<FavoriterEntity> objFavoriteEntityList)
        {
            FavoriteResponse objFavoriteResponse = new FavoriteResponse();

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            objFavoriteResponse = ValidateAddFavorite(objFavoriteEntityList);

            if (!string.IsNullOrEmpty(objFavoriteResponse.ErrorMsg))
                return objFavoriteResponse;

            try
            {

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                        List<FavoriterEntity> lstFavoriteEntities = new List<FavoriterEntity>();
                        lstFavoriteEntities = objFavoriteEntityList;
                        if (lstFavoriteEntities != null)
                        {
                            foreach (FavoriterEntity objFavorite in lstFavoriteEntities)
                            {
                                System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                try
                                {
                                    DateTime? dtDateCreated = DateTime.Now;
                                    bool IsValid = true;

                                if (IsValid)
                                {
                                    dbml.AddUpdateFavorite(objFavorite.UserId, objFavorite.ProductID, objFavorite.IsDeleted, dtDateCreated, paramOutputMessage);

                                    if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                    {
                                        lstSuccess.Add("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString());
                                        sbSuccess.Append("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString() + ",");
                                    }
                                    else
                                    {
                                        lstError.Add("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString() + " " + paramOutputMessage.Value.ToString());
                                        sbError.Append("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString() + " " + paramOutputMessage.Value.ToString() + ",");
                                    }
                                }
                                else
                                {
                                    lstError.Add("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString());
                                    sbError.Append("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString() + ",");
                                 }
                                }
                                catch (Exception ex)
                                {
                                    lstError.Add("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString() + " " + ex.Message.ToString());
                                    sbError.Append("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString() + " " + ex.Message.ToString() + ",");
                                    log.Error("UserID : " + objFavorite.UserId.ToString() + ", ProductId : " + objFavorite.ProductID.ToString() + " " + ex.Message.ToString());
                                }
                            }
                            objFavoriteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objFavoriteResponse.ErrorMsg = string.Empty;

                            return objFavoriteResponse;
                        }
                        else
                        {
                            objFavoriteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objFavoriteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ContactInfoRequired;

                            return objFavoriteResponse;
                        }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);//Kiran

                objFavoriteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objFavoriteResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();

                return objFavoriteResponse;
            }
        }
        

        public FavoriteResponse ValidateAddFavorite(List<FavoriterEntity> objFavoriterEntity)
        {
            FavoriteResponse objFavoriteResponse = new FavoriteResponse();
            #region "Request Validation"
            foreach (FavoriterEntity objFavorite in objFavoriterEntity)
            {
                if (objFavorite.UserId <= 0)
                {
                    objFavoriteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserIdRequired;
                    objFavoriteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objFavoriteResponse;
                }

                if (objFavorite.ProductID <= 0)
                {
                    objFavoriteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ProductIDRequired;
                    objFavoriteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objFavoriteResponse;
                }
            }
            #endregion
            return objFavoriteResponse;
        }
        #endregion
    }
}
