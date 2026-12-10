using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.ResponseModel;
using DataLayer.MetaData;
using DataLayer.Model;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Web;
using Common;
using log4net;
using System.Globalization;
using DataLayer.ResponseModel.Services;

namespace DataLayer.Services
{
    public class CustomerServices
    {
        #region Contructor
        public CustomerServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(CustomerServices));
        #endregion

        #region "Validate Add Customer"
        public CustomerResponse ValidateAddCustomer(CustomerUserMasterEntity objCustomerUserMasterEntity)
        {
            CustomerResponse objCustomerResponse = new CustomerResponse();
            #region "Request Validation"
            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.UserName))
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.PIN))
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (objCustomerUserMasterEntity.lstCustomers.Count == 0)
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerInfoRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            List<CustomerMasterEntity> lstCustomerEntities = new List<CustomerMasterEntity>();
            lstCustomerEntities = objCustomerUserMasterEntity.lstCustomers;

            foreach (CustomerMasterEntity obj in lstCustomerEntities)
            {
                if (string.IsNullOrEmpty(obj.CustomerName))
                {
                    objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerNameIsRequired;
                    objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objCustomerResponse;
                }
            }
            #endregion
            return objCustomerResponse;
        }
        #endregion

        #region "Validate Add Customer Document"
        public CustomerResponse ValidateAddCustomerDocument(GetCustomerUserMasterEntity objCustomerUserMasterEntity)
        {
            CustomerResponse objCustomerResponse = new CustomerResponse();
            #region "Request Validation"
            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.UserName))
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.PIN))
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (objCustomerUserMasterEntity.CustomerID == 0)
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerIDRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (objCustomerUserMasterEntity.lstCustomerDocs != null && objCustomerUserMasterEntity.lstCustomerDocs.Count == 0)
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerDocumentNameIsRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }


            #endregion
            return objCustomerResponse;

        }

        #endregion

        #region "Validate Delete Customer Document"
        public CustomerResponse ValidateDeleteCustomerDocument(GetCustomerUserMasterEntity objCustomerUserMasterEntity)
        {
            CustomerResponse objCustomerResponse = new CustomerResponse();
            #region "Request Validation"
            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.UserName))
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.PIN))
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (objCustomerUserMasterEntity.CustomerID == 0)
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerIDRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (objCustomerUserMasterEntity.lstCustomerDocs != null && objCustomerUserMasterEntity.lstCustomerDocs.Count == 0)
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerDocumentNameIsRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }


            #endregion
            return objCustomerResponse;

        }

        #endregion

        #region "Delete customer document"
        public CustomerDeleteDocumentEntity Deletecustomerdocument(CustomerDeleteDocumentEntity objcustomerusermasterentity)
        {
            CustomerDeleteDocumentEntity objresponse = new CustomerDeleteDocumentEntity();

            List<string> lstsuccess = new List<string>();
            List<string> lsterror = new List<string>();

            try
            {
                string strusername = Common.Library.GetSafeText(Convert.ToString(objcustomerusermasterentity.UserName.ToLower().Trim()));
                string strpin = Common.Library.GetSafeText(Convert.ToString(objcustomerusermasterentity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objusermaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strusername && x.PIN.ToLower() == strpin
                                                select x).FirstOrDefault();

                    if (objusermaster != null)
                    {

                        if (objusermaster.IsInActive)
                        {
                            objresponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objresponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objresponse;
                        }

                        CustomerDocument objcustomerdocument = new CustomerDocument();
                        List<CustomerDeleteDocuments> lstDocumentList = new List<CustomerDeleteDocuments>();
                        lstDocumentList = objcustomerusermasterentity.lstCustomerDeleteDocuments;

                        foreach (CustomerDeleteDocuments obj in objcustomerusermasterentity.lstCustomerDeleteDocuments)
                        {

                            List<CustomerDocument> objCustomerDocumentDB = (from x in dbml.CustomerDocuments
                                                                            where x.DeviceDocumentID.ToLower() == obj.DeviceDocumentID.ToLower()
                                                                            select x).ToList();

                            if (objCustomerDocumentDB != null && objCustomerDocumentDB.Count > 0)
                            {

                                foreach (CustomerDocument objDoc in objCustomerDocumentDB)
                                {
                                    DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                                    objDoc.IsDelete = true;
                                    objDoc.IsExported = false;
                                    objDoc.UpdateDateTime = dtCurrentUTC;
                                    dbml.SaveChanges();

                                    #region Audit Customer Document Logs
                                    AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                                    objAuditCustomerDocument.UserID = objusermaster.UserID;
                                    objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                                    objAuditCustomerDocument.CustomerDocumentID = objDoc.CustomerDocumentID;

                                    dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                                    dbml.SaveChanges();
                                    #endregion

                                    lstsuccess.Add(obj.DeviceDocumentID);
                                }
                            }
                            else
                            {
                                lsterror.Add(obj.DeviceDocumentID + " Not Found");
                                log.Info(objusermaster.UserID + "-" + obj.DeviceDocumentID + " " + " Not Found");
                            }

                        }

                        objresponse.lstSuccess = lstsuccess;
                        objresponse.lstError = lsterror;


                        //#region "Logs"

                        //IPADSyncData objSyncData = new IPADSyncData();
                        //objSyncData.UserId = objusermaster.UserID;
                        //objSyncData.IsPartialSync = true;
                        //objSyncData.SuccessMsg = string.Join(",", from item in lstsuccess select item);
                        //objSyncData.ErrorMsg = string.Join(",", from item in lsterror select item);
                        //objSyncData.SyncCurrentDateTime = CommonService.GetCurrentUTCTime();
                        //objSyncData.DeleteCustomerDocument = (objcustomerusermasterentity.lstCustomerDeleteDocuments != null && objcustomerusermasterentity.lstCustomerDeleteDocuments.Count > 0) ? objcustomerusermasterentity.lstCustomerDeleteDocuments.Count : 0;

                        //IPADSyncService objService = new IPADSyncService();
                        //objService.AddLogs(objSyncData);

                        //#endregion

                        objresponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objresponse.ErrorMsg = string.Empty;

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncCustomerDocumentLog(objusermaster.UserID, objcustomerusermasterentity.lstCustomerDeleteDocuments.Count, lstsuccess.Count.ToString(), lsterror.Count.ToString(), 2);
                        #endregion

                        return objresponse;
                    }
                    else
                    {
                        objresponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objresponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        //#region Audit Customer Document Logs
                        //AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                        //objAuditCustomerDocument.UserID = 0;
                        //objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                        //objAuditCustomerDocument.CustomerDocumentID = 0;
                        //objAuditCustomerDocument.LoginUserName = strusername;
                        //objAuditCustomerDocument.LoginPassword = strpin;
                        //objAuditCustomerDocument.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        //dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                        //dbml.SaveChanges();
                        //#endregion

                        return objresponse;
                    }
                }
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                #region Audit Customer Document Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                    objAuditCustomerDocument.UserID = 0;
                    objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                    objAuditCustomerDocument.CustomerDocumentID = 0;
                    objAuditCustomerDocument.ErrorMsg = ex.Message.ToString();

                    dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", ex.Message.ToString());
                #endregion

                objresponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objresponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objresponse;
            }
        }
        #endregion

        #region "Add Customer Document"
        public CustomerResponse AddCustomerDocument(GetCustomerUserMasterEntity objCustomerUserMasterEntity)
        {
            CustomerResponse objCustomerResponse = new CustomerResponse();

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            objCustomerResponse = ValidateAddCustomerDocument(objCustomerUserMasterEntity);

            if (!string.IsNullOrEmpty(objCustomerResponse.ErrorMsg))
                return objCustomerResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCustomerUserMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCustomerUserMasterEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {

                        if (objUserMaster.IsInActive)
                        {
                            objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objCustomerResponse;
                        }

                        foreach (CustomerUserDocumentEntity obj in objCustomerUserMasterEntity.lstCustomerDocs)
                        {
                            try
                            {
                                CustomerDocument objCustomerDocument = new CustomerDocument();
                                objCustomerDocument.CustomerID = objCustomerUserMasterEntity.CustomerID;

                                if (string.IsNullOrEmpty(Common.Library.GetSafeText(obj.CustomerDocumentName)))
                                {
                                    sbError.Append(App_GlobalResources.ResMessagesEnglish.CustomerDocumentNameIsRequired);
                                    lstError.Add(App_GlobalResources.ResMessagesEnglish.CustomerDocumentNameIsRequired);
                                    log.Info(objUserMaster.UserID + "-" + obj.CustomerDocumentName + " " + App_GlobalResources.ResMessagesEnglish.CustomerDocumentNameIsRequired);
                                }
                                else
                                {
                                    try
                                    {
                                        DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());

                                        objCustomerDocument.IsDelete = false;
                                        objCustomerDocument.DocumentType = Common.Library.GetSafeText(obj.DocumentType);
                                        objCustomerDocument.CustomerDocumentPath = Common.Library.GetSafeText(obj.CustomerDocumentName);
                                        objCustomerDocument.ImportedFrom = (int)Common.Library.ResourceType.IOSIpad;
                                        objCustomerDocument.OriginalFileName = Common.Library.GetSafeText(obj.CustomerDocumentName);
                                        objCustomerDocument.IsExported = false;
                                        objCustomerDocument.CreateDateTime = dtCurrentUTC;
                                        objCustomerDocument.UpdateDateTime = dtCurrentUTC;
                                        objCustomerDocument.Description = obj.Description;
                                        objCustomerDocument.IsPublishedToChild = Convert.ToBoolean(obj.IsPublishedToChild);

                                        dbml.CustomerDocuments.Add(objCustomerDocument);
                                        dbml.SaveChanges();
                                        lstSuccess.Add(Common.Library.GetSafeText(obj.CustomerDocumentName));

                                        #region Audit Customer Document Logs
                                        AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                                        objAuditCustomerDocument.UserID = objUserMaster.UserID;
                                        objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                                        objAuditCustomerDocument.CustomerDocumentID = obj.CustomerDocumentID;

                                        dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                                        dbml.SaveChanges();
                                        #endregion
                                    }
                                    catch (Exception e)
                                    {

                                        #region Audit Customer Document Logs
                                        AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                                        objAuditCustomerDocument.UserID = objUserMaster.UserID;
                                        objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                                        objAuditCustomerDocument.CustomerDocumentID = obj.CustomerDocumentID;
                                        objAuditCustomerDocument.ErrorMsg = e.Message;
                                        dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                                        dbml.SaveChanges();
                                        #endregion;
                                    }

                                }
                            }
                            catch (Exception ex)
                            {
                                //log.Error(ex);//Kiran
                                #region Audit Customer Document Logs
                                AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                                objAuditCustomerDocument.UserID = objUserMaster.UserID;
                                objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                                objAuditCustomerDocument.CustomerDocumentID = obj.CustomerDocumentID;
                                objAuditCustomerDocument.ErrorMsg = ex.Message.ToString();

                                dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                                dbml.SaveChanges();
                                #endregion

                                lstError.Add(Common.Library.GetSafeText(obj.CustomerDocumentName) + "--" + ex.Message.ToString());
                                log.Info(objUserMaster.UserID + "-" + obj.CustomerDocumentName + " " + App_GlobalResources.ResMessagesEnglish.CustomerDocumentNameIsRequired);
                            }
                        }

                        objCustomerResponse.lstSuccessCustomers = lstSuccess;
                        objCustomerResponse.lstErrorCustomers = lstError;


                        //#region "Logs"

                        //IPADSyncData objSyncData = new IPADSyncData();
                        //objSyncData.UserId = objUserMaster.UserID;
                        //objSyncData.IsPartialSync = true;
                        //objSyncData.SuccessMsg = string.Join(",", from item in lstSuccess select item);
                        //objSyncData.ErrorMsg = string.Join(",", from item in lstError select item);
                        //objSyncData.SyncCurrentDateTime = CommonService.GetCurrentUTCTime();
                        //objSyncData.AddCustomerDocument = (objCustomerUserMasterEntity.lstCustomerDocs != null && objCustomerUserMasterEntity.lstCustomerDocs.Count > 0) ? objCustomerUserMasterEntity.lstCustomerDocs.Count : 0;

                        //IPADSyncService objService = new IPADSyncService();
                        //objService.AddLogs(objSyncData);

                        //#endregion

                        objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                        objCustomerResponse.ErrorMsg = string.Empty;

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncCustomerDocumentLog(objUserMaster.UserID, objCustomerUserMasterEntity.lstCustomerDocs.Count, lstSuccess.Count.ToString(), lstError.Count.ToString(), 1);
                        #endregion

                        return objCustomerResponse;
                    }
                    else
                    {
                        objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        //#region Audit Customer Document Logs
                        //AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                        //objAuditCustomerDocument.UserID = 0;
                        //objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                        //objAuditCustomerDocument.CustomerDocumentID = 0;
                        //objAuditCustomerDocument.LoginUserName = strUserName;
                        //objAuditCustomerDocument.LoginPassword = strPin;
                        //objAuditCustomerDocument.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        //dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                        //dbml.SaveChanges();
                        //#endregion

                        return objCustomerResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                #region Audit Customer Document Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                    objAuditCustomerDocument.UserID = 0;
                    objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                    objAuditCustomerDocument.CustomerDocumentID = 0;
                    objAuditCustomerDocument.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();

                    dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", ex.Message.ToString());
                #endregion

                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCustomerResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objCustomerResponse;
            }
        }
        #endregion

        #region "GetCustomer"

        public CustomerResponse GetCustomer(GetCustomerUserMasterEntity objCustomerUserMasterEntity, DateTime dtCurrentUTC)
        {
            CustomerResponse objCustomerResponse = new CustomerResponse();
            #region "Request Validation"
            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.UserName))
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.PIN))
            {
                objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objCustomerResponse;
            }

            DateTime dtSearch = new DateTime(1900, 1, 1);
            if (string.IsNullOrEmpty(objCustomerUserMasterEntity.UpdateDate))
                dtSearch = new DateTime(1900, 1, 1);
            else
            {
                CultureInfo us = new CultureInfo("en-US");
                try
                {
                    dtSearch = DateTime.ParseExact(objCustomerUserMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);

                    if (dtSearch > Common.Library.GetCurrentCSTTime())
                    {
                        objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                        objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        return objCustomerResponse;
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                    objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                    return objCustomerResponse;
                }
            }

            #endregion

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCustomerUserMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCustomerUserMasterEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        System.Data.Entity.Core.Objects.ObjectParameter parameter = new ObjectParameter("TotalPage", typeof(int));
                        List<CustomerMasterEntity> lstCustomers = (from cust in dbml.GetCustomerData(objUserMaster.UserID, objUserMaster.RoleID, false, objCustomerUserMasterEntity.SearchText, objCustomerUserMasterEntity.PageSize, objCustomerUserMasterEntity.PageNo, null, dtSearch, parameter, dtCurrentUTC, "")
                                                                   select new CustomerMasterEntity
                                                                   {

                                                                       CustomerID = cust.CustomerID,
                                                                       CustomerName = cust.CustomerName,
                                                                       AccountType = cust.AccountType,
                                                                       DistributorID = cust.DistributorID,
                                                                       AccountResponsibility = cust.AccountResponsibility,
                                                                       //  AccountClassification=cust.
                                                                       Fax = cust.Fax,
                                                                       Phone = cust.Phone,
                                                                       EmailID = cust.EmailID,
                                                                       Team = cust.Team == null ? 0 : cust.Team,
                                                                       TerritoryID = cust.TerritoryID,
                                                                       Broker = cust.Broker,
                                                                       AssignUserId = cust.AssignUserId,
                                                                       Buyer = cust.Buyer,
                                                                       StoreCount = cust.StoreCount == null ? 0 : cust.StoreCount,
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
                                                                       ranking = cust.ranking,
                                                                       deleted = cust.IsDeleted,
                                                                       StateTobaccoLicense = cust.StateTobaccoLicense,
                                                                       RetailerLicense = cust.RetailerLicense,
                                                                       RetailerSalesTaxCertificate = cust.RetailerSalesTaxCertificate,
                                                                       TaxStatement = cust.TaxStatement,
                                                                       Cslyr = cust.Cslyr,
                                                                       Target = cust.Target,
                                                                       Csytd = cust.Csytd,
                                                                       CSNeeded = cust.CSNeeded,
                                                                       EarnedPoints = cust.EarnedPoints,
                                                                       BonusPoints = cust.BonusPoints,
                                                                       Qualified = cust.Qualified,
                                                                       NetPoints = cust.NetPoints,
                                                                       NeededPoint = cust.NeededPoint,
                                                                       BuyType = cust.Buyer,
                                                                       TradeType = cust.TradeType

                                                                   }).ToList();



                        foreach (CustomerMasterEntity obj in lstCustomers)
                        {

                            obj.lstCustomerDocs = (from x in dbml.GetCustomerDocuments(obj.CustomerID, dtSearch)
                                                   select new CustomerUserDocumentEntity
                                                   {
                                                       CustomerDocumentID = x.CustomerDocumentID,
                                                       CustomerID = x.CustomerID,
                                                       CustomerDocumentName = x.CustomerDocumentPath,
                                                       ResponseCreateDateTime = x.CreateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                       ResponseUpdateDateTime = x.UpdateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                                                   }).ToList();
                        }

                        objCustomerResponse.lstCustomersData = lstCustomers;
                        objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objCustomerResponse.ErrorMsg = string.Empty;
                        return objCustomerResponse;
                    }
                    else
                    {

                        objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objCustomerResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCustomerResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objCustomerResponse;
            }

        }

        #endregion

        #region "Add Customer"
        public CustomerResponse AddEditCustomer(CustomerUserMasterEntity objCustomerUserMasterEntity)
        {
            CustomerResponse objCustomerResponse = new CustomerResponse();

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            List<string> lstContactSuccess = new List<string>();
            List<string> lstContactError = new List<string>();

            List<string> lstCustomerDistSuccess = new List<string>();
            List<string> lstCustomerDistError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            StringBuilder sbContactSuccess = new StringBuilder();
            StringBuilder sbContactError = new StringBuilder();

            StringBuilder sbCustomerDistSuccess = new StringBuilder();
            StringBuilder sbCustomerDistError = new StringBuilder();

            objCustomerResponse = ValidateAddCustomer(objCustomerUserMasterEntity);

            if (!string.IsNullOrEmpty(objCustomerResponse.ErrorMsg))
                return objCustomerResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCustomerUserMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCustomerUserMasterEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objCustomerResponse;
                        }

                        List<CustomerMasterEntity> lstCustomerEntities = new List<CustomerMasterEntity>();
                        lstCustomerEntities = objCustomerUserMasterEntity.lstCustomers;
                        if (lstCustomerEntities != null)
                        {
                            foreach (CustomerMasterEntity objCustomer in lstCustomerEntities)
                            {
                                System.Data.Entity.Core.Objects.ObjectParameter paramCustomerID = new ObjectParameter("CustomerId", typeof(Int64));
                                System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                Int32 intAccountType = objCustomer.AccountType == 0 ? (int)Common.Library.CustomerType.InDirectCustomer : objCustomer.AccountType;
                                try
                                {
                                    List<DataLayer.MetaData.CustomerUserDocumentEntity> lstCustomerUserDocumentEntity = new List<DataLayer.MetaData.CustomerUserDocumentEntity>();
                                    lstCustomerUserDocumentEntity = objCustomer.lstCustomerDocs;

                                    string strCustomerDocs = string.Empty;
                                    if (objCustomer.TerritoryID == null) objCustomer.TerritoryID = 0;
                                    if (objCustomer.SupplyChainID == null) objCustomer.SupplyChainID = 0;

                                    CustomerMaster objCustomerMasterCheck = (from custCheck in dbml.CustomerMasters
                                                                             where custCheck.DeviceCustomerID == objCustomer.DeviceCustomerID
                                                                             select custCheck).FirstOrDefault();

                                    string strSupplyChainIds = null;

                                    if (objCustomer.SupplyChainIDs != null && objCustomer.SupplyChainIDs.Count > 0)
                                    {
                                        strSupplyChainIds = string.Join(",", objCustomer.SupplyChainIDs);
                                    }

                                    DateTime? dtDateCreated = null;
                                    bool IsValid = true;

                                    try
                                    {
                                        if (string.IsNullOrWhiteSpace(objCustomer.CreateDate))
                                        {
                                            objCustomer.CreateDate = (objCustomerMasterCheck != null) ? objCustomerMasterCheck.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat) : DateTime.Now.ToString(Common.StatusErrorResponses.ResponseDateFormat);
                                        }
                                        CultureInfo us = new CultureInfo("en-US");
                                        dtDateCreated = DateTime.ParseExact(objCustomer.CreateDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                    }
                                    catch (Exception ex)
                                    {
                                        IsValid = false;
                                        log.Error("LN::757 -"+ex?.Message);
                                        #region Audit Customer Logs
                                        AuditCustomer objAuditCustomer = new AuditCustomer();
                                        objAuditCustomer.UserID = objUserMaster.UserID;
                                        objAuditCustomer.AuditDateTime = DateTime.UtcNow;
                                        objAuditCustomer.CustomerID = objCustomer.DeviceCustomerID;
                                        objAuditCustomer.ErrorMsg = ex.Message.ToString();
                                        AuditCustomerLog.AddCustomerLog(objAuditCustomer);

                                        #endregion

                                        lstError.Add(objCustomer.DeviceCustomerID + " - " + objCustomer.CreateDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate);
                                        sbError.Append(objCustomer.DeviceCustomerID + " - " + objCustomer.CreateDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate + ",");
                                    }

                                    DateTime? dtLastCallActivityDate = null;
                                    if (IsValid && !string.IsNullOrWhiteSpace(objCustomer.LastCallActivityDate)) {
                                        try
                                        {
                                            CultureInfo us = new CultureInfo("en-US");
                                            dtLastCallActivityDate = DateTime.ParseExact(objCustomer.LastCallActivityDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                        }
                                        catch (Exception ex)
                                        {
                                            IsValid = false;
                                            log.Error("LN::782 -" + ex?.Message);
                                            #region Audit Customer Logs
                                            AuditCustomer objAuditCustomer = new AuditCustomer();
                                            objAuditCustomer.UserID = objUserMaster.UserID;
                                            objAuditCustomer.AuditDateTime = DateTime.UtcNow;
                                            objAuditCustomer.CustomerID = objCustomer.DeviceCustomerID;
                                            objAuditCustomer.ErrorMsg = ex.Message.ToString();
                                            AuditCustomerLog.AddCustomerLog(objAuditCustomer);
                                            #endregion

                                            lstError.Add(objCustomer.DeviceCustomerID + " - " + objCustomer.LastCallActivityDate + "- Please Enter Valid Last CallActivity Date");
                                            sbError.Append(objCustomer.DeviceCustomerID + " - " + objCustomer.LastCallActivityDate + "- Please Enter Valid Last CallActivity Date,");
                                        }
                                    }

                                    double? Latitude = null;
                                    double? Longitude = null;
                                    if (objCustomer.AccountType == (int)Common.Library.CustomerType.DistributorDirectCustomer && objCustomer.SupplyChainIDs != null && objCustomer.SupplyChainIDs.Count > 0)
                                    {
                                        sbError.Append(objCustomer.DeviceCustomerID + " In case of direct customer no supply chain ids are allowed");
                                        lstError.Add(objCustomer.DeviceCustomerID + " In case of direct customer no supply chain ids are allowed");
                                        log.Info(objUserMaster.UserID + "-" + objCustomer.DeviceCustomerID + " In case of direct customer no supply chain ids are allowed");
                                    }
                                    else
                                    {
                                        if (objCustomerMasterCheck == null && IsValid)
                                        {
                                            if (objCustomer.AccountClassification != 38)
                                                objCustomer.deleted = false;
                                            string AddressLine1 = objCustomer.PhysicalAddress;
                                            string City = objCustomer.PhysicalAddressCityID;
                                            string stateName = "";
                                            if (objCustomer.PhysicalAddressStateID != null)
                                                if (objCustomer.PhysicalAddressStateID > 0)
                                                    stateName = dbml.StateMasters.Where(p => p.StateID == objCustomer.PhysicalAddressStateID).FirstOrDefault().StateName;
                                            string Zipcode = objCustomer.PhysicalAddressZipCode;

                                            JsonUtils.AddressUtils.getAddressLatLong(AddressLine1, City, stateName, Zipcode, out Latitude, out Longitude);

                                            dbml.InsertCustomer((int)Common.Library.OperationMode.Add, intAccountType, objCustomer.Team, objCustomer.StoreCount, (int)Common.Library.ResourceType.IOSIpad, false,
                                                Common.Library.GetSafeText(objCustomer.CustomerName), objCustomer.DistributorID, Common.Library.GetSafeText(objCustomer.AccountResponsibility), objCustomer.AccountClassification, objCustomer.Fax, Common.Library.GetSafeText(objCustomer.Phone), Common.Library.GetSafeText(objCustomer.EmailID),
                                                objCustomer.TerritoryID, Common.Library.GetSafeText(objCustomer.Broker), objCustomer.AssociatedInternalSalesGuy, objUserMaster.UserID.ToString(), objCustomer.Buyer,
                                                objCustomer.SupplyChainID, objCustomer.ManagerName, objCustomer.NoteDescription,
                                                Common.Library.GetSafeText(objCustomer.DeviceCustomerID), Common.Library.GetSafeText(objCustomer.PhysicalAddress), objCustomer.PhysicalAddressCityID, objCustomer.PhysicalAddressStateID,
                                                Common.Library.GetSafeText(objCustomer.PhysicalAddressZipCode), Common.Library.GetSafeText(objCustomer.MailingAddress), objCustomer.MailingAddressCityID, objCustomer.MailingAddressStateID,
                                                Common.Library.GetSafeText(objCustomer.MailingAddressZipCode), Common.Library.GetSafeText(objCustomer.ShippingAddress), objCustomer.ShippingAddressCityID, objCustomer.ShippingAddressStateID,
                                                Common.Library.GetSafeText(objCustomer.ShippingAddressZipCode), objUserMaster.UserID,
                                                strCustomerDocs, objCustomer.IsCreatePermanent, objCustomer.CustomerParentID, paramCustomerID,
                                                paramOutputMessage, Common.Library.GetSafeText(objCustomer.DeviceDistributorCustomerID), Common.Library.GetSafeText(strSupplyChainIds), Common.Library.GetSafeText(objCustomer.CustomerNumber), objCustomer.ParentID, Latitude, Longitude, objCustomer.ranking, objCustomer.deleted, dtDateCreated,
                                                objCustomer.YTDCurrentYear, objCustomer.YTDLastYear, objCustomer.YTDCasesCurrentYear, objCustomer.YTDCasesLastYear, objCustomer.VarianceYTD, objCustomer.VarianceMTD,
                                                objCustomer.StateTobaccoLicense, objCustomer.RetailerLicense, objCustomer.RetailerSalesTaxCertificate, objCustomer.TaxStatement
                                                , objCustomer.OrderDeliveryWeekDays,dtLastCallActivityDate);

                                            //log.Error("Start::LN::778 - " + paramOutputMessage.Value.ToString());
                                            //log.Error("Start::LN::779 - Insert Complete");
                                            if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                            {
                                                lstSuccess.Add(objCustomer.DeviceCustomerID);
                                                sbSuccess.Append(objCustomer.DeviceCustomerID + ",");
                                            }
                                            else
                                            {
                                                lstError.Add(objCustomer.DeviceCustomerID + " " + paramOutputMessage.Value.ToString());
                                                sbError.Append(objCustomer.DeviceCustomerID + " " + paramOutputMessage.Value.ToString() + ",");
                                            }

                                            #region Contact updates
                                            #region Customer Contact Field updates
                                            if ((!string.IsNullOrEmpty(objCustomer.ContactName) || !string.IsNullOrEmpty(objCustomer.ContactEmail)
                                               || !string.IsNullOrEmpty(objCustomer.ContactPhone) || !string.IsNullOrEmpty(objCustomer.ContactRole)) && intAccountType == 2)
                                            {
                                                System.Data.Entity.Core.Objects.ObjectParameter paramContactID = new ObjectParameter("ContactId", typeof(Int64));
                                                System.Data.Entity.Core.Objects.ObjectParameter paramContactOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                                try
                                                {
                                                    ContactMasterEntity objContactTmp = new ContactMasterEntity();
                                                    objContactTmp.ContactName = objCustomer.ContactName;
                                                    objContactTmp.ContactEmail = objCustomer.ContactEmail;
                                                    objContactTmp.ContactRole = objCustomer.ContactRole;
                                                    objContactTmp.ContactPhone = objCustomer.ContactPhone;

                                                    objContactTmp.IsDeleted = false;
                                                    dbml.AddUpdateContactIpad(objContactTmp.DeviceContactID, objCustomer.DeviceCustomerID, objContactTmp.RankID, objContactTmp.PositionID,
                                                        (int)Common.Library.ResourceType.IOSIpad, objContactTmp.ContactName, objContactTmp.ContactRole,
                                                        objContactTmp.ContactEmail, objContactTmp.ContactPhone, "", objContactTmp.ContactCellPhone, objContactTmp.ContactNote, objContactTmp.FirstName, objContactTmp.LastName, objUserMaster.UserID, dtDateCreated, false, objContactTmp.IsDeleted, paramContactID, paramContactOutputMessage);

                                                    if (paramContactOutputMessage.Value.ToString().ToLower().Contains("success"))
                                                    {
                                                        lstContactSuccess.Add(paramContactID.Value.ToString());
                                                        sbContactSuccess.Append(paramContactID.Value.ToString() + ",");
                                                    }
                                                    else
                                                    {
                                                        lstContactError.Add(paramContactID.Value.ToString() + " " + paramContactOutputMessage.Value.ToString());
                                                        sbContactError.Append(paramContactID.Value.ToString() + " " + paramContactOutputMessage.Value.ToString() + ",");
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    if (ex.InnerException != null)
                                                    {
                                                        log.Error("InnerException LN::836 :-" + ex.InnerException.Message);
                                                    }
                                                    else
                                                    {
                                                        log.Error("LN::866 -" + ex?.Message);
                                                    }
                                                    #region Audit Contact Logs
                                                    AuditContact objAuditContact = new AuditContact();
                                                    objAuditContact.UserID = objUserMaster.UserID;
                                                    objAuditContact.AuditDateTime = DateTime.UtcNow;
                                                    objAuditContact.ContactID = objCustomer.DeviceCustomerID;
                                                    objAuditContact.ErrorMsg = "Customer Contact error  - " + ex.Message.ToString();
                                                    AuditContactLog.AddContactLog(objAuditContact);
                                                    #endregion

                                                    lstContactError.Add(objCustomer.DeviceCustomerID + " " + ex.Message.ToString());
                                                    sbContactError.Append(objCustomer.DeviceCustomerID + " " + ex.Message.ToString() + ",");
                                                }
                                            }
                                            #endregion
                                            #endregion

                                            #region Customer Distributor updates
                                            if (objCustomer.lstCustomerDistributors != null && objCustomer.lstCustomerDistributors.Count > 0)
                                            {
                                                foreach (CustomerDistributorEntity objCustomerDistributor in objCustomer.lstCustomerDistributors)
                                                {
                                                    System.Data.Entity.Core.Objects.ObjectParameter paramCustomerDistributorID = new ObjectParameter("CustomerDistributorID", typeof(Int64));
                                                    System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessageSuccess = new ObjectParameter("OutPutMessage", typeof(string));

                                                    try
                                                    {
                                                        bool isValid = true;
                                                        DateTime? dtCreateDate = null;
                                                        try
                                                        {
                                                            CultureInfo us = new CultureInfo("en-US");
                                                            dtCreateDate = DateTime.ParseExact(objCustomerDistributor.CreatedDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            isValid = false;
                                                            lstCustomerDistError.Add(objCustomerDistributor.DeviceCustomerID + " - " + objCustomerDistributor.CreatedDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate);
                                                            sbCustomerDistError.Append(objCustomerDistributor.DeviceCustomerID + " - " + objCustomerDistributor.CreatedDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate + ",");
                                                        }

                                                        if (isValid)
                                                        {
                                                            dbml.AddUpdateCustomerDistributor(objCustomerDistributor.DeviceCustomerID, objCustomerDistributor.DistributorID, false,
                                                                       objCustomerDistributor.IsDeleted, objCustomerDistributor.CreatedBy, dtCreateDate, paramCustomerDistributorID, paramOutputMessageSuccess, objCustomerDistributor.DistributorPriority); //added DistributorPriority

                                                            if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                                            {
                                                                lstCustomerDistSuccess.Add(objCustomerDistributor.DeviceCustomerID);
                                                                sbCustomerDistSuccess.Append(objCustomerDistributor.DeviceCustomerID + ",");
                                                            }
                                                            else
                                                            {
                                                                lstError.Add(objCustomerDistributor.DeviceCustomerID + " " + paramOutputMessage.Value.ToString());
                                                                sbError.Append(objCustomerDistributor.DeviceCustomerID + " " + paramOutputMessage.Value.ToString() + ",");
                                                            }
                                                        }
                                                        else
                                                        {
                                                            lstError.Add(objCustomerDistributor.DeviceCustomerID);
                                                            sbError.Append(objCustomerDistributor.DeviceCustomerID + ",");
                                                        }


                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        if (ex.InnerException != null)
                                                        {
                                                            log.Error("InnerException LN::906 :-" + ex.InnerException.Message);
                                                        }
                                                        lstCustomerDistError.Add(objCustomerDistributor.DeviceCustomerID + " " + ex.Message);
                                                        sbCustomerDistError.Append(objCustomerDistributor.DeviceCustomerID + " " + ex.Message + ",");
                                                    }
                                                }
                                            }
                                            #endregion
                                        }
                                        else if (IsValid)
                                        {
                                            bool isAddressUpdated = false;
                                            if (objCustomer.PhysicalAddress != objCustomerMasterCheck.PhysicalAddress || objCustomer.PhysicalAddressCityID != objCustomerMasterCheck.PhysicalAddressCity
                                                || objCustomer.PhysicalAddressStateID != objCustomerMasterCheck.PhysicalAddressStateID || objCustomer.PhysicalAddressZipCode != objCustomerMasterCheck.PhysicalAddressZipCode)
                                                isAddressUpdated = true;
                                            //Edit Customer
                                            objCustomerMasterCheck = GetCustomerFromRequest(objCustomer, objCustomerMasterCheck, intAccountType, objCustomer.AssignUserId);

                                            if (objCustomerMasterCheck != null)
                                            {
                                                if (objCustomer.AccountClassification != 38)
                                                    objCustomerMasterCheck.IsDeleted = false;

                                                if (isAddressUpdated)
                                                {
                                                    string AddressLine1 = objCustomer.PhysicalAddress;
                                                    string City = objCustomer.PhysicalAddressCityID;
                                                    string stateName = "";
                                                    if (objCustomer.PhysicalAddressStateID != null)
                                                        if (objCustomer.PhysicalAddressStateID > 0)
                                                            stateName = dbml.StateMasters.Where(p => p.StateID == objCustomer.PhysicalAddressStateID).FirstOrDefault().StateName;
                                                    string Zipcode = objCustomer.PhysicalAddressZipCode;

                                                    JsonUtils.AddressUtils.getAddressLatLong(AddressLine1, City, stateName, Zipcode, out Latitude, out Longitude);
                                                }
                                                else
                                                {
                                                    Latitude = objCustomerMasterCheck.Latitude;
                                                    Longitude = objCustomerMasterCheck.Longitude;
                                                }
                                                //log.Error("Start::LN::948 - Insert Start with Mode" + Common.Library.OperationMode.Edit.ToString());
                                                //log.Error(string.Format("Request objCustomer: {0}", Newtonsoft.Json.JsonConvert.SerializeObject(objCustomer)));
                                                dbml.InsertCustomer((int)Common.Library.OperationMode.Edit, intAccountType, objCustomerMasterCheck.Team, objCustomerMasterCheck.StoreCount, objCustomerMasterCheck.ImportedFrom, objCustomerMasterCheck.IsExported,
                                                Common.Library.GetSafeText(objCustomerMasterCheck.CustomerName), objCustomerMasterCheck.DistributorID, Common.Library.GetSafeText(objCustomerMasterCheck.AccountResponsibility), objCustomer.AccountClassification,
                                                Common.Library.GetSafeText(objCustomerMasterCheck.Fax), Common.Library.GetSafeText(objCustomerMasterCheck.Phone), Common.Library.GetSafeText(objCustomerMasterCheck.EmailID),
                                               objCustomerMasterCheck.TerritoryID, Common.Library.GetSafeText(objCustomerMasterCheck.Broker), objCustomerMasterCheck.AssociatedInternalSalesGuy, objCustomerMasterCheck.AssignUserId, objCustomer.Buyer,
                                               objCustomerMasterCheck.SupplyChainID, Common.Library.GetSafeText(objCustomerMasterCheck.ManagerName), Common.Library.GetSafeText(objCustomer.NoteDescription),
                                                Common.Library.GetSafeText(objCustomerMasterCheck.DeviceCustomerID), Common.Library.GetSafeText(objCustomerMasterCheck.PhysicalAddress), objCustomerMasterCheck.PhysicalAddressCity, objCustomerMasterCheck.PhysicalAddressStateID,
                                               Common.Library.GetSafeText(objCustomerMasterCheck.PhysicalAddressZipCode), Common.Library.GetSafeText(objCustomerMasterCheck.MailingAddress), objCustomerMasterCheck.MailingAddressCity, objCustomerMasterCheck.MailingAddressStateID,
                                               Common.Library.GetSafeText(objCustomerMasterCheck.MailingAddressZipCode), Common.Library.GetSafeText(objCustomerMasterCheck.ShippingAddress), objCustomerMasterCheck.ShippingAddressCity, objCustomerMasterCheck.ShippingAddressStateID,
                                               Common.Library.GetSafeText(objCustomerMasterCheck.ShippingAddressZipCode), objUserMaster.UserID,
                                               strCustomerDocs, objCustomerMasterCheck.isCreatePermanent, objCustomer.CustomerParentID,
                                               paramCustomerID, paramOutputMessage, objCustomerMasterCheck.DeviceDistributorCustomerID,
                                               Common.Library.GetSafeText(strSupplyChainIds), Common.Library.GetSafeText(objCustomerMasterCheck.CustomerNumber), objCustomer.ParentID, Latitude, Longitude, objCustomerMasterCheck.ranking, objCustomerMasterCheck.IsDeleted, dtDateCreated,
                                               objCustomerMasterCheck.YTDCurrentYear, objCustomerMasterCheck.YTDLastYear, objCustomerMasterCheck.YTDCasesCurrentYear, objCustomerMasterCheck.YTDCasesLastYear, objCustomerMasterCheck.VarianceYTD, objCustomerMasterCheck.VarianceMTD,
                                               objCustomer.StateTobaccoLicense, objCustomer.RetailerLicense, objCustomer.RetailerSalesTaxCertificate, objCustomer.TaxStatement
                                               ,objCustomer.OrderDeliveryWeekDays, dtLastCallActivityDate);

                                                //log.Error("Start::LN::965 - " + paramOutputMessage.Value.ToString());
                                                //log.Error("Start::LN::966 - Insert Complete");
                                                if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                                {
                                                    lstSuccess.Add(objCustomer.DeviceCustomerID);
                                                    sbSuccess.Append(objCustomer.DeviceCustomerID + ",");
                                                }
                                                else
                                                {
                                                    lstError.Add(objCustomer.DeviceCustomerID + " " + paramOutputMessage.Value.ToString());
                                                    sbError.Append(objCustomer.DeviceCustomerID + " " + paramOutputMessage.Value.ToString() + ",");
                                                }

                                                #region Contact updates
                                                #region Customer Contact Field updates
                                                if ((!string.IsNullOrEmpty(objCustomer.ContactName) || !string.IsNullOrEmpty(objCustomer.ContactEmail)
                                                || !string.IsNullOrEmpty(objCustomer.ContactPhone) || !string.IsNullOrEmpty(objCustomer.ContactRole)) && intAccountType == 2)
                                                {
                                                    System.Data.Entity.Core.Objects.ObjectParameter paramContactID = new ObjectParameter("ContactId", typeof(Int64));
                                                    System.Data.Entity.Core.Objects.ObjectParameter paramContactOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                                    try
                                                    {
                                                        ContactMaster objContactMasterCheck = new ContactMaster();
                                                        objContactMasterCheck = (from contCheck in dbml.ContactMasters
                                                                                 where contCheck.CustomerID == objCustomerMasterCheck.CustomerID
                                                                                 select contCheck).FirstOrDefault();

                                                        ContactMasterEntity objContactTmp = new ContactMasterEntity();
                                                        objContactTmp.ContactName = objCustomer.ContactName;
                                                        objContactTmp.ContactEmail = objCustomer.ContactEmail;
                                                        objContactTmp.ContactRole = objCustomer.ContactRole;
                                                        objContactTmp.ContactPhone = objCustomer.ContactPhone;

                                                        if (objContactMasterCheck == null)
                                                        {
                                                            objContactTmp.IsDeleted = false;
                                                            dbml.AddUpdateContactIpad(objContactTmp.DeviceContactID, objCustomer.DeviceCustomerID, objContactTmp.RankID, objContactTmp.PositionID,
                                                                (int)Common.Library.ResourceType.IOSIpad, objContactTmp.ContactName, objContactTmp.ContactRole,
                                                                objContactTmp.ContactEmail, objContactTmp.ContactPhone, "", objContactTmp.ContactCellPhone, objContactTmp.ContactNote, objContactTmp.FirstName, objContactTmp.LastName, objUserMaster.UserID, dtDateCreated, false, objContactTmp.IsDeleted, paramContactID, paramContactOutputMessage);

                                                            if (paramContactOutputMessage.Value.ToString().ToLower().Contains("success"))
                                                            {
                                                                lstContactSuccess.Add(paramContactID.Value.ToString());
                                                                sbContactSuccess.Append(paramContactID.Value.ToString() + ",");
                                                            }
                                                            else
                                                            {
                                                                lstContactError.Add(paramContactID.Value.ToString() + " " + paramContactOutputMessage.Value.ToString());
                                                                sbContactError.Append(paramContactID.Value.ToString() + " " + paramContactOutputMessage.Value.ToString() + ",");
                                                            }
                                                        }
                                                        else
                                                        {
                                                            objContactTmp.IsDeleted = false;

                                                            dbml.AddUpdateContactIpad(objContactMasterCheck.DeviceContactID, objCustomer.DeviceCustomerID, objContactTmp.RankID, objContactTmp.PositionID,
                                                                (int)Common.Library.ResourceType.IOSIpad, objContactTmp.ContactName, objContactTmp.ContactRole,
                                                                objContactTmp.ContactEmail, objContactTmp.ContactPhone, "", objContactTmp.ContactCellPhone, objContactTmp.ContactNote, objContactTmp.FirstName, objContactTmp.LastName, objUserMaster.UserID, dtDateCreated, false, objContactTmp.IsDeleted, paramContactID, paramContactOutputMessage);

                                                            if (paramContactOutputMessage.Value.ToString().ToLower().Contains("success"))
                                                            {
                                                                lstContactSuccess.Add(objContactMasterCheck.DeviceContactID);
                                                                sbContactSuccess.Append(objContactMasterCheck.DeviceContactID + ",");
                                                            }
                                                            else
                                                            {
                                                                lstContactError.Add(objContactMasterCheck.DeviceContactID + " " + paramContactOutputMessage.Value.ToString());
                                                                sbContactError.Append(objContactMasterCheck.DeviceContactID + " " + paramContactOutputMessage.Value.ToString() + ",");
                                                            }
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        if (ex.InnerException != null)
                                                        {
                                                            log.Error("InnerException LN::1035:-" + ex.InnerException.Message);
                                                        }

                                                        #region Audit Contact Logs
                                                        AuditContact objAuditContact = new AuditContact();
                                                        objAuditContact.UserID = objUserMaster.UserID;
                                                        objAuditContact.AuditDateTime = DateTime.UtcNow;
                                                        objAuditContact.ContactID = objCustomer.DeviceCustomerID;
                                                        objAuditContact.ErrorMsg = "Customer Contact error  - " + ex.Message.ToString();
                                                        AuditContactLog.AddContactLog(objAuditContact);
                                                        #endregion

                                                        lstContactError.Add(objCustomer.DeviceCustomerID + " " + ex.Message.ToString());
                                                        sbContactError.Append(objCustomer.DeviceCustomerID + " " + ex.Message.ToString() + ",");
                                                    }
                                                }
                                                #endregion
                                                #endregion

                                                #region Customer Distributor updates
                                                if (objCustomer.lstCustomerDistributors != null && objCustomer.lstCustomerDistributors.Count > 0)
                                                {
                                                    foreach (CustomerDistributorEntity objCustomerDistributor in objCustomer.lstCustomerDistributors)
                                                    {
                                                        System.Data.Entity.Core.Objects.ObjectParameter paramCustomerDistributorID = new ObjectParameter("CustomerDistributorID", typeof(Int64));
                                                        System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessageSuccess = new ObjectParameter("OutPutMessage", typeof(string));

                                                        try
                                                        {
                                                            bool isValid = true;
                                                            DateTime? dtCreateDate = null;
                                                            try
                                                            {
                                                                CultureInfo us = new CultureInfo("en-US");
                                                                dtCreateDate = DateTime.ParseExact(objCustomerDistributor.CreatedDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                isValid = false;
                                                                lstCustomerDistError.Add(objCustomerDistributor.DeviceCustomerID + " - " + objCustomerDistributor.CreatedDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate);
                                                                sbCustomerDistError.Append(objCustomerDistributor.DeviceCustomerID + " - " + objCustomerDistributor.CreatedDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate + ",");
                                                            }

                                                            if (isValid)
                                                            {
                                                                dbml.AddUpdateCustomerDistributor(objCustomerDistributor.DeviceCustomerID, objCustomerDistributor.DistributorID, false,
                                                                           objCustomerDistributor.IsDeleted, objCustomerDistributor.CreatedBy, dtCreateDate, paramCustomerDistributorID, paramOutputMessageSuccess, objCustomerDistributor.DistributorPriority);//added DistributorPriority

                                                                if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                                                {
                                                                    lstCustomerDistSuccess.Add(objCustomerDistributor.DeviceCustomerID);
                                                                    sbCustomerDistSuccess.Append(objCustomerDistributor.DeviceCustomerID + ",");
                                                                }
                                                                else
                                                                {
                                                                    lstError.Add(objCustomerDistributor.DeviceCustomerID + " " + paramOutputMessage.Value.ToString());
                                                                    sbError.Append(objCustomerDistributor.DeviceCustomerID + " " + paramOutputMessage.Value.ToString() + ",");
                                                                }
                                                            }
                                                            else
                                                            {
                                                                lstError.Add(objCustomerDistributor.DeviceCustomerID);
                                                                sbError.Append(objCustomerDistributor.DeviceCustomerID + ",");
                                                            }


                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            log.Error("InnerException LN::1106:-" + ex.Message);
                                                            if (ex.InnerException != null)
                                                            {
                                                                log.Error("InnerException LN::1106:-" + ex.InnerException.Message);
                                                            }
                                                            lstCustomerDistError.Add(objCustomerDistributor.DeviceCustomerID + " " + ex.Message);
                                                            sbCustomerDistError.Append(objCustomerDistributor.DeviceCustomerID + " " + ex.Message + ",");
                                                        }
                                                    }
                                                }
                                                #endregion
                                            }
                                            else
                                            {
                                                lstError.Add(objCustomer.DeviceCustomerID);
                                                sbError.Append(objCustomer.DeviceCustomerID + ",");
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    if (ex.InnerException != null)
                                    {
                                        log.Error("InnerException LN::1128:-" + ex.InnerException.Message);
                                    }
                                    else
                                    {
                                        log.Error("LN::1168 -" + ex?.Message);
                                    }
                                    #region Audit Customer Logs
                                    AuditCustomer objAuditCustomer = new AuditCustomer();
                                    objAuditCustomer.UserID = objUserMaster.UserID;
                                    objAuditCustomer.AuditDateTime = DateTime.UtcNow;
                                    objAuditCustomer.CustomerID = objCustomer.DeviceCustomerID;
                                    objAuditCustomer.ErrorMsg = ex.Message.ToString();
                                    AuditCustomerLog.AddCustomerLog(objAuditCustomer);

                                    #endregion

                                    lstError.Add(objCustomer.DeviceCustomerID + " " + ex.Message.ToString());
                                    sbError.Append(objCustomer.DeviceCustomerID + " " + ex.Message.ToString() + ",");
                                    //log.Info(objUserMaster.UserID + "-" + objCustomer.DeviceCustomerID + " " + ex.Message.ToString());
                                }
                            }
                            objCustomerResponse.lstSuccessCustomers = lstSuccess;
                            objCustomerResponse.lstErrorCustomers = lstError;

                            objCustomerResponse.lstSuccessContacts = lstContactSuccess;
                            objCustomerResponse.lstErrorContacts = lstContactError;

                            objCustomerResponse.lstSuccessCustomerDist = lstCustomerDistSuccess;
                            objCustomerResponse.lstErrorCustomerDist = lstCustomerDistError;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditCustomerLog(objUserMaster.UserID, lstCustomerEntities.Count, sbSuccess.ToString(), sbError.ToString());
                            #endregion

                            objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objCustomerResponse.ErrorMsg = string.Empty;

                            return objCustomerResponse;
                        }
                        else
                        {
                            objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerDataRequired;

                            AuditCustomer objAuditCustomer = new AuditCustomer();
                            objAuditCustomer.UserID = objUserMaster.UserID;
                            objAuditCustomer.AuditDateTime = DateTime.UtcNow;
                            objAuditCustomer.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerDataRequired;
                            AuditCustomerLog.AddCustomerLog(objAuditCustomer);

                            return objCustomerResponse;
                        }
                    }
                    else
                    {
                        objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCustomerResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        AuditCustomer objAuditCustomer = new AuditCustomer();
                        objAuditCustomer.UserID = objUserMaster.UserID;
                        objAuditCustomer.AuditDateTime = DateTime.UtcNow;
                        objAuditCustomer.LoginUserName = strUserName;
                        objAuditCustomer.LoginPassword = strPin;
                        objAuditCustomer.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        AuditCustomerLog.AddCustomerLog(objAuditCustomer);

                        return objCustomerResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("Username - {0},  LN::1228:-{1}", objCustomerUserMasterEntity.UserName, ex.Message));

                if (ex.InnerException != null)
                {
                    log.Error("InnerException LN::1203:-" + ex.InnerException.Message);
                }
                
                try
                {
                    #region Audit Customer Logs
                    string strUserName = Common.Library.GetSafeText(Convert.ToString(objCustomerUserMasterEntity.UserName.ToLower().Trim()));
                    string strPin = Common.Library.GetSafeText(Convert.ToString(objCustomerUserMasterEntity.PIN.ToLower().Trim()));

                    using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                    {
                        #region Audit Customer Logs

                        AuditCustomer objAuditCustomer = new AuditCustomer();
                        objAuditCustomer.AuditDateTime = DateTime.UtcNow;
                        objAuditCustomer.LoginUserName = strUserName;
                        objAuditCustomer.LoginPassword = strPin;
                        objAuditCustomer.ErrorMsg = ex.Message.ToString();
                        AuditCustomerLog.AddCustomerLog(objAuditCustomer);

                        #endregion
                    }
                    #endregion

                    #region Audit IPAD Sync Logs
                    CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPin, ex.Message.ToString());
                    #endregion
                }
                catch (Exception e)
                {
                    log.Error("Exception LN::1233:-" + e.Message);
                    if (e.InnerException != null)
                    {
                        log.Error("InnerException LN::1236:-" + e.InnerException.Message);
                    }
                }

                objCustomerResponse.lstSuccessCustomers = lstSuccess;
                objCustomerResponse.lstErrorCustomers = lstError;
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCustomerResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();

                return objCustomerResponse;
            }
        }
        #endregion

        #region "GetCustomerFromRequest"
        public CustomerMaster GetCustomerFromRequest(CustomerMasterEntity objCustomerMasterEntity, CustomerMaster objCustomer, Int32 intAccountType, string strAssignUserId)
        {
            try
            {
                objCustomer.AccountType = intAccountType;//intAccountType, 
                objCustomer.AssignUserId = strAssignUserId;

                objCustomer.DeviceCustomerID = objCustomerMasterEntity.DeviceCustomerID;
                objCustomer.DeviceDistributorCustomerID = objCustomerMasterEntity.DeviceDistributorCustomerID;

                objCustomer.StoreCount = objCustomerMasterEntity.StoreCount;
                objCustomer.ImportedFrom = (int)Common.Library.ResourceType.IOSIpad;
                objCustomer.CustomerName = objCustomerMasterEntity.CustomerName;
                objCustomer.IsExported = objCustomerMasterEntity.IsExported == null ? false : objCustomerMasterEntity.IsExported.Value;

                objCustomer.AccountResponsibility = objCustomerMasterEntity.AccountResponsibility;
                objCustomer.Fax = objCustomerMasterEntity.Fax;
                objCustomer.Phone = objCustomerMasterEntity.Phone;
                objCustomer.EmailID = objCustomerMasterEntity.EmailID;
                objCustomer.TerritoryID = objCustomerMasterEntity.TerritoryID == null ? 0 : objCustomerMasterEntity.TerritoryID.Value;
                objCustomer.Broker = objCustomerMasterEntity.Broker;

                objCustomer.SupplyChainID = objCustomerMasterEntity.SupplyChainID == null ? 0 : objCustomerMasterEntity.SupplyChainID.Value;
                objCustomer.ManagerName = objCustomerMasterEntity.ManagerName;

                objCustomer.PhysicalAddress = objCustomerMasterEntity.PhysicalAddress;
                objCustomer.PhysicalAddressCity = objCustomerMasterEntity.PhysicalAddressCityID;
                objCustomer.PhysicalAddressStateID = objCustomerMasterEntity.PhysicalAddressStateID == null ? 0 : objCustomerMasterEntity.PhysicalAddressStateID.Value;
                objCustomer.PhysicalAddressZipCode = objCustomerMasterEntity.PhysicalAddressZipCode;

                objCustomer.MailingAddress = objCustomerMasterEntity.MailingAddress;
                objCustomer.MailingAddressCity = objCustomerMasterEntity.MailingAddressCityID;
                objCustomer.MailingAddressStateID = objCustomerMasterEntity.MailingAddressStateID == null ? 0 : objCustomerMasterEntity.MailingAddressStateID.Value;
                objCustomer.MailingAddressZipCode = objCustomerMasterEntity.MailingAddressZipCode;

                objCustomer.ShippingAddress = objCustomerMasterEntity.ShippingAddress;
                objCustomer.ShippingAddressCity = objCustomerMasterEntity.ShippingAddressCityID;
                objCustomer.ShippingAddressStateID = objCustomerMasterEntity.ShippingAddressStateID == null ? 0 : objCustomerMasterEntity.ShippingAddressStateID.Value;
                objCustomer.ShippingAddressZipCode = objCustomerMasterEntity.ShippingAddressZipCode;
                objCustomer.CustomerNumber = objCustomerMasterEntity.CustomerNumber;
                objCustomer.ranking = objCustomerMasterEntity.ranking;
                //objCustomer. = objCustomerMasterEntity.ranking;
                objCustomer.isCreatePermanent = objCustomerMasterEntity.IsCreatePermanent == null ? objCustomer.isCreatePermanent : objCustomerMasterEntity.IsCreatePermanent.Value;

                objCustomer.Buyer = string.IsNullOrEmpty(objCustomerMasterEntity.Buyer) ? objCustomer.Buyer : objCustomerMasterEntity.Buyer;
                bool _deleted = false;
                if (objCustomerMasterEntity.deleted != null)
                {
                    bool.TryParse(objCustomerMasterEntity.deleted.ToString(), out _deleted);
                }
                objCustomer.IsDeleted = _deleted;


                objCustomer.YTDCurrentYear = objCustomerMasterEntity.YTDCurrentYear;
                objCustomer.YTDLastYear = objCustomerMasterEntity.YTDLastYear;
                objCustomer.YTDCasesCurrentYear = objCustomerMasterEntity.YTDCasesCurrentYear;
                objCustomer.YTDCasesLastYear = objCustomerMasterEntity.YTDCasesLastYear;
                objCustomer.VarianceYTD = objCustomerMasterEntity.VarianceYTD;
                objCustomer.VarianceMTD = objCustomerMasterEntity.VarianceMTD;
                return objCustomer;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return null;
            }
        }
        #endregion

        #region "Save File"

        public bool SaveFile(string strFileStream, int intFileType, string strFileName)
        {

            try
            {
                byte[] bytes = System.Convert.FromBase64String(strFileStream);
                string strPath = HttpContext.Current.Server.MapPath("~/Content/");

                string strNewFileGUID = System.Guid.NewGuid().ToString().Replace("-", "");
                string strOriginalFileName = string.Empty;
                string strExtension = string.Empty;

                if (!string.IsNullOrEmpty(strFileStream))
                {
                    strOriginalFileName = strFileStream.Trim();
                    strExtension = strOriginalFileName.Substring(strOriginalFileName.IndexOf('.'));
                    strNewFileGUID = strNewFileGUID + strExtension;
                }

                if (intFileType == (int)Library.FileType.Product)
                {
                    using (FileStream fs = new FileStream(strPath + "Product/" + strFileName, FileMode.OpenOrCreate))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                        fs.Close();
                    }
                }
                else if (intFileType == (int)Library.FileType.Customer)
                {

                    using (FileStream fs = new FileStream(strPath + "Customer/" + strFileName, FileMode.OpenOrCreate))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                        fs.Close();
                    }


                }
                else if (intFileType == (int)Library.FileType.SalesDocument)
                {
                    using (FileStream fs = new FileStream(strPath + "SalesDocument/" + strFileName, FileMode.OpenOrCreate))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                        fs.Close();
                    }

                }


                return true;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return false;
            }
        }
        #endregion

        #region "Get Customer Login"
        public List<CustomerDocumentEntity> GetCustomerDocLogin(UserMaster objUserMaster, DateTime DtStart, DateTime dtCurrentUTC)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<CustomerDocumentEntity> CustomerDocs = (from custdoc in dbml.GetCustomerDocsLogin(objUserMaster.UserID, 0, false, DtStart, dtCurrentUTC, null, null, null,null)
                                                             select new CustomerDocumentEntity
                                                             {
                                                                 CustomerID = custdoc.CustomerID,
                                                                 CustomerDocumentName = custdoc.CustomerDocumentPath,
                                                                 ResponseCreateDateTime = custdoc.CreateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                                 ResponseUpdateDateTime = custdoc.UpdateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                                 //CustomerDocumentIDConcate = custdoc.CustomerDocumentID,
                                                                 CustomerDocumentID = custdoc.CustomerDocumentID,
                                                                 OriginalFileName = custdoc.OriginalFileName,
                                                                 DocumentType = custdoc.DocumentType,
                                                                 DeviceDocumentID = custdoc.DeviceDocumentID
                                                                 // IsDelete = custdoc.IsDelete

                                                             }).ToList();
                return CustomerDocs;
            }
        }
        #endregion

        #region "Get Customer Products"
        public List<CustomerProductEntity> GetCustomerProductsLogin(UserMaster objUserMaster, DateTime DtStart, DateTime dtCurrentUTC)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<CustomerProductEntity> lstCustomerproducts = (from customerproduct in dbml.GetCustomerProductData(objUserMaster.UserID, objUserMaster.RoleID, false, DtStart, dtCurrentUTC, null, null, null)
                                                                   select new CustomerProductEntity
                                                                   {
                                                                       CustomerProductID = customerproduct.CustomerProductID,
                                                                       CustomerID = customerproduct.CustomerID,
                                                                       ProductID = customerproduct.ProductID,
                                                                       LastDistributionRecordDateTime = customerproduct.LastDistributionRecordDate,
                                                                       UpdateDateTime = customerproduct.UpdateDate
                                                                   }).ToList();
                lstCustomerproducts = (from customerproduct in lstCustomerproducts
                                       select new CustomerProductEntity
                                       {
                                           CustomerProductID = customerproduct.CustomerProductID,
                                           CustomerID = customerproduct.CustomerID,
                                           ProductID = customerproduct.ProductID,
                                           LastDistributionRecordDate = customerproduct.LastDistributionRecordDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                           UpdateDate = customerproduct.UpdateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                                       }).ToList();

                return lstCustomerproducts;
            }
        }
        #endregion

        #region "Get Customer Products"
        public List<SupplyChainEntity> GetSupplyChainLogin(UserMaster objUserMaster, DateTime DtStart, DateTime dtCurrentUTC)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<SupplyChainEntity> lstSupplyChain = (from supplychain in dbml.GetSupplyChainData(objUserMaster.UserID, objUserMaster.RoleID, false, DtStart, dtCurrentUTC, null, null, null)
                                                          select new SupplyChainEntity
                                                          {
                                                              SupplyChainID = supplychain.SupplyChainID,
                                                              CustomerID = supplychain.CustomerID,
                                                              CustomerParentID = supplychain.CustomerParentID,
                                                              CreateDateTime = supplychain.CreateDate,
                                                              UpdateDateTime = supplychain.UpdateDate,
                                                              CustomerName = supplychain.CustomerName,
                                                              DistributorID = supplychain.CustomerDistConcate
                                                          }).ToList();

                lstSupplyChain = (from supplychain in lstSupplyChain
                                  select new SupplyChainEntity
                                  {
                                      SupplyChainID = supplychain.SupplyChainID,
                                      CustomerID = supplychain.CustomerID,
                                      CustomerParentID = supplychain.CustomerParentID,
                                      CreateDateTime = supplychain.CreateDateTime,
                                      UpdateDateTime = supplychain.UpdateDateTime,
                                      CustomerName = supplychain.CustomerName,
                                      DistributorID = supplychain.DistributorID
                                  }).ToList();
                return lstSupplyChain;
            }
        }
        #endregion

        #region NearBy Customer
        public NearByCustomerResponse NearByCustomer(float latitude, float longitude, int distance, long UserId)
        {
            NearByCustomerResponse objCustomerResponse = new NearByCustomerResponse();
            try
            {
                try
                {
                    if (distance == 0)
                    {
                        throw new Exception("Invalid distance. 0 value not allowed");
                    }
                }
                catch (Exception ex)
                {

                    objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    objCustomerResponse.lstCustomers = null;
                    objCustomerResponse.ErrorMsg = ex.Message;
                }

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    List<NearByCustomer> lstNearByCustomer = new List<MetaData.NearByCustomer>();
                    ObjectResult<NearbyCustomer_Result> lstNearbyCustomerResult = dbml.NearbyCustomer(latitude, longitude, distance, UserId);
                    foreach (var NearbyCustomer_Result in lstNearbyCustomerResult)
                    {
                        NearByCustomer nearbycustomer = new NearByCustomer();
                        nearbycustomer.CustomerID = NearbyCustomer_Result.CustomerID.ToString();
                        nearbycustomer.Address = NearbyCustomer_Result.PhysicalAddress;
                        nearbycustomer.City = NearbyCustomer_Result.PhysicalAddressCity;
                        nearbycustomer.State = NearbyCustomer_Result.PhysicalAddressStateID;
                        nearbycustomer.CustomerName = NearbyCustomer_Result.CustomerName;
                        nearbycustomer.zipcode = NearbyCustomer_Result.PhysicalAddressZipCode;
                        nearbycustomer.Latitude = NearbyCustomer_Result.Latitude.HasValue ? NearbyCustomer_Result.Latitude.ToString() : String.Empty;
                        nearbycustomer.Longitude = NearbyCustomer_Result.Longitude.HasValue ? NearbyCustomer_Result.Longitude.ToString() : String.Empty;
                        lstNearByCustomer.Add(nearbycustomer);
                    }
                    if (lstNearByCustomer != null && lstNearByCustomer.Count() > 0)
                    {
                        objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objCustomerResponse.lstCustomers = lstNearByCustomer;
                    }
                    else
                    {
                        objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCustomerResponse.lstCustomers = lstNearByCustomer;
                        objCustomerResponse.ErrorMsg = "No customer available within your " + distance + " miles distance";
                    }
                    return objCustomerResponse;
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objCustomerResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCustomerResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();

            }
            return objCustomerResponse;
        }
        #endregion


        #region "Add Customer Product Validation"
        public CustomerProductResponse AddCustomerProductValidation(CustomerProductRequest objCustomerProductRequest)
        {
            CustomerProductResponse objCustomerProductResponse = new CustomerProductResponse();

            #region "Request Validation"
            if (string.IsNullOrEmpty(objCustomerProductRequest.UserName))
            {
                objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

            }

            if (string.IsNullOrEmpty(objCustomerProductRequest.PIN))
            {
                objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            }

            return objCustomerProductResponse;
            #endregion
        }

        #endregion

        #region "Delete Customer Products Services"
        public CustomerProductResponse DeleteCustomerProduct(CustomerProductRequest objCustomerProductRequest)
        {
            CustomerProductResponse objCustomerProductResponse = new CustomerProductResponse();
            objCustomerProductResponse = AddCustomerProductValidation(objCustomerProductRequest);

            if (!string.IsNullOrEmpty(objCustomerProductResponse.ErrorMsg))
                return objCustomerProductResponse;


            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            if (!string.IsNullOrEmpty(objCustomerProductResponse.ErrorMsg))
                return objCustomerProductResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCustomerProductRequest.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCustomerProductRequest.PIN.ToLower().Trim()));
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objCustomerProductResponse;
                        }

                        List<CustomerProductUpdateEntity> lstCustomerProduct = new List<CustomerProductUpdateEntity>();
                        lstCustomerProduct = objCustomerProductRequest.lstCustomerProduct;

                        foreach (CustomerProductUpdateEntity objCustomerProductUpdateEntity in lstCustomerProduct)
                        {
                            CustomerMaster objCustomerMasterDB = dbml.CustomerMasters.Where(p => p.DeviceCustomerID == objCustomerProductUpdateEntity.DeviceCustomerID).FirstOrDefault();
                            if (objCustomerMasterDB != null)
                            {
                                if (objCustomerMasterDB.CustomerID > 0 && objCustomerMasterDB.AccountType == 2)
                                {
                                    CustomerProduct objCustomerProductDB = dbml.CustomerProducts.Where(p => p.CustomerID == objCustomerMasterDB.CustomerID
                                                && p.ProductID == objCustomerProductUpdateEntity.ProductID).FirstOrDefault();

                                    if (objCustomerProductDB != null)
                                    {
                                        objCustomerProductDB.IsDeleted = true;
                                        DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                                        objCustomerProductDB.UpdateDate = dtCurrentUTC;
                                        dbml.SaveChanges();

                                        lstSuccess.Add(objCustomerProductUpdateEntity.DeviceCustomerProductID.ToString());
                                        sbSuccess.Append(objCustomerProductUpdateEntity.DeviceCustomerProductID.ToString() + ",");
                                    }
                                    else
                                    {
                                        sbError.Append(objCustomerProductUpdateEntity.DeviceCustomerProductID + " Not Found related Customer Product,");
                                        lstError.Add(objCustomerProductUpdateEntity.DeviceCustomerProductID + " Not Found relaterd Customer Product");
                                        log.Info(objUserMaster.UserID + "-" + objCustomerProductUpdateEntity.DeviceCustomerProductID + "- Not Found relaterd Customer Product");
                                    }
                                }
                                else
                                {
                                    sbError.Append(objCustomerProductUpdateEntity.DeviceCustomerProductID + " Not Found related Customer Product,");
                                    lstError.Add(objCustomerProductUpdateEntity.DeviceCustomerProductID + " Not Found relaterd Customer Product");
                                    log.Info(objUserMaster.UserID + "-" + objCustomerProductUpdateEntity.DeviceCustomerProductID + "- Not Found relaterd Customer Product");
                                }
                            }
                            else
                            {
                                sbError.Append(objCustomerProductUpdateEntity.DeviceCustomerProductID + " Not Found related Customer Product,");
                                lstError.Add(objCustomerProductUpdateEntity.DeviceCustomerProductID + " Not Found relaterd Customer Product");
                                log.Info(objUserMaster.UserID + "-" + objCustomerProductUpdateEntity.DeviceCustomerProductID + "- Not Found relaterd Customer Product");
                            }
                        }
                        objCustomerProductResponse.lstSuccess = lstSuccess;
                        objCustomerProductResponse.lstError = lstError;
                        objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objCustomerProductResponse.ErrorMsg = string.Empty;

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncCustomerProductLog(objUserMaster.UserID, lstCustomerProduct.Count, sbSuccess.ToString(), sbError.ToString());
                        #endregion

                        return objCustomerProductResponse;
                    }
                    else
                    {
                        objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncCustomerProductLog(objUserMaster.UserID, 0, sbSuccess.ToString(), sbError.ToString());
                        #endregion

                        return objCustomerProductResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", ex.Message.ToString());
                #endregion

                objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCustomerProductResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objCustomerProductResponse;
            }
        }
        #endregion

        #region MyRegion
        public List<long> GetAllCustomers()
        {
            List<long> lstIds = new List<long>();

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                lstIds = dbml.CustomerMasters.Select(p => p.CustomerID).ToList();
            }

            return lstIds;
        }
        #endregion

        #region Get CustomerById
        public CustomerMaster GetCustomerById(long CustomerID)
        {
            CustomerMaster _CustomerMaster = new CustomerMaster();

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                _CustomerMaster = dbml.CustomerMasters.Where(p => p.CustomerID == CustomerID && p.IsUpdated == false).Select(p => p).FirstOrDefault();
            }

            return _CustomerMaster;
        }
        #endregion

        #region Get StateById
        public StateMaster GetStateById(int ID)
        {
            StateMaster _StateMaster = new StateMaster();

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                _StateMaster = dbml.StateMasters.Where(p => p.StateID == ID).Select(p => p).FirstOrDefault();
            }

            return _StateMaster;
        }
        #endregion

        #region Update Lat/Long by CustomerId
        public bool UpdateLatLongById(CustomerMaster _CustomerMaster)
        {
            bool _Result = false;

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                CustomerMaster objCustomerMaster = dbml.CustomerMasters.Where(p => p.CustomerID == _CustomerMaster.CustomerID).Select(p => p).FirstOrDefault();

                if (objCustomerMaster != null)
                {
                    objCustomerMaster.Latitude = _CustomerMaster.Latitude;
                    objCustomerMaster.Longitude = _CustomerMaster.Longitude;
                    objCustomerMaster.IsUpdated = true;

                    dbml.SaveChanges();

                    _Result = true;
                }
            }

            return _Result;
        }
        #endregion

    }
}


