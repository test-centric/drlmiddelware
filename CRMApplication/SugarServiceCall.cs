using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using DataLayer.ResponseModel;
using DataLayer.Services;
using Newtonsoft.Json;
using System.Text;
using DataLayer.MetaData;
using DataLayer.Model;


namespace CRMApplication
{
    public class SugarServiceCall
    {
        #region "Get CRM Token"
        public CRM_TokenResponse GetCRMToken(CRM_TokenRequest obj)
        {
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strTokenMethodName = ConfigurationManager.AppSettings["LoginMethod"];
            string url = strServerURL + strTokenMethodName;
            try
            {
                string ret = string.Empty;
                StreamWriter requestWriter;

                var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                if (webRequest != null)
                {
                    webRequest.Method = "POST";
                    System.Net.ServicePointManager.Expect100Continue = false;
                    webRequest.ServicePoint.Expect100Continue = false;
                    webRequest.Timeout = 20000;
                    webRequest.ContentType = "application/json; charset=utf-8";


                    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    {
                        requestWriter.Write(JsonConvert.SerializeObject(obj));
                    }
                }

                HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                Stream resStream = resp.GetResponseStream();
                StreamReader reader = new StreamReader(resStream);
                ret = reader.ReadToEnd();

                CRM_TokenResponse objCRMTokenResponse = JsonConvert.DeserializeObject<CRM_TokenResponse>(ret);

                if (objCRMTokenResponse != null)
                {

                    return objCRMTokenResponse;
                }
                else
                    return null;

            }
            catch (Exception ex)
            {
                //log

                return null;
            }
        }
        #endregion
        #region "Add Orders To Sugar"

        public void AddOrdersToSugar(CRM_TokenResponse obj, List<SugarOrder> lstSugarOrders)
        {
            StringBuilder sb = new StringBuilder();

            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strSugarOrders = ConfigurationManager.AppSettings["SugarOrders"];
            string url = strServerURL + strSugarOrders;

            foreach (SugarOrder objSugar in lstSugarOrders)
            {
                try
                {
                    if (!string.IsNullOrEmpty(objSugar.SugarCRMOrderID))
                    {
                        url += "/" + Convert.ToString(objSugar.SugarCRMOrderID);

                    }

                    string ret = string.Empty;
                    StreamWriter requestWriter;
                    var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;

                    if (webRequest != null)
                    {
                        WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                        if (!string.IsNullOrEmpty(objSugar.SugarCRMOrderID))
                        {
                            url += strServerURL + strSugarOrders + "/" + Convert.ToString(objSugar.SugarCRMOrderID);
                            webRequest.Method = "PUT";
                        }
                        else
                            webRequest.Method = "POST";

                        webRequest.Headers.Add("oauth_token", obj.access_token);
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        webRequest.Timeout = 20000;
                        webRequest.ContentType = "application/json; charset=utf-8";


                        using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                        {
                            requestWriter.Write(JsonConvert.SerializeObject(objSugar));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    CRM_AddOrderResponse objCRM_ZRTResponse = JsonConvert.DeserializeObject<CRM_AddOrderResponse>(ret);

                    if (!string.IsNullOrEmpty(objCRM_ZRTResponse.SugarOrderID))
                    {
                        OrderServices objOrderServices = new OrderServices();
                        objOrderServices.UpdateSugarId(Convert.ToInt64(objSugar.OrderNo), Convert.ToString(objCRM_ZRTResponse.SugarOrderID));
                    }
                }
                catch (Exception ex)
                {
                    //log
                }
            }
        }
        #endregion
        #region "Add Corportate Program To Sugar"
        public void AddCorporateProgram(CRM_TokenResponse obj, List<SugarCorporateOrder> lstCorporateProgram)
        {

            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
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

                    if (objCRMCorporatePrograms != null)
                    {
                        CorporateService objCorporateServices = new CorporateService();
                        // objCorporateServices.UpdateSugarId(ObjCP.corporateprogramid, Convert.ToString(objCRMCorporatePrograms.SugarCorporateProgramID));
                    }


                }
                catch (Exception ex)
                {


                }
            }

        }
        #endregion
        #region "Ads User To Sugar"
        public CRM_ZRTResponse GetUsersZRTDetails(CRM_TokenResponse objToken)
        {

            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();


            string strServiceName = "Users";
            CRM_ZRTRequest objCRM_ZRTRequest = new CRM_ZRTRequest();
            objCRM_ZRTRequest.oauth_token = objToken.access_token;
            objCRM_ZRTRequest.UpdateDate = objUZRTService.GetLastSyncDate(strServiceName);
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["GetUsersZRTDetails"];
            string url = strServerURL + strZRTDetailsMethodName;

            try
            {

                string ret = string.Empty;
                StreamWriter requestWriter;
                var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                if (webRequest != null)
                {
                    WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                    webRequest.Method = "POST";
                    webRequest.Headers.Add("oauth_token", objCRM_ZRTRequest.oauth_token);
                    System.Net.ServicePointManager.Expect100Continue = false;
                    webRequest.ServicePoint.Expect100Continue = false;
                    webRequest.Timeout = 20000;
                    webRequest.ContentType = "application/json; charset=utf-8";


                    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    {
                        requestWriter.Write(JsonConvert.SerializeObject(objCRM_ZRTRequest.UpdateDate));
                    }
                }

                HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                Stream resStream = resp.GetResponseStream();
                StreamReader reader = new StreamReader(resStream);
                ret = reader.ReadToEnd();

                CRM_ZRTResponse objCRM_ZRTResponse = JsonConvert.DeserializeObject<CRM_ZRTResponse>(ret);

                if (objCRM_ZRTResponse != null)
                    return objCRM_ZRTResponse;

                else
                    return null;


            }
            catch (Exception)
            {

                return null;
            }
        }

