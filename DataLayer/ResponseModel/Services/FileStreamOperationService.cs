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
using DataLayer.ResponseModel.Services;


namespace DataLayer.Services
{
    public class FileStreamOperationServices
    {
        #region Contructor
        public FileStreamOperationServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(FileStreamOperationServices));
        #endregion

        #region "Write File Validation"

        public FileStreamOperationResponse AddFileValidation(FileStreamOperationResponse objOrderMasterEntity)
        {
            FileStreamOperationResponse objFileStreamOperationResponse = new FileStreamOperationResponse();

            #region "Request Validation"
            if (string.IsNullOrEmpty(objOrderMasterEntity.UserName))
            {
                objFileStreamOperationResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objFileStreamOperationResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

            }

            if (string.IsNullOrEmpty(objOrderMasterEntity.PIN))
            {
                objFileStreamOperationResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objFileStreamOperationResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            }
            return objFileStreamOperationResponse;
            #endregion


        }

        #endregion

        #region "Write File"
        public FileStreamOperationResponse WriteFile(FileStreamOperationResponse objIN)
        {
            FileStreamOperationResponse objFile = new FileStreamOperationResponse();
            objFile = AddFileValidation(objIN);

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            System.Text.StringBuilder sbSuccess = new System.Text.StringBuilder();
            System.Text.StringBuilder sbError = new System.Text.StringBuilder();

            if (!string.IsNullOrEmpty(objFile.ErrorMsg))
                return objFile;
            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objIN.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objIN.PIN.ToLower().Trim()));
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objFile;
                        }

                        string strFTP = System.Web.Hosting.HostingEnvironment.MapPath("~/Content");

                        if (objIN.FileType == (int)Common.Library.FileType.Product)
                        {
                            strFTP += "/Product/" + objIN.FileName;
                        }
                        else if (objIN.FileType == (int)Common.Library.FileType.Customer)
                        {
                            strFTP += "/Customer/" + objIN.FileName;
                        }
                        else if (objIN.FileType == (int)Common.Library.FileType.Category)
                        {
                            strFTP += "/Category/" + objIN.FileName;
                        }
                        else if (objIN.FileType == (int)Common.Library.FileType.BrandStyle)
                        {
                            strFTP += "/BrandStyle/" + objIN.FileName;
                        }
                        else if (objIN.FileType == (int)Common.Library.FileType.SalesDocument)
                        {
                            strFTP += "/SalesDocument/" + objIN.FileName;
                        }
                        else if (objIN.FileType == (int)Common.Library.FileType.Signature)
                        {
                            strFTP += "/Signature/" + objIN.FileName;
                        }
                        else if (objIN.FileType == (int)Common.Library.FileType.CallActivity)
                        {
                            strFTP += "/CallActivity/" + objIN.FileName;                           
                        }

                        if (objIN.FileType == (int)Common.Library.FileType.Customer)
                        {
                            if (objIN.IsDelete == "true" || objIN.IsDelete == "1")
                            { // do nothing as file is soft deleted
                            }
                            else
                            {
                                byte[] buffer = System.Convert.FromBase64String(objIN.FileByteStream);

                                using (FileStream fileStream = System.IO.File.Create(strFTP))
                                {
                                    fileStream.Write(buffer, 0, buffer.Length);
                                }
                            }
                        }
                        else
                        {
                            byte[] buffer = System.Convert.FromBase64String(objIN.FileByteStream);

                            using (FileStream fileStream = System.IO.File.Create(strFTP))
                            {
                                fileStream.Write(buffer, 0, buffer.Length);
                            }
                        }


                        //FtpWebRequest ftp = (FtpWebRequest)FtpWebRequest.Create(strFTP);
                        //ftp.Credentials = new NetworkCredential(Common.Library.GetConfigValue("ftpusername"), Common.Library.GetConfigValue("ftppassword"));

                        //ftp.KeepAlive = true;
                        //ftp.UseBinary = true;
                        //ftp.Method = WebRequestMethods.Ftp.UploadFile;



                        //using (Stream ftpstream = ftp.GetRequestStream())
                        //{
                        //    ftpstream.Write(buffer, 0, buffer.Length);
                        //    ftpstream.Close();
                        //    objFile.ErrorMsg = string.Empty;
                        //    objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        //}

                        if (objIN.FileType == (int)Common.Library.FileType.Customer)
                        {
                            CustomerDocument objCheck = (from x in dbml.CustomerDocuments
                                                         where x.DeviceDocumentID.ToLower() == objIN.DeviceCustomerDocumentID.ToLower()
                                                         select x).FirstOrDefault();

                            long CustomerID = 0;
                            if (dbml.CustomerMasters.Where(p => p.DeviceCustomerID == objIN.DeviceCustomerID).Count() > 0)
                                CustomerID = dbml.CustomerMasters.Where(p => p.DeviceCustomerID == objIN.DeviceCustomerID).FirstOrDefault().CustomerID;

                            if (objCheck == null && CustomerID > 0)
                            {
                                DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                                CustomerDocument obj = new CustomerDocument();
                                try
                                {
                                    obj.CustomerDocumentPath = Common.Library.GetConfigValue("httppath") + "customer/" + objIN.FileName;
                                    obj.CustomerID = CustomerID;
                                    obj.OriginalFileName = Common.Library.GetConfigValue("httppath") + "customer/" + objIN.FileName;
                                    obj.CreateDateTime = dtCurrentUTC;
                                    obj.UpdateDateTime = dtCurrentUTC;
                                    obj.ImportedFrom = (int)Common.Library.ResourceType.IOSIpad;
                                    obj.DocumentType = objIN.DocumentType.Replace("|", "");
                                    obj.IsExported = false;
                                    if (objIN.IsDelete == "true" || objIN.IsDelete == "1")
                                    { obj.IsDelete = true; }
                                    else
                                        obj.IsDelete = false;
                                    obj.DeviceDocumentID = objIN.DeviceCustomerDocumentID;
                                    obj.UserId = objUserMaster.UserID;
                                    obj.Description = string.IsNullOrWhiteSpace(objIN.Description.Replace("|", "")) ? "-" : objIN.Description.Replace("|", "").Trim();
                                    obj.IsPublishedToChild = Convert.ToBoolean(objIN.IsPublishedToChild);
                                    dbml.CustomerDocuments.Add(obj);
                                    dbml.SaveChanges();

                                    #region Audit Customer Document Logs
                                    AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                                    objAuditCustomerDocument.UserID = objUserMaster.UserID;
                                    objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                                    objAuditCustomerDocument.CustomerDocumentID = 0;

                                    dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                                    dbml.SaveChanges();
                                    #endregion

                                }
                                catch (Exception e)//add production
                                {
                                    #region Audit Customer Document Logs
                                    AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                                    objAuditCustomerDocument.UserID = objUserMaster.UserID;
                                    objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                                    objAuditCustomerDocument.CustomerDocumentID = 0;
                                    objAuditCustomerDocument.ErrorMsg = e.Message;

                                    dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                                    dbml.SaveChanges();
                                    #endregion

                                }


                                lstSuccess.Add(objIN.DeviceCustomerDocumentID);
                                sbSuccess.Append(objIN.DeviceCustomerDocumentID);
                                objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                                objFile.lstSuccess = lstSuccess;

                                #region Audit IPAD Sync Logs
                                CommonAuditLog.AddIPADSyncCustomerDocumentLog(objUserMaster.UserID, 1, lstSuccess.Count.ToString(), lstError.Count.ToString(), 1);
                                #endregion
                            }
                            else if (CustomerID > 0)
                            {
                                DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                                objCheck.CustomerDocumentPath = Common.Library.GetConfigValue("httppath") + "customer/" + objIN.FileName;
                                objCheck.CustomerID = CustomerID;
                                objCheck.OriginalFileName = Common.Library.GetConfigValue("httppath") + "customer/" + objIN.FileName;
                                objCheck.UpdateDateTime = dtCurrentUTC;
                                objCheck.IsExported = false;
                                objCheck.Description = string.IsNullOrWhiteSpace(objIN.Description) ? "-" : objIN.Description;
                                if (objIN.IsDelete == "true" || objIN.IsDelete == "1")
                                { objCheck.IsDelete = true; }
                                else
                                    objCheck.IsDelete = false;
                                dbml.SaveChanges();

                                #region Audit Customer Document Logs
                                AuditCustomerDocument objAuditCustomerDocument = new AuditCustomerDocument();
                                objAuditCustomerDocument.UserID = objUserMaster.UserID;
                                objAuditCustomerDocument.AuditDateTime = DateTime.UtcNow;
                                objAuditCustomerDocument.CustomerDocumentID = objCheck.CustomerDocumentID;

                                dbml.AuditCustomerDocuments.Add(objAuditCustomerDocument);
                                dbml.SaveChanges();
                                #endregion

                                lstSuccess.Add(objIN.DeviceCustomerDocumentID);
                                sbSuccess.Append(objIN.DeviceCustomerDocumentID);
                                objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                                objFile.lstSuccess = lstSuccess;

                                #region Audit IPAD Sync Logs
                                CommonAuditLog.AddIPADSyncCustomerDocumentLog(objUserMaster.UserID, 1, lstSuccess.Count.ToString(), lstError.Count.ToString(), 1);
                                #endregion
                            }
                            else
                            {
                                objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.CanNotSyncDocument;
                                objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;

                                #region Audit IPAD Sync Logs
                                CommonAuditLog.AddIPADSyncCustomerDocumentLog(objUserMaster.UserID, 1, "", App_GlobalResources.ResMessagesEnglish.CanNotSyncDocument, 1);
                                #endregion
                            }
                        }
                        else if (objIN.FileType == (int)Common.Library.FileType.Signature)
                        {
                            OrderMaster objOMchk = (from x in dbml.OrderMasters
                                                    where x.DeviceOrderID.ToLower() == objIN.DeviceOrderID.ToLower()
                                                    select x).FirstOrDefault();

                            if (objOMchk != null)
                            {
                                objOMchk.CustomerSignatureFilePath = Common.Library.GetConfigValue("httppath") + "Signature/" + objIN.FileName;
                                dbml.SaveChanges();

                                lstSuccess.Add("Signature/" + objIN.FileName);
                                sbSuccess.Append("Signature/" + objIN.FileName);

                                objFile.DeviceOrderID = objIN.DeviceOrderID;
                                objFile.FileType = (int)Common.Library.FileType.Signature;
                                objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                                objFile.lstSuccess = lstSuccess;

                                #region Audit Order Signature Logs
                                AuditOrder objAuditOrder = new AuditOrder();
                                objAuditOrder.OrderID = objOMchk.OrderID;
                                objAuditOrder.ErrorMsg = "File - Signature/" + objIN.FileName;
                                objAuditOrder.UserID = objUserMaster.UserID;
                                objAuditOrder.AuditDateTime = DateTime.UtcNow;

                                dbml.AuditOrders.Add(objAuditOrder);
                                dbml.SaveChanges();
                                #endregion
                            }
                        }
                        else if (objIN.FileType == (int)Common.Library.FileType.CallActivity)
                        {
                            CallActivity objCMchk = (from x in dbml.CallActivities
                                                     where x.DeviceCallActivityID.ToLower() == objIN.DeviceCallActivityID.ToLower()
                                                     select x).FirstOrDefault();
                            if (objCMchk != null)
                            {
                                // Remove previous file ..
                                if (!string.IsNullOrWhiteSpace(objCMchk.WholesaleInvoiceFilePath))
                                {
                                    string filePath = System.Configuration.ConfigurationManager.AppSettings["ServicePath"].ToString();
                                    filePath += "\\Content\\CallActivity\\" + objCMchk.WholesaleInvoiceFilePath;
                                    if (System.IO.File.Exists(filePath))
                                        System.IO.File.Delete(filePath);
                                }
                                objCMchk.WholesaleInvoiceFilePath = Common.Library.GetConfigValue("httppath") + "CallActivity/" + objIN.FileName;
                                dbml.SaveChanges();

                                lstSuccess.Add("CallActivity/" + objIN.FileName);
                                sbSuccess.Append("CallActivity/" + objIN.FileName);

                                objFile.DeviceCallActivityID = objIN.DeviceCallActivityID;
                                objFile.FileType = (int)Common.Library.FileType.CallActivity;
                                objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                                objFile.lstSuccess = lstSuccess;

                                #region Audit CallActivity WholesaleInvoiceFile Path Logs
                                AuditCallActivity objAuditCallActivity = new AuditCallActivity();
                                objAuditCallActivity.CallActivityID = objCMchk.CallActivityId;
                                objAuditCallActivity.ErrorMsg = "File - CallActivity/" + objIN.FileName;
                                objAuditCallActivity.UserID = objUserMaster.UserID;
                                objAuditCallActivity.AuditDateTime = DateTime.UtcNow;

                                dbml.AuditCallActivities.Add(objAuditCallActivity);
                                dbml.SaveChanges();
                                #endregion
                            }
                        }
                        else
                        {
                            objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objFile.lstSuccess = lstSuccess;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncCustomerDocumentLog(objUserMaster.UserID, 1, objIN.FileType.ToString() + " " + objIN.FileName + " is uploaded successfully.", "", 1);
                            #endregion
                        }

                        return objFile;
                    }
                    else
                    {
                        objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        sbSuccess.Append(objIN.DeviceCustomerDocumentID + App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect);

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

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncCustomerDocumentLog(objUserMaster.UserID, 1, sbSuccess.ToString(), sbError.ToString(), 1);
                        #endregion

                        return objFile;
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

                lstError.Add(objIN.DeviceCustomerDocumentID);
                log.Info(objIN.DeviceCustomerDocumentID + ex.Message.ToString());
                objFile.lstError = lstError;
                objFile.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                return objFile;
            }

        }
        #endregion

        #region "Get File Content"
        public FileStreamOperationResponse GetFile(FileStreamOperationResponse objIN)
        {

            FileStreamOperationResponse objFile = new FileStreamOperationResponse();
            try
            {
                if (objIN.FileType == (int)Library.FileType.Product)
                {
                    if (File.Exists(System.Web.Hosting.HostingEnvironment.MapPath("~/Content/Product") + "/" + objIN.FileName))
                    {
                        //objFile.FileByteStream = File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Content/Product") + "/" + objIN.FileName);

                        objFile.FileByteStream = Convert.ToBase64String(File.ReadAllBytes(System.Web.Hosting.HostingEnvironment.MapPath("~/Content/Product") + "/" + objIN.FileName));

                        objFile.ResponseStatus = Common.Library.GetConfigValue("trueresponse");
                        objFile.ErrorMsg = string.Empty;
                    }
                    else
                    {
                        objFile.ResponseStatus = Common.Library.GetConfigValue("falseresponse");
                        objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.FileDoesNotExists;
                    }
                }
                else if (objIN.FileType == (int)Library.FileType.Customer)
                {
                    if (File.Exists(System.Web.Hosting.HostingEnvironment.MapPath("~/Content/Customer") + "/" + objIN.FileName))
                    {
                        objFile.FileByteStream = Convert.ToBase64String(File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Content/Customer") + "/" + objIN.FileName));
                        objFile.ResponseStatus = Common.Library.GetConfigValue("trueresponse");
                        objFile.ErrorMsg = string.Empty;
                    }
                    else
                    {
                        objFile.ResponseStatus = Common.Library.GetConfigValue("falseresponse");
                        objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.FileDoesNotExists;
                    }
                }
                else if (objIN.FileType == (int)Library.FileType.SalesDocument)
                {
                    if (File.Exists(System.Web.Hosting.HostingEnvironment.MapPath("~/Content/SalesDocument") + "/" + objIN.FileName))
                    {
                        objFile.FileByteStream = Convert.ToBase64String(File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Content/SalesDocument") + "/" + objIN.FileName));
                        objFile.ResponseStatus = Common.Library.GetConfigValue("trueresponse");
                        objFile.ErrorMsg = string.Empty;
                    }
                    else
                    {
                        objFile.ResponseStatus = Common.Library.GetConfigValue("falseresponse");
                        objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.FileDoesNotExists;
                    }
                }
                //objFile.FileByteStream = objFile.FileByteStream.Replace('+','-').Replace('/','_').Replace('=','*');
                return objFile;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objFile.ResponseStatus = Common.Library.GetConfigValue("falseresponse");
                objFile.ErrorMsg = ex.Message.ToString();
                return objFile;

            }
        }
        #endregion

        #region "Multipart"
        public FileStreamOperationResponse GetFileMultiparser(FileStreamOperationResponse objIN)
        {

            FileStreamOperationResponse objFile = new FileStreamOperationResponse();
            Stream fs = null;
            try
            {
                if (objIN.FileType == (int)Library.FileType.Product)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/Product") + "/" + objIN.FileName))
                    {
                        //objFile.FileByteStream = File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Content/Product") + "/" + objIN.FileName);
                        // objFile.FileByteStream = Convert.ToBase64String(File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Content/Product") + "/" + objIN.FileName));
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/Product") + "/" + objIN.FileName, FileMode.Open);
                        // objFile.Stream = fs;
                        //fs.Close();
                        //fs.Dispose();
                        objFile.ResponseStatus = Common.Library.GetConfigValue("trueresponse");
                        objFile.ErrorMsg = string.Empty;
                    }
                    else
                    {
                        objFile.ResponseStatus = Common.Library.GetConfigValue("falseresponse");
                        objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.FileDoesNotExists;
                    }
                }
                else if (objIN.FileType == (int)Library.FileType.Customer)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/Customer") + "/" + objIN.FileName))
                    {
                        //objFile.FileByteStream = Convert.ToBase64String(File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Content/Customer") + "/" + objIN.FileName));

                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/Customer") + "/" + objIN.FileName, FileMode.Open);
                        // objFile.Stream = fs;

                        objFile.ResponseStatus = Common.Library.GetConfigValue("trueresponse");
                        objFile.ErrorMsg = string.Empty;
                    }
                    else
                    {
                        objFile.ResponseStatus = Common.Library.GetConfigValue("falseresponse");
                        objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.FileDoesNotExists;
                    }
                }
                else if (objIN.FileType == (int)Library.FileType.SalesDocument)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/SalesDocument") + "/" + objIN.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/SalesDocument") + "/" + objIN.FileName, FileMode.Open);
                        //objFile.Stream = fs;

                        // objFile.FileByteStream = Convert.ToBase64String(File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Content/SalesDocument") + "/" + objIN.FileName));
                        objFile.ResponseStatus = Common.Library.GetConfigValue("trueresponse");
                        objFile.ErrorMsg = string.Empty;
                    }
                    else
                    {
                        objFile.ResponseStatus = Common.Library.GetConfigValue("falseresponse");
                        objFile.ErrorMsg = App_GlobalResources.ResMessagesEnglish.FileDoesNotExists;
                    }
                }
                return objFile;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objFile.ResponseStatus = Common.Library.GetConfigValue("falseresponse");
                objFile.ErrorMsg = ex.Message.ToString();
                return objFile;

            }
            finally
            {
                fs.Close();
                fs.Dispose();
            }
        }

        public FileStreamOperationResponse WriteFileMultipart(MultipartParser parser)
        {
            FileStreamOperationResponse objFile = new FileStreamOperationResponse();

            try
            {
                string strFTP = System.Web.Hosting.HostingEnvironment.MapPath("~/Content") + @"\UploadFiles\";

                string filename = parser.Filename.Contains(@"\") ? parser.Filename.Split('\\')[parser.Filename.Split('\\').Length - 1] : parser.Filename;
                FileStream fileStream = File.Create(strFTP + filename);
                fileStream.Write(parser.FileContents, 0, parser.FileContents.Length);
                fileStream.Close();

                objFile.ErrorMsg = string.Empty;
                objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                return objFile;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objFile.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                return objFile;
            }
        }

        public FileStreamOperationResponse MultipartFileUpload(string username, string pin, string versionnumber, string filename, byte[] stream)
        {
            FileStreamOperationResponse objResponse = new FileStreamOperationResponse();
            try
            {
                #region "Request Validation"
                //if (string.IsNullOrEmpty(versionnumber))
                //{
                //    objResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //    objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //    return objResponse;
                //}
                //else
                //{
                //    if (versionnumber.ToString().Trim() != "4" && versionnumber.ToString().Trim() != ConfigurationManager.AppSettings["VersionNumber"].ToString())
                //    {
                //        objResponse.ErrorMsg = string.Format(App_GlobalResources.ResMessagesEnglish.VersionNameRequired, ConfigurationManager.AppSettings["VersionNumber"].ToString());
                //        objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                //        return objResponse;
                //    }
                //}

                if (string.IsNullOrEmpty(username))
                {
                    objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objResponse;
                }

                if (string.IsNullOrEmpty(pin))
                {
                    objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objResponse;
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(username.ToLower().Trim());
                    string strPassword = Common.Library.GetSafeText(pin.ToLower().Trim());

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPassword
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objResponse;
                        }

                        try
                        {
                            //File.WriteAllText(@"C:\ftp\softweb\Content\UploadFiles\test.txt", "try");
                            string FilePath = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/Content") + @"\UploadFiles\", filename);

                            //int length = 0;
                            using (FileStream writer = new FileStream(FilePath, FileMode.Create))
                            {
                                writer.Write(stream, 0, stream.Length);
                                writer.Close();

                                //int readCount;
                                //var buffer = new byte[8192];
                                //while ((readCount = stream.Read(buffer, 0, buffer.Length)) != 0)
                                //{
                                //    writer.Write(buffer, 0, readCount);
                                //    length += readCount;
                                //}
                            }

                            objUserMaster.IsUpload = 0;
                            dbml.SaveChanges();

                            objResponse.ErrorMsg = string.Empty;
                            objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditExceptionLog(objUserMaster.UserID, strUserName, strPassword, "File Uploaded - " + filename, versionnumber);
                            #endregion
                        }
                        catch (Exception ex)
                        {
                            //File.WriteAllText(@"C:\ftp\softweb\Content\UploadFiles\test1.txt", "error - " + ex.Message);
                            objResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                            objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditExceptionLog(objUserMaster.UserID, strUserName, strPassword, "Upload File - " + ex.Message.ToString(), versionnumber);
                            #endregion
                        }
                    }
                    else
                    {
                        objResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                    }
                }
            }
            catch (Exception ex)
            {
                string strUserName = Common.Library.GetSafeText(username.ToLower().Trim());
                string strPassword = Common.Library.GetSafeText(pin.ToLower().Trim());

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPassword, ex.Message.ToString(), versionnumber);
                #endregion
            }

            return objResponse;
        }
        #endregion
    }
}

