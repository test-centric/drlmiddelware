using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Common;
using DataLayer.ResponseModel;
using Newtonsoft.Json;

namespace DataLayer.Services
{
    public class CRM_CustomerService
    {
        #region"Set CRM Token"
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
        #endregion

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

        #region " Get User Details"
        public CRM_UserResponse GetSugarUserDetail(string sugarCustomerId, CRM_TokenResponse objCRM_TokenResponse)
        {
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["Users"];
            string url = strServerURL + strZRTDetailsMethodName + "/" + sugarCustomerId + "";
            CRM_TokenRequest objCRM_TokenRequest = new CRM_TokenRequest();
            SetCRMToken(objCRM_TokenRequest);
            objCRM_TokenResponse = GetCRMToken(objCRM_TokenRequest);

            try
            {
                WebRequest request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                request.Method = "GET";
                request.Headers["oauth_token"] = objCRM_TokenResponse.access_token;
                string ret = string.Empty;
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(stream);
                        ret = reader.ReadToEnd();

                    }
                }

                CRM_UserResponse objCRM_UserResponse = JsonConvert.DeserializeObject<CRM_UserResponse>(ret);

                if (objCRM_UserResponse != null)
                {
                    return objCRM_UserResponse;
                }
                else
                    return null;


            }

            catch (Exception)
            {

                return null;
            }



        }
        public CRM_CustomerResponse GetSugarCustomerUserDetail(string sugarCustomerId, CRM_TokenResponse objCRM_TokenResponse)
        {
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["Users"];
            string url = strServerURL + strZRTDetailsMethodName + "/" + sugarCustomerId + "";
            CRM_TokenRequest objCRM_TokenRequest = new CRM_TokenRequest();
            SetCRMToken(objCRM_TokenRequest);
            objCRM_TokenResponse = GetCRMToken(objCRM_TokenRequest);

            try
            {
                WebRequest request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                request.Method = "GET";
                request.Headers["oauth_token"] = objCRM_TokenResponse.access_token;
                string ret = string.Empty;
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(stream);
                        ret = reader.ReadToEnd();

                    }
                }

                CRM_CustomerResponse objCRM_CustomerResponse = JsonConvert.DeserializeObject<CRM_CustomerResponse>(ret);

                if (objCRM_CustomerResponse != null)
                {

                    return objCRM_CustomerResponse;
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

        #region "Get AccountId's User Detail For Route List"
        public void GetAccountIdDetail(CRM_AccountResponse objCRM_AccountResponse, CRM_TokenResponse objCRM_TokenResponse)
        {


            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["Users"];
            CRM_TokenRequest objCRM_TokenRequest = new CRM_TokenRequest();
            SetCRMToken(objCRM_TokenRequest);
            objCRM_TokenResponse = GetCRMToken(objCRM_TokenRequest);
            for (int i = 0; i < objCRM_AccountResponse.records.Count; i++)
            {
                string sugarCustomerId = objCRM_AccountResponse.records[i].id.ToString();
                string url = strServerURL + strZRTDetailsMethodName + "/" + sugarCustomerId + "";
                if (!string.IsNullOrWhiteSpace(sugarCustomerId))
                {


                    try
                    {
                        WebRequest request = System.Net.WebRequest.Create(url) as HttpWebRequest;
                        request.Method = "GET";
                        request.Headers["oauth_token"] = objCRM_TokenResponse.access_token;
                        string ret = string.Empty;
                        using (WebResponse response = request.GetResponse())
                        {
                            using (Stream stream = response.GetResponseStream())
                            {
                                StreamReader reader = new StreamReader(stream);
                                ret = reader.ReadToEnd();

                            }
                        }

                        CRM_CustomerResponse objCRM_CustomerResponse = JsonConvert.DeserializeObject<CRM_CustomerResponse>(ret);

                        if (objCRM_CustomerResponse != null)
                        {
                            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
                            objUZRTService.InsertSugarCustomer(objCRM_CustomerResponse);

                        }


                    }

                    catch (Exception)
                    {


                    }

                }

            }
        }
        #endregion

        #region Get Customer detail by id"
        public CRM_CustomerResponse GetCustomerAccountIdsByDate(CRM_TokenResponse objTokenResponse)
        {

            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            string strServiceName = "Users";
            DateTime dtLastUpdatedate = objUZRTService.GetLastSyncDate(strServiceName);
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strZRTDetailsMethodName = ConfigurationManager.AppSettings["getAccountListwithRelatedData"];
            string url = strServerURL + strZRTDetailsMethodName + "?filter[0][date_modified][$gte]=" + dtLastUpdatedate.ToString(Common.StatusErrorResponses.ServiceDateFormat) + "";
            // string url = "http://192.168.3.146/drlrun/rest/v10/getAccountwithRelatedData/e8b4d558-37ef-742f-5c59-54fd192368d0";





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

                CRM_CustomerResponse objCRM_CustomerResponse = JsonConvert.DeserializeObject<CRM_CustomerResponse>(ret);

                if (objCRM_CustomerResponse.records != null && objCRM_CustomerResponse.records.Count > 0)
                {
                    UserZoneRegionTerritoryService objUZRT = new UserZoneRegionTerritoryService();
                    objUZRT.InsertSugarCustomer(objCRM_CustomerResponse);


                    return objCRM_CustomerResponse;
                }
                else
                {
                    //    CRM_CustomerResponse objCRM_CustomerResponse1 = new CRM_CustomerResponse();
                    //    if (!string.IsNullOrEmpty(ret))
                    //    {

                    //        UserZoneRegionTerritoryService objUZRT = new UserZoneRegionTerritoryService();
                    //        Records objrecord = JsonConvert.DeserializeObject<Records>(ret);
                    //        objCRM_CustomerResponse1.records = new List<Records>();
                    //        objCRM_CustomerResponse1.records.Add(objrecord);
                    //        // objCRM_CustomerResponse.records.Add(objrecord);
                    //        objUZRT.InsertSugarCustomer(objCRM_CustomerResponse1);
                    //    }
                    //    return objCRM_CustomerResponse1;
                    return null;
                }



            }
            catch (Exception)
            {

                return null;
            }




        }
        #endregion

        #region "Put Updated User INto Sugar"
        public void PutUpdatedUserINtoSugar(string SugarCustomerId, Records objRecords)
        {
            try
            {
                CRM_TokenRequest objCRM_TokenRequest = new CRM_TokenRequest();
                CRM_TokenResponse objCRM_TokenResponse = new CRM_TokenResponse();
                SetCRMToken(objCRM_TokenRequest);
                objCRM_TokenResponse = GetCRMToken(objCRM_TokenRequest);

                string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
                string strZRTDetailsMethodName = ConfigurationManager.AppSettings["Accounts"];

                if (objCRM_TokenResponse != null)
                {
                    string url = strServerURL + strZRTDetailsMethodName + "/" + SugarCustomerId;

                    string ret = string.Empty;
                    StreamWriter requestWriter;

                    var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    if (webRequest != null)
                    {
                        webRequest.Method = "PUT";
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        webRequest.Timeout = 20000;
                        webRequest.ContentType = "application/json; charset=utf-8";


                        using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                        {
                            requestWriter.Write(JsonConvert.SerializeObject(objRecords));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    Records objRecordsresponse = JsonConvert.DeserializeObject<Records>(ret);

                    if (!string.IsNullOrEmpty(objRecordsresponse.SugarCustomerId))
                    {

                    }

                }

            }
            catch (Exception ex)
            {

                //throw;
            }
        }
        #endregion

        #region "Put Updated CAll Activities Into Sugar"
        public void PutUpdatedCAllActivitiesIntoSugar(string SugarCallActivityId, CRM_CallActivityResponse objresponse)
        {
            try
            {
                CRM_TokenRequest objCRM_TokenRequest = new CRM_TokenRequest();
                CRM_TokenResponse objCRM_TokenResponse = new CRM_TokenResponse();
                SetCRMToken(objCRM_TokenRequest);
                objCRM_TokenResponse = GetCRMToken(objCRM_TokenRequest);

                string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
                string strZRTDetailsMethodName = ConfigurationManager.AppSettings["CallActivities"];

                if (objCRM_TokenResponse != null)
                {
                    string url = strServerURL + strZRTDetailsMethodName + "/" + SugarCallActivityId;

                    string ret = string.Empty;
                    StreamWriter requestWriter;


                    var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                    if (webRequest != null)
                    {
                        webRequest.Method = "PUT";
                        System.Net.ServicePointManager.Expect100Continue = false;
                        webRequest.ServicePoint.Expect100Continue = false;
                        webRequest.Timeout = 20000;
                        webRequest.ContentType = "application/json; charset=utf-8";


                        using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                        {
                            requestWriter.Write(JsonConvert.SerializeObject(objresponse));
                        }
                    }

                    HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                    Stream resStream = resp.GetResponseStream();
                    StreamReader reader = new StreamReader(resStream);
                    ret = reader.ReadToEnd();

                    CRM_CallActivityResponse objRecordsresponse = JsonConvert.DeserializeObject<CRM_CallActivityResponse>(ret);

                    if (!string.IsNullOrEmpty(objRecordsresponse.SugarCallActivityID))
                    {

                    }

                }

            }
            catch (Exception ex)
            {

                //throw;
            }
        }
        #endregion

    }
}
