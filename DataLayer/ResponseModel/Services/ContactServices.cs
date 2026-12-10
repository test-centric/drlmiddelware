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
    public class ContactServices
    {
        #region Contructor
        public ContactServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(ContactServices));
        #endregion

        #region "Validate Add Contact"
        public ContactResponse ValidateAddContact(ContactUserMasterEntity objContactUserMasterEntity)
        {
            ContactResponse objContactResponse = new ContactResponse();
            #region "Request Validation"
            if (string.IsNullOrEmpty(objContactUserMasterEntity.UserName))
            {
                objContactResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objContactResponse;
            }

            if (string.IsNullOrEmpty(objContactUserMasterEntity.PIN))
            {
                objContactResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objContactResponse;
            }

            if (objContactUserMasterEntity.lstContacts.Count == 0)
            {
                objContactResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ContactInfoRequired;
                objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objContactResponse;
            }

            //List<ContactMasterEntity> lstContactEntities = new List<ContactMasterEntity>();
            //lstContactEntities = objContactUserMasterEntity.lstContacts;

            //foreach (ContactMasterEntity obj in lstContactEntities)
            //{
            //    if (string.IsNullOrEmpty(obj.ContactName))
            //    {
            //        objContactResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CustomerNameIsRequired;
            //        objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            //        return objContactResponse;
            //    }
            //}
            #endregion
            return objContactResponse;
        }
        #endregion

        #region "Add Contact"
        public ContactResponse AddEditContact(ContactUserMasterEntity objContactUserMasterEntity)
        {
            ContactResponse objContactResponse = new ContactResponse();

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            objContactResponse = ValidateAddContact(objContactUserMasterEntity);

            if (!string.IsNullOrEmpty(objContactResponse.ErrorMsg))
                return objContactResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objContactUserMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objContactUserMasterEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objContactResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objContactResponse;
                        }

                        List<ContactMasterEntity> lstContactEntities = new List<ContactMasterEntity>();
                        lstContactEntities = objContactUserMasterEntity.lstContacts;
                        if (lstContactEntities != null)
                        {
                            foreach (ContactMasterEntity objContact in lstContactEntities)
                            {
                                System.Data.Entity.Core.Objects.ObjectParameter paramContactID = new ObjectParameter("ContactId", typeof(Int64));
                                System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                try
                                {
                                    ContactMaster objContactMasterCheck = new ContactMaster();
                                    objContactMasterCheck = (from contCheck in dbml.ContactMasters
                                                             where contCheck.DeviceContactID == objContact.DeviceContactID
                                                             select contCheck).FirstOrDefault();

                                    DateTime? dtDateCreated = null;
                                    bool IsValid = true;

                                    try
                                    {
                                        CultureInfo us = new CultureInfo("en-US");
                                        dtDateCreated = DateTime.ParseExact(objContact.CreateDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                    }
                                    catch (Exception ex)
                                    {
                                        IsValid = false;
                                        log.Error("LN::138 -" + ex?.Message);

                                        #region Audit Contact Logs
                                        AuditContact objAuditContact = new AuditContact();
                                        objAuditContact.UserID = objUserMaster.UserID;
                                        objAuditContact.AuditDateTime = DateTime.UtcNow;
                                        objAuditContact.ContactID = objContact.DeviceContactID;
                                        objAuditContact.ErrorMsg = ex.Message.ToString();
                                        AuditContactLog.AddContactLog(objAuditContact);
                                        #endregion

                                        lstError.Add(objContact.DeviceContactID + " - " + objContact.CreateDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate);
                                        sbError.Append(objContact.DeviceContactID + " - " + objContact.CreateDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate + ",");
                                    }

                                    if (objContactMasterCheck == null && IsValid)
                                    {
                                        dbml.AddUpdateContactIpad(objContact.DeviceContactID, objContact.DeviceCustomerID, objContact.RankID, objContact.PositionID,
                                            (int)Common.Library.ResourceType.IOSIpad, objContact.ContactName, objContact.ContactRole,
                                            objContact.ContactEmail, objContact.ContactPhone, objContact.ContactFax, objContact.ContactCellPhone, objContact.ContactNote, objContact.FirstName, objContact.LastName, objUserMaster.UserID, dtDateCreated, false, objContact.IsDeleted, paramContactID, paramOutputMessage);


                                        if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                        {
                                            lstSuccess.Add(objContact.DeviceContactID);
                                            sbSuccess.Append(objContact.DeviceContactID + ",");
                                        }
                                        else
                                        {
                                            lstError.Add(objContact.DeviceContactID + " " + paramOutputMessage.Value.ToString());
                                            sbError.Append(objContact.DeviceContactID + " " + paramOutputMessage.Value.ToString() + ",");
                                        }
                                    }
                                    else if (IsValid)
                                    {
                                   
                                        dbml.AddUpdateContactIpad(objContact.DeviceContactID, objContact.DeviceCustomerID, objContact.RankID, objContact.PositionID,
                                            (int)Common.Library.ResourceType.IOSIpad, objContact.ContactName, objContact.ContactRole,
                                            objContact.ContactEmail, objContact.ContactPhone, objContact.ContactFax, objContact.ContactCellPhone, objContact.ContactNote, objContact.FirstName, objContact.LastName, objUserMaster.UserID, dtDateCreated, false, objContact.IsDeleted, paramContactID, paramOutputMessage);

                                        if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                        {
                                            lstSuccess.Add(objContact.DeviceContactID);
                                            sbSuccess.Append(objContact.DeviceContactID + ",");
                                        }
                                        else
                                        {
                                            lstError.Add(objContact.DeviceContactID + " " + paramOutputMessage.Value.ToString());
                                            sbError.Append(objContact.DeviceContactID + " " + paramOutputMessage.Value.ToString() + ",");
                                        }
                                    }
                                    else
                                    {
                                        lstError.Add(objContact.DeviceContactID);
                                        sbError.Append(objContact.DeviceContactID + ",");
                                    }
                                    //else here
                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                    #region Audit Contact Logs
                                    AuditContact objAuditContact = new AuditContact();
                                    objAuditContact.UserID = objUserMaster.UserID;
                                    objAuditContact.AuditDateTime = DateTime.UtcNow;
                                    objAuditContact.ContactID = objContact.DeviceContactID;
                                    objAuditContact.ErrorMsg = ex.Message.ToString();
                                    AuditContactLog.AddContactLog(objAuditContact);
                                    #endregion

                                    lstError.Add(objContact.DeviceCustomerID + " " + ex.Message.ToString());
                                    sbError.Append(objContact.DeviceCustomerID + " " + ex.Message.ToString() + ",");
                                    //log.Info(objUserMaster.UserID + "-" + objCustomer.DeviceCustomerID + " " + ex.Message.ToString());
                                }
                            }
                            objContactResponse.lstSuccessCustomers = lstSuccess;
                            objContactResponse.lstErrorCustomers = lstError;


                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditContactLog(objUserMaster.UserID, lstContactEntities.Count, sbSuccess.ToString(), sbError.ToString());
                            #endregion


                            objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objContactResponse.ErrorMsg = string.Empty;

                            return objContactResponse;
                        }
                        else
                        {
                            objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objContactResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ContactInfoRequired;

                            AuditContact objAuditContact = new AuditContact();
                            objAuditContact.UserID = objUserMaster.UserID;
                            objAuditContact.AuditDateTime = DateTime.UtcNow;
                            objAuditContact.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ContactInfoRequired;
                            AuditContactLog.AddContactLog(objAuditContact);

                            return objContactResponse;
                        }
                    }
                    else
                    {
                        objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objContactResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        AuditContact objAuditContact = new AuditContact();
                        objAuditContact.UserID = objUserMaster.UserID;
                        objAuditContact.AuditDateTime = DateTime.UtcNow;
                        objAuditContact.LoginUserName = strUserName;
                        objAuditContact.LoginPassword = strPin;
                        objAuditContact.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        AuditContactLog.AddContactLog(objAuditContact);

                        return objContactResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LN::261 -" + ex?.Message);

                try
                {
                    #region Audit Customer Logs
                    string strUserName = Common.Library.GetSafeText(Convert.ToString(objContactUserMasterEntity.UserName.ToLower().Trim()));
                    string strPin = Common.Library.GetSafeText(Convert.ToString(objContactUserMasterEntity.PIN.ToLower().Trim()));

                    using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                    {
                        #region Audit Customer Logs
                        AuditContact objAuditContact = new AuditContact();
                        objAuditContact.AuditDateTime = DateTime.UtcNow;
                        objAuditContact.LoginUserName = strUserName;
                        objAuditContact.LoginPassword = strPin;
                        objAuditContact.ErrorMsg = ex.Message.ToString();
                        AuditContactLog.AddContactLog(objAuditContact);
                        #endregion
                    }
                    #endregion

                    #region Audit IPAD Sync Logs
                    CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPin, ex.Message.ToString());
                    #endregion
                }
                catch (Exception e)
                {
                }

                objContactResponse.lstSuccessCustomers = lstSuccess;
                objContactResponse.lstErrorCustomers = lstError;
                objContactResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objContactResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();

                return objContactResponse;
            }
        }
        #endregion
    }
}
