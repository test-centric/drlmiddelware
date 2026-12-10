using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using DataLayer.ResponseModel;
using DataLayer.Services;
using DataLayer.Model;
using Newtonsoft.Json;
using System.Text;
using DataLayer.MetaData;
using log4net;
using log4net.Config;
using DataLayer;
using Common;
using Common.Extension;
using System.Data.Entity.Core.Objects;


namespace DRLWindowService
{
    public class SugarServiceCall
    {
        public DateTime? LastCustomerSyncDate { get; private set; }
        public DateTime? LastCallActivitySyncDate { get; private set; }
        public DateTime? LastRouteSyncDate { get; private set; }

        #region Contructor
        public SugarServiceCall()
        {
            LastCustomerSyncDate = null;
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(SugarServiceCall));

        #endregion

        #region "Add Orders To Sugar"

        public void AddOrdersToSugar(ref CRM_TokenResponse obj, List<SugarOrder> lstSugarOrders, StringBuilder sb)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strSugarOrders = DataLayer.Configuration.Configuration.Instance.SugarOrders();
            string url = strServerURL + strSugarOrders;
            //Create new object for DB update
            OrderServices objOrderServices = new OrderServices();

            foreach (SugarOrder objSugar in lstSugarOrders)
            {
                try
                {
                    String ret = RequestResponse(ref obj, objSugar, url, objSugar.SugarCRMOrderID);
                    if (!String.IsNullOrEmpty(ret))
                    {
                        CRM_AddOrderResponse objCRM_ZRTResponse = JsonConvert.DeserializeObject<CRM_AddOrderResponse>(ret);
                        if (objCRM_ZRTResponse != null && !string.IsNullOrEmpty(Convert.ToString(objCRM_ZRTResponse.SugarOrderID)))
                        {
                            objOrderServices.UpdateSugarId(Convert.ToInt64(objSugar.OrderID), Convert.ToString(objCRM_ZRTResponse.SugarOrderID));
                        }
                        else if (objCRM_ZRTResponse == null)
                        {
                            sb.Append(Convert.ToString(objSugar.OrderID) + ",");
                        }
                        else
                        {
                            sb.Append(Convert.ToString(objSugar.OrderID) + ",");
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error("AddOrdersToSugar " + ex.Message);
                }
            }
        }
        #endregion

        /*#region "Add Corportate Program To Sugar"
        public void AddCorporateProgram(CRM_TokenResponse obj, List<SugarCorporateOrder> lstCorporateProgram)
        {

            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strCorporateProgramsMethodName = ConfigurationManager.AppSettings["CorporatePrograms"];
            string url = strServerURL + strCorporateProgramsMethodName;
            foreach (SugarCorporateOrder ObjCP in lstCorporateProgram)
            {
                try
                {
                    string ret = string.Empty;
                    StreamWriter requestWriter;
                    var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    if (webRequest != null)
                    {
                        WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                        webRequest.Method = "POST";
                        webRequest.Headers.Add("oauth_token", obj.access_token);
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        webRequest.Timeout = 20000;
                        webRequest.ContentType = "application/json; charset=utf-8";


                        using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                        {
                            requestWriter.Write(JsonConvert.SerializeObject(ObjCP));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    CRM_CorporateResponse objCRMCorporatePrograms = JsonConvert.DeserializeObject<CRM_CorporateResponse>(ret);


                    if (objCRMCorporatePrograms != null && !string.IsNullOrEmpty(objCRMCorporatePrograms.SugarCorporateProgramID))
                    {
                        CorporateService objCorporateServices = new CorporateService();
                        objCorporateServices.UpdateSugarId(Convert.ToInt64(objCRMCorporatePrograms.CorporateProgramId), Convert.ToString(objCRMCorporatePrograms.SugarCorporateProgramID));
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }
            }

        }
        #endregion*/

        #region Key Account Manager
        public void UpdateKeyAccountManager(ref CRM_TokenResponse objToken)
        {

            log.Info("UpdateKeyAccountManager Method Start");
            CRM_ZRTRequest objCRM_ZRTRequest = new CRM_ZRTRequest();
            objCRM_ZRTRequest.oauth_token = objToken.access_token;

            DateTime dt = getDateTime(ref objToken);
            objCRM_ZRTRequest.UpdateDate = dt;

            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strKamManager = "getkeyaccounts";
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            string url = strServerURL + strKamManager;
            int errorCount = 0;
            try
            {
                List<UserMasterCustomEntity> userList = objUZRTService.GetUserAccountKeys();
                if (userList != null && userList.Count > 0)
                {
                    log.Info(string.Format("Get users {0} from DB to update Account key", userList.Count()));

                    foreach (var item in userList)
                    {
                        if (!String.IsNullOrEmpty(item.Sugar_UserId))
                        {
                            try
                            {
                                String ret = RequestResponse(ref errorCount, ref objToken, null, url + '/' + item.Sugar_UserId, null, "GET");
                                if (errorCount > 2)
                                {
                                    log.Info("Skip UpdateKeyAccountManager Local To Sugar due to 404 Error");
                                    break;
                                }
                                KeyAccountManager objCRM_ZRTResponse = JsonConvert.DeserializeObject<KeyAccountManager>(ret);
                                if (objCRM_ZRTResponse != null)
                                {
                                    objUZRTService.UpdateKeyAccountManager(objCRM_ZRTResponse.key_account_id, item.UserID);
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error("UpdateKeyAccountManager RequestResponse" + ex.Message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("UpdateKeyAccountManager " + ex.Message);
            }
        }
        #endregion

        #region "Ads User To Sugar"
        public CRM_ZRTResponse GetUsersZRTDetails(ref CRM_TokenResponse objToken)
        {


            CRM_ZRTRequest objCRM_ZRTRequest = new CRM_ZRTRequest();
            objCRM_ZRTRequest.oauth_token = objToken.access_token;

            DateTime dt = getDateTime(ref objToken);
            objCRM_ZRTRequest.UpdateDate = dt;

            //objCRM_ZRTRequest.UpdateDate = Common.Library.GetCurrentCSTTime().AddMinutes(Common.Library.GetSugarTimeDiff());
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = DataLayer.Configuration.Configuration.Instance.GetUsersZRTDetails();

            string url = strServerURL + strZRTDetailsMethodName;

            try
            {
                String ret = RequestResponse(ref objToken, objCRM_ZRTRequest.UpdateDate, url);

                CRM_ZRTResponse objCRM_ZRTResponse = JsonConvert.DeserializeObject<CRM_ZRTResponse>(ret);

                if (objCRM_ZRTResponse != null)
                    return objCRM_ZRTResponse;

                else
                    return null;


            }
            catch (Exception ex)
            {
                log.Error("GetUsersZRTDetails " + ex.Message);
                return null;

            }
        }

        public void AddUserToSugar(CRM_TokenResponse obj, List<UserMasterEntity> lstUser)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["GetUsersZRTDetails"];
            string url = strServerURL + strZRTDetailsMethodName;

            try
            {
                foreach (UserMasterEntity objuser in lstUser)
                {


                    string ret = string.Empty;
                    StreamWriter requestWriter;
                    var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    if (webRequest != null)
                    {
                        WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                        webRequest.Method = "POST";
                        webRequest.Headers.Add("oauth_token", obj.access_token);
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        webRequest.Timeout = 20000;
                        webRequest.ContentType = "application/json; charset=utf-8";


                        using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                        {
                            requestWriter.Write(JsonConvert.SerializeObject(objuser.UpdateDate));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    CRM_ZRTResponse objCRM_ZRTResponse = JsonConvert.DeserializeObject<CRM_ZRTResponse>(ret);

                }

            }
            catch (Exception ex)
            {
                log.Error("AddUserToSugar " + ex.Message);

            }

        }
        #endregion

        #region "Add Schedule Route To Sugar"
        #region"Get Accounts Ids"
        public CRM_AccountResponse GetAccountIds(CRM_TokenResponse objTokenResponse)
        {

            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["Accounts"];
            string url = strServerURL + strZRTDetailsMethodName;

            DateTime dtUpdatedate = getDateTime(ref objTokenResponse);
            try
            {
                // bool httpResult = WebRequest.RegisterPrefix("https://", WebRequestCreator.);

                WebRequest request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                request.Method = "GET";
                request.Headers["oauth_token"] = objTokenResponse.access_token;
                string ret = string.Empty;


                using (WebResponse response = request.GetResponse())
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(stream);
                        ret = reader.ReadToEnd();

                    }
                }

                CRM_AccountResponse objCRM_AccountResponse = JsonConvert.DeserializeObject<CRM_AccountResponse>(ret);

                if (objCRM_AccountResponse.records.Count > 0)
                {

                    return objCRM_AccountResponse;
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                log.Error("GetAccountIds " + ex.Message);
                return null;
            }

        }
        #endregion
        #region "Add Sugar Route"
        public void AddSugarRoute(ref CRM_TokenResponse obj, List<SugarRouteList> lstScheduleRote)
        {


            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["RouteList"];
            string url = strServerURL + strZRTDetailsMethodName;
            foreach (SugarRouteList objScheduleRoutes in lstScheduleRote)
            {
                try
                {
                    #region Coomented code don't delete without ask
                    //string ret = string.Empty;
                    //StreamWriter requestWriter;
                    //var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    //if (webRequest != null)
                    //{
                    //    WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                    //    webRequest.Method = "POST";
                    //    webRequest.Headers.Add("oauth_token", obj.access_token);
                    //    System.Net.ServicePointManager.Expect100Continue = false;
                    //    webRequest.ServicePoint.Expect100Continue = false;
                    //    webRequest.Timeout = 20000;
                    //    webRequest.ContentType = "application/json; charset=utf-8";


                    //    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    //    {
                    //        requestWriter.Write(JsonConvert.SerializeObject(objScheduleRoutes));
                    //    }
                    //}

                    //HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    //Stream resStream = resp.GetResponseStream();
                    //StreamReader reader = new StreamReader(resStream);
                    //ret = reader.ReadToEnd();
                    #endregion
                    String ret = RequestResponse(ref obj, objScheduleRoutes, url);
                    CRM_RouteListResponse objCRM_RouteListResponse = JsonConvert.DeserializeObject<CRM_RouteListResponse>(ret);
                }
                catch (Exception ex)
                {

                    log.Error("AddSugarRoute " + ex.Message);
                }
            }
        }
        #endregion
        #endregion

        #region "Add CallActivities To Sugar"
        public void CreateCallActivities(ref CRM_TokenResponse objTokenResponse, List<CRM_CallActivityRequest> lstCallActivities)
        {


            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["CallActivities"];
            string url = strServerURL + strZRTDetailsMethodName;
            //Create NEw Object for local DB Update
            CallActivityServices objCallActivityServices = new CallActivityServices();
            foreach (CRM_CallActivityRequest objCallActivity in lstCallActivities)
            {
                try
                {
                    #region Coomented code don't delete without ask
                    //string ret = string.Empty;
                    //StreamWriter requestWriter;
                    //var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    //if (webRequest != null)
                    //{
                    //    WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                    //    webRequest.Method = "POST";
                    //    webRequest.Headers.Add("oauth_token", objTokenResponse.access_token);
                    //    System.Net.ServicePointManager.Expect100Continue = false;
                    //    webRequest.ServicePoint.Expect100Continue = false;
                    //    webRequest.Timeout = 20000;
                    //    webRequest.ContentType = "application/json; charset=utf-8";


                    //    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    //    {
                    //        requestWriter.Write(JsonConvert.SerializeObject(objCallActivity));
                    //    }
                    //}

                    //HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    //Stream resStream = resp.GetResponseStream();
                    //StreamReader reader = new StreamReader(resStream);
                    //ret = reader.ReadToEnd();
                    #endregion
                    String ret = RequestResponse(ref objTokenResponse, objCallActivity, url);

                    CRM_CallActivityResponse objCallActivityResponse = JsonConvert.DeserializeObject<CRM_CallActivityResponse>(ret);


                    if (objCallActivityResponse != null && !string.IsNullOrEmpty(Convert.ToString(objCallActivity.CallActivityId)) && !string.IsNullOrEmpty(objCallActivityResponse.SugarCallActivityID))
                    {

                        objCallActivityServices.UpdateSugarId(Convert.ToInt64(objCallActivity.name), objCallActivityResponse.SugarCallActivityID);
                    }
                }
                catch (Exception ex)
                {

                    log.Error("CreateCallActivities" + ex.Message);
                }
            }
        }
        #endregion

        #region "Get RouteList Data By Date"
        public void GetRouteListDataByDate(ref CRM_TokenResponse objTokenResponse)
        {
            CRM_RouteListService objRouteService = new CRM_RouteListService();
            string strServiceName = "RouteList";
            DateTime dtLastUpdatedate = objRouteService.GetLastUpdateDateForUser(strServiceName);

            string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string serverMethodName = DataLayer.Configuration.Configuration.Instance.GetRouteListWithRelatedData();
            //string url = strServerURL + strZRTDetailsMethodName + "?filter[0][date_modified][$gte]=" + dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat) + "";
            // string url = "http://192.168.3.146/drlrun/rest/v10/getRouteListswithRelatedData?filter[0][date_modified][$gte]=2015-02-18";

            string crmRecordPerPage = DataLayer.Configuration.Configuration.Instance.CrmRecordPerPage();
            int offset = 0;
            while (offset != -1)
            {

                string url = String.Format("{0}{1}?deleted=1&max_num={2}&offset={3}&filter[0][date_modified][$gt]={4}&filter[1][isexport][$equals]=0", serverURL, serverMethodName, crmRecordPerPage, offset, dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat));
                try
                {
                    #region  Don't delete without ask
                    // bool httpResult = WebRequest.RegisterPrefix("https://", WebRequestCreator.);
                    //WebRequest request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    //request.Method = "GET";
                    //request.Headers["oauth_token"] = objTokenResponse.access_token;
                    //string ret = string.Empty;


                    //using (WebResponse response = request.GetResponse())
                    //{
                    //    using (Stream stream = response.GetResponseStream())
                    //    {
                    //        StreamReader reader = new StreamReader(stream);
                    //        ret = reader.ReadToEnd();

                    //    }
                    //}
                    #endregion
                    String ret = RequestResponse(ref objTokenResponse, null, url, null, "GET");
                    RouteListResponse objRouteListResponse = JsonConvert.DeserializeObject<RouteListResponse>(ret);
                    offset = objRouteListResponse.next_offset.ToInt32();
                    if (objRouteListResponse != null && objRouteListResponse.records.Count > 0)
                    {
                        log.Info("Response get successfully from CRM Server. Start Push in local DB");
                        CRM_RouteListService objRouteSrvice = new CRM_RouteListService();
                        objRouteSrvice.ADDSugarSchduleRoute(objRouteListResponse);
                        log.Info("local DB Operation completed");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Exception URL :" + url);
                    log.Error("GetRouteListDataByDate" + ex.Message);
                }
                log.Info("All RouteList Data get Successfull from CRM");
            }

        }
        #endregion

        #region "Add Sugar Route"
        public void AddScheduleRouteRecordsINTOSugar(ref CRM_TokenResponse objCRMTokenResponse, List<SugarRouteList> lstScheduleRote, StringBuilder sb)
        {
            string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string methodName = DataLayer.Configuration.Configuration.Instance.RouteList();

            //Creating new objects
            CRM_RouteListService objRouteListServices = new CRM_RouteListService();

            foreach (SugarRouteList objScheduleRoutes in lstScheduleRote)
            {

                try
                {
                    #region Coomented code don't delete without ask
                    //string ret = string.Empty;
                    //StreamWriter requestWriter;
                    //var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    //if (webRequest != null)
                    //{
                    //    WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                    //    webRequest.Method = "POST";
                    //    webRequest.Headers.Add("oauth_token", obj.access_token);
                    //    System.Net.ServicePointManager.Expect100Continue = false;
                    //    webRequest.ServicePoint.Expect100Continue = false;
                    //    webRequest.Timeout = 20000;
                    //    webRequest.ContentType = "application/json; charset=utf-8";


                    //    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    //    {
                    //        requestWriter.Write(JsonConvert.SerializeObject(objScheduleRoutes));
                    //    }
                    //}

                    //HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    //Stream resStream = resp.GetResponseStream();
                    //StreamReader reader = new StreamReader(resStream);
                    //ret = reader.ReadToEnd();
                    #endregion

                    //URL will change for PUT request as talked with CRM team
                    if (!String.IsNullOrEmpty(objScheduleRoutes.ScheduleRoutesSugarId))
                        methodName = "updateRouteList";
                    else
                        methodName = DataLayer.Configuration.Configuration.Instance.RouteList();

                    string url = serverURL + methodName;

                    //Create Rewuest for Add / Update Routelist without Accountid
                    String ret = RequestResponse(ref objCRMTokenResponse, objScheduleRoutes, url, objScheduleRoutes.ScheduleRoutesSugarId);

                    CRM_RouteListResponse objCRM_RouteListResponse = JsonConvert.DeserializeObject<CRM_RouteListResponse>(ret);

                    if (objScheduleRoutes.deleted)
                    {
                        LastRouteSyncDate = getDateTime(ref objCRMTokenResponse);
                        objRouteListServices.UpdateSugarId(Convert.ToInt64(objScheduleRoutes.RouteID), null, true, true);
                        continue;
                    }
                    //If Response Success
                    if (objCRM_RouteListResponse != null && !string.IsNullOrEmpty(objCRM_RouteListResponse.Sugar_Ids))
                    {

                        LastRouteSyncDate = objCRM_RouteListResponse.date_modified.ToUniversalTime();
                        objRouteListServices.UpdateSugarId(Convert.ToInt64(objScheduleRoutes.RouteID), Convert.ToString(objCRM_RouteListResponse.Sugar_Ids));

                        //Create Link between Routelist and Customer(Account) 
                        CRM_RouteListAccountRequest _objCRMRouteListAccountRequest = new CRM_RouteListAccountRequest();

                        _objCRMRouteListAccountRequest.ids = objScheduleRoutes.Ids;
                        //Create URL
                        string RoutelistAccountUrl = String.Format("{0}{1}/{2}/link", serverURL, DataLayer.Configuration.Configuration.Instance.RouteList(), objCRM_RouteListResponse.Sugar_Ids);

                        //No need to handle response
                        // It will create link between RouteList and Account
                        RequestResponse(ref objCRMTokenResponse, _objCRMRouteListAccountRequest, RoutelistAccountUrl);
                    }
                    else if (objCRM_RouteListResponse == null)
                    {
                        sb.Append(Convert.ToString(objScheduleRoutes.RouteID) + ",");
                    }
                    else if (string.IsNullOrEmpty(Convert.ToString(objCRM_RouteListResponse.Sugar_Ids)))
                    {
                        sb.Append(Convert.ToString(objScheduleRoutes.RouteID) + ",");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("AddScheduleRouteRecordsINTOSugar" + ex.Message);
                }
            }
        }
        public void AddSugarRoute(ref CRM_TokenResponse obj, List<CRM_RouteListRequest> lstScheduleRote)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["RouteList"];
            string url = strServerURL + strZRTDetailsMethodName;
            foreach (CRM_RouteListRequest objScheduleRoutes in lstScheduleRote)
            {

                try
                {
                    #region Coomented code don't delete without ask
                    //string ret = string.Empty;
                    //StreamWriter requestWriter;
                    //var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    //if (webRequest != null)
                    //{
                    //    WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                    //    webRequest.Method = "POST";
                    //    webRequest.Headers.Add("oauth_token", obj.access_token);
                    //    System.Net.ServicePointManager.Expect100Continue = false;
                    //    webRequest.ServicePoint.Expect100Continue = false;
                    //    webRequest.Timeout = 20000;
                    //    webRequest.ContentType = "application/json; charset=utf-8";


                    //    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    //    {
                    //        requestWriter.Write(JsonConvert.SerializeObject(objScheduleRoutes));
                    //    }
                    //}

                    //HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    //Stream resStream = resp.GetResponseStream();
                    //StreamReader reader = new StreamReader(resStream);
                    //ret = reader.ReadToEnd();
                    #endregion
                    String ret = RequestResponse(ref obj, objScheduleRoutes, url);
                    TempRouteListResponse objCRM_RouteListResponse = JsonConvert.DeserializeObject<TempRouteListResponse>(ret);
                    if (!string.IsNullOrEmpty(objCRM_RouteListResponse.records.Sugar_Ids))
                    {
                        CRM_RouteListService objRouteListServices = new CRM_RouteListService();

                        objRouteListServices.UpdateSugarId(Convert.ToInt64(objScheduleRoutes.RouteID), Convert.ToString(objCRM_RouteListResponse.records.Sugar_Ids));
                    }
                }
                catch (Exception ex)
                {
                    log.Error("AddSugarRoute " + ex.Message);


                }
            }
        }
        #endregion

        #region "Get Call Activity Records BY Date"
        public void GetCallActivityRecordsBYDate(ref CRM_TokenResponse objTokenResponse)
        {
            CallActivityServices objcallactivityservice = new CallActivityServices();

            string strServiceName = "CallActivity";
            DateTime dtLastUpdatedate = objcallactivityservice.GetLastSyncDate();
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strCallActivityMethodName = ConfigurationManager.AppSettings["CallActivities"];

            string crmRecordPerPage = DataLayer.Configuration.Configuration.Instance.CrmRecordPerPage();
            int offset = 0;
            while (offset != -1)
            {
                string url = String.Format("{0}{1}?deleted=1&max_num={2}&offset={3}&filter[0][date_modified][$gt]={4}&filter[1][isexport][$equals]=0", strServerURL, strCallActivityMethodName, crmRecordPerPage, offset, dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat));
                try
                {
                    log.Info(String.Format("Send request to CRM Server for Records : from {0} to {1}", offset, offset + crmRecordPerPage.ToInt32()));
                    String ret = RequestResponse(ref objTokenResponse, null, url, null, "GET");
                    ActivityResponse objActivityResponse = JsonConvert.DeserializeObject<ActivityResponse>(ret);
                    offset = objActivityResponse.next_offset.ToInt32();
                    if (objActivityResponse.records != null && objActivityResponse.records.Count > 0)
                    {
                        log.Info("Response get successfully from CRM Server. Start Push in local DB");
                        //Create new object for DB Update
                        objcallactivityservice.CallActivitySugarToLocal(objActivityResponse);
                        log.Info("Record Push in local DB successfully");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Exception URL :" + url);
                    log.Error("GetCallActivityRecordsBYDate " + ex.Message);
                }
            }
        }
        #endregion

        #region "Add CallActivities To Sugar"
        public void CreateCallActivitiesIntoSugar(ref CRM_TokenResponse objTokenResponse, List<CRM_CallActivityRequest> lstCallActivities, StringBuilder sb)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = DataLayer.Configuration.Configuration.Instance.CallActivities();
            string url = strServerURL + strZRTDetailsMethodName;
            //Created New Ovject for DB Update
            CallActivityServices objCallActivityServices = new CallActivityServices();
            int errorCount = 0;

            foreach (CRM_CallActivityRequest objCallActivity in lstCallActivities)
            {
                try
                {
                    #region Coomented code don't delete without ask

                    //string ret = string.Empty;
                    //StreamWriter requestWriter;
                    //var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;

                    //if (webRequest != null)
                    //{
                    //    WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                    //    if (!string.IsNullOrEmpty(objCallActivity.SugarCallActivityID))
                    //    {
                    //        url += strServerURL + strZRTDetailsMethodName + "/" + Convert.ToString(objCallActivity.SugarCallActivityID);
                    //        webRequest.Method = "PUT";
                    //    }
                    //    else
                    //        webRequest.Method = "POST";
                    //    webRequest.Headers.Add("oauth_token", objTokenResponse.access_token);
                    //    System.Net.ServicePointManager.Expect100Continue = false;
                    //    webRequest.ServicePoint.Expect100Continue = false;
                    //    webRequest.Timeout = 20000;
                    //    webRequest.ContentType = "application/json; charset=utf-8";


                    //    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    //    {
                    //        requestWriter.Write(JsonConvert.SerializeObject(objCallActivity));
                    //    }
                    //}

                    //HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    //Stream resStream = resp.GetResponseStream();
                    //StreamReader reader = new StreamReader(resStream);
                    //ret = reader.ReadToEnd();
                    #endregion

                    String ret = RequestResponse(ref errorCount, ref objTokenResponse, objCallActivity, url, objCallActivity.SugarCallActivityID);
                    if (errorCount > 5)
                    {
                        log.Info("Skip CallActivities Local To Sugar due to 404 Error");
                        break;
                    }

                    CRM_CallActivityResponse objCallActivityResponse = JsonConvert.DeserializeObject<CRM_CallActivityResponse>(ret);

                    if (objCallActivity.deleted)
                    {
                        LastCallActivitySyncDate = getDateTime(ref objTokenResponse);
                        objCallActivityServices.UpdateSugarId(Convert.ToInt64(objCallActivity.CallActivityId), null, true, true);
                        continue;
                    }

                    if (objCallActivityResponse != null && !string.IsNullOrEmpty(Convert.ToString(objCallActivity.CallActivityId)) && !string.IsNullOrEmpty(objCallActivityResponse.SugarCallActivityID))
                    {
                        LastCallActivitySyncDate = objCallActivityResponse.date_modified.ToUniversalTime();
                        objCallActivityServices.UpdateSugarId(Convert.ToInt64(objCallActivity.CallActivityId), objCallActivityResponse.SugarCallActivityID);
                    }
                    else if (objCallActivityResponse == null)
                    {
                        sb.Append(Convert.ToString(objCallActivity.CallActivityId) + ",");
                    }
                    else if (string.IsNullOrEmpty(Convert.ToString(objCallActivityResponse.SugarCallActivityID)))
                    {
                        sb.Append(Convert.ToString(objCallActivity.CallActivityId) + ",");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("CreateCallActivitiesIntoSugar " + ex.Message);
                }
            }
        }

        #endregion

        public DateTime getDateTime(ref CRM_TokenResponse objToken)
        {
            try
            {
                string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
                string methodName = "getUTCTime";
                string url = serverURL + methodName;
                String ret = RequestResponse(ref objToken, null, url, null, "GET");
                SugarUTC obj = JsonConvert.DeserializeObject<SugarUTC>(ret);
                return Convert.ToDateTime(obj.time);
            }
            catch
            {
                return Common.Library.GetCurrentCSTTime();
            }
        }

        #region "Add Customer For User"
        public void PostCustomerDetailsIntoSugar(ref CRM_TokenResponse objToken, List<CRM_CustomerRequest> lstCustomerResponse, StringBuilder sb)
        {
            string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string methodName = DataLayer.Configuration.Configuration.Instance.Accounts();
            int errorCount = 0;
            //creating object for update method
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            foreach (CRM_CustomerRequest objCustomer in lstCustomerResponse)
            {
                try
                {
                    string url = serverURL + methodName;
                    String ret = RequestResponse(ref errorCount, ref objToken, objCustomer, url, objCustomer.SugarCustomerId);
                    if (errorCount > 5)
                    {
                        log.Info("Skip PostCustomerDetailsIntoSugar Local To Sugar due to 404 Error");
                        break;
                    }
                    CRM_CustomerRequest objCRM_CustomerResponse = JsonConvert.DeserializeObject<CRM_CustomerRequest>(ret);

                    if (objCustomer.deleted)
                    {
                        LastCustomerSyncDate = getDateTime(ref objToken);
                        string sId = objCRM_CustomerResponse != null ? objCRM_CustomerResponse.SugarCustomerId : null;
                        objUZRTService.UpdateSugarCustomerId(Convert.ToInt64(objCustomer.CustomerID), sId, true, true);
                        continue;
                    }

                    if (objCRM_CustomerResponse != null && !string.IsNullOrEmpty(objCRM_CustomerResponse.SugarCustomerId))
                    {
                        LastCustomerSyncDate = objCRM_CustomerResponse.date_modified.ToUniversalTime();
                        objUZRTService.UpdateSugarCustomerId(Convert.ToInt64(objCustomer.CustomerID), Convert.ToString(objCRM_CustomerResponse.SugarCustomerId), objCRM_CustomerResponse.deleted, true);
                    }
                    else if (objCRM_CustomerResponse == null)
                    {
                        sb.Append(Convert.ToString(objCustomer.CustomerID) + ",");
                    }
                    else if (string.IsNullOrEmpty(Convert.ToString(objCRM_CustomerResponse.SugarCustomerId)))
                    {
                        sb.Append(Convert.ToString(objCustomer.CustomerID) + ",");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("PostCustomerDetailsIntoSugar " + ex.Message);
                    objUZRTService.UpdateSugarCustomerId(Convert.ToInt64(objCustomer.CustomerID), objCustomer.SugarCustomerId, objCustomer.deleted);
                }
            }
        }


        public void AddSupplyChain(ref CRM_TokenResponse objTokenRequest, DateTime? dtCurrentUTC)
        {
            try
            {
                string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
                string methodName = DataLayer.Configuration.Configuration.Instance.Accounts();

                CRM_SupplyChainService _CRMSupplyChainService = new CRM_SupplyChainService();

                for (int i = 0; i < 500; i++)
                {

                    log.Info(String.Format("AddSupplyChain : page {0} ", i));
                    List<CRM_SupplyChainRequest> _objCRMSupplyChainRequest = _CRMSupplyChainService.GetParentCustemerId(i, dtCurrentUTC);
                    if (_objCRMSupplyChainRequest != null && _objCRMSupplyChainRequest.Count() > 0)
                    {
                        log.Info(String.Format("AddSupplyChain : page {0} Record {1}", i, _objCRMSupplyChainRequest.Count()));

                        foreach (CRM_SupplyChainRequest item in _objCRMSupplyChainRequest)
                        {
                            if (!String.IsNullOrEmpty(item.sugarCustomerid) && item.ids != null)
                            {
                                string url = String.Format("{0}{1}/{2}/link", serverURL, methodName, item.sugarCustomerid);
                                if (_objCRMSupplyChainRequest != null)
                                {
                                    //No need to handle response
                                    RequestResponse(ref objTokenRequest, item, url);
                                    //Update IsExport
                                    _CRMSupplyChainService.UpdateIsExport(Convert.ToString(item.sugarCustomerid), dtCurrentUTC);
                                }
                            }
                        }
                        log.Info(String.Format("AddSupplyChain : page {0} Record {1} Completed", i, _objCRMSupplyChainRequest.Count()));
                    }
                    else
                    {
                        log.Info(String.Format("AddSupplyChain : No record found on page {0} ", i));
                        break;

                    }
                }
            }
            catch (Exception ex)
            {

                log.Error("AddSupplyChain " + ex.Message);
            }
        }

        #endregion

        #region "Post CustomerDocument for Sugar"
        public void DeleteCustoemrDocumentIntoSugar(ref CRM_TokenResponse objToken, List<string> sugarDocumentIds)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = "Documents";
            string url = strServerURL + strZRTDetailsMethodName;


            //Creating new object
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            foreach (String _DocumentSugarId in sugarDocumentIds)
            {

                try
                {
                    String ret = RequestResponse(ref objToken, null, url, _DocumentSugarId, "DELETE");
                    objUZRTService.UpdateSugarCustomerDocIdDelete(_DocumentSugarId);
                }
                catch (Exception ex)
                {
                    log.Error("PostCustomerDocumentIntoSugar " + ex.Message);
                }
            }

        }
        public void AddCustomerDocumentToSugar(ref CRM_TokenResponse objToken, List<CRM_CustomerDocRequest> lstCustomerDocRequest, StringBuilder sb)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = DataLayer.Configuration.Configuration.Instance.CreateDocument();
            string url = strServerURL + strZRTDetailsMethodName;
            //Creating new object
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            foreach (CRM_CustomerDocRequest objCustomer in lstCustomerDocRequest)
            {

                if (!CheckIfFileExistsOnServer(objCustomer.DocumentName) || objCustomer.ids == null)
                {
                    log.Error("Skip Document : either file not exits or Customer id not assign");
                    log.Error("objCustomer.ids = " + (objCustomer.ids != null ? String.Join(",", objCustomer.ids.ToArray()) : "Not Found"));
                    continue;
                }
                try
                {
                    #region Coomented code don't delete without ask
                    log.Info("in document");
                    //string ret = string.Empty;
                    //StreamWriter requestWriter;
                    //var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    //if (webRequest != null)
                    //{
                    //    WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                    //    webRequest.Method = "POST";
                    //    webRequest.Headers.Add("oauth_token", objToken.access_token);
                    //    System.Net.ServicePointManager.Expect100Continue = false;
                    //    webRequest.ServicePoint.Expect100Continue = false;
                    //    webRequest.Timeout = 20000;
                    //    webRequest.ContentType = "application/json; charset=utf-8";


                    //    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    //    {
                    //        requestWriter.Write(JsonConvert.SerializeObject(objCustomer));
                    //    }
                    //}

                    //HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    //Stream resStream = resp.GetResponseStream();
                    //StreamReader reader = new StreamReader(resStream);
                    //ret = reader.ReadToEnd();
                    #endregion


                    String ret = RequestResponse(ref objToken, objCustomer, url, objCustomer.SugarCustomerDocId);

                    CRM_CustomerDocRequest objCRM_CustomerResponse = JsonConvert.DeserializeObject<CRM_CustomerDocRequest>(ret);

                    log.Info("SugarCustomerDocId" + Convert.ToString(objCRM_CustomerResponse.SugarCustomerDocId));
                    if (objCRM_CustomerResponse != null && !string.IsNullOrEmpty(objCRM_CustomerResponse.SugarCustomerDocId))
                    {

                        objUZRTService.UpdateSugarCustomerDocId(Convert.ToInt64(objCustomer.CustomerDocumenId), Convert.ToString(objCRM_CustomerResponse.SugarCustomerDocId));
                    }
                    else if (objCRM_CustomerResponse == null)
                    {
                        sb.Append(Convert.ToString(objCustomer.CustomerDocumenId) + ",");

                    }
                    else if (string.IsNullOrEmpty(Convert.ToString(objCRM_CustomerResponse.SugarCustomerDocId)))
                    {
                        sb.Append(Convert.ToString(objCustomer.CustomerDocumenId) + ",");
                    }

                }
                catch (Exception ex)
                {
                    log.Error("PostCustomerDocumentIntoSugar " + ex.Message);
                    objUZRTService.UpdateSugarCustomerDocId(Convert.ToInt64(objCustomer.CustomerDocumenId), null);
                }
            }
        }
        private bool CheckIfFileExistsOnServer(string myURL)
        {
            try
            {
                log.Info("filepath : " + ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault() + "/Content/Customer/" + myURL + ":result : " + Convert.ToString(File.Exists(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault() + "/Content/Customer/" + myURL)));
                return File.Exists(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault() + "/Content/Customer/" + myURL);
                //Creating the HttpWebRequest
                //HttpWebRequest request = WebRequest.Create(myURL) as HttpWebRequest;
                ////Setting the Request method HEAD, you can also use GET too.
                //request.Method = "HEAD";

                //Uri uri = new Uri(myURL);

                //CredentialCache credentials = new CredentialCache();
                //NetworkCredential netCredential = new NetworkCredential(ConfigurationManager.AppSettings.GetValues("BasicAuthUserName").FirstOrDefault(), ConfigurationManager.AppSettings.GetValues("BasicAuthPassword").FirstOrDefault());
                //credentials.Add(uri, "Basic", netCredential);

                //request.Credentials = credentials;

                ////Getting the Web Response.
                //HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                ////Returns TURE if the Status code == 200
                //return (response.StatusCode == HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                log.Error("CheckIfFileExistsOnServer" + ex.Message);
                log.Error("FILE NOT FOUND " + myURL);
                //Any exception will returns false.
                return false;
            }
        }
        #endregion

        #region Get Customer detail by id"
        public void GetCustomerAccountIdsByDate(ref CRM_TokenResponse objTokenResponse)
        {
            List<CRM_AccountInfo> CRM_AccountInfoList = new List<CRM_AccountInfo>();
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            string strServiceName = "Users";
            DateTime dtLastUpdatedate = objUZRTService.GetLastSyncDate(strServiceName);
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = DataLayer.Configuration.Configuration.Instance.GetAccountListWithRelatedData();
            //SAMPLE URL With pagging http://192.168.3.146/drlrun/rest/v10/getAccountListwithRelatedData?max_num=50&offset=0&filter[0][date_modified][$gte]=2014-03-13T09:01:57
            string crmRecordPerPage = DataLayer.Configuration.Configuration.Instance.CrmRecordPerPage();
            int offset = 0;
            while (offset != -1)
            {
                string url = String.Format("{0}{1}?deleted=1&max_num={2}&offset={3}&filter[0][date_modified][$gt]={4}&filter[1][isexport][$equals]=0", strServerURL, strZRTDetailsMethodName, crmRecordPerPage, offset, dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat));
                try
                {
                    log.Info(String.Format("Send request to CRM Server for Records : from {0} to {1}", offset, offset + crmRecordPerPage.ToInt32()));
                    String ret = RequestResponse(ref objTokenResponse, null, url, null, "GET");
                    CRM_CustomerResponse objCRM_CustomerResponse = JsonConvert.DeserializeObject<CRM_CustomerResponse>(ret);

                    log.Info(string.Format("Get Customer from sugar {0} and response is '{1}'", objCRM_CustomerResponse.records != null ? objCRM_CustomerResponse.records.Count : 0, ret.ToString()));

                    offset = objCRM_CustomerResponse.next_offset.ToInt32();
                    if (objCRM_CustomerResponse.records != null && objCRM_CustomerResponse.records.Count > 0)
                    {
                        log.Info("Response get successfully from CRM Server. Start Push in local DB");
                        //Create new object for DB Update

                        CRM_AccountInfoList = objUZRTService.InsertSugarCustomer(objCRM_CustomerResponse);

                        log.Info("local DB Operation completed");

                        log.Info(string.Format("Update Deleted customer Start for {0}", CRM_AccountInfoList != null ? CRM_AccountInfoList.Count : 0));

                        if (CRM_AccountInfoList.Count > 0)
                        {
                            string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
                            string ZRTDetailsMethodName = DataLayer.Configuration.Configuration.Instance.AccountGetInfoApi();

                            foreach (var item in CRM_AccountInfoList)
                            {
                                log.Info(string.Format("Update Deleted customer number {0} and ID - {1}", item.CustomerNumber, item.CustomerId));
                                String rqtResponse = RequestResponse(ref objTokenResponse, null, serverURL + ZRTDetailsMethodName + "/" + item.ID, null, "GET");
                                CRM_AccountInfo objCRM_AccountInfo = JsonConvert.DeserializeObject<CRM_AccountInfo>(rqtResponse);
                                System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                                {
                                    if (objCRM_AccountInfo != null)
                                    {
                                        log.Info(string.Format("Update Deleted customer UpdateCustomerTerritory {0}", objCRM_AccountInfo.TerritoryID));
                                        dbml.UpdateCustomerTerritory(objCRM_AccountInfo.ID, objCRM_AccountInfo.TerritoryID, objCRM_AccountInfo.TeamID.ToSugarNullableInt32(), paramOutputMessage);
                                        log.Info(string.Format("UpdateCustomerTerritory  paramOutputMessage {0}", paramOutputMessage));

                                        string NewTerritoryID = string.Empty;
                                        var NewTerritory = dbml.TerritoryMasters.Where(p => p.Sugar_TerritoryId == objCRM_AccountInfo.TerritoryID).FirstOrDefault();
                                        if (NewTerritory != null)
                                            NewTerritoryID = NewTerritory.TerritoryID.ToString();

                                        log.Info(string.Format("Update Deleted customer NewTerritoryID is {0}", NewTerritoryID));
                                        if (!string.IsNullOrEmpty(item.TerritoryID) && item.TerritoryID != NewTerritoryID)
                                        {
                                            dbml.UpdateUserSync(item.TerritoryID);
                                            dbml.UpdateUserSugarSync(objCRM_AccountInfo.TerritoryID.ToString(), item.CustomerId);
                                        }
                                    }
                                    else
                                    {
                                        log.Info(string.Format("not able to get Deleted customer form sugar ", item.CustomerNumber));
                                    }
                                }
                            }

                        }

                        log.Info("Update Deleted customer End");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("GetCustomerAccountIdsByDate " + ex.Message);

                }
            }
            log.Info("All Customer(Account) Data get Successfull from CRM");
        }
        #endregion

        #region Get Contact detail by id"
        public void GetContactIdsByDate(ref CRM_TokenResponse objTokenResponse)
        {
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            string strServiceName = "Contact";
            DateTime dtLastUpdatedate = objUZRTService.GetLastSyncDateContact(strServiceName);
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = DataLayer.Configuration.Configuration.Instance.GetContactListWithRelatedData();

            //SAMPLE URL With pagging http://192.168.3.146/drlrun/rest/v10/Contacts?max_num=50&offset=0&filter[0][date_modified][$gte]=2014-03-13T09:01:57

            string crmRecordPerPage = DataLayer.Configuration.Configuration.Instance.CrmRecordPerPage();
            int offset = 0;
            while (offset != -1)
            {
                string url = String.Format("{0}{1}?deleted=1&max_num={2}&offset={3}&filter[0][date_modified][$gt]={4}", strServerURL, strZRTDetailsMethodName, crmRecordPerPage, offset, dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat));
                try
                {
                    log.Info(String.Format("Send request to CRM Server for Records : from {0} to {1}", offset, offset + crmRecordPerPage.ToInt32()));
                    String ret = RequestResponse(ref objTokenResponse, null, url, null, "GET");
                    CRM_ContactListResponse objCRM_ContactListResponse = JsonConvert.DeserializeObject<CRM_ContactListResponse>(ret);
                    offset = objCRM_ContactListResponse.next_offset.ToInt32();
                    if (objCRM_ContactListResponse.records != null && objCRM_ContactListResponse.records.Count > 0)
                    {
                        log.Info("Response get successfully from CRM Server. Start Push in local DB");
                        //Create new object for DB Update
                        objUZRTService.InsertSugarContact(objCRM_ContactListResponse);
                        log.Info("local DB Operation completed");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("GetContactIdsByDate " + ex.Message);

                }
            }
            log.Info("All Accounts Contacts Data get Successfull from CRM");
        }
        #endregion

        #region Post Contact Detail for Sugar
        public void PostContactDetailsIntoSugar(ref CRM_TokenResponse objToken, List<CRM_ContactRequest> lstContactResponse, StringBuilder sb)
        {
            string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string methodName = DataLayer.Configuration.Configuration.Instance.Contacts();

            //creating object for update method
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            foreach (CRM_ContactRequest objContact in lstContactResponse)
            {
                try
                {
                    string url = serverURL + methodName;

                    String ret = RequestResponse(ref objToken, objContact, url, objContact.SugarContactId);

                    CRM_ContactRequest objCRM_ContactResponse = JsonConvert.DeserializeObject<CRM_ContactRequest>(ret);

                    if (objContact.deleted)
                    {
                        LastCustomerSyncDate = getDateTime(ref objToken);
                        objUZRTService.UpdateSugarContactId(Convert.ToInt64(objContact.ContactID), null, true, true);
                        continue;
                    }

                    if (objCRM_ContactResponse != null && !string.IsNullOrEmpty(objCRM_ContactResponse.SugarContactId))
                    {
                        LastCustomerSyncDate = objCRM_ContactResponse.date_modified.ToUniversalTime();
                        objUZRTService.UpdateSugarContactId(Convert.ToInt64(objContact.ContactID), Convert.ToString(objCRM_ContactResponse.SugarContactId));
                    }
                    else if (objCRM_ContactResponse == null)
                    {
                        sb.Append(Convert.ToString(objContact.ContactID) + ",");
                    }
                    else if (string.IsNullOrEmpty(Convert.ToString(objCRM_ContactResponse.SugarContactId)))
                    {
                        sb.Append(Convert.ToString(objContact.ContactID) + ",");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("PostContactDetailsIntoSugar " + ex.Message);
                    objUZRTService.UpdateSugarContactId(Convert.ToInt64(objContact.ContactID), null);
                }
            }
        }
        #endregion

        #region Post Note Detail for Sugar
        public void PostNoteDetailsIntoSugar(ref CRM_TokenResponse objToken, List<CRM_NoteRequest> lstNoteResponse, StringBuilder sb)
        {
            string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string methodName = DataLayer.Configuration.Configuration.Instance.Notes();

            //creating object for update method
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            foreach (CRM_NoteRequest objNote in lstNoteResponse)
            {
                try
                {
                    string url = serverURL + methodName;

                    String ret = RequestResponse(ref objToken, objNote, url, objNote.SugarNoteId);

                    CRM_NoteRequest objCRM_NoteResponse = JsonConvert.DeserializeObject<CRM_NoteRequest>(ret);

                    if (objNote.deleted)
                    {
                        LastCustomerSyncDate = getDateTime(ref objToken);
                        objUZRTService.UpdateSugarNoteId(Convert.ToInt64(objNote.NoteID), null, true, true);
                        continue;
                    }

                    if (objCRM_NoteResponse != null && !string.IsNullOrEmpty(objCRM_NoteResponse.SugarNoteId))
                    {
                        LastCustomerSyncDate = objCRM_NoteResponse.date_modified.ToUniversalTime();
                        objUZRTService.UpdateSugarNoteId(Convert.ToInt64(objNote.NoteID), Convert.ToString(objCRM_NoteResponse.SugarNoteId));
                    }
                    else if (objCRM_NoteResponse == null)
                    {
                        sb.Append(Convert.ToString(objNote.NoteID) + ",");
                    }
                    else if (string.IsNullOrEmpty(Convert.ToString(objCRM_NoteResponse.SugarNoteId)))
                    {
                        sb.Append(Convert.ToString(objNote.NoteID) + ",");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("PostNoteDetailsIntoSugar " + ex.Message);
                    objUZRTService.UpdateSugarNoteId(Convert.ToInt64(objNote.NoteID), null);
                }
            }
        }
        #endregion

        #region Get Note detail by id"
        public void GetNoteIdsByDate(ref CRM_TokenResponse objTokenResponse)
        {
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            string strServiceName = "Note";
            DateTime dtLastUpdatedate = objUZRTService.GetLastSyncDateNote(strServiceName);
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strZRTDetailsMethodName = DataLayer.Configuration.Configuration.Instance.GetNoteListWithRelatedData();

            //SAMPLE URL With pagging http://192.168.3.146/drlrun/rest/v10/Notes?max_num=50&offset=0&filter[0][date_modified][$gte]=2014-03-13T09:01:57

            string crmRecordPerPage = DataLayer.Configuration.Configuration.Instance.CrmRecordPerPage();
            int offset = 0;
            while (offset != -1)
            {
                string url = String.Format("{0}{1}?deleted=1&max_num={2}&offset={3}&filter[0][date_modified][$gt]={4}", strServerURL, strZRTDetailsMethodName, crmRecordPerPage, offset, dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat));
                try
                {
                    log.Info(String.Format("Send request to CRM Server for Records : from {0} to {1}", offset, offset + crmRecordPerPage.ToInt32()));
                    String ret = RequestResponse(ref objTokenResponse, null, url, null, "GET");
                    CRM_NoteListResponse objCRM_NoteListResponse = JsonConvert.DeserializeObject<CRM_NoteListResponse>(ret);
                    offset = objCRM_NoteListResponse.next_offset.ToInt32();
                    if (objCRM_NoteListResponse.records != null && objCRM_NoteListResponse.records.Count > 0)
                    {
                        log.Info("Response get successfully from CRM Server. Start Push in local DB");
                        //Create new object for DB Update
                        objUZRTService.InsertSugarNote(objCRM_NoteListResponse);
                        log.Info("local DB Operation completed");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("GetNoteIdsByDate " + ex.Message);

                }
            }
            log.Info("All Accounts Notes Data get Successfull from CRM");
        }
        #endregion

        #region "Get Vrip List Data By Date"
        public void GetVripListDataByDate(ref CRM_TokenResponse objTokenResponse)
        {
            CorporateService objCorporateService = new CorporateService();
            string strServiceName = "Vrip";
            DateTime dtLastUpdatedate = objCorporateService.GetLastUpdateDateForUser(strServiceName);

            string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string serverMethodName = DataLayer.Configuration.Configuration.Instance.GetVripListWithRelatedData();
            //string url = strServerURL + strZRTDetailsMethodName + "?filter[0][date_modified][$gte]=" + dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat) + "";
            // string url = "http://192.168.3.146/drlrun/rest/v10/getVripListswithRelatedData?filter[0][date_modified][$gte]=2015-02-18";

            string crmRecordPerPage = DataLayer.Configuration.Configuration.Instance.CrmRecordPerPage();
            int offset = 0;
            while (offset != -1)
            {
                string url = String.Format("{0}{1}?deleted=1&max_num={2}&offset={3}&filter[0][date_modified][$gt]={4}&filter[1][isexport][$equals]=0", serverURL, serverMethodName, crmRecordPerPage, offset, dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat));
                try
                {
                    #region  Don't delete without ask
                    // bool httpResult = WebRequest.RegisterPrefix("https://", WebRequestCreator.);
                    //WebRequest request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    //request.Method = "GET";
                    //request.Headers["oauth_token"] = objTokenResponse.access_token;
                    //string ret = string.Empty;


                    //using (WebResponse response = request.GetResponse())
                    //{
                    //    using (Stream stream = response.GetResponseStream())
                    //    {
                    //        StreamReader reader = new StreamReader(stream);
                    //        ret = reader.ReadToEnd();

                    //    }
                    //}
                    #endregion
                    String ret = RequestResponse(ref objTokenResponse, null, url, null, "GET");
                    VripListResponse objVripListResponse = JsonConvert.DeserializeObject<VripListResponse>(ret);
                    offset = objVripListResponse.next_offset.ToInt32();
                    if (objVripListResponse != null && objVripListResponse.records.Count > 0)
                    {
                        log.Info("Response get successfully from CRM Server. Start Push in local DB");
                        CorporateService objCorporateSrvice = new CorporateService();
                        objCorporateSrvice.ADDSugarVrip(objVripListResponse);
                        log.Info("local DB Operation completed");
                    }
                }
                catch (Exception ex)
                {
                    offset = -1;
                    log.Error("Exception URL :" + url);
                    log.Error("GetVripListDataByDate" + ex.Message);
                }
                log.Info("All VripList Data get Successfull from CRM");
            }
        }
        #endregion

        #region "Add VRIP To Sugar"
        public void AddVRIPToSugar(ref CRM_TokenResponse obj, List<CRM_VripResponse> lstSugarVrip)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strSugarVrip = DataLayer.Configuration.Configuration.Instance.Vrip();
            string url = strServerURL + strSugarVrip;
            //Create new object for DB update
            CorporateService objCorporateServices = new CorporateService();

            foreach (CRM_VripResponse objSugar in lstSugarVrip)
            {
                try
                {
                    String ret = RequestResponse(ref obj, objSugar, url, objSugar.SugarId);
                    CRM_VripResponse objCRM_AddVripResponse = JsonConvert.DeserializeObject<CRM_VripResponse>(ret);
                    if (!string.IsNullOrEmpty(objCRM_AddVripResponse.SugarId))
                    {
                        objCorporateServices.UpdateSugarVripId(Convert.ToInt64(objSugar.VripID), Convert.ToString(objCRM_AddVripResponse.SugarId));
                    }
                }
                catch (Exception ex)
                {
                    log.Error("AddVripToSugar " + ex.Message);
                }
            }
        }
        #endregion

        #region "Get Travel List Data By Date"
        public void GetTravelListDataByDate(ref CRM_TokenResponse objTokenResponse)
        {
            CorporateService objCorporateService = new CorporateService();
            string strServiceName = "Travel";
            DateTime dtLastUpdatedate = objCorporateService.GetLastUpdateDateForUser(strServiceName);

            string serverURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string serverMethodName = DataLayer.Configuration.Configuration.Instance.GetTravelListWithRelatedData();
            //string url = strServerURL + strZRTDetailsMethodName + "?filter[0][date_modified][$gte]=" + dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat) + "";
            // string url = "http://192.168.3.146/drlrun/rest/v10/getTravelListswithRelatedData?filter[0][date_modified][$gte]=2015-02-18";

            string crmRecordPerPage = DataLayer.Configuration.Configuration.Instance.CrmRecordPerPage();
            int offset = 0;
            while (offset != -1)
            {

                string url = String.Format("{0}{1}?deleted=1&max_num={2}&offset={3}&filter[0][date_modified][$gt]={4}&filter[1][isexport][$equals]=0", serverURL, serverMethodName, crmRecordPerPage, offset, dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat));
                try
                {
                    #region  Don't delete without ask
                    // bool httpResult = WebRequest.RegisterPrefix("https://", WebRequestCreator.);
                    //WebRequest request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    //request.Method = "GET";
                    //request.Headers["oauth_token"] = objTokenResponse.access_token;
                    //string ret = string.Empty;


                    //using (WebResponse response = request.GetResponse())
                    //{
                    //    using (Stream stream = response.GetResponseStream())
                    //    {
                    //        StreamReader reader = new StreamReader(stream);
                    //        ret = reader.ReadToEnd();

                    //    }
                    //}
                    #endregion
                    String ret = RequestResponse(ref objTokenResponse, null, url, null, "GET");
                    TravelListResponse objTravelListResponse = JsonConvert.DeserializeObject<TravelListResponse>(ret);
                    offset = objTravelListResponse.next_offset.ToInt32();
                    if (objTravelListResponse != null && objTravelListResponse.records.Count > 0)
                    {
                        log.Info("Response get successfully from CRM Server. Start Push in local DB");
                        CorporateService objCorporateSrvice = new CorporateService();
                        objCorporateSrvice.ADDSugarTravel(objTravelListResponse);
                        log.Info("local DB Operation completed");
                    }
                }
                catch (Exception ex)
                {
                    offset = -1;
                    log.Error("Exception URL :" + url);
                    log.Error("GetTravelListDataByDate" + ex.Message);
                }
                log.Info("All TravelList Data get Successfull from CRM");
            }
        }
        #endregion

        #region "Add Travel To Sugar"
        public void AddTravelToSugar(ref CRM_TokenResponse obj, List<CRM_TravelResponse> lstSugarTravel)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strSugarTravel = DataLayer.Configuration.Configuration.Instance.Travel();
            string url = strServerURL + strSugarTravel;
            //Create new object for DB update
            CorporateService objCorporateServices = new CorporateService();

            foreach (CRM_TravelResponse objSugar in lstSugarTravel)
            {
                try
                {
                    String ret = RequestResponse(ref obj, objSugar, url, objSugar.SugarId);
                    CRM_TravelResponse objCRM_TravelResponse = JsonConvert.DeserializeObject<CRM_TravelResponse>(ret);
                    if (!string.IsNullOrEmpty(objCRM_TravelResponse.SugarId))
                    {
                        objCorporateServices.UpdateSugarTravelId(Convert.ToInt64(objSugar.TravelID), Convert.ToString(objCRM_TravelResponse.SugarId));
                    }
                }
                catch (Exception ex)
                {
                    log.Error("AddTravelToSugar " + ex.Message);
                }
            }
        }
        #endregion

        #region "Add Promotion To Sugar"

        public void AddPromotionToSugar(ref CRM_TokenResponse obj, List<CRM_PromotionResponse> lstSugarPromotion)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strSugarPromotion = DataLayer.Configuration.Configuration.Instance.Promotion();
            string url = strServerURL + strSugarPromotion;
            //Create new object for DB update
            CorporateService objCorporateServices = new CorporateService();

            foreach (CRM_PromotionResponse objSugar in lstSugarPromotion)
            {
                try
                {
                    String ret = RequestResponse(ref obj, objSugar, url, objSugar.SugarId);
                    CRM_PromotionResponse objCRM_PromotionResponse = JsonConvert.DeserializeObject<CRM_PromotionResponse>(ret);
                    if (!string.IsNullOrEmpty(objCRM_PromotionResponse.SugarId))
                    {
                        objCorporateServices.UpdateSugarPromotionId(Convert.ToInt64(objSugar.PromotionID), Convert.ToString(objCRM_PromotionResponse.SugarId));
                    }
                }
                catch (Exception ex)
                {
                    log.Error("AddPromotionToSugar " + ex.Message);
                }
            }
        }
        #endregion

        #region "Add ContractProgram To Sugar"

        public void AddContractProgramToSugar(ref CRM_TokenResponse obj, List<CRM_ContractProgramResponse> lstSugarContractProgram)
        {
            string strServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            string strSugarContractProgram = DataLayer.Configuration.Configuration.Instance.ContractProgram();
            string url = strServerURL + strSugarContractProgram;
            //Create new object for DB update
            CorporateService objCorporateServices = new CorporateService();

            foreach (CRM_ContractProgramResponse objSugar in lstSugarContractProgram)
            {
                try
                {
                    String ret = RequestResponse(ref obj, objSugar, url, objSugar.SugarId);
                    CRM_ContractProgramResponse objCRM_ContractProgramResponse = JsonConvert.DeserializeObject<CRM_ContractProgramResponse>(ret);
                    if (!string.IsNullOrEmpty(objCRM_ContractProgramResponse.SugarId))
                    {
                        objCorporateServices.UpdateSugarContractProgramId(Convert.ToInt64(objSugar.ContractProgramID), Convert.ToString(objCRM_ContractProgramResponse.SugarId));
                    }
                }
                catch (Exception ex)
                {
                    log.Error("AddPromotionToSugar " + ex.Message);
                }
            }
        }
        #endregion

        public bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        #region Added by shanil
        private string RequestResponse(ref CRM_TokenResponse tokenResponse, object writeObject, String url, String sugerid = null, string requestMethod = "POST", String contentType = "application/json; charset=utf-8")
        {
            string ret = string.Empty;
            string originalURL = url;
            try
            {
                string responseCode = string.Empty;
                if (!string.IsNullOrEmpty(sugerid))
                {
                    url += "/" + Convert.ToString(sugerid);
                    if (!requestMethod.Equals("DELETE", StringComparison.CurrentCultureIgnoreCase))
                    {
                        requestMethod = "PUT";
                    }
                }
                var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                webRequest.Method = requestMethod;

                if (webRequest != null)
                {

                    if (requestMethod != "GET")
                    {
                        webRequest.Headers.Add("oauth-token", tokenResponse.access_token);
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                        webRequest.Timeout = 30000;
                        webRequest.ContentType = contentType;
                        if (requestMethod != "DELETE")
                        {
                            using (StreamWriter requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                            {
                                requestWriter.Write(JsonConvert.SerializeObject(writeObject));
                            }
                        }
                    }
                    else
                    {
                        webRequest.Headers["oauth-token"] = tokenResponse.access_token;
                    }
                }
                HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                using (Stream resStream = resp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();
                }

                log.Info(string.Format("RequestResponse : Request Status is {0} and desc is {1}", resp.StatusCode, resp.StatusDescription));
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("401"))
                {
                    log.Error("RequestResponse : Requested URL" + url);
                    log.Error("RequestResponse : Error In Request : " + ex.Message);
                    return String.Empty;
                }

                log.Error("RequestResponse : Error In Request : " + ex.Message);
                log.Info("Old Token: " + tokenResponse.access_token);
                CRM_TokenResponse _newObjCRMTokenResponse = CrmHelper.Instance.CreateNewToken();
                if (_newObjCRMTokenResponse != null && String.IsNullOrEmpty(_newObjCRMTokenResponse.error))
                {
                    log.Info("Get New token Successfully");
                    tokenResponse = _newObjCRMTokenResponse;
                    log.Info("New Token: " + tokenResponse.access_token);
                    ret = RequestResponse(ref _newObjCRMTokenResponse, writeObject, originalURL, sugerid, requestMethod, contentType);
                }
                else
                {
                    log.Error("RequestResponse : Error in New Token request");
                }
            }
            return ret;
        }

        private string RequestResponse(ref int errorCount, ref CRM_TokenResponse tokenResponse, object writeObject, String url, String sugerid = null, string requestMethod = "POST", String contentType = "application/json; charset=utf-8")
        {
            string ret = string.Empty;
            string originalURL = url;
            try
            {
                string responseCode = string.Empty;
                if (!string.IsNullOrEmpty(sugerid))
                {
                    url += "/" + Convert.ToString(sugerid);
                    if (!requestMethod.Equals("DELETE", StringComparison.CurrentCultureIgnoreCase))
                    {
                        requestMethod = "PUT";
                    }
                }
                var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                webRequest.Method = requestMethod;

                if (webRequest != null)
                {

                    if (requestMethod != "GET")
                    {
                        webRequest.Headers.Add("oauth-token", tokenResponse.access_token);
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                        webRequest.Timeout = 30000;
                        webRequest.ContentType = contentType;
                        if (requestMethod != "DELETE")
                        {
                            using (StreamWriter requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                            {
                                requestWriter.Write(JsonConvert.SerializeObject(writeObject));
                            }
                        }
                    }
                    else
                    {
                        webRequest.Headers["oauth-token"] = tokenResponse.access_token;
                    }
                }
                HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                using (Stream resStream = resp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                }
                errorCount = 0;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("401"))
                {
                    log.Error("RequestResponse : Requested URL" + url);
                    log.Error("RequestResponse : Error In Request : " + ex.Message);
                    errorCount++;
                    return String.Empty;
                }

                log.Error("RequestResponse : Error In Request : " + ex.Message);
                log.Info("Old Token: " + tokenResponse.access_token);
                CRM_TokenResponse _newObjCRMTokenResponse = CrmHelper.Instance.CreateNewToken();
                if (_newObjCRMTokenResponse != null && String.IsNullOrEmpty(_newObjCRMTokenResponse.error))
                {
                    log.Info("Get New token Successfully");
                    tokenResponse = _newObjCRMTokenResponse;
                    log.Info("New Token: " + tokenResponse.access_token);
                    ret = RequestResponse(ref errorCount, ref _newObjCRMTokenResponse, writeObject, originalURL, sugerid, requestMethod, contentType);
                }
                else
                {
                    log.Error("RequestResponse : Error in New Token request");
                }
            }
            return ret;
        }

        #endregion
        public void SetCRMToken(CRM_TokenRequest objCRM_TokenRequest)
        {

            CRM_TokenResponse objCRMTokenResponse = new CRM_TokenResponse();
            objCRM_TokenRequest.grant_type = CRM_TokenCommon.grant_type;
            objCRM_TokenRequest.client_id = CRM_TokenCommon.client_id;
            objCRM_TokenRequest.client_secret = CRM_TokenCommon.client_secret;
            objCRM_TokenRequest.username = CRM_TokenCommon.username;
            objCRM_TokenRequest.password = CRM_TokenCommon.password;
            objCRM_TokenRequest.platform = CRM_TokenCommon.platform;
        }

    }
}