        public void AddUserToSugar(CRM_TokenResponse obj, List<UserMasterEntity> lstUser)
        {
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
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
            catch (Exception)
            {

                throw;
            }

        }
        #endregion
        #region "Add Schedule Route To Sugar"
        #region"Get Accounts Ids For Users"
        public CRM_AccountResponse GetAccountIds(CRM_TokenResponse objTokenResponse)
        {
            string strServiceName = "Users";
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();

            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["Accounts"];
            string url = strServerURL + strZRTDetailsMethodName;

            DateTime dtUpdatedate = objUZRTService.GetLastSyncDate(strServiceName);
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
                    CRM_CustomerService objCustomerService = new CRM_CustomerService();
                    objCustomerService.GetAccountIdDetail(objCRM_AccountResponse, objTokenResponse);
                    // GetUserDetail(objCRM_AccountResponse, objTokenResponse);
                    return objCRM_AccountResponse;
                }
                else
                    return null;



            }
            catch (Exception)
            {

                return null;
            }




        }
        #endregion
        #region Get Account Customer detail by id"
        public CRM_RouteListResponse GetCustomerAccountIdForRoute(CRM_TokenResponse objTokenResponse)
        {

            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            string strServiceName = "RouteList";
            DateTime dtLastUpdatedate = objUZRTService.GetLastSyncDate(strServiceName);
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["Accounts"];
            string url = strServerURL + strZRTDetailsMethodName + "?filter[0][date_modified][$gte]=" + dtLastUpdatedate.ToString(Common.StatusErrorResponses.CallDateFormat) + "";


            try
            {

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

                CRM_RouteListResponse objCRM_RouteListResponse = JsonConvert.DeserializeObject<CRM_RouteListResponse>(ret);

                if (objCRM_RouteListResponse != null)
                {
                    CRM_RouteListService objRouteService = new CRM_RouteListService();
                    //objRouteService.ADDSugarSchduleRoute(objCRM_RouteListResponse);


                    return objCRM_RouteListResponse;
                }
                else
                    return null;



            }
            catch (Exception)
            {

                return null;
            }




        }
        #endregion
        #endregion
        #region"Get AccountUser  Details"
        public void GetUserDetail(CRM_AccountResponse objCRM_AccountResponse, CRM_TokenResponse objTokenResponse)
        {
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["Accounts"];
            string url = strServerURL + strZRTDetailsMethodName;

            for (int i = 0; i < objCRM_AccountResponse.records.Count; i++)
            {
                string SugarUserIds = objCRM_AccountResponse.records[i].id.ToString();

                if (!string.IsNullOrWhiteSpace(SugarUserIds))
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
                            webRequest.Headers.Add("oauth_token", objTokenResponse.access_token);
                            System.Net.ServicePointManager.Expect100Continue = false;
                            webRequest.ServicePoint.Expect100Continue = false;
                            webRequest.Timeout = 20000;
                            webRequest.ContentType = "application/json; charset=utf-8";


                            using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                            {
                                requestWriter.Write(JsonConvert.SerializeObject(SugarUserIds));
                            }
                        }

                        HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                        Stream resStream = resp.GetResponseStream();
                        StreamReader reader = new StreamReader(resStream);
                        ret = reader.ReadToEnd();

                        CRM_RouteListResponse objCRM_RouteListResponse = JsonConvert.DeserializeObject<CRM_RouteListResponse>(ret);

                        if (objCRM_RouteListResponse != null)
                        {
                            CRM_RouteListService objRouteService = new CRM_RouteListService();
                            //objRouteService.ADDSugarSchduleRoute(objCRM_RouteListResponse);
                        }


                    }

                    catch (Exception)
                    {


                    }

                }
            }
        }
        #endregion
        #region "Add Sugar Route"
        public void AddScheduleRouteRecordsINTOSugar(CRM_TokenResponse obj, List<SugarRouteList> lstScheduleRote)
        {


            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["RouteList"];
            string url = strServerURL + strZRTDetailsMethodName;
            foreach (SugarRouteList objScheduleRoutes in lstScheduleRote)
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
                            requestWriter.Write(JsonConvert.SerializeObject(objScheduleRoutes));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    TempRouteListResponse objCRM_RouteListResponse = JsonConvert.DeserializeObject<TempRouteListResponse>(ret);
                    if (!string.IsNullOrEmpty(objCRM_RouteListResponse.records.Sugar_Ids))
                    {
                        CRM_RouteListService objRouteListServices = new CRM_RouteListService();
                        objRouteListServices.UpdateSugarId(Convert.ToInt64(objScheduleRoutes.RouteID), Convert.ToString(objCRM_RouteListResponse.records.Sugar_Ids));
                    }



                }

                catch (Exception ex)
                {


                }
            }
        }
        public void AddSugarRoute(CRM_TokenResponse obj, List<CRM_RouteListRequest> lstScheduleRote)
        {


            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["RouteList"];
            string url = strServerURL + strZRTDetailsMethodName;
            foreach (CRM_RouteListRequest objScheduleRoutes in lstScheduleRote)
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
                            requestWriter.Write(JsonConvert.SerializeObject(objScheduleRoutes));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    TempRouteListResponse objCRM_RouteListResponse = JsonConvert.DeserializeObject<TempRouteListResponse>(ret);
                    if (!string.IsNullOrEmpty(objCRM_RouteListResponse.records.Sugar_Ids))
                    {
                        CRM_RouteListService objRouteListServices = new CRM_RouteListService();

                        objRouteListServices.UpdateSugarId(Convert.ToInt64(objScheduleRoutes.RouteID), Convert.ToString(objCRM_RouteListResponse.records.Sugar_Ids));
                    }



                }

                catch (Exception ex)
                {


                }
            }
        }
        #endregion
        #region "Add CallActivities To Sugar"
        public void CreateCallActivitiesIntoSugar(CRM_TokenResponse objTokenResponse, List<CRM_CallActivityRequest> lstCallActivities)
        {


            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["CallActivities"];
            string url = strServerURL + strZRTDetailsMethodName;
            foreach (CRM_CallActivityRequest objCallActivity in lstCallActivities)
            {
                try
                {

                    string ret = string.Empty;
                    StreamWriter requestWriter;
                    var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;

                    if (webRequest != null)
                    {
                        WebHeaderCollection myWebHeaderCollection = webRequest.Headers;
                        if (!string.IsNullOrEmpty(objCallActivity.SugarCallActivityID))
                        {
                            url += strServerURL + strZRTDetailsMethodName + "/" + Convert.ToString(objCallActivity.SugarCallActivityID);
                            webRequest.Method = "PUT";
                        }
                        else
                            webRequest.Method = "POST";
                        webRequest.Headers.Add("oauth_token", objTokenResponse.access_token);
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        webRequest.Timeout = 20000;
                        webRequest.ContentType = "application/json; charset=utf-8";


                        using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                        {
                            requestWriter.Write(JsonConvert.SerializeObject(objCallActivity));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    CRM_CallActivityResponse objCallActivityResponse = JsonConvert.DeserializeObject<CRM_CallActivityResponse>(ret);

                    if (objCallActivityResponse != null && !string.IsNullOrEmpty(Convert.ToString(objCallActivity.CallActivityId)) && !string.IsNullOrEmpty(objCallActivityResponse.SugarCallActivityID))
                    {
                        CallActivityServices objCallActivityServices = new CallActivityServices();
                        objCallActivityServices.UpdateSugarId(Convert.ToInt64(objCallActivity.CallActivityId), objCallActivityResponse.SugarCallActivityID);
                    }
                }
                catch (Exception ex)
                {


                }
            }

        }
        #endregion
               
        #region   Get Route List with Related Accounts

        public void GetRouteListwithRelatedAccounts(CRM_TokenResponse objTokenResponse)
        {
            //DateTime dtLastUpdatedate = objUZRTService.GetLastUpdateDateForUser(strServiceName);
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["getRouteListswithRelatedData"];
            string url = strServerURL + strZRTDetailsMethodName;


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

                RouteListResponse objRouteListResponse = JsonConvert.DeserializeObject<RouteListResponse>(ret);

                if (objRouteListResponse != null)
                {
                    CRM_RouteListService objRouteSrvice = new CRM_RouteListService();
                    objRouteSrvice.ADDSugarSchduleRoute(objRouteListResponse);
                }




            }
            catch (Exception ex)
            {


            }
        }

        #endregion
        #region "Get Call Activity Records BY Date"
        public ActivityResponse GetCallActivityRecordsBYDate(CRM_TokenResponse objTokenResponse)
        {
            CallActivityServices objcallactivityservice = new CallActivityServices();

            string strServiceName = "CallActivity";
            DateTime dtLastUpdatedate = objcallactivityservice.GetLastSyncDate();
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strCallActivityMethodName = ConfigurationManager.AppSettings["CallActivities"];
            string url = strServerURL + strCallActivityMethodName + "?filter[0][date_modified][$gte]=" + dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat) + "";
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

                ActivityResponse objActivityResponse = JsonConvert.DeserializeObject<ActivityResponse>(ret);

                if (objActivityResponse != null)
                {
                    objcallactivityservice.CallActivitySugarToLocal(objActivityResponse);
                    return objActivityResponse;
                }
                else
                    return null;




            }
            catch (Exception ex)
            {

                return null;
            }

        }
        #endregion

        #region "Get RouteList Data By Date"
        public void GetRouteListDataByDate(CRM_TokenResponse objTokenResponse)
        {
            CRM_RouteListService objRouteService = new CRM_RouteListService();
            string strServiceName = "RouteList";
            DateTime dtLastUpdatedate = objRouteService.GetLastUpdateDateForUser(strServiceName);
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["getRouteListswithRelatedData"];
            string url = strServerURL + strZRTDetailsMethodName + "?filter[0][date_modified][$gte]=" + dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat) + "";
            // string url = "http://192.168.3.146/drlrun/rest/v10/getRouteListswithRelatedData?filter[0][date_modified][$gte]=2015-02-18";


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

                RouteListResponse objRouteListResponse = JsonConvert.DeserializeObject<RouteListResponse>(ret);

                if (objRouteListResponse != null && objRouteListResponse.records.Count > 0)
                {
                    CRM_RouteListService objRouteSrvice = new CRM_RouteListService();
                    objRouteSrvice.ADDSugarSchduleRoute(objRouteListResponse);
                }




            }
            catch (Exception ex)
            {


            }


        }
        #endregion
        #region "Get Single Route List with Related Accounts"

        public void GetSingleRouteListwithRelatedAccounts(CRM_TokenResponse objTokenResponse)
        {
            CRM_RouteListService objRouteService = new CRM_RouteListService();
            string strServiceName = "RouteList";
            string SugarRouteID = objRouteService.GetsugarRouteIdForDetail();
            if (!string.IsNullOrEmpty(SugarRouteID))
            {
                string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
                string strZRTDetailsMethodName = ConfigurationManager.AppSettings["getRouteListwithRelatedData"];

                string url = strServerURL + strZRTDetailsMethodName + "/" + SugarRouteID;




                try
                {
                    // bool httpResult = WebRequest.RegisterPrefix("https://", WebRequestCreator.);

                    WebRequest request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    request.Method = "GET";
                    request.Headers["oauth-token"] = objTokenResponse.access_token;
                    string ret = string.Empty;


                    using (WebResponse response = request.GetResponse())
                    {
                        using (Stream stream = response.GetResponseStream())
                        {
                            StreamReader reader = new StreamReader(stream);
                            ret = reader.ReadToEnd();

                        }
                    }

                    RouteListResponse objRouteListResponse = JsonConvert.DeserializeObject<RouteListResponse>(ret);

                    if (objRouteListResponse != null)
                    {
                        CRM_RouteListService objRouteSrvice = new CRM_RouteListService();
                        objRouteSrvice.ADDSugarSchduleRoute(objRouteListResponse);
                    }




                }
                catch (Exception ex)
                {


                }
            }
            else
            {
            }
        }
        #endregion


        #region "Post CustomerDocument for Sugar"
        public void PostCustomerDocumentIntoSugar(CRM_TokenResponse objToken, List<CRM_CustomerDocRequest> lstCustomerDocRequest)
        {
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["createDocument"];
            string url = strServerURL + strZRTDetailsMethodName;
            foreach (CRM_CustomerDocRequest objCustomer in lstCustomerDocRequest)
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
                        webRequest.Headers.Add("oauth_token", objToken.access_token);
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        webRequest.Timeout = 20000;
                        webRequest.ContentType = "application/json; charset=utf-8";


                        using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                        {
                            requestWriter.Write(JsonConvert.SerializeObject(objCustomer));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    CRM_CustomerDocRequest objCRM_CustomerResponse = JsonConvert.DeserializeObject<CRM_CustomerDocRequest>(ret);
                    if (objCRM_CustomerResponse != null)
                    {
                        // UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
                        // objUZRTService.UpdateSugarCustomerId(Convert.ToInt64(objCustomer.CustomerID), Convert.ToString(objCRM_CustomerResponse.SugarCustomerId));
                    }

                }
                catch (Exception ex)
                {

                    throw ex;
                }



            }

        }

        #endregion

    }
}