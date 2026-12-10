using System;
using System.Collections.Generic;
using System.Linq;
using DataLayer.ResponseModel;
using DataLayer.Model;
using DataLayer.MetaData;
using System.Globalization;
using log4net;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Net;
using Common;
using System.Data.SqlClient;
using Common.Extension;
using DataLayer.ResponseModel.Services;
using System.Configuration;
using System.ComponentModel;
using System.Data;
using System.IO.Compression;
using System.Collections.Specialized;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Web.Script.Serialization;
using System.Data.SQLite;
using System.Security.Policy;
using System.Diagnostics;
using System.Web.UI.WebControls;
using System.Data.Entity.SqlServer;
using System.Web.Security;
using System.Data.Entity;
using System.Threading.Tasks;

namespace DataLayer.Services
{
    public class LoginService
    {
        #region Contructor
        public LoginService()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(LoginService));
        #endregion

        #region "Get DB File"
        public LoginResponse GetDBFile(UserMasterEntity objUserMasterEntity)
        {
            LoginResponse objLoginResponse = new LoginResponse();
            try
            {
                #region "Request Validation"
                //if (string.IsNullOrEmpty(objUserMasterEntity.VersionNumber))
                //{
                //    objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //    return objLoginResponse;
                //}
                //else
                //{
                //    if (objUserMasterEntity.VersionNumber.ToString().Trim() != "4" && objUserMasterEntity.VersionNumber.ToString().Trim() != ConfigurationManager.AppSettings["VersionNumber"].ToString())  //if (objUserMasterEntity.VersionNumber.ToLower().Trim() != ConfigurationManager.AppSettings["VersionNumber"])
                //    {
                //        objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //        return objLoginResponse;
                //    }
                //}

                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                objUserMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null && objUserMaster.IsInActive)
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                        return objLoginResponse;
                    }

                    if (objUserMaster != null && objUserMaster.UFileNameLastSyncDate.HasValue)
                    {
                        if (objUserMaster.RoleID == 0 || objUserMaster.RoleID == 1 || objUserMaster.RoleID == 4)
                        {
                            #region Background Task for Customer Documents ZIP Files
                            BackgroundWorker bw1 = new BackgroundWorker();
                            bw1.DoWork += DoCustomerDocumentZIPFile_DoWork;
                            bw1.RunWorkerAsync(objUserMaster);
                            #endregion
                        }

                        string UserFileName = Common.Library.GetConfigValue("httppath") + "UserFiles/" + objUserMaster.UserFileName;

                        double VersionNumber = 0;
                        double.TryParse(objUserMasterEntity.VersionNumber.Replace(".", ""), out VersionNumber);
                        if (VersionNumber >= Convert.ToDouble(ConfigurationManager.AppSettings["VersionNumber"].ToString().Replace(".", "")))
                        {
                            objLoginResponse.DBFileName = UserFileName;
                        }
                        else
                        {
                            UserFileName = UserFileName.Replace(".zip", ".sqlite");
                            objLoginResponse.DBFileName = UserFileName;
                        }

                        objLoginResponse.UserID = objUserMaster.UserID;
                        objLoginResponse.RoleID = objUserMaster.RoleID;
                        objLoginResponse.lastSyncUTCDate = objUserMaster.UFileNameLastSyncDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat);

                        objLoginResponse.objConfigurationM = new ConfigurationMasterEntity();
                        objLoginResponse.objConfigurationM.FTPPath = dbml.Configurations.Where(p => p.KEYName == "ftppath").FirstOrDefault().KEYValue.ToString();
                        objLoginResponse.objConfigurationM.FTPUserName = dbml.Configurations.Where(p => p.KEYName == "ftpusername").FirstOrDefault().KEYValue.ToString();
                        objLoginResponse.objConfigurationM.FTPPassword = dbml.Configurations.Where(p => p.KEYName == "ftppassword").FirstOrDefault().KEYValue.ToString();
                        objLoginResponse.objConfigurationM.SRCZIPFilePath = dbml.Configurations.Where(p => p.KEYName == "SRCZIPFilePath").FirstOrDefault().KEYValue.ToString();
                        objLoginResponse.objConfigurationM.SRCZIPFileDate = dbml.Configurations.Where(p => p.KEYName == "SRCZIPFileDate").FirstOrDefault().KEYValue.ToString();

                        #region Configuration Masters
                        objLoginResponse.lstConfigurationM = new List<ConfigurationEntity>();
                        var lstConfigurations = dbml.Configurations.ToList();
                        foreach (var item in lstConfigurations)
                        {
                            ConfigurationEntity objConfigurationEntity = new ConfigurationEntity();
                            objConfigurationEntity.ConfigID = item.ConfigID;
                            objConfigurationEntity.KEYName = item.KEYName;
                            if (objConfigurationEntity.ConfigID != 1)
                                objConfigurationEntity.KEYValue = item.KEYValue;
                            else
                                objConfigurationEntity.KEYValue = objLoginResponse.lastSyncUTCDate;

                            objLoginResponse.lstConfigurationM.Add(objConfigurationEntity);
                        }
                        #endregion

                        objLoginResponse.ErrorMsg = string.Empty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs
                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.LoginUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.DBFileName = objUserMaster.UserFileName;
                        objAuditLogin.lastSyncUTCDate = objUserMaster.UFileNameLastSyncDate;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();
                        #endregion

                        #region Audit IPAD Sync Logs
                        IPADSyncData objIPADSyncData = new IPADSyncData();
                        objIPADSyncData.UserId = objUserMaster.UserID;
                        objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                        objIPADSyncData.DBFileName = objUserMaster.UserFileName;
                        objIPADSyncData.lastSyncUTCDate = objUserMaster.UFileNameLastSyncDate;

