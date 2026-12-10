using System;
using System.Collections.Generic;
using System.Linq;
using DataLayer.ResponseModel;
using DataLayer.MetaData;
using DataLayer.Model;
using System.Data.Entity.Core.Objects;
using log4net;
using System.Globalization;
using System.Text;
using Common.Extension;
using DataLayer.ResponseModel.Services;
using System.Configuration;
using System.IO;
using System.Security.Policy;

namespace DataLayer.Services
{
    public class CallActivityServices
    {

        #region Contructor
        public CallActivityServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(CallActivityServices));
        public DateTime? LastSyncDate { get; private set; }
        #endregion

        #region "Add Call Activity Validation"
        public CallActivityResponse AddCallActivityValidation(CallActivityRequest objCallActivityRequest)
        {

            CallActivityResponse objCallActivityResponse = new CallActivityResponse();

            #region "Request Validation"
            if (string.IsNullOrEmpty(objCallActivityRequest.UserName))
            {
                objCallActivityResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

            }

            if (string.IsNullOrEmpty(objCallActivityRequest.PIN))
            {
                objCallActivityResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            }


            return objCallActivityResponse;
            #endregion

        }

        #endregion

        #region "Add Call Activity"
        public CallActivityResponse AddCallActivity(CallActivityRequest objCallActivityRequest)
        {
            CallActivityResponse objCallActivityResponse = new CallActivityResponse();

            objCallActivityResponse = AddCallActivityValidation(objCallActivityRequest);

            if (!string.IsNullOrEmpty(objCallActivityResponse.ErrorMsg))
                return objCallActivityResponse;

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            if (!string.IsNullOrEmpty(objCallActivityResponse.ErrorMsg))
                return objCallActivityResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCallActivityRequest.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCallActivityRequest.PIN.ToLower().Trim()));
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objCallActivityResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objCallActivityResponse;
                        }

                        List<CallActivityEntity> lstCallActivity = new List<CallActivityEntity>();
                        lstCallActivity = objCallActivityRequest.lstCallActivity;

                        foreach (CallActivityEntity objCallActivity in lstCallActivity)
                        {
                            try
                            {
                                bool IsValid = true;
                                DateTime? dtCallActivity = null;
                                try
                                {
                                    CultureInfo us = new CultureInfo("en-US");
                                    dtCallActivity = DateTime.ParseExact(objCallActivity.CallDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                }
                                catch (Exception ex)
                                {
                                    IsValid = false;
                                    log.Error(ex);//Kiran
                                    #region Audit Call Activity Logs
                                    AuditCallActivityLogs(dbml, objUserMaster, objCallActivity, ex.Message.ToString());
                                    #endregion
                                    lstError.Add(objCallActivity.DeviceCallActivityID + " " + App_GlobalResources.ResMessagesEnglish.InvalidCallActivityDate);
                                    log.Info(objUserMaster.UserID + "-" + objCallActivity.DeviceCallActivityID + " " + App_GlobalResources.ResMessagesEnglish.InvalidCallActivityDate);
                                    sbError.Append(objUserMaster.UserID + "-" + objCallActivity.DeviceCallActivityID + " " + App_GlobalResources.ResMessagesEnglish.InvalidCallActivityDate + ",");
                                }

                                if (string.IsNullOrEmpty(objCallActivity.DeviceCallActivityID))
                                {
                                    IsValid = false;
                                    lstError.Add(objCallActivity.DeviceCallActivityID + " " + App_GlobalResources.ResMessagesEnglish.DeviceCallActivityIDRequired);
                                    sbError.Append(objUserMaster.UserID + "-" + objCallActivity.DeviceCallActivityID + " " + App_GlobalResources.ResMessagesEnglish.DeviceCallActivityIDRequired + ",");
                                }

                                DateTime? dtDateCreated = null;
                                try
                                {
                                    CultureInfo us = new CultureInfo("en-US");
                                    dtDateCreated = DateTime.ParseExact(objCallActivity.CreateDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                }
                                catch (Exception ex)
                                {
                                    IsValid = false;
                                    log.Error("LN::142 -" + ex?.Message);
                                    #region Audit Call Activity Logs
                                    AuditCallActivityLogs(dbml, objUserMaster, objCallActivity, ex.Message.ToString());
                                    #endregion

                                    lstError.Add(objCallActivity.DeviceCallActivityID + " " + objCallActivity.CreateDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate);
                                    sbError.Append(objCallActivity.DeviceCallActivityID + " " + objCallActivity.CreateDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate + ",");
                                }


                                //if (string.IsNullOrEmpty(objCallActivity.DeviceCustomerID))
                                //{
                                //    IsValid = false;
                                //    lstError.Add(objCallActivity.DeviceCallActivityID + " " + App_GlobalResources.ResMessagesEnglish.CustomerIDRequired);
                                //}

                                if (IsValid)
                                {
                                    System.Data.Entity.Core.Objects.ObjectParameter paramCallActivityID = new ObjectParameter("CallActivityId", typeof(Int64));
                                    System.Data.Entity.Core.Objects.ObjectParameter parameOutPutMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                    string strDeviceCallActivityID = Common.Library.GetSafeText(objCallActivity.DeviceCallActivityID);

                                    CallActivity objCallActivityCheck = (from callActivity in dbml.CallActivities
                                                                         where callActivity.DeviceCallActivityID == strDeviceCallActivityID
                                                                         select callActivity).FirstOrDefault();

                                    string wholesaleInvoiceFilePath = null;
                                    string strGratisProductsUsed = null;
                                    string strCarSalesSold = null;


                                    strCarSalesSold = null;
                                    string strOrderID = objCallActivity.OrderDeviceID;

                                    bool _IsVoided = false;
                                    if (objCallActivity.IsVoided == 1)
                                        _IsVoided = true;

                                    string logMessage = $"Call {(objCallActivityCheck != null ? "To Update CallActivity Table" : "To Insert Into CallActivity Table")}\r\n";
                                    logMessage += $"deviceCallActivityID:- {objCallActivity.DeviceCallActivityID}, DeviceCustomerID:- {objCallActivity.DeviceCustomerID}\r\n";
                                    logMessage += $", userId:- {objUserMaster.UserID}, callDate:- {dtCallActivity}\r\n";
                                    logMessage += $", activityType:- {objCallActivity.ActivityType}, isThisFromYourList:- {(objCallActivityCheck != null ? objCallActivityCheck.IsThisFromYourList : objCallActivity.IsThisAccountFromYourList)}\r\n";
                                    logMessage += $", gratisProductUsed:- {(objCallActivityCheck != null ? objCallActivity.GratisProductUsed : strGratisProductsUsed)}, carSalesSold:- {(objCallActivityCheck != null ? objCallActivity.CarSalesSold : strCarSalesSold)}\r\n";
                                    logMessage += $", amount:- {objCallActivity.Amount}, objective:- {objCallActivity.Objective}\r\n";
                                    logMessage += $", result:- {objCallActivity.Result}, comments:- {objCallActivity.Comments}\r\n";
                                    logMessage += $", importedFrom:- {(int)Common.Library.ResourceType.IOSIpad}, orderId:- {strOrderID}\r\n";
                                    logMessage += $", createDateTime:- {dtDateCreated}, hours:- {objCallActivity.Hours}\r\n";
                                    logMessage += $", isVoided:- {_IsVoided}";

                                    if (!objCallActivity.ActivityType.ToLower().Equals("narrative-weekly report"))
                                    {
                                        objCallActivity.MarketsVisited = null;
                                        objCallActivity.CallsMadeVsGoal = null;
                                        objCallActivity.NewCustomerAcquisitions = null;
                                        objCallActivity.KeyWinsSummary = null;
                                        objCallActivity.ChallengesAndFeedback = null;
                                        objCallActivity.NextCyclePlan = null;
                                        objCallActivity.NextWeekPlan = null;
                                    }

                                    if (objCallActivityCheck == null)
                                    {

                                        strGratisProductsUsed = string.Join(",", objCallActivity.GratisProductUsed);

                                        strCarSalesSold = objCallActivity.CarSalesSold;
                                        dbml.AddCallActivity((int)Common.Library.OperationMode.Add, Common.Library.GetSafeText(objCallActivity.DeviceCallActivityID), Common.Library.GetSafeText(objCallActivity.DeviceCustomerID), objUserMaster.UserID, dtCallActivity,
                                            objCallActivity.ActivityType, objCallActivity.IsThisAccountFromYourList, Common.Library.GetSafeText(strGratisProductsUsed),
                                            Common.Library.GetSafeText(strCarSalesSold), objCallActivity.Amount, Common.Library.GetSafeText(objCallActivity.Objective), Common.Library.GetSafeText(objCallActivity.Result),
                                            Common.Library.GetSafeText(objCallActivity.Comments), (int)Common.Library.ResourceType.IOSIpad, paramCallActivityID, parameOutPutMessage, strOrderID, dtDateCreated, objCallActivity.Hours, _IsVoided, objCallActivity.ConsumerActivationEngagement
                                            , objCallActivity.MarketsVisited, objCallActivity.CallsMadeVsGoal, objCallActivity.NewCustomerAcquisitions, objCallActivity.KeyWinsSummary, objCallActivity.ChallengesAndFeedback, objCallActivity.NextCyclePlan, objCallActivity.NextWeekPlan);
                                    }
                                    else
                                    {
                                        wholesaleInvoiceFilePath = objCallActivityCheck.WholesaleInvoiceFilePath;
                                        dbml.AddCallActivity((int)Common.Library.OperationMode.Edit, Common.Library.GetSafeText(objCallActivityCheck.DeviceCallActivityID), Common.Library.GetSafeText(objCallActivity.DeviceCustomerID), objUserMaster.UserID, dtCallActivity,
                                           objCallActivity.ActivityType, objCallActivityCheck.IsThisFromYourList, Common.Library.GetSafeText(objCallActivityCheck.GratisProductUsed),
                                           Common.Library.GetSafeText(objCallActivityCheck.CarSalesSold), objCallActivity.Amount, Common.Library.GetSafeText(objCallActivityCheck.Objective), Common.Library.GetSafeText(objCallActivityCheck.Result),
                                           Common.Library.GetSafeText(objCallActivity.Comments), (int)Common.Library.ResourceType.IOSIpad, paramCallActivityID, parameOutPutMessage, strOrderID, dtDateCreated, objCallActivity.Hours, _IsVoided, objCallActivity.ConsumerActivationEngagement
                                           , objCallActivity.MarketsVisited, objCallActivity.CallsMadeVsGoal, objCallActivity.NewCustomerAcquisitions, objCallActivity.KeyWinsSummary, objCallActivity.ChallengesAndFeedback, objCallActivity.NextCyclePlan, objCallActivity.NextWeekPlan);

                                        string[] attachmentType = new string[] { "wholesale invoice", "narrative-weekly report" };
                                        if (!string.IsNullOrWhiteSpace(wholesaleInvoiceFilePath) && !attachmentType.Contains(objCallActivity.ActivityType.ToLower()))
                                        {
                                            string filePath = null;
                                            //previous file name 
                                            var splittedVal = wholesaleInvoiceFilePath.Split('/', '\\');
                                            filePath = splittedVal.LastOrDefault();
                                            filePath = $"{ConfigurationManager.AppSettings["ServicePath"].ToString()}\\Content\\CallActivity\\{filePath}";
                                            if (File.Exists(filePath))
                                            {
                                                System.IO.File.Delete(filePath);
                                            }
                                        }
                                    }

                                    if (parameOutPutMessage.Value.ToString().ToLower().Contains("success"))
                                    {
                                        log.Info(logMessage);
                                        lstSuccess.Add(objCallActivity.DeviceCallActivityID);
                                        sbSuccess.Append(objCallActivity.DeviceCallActivityID);

                                        #region Delete wholesale file once edit
                                        if (objCallActivityCheck != null)
                                        {
                                            if (!string.IsNullOrEmpty(objCallActivityCheck.WholesaleInvoiceFilePath) && objCallActivityCheck.ActivityType != "Wholesale Invoice")
                                            {
                                                try
                                                {
                                                    string FilePath = Convert.ToString(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault()) + @"\Content\" + objCallActivityCheck.WholesaleInvoiceFilePath;
                                                    System.IO.File.Delete(FilePath);

                                                    objCallActivityCheck.WholesaleInvoiceFilePath = null;
                                                    dbml.SaveChanges();
                                                }
                                                catch (Exception) { }

                                            }
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        lstError.Add(objCallActivity.DeviceCallActivityID + "-" + parameOutPutMessage.Value.ToString());
                                        log.Error(objUserMaster.UserID + "-" + objCallActivity.DeviceCallActivityID + "-" + parameOutPutMessage.Value.ToString());
                                        sbError.Append(objUserMaster.UserID + "-" + objCallActivity.DeviceCallActivityID + "-" + parameOutPutMessage.Value.ToString() + ",");
                                    }

                                }

                            }
                            catch (Exception ex)
                            {
                                log.Error("LN::276 -" + ex?.Message);
                                #region Audit Call Activity Logs
                                AuditCallActivityLogs(dbml, objUserMaster, objCallActivity, ex.Message.ToString());
                                #endregion

                                lstError.Add(objCallActivity.DeviceCallActivityID + "-" + ex.Message.ToString());
                                sbError.Append(objCallActivity.DeviceCallActivityID + "-" + ex.Message.ToString() + ",");
                                if (ex.InnerException != null)
                                    log.Error($"{objUserMaster.UserID}-{objCallActivity.DeviceCallActivityID}-InnerException", ex.InnerException);
                                else log.Error($"{objUserMaster.UserID}-{objCallActivity.DeviceCallActivityID}-Error", ex);
                            }
                        }
                        objCallActivityResponse.lstSuccess = lstSuccess;
                        objCallActivityResponse.lstError = lstError;
                        objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objCallActivityResponse.ErrorMsg = string.Empty;

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncAuditCallActivityLog(objUserMaster.UserID, lstCallActivity.Count, sbSuccess.ToString(), sbError.ToString(), 1);
                        #endregion

                        return objCallActivityResponse;
                    }
                    else
                    {
                        objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCallActivityResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objCallActivityResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LN::309 -" + ex?.Message);
                #region Audit Call Activity Logs
                AuditCallActivityLogsUserNotLogin(ex.Message.ToString());
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", ex.Message.ToString());
                #endregion

                objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCallActivityResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objCallActivityResponse;
            }
        }
        #endregion

        #region "Delete Call Activity Services"
        public CallActivityResponse DeleteCallActivity(CallActivityRequest objCallActivityRequest)
        {
            CallActivityResponse objCallActivityResponse = new CallActivityResponse();
            objCallActivityResponse = AddCallActivityValidation(objCallActivityRequest);

            if (!string.IsNullOrEmpty(objCallActivityResponse.ErrorMsg))
                return objCallActivityResponse;


            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            if (!string.IsNullOrEmpty(objCallActivityResponse.ErrorMsg))
                return objCallActivityResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCallActivityRequest.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCallActivityRequest.PIN.ToLower().Trim()));
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objCallActivityResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objCallActivityResponse;
                        }


                        List<CallActivityEntity> lstCallActivity = new List<CallActivityEntity>();
                        lstCallActivity = objCallActivityRequest.lstCallActivity;

                        foreach (CallActivityEntity objCallActivity in lstCallActivity)
                        {
                            CallActivity objCallActivityDB = (from c in dbml.CallActivities
                                                              where c.DeviceCallActivityID.ToLower() == objCallActivity.DeviceCallActivityID.ToLower()
                                                              select c).FirstOrDefault();


                            if (objCallActivityDB != null)
                            {
                                if (objCallActivityDB.OrderId == null)
                                    objCallActivityDB.OrderId = 0;
                                if (objCallActivityDB.OrderId == 0)
                                {
                                    objCallActivityDB.IsDeleted = true;
                                    DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                                    objCallActivityDB.UpdateDate = dtCurrentUTC;
                                    objCallActivityDB.IsExported = false;
                                    dbml.SaveChanges();
                                    lstSuccess.Add(objCallActivity.DeviceCallActivityID);
                                    sbSuccess.Append(objCallActivity.DeviceCallActivityID + ",");
                                }
                                else
                                {
                                    lstError.Add(objCallActivity.DeviceCallActivityID + " Can Not Delete Order Related Call Activity");
                                    sbError.Append(objCallActivity.DeviceCallActivityID + " Can Not Delete Order Related Call Activity,");
                                    log.Info(objUserMaster.UserID + "-" + objCallActivity.DeviceCallActivityID + "- Can Not Delete Order Related Call Activity");
                                }
                            }
                            else
                            {
                                sbError.Append(objCallActivity.DeviceCallActivityID + " Not Found relaterd Call Activity,");
                                lstError.Add(objCallActivity.DeviceCallActivityID + " Not Found relaterd Call Activity");
                                log.Info(objUserMaster.UserID + "-" + objCallActivity.DeviceCallActivityID + "- Not Found relaterd Call Activity");
                            }
                        }
                        objCallActivityResponse.lstSuccess = lstSuccess;
                        objCallActivityResponse.lstError = lstError;
                        objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objCallActivityResponse.ErrorMsg = string.Empty;

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncAuditCallActivityLog(objUserMaster.UserID, lstCallActivity.Count, sbSuccess.ToString(), sbError.ToString(), 2);
                        #endregion

                        return objCallActivityResponse;
                    }
                    else
                    {
                        objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCallActivityResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncAuditCallActivityLog(objUserMaster.UserID, 0, sbSuccess.ToString(), sbError.ToString(), 2);
                        #endregion

                        return objCallActivityResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                #region Audit Call Activity Logs
                AuditCallActivityLogsUserNotLogin(ex.Message.ToString());
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", ex.Message.ToString());
                #endregion

                objCallActivityResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCallActivityResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objCallActivityResponse;
            }
        }
        #endregion

        //#region "Add Call Activity To Sugar"
        //public List<RequestSugarAddCallActivity> GetSugarCallActivity()
        //{

        //    List<RequestSugarAddCallActivity> lstSugarCallActivity = new List<RequestSugarAddCallActivity>();
        //    using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
        //    {   

        //        //yet to Implement.
        //        return lstSugarCallActivity;
        //    }
        //}


        //#endregion

        #region "GetCallActivityFromRequest"
        public CallActivity GetCallActivityFromRequest(CallActivityEntity objCallActivity, CallActivity objCallActivityCheck, DateTime? dtCallActivity)
        {
            objCallActivityCheck.DeviceCustomerID = objCallActivity.DeviceCustomerID;

            //if (objCallActivity.GratisProductUsed != null && objCallActivity.GratisProductUsed.Count > 0)

            if (objCallActivity.GratisProductUsed != null)
            {
                //string strProducts = string.Join(",", objCallActivity.GratisProductUsed);
                objCallActivityCheck.GratisProductUsed = objCallActivity.GratisProductUsed;
            }

            // commented by AK , updated the string usage instead of list
            //if (objCallActivity.CarSalesSold != null && objCallActivity.CarSalesSold.Count > 0)
            //{
            //    string strCarSalesSold = string.Join(",", objCallActivity.CarSalesSold);
            //    objCallActivityCheck.CarSalesSold = strCarSalesSold;
            //}

            objCallActivityCheck.CarSalesSold = objCallActivity.CarSalesSold;

            objCallActivityCheck.IsThisFromYourList = objCallActivity.IsThisAccountFromYourList;
            objCallActivityCheck.Objective = objCallActivity.Objective;
            objCallActivityCheck.Result = objCallActivity.Result;
            objCallActivityCheck.ActivityType = objCallActivity.ActivityType;
            objCallActivityCheck.Amount = objCallActivity.Amount;
            objCallActivityCheck.CallDate = dtCallActivity.Value;
            // updated by amol to map the correct attribute for order id.
            //objCallActivityCheck.OrderId = objCallActivity.OrderID;
            /*Incorrect Match DeviceOrderId to OrderId. Throws Exception Eg.
             * "1eedf10c-02cb-451a-bbfb-7227f413ebcc-Input string was not in a correct format."
            */
            //objCallActivityCheck.OrderId = objCallActivity.DeviceOrderID == null ? 0 :   long.Parse(objCallActivity.DeviceOrderID) ;
            objCallActivityCheck.Hours = objCallActivity.Hours;
            objCallActivityCheck.Comments = objCallActivity.Comments;


            return objCallActivityCheck;
        }
        #endregion


        #region "Update route Update Date"

        public void SetSyncDate(DateTime? syncDate = null)
        {
            UpdateSyncDate.SetCurrentSyncDate(Common.ServiceName.CallActivity, syncDate);
        }


        #endregion

        #region "Update Sugar Order Ids"

        public void UpdateSugarId(Int64 intCallActivityId, string strSugarId, bool isDelete = false, bool UpdateDate = false)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                dbml.UpdateSugarID(intCallActivityId, UpdateDate, Common.Library.GetCurrentCSTTime(), strSugarId, isDelete, true);
                //{isDelete
                //    CallActivity objCallActivity = (from x in dbml.CallActivities
                //                                    where x.CallActivityId == intCallActivityId
                //                                    select x).FirstOrDefault();

                //    if (UpdateDate)
                //        objCallActivity.UpdateDate = Common.Library.GetCurrentCSTTime();

                //    objCallActivity.SugarCallActivityID = strSugarId;
                //    objCallActivity.IsDeleted = isDelete;
                //    objCallActivity.IsExported = true;
                //    dbml.SaveChanges();
            }
        }


        #endregion

        #region "Get LAst Update Date For User"
        public DateTime GetLastSyncDate()
        {
            return UpdateSyncDate.GetSyncDate(Common.ServiceName.CallActivity);
        }
        #endregion

        #region "Get Call Activity Login"
        public List<CallActivityEntity> GetCallActivityLogin(UserMaster objUserMaster, DateTime dtStart, DateTime dtCurrentUTC)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<CallActivityEntity> lstCallActivity = new List<CallActivityEntity>();
                //List<CallActivityEntity> lstCallActivity = (from callactivity in dbml.GetCallActivityLogin(objUserMaster.UserID, dtStart, dtCurrentUTC)
                //                                            select new CallActivityEntity
                //                                            {
                //                                                ActivityType = callactivity.ActivityType,
                //                                                CallActivityID = callactivity.CallActivityId,
                //                                                CallDateTime = callactivity.CallDate,
                //                                                Comments = callactivity.Comments,
                //                                                CreateDateTime = callactivity.CreateDate,
                //                                                CustomerID = callactivity.CustomerID,
                //                                                Objective = callactivity.Objective,
                //                                                Result = callactivity.Result,
                //                                                UserID = callactivity.UserId,
                //                                                UpdateDateTime = callactivity.UpdateDate,
                //                                                DeviceOrderID = callactivity.DeviceOrderid,
                //                                                GratisProductUsed = callactivity.GratisProductUsed,
                //                                                IsDeleted = callactivity.IsDeleted == 0 ? false : true,
                //                                                DeviceCallActivityID = callactivity.DeviceCallActivityID,
                //                                                CustomerDeviceId = callactivity.DeviceCustomerID

                //                                            }).ToList();

                //lstCallActivity = (from callactivity in lstCallActivity
                //                   select new CallActivityEntity
                //                   {
                //                       ActivityType = callactivity.ActivityType,
                //                       CallActivityID = callactivity.CallActivityID,
                //                       CallDate = callactivity.CallDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                //                       Comments = callactivity.Comments,
                //                       CreateDate = callactivity.CreateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                //                       CustomerID = callactivity.CustomerID,
                //                       Objective = callactivity.Objective,
                //                       Result = callactivity.Result,
                //                       UserID = callactivity.UserID,
                //                       UpdateDate = callactivity.UpdateDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                //                       OrderDeviceID = callactivity.DeviceOrderID == null ? string.Empty : callactivity.DeviceOrderID,
                //                       GratisProductUsed = callactivity.GratisProductUsed,
                //                       IsDeleted = callactivity.IsDeleted,
                //                       DeviceCallActivityID = callactivity.DeviceCallActivityID,
                //                       CustomerDeviceId = String.IsNullOrEmpty(callactivity.CustomerDeviceId) ? string.Empty : callactivity.CustomerDeviceId,
                //                   }).ToList();

                return lstCallActivity;
            }
        }
        #endregion

        #region AuditCallActivityLogs
        private void AuditCallActivityLogs(DRLRepubicTobaccoEntities dbml, UserMaster objUserMaster, CallActivityEntity objCallActivity, string ErrorMsg)
        {
            AuditCallActivity objAuditCallActivity = new AuditCallActivity();
            objAuditCallActivity.UserID = objUserMaster.UserID;
            objAuditCallActivity.AuditDateTime = DateTime.UtcNow;
            objAuditCallActivity.CallActivityID = objCallActivity.CallActivityID;
            objAuditCallActivity.ErrorMsg = ErrorMsg;
            objAuditCallActivity.Mode = -1;

            dbml.AuditCallActivities.Add(objAuditCallActivity);
            dbml.SaveChanges();
        }
        #endregion

        #region AuditCallActivityLogsUserNotLogin
        private void AuditCallActivityLogsUserNotLogin(string ErrorMsg)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                AuditCallActivity objAuditCallActivity = new AuditCallActivity();
                objAuditCallActivity.UserID = 0;
                objAuditCallActivity.AuditDateTime = DateTime.UtcNow;
                objAuditCallActivity.CallActivityID = 0;
                objAuditCallActivity.ErrorMsg = ErrorMsg;
                objAuditCallActivity.Mode = -1;

                dbml.AuditCallActivities.Add(objAuditCallActivity);
                dbml.SaveChanges();
            }
        }
        #endregion
    }
}