                        CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                        #endregion
                    }
                    else if (objUserMaster != null && objUserMaster.UFileNameLastSyncDate == null)
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.SQLiteFileNotPresent;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs
                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.LoginUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.SQLiteFileNotPresent;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();
                        #endregion

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncAuditExceptionLog(objUserMaster.UserID, "", "", App_GlobalResources.ResMessagesEnglish.SQLiteFileNotPresent);
                        #endregion
                    }
                    else
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                        #region Audit Login Logs
                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = 0;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.LoginUserName = strUserName;
                        objAuditLogin.LoginPassword = strPassword;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();
                        #endregion

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect);
                        #endregion
                    }
                }
                return objLoginResponse;
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.LoginPassword = strPassword;
                    objAuditLogin.ErrorMsg = ex.Message.ToString();

                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, ex.Message.ToString());
                #endregion

                objLoginResponse.lstcat = null;
                objLoginResponse.lstBrand = null;
                objLoginResponse.lstStyle = null;
                objLoginResponse.lstProduct = null;
                objLoginResponse.lstProductDocument = null;
                objLoginResponse.lstProductCategory = null;
                objLoginResponse.lstRole = null;
                objLoginResponse.lstResourceType = null;
                objLoginResponse.lstState = null;
                objLoginResponse.lstCity = null;
                objLoginResponse.lstZone = null;
                objLoginResponse.lstRegion = null;
                objLoginResponse.lstTerritoty = null;
                objLoginResponse.lstuser = null;
                objLoginResponse.lstCustomer = null;
                objLoginResponse.lstCustomerDocs = null;
                objLoginResponse.lstSupplyChain = null;
                objLoginResponse.lstOrders = null;
                objLoginResponse.lstOrdersDetails = null;
                objLoginResponse.lstAccountClassificationTypeMaster = null;
                objLoginResponse.lstDistributer = null;
                objLoginResponse.lstRouteStation = null;
                objLoginResponse.lstSchedules = null;
                objLoginResponse.lstCustomerproducts = null;
                objLoginResponse.lstCallActivity = null;
                objLoginResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                if (!string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
                    objLoginResponse.lastSyncUTCDate = null;
            }
            return objLoginResponse;
        }
        #endregion

        #region "Get DB File"
        public GetDBFilePathResponse GetDBFilePath(UserMasterEntity objUserMasterEntity)
        {
            GetDBFilePathResponse objResponse = new GetDBFilePathResponse();
            try
            {
                #region "Request Validation"

                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objResponse;
                }
                objUserMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null && objUserMaster.IsInActive)
                    {
                        objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                        objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                        return objResponse;
                    }

                    if (objUserMaster != null && objUserMaster.UFileNameLastSyncDate.HasValue)
                    {
                        if (objUserMaster.RoleID == 1 || objUserMaster.RoleID == 4)
                        {
                            #region Background Task for Customer Documents ZIP Files
                            BackgroundWorker bw1 = new BackgroundWorker();
                            bw1.DoWork += DoCustomerDocumentZIPFile_DoWork;
                            bw1.RunWorkerAsync(objUserMaster);
                            #endregion
                        }

                        string UserFileName = Common.Library.GetConfigValue("httppath") + "UserFiles/" + objUserMaster.UserFileName;
                        double VersionNumber = 0;
                        double.TryParse(objUserMasterEntity.VersionNumber.Replace(".", ""), out VersionNumber);
                        if (VersionNumber >= Convert.ToDouble(ConfigurationManager.AppSettings["VersionNumber"].ToString().Replace(".", "")))
                        {
                            objResponse.DBFileName = UserFileName;
                        }
                        else
                        {
                            UserFileName = UserFileName.Replace(".zip", ".sqlite");
                            objResponse.DBFileName = UserFileName;
                        }

                        objResponse.ErrorMsg = string.Empty;
                        objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                    }
                    else if (objUserMaster != null && objUserMaster.UFileNameLastSyncDate == null)
                    {
                        objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.SQLiteFileNotPresent;
                        objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                    }
                    else
                    {
                        objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                    }
                }
                return objResponse;
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.LoginPassword = strPassword;
                    objAuditLogin.ErrorMsg = ex.Message.ToString();

                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, ex.Message.ToString());
                #endregion

                objResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
            }
            return objResponse;
        }
        #endregion

        #region "Get Customer Doc ZIP File"
        public LoginResponse GetCustomerDocZIPFile(UserMasterEntity objUserMasterEntity)
        {
            LoginResponse objLoginResponse = new LoginResponse();
            try
            {
                #region "Request Validation"
                //if (string.IsNullOrEmpty(objUserMasterEntity.VersionNumber))
                //{
                //    objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //    return objLoginResponse;
                //}
                //else
                //{
                //    if (objUserMasterEntity.VersionNumber.ToString().Trim() != "4" && objUserMasterEntity.VersionNumber.ToString().Trim() != ConfigurationManager.AppSettings["VersionNumber"].ToString())  //if (objUserMasterEntity.VersionNumber.ToLower().Trim() != ConfigurationManager.AppSettings["VersionNumber"])
                //    {
                //        objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //        return objLoginResponse;
                //    }
                //}

                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                objUserMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();
                    string documentZIPFilePath = "";
                    if (objUserMaster != null && objUserMaster.UFileNameLastSyncDate.HasValue)
                    {
                        if (objUserMaster.RoleID == 1 || objUserMaster.RoleID == 4)
                        {
                            documentZIPFilePath = CreateCustomerDocumentZIPFile(objUserMaster);
                        }
                    }
                    if (objUserMaster != null && objUserMaster.IsInActive)
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                        return objLoginResponse;
                    }

                    if (objUserMaster != null && documentZIPFilePath == "-1")
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.DocZIPFileEmpty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.DocZIPFileEmpty;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        CommonAuditLog.AddIPADSyncAuditExceptionLog(objUserMaster.UserID, "", "",
                            App_GlobalResources.ResMessagesEnglish.DocZIPFileEmpty);

                        #endregion
                    }
                    else if (objUserMaster != null && !string.IsNullOrEmpty(documentZIPFilePath))
                    {
                        objLoginResponse.CustDocFileName = Common.Library.GetConfigValue("httppath") + "CustomerZip/" +
                                                           documentZIPFilePath;

                        objLoginResponse.ErrorMsg = string.Empty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.DBFileName = documentZIPFilePath;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        IPADSyncData objIPADSyncData = new IPADSyncData();
                        objIPADSyncData.UserId = objUserMaster.UserID;
                        objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                        objIPADSyncData.DBFileName = objUserMaster.DocumentZIPFilePath;

                        CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);

                        #endregion
                    }
                    else if (objUserMaster != null && string.IsNullOrEmpty(documentZIPFilePath))
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.DocZIPFileNotPresent;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.DocZIPFileNotPresent;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        CommonAuditLog.AddIPADSyncAuditExceptionLog(objUserMaster.UserID, "", "",
                            App_GlobalResources.ResMessagesEnglish.DocZIPFileNotPresent);

                        #endregion
                    }
                    else
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = 0;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.LoginUserName = strUserName;
                        objAuditLogin.LoginPassword = strPassword;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword,
                            App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect);

                        #endregion
                    }
                }
                return objLoginResponse;
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.LoginPassword = strPassword;
                    objAuditLogin.ErrorMsg = ex.Message.ToString();

                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, ex.Message.ToString());
                #endregion

                objLoginResponse.lstcat = null;
                objLoginResponse.lstBrand = null;
                objLoginResponse.lstStyle = null;
                objLoginResponse.lstProduct = null;
                objLoginResponse.lstProductDocument = null;
                objLoginResponse.lstProductCategory = null;
                objLoginResponse.lstRole = null;
                objLoginResponse.lstResourceType = null;
                objLoginResponse.lstState = null;
                objLoginResponse.lstCity = null;
                objLoginResponse.lstZone = null;
                objLoginResponse.lstRegion = null;
                objLoginResponse.lstTerritoty = null;
                objLoginResponse.lstuser = null;
                objLoginResponse.lstCustomer = null;
                objLoginResponse.lstCustomerDocs = null;
                objLoginResponse.lstSupplyChain = null;
                objLoginResponse.lstOrders = null;
                objLoginResponse.lstOrdersDetails = null;
                objLoginResponse.lstAccountClassificationTypeMaster = null;
                objLoginResponse.lstDistributer = null;
                objLoginResponse.lstRouteStation = null;
                objLoginResponse.lstSchedules = null;
                objLoginResponse.lstCustomerproducts = null;
                objLoginResponse.lstCallActivity = null;
                objLoginResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                if (!string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
                    objLoginResponse.lastSyncUTCDate = null;
            }
            return objLoginResponse;
        }
        #endregion

        #region "Get Partial Src Doc ZIP File"
        public LoginResponse GetPartialSrcZIPFile(UserMasterEntity objUserMasterEntity)
        {
            LoginResponse objLoginResponse = new LoginResponse();
            try
            {
                #region "Request Validation"

                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                DateTime dtCurrentUTC = new DateTime();
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                    objUserMasterEntity.UpdatedDate = DateTime.Now.AddYears(-2);//default 2 years before
                else
                {
                    CultureInfo us = new CultureInfo("en-US");
                    try
                    {
                        objUserMasterEntity.UpdatedDate = DateTime.ParseExact(objUserMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);


                        if (objUserMasterEntity.UpdatedDate > dtCurrentUTC)
                        {
                            objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                            objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                            #region Audit Login Logs
                            try
                            {
                                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                                {
                                    AuditLogin objAuditLogin = new AuditLogin();
                                    objAuditLogin.UserID = 0;
                                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                    objAuditLogin.LoginUserName = objUserMasterEntity.UserName;
                                    objAuditLogin.LoginPassword = objUserMasterEntity.PIN;
                                    objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                    objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                                    dbml.AuditLogins.Add(objAuditLogin);
                                    dbml.SaveChanges();
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion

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
                                objIPADSyncData.LoginUserName = objUserMasterEntity.UserName;
                                objIPADSyncData.LoginPassword = objUserMasterEntity.PIN;
                                objIPADSyncData.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                objIPADSyncData.VersionNumber = objUserMasterEntity.VersionNumber;
                                CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion

                            return objLoginResponse;
                        }
                    }
                    catch
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                        #region Audit Login Logs
                        try
                        {
                            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = objUserMasterEntity.UserName;
                                objAuditLogin.LoginPassword = objUserMasterEntity.PIN;
                                objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                                objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion

                        #region Audit IPAD Sync Logs

                        CommonAuditLog.AddIPADSyncAuditExceptionLog(0, objUserMasterEntity.UserName, objUserMasterEntity.PIN, App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate);
                        #endregion

                        return objLoginResponse;
                    }
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();
                    string PartialSRCZIPFilePath = "";
                    if (objUserMaster != null && objUserMaster.IsInActive)
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                        return objLoginResponse;
                    }
                    if (objUserMaster != null)
                    {
                        PartialSRCZIPFilePath = CreatePartialSRCZIPFile(objUserMaster, objUserMasterEntity);
                    }


                    if (objUserMaster != null && PartialSRCZIPFilePath == "-1")
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileEmpty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.LoginUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileEmpty;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        CommonAuditLog.AddIPADSyncAuditExceptionLog(objUserMaster.UserID, "", "",
                            App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileEmpty);

                        #endregion
                    }
                    else if (objUserMaster != null && PartialSRCZIPFilePath == "-2")
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileSizeError;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;


                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.LoginUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileSizeError;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        CommonAuditLog.AddIPADSyncAuditExceptionLog(objUserMaster.UserID, "", "",
                            App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileSizeError);

                        #endregion
                    }
                    else if (objUserMaster != null && !string.IsNullOrEmpty(PartialSRCZIPFilePath))
                    {
                        objLoginResponse.partialsrcfilename = Common.Library.GetConfigValue("httppath") + "PartialSRCZip/" +
                                                           PartialSRCZIPFilePath;

                        objLoginResponse.ErrorMsg = string.Empty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.LoginUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.DBFileName = PartialSRCZIPFilePath;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        IPADSyncData objIPADSyncData = new IPADSyncData();
                        objIPADSyncData.UserId = objUserMaster.UserID;
                        objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                        objIPADSyncData.DBFileName = objUserMaster.DocumentZIPFilePath;

                        CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);

                        #endregion
                    }
                    else if (objUserMaster != null && string.IsNullOrEmpty(PartialSRCZIPFilePath))
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileNotPresent;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.LoginUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileNotPresent;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        CommonAuditLog.AddIPADSyncAuditExceptionLog(objUserMaster.UserID, "", "",
                            App_GlobalResources.ResMessagesEnglish.PartialSRCDocZIPFileNotPresent);

                        #endregion
                    }
                    else
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                        #region Audit Login Logs

                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = 0;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.LoginUserName = strUserName;
                        objAuditLogin.LoginPassword = strPassword;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();

                        #endregion

                        #region Audit IPAD Sync Logs

                        CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword,
                            App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect);

                        #endregion
                    }
                }
                return objLoginResponse;
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.LoginPassword = strPassword;
                    objAuditLogin.ErrorMsg = ex.Message.ToString();

                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, ex.Message.ToString());
                #endregion

                objLoginResponse.lstcat = null;
                objLoginResponse.lstBrand = null;
                objLoginResponse.lstStyle = null;
                objLoginResponse.lstProduct = null;
                objLoginResponse.lstProductDocument = null;
                objLoginResponse.lstProductCategory = null;
                objLoginResponse.lstRole = null;
                objLoginResponse.lstResourceType = null;
                objLoginResponse.lstState = null;
                objLoginResponse.lstCity = null;
                objLoginResponse.lstZone = null;
                objLoginResponse.lstRegion = null;
                objLoginResponse.lstTerritoty = null;
                objLoginResponse.lstuser = null;
                objLoginResponse.lstCustomer = null;
                objLoginResponse.lstCustomerDocs = null;
                objLoginResponse.lstSupplyChain = null;
                objLoginResponse.lstOrders = null;
                objLoginResponse.lstOrdersDetails = null;
                objLoginResponse.lstAccountClassificationTypeMaster = null;
                objLoginResponse.lstDistributer = null;
                objLoginResponse.lstRouteStation = null;
                objLoginResponse.lstSchedules = null;
                objLoginResponse.lstCustomerproducts = null;
                objLoginResponse.lstCallActivity = null;
                objLoginResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                if (!string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
                    objLoginResponse.lastSyncUTCDate = null;
            }
            return objLoginResponse;
        }
        #endregion

        #region DeleteUserPartialSyncFile
        public UserPartialFileDeleteResponse DeleteUserPartialSyncFile(UserPartialFileDeleteEntity objUserPartialFileDeleteEntity)
        {
            #region "Request Validation"
            UserPartialFileDeleteResponse objUserPartialFileDeleteResponse = new UserPartialFileDeleteResponse();
            //if (string.IsNullOrEmpty(objUserMasterEntity.VersionNumber))
            //{
            //    objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
            //    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            //    return objLoginResponse;
            //}
            //else
            //{
            //    if (objUserMasterEntity.VersionNumber.ToString().Trim() != "4" && objUserMasterEntity.VersionNumber.ToString().Trim() != ConfigurationManager.AppSettings["VersionNumber"].ToString())  //if (objUserMasterEntity.VersionNumber.ToLower().Trim() != ConfigurationManager.AppSettings["VersionNumber"])
            //    {
            //        objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
            //        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            //        return objLoginResponse;
            //    }
            //}
            if (string.IsNullOrEmpty(objUserPartialFileDeleteEntity.UserName))
            {
                objUserPartialFileDeleteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objUserPartialFileDeleteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objUserPartialFileDeleteResponse;
            }

            if (string.IsNullOrEmpty(objUserPartialFileDeleteEntity.PIN))
            {
                objUserPartialFileDeleteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objUserPartialFileDeleteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objUserPartialFileDeleteResponse;
            }
            #endregion

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                string strUserName = Common.Library.GetSafeText(objUserPartialFileDeleteEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserPartialFileDeleteEntity.PIN.ToLower().Trim());

                UserMaster objUserMaster = (from x in dbml.UserMasters
                                            where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                            select x).FirstOrDefault();

                if (objUserMaster != null && objUserMaster.IsInActive)
                {
                    objUserPartialFileDeleteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                    objUserPartialFileDeleteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objUserPartialFileDeleteResponse;
                }

                if (objUserMaster != null)
                {
                    bool result = new IPadDBServices().DeleteUserSyncFile(objUserPartialFileDeleteEntity.DBFileName);

                    if (result)
                    {
                        objUserPartialFileDeleteResponse.ErrorMsg = string.Empty;
                        objUserPartialFileDeleteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs
                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.DBFileName = objUserPartialFileDeleteEntity.DBFileName;
                        objAuditLogin.lastSyncUTCDate = objUserMaster.UFileNameLastSyncDate;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();
                        #endregion

                        #region Audit IPAD Sync Logs
                        IPADSyncData objIPADSyncData = new IPADSyncData();
                        objIPADSyncData.UserId = objUserMaster.UserID;
                        objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                        objIPADSyncData.DBFileName = objUserPartialFileDeleteEntity.DBFileName;
                        objIPADSyncData.lastSyncUTCDate = objUserMaster.UFileNameLastSyncDate;

                        CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                        #endregion
                    }
                    else
                    {
                        objUserPartialFileDeleteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserSyncFileDeleteRequired;
                        objUserPartialFileDeleteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

                        #region Audit Login Logs
                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserSyncFileDeleteRequired;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();
                        #endregion

                        #region Audit IPAD Sync Logs
                        IPADSyncData objIPADSyncData = new IPADSyncData();
                        objIPADSyncData.UserId = objUserMaster.UserID;
                        objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserSyncFileDeleteRequired;

                        CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                        #endregion
                    }
                }
                else
                {
                    objUserPartialFileDeleteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                    objUserPartialFileDeleteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                    #region Audit Login Logs
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.LoginPassword = strPassword;
                    objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                    #endregion

                    #region Audit IPAD Sync Logs
                    CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect);
                    #endregion
                }
            }
            return objUserPartialFileDeleteResponse;
        }
        #endregion

        #region "Login"

        private string FormattedDateTime(DateTime? argDateTime)
        {
            if (argDateTime.HasValue)
            {
                return argDateTime.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat);
            }
            return "";
        }

        private string FormattedSQLLiteDateTime(DateTime argDateTime) => argDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormatInSqlLite);

        /// <summary>
        /// For Login - After Successful Login Give Data To Device
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse TestLoginCheck(UserMasterEntity objUserMasterEntity)
        {
            LoginResponse objLoginResponse = new LoginResponse();
            try
            {
                #region "Request Validation"
                //if (string.IsNullOrEmpty(objUserMasterEntity.VersionNumber))
                //{
                //    objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //    return objLoginResponse;
                //}
                //else
                //{
                //    if (objUserMasterEntity.VersionNumber.ToString().Trim() != "4" && objUserMasterEntity.VersionNumber.ToString().Trim() != ConfigurationManager.AppSettings["VersionNumber"].ToString()) //ConfigurationManager.AppSettings["VersionNumber"]
                //    {
                //        objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //        return objLoginResponse;
                //    }
                //}

                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    dbml.Database.CommandTimeout = 0;
                    string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());
                    DateTime dt2yrsAgo = DateTime.Now.AddYears(-2);
                    //pp added
                    DateTime dtCurrentUTC = DateTime.Now;
                    try
                    {
                        dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                    }
                    catch (Exception e)
                    {
                        #region Audit Login Logs
                        try
                        {
                            AuditLogin objAuditLogin = new AuditLogin();
                            objAuditLogin.UserID = 0;
                            objAuditLogin.AuditDateTime = DateTime.UtcNow;
                            objAuditLogin.LoginUserName = strUserName;
                            objAuditLogin.LoginPassword = strPassword;
                            objAuditLogin.ErrorMsg = Truncate(e.Message);
                            objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                            dbml.AuditLogins.Add(objAuditLogin);
                            dbml.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion
                    }

                    if (string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                        objUserMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                    else
                    {
                        CultureInfo us = new CultureInfo("en-US");
                        try
                        {
                            objUserMasterEntity.UpdatedDate = DateTime.ParseExact(objUserMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                            if (objUserMasterEntity.UpdatedDate > dt2yrsAgo)
                            { dt2yrsAgo = objUserMasterEntity.UpdatedDate; }

                            if (objUserMasterEntity.UpdatedDate > dtCurrentUTC)
                            {
                                objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                                #region Audit Login Logs
                                try
                                {
                                    AuditLogin objAuditLogin = new AuditLogin();
                                    objAuditLogin.UserID = 0;
                                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                    objAuditLogin.LoginUserName = strUserName;
                                    objAuditLogin.LoginPassword = strPassword;
                                    objAuditLogin.ErrorMsg = Truncate(App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime);
                                    objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                                    dbml.AuditLogins.Add(objAuditLogin);
                                    dbml.SaveChanges();
                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                }
                                #endregion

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

                                return objLoginResponse;
                            }
                        }
                        catch
                        {
                            objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                            objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                                objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion

                            #region Audit IPAD Sync Logs

                            CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate);
                            #endregion

                            return objLoginResponse;
                        }
                    }

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objLoginResponse;
                        }

                        if (!CommonService.IsUserAuthorizeFor2YearTrimmedSqlLite(objUserMaster.UserID))
                        { dt2yrsAgo = objUserMasterEntity.UpdatedDate; }

                        System.Data.Entity.Core.Objects.ObjectParameter parameter1 = new ObjectParameter("TotalPage", typeof(int));
                        objLoginResponse.ToUpload = objUserMaster.IsUpload.ToString();
                        objLoginResponse.VersionNumber = ConfigurationManager.AppSettings["VersionNumber"];
                        objLoginResponse.lastSyncUTCDate = dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        objLoginResponse.TaxStatement = objUserMaster.TaxStatement;

                        try
                        {
                            #region Configuration Masters
                            objLoginResponse.lstConfigurationM = new List<ConfigurationEntity>();
                            List<Model.Configuration> lstConfigurations = dbml.Configurations.ToList();
                            foreach (var item in lstConfigurations)
                            {
                                ConfigurationEntity objConfigurationEntity = new ConfigurationEntity();
                                objConfigurationEntity.ConfigID = item.ConfigID;
                                objConfigurationEntity.KEYName = item.KEYName;
                                if (objConfigurationEntity.ConfigID != 1)
                                    objConfigurationEntity.KEYValue = item.KEYValue;
                                else
                                    objConfigurationEntity.KEYValue = dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat);

                                objLoginResponse.lstConfigurationM.Add(objConfigurationEntity);
                            }
                            /** To get Product Additional Images
                             * Get user last sync date.If user reset or login. 
                             * Will get images start from last successful sync of user.
                             **/

                            AuditLogin previousSyncTime = dbml.AuditLogins
                                .Where(x => x.LoginUserName == objUserMasterEntity.UserName && x.VersionNumber == "TotalCnt")
                                .OrderByDescending(x => x.AuditDateTime)
                                .FirstOrDefault();
                            if (previousSyncTime != null)
                            {
                                objLoginResponse.lstConfigurationM.Add(new ConfigurationEntity
                                {
                                    ConfigID = ((lstConfigurations.LastOrDefault()?.ConfigID ?? 0) + 1),
                                    KEYName = "LastSuccessfulSyncDateTime",
                                    KEYValue = previousSyncTime.AuditDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                                });
                            }
                            #endregion
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = e.Message;
                                objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }

                        #region Get Customers
                        ICollection<CustomerMasterEntity> lstCustomer = null;
                        try
                        {
                            #region "Previous Code"
                            //lstCustomer = (from cust in dbml.GetCustomerData(objUserMaster.UserID, objUserMaster.RoleID, false, null, null, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC)
                            //               select new CustomerMasterEntity
                            //               {
                            //                   CustomerID = cust.CustomerID,
                            //                   CustomerName = cust.CustomerName,
                            //                   AccountType = cust.AccountType,
                            //                   DistributorID = cust.CustomerDistConcate,
                            //                   AccountResponsibility = cust.AccountResponsibility,
                            //                   Fax = cust.Fax,
                            //                   Phone = cust.Phone,
                            //                   EmailID = cust.EmailID,
                            //                   Team = cust.Team,
                            //                   TerritoryID = cust.TerritoryID,
                            //                   Broker = cust.Broker,
                            //                   AssociatedInternalSalesGuy = cust.AssociatedInternalSalesGuy != null ? cust.AssociatedInternalSalesGuy : string.Empty,
                            //                   AssignUserId = cust.AssignUserId != null ? cust.AssignUserId : string.Empty,
                            //                   StoreCount = cust.StoreCount,
                            //                   SupplyChainID = cust.SupplyChainID,
                            //                   ManagerName = cust.ManagerName,
                            //                   NoteDescription = cust.GeneralComments,
                            //                   DeviceCustomerID = cust.DeviceCustomerID,
                            //                   PhysicalAddress = cust.PhysicalAddress,
                            //                   PhysicalAddressCityID = cust.PhysicalAddressCity,
                            //                   PhysicalAddressStateID = cust.PhysicalAddressStateID,
                            //                   PhysicalAddressZipCode = cust.PhysicalAddressZipCode,
                            //                   MailingAddress = cust.MailingAddress,
                            //                   MailingAddressCityID = cust.MailingAddressCity,
                            //                   MailingAddressStateID = cust.MailingAddressStateID,
                            //                   MailingAddressZipCode = cust.MailingAddressZipCode,
                            //                   ShippingAddress = cust.ShippingAddress,
                            //                   ShippingAddressCityID = cust.ShippingAddressCity,
                            //                   ShippingAddressStateID = cust.ShippingAddressStateID,
                            //                   ShippingAddressZipCode = cust.ShippingAddressZipCode,
                            //                   CreateDate = cust.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                            //                   CreatedBy = cust.CreatedBy,
                            //                   Updatedate = cust.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                            //                   UpdatedBy = cust.UpdatedBy,
                            //                   ZoneID = cust.ZoneID,
                            //                   RegionID = cust.RegionID,
                            //                   IsCreatePermanent = cust.isCreatePermanent,
                            //                   CustomerNumber = cust.CustomerNumber == null ? "" : Convert.ToString(cust.CustomerNumber).Trim(),
                            //                   AccountClassification = cust.AccountClassification != null ? cust.AccountClassification.Value : 0,
                            //                   ranking = cust.ranking,
                            //                   deleted = cust.IsDeleted,
                            //                   Buyer = cust.Buyer,
                            //                   Longitude = cust.Longitude,
                            //                   Latitude = cust.Latitude,
                            //                   YTDCurrentYear = cust.YTDCurrentYear,
                            //                   YTDLastYear = cust.YTDLastYear,
                            //                   YTDCasesCurrentYear = cust.YTDCasesCurrentYear,
                            //                   YTDCasesLastYear = cust.YTDCasesLastYear,
                            //                   VarianceYTD = cust.VarianceYTD,
                            //                   VarianceMTD = cust.VarianceMTD,
                            //                   IsExported = true,
                            //                   StateTobaccoLicense = cust.StateTobaccoLicense,
                            //                   RetailerLicense = cust.RetailerLicense,
                            //                   RetailerSalesTaxCertificate = cust.RetailerSalesTaxCertificate,
                            //                   TaxStatement = cust.TaxStatement,
                            //                   ContactName = cust.ContactName,
                            //                   ContactEmail = cust.ContactEmail,
                            //                   ContactPhone = cust.ContactPhone,
                            //                   ContactRole = cust.ContactRole,
                            //                   Cslyr = cust.Cslyr,
                            //                   Target = cust.Target,
                            //                   Csytd = cust.Csytd,
                            //                   CSNeeded = cust.CSNeeded,
                            //                   EarnedPoints = cust.EarnedPoints,
                            //                   BonusPoints = cust.BonusPoints,
                            //                   Qualified = cust.Qualified,
                            //                   NetPoints = cust.NetPoints,
                            //                   NeededPoint = cust.NeededPoint,
                            //                   BuyType = cust.BuyType,
                            //                   TradeType = cust.TradeType,
                            //                   TravelYear = cust.TravelYear,
                            //                   KeyAccountManagerName = cust.KeyAccountMngr,
                            //                   VripOrTravel = SetVripOrTravel(cust.AccountType, cust.Cslyr, cust.Target, cust.Csytd, cust.CSNeeded, cust.EarnedPoints, cust.BonusPoints, cust.NetPoints, cust.NeededPoint),
                            //                   VripYear = cust.VripYear,
                            //                   IsParent = cust.isParent,
                            //                   Parent = cust.Parent,
                            //                   Awards = cust.Awards,
                            //                   Next = cust.Next,
                            //                   City = cust.City,
                            //                   State = cust.State,
                            //                   Rebate = cust.Rebate,
                            //                   //Payer = cust.Payer,
                            //                   PayerName = cust.PayerName,
                            //                   ParentName = cust.ParentName,
                            //                   LastCallActivityDate = cust.Calldate

                            //               }).ToList();
                            #endregion

                            lstCustomer = (from cust in dbml.GetCustomerData(objUserMaster.UserID, objUserMaster.RoleID, false, null, null, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC, objUserMasterEntity.OldTerritoryid).ToList()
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
                                               AssociatedInternalSalesGuy = cust.AssociatedInternalSalesGuy != null
                                               ? cust.AssociatedInternalSalesGuy : string.Empty,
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
                                               CreateDate = FormattedDateTime(cust.CreatedDate),
                                               CreatedBy = cust.CreatedBy,
                                               Updatedate = FormattedDateTime(cust.UpdatedDate),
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
                                               IsExported = true,
                                               StateTobaccoLicense = cust.StateTobaccoLicense,
                                               RetailerLicense = cust.RetailerLicense,
                                               RetailerSalesTaxCertificate = cust.RetailerSalesTaxCertificate,
                                               TaxStatement = cust.TaxStatement,
                                               ContactName = cust.ContactName,
                                               ContactEmail = cust.ContactEmail,
                                               ContactPhone = cust.ContactPhone,
                                               ContactRole = cust.ContactRole,
                                               Cslyr = cust.Cslyr,
                                               Target = cust.Target,
                                               Csytd = cust.Csytd,
                                               CSNeeded = cust.CSNeeded,
                                               EarnedPoints = cust.EarnedPoints,
                                               BonusPoints = cust.BonusPoints,
                                               Qualified = cust.Qualified,
                                               NetPoints = cust.NetPoints,
                                               NeededPoint = cust.NeededPoint,
                                               BuyType = cust.BuyType,
                                               TradeType = cust.TradeType,
                                               TravelYear = cust.TravelYear,
                                               KeyAccountManagerName = cust.KeyAccountMngr,
                                               VripOrTravel = SetVripOrTravel(cust.AccountType,
                                               cust.Cslyr, cust.Target, cust.Csytd, cust.CSNeeded,
                                               cust.EarnedPoints, cust.BonusPoints, cust.NetPoints,
                                               cust.NeededPoint),
                                               VripYear = cust.VripYear,
                                               IsParent = cust.isParent,
                                               Parent = cust.Parent,
                                               Awards = cust.Awards,
                                               Next = cust.Next,
                                               City = cust.City,
                                               State = cust.State,
                                               Rebate = cust.Rebate,
                                               //Payer = cust.Payer,
                                               PayerName = cust.PayerName,
                                               ParentName = cust.ParentName,
                                               LastCallActivityDate = FormattedDateTime(cust.CallDate),
                                               ActivityComment = cust.ActivityComment,
                                               ActivityCreator = cust.ActivityCreator,
                                               IsAssociatedCustomer = cust.IsAssociatedCustomer,
                                               OrderDeliveryWeekDays = cust.OrderDeliveryWeekDays
                                           }).ToList();
                            objLoginResponse.lstCustomer = lstCustomer;
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = e.Message;
                                objAuditLogin.VersionNumber = "Customer data";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }
                        #endregion

                        objLoginResponse.ErrorMsg = string.Empty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs
                        Int64 intProductDocuments = 0;
                        Int64 intCustomerDocs = 0;
                        if (objLoginResponse.lstProductDocument != null)
                        {
                            string strProduct = string.Join(",", from item in objLoginResponse.lstProductDocument select item.ProductAdditionalDocumentID);
                            string[] words = strProduct.Split('|');

                            if (words != null && words.Length > 0)
                                intProductDocuments = words.Length - 1;
                        }

                        if (objLoginResponse.lstCustomerDocs != null)
                        {
                            string strProduct = string.Join(",", from item in objLoginResponse.lstCustomerDocs select item.CustomerDocumentIDConcate);
                            string[] words = strProduct.Split('|');

                            if (words != null)
                                intCustomerDocs = words.Length;
                        }

                        long TotalCount = 0;
                        try
                        {
                            AuditLogin objAuditLogin = new AuditLogin();
                            objAuditLogin.UserID = objUserMaster.UserID;
                            objAuditLogin.AuditDateTime = DateTime.UtcNow;



                            objAuditLogin.LoginUserName = objUserMasterEntity.UserName;
                            objAuditLogin.lastSyncUTCDate = objUserMasterEntity.UpdatedDate;
                            objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;

                            dbml.AuditLogins.Add(objAuditLogin);
                            dbml.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion

                        #region Audit IPAD Sync Logs
                        try
                        {
                            IPADSyncData objIPADSyncData = new IPADSyncData();
                            objIPADSyncData.UserId = objUserMaster.UserID;
                            if (objUserMasterEntity.UpdatedDate == DateTime.MinValue)
                                objIPADSyncData.IsPartialSync = false;
                            else
                                objIPADSyncData.IsPartialSync = true;

                            if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                                objIPADSyncData.PartialSyncFromDateTimeSendByIPAD = objUserMasterEntity.UpdatedDate;

                            objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;


                            objIPADSyncData.VersionNumber = objUserMasterEntity.VersionNumber;

                            CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion

                        if (objLoginResponse.ResponseStatus == Common.StatusErrorResponses.ResponseStatus200)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = TotalCount.ToString();
                                objAuditLogin.VersionNumber = "TotalCnt";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion

                            int partialSyncCount = Convert.ToInt32(ConfigurationManager.AppSettings.Get("PartialSyncCount"));
                            if (TotalCount > partialSyncCount)
                            {
                                #region Audit Login Logs
                                try
                                {
                                    AuditLogin objAuditLogin = new AuditLogin();
                                    objAuditLogin.UserID = 0;
                                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                    objAuditLogin.LoginUserName = strUserName;
                                    objAuditLogin.LoginPassword = strPassword;
                                    objAuditLogin.ErrorMsg = TotalCount.ToString();
                                    objAuditLogin.VersionNumber = "Partial Syn Entered";
                                    dbml.AuditLogins.Add(objAuditLogin);
                                    dbml.SaveChanges();
                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                }
                                #endregion
                                //Exculding OrderDetail still exceed threshold only customer will get download
                                if ((TotalCount - objLoginResponse.lstOrdersDetails.Count()) > partialSyncCount)
                                {
                                    objLoginResponse.lstuser = new List<UserMasterEntity>();
                                    objLoginResponse.lstcat = new List<CategoryMasterEntity>();
                                    objLoginResponse.lstBrand = new List<BrandMasterEntity>();
                                    objLoginResponse.lstStyle = new List<BrandMasterEntity>();
                                    objLoginResponse.lstProduct = new List<ProductMasterEntity>();
                                    objLoginResponse.lstProductDocument = new List<ProductDocumentConcateEntity>();
                                    objLoginResponse.lstProductCategory = new List<CategoryProductEntity>();
                                    objLoginResponse.lstRole = new List<RoleMasterEntity>();
                                    objLoginResponse.lstResourceType = new List<RecordResourceTypeEntity>();
                                    objLoginResponse.lstState = new List<StateMasterEntity>();
                                    objLoginResponse.lstCity = new List<CityMasterEntity>();
                                    objLoginResponse.lstZone = new List<ZoneMasterEntity>();
                                    objLoginResponse.lstRegion = new List<RegionMasterEntity>();
                                    objLoginResponse.lstTerritoty = new List<TerritoryMasterEntity>();
                                    //objLoginResponse.lstCustomer = new List<CustomerMasterEntity>(); Only Customer will go
                                    objLoginResponse.lstCustomerDocs = new List<CustomerDocumentEntity>();
                                    objLoginResponse.lstOrders = new List<OrderMasterEntity>();
                                    objLoginResponse.lstOrdersDetails = new List<OrderDetailsEntity>();
                                    objLoginResponse.lstCallActivity = new List<CallActivityEntity>();
                                    objLoginResponse.lstSchedules = new List<ScheduleRoutesEntity>();
                                    objLoginResponse.lstRouteStation = new List<RouteStationEntity>();
                                    objLoginResponse.lstCustomerproducts = new List<CustomerProductEntity>();
                                    objLoginResponse.lstSupplyChain = new List<SupplyChainEntity>();
                                    objLoginResponse.lstAccountClassificationTypeMaster = new List<AccountClassificationTypeMasterEntity>();
                                    objLoginResponse.lstDistributer = new List<DistributerEntity>();
                                    objLoginResponse.lstDistributor = new List<DistributorCustomerMasterEntity>();
                                    objLoginResponse.lstContact = new List<ContactMasterEntity>();
                                    objLoginResponse.lstUserTaxStatement = new List<UserTaxStatementEntity>();
                                    objLoginResponse.ListVrip = new List<VripEntity>();
                                    objLoginResponse.ListTravel = new List<TravelEntity>();
                                    objLoginResponse.ListFavoriteEntity = new List<GetFavorite_Result>();
                                    objLoginResponse.lstBDMaster = new List<BDMasterEntity>();
                                    objLoginResponse.lstAVPMaster = new List<AVPMasterEntity>();
                                }
                                // Only exclude OrderDetail if threshold increases
                                else
                                {
                                    objLoginResponse.lstOrdersDetails = new List<OrderDetailsEntity>();
                                }
                                objLoginResponse.ErrorMsg = "Exceeded Limit";
                                return objLoginResponse;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                            {
                                objLoginResponse.lastSyncUTCDate = FormattedDateTime(objUserMasterEntity.UpdatedDate);
                            }
                            else { objLoginResponse.lastSyncUTCDate = null; }
                        }
                    }
                    else
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                        #region Audit Login Logs
                        try
                        {
                            AuditLogin objAuditLogin = new AuditLogin();
                            objAuditLogin.UserID = 0;
                            objAuditLogin.AuditDateTime = DateTime.UtcNow;
                            objAuditLogin.LoginUserName = strUserName;
                            objAuditLogin.LoginPassword = strPassword;
                            objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                            objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                            dbml.AuditLogins.Add(objAuditLogin);
                            dbml.SaveChanges();
                        }

                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion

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

                        if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                        {
                            objLoginResponse.lastSyncUTCDate = FormattedDateTime(objUserMasterEntity.UpdatedDate);
                        }
                        else { objLoginResponse.lastSyncUTCDate = null; }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("username:{0}, pin:{1},updatedate:{2},versionnumber:{3}, error:{4} ",
                   objUserMasterEntity.UserName, objUserMasterEntity.PIN, objUserMasterEntity.UpdateDate,
                   objUserMasterEntity.VersionNumber, ex));//Kiran
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.LoginPassword = strPassword;
                    objAuditLogin.ErrorMsg = ex.Message.ToString();
                    objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, ex.Message.ToString(), objUserMasterEntity.VersionNumber);
                #endregion

                objLoginResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                //if (!string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
                //    objLoginResponse.lastSyncUTCDate = null;
                if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                {
                    objLoginResponse.lastSyncUTCDate = FormattedDateTime(objUserMasterEntity.UpdatedDate);
                }
                else { objLoginResponse.lastSyncUTCDate = null; }
            }
            return objLoginResponse;
        }

        /// <summary>
        /// For Login - After Successful Login Give Data To Device
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse LoginCheck(UserMasterEntity objUserMasterEntity)
        {
            LoginResponse objLoginResponse = new LoginResponse();
            try
            {
                #region "Request Validation"
                //if (string.IsNullOrEmpty(objUserMasterEntity.VersionNumber))
                //{
                //    objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //    return objLoginResponse;
                //}
                //else
                //{
                //    if (objUserMasterEntity.VersionNumber.ToString().Trim() != "4" && objUserMasterEntity.VersionNumber.ToString().Trim() != ConfigurationManager.AppSettings["VersionNumber"].ToString()) //ConfigurationManager.AppSettings["VersionNumber"]
                //    {
                //        objLoginResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //        return objLoginResponse;
                //    }
                //}

                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    dbml.Database.CommandTimeout = 0;
                    string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());
                    DateTime dt2yrsAgo = DateTime.Now.AddYears(-2);
                    //pp added
                    DateTime dtCurrentUTC = DateTime.Now;
                    try
                    {
                        dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                    }
                    catch (Exception e)
                    {
                        #region Audit Login Logs
                        try
                        {
                            AuditLogin objAuditLogin = new AuditLogin();
                            objAuditLogin.UserID = 0;
                            objAuditLogin.AuditDateTime = DateTime.UtcNow;
                            objAuditLogin.LoginUserName = strUserName;
                            objAuditLogin.LoginPassword = strPassword;
                            objAuditLogin.ErrorMsg = e.Message;
                            objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                            dbml.AuditLogins.Add(objAuditLogin);
                            dbml.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion
                    }

                    if (string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                        objUserMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                    else
                    {
                        CultureInfo us = new CultureInfo("en-US");
                        try
                        {
                            objUserMasterEntity.UpdatedDate = DateTime.ParseExact(objUserMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                            if (objUserMasterEntity.UpdatedDate > dt2yrsAgo)
                            { dt2yrsAgo = objUserMasterEntity.UpdatedDate; }

                            if (objUserMasterEntity.UpdatedDate > dtCurrentUTC)
                            {
                                objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                                #region Audit Login Logs
                                try
                                {
                                    AuditLogin objAuditLogin = new AuditLogin();
                                    objAuditLogin.UserID = 0;
                                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                    objAuditLogin.LoginUserName = strUserName;
                                    objAuditLogin.LoginPassword = strPassword;
                                    objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                    objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                                    dbml.AuditLogins.Add(objAuditLogin);
                                    dbml.SaveChanges();
                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                }
                                #endregion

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

                                return objLoginResponse;
                            }
                        }
                        catch
                        {
                            objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                            objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                                objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion

                            #region Audit IPAD Sync Logs

                            CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate);
                            #endregion

                            return objLoginResponse;
                        }
                    }

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objLoginResponse;
                        }

                        if (!CommonService.IsUserAuthorizeFor2YearTrimmedSqlLite(objUserMaster.UserID))
                        { dt2yrsAgo = objUserMasterEntity.UpdatedDate; }

                        System.Data.Entity.Core.Objects.ObjectParameter parameter1 = new ObjectParameter("TotalPage", typeof(int));
                        objLoginResponse.ToUpload = objUserMaster.IsUpload.ToString();
                        objLoginResponse.VersionNumber = ConfigurationManager.AppSettings["VersionNumber"];
                        objLoginResponse.lastSyncUTCDate = dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat);
                        objLoginResponse.TaxStatement = objUserMaster.TaxStatement;

                        try
                        {
                            #region Configuration Masters
                            objLoginResponse.lstConfigurationM = new List<ConfigurationEntity>();
                            List<Model.Configuration> lstConfigurations = dbml.Configurations.ToList();
                            foreach (var item in lstConfigurations)
                            {
                                ConfigurationEntity objConfigurationEntity = new ConfigurationEntity();
                                objConfigurationEntity.ConfigID = item.ConfigID;
                                objConfigurationEntity.KEYName = item.KEYName;
                                if (objConfigurationEntity.ConfigID != 1)
                                    objConfigurationEntity.KEYValue = item.KEYValue;
                                else
                                    objConfigurationEntity.KEYValue = dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat);

                                objLoginResponse.lstConfigurationM.Add(objConfigurationEntity);
                            }
                            /** To get Product Additional Images
                             * Get user last sync date.If user reset or login. 
                             * Will get images start from last successful sync of user.
                             **/

                            AuditLogin previousSyncTime = dbml.AuditLogins
                                .Where(x => x.LoginUserName == objUserMasterEntity.UserName && x.VersionNumber == "TotalCnt")
                                .OrderByDescending(x => x.AuditDateTime)
                                .FirstOrDefault();
                            if (previousSyncTime != null)
                            {
                                objLoginResponse.lstConfigurationM.Add(new ConfigurationEntity
                                {
                                    ConfigID = ((lstConfigurations.LastOrDefault()?.ConfigID ?? 0) + 1),
                                    KEYName = "LastSuccessfulSyncDateTime",
                                    KEYValue = previousSyncTime.AuditDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                                });
                            }
                            #endregion
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.Message);
                                objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }

                        #region "User Master"
                        ICollection<UserMasterEntity> lstUsers = dbml.GetLoginUsers(objUserMaster.UserID, objUserMaster.RoleID, false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1).ToList()
                            .Select(x => new UserMasterEntity
                            {
                                UserID = x.UserID,
                                UserName = x.UserName,
                                RoleID = x.RoleID,
                                FirstName = x.FirstName,
                                LastName = x.LastName,
                                EmailID = x.EmailID,
                                ContactNo = x.ContactNo,
                                CreatedBy = x.CreatedBy,
                                CreatedDate = x.CreatedDate,
                                CreateDate = FormattedDateTime(x.CreatedDate),
                                ImportedFrom = x.ImportedFrom,
                                Location = x.Location,
                                ManagerID = x.ManagerID,
                                PIN = x.PIN,
                                SellerRepresentativeTobaccoPermitNo = x.SellerRepresentativeTobaccoPermitNo,
                                TerritoryID = (x.RoleID == (int)Common.Library.UserRole.RegionManager || x.RoleID == (int)Common.Library.UserRole.ZoneManager) ? (x.DefTerritoryId != null ? x.DefTerritoryId.ToString() + "," + x.TerritoryID : x.TerritoryID) : x.TerritoryID,
                                DefTerritoryId = x.DefTerritoryId.HasValue ? x.DefTerritoryId.Value : 0,
                                UpdatedBy = x.UpdatedBy,
                                UpdatedDate = x.UpdatedDate,
                                UpdateDate = FormattedDateTime(x.UpdatedDate),
                                ZoneID = x.ZoneID,
                                RegionID = x.RegionID,
                                BDID = x.BDID,
                                AVPID = x.AVPID,
                                IsInActive = x.IsInActive ? 1 : 0,
                                IsDeleted = x.IsDeleted ? 1 : 0
                            }).ToList();
                        objLoginResponse.lstuser = lstUsers;
                        #endregion

                        #region "Get UserTaxStatements"

                        #region Previous code
                        //List<UserTaxStatementEntity> lstUserTaxStatements = (from usertax in dbml.UserTaxStatements
                        //                                                     where usertax.UserID == objUserMaster.UserID && usertax.UpdatedDate > objUserMasterEntity.UpdatedDate
                        //                                                     && usertax.UpdatedDate <= dtCurrentUTC
                        //                                                     select new UserTaxStatementEntity
                        //                                                     {
                        //                                                         DeviceUserTaxStatementID = usertax.DeviceUserTaxStatementID,
                        //                                                         UserID = usertax.UserID,
                        //                                                         Title = usertax.Title,
                        //                                                         Description = usertax.Description,
                        //                                                         IsDeleted = usertax.IsDeleted ? 1 : 0,
                        //                                                         CreateDate = usertax.CreatedDate,
                        //                                                         CreatedBy = usertax.CreatedBy.HasValue ? usertax.CreatedBy.Value.ToString() : "",
                        //                                                         Updatedate = usertax.UpdatedDate,
                        //                                                         UpdatedBy = usertax.UpdatedBy.HasValue ? usertax.UpdatedBy.Value.ToString() : "",
                        //                                                     }).ToList();

                        //lstUserTaxStatements = (from usertax in lstUserTaxStatements
                        //                        select new UserTaxStatementEntity
                        //                        {
                        //                            DeviceUserTaxStatementID = usertax.DeviceUserTaxStatementID,
                        //                            UserID = usertax.UserID,
                        //                            Title = usertax.Title,
                        //                            Description = usertax.Description,
                        //                            IsExported = 1,
                        //                            IsDeleted = usertax.IsDeleted,
                        //                            CreatedDate = usertax.CreateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                            CreatedBy = usertax.CreatedBy,
                        //                            UpdatedDate = usertax.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                            UpdatedBy = usertax.UpdatedBy,
                        //                        }).ToList();

                        //objLoginResponse.lstUserTaxStatement = lstUserTaxStatements;
                        #endregion

                        #region Centric updated 8-Aug-2022
                        ICollection<UserTaxStatementEntity> lstUserTaxStatements = dbml.UserTaxStatements.Where(usertax => usertax.UserID == objUserMaster.UserID &&
                        usertax.UpdatedDate > objUserMasterEntity.UpdatedDate &&
                        usertax.UpdatedDate <= dtCurrentUTC).ToList()
                            .Select(usertax => new UserTaxStatementEntity
                            {
                                DeviceUserTaxStatementID = usertax.DeviceUserTaxStatementID,
                                UserID = usertax.UserID,
                                Title = usertax.Title,
                                Description = usertax.Description,
                                IsExported = 1,
                                IsDeleted = usertax.IsDeleted ? 1 : 0,
                                CreateDate = usertax.CreatedDate,
                                CreatedDate = FormattedDateTime(usertax.CreatedDate),
                                CreatedBy = usertax.CreatedBy.HasValue ? usertax.CreatedBy.Value.ToString() : "",
                                Updatedate = usertax.UpdatedDate,
                                UpdatedDate = FormattedDateTime(usertax.UpdatedDate),
                                UpdatedBy = usertax.UpdatedBy.HasValue ? usertax.UpdatedBy.Value.ToString() : "",
                            }).ToList();
                        objLoginResponse.lstUserTaxStatement = lstUserTaxStatements;
                        #endregion

                        #endregion

                        #region "Get Categories"

                        #region Previous Code
                        //List<CategoryMasterEntity> lstCats = (from x in dbml.CategoryMasters
                        //                                      where x.UpdatedDate > objUserMasterEntity.UpdatedDate
                        //                                      && x.UpdatedDate <= dtCurrentUTC
                        //                                      select new CategoryMasterEntity
                        //                                      {
                        //                                          CategoryID = x.CategoryID,
                        //                                          Categoryname = x.CategoryName,
                        //                                          ParentCategoryID = x.ParentCategoryID,
                        //                                          status = x.CategoryStatus,
                        //                                          ImageFileName = x.ImageFilePath,
                        //                                          PromoID = x.PromoID,
                        //                                          LangID = x.LangID,
                        //                                          Priority = x.Priority,
                        //                                          UpdatedDate = x.UpdatedDate,
                        //                                          ERPCategoryID = x.ERPCategoryID == null ? 0 : x.ERPCategoryID.Value
                        //                                          //ImageFileNameStream = x.ImageFilePath != null ? Common.Library.GetFileByteStream(x.ImageFilePath, (int)Common.Library.FileType.Category) : string.Empty,
                        //                                      }).ToList();



                        //lstCats = (from x in lstCats
                        //           select new CategoryMasterEntity
                        //           {
                        //               CategoryID = x.CategoryID,
                        //               Categoryname = x.Categoryname,
                        //               ParentCategoryID = x.ParentCategoryID,
                        //               status = x.status,
                        //               ImageFileName = x.ImageFileName,
                        //               PromoID = x.PromoID,
                        //               LangID = x.LangID,
                        //               Priority = x.Priority,
                        //               UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //               ERPCategoryID = x.ERPCategoryID,
                        //               //ImageFileNameStream = x.ImageFileNameStream,
                        //               IsDownload = 0
                        //           }).ToList();

                        //objLoginResponse.lstcat = lstCats;
                        #endregion

                        #region Centric updated 
                        ICollection<CategoryMasterEntity> lstCats = dbml.CategoryMasters
                             .Where(x => x.UpdatedDate > objUserMasterEntity.UpdatedDate && x.UpdatedDate <= dtCurrentUTC).ToList()
                             .Select(x => new CategoryMasterEntity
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
                                 UpdateDate = FormattedDateTime(x.UpdatedDate),
                                 ERPCategoryID = x.ERPCategoryID.HasValue ? x.ERPCategoryID.Value : 0
                             })
                             .ToList();
                        objLoginResponse.lstcat = lstCats;

                        #endregion

                        #endregion

                        #region "Get Brands"

                        #region Previous Code
                        //List<BrandMasterEntity> lstBrands = (from x in dbml.BrandStyleMasters
                        //                                     where x.UpdatedDate > objUserMasterEntity.UpdatedDate
                        //                                     && x.UpdatedDate <= dtCurrentUTC
                        //                                     && x.IsBrand == true
                        //                                     orderby x.BrandIStyleID
                        //                                     select new BrandMasterEntity
                        //                                     {
                        //                                         BrandID = x.BrandIStyleID,
                        //                                         BrandName = x.BrandStyleName,
                        //                                         CategoryID = x.ParentID,
                        //                                         ImageFileName = x.ImageFilePath,
                        //                                         status = x.Status,
                        //                                         PromoID = x.PromoID,
                        //                                         LangID = x.LangID,
                        //                                         Priority = x.Priority,
                        //                                         UpdatedDate = x.UpdatedDate,
                        //                                         Description = x.Description,
                        //                                         IsDeleted = x.IsDeleted,
                        //                                         IsPopOrder = x.IsPopOrder,
                        //                                         SortOrder = x.SortOrder
                        //                                         //ImageFileNameStream = x.ImageFilePath != null ? Common.Library.GetFileByteStream(x.ImageFilePath, (int)Common.Library.FileType.BrandStyle) : string.Empty,
                        //                                     }).ToList();

                        //lstBrands = (from x in lstBrands
                        //             select new BrandMasterEntity
                        //             {
                        //                 BrandID = x.BrandID,
                        //                 BrandName = x.BrandName,
                        //                 CategoryID = x.CategoryID,
                        //                 ImageFileName = x.ImageFileName,
                        //                 status = x.status,
                        //                 PromoID = x.PromoID,
                        //                 LangID = x.LangID,
                        //                 Priority = x.Priority,
                        //                 UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                 IsDownload = 0,
                        //                 Description = x.Description,
                        //                 IsDeleted = x.IsDeleted,
                        //                 IsPopOrder = x.IsPopOrder,
                        //                 SortOrder = x.SortOrder
                        //                 //ImageFileNameStream = x.ImageFileNameStream
                        //             }).ToList();
                        //objLoginResponse.lstBrand = lstBrands;
                        #endregion

                        #region Centric Updated

                        var lstBrands = dbml.BrandStyleMasters.Where(x => x.UpdatedDate > objUserMasterEntity.UpdatedDate
                                                             && x.UpdatedDate <= dtCurrentUTC
                                                             && x.IsBrand == true).OrderBy(x => x.BrandIStyleID).ToList()
                                                             .Select(x =>
                                                             new BrandMasterEntity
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
                                                                 UpdateDate = FormattedDateTime(x.UpdatedDate),
                                                                 Description = x.Description,
                                                                 IsDeleted = x.IsDeleted,
                                                                 IsPopOrder = x.IsPopOrder,
                                                                 SortOrder = x.SortOrder
                                                             }).ToList();
                        objLoginResponse.lstBrand = lstBrands;
                        #endregion

                        #endregion

                        #region "Get Styles"

                        #region Previous Code
                        //List<BrandMasterEntity> lstStyles = (from x in dbml.StyleMasters
                        //                                     where x.UpdatedDate > objUserMasterEntity.UpdatedDate
                        //                                     && x.UpdatedDate <= dtCurrentUTC
                        //                                     orderby x.StyleID
                        //                                     select new BrandMasterEntity
                        //                                     {
                        //                                         BrandID = x.StyleID,
                        //                                         BrandName = x.StyleName,
                        //                                         CategoryID = x.ParentID,
                        //                                         //ImageFileName = x.ImageFileName,
                        //                                         status = x.Status,
                        //                                         PromoID = x.PromoID,
                        //                                         LangID = x.LangID,
                        //                                         Priority = x.Priority,
                        //                                         UpdatedDate = x.UpdatedDate
                        //                                     }).ToList();

                        //lstStyles = (from x in lstStyles
                        //             select new BrandMasterEntity
                        //             {
                        //                 StyleID = x.BrandID,
                        //                 StyleName = x.BrandName,
                        //                 CategoryID = x.CategoryID,
                        //                 //ImageFileName = x.ImageFileName,
                        //                 status = x.status,
                        //                 PromoID = x.PromoID,
                        //                 LangID = x.LangID,
                        //                 Priority = x.Priority,
                        //                 UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                        //             }).ToList();

                        //objLoginResponse.lstStyle = lstStyles;
                        #endregion

                        #region Centric Update
                        var lstStyles = dbml.StyleMasters.Where(x => x.UpdatedDate > objUserMasterEntity.UpdatedDate
                                                             && x.UpdatedDate <= dtCurrentUTC)
                                                            .OrderBy(x => x.StyleID).ToList()
                                                            .Select(x => new BrandMasterEntity
                                                            {
                                                                StyleID = x.StyleID,
                                                                StyleName = x.StyleName,
                                                                BrandID = x.StyleID,
                                                                BrandName = x.StyleName,
                                                                CategoryID = x.ParentID,
                                                                status = x.Status,
                                                                PromoID = x.PromoID,
                                                                LangID = x.LangID,
                                                                Priority = x.Priority,
                                                                UpdatedDate = x.UpdatedDate,
                                                                UpdateDate = FormattedSQLLiteDateTime(x.UpdatedDate)
                                                            }).ToList();
                        objLoginResponse.lstStyle = lstStyles;
                        #endregion

                        #endregion

                        #region "Get Products"

                        #region Previous Code
                        //List<ProductMasterEntity> lstProducts = (from pro in dbml.GetProductsRoleWise(objUserMaster.TerritoryID, objUserMaster.RoleID, false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1)
                        //                                         select new ProductMasterEntity
                        //                                         {
                        //                                             ProductID = pro.ProductID,
                        //                                             ProductName = pro.ProductName,
                        //                                             CreatedDate = pro.CreatedDate,
                        //                                             Description = pro.Description,
                        //                                             //DistributionRecordedDate = pro.DistributionRecordedDate,
                        //                                             ImportedFrom = pro.ImportedFrom,
                        //                                             IsPromotional = pro.IsPromotional,
                        //                                             Price = pro.Price,
                        //                                             status = pro.Status,
                        //                                             UpdatedDate = pro.UpdatedDate,
                        //                                             LangID = pro.LangID,
                        //                                             StyleID = pro.StyleID,
                        //                                             BrandID = pro.BrandID,
                        //                                             CatID = pro.CatID,
                        //                                             IsTobbacoProduct = pro.IsTobbacoProduct,
                        //                                             UOM = pro.UOM,
                        //                                             IsDeleted = pro.IsDeleted ? 1 : 0,
                        //                                             SRCHoneySellable = Convert.ToBoolean(pro.SRCHoneySellable),
                        //                                             SRCHoneyReturnable = Convert.ToBoolean(pro.SRCHoneyReturnable),
                        //                                             SRCCanIOrder = Convert.ToBoolean(pro.SRCCanIOrder)
                        //                                         }).ToList();
                        //                        lstProducts = (from pro in lstProducts
                        //               select new ProductMasterEntity
                        //               {
                        //                   ProductID = pro.ProductID,
                        //                   ProductName = pro.ProductName,
                        //                   CreatedDateTime = pro.CreatedDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                   Description = pro.Description,
                        //                   ImportedFrom = pro.ImportedFrom,
                        //                   IsPromotional = pro.IsPromotional,
                        //                   Price = pro.Price,
                        //                   status = pro.status,
                        //                   UpdateDate = pro.UpdatedDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                   LangID = pro.LangID,
                        //                   StyleID = pro.StyleID,
                        //                   BrandID = pro.BrandID,
                        //                   CatID = pro.CatID,
                        //                   IsTobbacoProduct = pro.IsTobbacoProduct,
                        //                   UOM = pro.UOM != null ? pro.UOM : string.Empty,
                        //                   IsDeleted = pro.IsDeleted,
                        //                   SRCHoneyReturnable = pro.SRCHoneyReturnable,
                        //                   SRCHoneySellable = pro.SRCHoneySellable,
                        //                   SRCCanIOrder = pro.SRCCanIOrder
                        //               }).ToList();

                        //objLoginResponse.lstProduct = lstProducts;
                        #endregion

                        #region Centric updated
                        ICollection<ProductMasterEntity> lstProducts = dbml.GetProductsRoleWise(objUserMaster.TerritoryID, objUserMaster.RoleID, false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1).ToList()
                            .Select(pro => new ProductMasterEntity
                            {
                                ProductID = pro.ProductID,
                                ProductName = pro.ProductName,
                                CreatedDate = pro.CreatedDate,
                                CreatedDateTime = FormattedDateTime(pro.CreatedDate),
                                Description = pro.Description,
                                //DistributionRecordedDate = pro.DistributionRecordedDate,
                                ImportedFrom = pro.ImportedFrom,
                                IsPromotional = pro.IsPromotional,
                                Price = pro.Price,
                                status = pro.Status,
                                UpdatedDate = pro.UpdatedDate,
                                UpdateDate = FormattedDateTime(pro.UpdatedDate),
                                LangID = pro.LangID,
                                StyleID = pro.StyleID,
                                BrandID = pro.BrandID,
                                CatID = pro.CatID,
                                IsTobbacoProduct = pro.IsTobbacoProduct,
                                UOM = pro.UOM != null ? pro.UOM : string.Empty,
                                IsDeleted = pro.IsDeleted ? 1 : 0,
                                SRCHoneySellable = pro.SRCHoneySellable.HasValue ? pro.SRCHoneySellable.Value : false,
                                SRCHoneyReturnable = pro.SRCHoneyReturnable.HasValue ? pro.SRCHoneyReturnable.Value : false,
                                SRCCanIOrder = pro.SRCCanIOrder.HasValue ? pro.SRCCanIOrder.Value : false,
                                CustomerID = pro.CustomerID
                            })
                            .ToList();
                        objLoginResponse.lstProduct = lstProducts;
                        #endregion

                        #endregion

                        #region "Get Products Documents"
                        ICollection<ProductDocumentConcateEntity> lstProductDocuments = (from producument in dbml.GetProductAddionalDocumentLogin(objUserMaster.TerritoryID, objUserMaster.RoleID, false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1)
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
                                                                                             Status = producument.Status,
                                                                                             IsDownload = 0
                                                                                         }).ToList();

                        objLoginResponse.lstProductDocument = lstProductDocuments;
                        #endregion

                        #region "Category Products"
                        ICollection<CategoryProductEntity> lstCategoryProduct = new List<CategoryProductEntity>();
                        objLoginResponse.lstProductCategory = lstCategoryProduct;
                        #endregion

                        #region "Get Roles"

                        #region Previous Code
                        //var lstRoles = (from role in dbml.RoleMasters
                        //                where role.UpdatedDate > objUserMasterEntity.UpdatedDate
                        //                && role.UpdatedDate <= dtCurrentUTC
                        //                select new
                        //                {
                        //                    RoleID = role.RoleID,
                        //                    RoleName = role.RoleName,
                        //                    UpdatedDate = role.UpdatedDate
                        //                }).ToList();

                        //objLoginResponse.lstRole = (from role in lstRoles
                        //                            select new RoleMasterEntity
                        //                            {
                        //                                RoleID = role.RoleID,
                        //                                RoleName = role.RoleName,
                        //                                Updateddate = role.UpdatedDate.HasValue ? role.UpdatedDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : ""
                        //                            }).ToList();
                        #endregion

                        #region Centric updated
                        var lstRoles = dbml.RoleMasters.Where(role =>
                                         role.UpdatedDate > objUserMasterEntity.UpdatedDate
                                        && role.UpdatedDate <= dtCurrentUTC).ToList()
                            .Select(role => new RoleMasterEntity
                            {
                                RoleID = role.RoleID,
                                RoleName = role.RoleName,
                                Updateddate = role.UpdatedDate.HasValue ? FormattedSQLLiteDateTime(role.UpdatedDate.Value) : ""
                            }).ToList();
                        objLoginResponse.lstRole = lstRoles;

                        #endregion

                        #endregion

                        #region "Record Resource Type"

                        #region Previous Code
                        //List<RecordResourceTypeEntity> lstRecordResourType = (from x in dbml.RecordResourceTypes
                        //                                                      where x.UpdateDate > objUserMasterEntity.UpdatedDate
                        //                                                      && x.UpdateDate <= dtCurrentUTC
                        //                                                      select new RecordResourceTypeEntity
                        //                                                      {
                        //                                                          ResourceTypeID = x.ResourceTypeID,
                        //                                                          ResourceName = x.ResourceName,
                        //                                                          Updatedate = x.UpdateDate
                        //                                                      }).ToList();


                        //lstRecordResourType = (from x in lstRecordResourType
                        //                       select new RecordResourceTypeEntity
                        //                       {
                        //                           ResourceTypeID = x.ResourceTypeID,
                        //                           ResourceName = x.ResourceName,
                        //                           Updateddate = x.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                        //                       }).ToList();

                        //objLoginResponse.lstResourceType = lstRecordResourType;
                        #endregion

                        #region Centric Update
                        var lstRecordResourType = dbml.RecordResourceTypes
                            .Where(x => x.UpdateDate > objUserMasterEntity.UpdatedDate && x.UpdateDate <= dtCurrentUTC).ToList()
                            .Select(x => new RecordResourceTypeEntity
                            {
                                ResourceTypeID = x.ResourceTypeID,
                                ResourceName = x.ResourceName,
                                Updatedate = x.UpdateDate,
                                Updateddate = FormattedDateTime(x.UpdateDate)
                            }).ToList();
                        objLoginResponse.lstResourceType = lstRecordResourType;

                        #endregion

                        #endregion

                        #region "State Master"

                        #region Previous Code
                        //List<StateMasterEntity> lstStates = (from x in dbml.StateMasters
                        //                                     where x.UpdateDate > objUserMasterEntity.UpdatedDate
                        //                                      && x.UpdateDate <= dtCurrentUTC
                        //                                     select new StateMasterEntity
                        //                                     {
                        //                                         StateID = x.StateID,
                        //                                         StateName = x.StateCode,
                        //                                         CustomStatement = x.TaxStatement,
                        //                                         Updatedate = x.UpdateDate
                        //                                     }).ToList();

                        //lstStates = (from x in lstStates
                        //             select new StateMasterEntity
                        //             {
                        //                 StateID = x.StateID,
                        //                 StateName = x.StateName,
                        //                 CustomStatement = x.CustomStatement,
                        //                 Updateddate = x.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                        //             }).ToList();

                        //objLoginResponse.lstState = lstStates;
                        #endregion

                        #region Centric Update
                        var lstStates = dbml.StateMasters.Where(x => x.UpdateDate > objUserMasterEntity.UpdatedDate
                                                              && x.UpdateDate <= dtCurrentUTC).ToList()
                            .Select(x => new StateMasterEntity
                            {
                                StateID = x.StateID,
                                StateName = x.StateCode,
                                CustomStatement = x.TaxStatement,
                                Updatedate = x.UpdateDate,
                                Updateddate = FormattedSQLLiteDateTime(x.UpdateDate)
                            }).ToList();
                        objLoginResponse.lstState = lstStates;

                        #endregion

                        #endregion

                        #region "City Master"

                        #region Previous Code
                        //List<CityMasterEntity> lstCity = (from x in dbml.CityMasters
                        //                                  where x.UpdateDate > objUserMasterEntity.UpdatedDate
                        //                                  && x.UpdateDate <= dtCurrentUTC
                        //                                  select new CityMasterEntity
                        //                                  {
                        //                                      CityID = x.CityID,
                        //                                      CityName = x.CityName,
                        //                                      StateID = x.StateID,
                        //                                      Updatedate = x.UpdateDate
                        //                                  }).ToList();

                        //lstCity = (from x in lstCity
                        //           select new CityMasterEntity
                        //           {
                        //               CityID = x.CityID,
                        //               CityName = x.CityName,
                        //               StateID = x.StateID,
                        //               Updateddate = x.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                        //           }).ToList();

                        //objLoginResponse.lstCity = lstCity;
                        #endregion

                        #region Centric update
                        var lstCity = dbml.CityMasters.Where(x => x.UpdateDate > objUserMasterEntity.UpdatedDate
                                                          && x.UpdateDate <= dtCurrentUTC).ToList()
                            .Select(x => new CityMasterEntity
                            {
                                CityID = x.CityID,
                                CityName = x.CityName,
                                StateID = x.StateID,
                                Updatedate = x.UpdateDate,
                                Updateddate = FormattedSQLLiteDateTime(x.UpdateDate)
                            }).ToList();
                        objLoginResponse.lstCity = lstCity;

                        #endregion

                        #endregion

                        #region "Get Zones"
                        var lstZone = dbml.ZoneMasters.Where(x => x.UpdateDate > objUserMasterEntity.UpdatedDate
                                                          && x.UpdateDate <= dtCurrentUTC).ToList()
                            .Select(x => new ZoneMasterEntity
                            {
                                ZoneID = x.ZoneID,
                                ZoneName = x.ZoneName,
                                UpdateDate = x.UpdateDate,
                                UpdatedDate = FormattedSQLLiteDateTime(x.UpdateDate),
                                AVPID = x.AVPID,
                                IsActive = x.IsActive ? 1 : 0,
                                IsDeleted = x.IsDeleted ? 1 : 0
                            }).ToList();
                        objLoginResponse.lstZone = lstZone;
                        #endregion

                        #region "Map Classification"
                        var lstMapClassification = dbml.MapClassifications
                            .Where(x => x.UpdatedDate > objUserMasterEntity.UpdatedDate && x.UpdatedDate <= dtCurrentUTC).ToList()
                            .Select(x => new MapClassificationEntity
                            {
                                Id = x.Id,
                                AccountClassificationId = x.AccountClassificationId,
                                IsActive = x.IsActive ? 1 : 0,
                                DisplayOrder = x.DisplayOrder,
                                UpdatedDate = FormattedSQLLiteDateTime(x.UpdatedDate),
                                MapPinImageName = x.MapPinImageName,
                                HexColorCode = x.HexColorCode
                            }).ToList();
                        objLoginResponse.lstMapClassification = lstMapClassification;
                        #endregion

                        #region "Get Regions"

                        #region Previous Code
                        objLoginResponse.ErrorMsg = string.Empty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        //List<RegionMasterEntity> lstRegions = (from x in dbml.RegionMasters
                        //                                       where x.UpdateDate > objUserMasterEntity.UpdatedDate
                        //                                       && x.UpdateDate <= dtCurrentUTC
                        //                                       select new RegionMasterEntity
                        //                                       {
                        //                                           RegionID = x.RegionID,
                        //                                           RegionName = x.Regioname,
                        //                                           ZoneID = x.ZoneID,
                        //                                           Updatedate = x.UpdateDate
                        //                                       }).ToList();

                        //lstRegions = (from x in lstRegions
                        //              select new RegionMasterEntity
                        //              {
                        //                  RegionID = x.RegionID,
                        //                  RegionName = x.RegionName,
                        //                  ZoneID = x.ZoneID,
                        //                  Updateddate = x.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                        //              }).ToList();

                        //objLoginResponse.lstRegion = lstRegions;
                        #endregion

                        #region Centric update
                        var lstRegions = dbml.RegionMasters
                            .Where(x => x.UpdateDate > objUserMasterEntity.UpdatedDate && x.UpdateDate <= dtCurrentUTC).ToList()
                            .Select(x => new RegionMasterEntity
                            {
                                RegionID = x.RegionID,
                                RegionName = x.Regioname,
                                ZoneID = x.ZoneID,
                                Updatedate = x.UpdateDate,
                                Updateddate = FormattedSQLLiteDateTime(x.UpdateDate)
                            }).ToList();
                        objLoginResponse.lstRegion = lstRegions;
                        #endregion

                        #endregion

                        #region "Territory Master"
                        var lstTerritory = dbml.TerritoryMasters
                            .Where(x => x.UpdateDate > objUserMasterEntity.UpdatedDate && x.UpdateDate <= dtCurrentUTC).ToList()
                            .Select(x => new TerritoryMasterEntity
                            {
                                TerritoryID = x.TerritoryID,
                                TerritoryName = x.TerritoryName,
                                RegionID = x.RegionID,
                                UpdateDate = x.UpdateDate,
                                UpdatedDate = FormattedSQLLiteDateTime(x.UpdateDate),
                                BDID = x.BDID,
                                IsActive = x.IsActive ? 1 : 0,
                                IsDeleted = x.IsDeleted ? 1 : 0
                            }).ToList();
                        objLoginResponse.lstTerritoty = lstTerritory;
                        #endregion

                        #region "AVP Master"
                        var lstAVPMaster = dbml.AVPMasters
                            .Where(x => x.UpdateDate > objUserMasterEntity.UpdatedDate && x.UpdateDate <= dtCurrentUTC).ToList()
                            .Select(x => new AVPMasterEntity
                            {
                                AVPID = x.AVPID,
                                AVPName = x.AVPName,
                                UpdateDate = FormattedSQLLiteDateTime(x.UpdateDate),
                                IsActive = x.IsActive ? 1 : 0,
                                IsDeleted = x.IsDeleted ? 1 : 0
                            }).ToList();
                        objLoginResponse.lstAVPMaster = lstAVPMaster;
                        #endregion

                        #region "BD Master"
                        var lstBDMaster = dbml.BDMasters
                            .Where(x => x.UpdateDate > objUserMasterEntity.UpdatedDate && x.UpdateDate <= dtCurrentUTC).ToList()
                            .Select(x => new BDMasterEntity
                            {
                                BDID = x.BDID,
                                BDName = x.BDName,
                                UpdateDate = FormattedSQLLiteDateTime(x.UpdateDate),
                                Approver = x.Approver ? 1 : 0,
                                IsActive = x.IsActive ? 1 : 0,
                                IsDeleted = x.IsDeleted ? 1 : 0
                            }).ToList();
                        objLoginResponse.lstBDMaster = lstBDMaster;
                        #endregion

                        #region Get Customers
                        ICollection<CustomerMasterEntity> lstCustomer = null;
                        try
                        {
                            #region "Previous Code"
                            //lstCustomer = (from cust in dbml.GetCustomerData(objUserMaster.UserID, objUserMaster.RoleID, false, null, null, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC)
                            //               select new CustomerMasterEntity
                            //               {
                            //                   CustomerID = cust.CustomerID,
                            //                   CustomerName = cust.CustomerName,
                            //                   AccountType = cust.AccountType,
                            //                   DistributorID = cust.CustomerDistConcate,
                            //                   AccountResponsibility = cust.AccountResponsibility,
                            //                   Fax = cust.Fax,
                            //                   Phone = cust.Phone,
                            //                   EmailID = cust.EmailID,
                            //                   Team = cust.Team,
                            //                   TerritoryID = cust.TerritoryID,
                            //                   Broker = cust.Broker,
                            //                   AssociatedInternalSalesGuy = cust.AssociatedInternalSalesGuy != null ? cust.AssociatedInternalSalesGuy : string.Empty,
                            //                   AssignUserId = cust.AssignUserId != null ? cust.AssignUserId : string.Empty,
                            //                   StoreCount = cust.StoreCount,
                            //                   SupplyChainID = cust.SupplyChainID,
                            //                   ManagerName = cust.ManagerName,
                            //                   NoteDescription = cust.GeneralComments,
                            //                   DeviceCustomerID = cust.DeviceCustomerID,
                            //                   PhysicalAddress = cust.PhysicalAddress,
                            //                   PhysicalAddressCityID = cust.PhysicalAddressCity,
                            //                   PhysicalAddressStateID = cust.PhysicalAddressStateID,
                            //                   PhysicalAddressZipCode = cust.PhysicalAddressZipCode,
                            //                   MailingAddress = cust.MailingAddress,
                            //                   MailingAddressCityID = cust.MailingAddressCity,
                            //                   MailingAddressStateID = cust.MailingAddressStateID,
                            //                   MailingAddressZipCode = cust.MailingAddressZipCode,
                            //                   ShippingAddress = cust.ShippingAddress,
                            //                   ShippingAddressCityID = cust.ShippingAddressCity,
                            //                   ShippingAddressStateID = cust.ShippingAddressStateID,
                            //                   ShippingAddressZipCode = cust.ShippingAddressZipCode,
                            //                   CreateDate = cust.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                            //                   CreatedBy = cust.CreatedBy,
                            //                   Updatedate = cust.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                            //                   UpdatedBy = cust.UpdatedBy,
                            //                   ZoneID = cust.ZoneID,
                            //                   RegionID = cust.RegionID,
                            //                   IsCreatePermanent = cust.isCreatePermanent,
                            //                   CustomerNumber = cust.CustomerNumber == null ? "" : Convert.ToString(cust.CustomerNumber).Trim(),
                            //                   AccountClassification = cust.AccountClassification != null ? cust.AccountClassification.Value : 0,
                            //                   ranking = cust.ranking,
                            //                   deleted = cust.IsDeleted,
                            //                   Buyer = cust.Buyer,
                            //                   Longitude = cust.Longitude,
                            //                   Latitude = cust.Latitude,
                            //                   YTDCurrentYear = cust.YTDCurrentYear,
                            //                   YTDLastYear = cust.YTDLastYear,
                            //                   YTDCasesCurrentYear = cust.YTDCasesCurrentYear,
                            //                   YTDCasesLastYear = cust.YTDCasesLastYear,
                            //                   VarianceYTD = cust.VarianceYTD,
                            //                   VarianceMTD = cust.VarianceMTD,
                            //                   IsExported = true,
                            //                   StateTobaccoLicense = cust.StateTobaccoLicense,
                            //                   RetailerLicense = cust.RetailerLicense,
                            //                   RetailerSalesTaxCertificate = cust.RetailerSalesTaxCertificate,
                            //                   TaxStatement = cust.TaxStatement,
                            //                   ContactName = cust.ContactName,
                            //                   ContactEmail = cust.ContactEmail,
                            //                   ContactPhone = cust.ContactPhone,
                            //                   ContactRole = cust.ContactRole,
                            //                   Cslyr = cust.Cslyr,
                            //                   Target = cust.Target,
                            //                   Csytd = cust.Csytd,
                            //                   CSNeeded = cust.CSNeeded,
                            //                   EarnedPoints = cust.EarnedPoints,
                            //                   BonusPoints = cust.BonusPoints,
                            //                   Qualified = cust.Qualified,
                            //                   NetPoints = cust.NetPoints,
                            //                   NeededPoint = cust.NeededPoint,
                            //                   BuyType = cust.BuyType,
                            //                   TradeType = cust.TradeType,
                            //                   TravelYear = cust.TravelYear,
                            //                   KeyAccountManagerName = cust.KeyAccountMngr,
                            //                   VripOrTravel = SetVripOrTravel(cust.AccountType, cust.Cslyr, cust.Target, cust.Csytd, cust.CSNeeded, cust.EarnedPoints, cust.BonusPoints, cust.NetPoints, cust.NeededPoint),
                            //                   VripYear = cust.VripYear,
                            //                   IsParent = cust.isParent,
                            //                   Parent = cust.Parent,
                            //                   Awards = cust.Awards,
                            //                   Next = cust.Next,
                            //                   City = cust.City,
                            //                   State = cust.State,
                            //                   Rebate = cust.Rebate,
                            //                   //Payer = cust.Payer,
                            //                   PayerName = cust.PayerName,
                            //                   ParentName = cust.ParentName,
                            //                   LastCallActivityDate = cust.Calldate

                            //               }).ToList();
                            #endregion

                            lstCustomer = (from cust in dbml.GetCustomerData(objUserMaster.UserID, objUserMaster.RoleID, false, null, null, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC, objUserMasterEntity.OldTerritoryid).ToList()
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
                                               AssociatedInternalSalesGuy = cust.AssociatedInternalSalesGuy != null
                                               ? cust.AssociatedInternalSalesGuy : string.Empty,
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
                                               CreateDate = FormattedDateTime(cust.CreatedDate),
                                               CreatedBy = cust.CreatedBy,
                                               Updatedate = FormattedDateTime(cust.UpdatedDate),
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
                                               IsExported = true,
                                               StateTobaccoLicense = cust.StateTobaccoLicense,
                                               RetailerLicense = cust.RetailerLicense,
                                               RetailerSalesTaxCertificate = cust.RetailerSalesTaxCertificate,
                                               TaxStatement = cust.TaxStatement,
                                               ContactName = cust.ContactName,
                                               ContactEmail = cust.ContactEmail,
                                               ContactPhone = cust.ContactPhone,
                                               ContactRole = cust.ContactRole,
                                               Cslyr = cust.Cslyr,
                                               Target = cust.Target,
                                               Csytd = cust.Csytd,
                                               CSNeeded = cust.CSNeeded,
                                               EarnedPoints = cust.EarnedPoints,
                                               BonusPoints = cust.BonusPoints,
                                               Qualified = cust.Qualified,
                                               NetPoints = cust.NetPoints,
                                               NeededPoint = cust.NeededPoint,
                                               BuyType = cust.BuyType,
                                               TradeType = cust.TradeType,
                                               TravelYear = cust.TravelYear,
                                               KeyAccountManagerName = cust.KeyAccountMngr,
                                               VripOrTravel = SetVripOrTravel(cust.AccountType,
                                               cust.Cslyr, cust.Target, cust.Csytd, cust.CSNeeded,
                                               cust.EarnedPoints, cust.BonusPoints, cust.NetPoints,
                                               cust.NeededPoint),
                                               VripYear = cust.VripYear,
                                               IsParent = cust.isParent,
                                               Parent = cust.Parent,
                                               Awards = cust.Awards,
                                               Next = cust.Next,
                                               City = cust.City,
                                               State = cust.State,
                                               Rebate = cust.Rebate,
                                               //Payer = cust.Payer,
                                               PayerName = cust.PayerName,
                                               ParentName = cust.ParentName,
                                               LastCallActivityDate = FormattedDateTime(cust.CallDate),
                                               ActivityComment = cust.ActivityComment,
                                               ActivityCreator = cust.ActivityCreator,
                                               IsAssociatedCustomer = cust.IsAssociatedCustomer,
                                               OrderDeliveryWeekDays = cust.OrderDeliveryWeekDays
                                           }).ToList();
                            objLoginResponse.lstCustomer = lstCustomer;
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.Message);
                                objAuditLogin.VersionNumber = "Customer data";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }
                        #endregion

                        #region "Customer Additional Document"
                        ICollection<CustomerDocumentEntity> CustomerDocs = null;
                        try
                        {
                            CustomerDocs = (from custdoc in dbml.GetCustomerDocsLogin(objUserMaster.UserID, objUserMaster.RoleID, false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1, objUserMasterEntity.OldTerritoryid)
                                            select new CustomerDocumentEntity
                                            {
                                                CustomerID = custdoc.CustomerID,
                                                CustomerDocumentName = custdoc.CustomerDocumentPath,
                                                ResponseCreateDateTime = FormattedDateTime(custdoc.CreateDateTime),
                                                ResponseUpdateDateTime = FormattedDateTime(custdoc.UpdateDateTime),
                                                CustomerDocumentID = custdoc.CustomerDocumentID,
                                                OriginalFileName = custdoc.OriginalFileName,
                                                DocumentType = custdoc.DocumentType,
                                                DeviceDocumentID = custdoc.DeviceDocumentID,
                                                Description = custdoc.Description,
                                                IsDelete = custdoc.IsDelete ? "1" : "0",
                                                IsDownload = 0,
                                                IsPublishedToChild = custdoc.IsPublishedToChild ? "1" : "0"
                                            }).ToList();

                            objLoginResponse.lstCustomerDocs = CustomerDocs;
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.Message);
                                objAuditLogin.VersionNumber = "CustomerDocument";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }
                        #endregion

                        #region "Contacts"
                        ICollection<ContactMasterEntity> lstContact = (from cont in dbml.GetContactData(objUserMaster.UserID, objUserMaster.RoleID, false, null, null, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC).ToList()
                                                                       select new ContactMasterEntity
                                                                       {
                                                                           ContactID = cont.ContactID,
                                                                           DeviceContactID = string.IsNullOrEmpty(cont.DeviceContactID) ? cont.CustomerID.ToString() : cont.DeviceContactID,
                                                                           DeviceCustomerID = cont.DeviceCustomerID,
                                                                           CustomerID = cont.CustomerID,
                                                                           ContactName = cont.ContactName,
                                                                           ContactRole = cont.ContactRole,
                                                                           ContactPhone = cont.ContactPhone,
                                                                           ContactEmail = cont.ContactEmail,
                                                                           ContactFax = cont.ContactFax,
                                                                           CreateDateTime = cont.CreatedDate,
                                                                           CreateDate = FormattedDateTime(cont.CreatedDate),
                                                                           CreatedBy = cont.CreatedBy,
                                                                           UpdateDateTime = cont.UpdatedDate,
                                                                           Updatedate = FormattedDateTime(cont.UpdatedDate),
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

                        objLoginResponse.lstContact = lstContact;
                        #endregion

                        #region Commented Code
                        ////TODO-Merge
                        //#region CustomerDistributors
                        //List<CustomerDistributorEntity> lstCustomerDistributors = (from dist in dbml.GetCustomerDistributorData(objUserMaster.UserID, objUserMaster.RoleID, false, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC)
                        //                                                           select new CustomerDistributorEntity
                        //                                                           {
                        //                                                               DeviceCustomerID = dist.DeviceCustomerID,
                        //                                                               DeviceDistributorID = dist.DeviceDistributorID,
                        //                                                               CreateDateTime = dist.CreatedDate,
                        //                                                               CreatedBy = dist.CreatedBy,
                        //                                                               UpdateDateTime = dist.UpdatedDate,
                        //                                                               UpdatedBy = dist.UpdatedBy,
                        //                                                               IsDeleted = dist.IsDeleted,
                        //                                                               IsExported = true
                        //                                                           }).ToList();

                        //lstCustomerDistributors = (from dist in lstCustomerDistributors
                        //                           select new CustomerDistributorEntity
                        //                           {
                        //                               DeviceCustomerID = dist.DeviceCustomerID,
                        //                               DeviceDistributorID = dist.DeviceDistributorID,
                        //                               CreateDate = dist.CreateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                               CreatedBy = dist.CreatedBy,
                        //                               Updatedate = dist.UpdateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                               UpdatedBy = dist.UpdatedBy,
                        //                               IsDeleted = dist.IsDeleted,
                        //                               IsExported = true
                        //                           }).ToList();

                        //objLoginResponse.lstCustomerDistributors = lstCustomerDistributors;
                        //#endregion
                        #endregion

                        #region "Orders"
                        ICollection<OrderMasterEntity> lstOrderMasters = (from order in dbml.GetCustomerOrdersForUser(objUserMaster.UserID, objUserMaster.RoleID, false, dt2yrsAgo, dtCurrentUTC, null, null, parameter1, objUserMasterEntity.OldTerritoryid).ToList()
                                                                          select new OrderMasterEntity
                                                                          {
                                                                              OrderID = order.OrderID,
                                                                              CustomerID = order.CustomerID,
                                                                              CustomerDistributorID = order.CustomerDistributorID.HasValue ? order.CustomerDistributorID.Value : 0,
                                                                              CreatedBy = order.CreatedBy,
                                                                              CreateDate = FormattedDateTime(order.CreatedDate),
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
                                                                              PrebookShipDate = FormattedDateTime(order.PrebookShipDate),
                                                                              RepublicSalesRepository = order.RepublicSalesRepository,
                                                                              RetailerLicense = order.RetailerLicense,
                                                                              RetailerSalesTaxCertificate = order.RetailerSalesTaxCertificate,
                                                                              SalesType = order.SalesType,
                                                                              UpdatedBy = order.UpdatedBy.Value,
                                                                              UpdateDate = FormattedDateTime(order.UpdatedDate),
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
                                                                              OrderDate = FormattedDateTime(order.OrderDate),
                                                                              GrandTotal = order.GrandTotal != decimal.Zero ? order.GrandTotal.ToString("0.00") : "0.00",
                                                                              OrderStateID = order.OrderStateId,
                                                                              PurchaseOrderNumber = order.PurchaseOrderNumber != null ? order.PurchaseOrderNumber : string.Empty,
                                                                              PrintName = order.PrintName != null ? order.PrintName : string.Empty,
                                                                              IsVoided = order.IsVoided ? 1 : 0,
                                                                              IsDownload = 0,
                                                                              IsExported = 1,
                                                                              TransactionId = order.TransactionId,
                                                                              TransactionStatus = order.TransactionStatus,
                                                                              TenderID = order.TenderID,
                                                                              AuthResultCode = order.AuthResultCode,
                                                                              ReceiptNumber = order.ReceiptNumber,
                                                                              CreatedAt = FormattedDateTime(order.CreatedAt),
                                                                              CardBrand = order.CardBrand,
                                                                              CCLastFourDigit = order.CCLastFourDigit,
                                                                              ShippingCompany = order.ShippingCompany,
                                                                              TrackingNumber = order.TrackingNumber,
                                                                              TrackingURL = order.TrackingURL,
                                                                              RetailDistributorNumber = order.RetailDistributorNumber
                                                                          }).ToList();
                        objLoginResponse.lstOrders = lstOrderMasters;
                        #endregion

                        #region "Order Details"
                        ICollection<OrderDetailsEntity> lstOrderDetails = (from orderDetail in dbml.GetCustomerOrdersDetailsForUser(objUserMaster.UserID, objUserMaster.RoleID, false, dt2yrsAgo, dtCurrentUTC, null, null, parameter1, objUserMasterEntity.OldTerritoryid).ToList()
                                                                           select new OrderDetailsEntity
                                                                           {
                                                                               BrandIStyleID = orderDetail.BrandIStyleID,
                                                                               CategoryID = orderDetail.CategoryID,
                                                                               CreateDate = FormattedDateTime(orderDetail.CreatedDate),
                                                                               OrderDetailID = orderDetail.OrderDetailID,
                                                                               OrderId = orderDetail.OrderId,
                                                                               Price = orderDetail.Price == null ? 0 : orderDetail.Price.Value,
                                                                               ProductID = orderDetail.ProductID,
                                                                               Quantity = orderDetail.Quantity,
                                                                               UpdateDate = FormattedDateTime(orderDetail.UpdatedDate),
                                                                               DeviceOrderId = orderDetail.DeviceOrderID,
                                                                               StyleID = orderDetail.StyleID,
                                                                               Units = orderDetail.Units.GetNullToEmpty(),
                                                                               CreditRequest = orderDetail.CreditRequest
                                                                           }).ToList();
                        objLoginResponse.lstOrdersDetails = lstOrderDetails;
                        #endregion

                        #region "Get Call Activity"

                        ICollection<CallActivityEntity> lstCallActivity = null;
                        try
                        {

                            lstCallActivity = (from callactivity in dbml.GetCallActivityLogin(objUserMaster.UserID, objUserMaster.RoleID, false, dt2yrsAgo, dtCurrentUTC, null, null, parameter1, objUserMasterEntity.OldTerritoryid).ToList()
                                               select new CallActivityEntity
                                               {
                                                   ActivityType = callactivity.ActivityType,
                                                   CallActivityID = callactivity.CallActivityId,
                                                   CallDateTime = callactivity.CallDate,
                                                   CallDate = FormattedDateTime(callactivity.CallDate),
                                                   Comments = callactivity.Comments,
                                                   CreateDateTime = callactivity.CreateDate,
                                                   CreateDate = FormattedDateTime(callactivity.CreateDate),
                                                   CustomerID = callactivity.CustomerID,
                                                   Objective = callactivity.Objective,
                                                   Result = callactivity.Result,
                                                   UserID = callactivity.UserId,
                                                   UpdateDateTime = callactivity.UpdateDate,
                                                   UpdateDate = FormattedDateTime(callactivity.UpdateDate),
                                                   DeviceOrderID = string.IsNullOrEmpty(callactivity.DeviceOrderid) ? "" : callactivity.DeviceOrderid,
                                                   GratisProductUsed = callactivity.GratisProductUsed,
                                                   IsDeleted = callactivity.IsDeleted,
                                                   DeviceCallActivityID = string.IsNullOrEmpty(callactivity.DeviceCallActivityID) ? "" : callactivity.DeviceCallActivityID,
                                                   CustomerDeviceId = string.IsNullOrEmpty(callactivity.DeviceCustomerID) ? "" : callactivity.DeviceCustomerID,
                                                   Hours = callactivity.Hours,
                                                   TerritoryId = callactivity.TerritoryId,
                                                   TerritoryName = callactivity.TerritoryName,
                                                   IsVoided = callactivity.IsVoided ? 1 : 0,
                                                   WholesaleInvoiceFilePath = string.IsNullOrEmpty(callactivity.WholesaleInvoiceFilePath) ? "" : callactivity.WholesaleInvoiceFilePath,
                                                   IsDownload = 0,
                                                   Amount = callactivity.Amount.HasValue ? Convert.ToDecimal(callactivity.Amount) : 0,
                                                   ConsumerActivationEngagement = callactivity?.ConsumerActivationEngagement,
                                                   MarketsVisited = callactivity?.MarketsVisited,
                                                   CallsMadeVsGoal = callactivity?.CallsMadeVsGoal,
                                                   NewCustomerAcquisitions = callactivity?.NewCustomerAcquisitions,
                                                   KeyWinsSummary = callactivity?.KeyWinsSummary,
                                                   ChallengesAndFeedback = callactivity?.ChallengesAndFeedback,
                                                   NextCyclePlan = callactivity?.NextCyclePlan,
                                                   NextWeekPlan = callactivity?.NextWeekPlan
                                               }).ToList();
                            #region Previous Code
                            //lstCallActivity = (from callactivity in lstCallActivity
                            //                   select new CallActivityEntity
                            //                   {
                            //                       ActivityType = callactivity.ActivityType,
                            //                       CallActivityID = callactivity.CallActivityID,
                            //                       CallDate = callactivity.CallDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                            //                       Comments = String.IsNullOrEmpty(callactivity.Comments) ? string.Empty : callactivity.Comments,
                            //                       CreateDate = callactivity.CreateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                            //                       CustomerID = callactivity.CustomerID,
                            //                       Objective = String.IsNullOrEmpty(callactivity.Objective) ? string.Empty : callactivity.Objective,
                            //                       Result = String.IsNullOrEmpty(callactivity.Result) ? string.Empty : callactivity.Result,
                            //                       UserID = callactivity.UserID,
                            //                       UpdateDate = callactivity.UpdateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                            //                       OrderDeviceID = callactivity.DeviceOrderID == null ? string.Empty : callactivity.DeviceOrderID,
                            //                       GratisProductUsed = callactivity.GratisProductUsed,
                            //                       IsDeleted = callactivity.IsDeleted,
                            //                       DeviceCallActivityID = string.IsNullOrEmpty(callactivity.DeviceCallActivityID) ? "" : callactivity.DeviceCallActivityID,
                            //                       CustomerDeviceId = String.IsNullOrEmpty(callactivity.CustomerDeviceId) ? string.Empty : callactivity.CustomerDeviceId,
                            //                       Hours = callactivity.Hours,
                            //                       TerritoryId = callactivity.TerritoryId,
                            //                       TerritoryName = callactivity.TerritoryName,
                            //                       IsVoided = callactivity.IsVoided,
                            //                       WholesaleInvoiceFilePath = string.IsNullOrEmpty(callactivity.WholesaleInvoiceFilePath) ? "" : callactivity.WholesaleInvoiceFilePath,
                            //                       IsDownload = 0,
                            //                       IsExported = 1,
                            //                       IsVoidedSync = 1,
                            //                       // added by amol for amount and order null issue in calactivty
                            //                       Amount = callactivity.Amount.Equals(null) ? 0 : callactivity.Amount,

                            //                       // OrderID = callactivity.OrderID == null ? 0 : callactivity.OrderID,
                            //                       //DeviceOrderID = callactivity.DeviceOrderID == null ? "" : callactivity.DeviceOrderID

                            //                   }).ToList();
                            #endregion

                            objLoginResponse.lstCallActivity = lstCallActivity;
                        }
                        catch (Exception ex)
                        {
                            var errMsg = ex.Message;
                        }

                        #endregion

                        #region "Schedule Routes"
                        ICollection<ScheduleRoutesEntity> lstSchedules = (from schedules in dbml.GetScheduleRoutesLogin(objUserMaster.UserID, objUserMaster.RoleID, false, dt2yrsAgo, dtCurrentUTC, null, null, parameter1).ToList()
                                                                          select new ScheduleRoutesEntity
                                                                          {
                                                                              AddressName = schedules.AddressName,
                                                                              CityID = schedules.City,
                                                                              HouseNumber = schedules.HouseNumber,
                                                                              Latitude = schedules.Latitude,
                                                                              Longitude = schedules.Longitude,
                                                                              PlannedDateTime = schedules.PlannedDate,
                                                                              RouteDescription = schedules.RouteDescription,
                                                                              RouteID = schedules.RouteID,
                                                                              RouteName = schedules.RouteName,
                                                                              RouteType = schedules.RouteType,
                                                                              StreetName = schedules.StreetName,
                                                                              UpdatedDate = schedules.UpdateDate,
                                                                              UpdateDate = FormattedDateTime(schedules.UpdateDate),
                                                                              UserID = schedules.UserID,
                                                                              AssignTSMID = schedules.AssignTSMID,
                                                                              ZipCode = schedules.ZipCode,
                                                                              IsDeleted = schedules.IsDeleted,
                                                                              DeviceRouteID = schedules.DeviceRouteID,
                                                                              CreatedDateTime = schedules.CreatedDate,
                                                                              StartDateTime = schedules.StartDate,
                                                                              EndDateTime = schedules.EndDate,
                                                                              CreatedDate = FormattedDateTime(schedules.CreatedDate),
                                                                              StartDate = FormattedDateTime(schedules.StartDate),
                                                                              EndDate = FormattedDateTime(schedules.EndDate)
                                                                          }).ToList();

                        #region Previous Code
                        //lstSchedules = (from schedules in lstSchedules
                        //                select new ScheduleRoutesEntity
                        //                {
                        //                    AddressName = schedules.AddressName,
                        //                    CityID = schedules.CityID,
                        //                    HouseNumber = schedules.HouseNumber,
                        //                    Latitude = schedules.Latitude,
                        //                    Longitude = schedules.Longitude,
                        //                    //PlannedDate = schedules.PlannedDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                    RouteDescription = schedules.RouteDescription,
                        //                    RouteID = schedules.RouteID,
                        //                    RouteName = schedules.RouteName,
                        //                    RouteType = schedules.RouteType,
                        //                    StreetName = schedules.StreetName,
                        //                    UpdateDate = schedules.UpdatedDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                    UserID = schedules.UserID,
                        //                    AssignTSMID = schedules.AssignTSMID,
                        //                    ZipCode = schedules.ZipCode,
                        //                    IsDeleted = schedules.IsDeleted,
                        //                    DeviceRouteID = schedules.DeviceRouteID,
                        //                    CreatedDate = schedules.CreatedDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                        //                    StartDate = schedules.StartDateTime != null ? schedules.StartDateTime.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : string.Empty,
                        //                    EndDate = schedules.EndDateTime != null ? schedules.EndDateTime.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : string.Empty
                        //                }).ToList();
                        #endregion
                        objLoginResponse.lstSchedules = lstSchedules;
                        #endregion

                        #region "Route Station"
                        ICollection<RouteStationEntity> lstRouteStation = (from routestation in dbml.GetUserRouteData(objUserMaster.UserID, objUserMaster.RoleID, false, dt2yrsAgo, dtCurrentUTC, null, null, parameter1).ToList()
                                                                           select new RouteStationEntity
                                                                           {
                                                                               RouteStationID = routestation.RouteStationID,
                                                                               RouteId = routestation.RouteId,
                                                                               DeviceRouteId = routestation.DeviceRouteID,
                                                                               UserID = routestation.UserID,
                                                                               CustomerID = routestation.CustomerID
                                                                           }).ToList();

                        objLoginResponse.lstRouteStation = lstRouteStation;
                        #endregion

                        #region "Customer Product"
                        ICollection<CustomerProductEntity> lstCustomerproducts = (from customerproduct in dbml.GetCustomerProductData(objUserMaster.UserID, objUserMaster.RoleID, false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1).ToList()
                                                                                  select new CustomerProductEntity
                                                                                  {
                                                                                      CustomerProductID = customerproduct.CustomerProductID,
                                                                                      CustomerID = customerproduct.CustomerID,
                                                                                      ProductID = customerproduct.ProductID,
                                                                                      LastDistributionRecordDateTime = customerproduct.LastDistributionRecordDate,
                                                                                      LastDistributionRecordDate = FormattedDateTime(customerproduct.LastDistributionRecordDate),
                                                                                      UpdateDate = FormattedDateTime(customerproduct.UpdateDate),
                                                                                      IsDeleted = customerproduct.IsDeleted ? 1 : 0
                                                                                  }).ToList();

                        objLoginResponse.lstCustomerproducts = lstCustomerproducts;
                        #endregion

                        #region "Supply Chain"
                        ICollection<SupplyChainEntity> lstSupplyChain = (from supplychain in dbml.GetSupplyChainData(objUserMaster.UserID, objUserMaster.RoleID, false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1).ToList()
                                                                         select new SupplyChainEntity
                                                                         {
                                                                             SupplyChainID = supplychain.SupplyChainID,
                                                                             CustomerID = supplychain.CustomerID,
                                                                             CustomerParentID = supplychain.CustomerParentID,
                                                                             CreateDateTime = supplychain.CreateDate,
                                                                             UpdateDateTime = supplychain.UpdateDate,
                                                                             CustomerName = supplychain.CustomerName,
                                                                             DistributorID = supplychain.CustomerDistConcate,
                                                                             CreateDate = FormattedDateTime(supplychain.CreateDate),
                                                                             UpdateDate = FormattedDateTime(supplychain.UpdateDate)
                                                                         }).ToList();


                        objLoginResponse.lstSupplyChain = lstSupplyChain;
                        #endregion

                        #region "Account Classification"
                        ICollection<AccountClassificationTypeMasterEntity> lstAccountClassificationTypeMaster = (from account in dbml.AccountClassificationTypeMasters
                                                                                                                 where account.UpdateDate > objUserMasterEntity.UpdatedDate
                                                                                                               && account.UpdateDate <= dtCurrentUTC
                                                                                                                 select new AccountClassificationTypeMasterEntity

                                                                                                                 {
                                                                                                                     AccountClassificationID = account.AccountClassificationID,
                                                                                                                     AccountClassificationName = account.AccountClassificationName,
                                                                                                                     CustomerType = account.CustomerType


                                                                                                                 }).ToList();

                        objLoginResponse.lstAccountClassificationTypeMaster = lstAccountClassificationTypeMaster;
                        #endregion

                        #region "RankMaster"
                        ICollection<RankMasterEntity> lstRanks = (from rank in dbml.RankMasters
                                                                  where rank.UpdatedDate > objUserMasterEntity.UpdatedDate
                                                                  && rank.UpdatedDate <= dtCurrentUTC
                                                                  select rank).ToList()
                                                                  .Select(rank => new RankMasterEntity
                                                                  {
                                                                      RankID = rank.RankID,
                                                                      Rank = rank.Rank,
                                                                      CreatedDate = rank.CreatedDate,
                                                                      CreatedBy = rank.CreatedBy,
                                                                      UpdatedDate = rank.UpdatedDate,
                                                                      UpdatedBy = rank.UpdatedBy,
                                                                      CreatedDateTime = FormattedSQLLiteDateTime(rank.CreatedDate),
                                                                      UpdatedDateTime = FormattedSQLLiteDateTime(rank.UpdatedDate)
                                                                  }).ToList();

                        objLoginResponse.lstRanks = lstRanks;
                        #endregion

                        #region "PositionMaster"
                        ICollection<PositionMasterEntity> lstPositions = (from position in dbml.PositionMasters
                                                                          where position.UpdatedDate > objUserMasterEntity.UpdatedDate
                                                                          && position.UpdatedDate <= dtCurrentUTC
                                                                          select position).ToList()
                                                                          .Select(position => new PositionMasterEntity
                                                                          {
                                                                              PositionID = position.PositionID,
                                                                              Position = position.Position,
                                                                              CreatedDate = position.CreatedDate,
                                                                              CreatedBy = position.CreatedBy,
                                                                              UpdatedDate = position.UpdatedDate,
                                                                              UpdatedBy = position.UpdatedBy,
                                                                              CreatedDateTime = FormattedSQLLiteDateTime(position.CreatedDate),
                                                                              UpdatedDateTime = FormattedSQLLiteDateTime(position.UpdatedDate)
                                                                          }).ToList();

                        objLoginResponse.lstPositions = lstPositions;
                        #endregion

                        #region "Distributors"
                        ICollection<DistributorCustomerMasterEntity> lstDistributor =
                            dbml.GetDistributorCustomerData(false, objUserMasterEntity.UpdatedDate, dtCurrentUTC, null, null, parameter1).ToList()
                            .Select(cust => new DistributorCustomerMasterEntity
                            {
                                CustomerID = cust.CustomerID,
                                CustomerName = cust.CustomerName,
                                AccountType = cust.AccountType,
                                DistributorID = cust.CustomerDistConcate,
                                AccountResponsibility = cust.AccountResponsibility,
                                Fax = cust.Fax,
                                Phone = cust.Phone,
                                EmailID = cust.EmailID,
                                Team = 0,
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
                                CreateDate = FormattedDateTime(cust.CreatedDate),
                                CreatedBy = cust.CreatedBy,
                                Updatedate = FormattedDateTime(cust.UpdatedDate),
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
                                IsExported = true,
                                StateTobaccoLicense = cust.StateTobaccoLicense,
                                RetailerLicense = cust.RetailerLicense,
                                RetailerSalesTaxCertificate = cust.RetailerSalesTaxCertificate,
                                BuyType = cust.BuyType,
                                IsPayer = cust.IsPayer
                            }).ToList();

                        objLoginResponse.lstDistributor = lstDistributor;
                        #endregion

                        #region "Order History Email"
                        ICollection<OrderHistoryEmailEntity> lstOrderHistoryEmail =
                            dbml.GetOrdersHistoryEmail(objUserMaster.UserID, objUserMaster.RoleID, false, dt2yrsAgo, dtCurrentUTC, null, null, parameter1, objUserMasterEntity.OldTerritoryid).ToList()
                            .Select(orderHistEmail => new OrderHistoryEmailEntity
                            {
                                DeviceOrderID = orderHistEmail.DeviceOrderID,
                                EmailID = orderHistEmail.EmailID,
                                MemoField = orderHistEmail.MemoField,
                                IsEmailSent = orderHistEmail.IsEmailSent ?? false,
                                UpdatedDate = FormattedDateTime(orderHistEmail.UpdateDate),
                                DeviceOrderEmailID = orderHistEmail.DeviceOrderEmailID,
                                UserID = orderHistEmail.UserID
                            }).ToList();
                        objLoginResponse.lstOrderHistoryEmail = lstOrderHistoryEmail;

                        #endregion

                        #region "Customer Distributors"
                        ICollection<CustomerDistributorEntity> lstCustomerDistributor = null;
                        try
                        {
                            lstCustomerDistributor = (from customerDist in dbml.GetCustomerDistributorData(objUserMaster.UserID, objUserMaster.RoleID, false, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC).ToList()
                                                      select new CustomerDistributorEntity
                                                      {
                                                          CustomerDistributorID = customerDist.CustomerDistributorID,
                                                          DistributorID = customerDist.DistributorID,
                                                          IsDeleted = customerDist.IsDeleted,
                                                          CreatedBy = customerDist.CreatedBy,
                                                          UpdatedBy = customerDist.UpdatedBy,
                                                          CreatedDate = FormattedDateTime(customerDist.CreatedDate),
                                                          UpdatedDate = FormattedDateTime(customerDist.UpdatedDate),
                                                          DeviceCustomerID = customerDist.DeviceCustomerID,
                                                          DistributorPriority = customerDist.DistributorPriority == null ? 0 : customerDist.DistributorPriority
                                                      }).ToList();
                            objLoginResponse.lstCustomerDistributor = lstCustomerDistributor;

                        }
                        catch (Exception e)
                        {

                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.Message);
                                objAuditLogin.VersionNumber = "Customer Ditributor";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }
                        #endregion

                        #region "LnkRackItems"
                        ICollection<MetaData.LnkRackItems> lnkRackItems = (from ritem in dbml.GetLnkRackItemData(false, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC)
                                                                           select new MetaData.LnkRackItems
                                                                           {
                                                                               ID = ritem.ID,
                                                                               BrandIStyleID = ritem.BrandIStyleID,
                                                                               ProductID = ritem.ProductID,
                                                                               IsDeleted = ritem.IsDeleted ?? false,
                                                                               Status = ritem.Status ?? false,
                                                                               SortOrder = Convert.ToInt32(ritem.SortOrder)
                                                                           }).ToList();
                        objLoginResponse.LnkRackItems = lnkRackItems;
                        #endregion

                        #region "LnkPopItems"
                        ICollection<MetaData.LnkPopItems> lnkPopItems = (from ritem in dbml.GetLnkPopItemData(false, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC)
                                                                         select new MetaData.LnkPopItems
                                                                         {
                                                                             ID = ritem.ID,
                                                                             BrandIStyleID = ritem.BrandIStyleID,
                                                                             ProductID = ritem.ProductID,
                                                                             IsDeleted = ritem.IsDeleted ?? false,
                                                                             Hierarchy1 = ritem.Hierarchy1,
                                                                             Hierarchy2 = ritem.Hierarchy2,
                                                                             Hierarchy3 = ritem.Hierarchy3,
                                                                             Hierarchy4 = ritem.Hierarchy4,
                                                                             Hierarchy5 = ritem.Hierarchy5,
                                                                         }).ToList();
                        objLoginResponse.LnkPopItems = lnkPopItems;
                        #endregion

                        #region Delete Routes
                        objLoginResponse.lstDeleteRoutes = dbml.GetDeletedScheduleRoutesID(objUserMaster.UserID,
                            objUserMaster.RoleID, objUserMasterEntity.UpdatedDate, dtCurrentUTC).Select(p => p.DeviceRouteID).ToList();
                        #endregion

                        #region "Get Vrip"
                        ICollection<VripEntity> lstVrip = null;
                        try
                        {
                            lstVrip =
                                dbml.Vrips.Where(vrip => vrip.UpdatedDate > dt2yrsAgo).OrderByDescending(vrip => vrip.Year).ToList()
                                .Select(vrip => new VripEntity
                                {
                                    VripID = vrip.VripID,
                                    VripName = vrip.VripName,
                                    CustomerID = vrip.CustomerID,
                                    CSLYR = vrip.Cslyr,
                                    Target = vrip.Target,
                                    CSYTD = vrip.Csytd,
                                    CSNeeded = vrip.CSNeeded,
                                    Qualified = vrip.Qualified,
                                    Rebate = vrip.Rebate,
                                    Year = vrip.Year,
                                    UpdatedDateTime = FormattedSQLLiteDateTime(vrip.UpdatedDate),
                                    CreatedDateTime = vrip.CreatedDate,
                                    CreatedDate = FormattedSQLLiteDateTime(vrip.CreatedDate),
                                })
                                          .ToList();
                            objLoginResponse.ListVrip = lstVrip;
                        }
                        catch (Exception e)
                        {

                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.Message);
                                objAuditLogin.VersionNumber = "VripMaster";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }
                        #endregion

                        #region "Get Travel"
                        ICollection<TravelEntity> lstTravel = null;
                        try
                        {
                            #region Previous code
                            //var lstTravel = (from travel in dbml.Travels
                            //                 orderby travel.Year descending
                            //                 select new TravelEntity
                            //                 {
                            //                     TravelID = travel.TravelID,
                            //                     TravelerName = travel.TravelerName,
                            //                     CustomerID = travel.CustomerID,
                            //                     NeededPoint = travel.NeededPoint,
                            //                     EarnedPoints = travel.EarnedPoints,
                            //                     BonusPoints = travel.BonusPoints,
                            //                     NetPoints = travel.NetPoints,
                            //                     Year = travel.Year,
                            //                     Awards = travel.Awards,
                            //                     Next = travel.Next,
                            //                     City = travel.City,
                            //                     State = travel.State,

                            //                 })
                            //                 //.Where(x => x.UpdatedDate > objUserMasterEntity.UpdatedDate)
                            //                 .Where(x => x.UpdatedDate > objUserMaster.UpdatedDate)
                            //                 .ToList();

                            //foreach (TravelEntity currentTravel in lstTravel)
                            //{
                            //    if (Convert.ToDateTime(currentTravel.UpdatedDate) > objUserMasterEntity.UpdatedDate)
                            //    {

                            //        objLoginResponse.ListTravel = (from trl in lstTravel
                            //                                       select new TravelEntity
                            //                                       {
                            //                                           TravelID = trl.TravelID,
                            //                                           TravelerName = trl.TravelerName,
                            //                                           CustomerID = trl.CustomerID,
                            //                                           NeededPoint = trl.NeededPoint,
                            //                                           EarnedPoints = trl.EarnedPoints,
                            //                                           BonusPoints = trl.BonusPoints,
                            //                                           NetPoints = trl.NetPoints,
                            //                                           Year = trl.Year,
                            //                                           Awards = trl.Awards,
                            //                                           Next = trl.Next,
                            //                                           City = trl.City,
                            //                                           State = trl.State
                            //                                       }).ToList();
                            //    }
                            //}
                            #endregion

                            #region Centric Implementation                            
                            if (lstCustomer != null && lstCustomer.Any())
                            {
                                lstTravel = new List<TravelEntity>();
                                IEnumerable<long> customers = lstCustomer.Select(x => x.CustomerID).Distinct();
                                foreach (var item in customers)
                                {
                                    Travel dbTravel = dbml.Travels
                                        .FirstOrDefault(x => (x.CustomerID.HasValue ? (x.CustomerID.Value == item) : true)
                                        && x.UpdatedDate > dt2yrsAgo);
                                    if (dbTravel != null)
                                    {
                                        lstTravel.Add(new TravelEntity
                                        {
                                            TravelID = dbTravel.TravelID,
                                            TravelerName = dbTravel.TravelerName,
                                            CustomerID = dbTravel.CustomerID,
                                            NeededPoint = dbTravel.NeededPoint,
                                            EarnedPoints = dbTravel.EarnedPoints,
                                            BonusPoints = dbTravel.BonusPoints,
                                            NetPoints = dbTravel.NetPoints,
                                            Year = dbTravel.Year,
                                            Awards = dbTravel.Awards,
                                            Next = dbTravel.Next,
                                            City = dbTravel.City,
                                            State = dbTravel.State
                                        });
                                    }
                                }
                                objLoginResponse.ListTravel = lstTravel;
                            }
                            #endregion
                        }
                        catch (Exception e)
                        {
                            log.Error(e);
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.StackTrace);
                                objAuditLogin.VersionNumber = "TravelMaster";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }

                        #endregion

                        #region "Favorites"

                        #region Previous Code
                        //List<GetFavorite_Result> lstFavorite = null;
                        //try
                        //{
                        //    lstFavorite = (from fav in dbml.GetFavorite(objUserMaster.UserID, objUserMasterEntity.UpdatedDate, dtCurrentUTC)
                        //                   select new GetFavorite_Result
                        //                   {
                        //                       FavoriteID = fav.FavoriteID,
                        //                       CatID = fav.CatID,
                        //                       CategoryName = fav.CategoryName,
                        //                       BrandID = fav.BrandID,
                        //                       BrandName = fav.BrandName,
                        //                       StyleID = fav.StyleID,
                        //                       StyleName = fav.StyleName,
                        //                       ProductID = fav.ProductID,
                        //                       ProductName = fav.ProductName,
                        //                       ProductDescription = fav.ProductDescription,
                        //                       DistributionRecord = fav.DistributionRecord,
                        //                       Price = fav.Price,
                        //                       IsTobbaco = fav.IsTobbaco,
                        //                       CreatedDate = fav.CreatedDate,
                        //                       UpdatedDate = fav.UpdatedDate,
                        //                       IsDeleted = fav.IsDeleted,
                        //                       IsExported = "1"
                        //                   }).ToList();

                        //    objLoginResponse.ListFavoriteEntity = lstFavorite;

                        //}
                        //catch (Exception e)
                        //{
                        //    #region Audit Login Logs
                        //    try
                        //    {
                        //        AuditLogin objAuditLogin = new AuditLogin();
                        //        objAuditLogin.UserID = 0;
                        //        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        //        objAuditLogin.LoginUserName = strUserName;
                        //        objAuditLogin.LoginPassword = strPassword;
                        //        objAuditLogin.ErrorMsg = e.Message;
                        //        objAuditLogin.VersionNumber = "Customer data";
                        //        dbml.AuditLogins.Add(objAuditLogin);
                        //        dbml.SaveChanges();
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        log.Error(ex);
                        //    }
                        //    #endregion
                        //}
                        #endregion

                        #region  Centric Updated
                        ICollection<GetFavorite_Result> lstFavorite = null;
                        try
                        {
                            lstFavorite = dbml.GetFavorite(objUserMaster.UserID,
                                dt2yrsAgo, dtCurrentUTC)
                                .ToList();
                            objLoginResponse.ListFavoriteEntity = lstFavorite;
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.StackTrace);
                                objAuditLogin.VersionNumber = "Customer data";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }

                        #endregion


                        #endregion

                        #region User Activity Type
                        ICollection<MasterTableTypeEntity> lstUserActivityType = null;
                        try
                        {
                            lstUserActivityType = dbml.UserActivityTypes
                             .Where(x => x.UpdatedDate > objUserMasterEntity.UpdatedDate && x.UpdatedDate <= dtCurrentUTC).ToList()
                             .Select(x => new MasterTableTypeEntity
                             {
                                 Id = x.Id,
                                 Name = x.Name,
                                 DisplayOrder = x.DisplayOrder,
                                 IsActive = (byte)(x.IsActive ? 1 : 0),
                                 CreatedDate = x.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                                 UpdatedDate = x.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")
                             })
                             .ToList();
                            objLoginResponse.ListUserActivityType = lstUserActivityType;
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = objUserMasterEntity.UserID;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.StackTrace);
                                objAuditLogin.VersionNumber = "UserActivityType data";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }
                        #endregion

                        #region CustomerActivityType
                        ICollection<MasterTableTypeEntity> lstCustomerActivityType = null;
                        try
                        {
                            lstCustomerActivityType = dbml.CustomerActivityTypes
                             .Where(x => x.UpdatedDate > objUserMasterEntity.UpdatedDate && x.UpdatedDate <= dtCurrentUTC).ToList()
                             .Select(x => new MasterTableTypeEntity
                             {
                                 Id = x.Id,
                                 Name = x.Name,
                                 DisplayOrder = x.DisplayOrder,
                                 IsActive = (byte)(x.IsActive ? 1 : 0),
                                 CreatedDate = x.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                                 UpdatedDate = x.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")
                             })
                             .ToList();
                            objLoginResponse.ListCustomerActivityType = lstCustomerActivityType;
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = objUserMasterEntity.UserID;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.StackTrace);
                                objAuditLogin.VersionNumber = "CustomerActivityType data";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }
                        #endregion

                        #region DocumentType
                        ICollection<MasterTableTypeEntity> lstDocumentType = null;
                        try
                        {
                            lstDocumentType = dbml.CustomerDocumentTypes
                             .Where(x => x.UpdatedDate > objUserMasterEntity.UpdatedDate && x.UpdatedDate <= dtCurrentUTC).ToList()
                             .Select(x => new MasterTableTypeEntity
                             {
                                 Id = x.Id,
                                 Name = x.Name,
                                 DisplayOrder = x.DisplayOrder,
                                 IsActive = (byte)(x.IsActive ? 1 : 0),
                                 CreatedDate = x.CreatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                                 UpdatedDate = x.UpdatedDate.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")
                             })
                             .ToList();
                            objLoginResponse.ListDocumentType = lstDocumentType;
                        }
                        catch (Exception e)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = objUserMasterEntity.UserID;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = Truncate(e.StackTrace);
                                objAuditLogin.VersionNumber = "DocumentType data";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion
                        }
                        #endregion



                        objLoginResponse.ErrorMsg = string.Empty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                        #region Audit Login Logs
                        Int64 intProductDocuments = 0;
                        Int64 intCustomerDocs = 0;
                        if (objLoginResponse.lstProductDocument != null)
                        {
                            string strProduct = string.Join(",", from item in objLoginResponse.lstProductDocument select item.ProductAdditionalDocumentID);
                            string[] words = strProduct.Split('|');

                            if (words != null && words.Length > 0)
                                intProductDocuments = words.Length - 1;
                        }

                        if (objLoginResponse.lstCustomerDocs != null)
                        {
                            string strProduct = string.Join(",", from item in objLoginResponse.lstCustomerDocs select item.CustomerDocumentIDConcate);
                            string[] words = strProduct.Split('|');

                            if (words != null)
                                intCustomerDocs = words.Length;
                        }

                        long TotalCount = 0;
                        try
                        {
                            AuditLogin objAuditLogin = new AuditLogin();
                            objAuditLogin.UserID = objUserMaster.UserID;
                            objAuditLogin.AuditDateTime = DateTime.UtcNow;

                            if (lstUsers != null) { objAuditLogin.UserMastersCount = lstUsers.Count(); TotalCount += lstUsers.Count(); }
                            if (lstCats != null) { objAuditLogin.CategoryMastersCount = lstCats.Count(); TotalCount += lstCats.Count(); }
                            if (lstBrands != null) { objAuditLogin.BrandMastersCount = lstBrands.Count(); TotalCount += lstBrands.Count(); }
                            if (lstStyles != null) { objAuditLogin.StyleMastersCount = lstStyles.Count(); TotalCount += lstStyles.Count(); }
                            if (lstProducts != null) { objAuditLogin.ProductMastersCount = lstProducts.Count(); TotalCount += lstProducts.Count(); }
                            if (intProductDocuments > 0) { objAuditLogin.ProductAdditionalDocumentsCount = intProductDocuments; TotalCount += intProductDocuments; }
                            if (lstCategoryProduct != null) { objAuditLogin.CategoryProductsCount = lstCategoryProduct.Count(); TotalCount += lstCategoryProduct.Count(); }
                            if (lstRoles != null) { objAuditLogin.RoleMastersCount = lstRoles.Count(); TotalCount += lstRoles.Count(); }
                            if (lstRecordResourType != null) { objAuditLogin.RecordResourceTypesCount = lstRecordResourType.Count(); TotalCount += lstRecordResourType.Count(); }
                            if (lstStates != null) { objAuditLogin.StateMastersCount = lstStates.Count(); TotalCount += objAuditLogin.StateMastersCount.Value; }
                            if (lstCity != null) { objAuditLogin.CityMastersCount = lstCity.Count(); TotalCount += lstCity.Count(); }
                            if (lstZone != null) { objAuditLogin.ZoneMastersCount = lstZone.Count(); TotalCount += lstZone.Count(); }
                            if (lstRegions != null) { objAuditLogin.RegionMastersCount = lstRegions.Count(); TotalCount += lstRegions.Count(); }
                            if (lstTerritory != null) { objAuditLogin.TerritoryMastersCount = lstTerritory.Count(); TotalCount += lstTerritory.Count(); }
                            if (lstCustomer != null) { objAuditLogin.CustomerMasterCount = lstCustomer.Count(); TotalCount += lstCustomer.Count(); }
                            if (CustomerDocs != null) { objAuditLogin.CustomerDocumentsCount = CustomerDocs.Count(); TotalCount += CustomerDocs.Count(); }
                            if (lstOrderMasters != null) { objAuditLogin.OrderMastersCount = lstOrderMasters.Count(); TotalCount += lstOrderMasters.Count(); }
                            if (lstOrderDetails != null) { objAuditLogin.OrderDetailsCount = lstOrderDetails.Count(); TotalCount += lstOrderDetails.Count(); }
                            if (lstCallActivity != null) { objAuditLogin.CallActivitysCount = lstCallActivity.Count(); TotalCount += lstCallActivity.Count(); }
                            if (lstSchedules != null) { objAuditLogin.ScheduleRoutesCount = lstSchedules.Count(); TotalCount += lstSchedules.Count(); }
                            if (lstRouteStation != null) { objAuditLogin.RouteStationsCount = lstRouteStation.Count(); TotalCount += lstRouteStation.Count(); }
                            if (lstCustomerproducts != null) { objAuditLogin.CustomerProductsCount = lstCustomerproducts.Count(); TotalCount += lstCustomerproducts.Count(); }
                            if (lstSupplyChain != null) { objAuditLogin.Supply_ChainsCount = lstSupplyChain.Count(); TotalCount += lstSupplyChain.Count(); }
                            if (lstAccountClassificationTypeMaster != null) { objAuditLogin.AccountClassificationTypeMastersCount = lstAccountClassificationTypeMaster.Count(); TotalCount += lstAccountClassificationTypeMaster.Count(); }
                            //if (lstDistributer != null) { objAuditLogin.DistributerCount = lstDistributer.Count; TotalCount += lstDistributer.Count(); }
                            if (lstDistributor != null) TotalCount += lstDistributor.Count();
                            if (lstContact != null) { objAuditLogin.ContactCount = lstContact.Count(); TotalCount += lstContact.Count(); }
                            if (lstCustomerDistributor != null)
                            {
                                objAuditLogin.CustomerDistributorCount = lstCustomerDistributor.Count();
                                // TotalCount += objAuditLogin.CustomerDistributorCount.Value;
                            }
                            if (lstUserTaxStatements != null) { objAuditLogin.UserTaxStatementCount = lstUserTaxStatements.Count(); TotalCount += objAuditLogin.UserTaxStatementCount.Value; }

                            if (lstTravel != null) TotalCount += lstTravel.Count();
                            if (lstVrip != null) TotalCount += lstVrip.Count();
                            if (lstFavorite != null) TotalCount += lstFavorite.Count();
                            if (lstBDMaster != null) { TotalCount += lstBDMaster.Count(); }
                            if (lstMapClassification != null) { TotalCount += lstMapClassification.Count(); }
                            if (lstAVPMaster != null) { TotalCount += lstAVPMaster.Count(); }
                            objAuditLogin.lastSyncUTCDate = objUserMasterEntity.UpdatedDate;
                            objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;

                            dbml.AuditLogins.Add(objAuditLogin);
                            dbml.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion

                        #region Audit IPAD Sync Logs
                        try
                        {
                            IPADSyncData objIPADSyncData = new IPADSyncData();
                            objIPADSyncData.UserId = objUserMaster.UserID;
                            if (objUserMasterEntity.UpdatedDate == DateTime.MinValue)
                                objIPADSyncData.IsPartialSync = false;
                            else
                                objIPADSyncData.IsPartialSync = true;

                            if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                                objIPADSyncData.PartialSyncFromDateTimeSendByIPAD = objUserMasterEntity.UpdatedDate;

                            objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                            if (lstCats != null) objIPADSyncData.LoginCategory = lstCats.Count();
                            if (lstBrands != null) objIPADSyncData.LoginBrand = lstBrands.Count();
                            if (lstStyles != null) objIPADSyncData.LoginStyle = lstStyles.Count();
                            if (lstProducts != null) objIPADSyncData.LoginProduct = lstProducts.Count();
                            if (lstProductDocuments != null) objIPADSyncData.LoginProductDocument = intProductDocuments;
                            //if (lstCategoryProduct != null) objAuditLogin.CategoryProductsCount = lstCategoryProduct.Count;
                            if (lstRoles != null) objIPADSyncData.LoginRole = lstRoles.Count();
                            if (lstRecordResourType != null) objIPADSyncData.LoginRecordResourceType = lstRecordResourType.Count();
                            if (lstStates != null) objIPADSyncData.LoginState = lstStates.Count();
                            if (lstCity != null) objIPADSyncData.LoginCity = lstCity.Count();
                            if (lstZone != null) objIPADSyncData.LoginZone = lstZone.Count();
                            if (lstRegions != null) objIPADSyncData.LoginRegion = lstRegions.Count();
                            if (lstTerritory != null) objIPADSyncData.LoginTerritory = lstTerritory.Count();
                            if (lstCustomer != null) objIPADSyncData.LoginCustomer = lstCustomer.Count();
                            //if (CustomerDocs != null) objIPADSyncData.LoginCustomerDocument = intCustomerDocs;
                            if (lstOrderMasters != null) objIPADSyncData.LoginOrder = lstOrderMasters.Count;
                            if (lstOrderDetails != null) objIPADSyncData.LoginOrderDetails = lstOrderDetails.Count();
                            if (lstCallActivity != null) objIPADSyncData.LoginCallActivity = lstCallActivity.Count();
                            if (lstSchedules != null) objIPADSyncData.LoginScheduleRoutes = lstSchedules.Count();
                            if (lstRouteStation != null) objIPADSyncData.LoginRouteStations = lstRouteStation.Count;
                            if (lstCustomerproducts != null) objIPADSyncData.LoginCustomerProduct = lstCustomerproducts.Count();
                            if (lstSupplyChain != null) objIPADSyncData.LoginSupplyChain = lstSupplyChain.Count();
                            if (lstAccountClassificationTypeMaster != null) objIPADSyncData.LoginAccountClassification = lstAccountClassificationTypeMaster.Count();
                            //if (lstDistributer != null) objIPADSyncData.LoginDistributerCount = lstDistributer.Count;
                            if (lstContact != null) objIPADSyncData.LoginContactCount = lstContact.Count;
                            //if (lstCustomerDistributors != null) objIPADSyncData.LoginCustomerDistributorCount = lstCustomerDistributors.Count;
                            if (lstUserTaxStatements != null && lstUserTaxStatements.Any()) objIPADSyncData.LoginUserTaxStatement = lstUserTaxStatements.Count();
                            if (lstCustomerDistributor != null) objIPADSyncData.LoginCustomerDistributorCount = lstCustomerDistributor.Count;

                            objIPADSyncData.VersionNumber = objUserMasterEntity.VersionNumber;

                            CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion

                        if (objLoginResponse.ResponseStatus == Common.StatusErrorResponses.ResponseStatus200)
                        {
                            #region Audit Login Logs
                            try
                            {
                                AuditLogin objAuditLogin = new AuditLogin();
                                objAuditLogin.UserID = 0;
                                objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                objAuditLogin.LoginUserName = strUserName;
                                objAuditLogin.LoginPassword = strPassword;
                                objAuditLogin.ErrorMsg = TotalCount.ToString();
                                objAuditLogin.VersionNumber = "TotalCnt";
                                dbml.AuditLogins.Add(objAuditLogin);
                                dbml.SaveChanges();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                            #endregion

                            int partialSyncCount = Convert.ToInt32(ConfigurationManager.AppSettings.Get("PartialSyncCount"));
                            if (TotalCount > partialSyncCount)
                            {
                                #region Audit Login Logs
                                try
                                {
                                    AuditLogin objAuditLogin = new AuditLogin();
                                    objAuditLogin.UserID = 0;
                                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                                    objAuditLogin.LoginUserName = strUserName;
                                    objAuditLogin.LoginPassword = strPassword;
                                    objAuditLogin.ErrorMsg = TotalCount.ToString();
                                    objAuditLogin.VersionNumber = "Partial Syn Entered";
                                    dbml.AuditLogins.Add(objAuditLogin);
                                    dbml.SaveChanges();
                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                }
                                #endregion
                                //Exculding OrderDetail still exceed threshold only customer will get download
                                if ((TotalCount - objLoginResponse.lstOrdersDetails.Count()) > partialSyncCount)
                                {
                                    //objLoginResponse.lstuser = new List<UserMasterEntity>();
                                    objLoginResponse.lstcat = new List<CategoryMasterEntity>();
                                    objLoginResponse.lstBrand = new List<BrandMasterEntity>();
                                    objLoginResponse.lstStyle = new List<BrandMasterEntity>();
                                    objLoginResponse.lstProduct = new List<ProductMasterEntity>();
                                    objLoginResponse.lstProductDocument = new List<ProductDocumentConcateEntity>();
                                    objLoginResponse.lstProductCategory = new List<CategoryProductEntity>();
                                    objLoginResponse.lstRole = new List<RoleMasterEntity>();
                                    objLoginResponse.lstResourceType = new List<RecordResourceTypeEntity>();
                                    objLoginResponse.lstState = new List<StateMasterEntity>();
                                    objLoginResponse.lstCity = new List<CityMasterEntity>();
                                    //objLoginResponse.lstZone = new List<ZoneMasterEntity>();
                                    //objLoginResponse.lstRegion = new List<RegionMasterEntity>();
                                    //objLoginResponse.lstTerritoty = new List<TerritoryMasterEntity>();
                                    //objLoginResponse.lstCustomer = new List<CustomerMasterEntity>(); Only Customer will go
                                    objLoginResponse.lstCustomerDocs = new List<CustomerDocumentEntity>();
                                    objLoginResponse.lstOrders = new List<OrderMasterEntity>();
                                    objLoginResponse.lstOrdersDetails = new List<OrderDetailsEntity>();
                                    objLoginResponse.lstCallActivity = new List<CallActivityEntity>();
                                    objLoginResponse.lstSchedules = new List<ScheduleRoutesEntity>();
                                    objLoginResponse.lstRouteStation = new List<RouteStationEntity>();
                                    objLoginResponse.lstCustomerproducts = new List<CustomerProductEntity>();
                                    objLoginResponse.lstSupplyChain = new List<SupplyChainEntity>();
                                    objLoginResponse.lstAccountClassificationTypeMaster = new List<AccountClassificationTypeMasterEntity>();
                                    objLoginResponse.lstDistributer = new List<DistributerEntity>();
                                    objLoginResponse.lstDistributor = new List<DistributorCustomerMasterEntity>();
                                    objLoginResponse.lstContact = new List<ContactMasterEntity>();
                                    objLoginResponse.lstUserTaxStatement = new List<UserTaxStatementEntity>();
                                    objLoginResponse.ListVrip = new List<VripEntity>();
                                    objLoginResponse.ListTravel = new List<TravelEntity>();
                                    objLoginResponse.ListFavoriteEntity = new List<GetFavorite_Result>();
                                    //objLoginResponse.lstBDMaster = new List<BDMasterEntity>();
                                    //objLoginResponse.lstAVPMaster = new List<AVPMasterEntity>();
                                }
                                // Only exclude OrderDetail if threshold increases
                                else
                                {
                                    objLoginResponse.lstOrdersDetails = new List<OrderDetailsEntity>();
                                }
                                objLoginResponse.ErrorMsg = "Exceeded Limit";
                                return objLoginResponse;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                            {
                                objLoginResponse.lastSyncUTCDate = FormattedDateTime(objUserMasterEntity.UpdatedDate);
                            }
                            else { objLoginResponse.lastSyncUTCDate = null; }
                        }
                    }
                    else
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                        #region Audit Login Logs
                        try
                        {
                            AuditLogin objAuditLogin = new AuditLogin();
                            objAuditLogin.UserID = 0;
                            objAuditLogin.AuditDateTime = DateTime.UtcNow;
                            objAuditLogin.LoginUserName = strUserName;
                            objAuditLogin.LoginPassword = strPassword;
                            objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                            objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                            dbml.AuditLogins.Add(objAuditLogin);
                            dbml.SaveChanges();
                        }

                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        #endregion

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

                        if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                        {
                            objLoginResponse.lastSyncUTCDate = FormattedDateTime(objUserMasterEntity.UpdatedDate);
                        }
                        else { objLoginResponse.lastSyncUTCDate = null; }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("username:{0}, pin:{1},updatedate:{2},versionnumber:{3}, error:{4} ",
                   objUserMasterEntity.UserName, objUserMasterEntity.PIN, objUserMasterEntity.UpdateDate,
                   objUserMasterEntity.VersionNumber, ex));//Kiran
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.LoginPassword = strPassword;
                    objAuditLogin.ErrorMsg = Truncate(ex.Message);
                    objAuditLogin.VersionNumber = objUserMasterEntity.VersionNumber;
                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, ex.Message.ToString(), objUserMasterEntity.VersionNumber);
                #endregion

                objLoginResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                //if (!string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
                //    objLoginResponse.lastSyncUTCDate = null;
                if (!string.IsNullOrEmpty(objUserMasterEntity.UpdateDate))
                {
                    objLoginResponse.lastSyncUTCDate = FormattedDateTime(objUserMasterEntity.UpdatedDate);
                }
                else { objLoginResponse.lastSyncUTCDate = null; }
            }
            return objLoginResponse;
        }

        private void DoCustomerDocumentZIPFile_DoWork(object sender, DoWorkEventArgs e) => CreateCustomerDocumentZIPFile(e.Argument as UserMaster);

        private string CreateCustomerDocumentZIPFile(UserMaster objUser)
        {
            string result = "-1";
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
                        result = null;
                        _UserMaster.DocumentZIPFilePath = result;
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
                    //parameters[5] = new SqlParameter("@Pagesize", PageSize);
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
                            //parameters[5] = new SqlParameter("@Pagesize", PageSize);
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
                                    result = MainZipFilePath;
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
                            result = MainZipFilePath;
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
                                    result = NewFileName + ".zip";
                                    _UserMaster.DocumentZIPFilePath = result;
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
                                result = "-1";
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
                            result = MainZipFilePath;
                            _UserMaster.DocumentZIPFilePath = MainZipFilePath;
                            dbml.SaveChanges();
                        }
                    }
                }

            }
            return result;
        }

        private string CreatePartialSRCZIPFile(UserMaster objUser, UserMasterEntity objUserMasterEntity)
        {
            string result = "-1";
            if (objUser != null)
            {
                string PartialSRCZipFilePath = string.Empty;
                string connectionString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();
                DateTime dtCurrentUTC = new DateTime();
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                }

                List<ProductAdditionalDocument> lstmainproddocs = new List<ProductAdditionalDocument>();
                List<BrandStyleMaster> lstmainbranddocs = new List<BrandStyleMaster>();
                List<SalesDocument> lstmainsalesdocs = new List<SalesDocument>();

                try
                {
                    using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                    {
                        ICollection<ProductAdditionalDocument> lstproddocs = dbml.ProductAdditionalDocuments.Where(proddoc =>
                         proddoc.UpdatedDate > objUserMasterEntity.UpdatedDate &&
                         proddoc.UpdatedDate <= dtCurrentUTC).ToList()
                             .Select(proddoc => new ProductAdditionalDocument
                             {
                                 DocumentFilePath = proddoc.DocumentFilePath,
                             }).ToList();
                        lstmainproddocs = lstproddocs.ToList();

                        ICollection<BrandStyleMaster> lstbranddocs = dbml.BrandStyleMasters.Where(branddoc =>
                        branddoc.UpdatedDate > objUserMasterEntity.UpdatedDate &&
                        branddoc.UpdatedDate <= dtCurrentUTC).ToList()
                            .Select(branddoc => new BrandStyleMaster
                            {
                                ImageFilePath = branddoc.ImageFilePath,
                            }).ToList();
                        lstmainbranddocs = lstbranddocs.ToList();

                        ICollection<SalesDocument> lstsalesdocs = dbml.SalesDocuments.Where(salesdoc =>
                       salesdoc.UpdateDate > objUserMasterEntity.UpdatedDate &&
                       salesdoc.UpdateDate <= dtCurrentUTC).ToList()
                           .Select(salesdoc => new SalesDocument
                           {
                               SalesDocumentPath = salesdoc.SalesDocumentPath,
                           }).ToList();
                        lstmainsalesdocs = lstsalesdocs.ToList();
                    }


                }
                catch (Exception)
                {

                    result = PartialSRCZipFilePath;

                }

                try
                {
                    if (lstmainproddocs.Count > 0 || lstmainsalesdocs.Count > 0 || lstmainbranddocs.Count > 0)
                    {
                        string strMainpath = Convert.ToString(ConfigurationManager.AppSettings["ServicePath"].ToString());
                        string strMainProductPath = @"\Content\Product\";
                        string strMainBrandPath = @"\Content\BrandStyle\";
                        string strMainSalesDocumentPath = @"\Content\SalesDocument\";
                        string strPartialZIPPath = @"\Content\PartialSRCZip\";

                        //string NewFileName = objUser.UserID + "_" + Guid.NewGuid().ToString();
                        string NewFileName = objUser.UserID + "_PartialDownloadSRC";

                        strPartialZIPPath += NewFileName;
                        if (!System.IO.Directory.Exists(strMainpath + strPartialZIPPath))
                            System.IO.Directory.CreateDirectory(strMainpath + strPartialZIPPath);
                        else
                        {
                            System.IO.Directory.Delete(strMainpath + strPartialZIPPath, true);
                            System.IO.Directory.CreateDirectory(strMainpath + strPartialZIPPath);
                        }
                        //sales document
                        if (!System.IO.Directory.Exists(strMainpath + strPartialZIPPath + "\\SalesDocument"))
                            System.IO.Directory.CreateDirectory(strMainpath + strPartialZIPPath + "\\SalesDocument");
                        else
                        {
                            System.IO.Directory.Delete(strMainpath + strPartialZIPPath + "\\SalesDocument", true);
                            System.IO.Directory.CreateDirectory(strMainpath + strPartialZIPPath + "\\SalesDocument");
                        }

                        //product document
                        if (!System.IO.Directory.Exists(strMainpath + strPartialZIPPath + "\\Product"))
                            System.IO.Directory.CreateDirectory(strMainpath + strPartialZIPPath + "\\Product");
                        else
                        {
                            System.IO.Directory.Delete(strMainpath + strPartialZIPPath + "\\Product", true);
                            System.IO.Directory.CreateDirectory(strMainpath + strPartialZIPPath + "\\Product");
                        }

                        //brand style document
                        if (!System.IO.Directory.Exists(strMainpath + strPartialZIPPath + "\\BrandStyle"))
                            System.IO.Directory.CreateDirectory(strMainpath + strPartialZIPPath + "\\BrandStyle");
                        else
                        {
                            System.IO.Directory.Delete(strMainpath + strPartialZIPPath + "\\BrandStyle", true);
                            System.IO.Directory.CreateDirectory(strMainpath + strPartialZIPPath + "\\BrandStyle");
                        }

                        bool IsSingleFile_Flag = false;

                        for (int _cnt = 0; _cnt < lstmainproddocs.Count; _cnt++)
                        {
                            try
                            {
                                string[] arrFileName = lstmainproddocs[_cnt].DocumentFilePath.Split('/');
                                string FileName = arrFileName[arrFileName.Length - 1];
                                string Filepath = arrFileName[arrFileName.Length - 2];
                                if (Filepath == "SalesDocument")
                                {
                                    File.Copy(strMainpath + strMainSalesDocumentPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\SalesDocument" + "\\" + FileName, true);
                                }
                                if (Filepath == "BrandStyle")
                                {
                                    File.Copy(strMainpath + strMainBrandPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\BrandStyle" + "\\" + FileName, true);
                                }
                                if (Filepath == "Product")
                                {
                                    File.Copy(strMainpath + strMainProductPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\Product" + "\\" + FileName, true);
                                }
                                IsSingleFile_Flag = true;
                            }
                            catch (Exception ex1)
                            {
                                log.Info(ex1);
                            }
                        }
                        for (int _cnt = 0; _cnt < lstmainbranddocs.Count; _cnt++)
                        {
                            try
                            {
                                string[] arrFileName = lstmainbranddocs[_cnt].ImageFilePath.Split('/');
                                string FileName = arrFileName[arrFileName.Length - 1];
                                string Filepath = arrFileName[arrFileName.Length - 2];
                                if (Filepath == "SalesDocument")
                                {
                                    File.Copy(strMainpath + strMainSalesDocumentPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\SalesDocument" + "\\" + FileName, true);
                                }
                                if (Filepath == "BrandStyle")
                                {
                                    File.Copy(strMainpath + strMainBrandPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\BrandStyle" + "\\" + FileName, true);
                                }
                                if (Filepath == "Product")
                                {
                                    File.Copy(strMainpath + strMainProductPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\Product" + "\\" + FileName, true);

                                }
                                IsSingleFile_Flag = true;
                            }
                            catch (Exception ex2)
                            {
                                log.Info(ex2);
                            }
                        }

                        for (int _cnt = 0; _cnt < lstmainsalesdocs.Count; _cnt++)
                        {
                            try
                            {
                                string[] arrFileName = lstmainsalesdocs[_cnt].SalesDocumentPath.Split('/');
                                string FileName = arrFileName[arrFileName.Length - 1];
                                string Filepath = arrFileName[arrFileName.Length - 2];
                                if (Filepath == "SalesDocument")
                                {
                                    File.Copy(strMainpath + strMainSalesDocumentPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\SalesDocument" + "\\" + FileName, true);
                                }
                                if (Filepath == "BrandStyle")
                                {
                                    File.Copy(strMainpath + strMainBrandPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\BrandStyle" + "\\" + FileName, true);
                                }
                                if (Filepath == "Product")
                                {
                                    File.Copy(strMainpath + strMainProductPath + FileName,
                                        strMainpath + strPartialZIPPath + "\\Product" + "\\" + FileName, true);

                                }
                                IsSingleFile_Flag = true;
                            }
                            catch (Exception ex3)
                            {
                                log.Info(ex3);
                            }
                        }

                        if (IsSingleFile_Flag)
                        {

                            if (System.IO.File.Exists(strMainpath + strPartialZIPPath + ".zip"))
                            { System.IO.File.Delete(strMainpath + strPartialZIPPath + ".zip"); }

                            ZipFile.CreateFromDirectory(strMainpath + strPartialZIPPath,
                                strMainpath + strPartialZIPPath + ".zip", CompressionLevel.Optimal, false);

                            result = NewFileName + ".zip";

                            var zipfileloc = strMainpath + strPartialZIPPath + ".zip";
                            long zipfilesize = 0;
                            long zipfilesize_mb = 0;
                            if (File.Exists(zipfileloc))
                            {
                                zipfilesize = new FileInfo(zipfileloc).Length;
                            }
                            if (zipfilesize > 0)
                            {
                                zipfilesize_mb = zipfilesize / (1024 * 1024);
                            }
                            if (zipfilesize_mb > 50) // check file size if greater than 50mb
                            { result = "-2"; }
                            else
                            {
                                if (System.IO.Directory.Exists(strMainpath + strPartialZIPPath))
                                    System.IO.Directory.Delete(strMainpath + strPartialZIPPath, true);
                            }

                        }
                    }
                    else
                    {
                        result = "-1";
                    }
                }
                catch (Exception ex4)
                {
                    result = "";
                    log.Error(ex4);
                }

            }
            return result;
        }

        private DistributerEntity ConvertTOlstDistributer(CustomerMasterEntity c)
        {
            return new DistributerEntity() { DistributerId = c.DistributorID, DistributerName = c.CustomerName };
        }
        #endregion

        #region "Sync Check"
        public UserSyncResponse CheckUserSynced(UserMasterEntity objUserMasterEntity)
        {
            UserSyncResponse objUserSyncResponse = new UserSyncResponse();
            objUserSyncResponse.CustomerIDsRemoveList = new List<long>();
            objUserSyncResponse.UserIDsList = new List<long>();
            try
            {
                #region "Request Validation"
                //if (string.IsNullOrEmpty(objUserMasterEntity.VersionNumber))
                //{
                //    objUserSyncResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //    objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //    objUserSyncResponse.IsSync = false;
                //    objUserSyncResponse.IsUserSync = false;                
                //    return objUserSyncResponse;
                //}
                //else
                //{
                //    if (objUserMasterEntity.VersionNumber.ToString().Trim() != "4" && objUserMasterEntity.VersionNumber.ToString().Trim() != ConfigurationManager.AppSettings["VersionNumber"].ToString())  //if (objUserMasterEntity.VersionNumber.ToLower().Trim() != ConfigurationManager.AppSettings["VersionNumber"])
                //    {
                //        objUserSyncResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //        objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //        objUserSyncResponse.IsSync = false;
                //        objUserSyncResponse.IsUserSync = false;                
                //        return objUserSyncResponse;
                //    }
                //}

                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objUserSyncResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    objUserSyncResponse.IsSync = false;
                    objUserSyncResponse.IsUserSync = false;
                    return objUserSyncResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objUserSyncResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    objUserSyncResponse.IsSync = false;
                    objUserSyncResponse.IsUserSync = false;
                    return objUserSyncResponse;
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
                                objUserSyncResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                                objUserSyncResponse.IsSync = false;
                                objUserSyncResponse.IsUserSync = false;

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
                                    objIPADSyncData.ErrorMsg = "CheckUserSynced : " + App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                                    objIPADSyncData.VersionNumber = objUserMasterEntity.VersionNumber;
                                    CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                }
                                #endregion

                                return objUserSyncResponse;
                            }
                        }
                        catch
                        {
                            objUserSyncResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                            objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                            objUserSyncResponse.IsSync = false;
                            objUserSyncResponse.IsUserSync = false;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, "CheckUserSynced : " + App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate);
                            #endregion

                            return objUserSyncResponse;
                        }
                    }

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objUserSyncResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objUserSyncResponse.IsSync = false;
                            objUserSyncResponse.IsUserSync = false;

                            return objUserSyncResponse;
                        }

                        objUserSyncResponse.ErrorMsg = string.Empty;
                        objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objUserSyncResponse.lastUserSyncUTCDate = dtCurrentUTC.ToString(Common.StatusErrorResponses.ResponseDateFormat);

                        if (objUserMaster.CustomerTerritoryChangeDate.HasValue)
                        {
                            if (objUserMaster.CustomerTerritoryChangeDate >= objUserMasterEntity.UpdatedDate)
                            {
                                objUserSyncResponse.ErrorMsg = Common.StatusErrorResponses.CustomerTerritoryChangeMessage;
                                objUserSyncResponse.IsSync = true;

                                var customeridsList = dbml.GetCustomerIDsRemoveList(objUserMaster.UserID, objUserMasterEntity.UpdatedDate, dtCurrentUTC);
                                foreach (var item in customeridsList)
                                {
                                    if (item.HasValue)
                                        objUserSyncResponse.CustomerIDsRemoveList.Add(item.Value);
                                }
                            }
                            else
                            {
                                objUserSyncResponse.IsSync = false;
                            }
                        }
                        else
                        {
                            objUserSyncResponse.IsSync = false;
                        }

                        if (objUserMaster.ParentTerritoryChangeDate.HasValue)
                        {
                            if (objUserMaster.ParentTerritoryChangeDate >= objUserMasterEntity.UpdatedDate)
                            {
                                objUserSyncResponse.UserMsg = Common.StatusErrorResponses.ParentTerritoryChangeMessage;

                                var CAUseridsList = dbml.GetCAUserIDsList(objUserMaster.UserID);

                                if (CAUseridsList != null)
                                {
                                    string _FinalResult = CAUseridsList.FirstOrDefault().ToString();
                                    if (!string.IsNullOrEmpty(_FinalResult))
                                    {
                                        string[] arrUserIDs = _FinalResult.Split(',');

                                        for (int i = 0; i < arrUserIDs.Length; i++)
                                        {
                                            if (!string.IsNullOrEmpty(arrUserIDs[i]))
                                            {
                                                long _lngUserID = Convert.ToInt64(arrUserIDs[i]);
                                                if (!objUserSyncResponse.UserIDsList.Where(p => p == _lngUserID).Any())
                                                    objUserSyncResponse.UserIDsList.Add(_lngUserID);
                                            }
                                        }

                                    }
                                }
                            }
                        }

                        objUserSyncResponse.IsUserSync = false;
                        if (objUserMaster.LastTerritoryChangeDate.HasValue)
                        {
                            if (objUserMaster.LastTerritoryChangeDate >= objUserMasterEntity.UpdatedDate)
                            {
                                objUserSyncResponse.ErrorMsg = Common.StatusErrorResponses.UserTerritoryChangeMessage;

                                string UserFileName = Common.Library.GetConfigValue("httppath") + "UserFiles/" + objUserMaster.UserFileName;
                                double VersionNumber = 0;
                                double.TryParse(objUserMasterEntity.VersionNumber.Replace(".", ""), out VersionNumber);
                                if (VersionNumber >= Convert.ToDouble(ConfigurationManager.AppSettings["VersionNumber"].ToString().Replace(".", "")))
                                {
                                    objUserSyncResponse.DBFileName = UserFileName;
                                }
                                else
                                {
                                    UserFileName = UserFileName.Replace(".zip", ".sqlite");
                                    objUserSyncResponse.DBFileName = UserFileName;
                                }
                                objUserSyncResponse.IsUserSync = true;
                                objUserSyncResponse.lastUserSyncTerritoryUTCDate = objUserMaster.UFileNameLastSyncDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat);
                            }
                        }
                    }
                    else
                    {
                        objUserSyncResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objUserSyncResponse.IsSync = false;
                        objUserSyncResponse.IsUserSync = false;

                        #region Audit Login Logs
                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = 0;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.LoginUserName = strUserName;
                        objAuditLogin.LoginPassword = strPassword;
                        objAuditLogin.ErrorMsg = "CheckUserSynced : " + App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();
                        #endregion

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, "CheckUserSynced : " + App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect);
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.LoginPassword = strPassword;
                    objAuditLogin.ErrorMsg = "CheckUserSynced : " + ex.Message.ToString();

                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, "CheckUserSynced : " + ex.Message.ToString());
                #endregion

                objUserSyncResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objUserSyncResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objUserSyncResponse.IsSync = false;
                objUserSyncResponse.IsUserSync = false;
            }
            return objUserSyncResponse;
        }
        #endregion

        #region "Forgot Passwords"
        /// <summary>
        /// Forgot Password - Check Email
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse ForgotPassword(UserMasterEntity objUserMasterEntity)
        {
            LoginResponse objLoginResponse = new LoginResponse();

            string strOldPasword = null;
            string strNewPassword = null;
            DateTime dtCurrentUTC = new DateTime();
            if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
            {
                objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;

                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", App_GlobalResources.ResMessagesEnglish.UserNameRequired);
                #endregion

                return objLoginResponse;
            }

            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = new UserMaster();

                    string strUserName = Common.Library.GetSafeText(Convert.ToString(objUserMasterEntity.UserName.ToLower().Trim()));
                    objUserMaster = (from x in dbml.UserMasters
                                     where x.UserName.ToLower().Trim() == strUserName
                                     select x).FirstOrDefault();



                    if (objUserMaster != null)
                    {

                        if (objUserMaster.IsInActive)
                        {
                            objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objLoginResponse;
                        }

                        strOldPasword = objUserMaster.PIN;
                        //strNewPassword = System.Guid.NewGuid().ToString().Replace("-", "").Substring(0, 7);
                        strNewPassword = GenerateRandomNo().ToString();
                        objUserMaster.PIN = strNewPassword;
                        objUserMaster.UpdatedBy = objUserMaster.UserID;
                        dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                        objUserMaster.UpdatedDate = dtCurrentUTC;
                        dbml.SaveChanges();

                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objLoginResponse.ErrorMsg = string.Empty;

                        objUserMasterEntity.PIN = strNewPassword;
                        objUserMasterEntity.FirstName = objUserMaster.FirstName;
                        objUserMasterEntity.LastName = objUserMaster.LastName;
                        objUserMasterEntity.UserName = objUserMaster.UserName;
                        objUserMasterEntity.EmailID = objUserMaster.EmailID;

                        #region Audit Login Logs
                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = objUserMaster.UserID;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.OldPassword = strOldPasword;
                        objAuditLogin.NewPassword = strNewPassword;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();
                        #endregion

                        #region Audit IPAD Sync Logs
                        IPADSyncData objIPADSyncData = new IPADSyncData();
                        objIPADSyncData.UserId = objUserMaster.UserID;
                        objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                        objIPADSyncData.IsForgotPassword = true;

                        CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                        #endregion
                    }
                    else
                    {
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.NoSuchUserNameExists;

                        #region Audit Login Logs
                        AuditLogin objAuditLogin = new AuditLogin();
                        objAuditLogin.UserID = 0;
                        objAuditLogin.AuditDateTime = DateTime.UtcNow;
                        objAuditLogin.LoginUserName = strUserName;
                        objAuditLogin.ErrorMsg = App_GlobalResources.ResMessagesEnglish.NoSuchUserNameExists;

                        dbml.AuditLogins.Add(objAuditLogin);
                        dbml.SaveChanges();
                        #endregion

                        #region Audit IPAD Sync Logs
                        IPADSyncData objIPADSyncData = new IPADSyncData();
                        objIPADSyncData.UserId = 0;
                        objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                        objIPADSyncData.IsForgotPassword = false;
                        objIPADSyncData.LoginUserName = strUserName;
                        objIPADSyncData.ErrorMsg = App_GlobalResources.ResMessagesEnglish.NoSuchUserNameExists;

                        CommonAuditLog.AddIPADSyncAuditLog(objIPADSyncData);
                        #endregion
                    }

                    //#region "Add Logs"
                    //IPADSyncData objSyncData = new IPADSyncData();

                    //objSyncData.UserId = objUserMaster.UserID;
                    //objSyncData.IsPartialSync = !string.IsNullOrEmpty(objUserMasterEntity.UpdateDate) ? true : false;
                    //objSyncData.IsForgotPassword = true;
                    //objSyncData.SuccessMsg = "Old Password : " + strOldPasword + " New Password : " + strNewPassword;
                    //objSyncData.SyncCurrentDateTime = dtCurrentUTC;
                    //IPADSyncService obj = new IPADSyncService();
                    //obj.AddLogs(objSyncData);
                    //#endregion

                    return objLoginResponse;
                }
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objUserMasterEntity.UserName.ToLower().Trim()));

                #region Audit Login Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditLogin objAuditLogin = new AuditLogin();
                    objAuditLogin.UserID = 0;
                    objAuditLogin.AuditDateTime = DateTime.UtcNow;
                    objAuditLogin.LoginUserName = strUserName;
                    objAuditLogin.ErrorMsg = ex.Message.ToString();

                    dbml.AuditLogins.Add(objAuditLogin);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, "", ex.Message.ToString());
                #endregion

                objLoginResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                return objLoginResponse;
            }
        }

        public int GenerateRandomNo()
        {
            int _min = 1000;
            int _max = 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }

        #endregion

        #region "SyncDeviceInformation"
        public DeviceInformationResponse SyncDeviceInformation(DeviceInformationRequest objDeviceInformation)
        {
            DeviceInformationResponse objResponse = new DeviceInformationResponse();
            try
            {
                if (!string.IsNullOrWhiteSpace(objDeviceInformation.ApplicationVersion))
                {
                    objDeviceInformation.ApplicationVersion = objDeviceInformation.ApplicationVersion.TrimStart().TrimEnd().Trim();
                }

                #region "Request Validation"
                if (objDeviceInformation.UserId == 0)
                {
                    objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    objResponse.IsSuccess = false;
                    return objResponse;
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserApplicationDetail objDetail = (from x in dbml.UserApplicationDetails
                                                       where x.UserID == objDeviceInformation.UserId
                                                       select x).FirstOrDefault();

                    AppVersion objAppVersion = (from x in dbml.AppVersions
                                                where x.Version == objDeviceInformation.ApplicationVersion
                                                select x).FirstOrDefault();

                    if (objDetail == null)
                    {
                        objDetail = new UserApplicationDetail();
                    }
                    else
                    {
                        if (objAppVersion != null && objAppVersion.AppVersionID < (objDetail.AssignedVersion.HasValue ? objDetail.AssignedVersion.Value : 0)
                            && !objDetail.IsUpdated)
                        {
                            AppVersion objApplication = (from a in dbml.AppVersions
                                                         where a.AppVersionID == objDetail.AssignedVersion.Value
                                                         select a).FirstOrDefault();
                            if (objApplication != null)
                            {
                                objResponse.DownloadURL = objApplication.DownloadURL;
                                objResponse.AppVersion = objApplication.Version;
                                objResponse.ReleaseNote = objApplication.WhatsNew;
                            }
                            objResponse.DisplayMessage = Common.Library.GetConfigValue("BuilUpgradeDisplayMessage");
                        }
                        else
                        {
                            //Should be set to true only when user updated on his device
                            objDetail.IsUpdated = true;
                            objDetail.CurrentVersion = objAppVersion.AppVersionID;
                        }
                    }

                    objDetail.UserID = objDeviceInformation.UserId;
                    objDetail.DeviceToken = objDeviceInformation.DeviceToken;
                    objDetail.DeviceUniqueId = objDeviceInformation.DeviceUniqueId;
                    objDetail.ApplicationVersion = objDeviceInformation.ApplicationVersion;
                    objDetail.IOSVersion = objDeviceInformation.IOSVersion;
                    if (objDeviceInformation.UpdateType == 1) { objDetail.LastLoginDate = DateTime.Now; }
                    else if (objDeviceInformation.UpdateType == 2) { objDetail.LastSyncDate = DateTime.Now; }

                    if (objDetail.UserApplicationDetailID == 0)
                    {
                        dbml.UserApplicationDetails.Add(objDetail);
                    }

                    dbml.SaveChanges();
                    objResponse.ErrorMsg = "";
                    objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                    objResponse.IsSuccess = true;
                }
            }
            catch (Exception ex)
            {
                objResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objResponse.IsSuccess = false;
            }
            return objResponse;
        }
        #endregion

        #region Make SRC ZIP File
        public void MakeSRCZIPFile()
        {
            string strMainpath = Convert.ToString(ConfigurationManager.AppSettings["ServicePath"].ToString()) + @"\Content\";

            try
            {
                if (System.IO.Directory.Exists(strMainpath + "SRCZip"))
                    DeleteSRCZip(new DirectoryInfo(strMainpath + "SRCZip"));

                if (File.Exists(strMainpath + @"\SRCZIP" + ".zip"))
                    File.Delete(strMainpath + @"\SRCZIP" + ".zip");

                if (!System.IO.Directory.Exists(strMainpath + "SRCZip"))
                    System.IO.Directory.CreateDirectory(strMainpath + "SRCZip");

                string srcZipPath = strMainpath + @"SRCZip\";

                if (!System.IO.Directory.Exists(srcZipPath + "BrandStyle"))
                    System.IO.Directory.CreateDirectory(srcZipPath + "BrandStyle");

                string[] brandStyleFiles = System.IO.Directory.GetFiles(strMainpath + "BrandStyle");

                if (brandStyleFiles.Count() > 0)
                {
                    foreach (string file in brandStyleFiles)
                    {
                        string fileName = Path.GetFileName(file);
                        string destFile = Path.Combine(srcZipPath + "BrandStyle", fileName);
                        if (!File.Exists(destFile))
                            File.Copy(file, destFile, false);
                    }
                }

                if (!System.IO.Directory.Exists(srcZipPath + "Category"))
                    System.IO.Directory.CreateDirectory(srcZipPath + "Category");

                string[] categoryFiles = System.IO.Directory.GetFiles(strMainpath + "Category");

                if (categoryFiles.Count() > 0)
                {
                    foreach (string file in categoryFiles)
                    {
                        string fileName = Path.GetFileName(file);
                        string destFile = Path.Combine(srcZipPath + "Category", fileName);
                        if (!File.Exists(destFile))
                            File.Copy(file, destFile, false);
                    }
                }

                if (!System.IO.Directory.Exists(srcZipPath + "Product"))
                    System.IO.Directory.CreateDirectory(srcZipPath + "Product");

                string[] productyFiles = System.IO.Directory.GetFiles(strMainpath + "Product");

                if (productyFiles.Count() > 0)
                {
                    foreach (string file in productyFiles)
                    {
                        string fileName = Path.GetFileName(file);
                        string destFile = Path.Combine(srcZipPath + "Product", fileName);
                        if (!File.Exists(destFile))
                            File.Copy(file, destFile, false);
                    }
                }

                if (!System.IO.Directory.Exists(srcZipPath + "SalesDocument"))
                    System.IO.Directory.CreateDirectory(srcZipPath + "SalesDocument");

                string[] salesDocumentFiles = System.IO.Directory.GetFiles(strMainpath + "SalesDocument");

                if (salesDocumentFiles.Count() > 0)
                {
                    foreach (string file in salesDocumentFiles)
                    {
                        string fileName = Path.GetFileName(file);
                        string destFile = Path.Combine(srcZipPath + "SalesDocument", fileName);
                        if (!File.Exists(destFile))
                            File.Copy(file, destFile, false);
                    }
                }

                if (!File.Exists(strMainpath + @"\SRCZIP" + ".zip"))
                    ZipFile.CreateFromDirectory(strMainpath + @"\SRCZIP", strMainpath + @"\SRCZIP" + ".zip", CompressionLevel.Optimal, false);


            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        /// <summary>
        /// Creates a ZIP archive containing source content files from different categories (Product, BrandStyle, Category, SalesDocument).
        /// The method handles the entire process from reading database records to creating the final ZIP file.
        /// </summary>
        /// <remarks>
        /// The process involves three main steps:
        /// 1. Reading file paths from database
        /// 2. Copying files to a structured folder hierarchy
        /// 3. Creating a ZIP archive of the organized files
        /// 
        /// The method uses the following folder structure:
        /// - SRCZip/
        ///   - Product/
        ///   - BrandStyle/
        ///   - Category/
        ///   - SalesDocument/
        /// </remarks>
        public void CreateSRCZIPFile()
        {
            string strMainpath = ConfigurationManager.AppSettings["ServicePath"].ToString();
            try
            {
                var fileMap = GetFilePathsFromDatabase(ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString());
                log.Info("SRCGENLog:Completed process of reading file names from DB.");

                if (!fileMap.Any())
                {
                    log.Info("SRCGENLog:No files to copy.");
                    return;
                }

                log.Info("SRCGENLog:Start creating SRCZip folder.");
                CopyAndLogFiles(fileMap, strMainpath);


                log.Info("SRCGENLog:Start creating SRCZip.zip file.");
                ZipSRCFolder(strMainpath);

            }
            catch (Exception ex)
            {
                log.Error($"SRCGENLog:Critical error: {ex.StackTrace}");
            }
        }

        #endregion

        #region Get User Device Details
        public List<UserApplicationDetail> GetUserApplicationDetails()
        {
            List<UserApplicationDetail> lst = new List<UserApplicationDetail>();

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                lst = dbml.UserApplicationDetails.Where(p => !string.IsNullOrEmpty(p.DeviceToken)).OrderByDescending(p => p.LastLoginDate).GroupBy(x => x.DeviceToken, (key, group) => group.FirstOrDefault()).ToList();
            }

            return lst;
        }

        private void DeleteSRCZip(DirectoryInfo directoryInfo)
        {
            foreach (FileInfo file in directoryInfo.GetFiles())
            {
                File.SetAttributes(file.FullName, FileAttributes.Normal);
                file.Delete();
            }

            foreach (DirectoryInfo subfolder in directoryInfo.GetDirectories())
            {
                DeleteSRCZip(subfolder);
            }
        }

        #endregion

        #region Get Rack and PopItems for Version 7.2
        /// <summary>
        /// Get Rack and PopItems for Version 7.2
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse GetRackPopItem(UserMasterEntity objUserMasterEntity)
        {
            LoginResponse objLoginResponse = new LoginResponse();

            try
            {
                #region "Request Validation"
                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objLoginResponse;
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());

                    DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                    objUserMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objLoginResponse;
                        }
                        ObjectParameter parameter1 = new ObjectParameter("TotalPage", typeof(int));

                        #region "LnkRackItems"
                        List<LnkRackItems> lnkRackItems = (from ritem in dbml.GetLnkRackItemData(false, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC)
                                                           select new MetaData.LnkRackItems
                                                           {
                                                               ID = ritem.ID,
                                                               BrandIStyleID = ritem.BrandIStyleID,
                                                               ProductID = ritem.ProductID,
                                                               IsDeleted = ritem.IsDeleted ?? false,
                                                               Status = ritem.Status ?? false,
                                                               SortOrder = Convert.ToInt32(ritem.SortOrder)
                                                           }).ToList();
                        objLoginResponse.LnkRackItems = lnkRackItems;
                        #endregion

                        #region "LnkPopItems"
                        List<MetaData.LnkPopItems> lnkPopItems = (from ritem in dbml.GetLnkPopItemData(false, null, null, objUserMasterEntity.UpdatedDate, parameter1, dtCurrentUTC)
                                                                  select new MetaData.LnkPopItems
                                                                  {
                                                                      ID = ritem.ID,
                                                                      BrandIStyleID = ritem.BrandIStyleID,
                                                                      ProductID = ritem.ProductID,
                                                                      IsDeleted = ritem.IsDeleted ?? false,
                                                                      Hierarchy1 = ritem.Hierarchy1,
                                                                      Hierarchy2 = ritem.Hierarchy2,
                                                                      Hierarchy3 = ritem.Hierarchy3,
                                                                      Hierarchy4 = ritem.Hierarchy4,
                                                                      Hierarchy5 = ritem.Hierarchy5,
                                                                  }).ToList();
                        objLoginResponse.LnkPopItems = lnkPopItems;
                        #endregion



                        objLoginResponse.ErrorMsg = string.Empty;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        return objLoginResponse;
                    }
                    else
                    {
                        objLoginResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                    }
                }
                return objLoginResponse;
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                string strUserName = Common.Library.GetSafeText(objUserMasterEntity.UserName.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(objUserMasterEntity.PIN.ToLower().Trim());
                objLoginResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objLoginResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                if (!string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
                    objLoginResponse.lastSyncUTCDate = null;
            }
            return objLoginResponse;
        }
        #endregion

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


        #region Get Authorization Code

        public AuthorizationCodeResponse GetAuthorizationCode(AuthorizationCodeEntity objAuthorizationCode)
        {
            AuthorizationCodeResponse authorizationCodeResponse = new AuthorizationCodeResponse();
            try
            {
                if (string.IsNullOrEmpty(objAuthorizationCode.UserName))
                {
                    authorizationCodeResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return authorizationCodeResponse;
                }

                if (string.IsNullOrEmpty(objAuthorizationCode.PIN))
                {
                    authorizationCodeResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return authorizationCodeResponse;
                }
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(objAuthorizationCode.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objAuthorizationCode.PIN.ToLower().Trim());

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null && objUserMaster.IsInActive)
                    {
                        authorizationCodeResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                        authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                        return authorizationCodeResponse;
                    }

                    if (objUserMaster != null)
                    {
                        var squareConfigurations = (from x in dbml.SquareConfigurations
                                                    select x).ToList();

                        if (squareConfigurations.Count > 0)
                        {
                            var urlMobileAuth = squareConfigurations.Find(x => x.KEYName == "URLMobileAuthorization").KEYValue;
                            var locationId = "";
                            var squareVersion = squareConfigurations.Find(x => x.KEYName == "SquareVersion").KEYValue;
                            var uRLRefreshToken = squareConfigurations.Find(x => x.KEYName == "URLRefreshToken").KEYValue;
                            var urlLocation = squareConfigurations.Find(x => x.KEYName == "URLLocation").KEYValue;


                            UserSquare objUserSquare = (from x in dbml.UserSquare
                                                        where x.UserID == objUserMaster.UserID
                                                        select x).FirstOrDefault();
                            string authorization = "";
                            if (objUserSquare == null)
                            {
                                authorization = "Bearer " + objAuthorizationCode.AccessToken;
                                locationId = GetLocationSquareUp(urlLocation, squareVersion, objAuthorizationCode.AccessToken);
                                if (!string.IsNullOrEmpty(locationId))
                                {
                                    UserSquare objAddUserSquare = new UserSquare();
                                    objAddUserSquare.UserID = objUserMaster.UserID;
                                    objAddUserSquare.AccessToken = objAuthorizationCode.AccessToken;
                                    objAddUserSquare.TokenType = objAuthorizationCode.TokenType;
                                    objAddUserSquare.ExpiresAt = Convert.ToDateTime(objAuthorizationCode.ExpiresAt);
                                    objAddUserSquare.MerchantId = objAuthorizationCode.MerchantId;
                                    objAddUserSquare.RefreshToken = objAuthorizationCode.RefreshToken;
                                    objAddUserSquare.CreatedDate = DateTime.UtcNow;
                                    objAddUserSquare.CreatedByName = objUserMaster.FirstName + " " + objUserMaster.LastName;
                                    objAddUserSquare.ClientId = objAuthorizationCode.ClientId;
                                    objAddUserSquare.ClientSecret = objAuthorizationCode.ClientSecret;
                                    objAddUserSquare.LocationId = locationId;

                                    dbml.UserSquare.Add(objAddUserSquare);
                                    dbml.SaveChanges();
                                }
                            }
                            else
                            {
                                locationId = objUserSquare.LocationId;
                                if (!String.IsNullOrEmpty(objUserSquare.AccessToken) && DateTime.Now.Date < objUserSquare.ExpiresAt.Date)
                                {
                                    authorization = "Bearer " + objUserSquare.AccessToken;

                                }
                                else
                                {
                                    using (var wb = new WebClient())
                                    {
                                        var dataRefreshToken = new NameValueCollection();
                                        dataRefreshToken["refresh_token"] = objUserSquare.RefreshToken;
                                        dataRefreshToken["client_id"] = objUserSquare.ClientId;
                                        dataRefreshToken["client_secret"] = objUserSquare.ClientSecret;
                                        dataRefreshToken["grant_type"] = "refresh_token";
                                        wb.Headers.Add("Square-Version", squareVersion);

                                        // change started ak for tls on 17 - 6 -21

                                        ServicePointManager.Expect100Continue = true;
                                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                        // ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                                        //change end
                                        var response = wb.UploadValues(uRLRefreshToken, "POST", dataRefreshToken);
                                        string responseRefreshTokenString = Encoding.UTF8.GetString(response);

                                        if (responseRefreshTokenString.Contains("access_token"))
                                        {
                                            var objRefreshToken = JsonConvert.DeserializeObject<RefershTokenModel>(responseRefreshTokenString);

                                            if (!string.IsNullOrEmpty(objRefreshToken.access_token))
                                            {
                                                authorization = "Bearer " + objRefreshToken.access_token;
                                                objUserSquare.AccessToken = objRefreshToken.access_token;
                                                objUserSquare.TokenType = objRefreshToken.token_type;
                                                objUserSquare.ExpiresAt = Convert.ToDateTime(objRefreshToken.expires_at);
                                                objUserSquare.MerchantId = objRefreshToken.merchant_id;
                                                objUserSquare.UpdatedDate = DateTime.UtcNow;
                                                objUserSquare.UpdatedByName = objUserMaster.FirstName + " " + objUserMaster.LastName;
                                                dbml.SaveChanges();
                                            }
                                        }
                                        else
                                        {
                                            authorizationCodeResponse.ErrorMsg = "Error in Refresh Token.";
                                            log.Error(objUserMaster.UserID + ": " + responseRefreshTokenString);
                                            authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                                        }
                                    }
                                }

                            }
                            if (!string.IsNullOrEmpty(locationId))
                            {
                                using (var wb = new WebClient())
                                {
                                    var data = new NameValueCollection();
                                    data["location_id"] = locationId;
                                    wb.Headers.Add("Authorization", authorization);
                                    wb.Headers.Add("Square-Version", squareVersion);

                                    //added by ak for tls error issue on 17-06-2021.

                                    ServicePointManager.Expect100Continue = true;
                                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                    //end change
                                    var response = wb.UploadValues(urlMobileAuth, "POST", data);
                                    string responseInString = Encoding.UTF8.GetString(response);

                                    if (responseInString.Contains("authorization_code"))
                                    {
                                        var objAuth = JsonConvert.DeserializeObject<AuthorizationModel>(responseInString);

                                        if (!string.IsNullOrEmpty(objAuth.authorization_code))
                                        {
                                            SquareAuthorization objSquareAuthorization = new SquareAuthorization();
                                            objSquareAuthorization.AuthorizationCode = objAuth.authorization_code;
                                            objSquareAuthorization.ExpiresAt = objAuth.expires_at;
                                            authorizationCodeResponse.squareAuthorization = objSquareAuthorization;

                                            authorizationCodeResponse.ErrorMsg = string.Empty;
                                            authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                                        }
                                        return authorizationCodeResponse;
                                    }
                                    else
                                    {
                                        log.Info(objUserMaster.UserID + ": " + responseInString);
                                        authorizationCodeResponse.ErrorMsg = "Not Authorized";
                                        authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                                        return authorizationCodeResponse;
                                    }
                                }
                            }
                            else
                            {
                                authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                                authorizationCodeResponse.ErrorMsg = "Location is not correct.";
                                return authorizationCodeResponse;
                            }
                        }
                        else
                        {
                            authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            authorizationCodeResponse.ErrorMsg = "Please update squareConfigurations table.";
                            return authorizationCodeResponse;
                        }
                    }
                    else
                    {
                        authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        authorizationCodeResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return authorizationCodeResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message.ToString());
                authorizationCodeResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                authorizationCodeResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
            }

            return authorizationCodeResponse;
        }
        #endregion

        public string GetLocationSquareUp(string urlLocation, string squareVersion, string accessToken)
        {
            string locationId = "";
            string authorization = "Bearer " + accessToken;


            using (var wb = new WebClient())
            {
                //added by ak for tls error issue on 17-06-2021.
                //  ServicePointManager.Expect100Continue = true;
                //  ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //end change

                wb.Headers.Add("Authorization", authorization);
                wb.Headers.Add("Square-Version", squareVersion);
                var response = wb.DownloadString(urlLocation);
                string responseInString = response;

                if (responseInString.Contains("id"))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    dynamic item = serializer.Deserialize<object>(responseInString);
                    if (!string.IsNullOrEmpty(Convert.ToString(item["location"]["id"])))
                    {
                        locationId = Convert.ToString(item["location"]["id"]);
                    }
                }
            }
            return locationId;
        }

        #region Get Payment Detail
        public PaymentDetailResponse GetPaymentDetail(PaymentDetailEntity objPaymentDetail)
        {
            PaymentDetailResponse paymentDetailResponse = new PaymentDetailResponse();
            try
            {
                if (string.IsNullOrEmpty(objPaymentDetail.UserName))
                {
                    paymentDetailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return paymentDetailResponse;
                }

                if (string.IsNullOrEmpty(objPaymentDetail.PIN))
                {
                    paymentDetailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return paymentDetailResponse;
                }
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(objPaymentDetail.UserName.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(objPaymentDetail.PIN.ToLower().Trim());

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null && objUserMaster.IsInActive)
                    {
                        paymentDetailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                        paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                        return paymentDetailResponse;
                    }

                    if (objUserMaster != null)
                    {
                        var squareConfigurations = (from x in dbml.SquareConfigurations
                                                    select x).ToList();

                        if (squareConfigurations.Count > 0)
                        {
                            var urlPayment = squareConfigurations.Find(x => x.KEYName == "URLPayment").KEYValue;
                            var squareVersion = squareConfigurations.Find(x => x.KEYName == "SquareVersion").KEYValue;

                            UserSquare objUserSquare = (from x in dbml.UserSquare
                                                        where x.UserID == objUserMaster.UserID
                                                        select x).FirstOrDefault();
                            if (objUserSquare != null && !string.IsNullOrEmpty(objUserSquare.AccessToken))
                            {
                                var authorization = "Bearer " + objUserSquare.AccessToken;


                                using (var wb = new WebClient())
                                {
                                    //added by ak for tls error issue on 17-06-2021.
                                    //    ServicePointManager.Expect100Continue = true;
                                    //  ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                    //end change

                                    string url = String.Format(urlPayment, objPaymentDetail.TenderId);
                                    wb.Headers.Add("Authorization", authorization);
                                    wb.Headers.Add("Square-Version", squareVersion);
                                    var response = wb.DownloadString(url);
                                    string responseInString = response;

                                    if (responseInString.Contains("auth_result_code"))
                                    {
                                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                                        dynamic item = serializer.Deserialize<object>(responseInString);
                                        if (!string.IsNullOrEmpty(Convert.ToString(item["payment"]["card_details"]["auth_result_code"])))
                                        {
                                            PaymentDetail paymentDetail = new PaymentDetail();
                                            paymentDetail.AuthResultCode = Convert.ToString(item["payment"]["card_details"]["auth_result_code"]);
                                            paymentDetail.ReceiptNumber = Convert.ToString("#" + item["payment"]["receipt_number"]);
                                            paymentDetail.CardBrand = Convert.ToString(item["payment"]["card_details"]["card"]["card_brand"]);
                                            paymentDetail.CCLastFourDigit = Convert.ToString(item["payment"]["card_details"]["card"]["last_4"]);
                                            paymentDetailResponse.paymentDetail = paymentDetail;
                                            paymentDetailResponse.ErrorMsg = string.Empty;
                                            paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                                        }
                                    }
                                    else
                                    {
                                        log.Info(objUserMaster.UserID + ": " + responseInString);
                                        paymentDetailResponse.ErrorMsg = "Not Authorized";
                                        paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                                        return paymentDetailResponse;
                                    }
                                }
                            }
                            else
                            {
                                log.Info(objUserMaster.UserID + ": " + "Access Tokeen is empty.");
                                paymentDetailResponse.ErrorMsg = "Access Tokeen is empty.";
                                paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                                return paymentDetailResponse;
                            }
                        }
                        else
                        {

                            paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            paymentDetailResponse.ErrorMsg = "Please update squareConfigurations table.";
                            return paymentDetailResponse;
                        }
                    }
                    else
                    {
                        paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        paymentDetailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return paymentDetailResponse;
                    }

                }

            }
            catch (Exception ex)
            {
                log.Error(ex.Message.ToString());
                paymentDetailResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                paymentDetailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
            }

            return paymentDetailResponse;
        }
        #endregion


        #region Generate SRC Zip Methods

        /// <summary>
        /// Retrieves file paths from the database for different content types.
        /// </summary>
        /// <param name="connStr">Database connection string</param>
        /// <returns>Dictionary where key is content type (Product, BrandStyle, etc.) and value is list of file paths</returns>
        private Dictionary<string, List<string>> GetFilePathsFromDatabase(string connStr)
        {
            var fileMap = new Dictionary<string, List<string>>();
            var queries = new Dictionary<string, string>
            {
                ["Product"] = @"SELECT PD.DOCUMENTFILEPATH FROM DBO.PRODUCTMASTER PM
                        INNER JOIN DBO.PRODUCTADDITIONALDOCUMENT PD ON PD.PRODUCTID=PM.PRODUCTID
                        WHERE PM.UOM !='HID' AND PM.ISDELETED = 0 AND LEN(ISNULL(PD.DOCUMENTFILEPATH,''))>0 AND PM.CATID !=-99",
                ["SalesDocument"] = @"SELECT PD.DOCUMENTFILEPATH FROM DBO.PRODUCTMASTER PM
                        INNER JOIN DBO.PRODUCTADDITIONALDOCUMENT PD ON PD.PRODUCTID=PM.PRODUCTID
                        WHERE PM.UOM !='HID' AND PM.ISDELETED = 0 AND LEN(ISNULL(PD.DOCUMENTFILEPATH,''))>0 AND PM.CATID =-99",
                ["BrandStyle"] = "SELECT IMAGEFILEPATH FROM BRANDSTYLEMASTER WHERE [ISDELETED]=0 AND LEN(ISNULL(IMAGEFILEPATH,''))>0",
                ["Category"] = "SELECT IMAGEFILEPATH FROM DBO.CATEGORYMASTER WHERE LEN(ISNULL(IMAGEFILEPATH,''))>0 AND CATEGORYSTATUS=1"
            };

            string fileName;
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                foreach (var query in queries)
                {
                    using (var cmd = new SqlCommand(query.Value, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string url = reader.GetString(0);
                            if (!string.IsNullOrWhiteSpace(url))
                            {
                                try
                                {
                                    fileName = Path.GetFileName(url);
                                    if (!string.IsNullOrWhiteSpace(fileName))
                                    {
                                        if (!fileMap.ContainsKey(query.Key))
                                            fileMap[query.Key] = new List<string>();

                                        if (!fileMap[query.Key].Contains(fileName))
                                            fileMap[query.Key].Add(fileName);
                                    }
                                    else
                                    {
                                        log.Info($"Invalid URL format: {url}");
                                    }
                                }
                                catch (Exception ex)
                                {

                                    log.Error($"Invalid URL format: {url}");
                                    log.Error($"Unexpected error during file copy operations: {ex.Message}");
                                    continue;
                                }
                            }
                        }
                    }
                }
            }
            return fileMap;
        }

        /// <summary>
        /// Copies files to their respective folders in the SRCZip directory structure.
        /// </summary>
        /// <param name="fileMap">Dictionary of content types and their file paths</param>
        /// <param name="basePath">Base path for file operations</param>
        private void CopyAndLogFiles(Dictionary<string, List<string>> fileMap, string basePath)
        {
            var fileCopyTasks = new List<Task>();

            var groupedFiles = fileMap
                .SelectMany(entry => entry.Value.Select(file => new
                {
                    Path = entry.Key,
                    File = file,
                }))
                .GroupBy(x => x.Path)
                .ToList();

            string contentPath = Path.Combine(basePath, "Content");
            string srcZipFolder = Path.Combine(contentPath, "SRCZip");

            if (!Directory.Exists(srcZipFolder))
                Directory.CreateDirectory(srcZipFolder);

            foreach (var group in groupedFiles)
            {
                string activeFolder = Path.Combine(srcZipFolder, group.Key);
                if (Directory.Exists(activeFolder)) Directory.Delete(activeFolder, true);

                Directory.CreateDirectory(activeFolder);

                foreach (var entry in group)
                {
                    string file = entry.File;
                    string sourceFile = Path.Combine(contentPath, entry.Path, file);
                    string destFile = Path.Combine(activeFolder, file);
                    if (File.Exists(sourceFile))
                    {
                        CopyFileAsync(sourceFile, destFile, file, activeFolder);
                    }
                }
            }
            log.Info("SRCGENLog:SRCZip folder created successfully.");
        }

        /// <summary>
        /// Copies files to their respective folders in the SRCZip directory structure.
        /// </summary>
        /// <param name="fileMap">Dictionary of content types and their file paths</param>
        /// <param name="basePath">Base path for file operations</param>
        private void CopyFileAsync(string sourceFile, string destFile, string fileName,
            string activeFolder)
        {
            try
            {
                File.Copy(sourceFile, destFile, true);
            }
            catch (UnauthorizedAccessException uaEx)
            {
                log.Error($"SRCGENLog:Access error moving {fileName}: {uaEx.Message}");
            }
            catch (Exception ex)
            {
                log.Error($"SRCGENLog:Error copying {fileName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a ZIP archive of the SRCZip folder.
        /// </summary>
        /// <param name="basePath">Base path containing the Content folder</param>
        private void ZipSRCFolder(string basePath)
        {
            string contentPath = Path.Combine(basePath, "Content");
            string srcZipFolder = Path.Combine(contentPath, "SRCZip");

            // Create SRCZip.zip
            string zipPath = Path.Combine(contentPath, "SRCZip.zip");
            try
            {
                if (File.Exists(zipPath))
                    File.Delete(zipPath);
                ZipFile.CreateFromDirectory(srcZipFolder, zipPath, CompressionLevel.Optimal, false);

                log.Info("SRCGENLog:SRCZip.zip created successfully.");
            }
            catch (Exception ex)
            {
                log.Error($"SRCGENLog:Error creating zip: {ex.Message}");
            }
        }
        #endregion

        private string Truncate(string value, int maxLength = 500)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }
    }
}

