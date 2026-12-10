using System.Net;
using System.Web;
using System.Configuration;
using DataLayer.MetaData;
using System.IO;
using Newtonsoft.Json;
using System;

namespace DataLayer.Services
{
    public class CRMWebRequest
    {

        public string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
        public string strTokenMethodName = ConfigurationManager.AppSettings["LoginMethod"];

        public void SetCRMToken()
        {
            CRMTokenRequest objCRMRequestToken = new CRMTokenRequest();
            objCRMRequestToken.grant_type = CRMCommon.GrantType;
            objCRMRequestToken.client_id = CRMCommon.ClientID;
            objCRMRequestToken.client_secret = CRMCommon.ClientSecret;
            objCRMRequestToken.username = CRMCommon.UserName;
            objCRMRequestToken.password = CRMCommon.Password;
            objCRMRequestToken.platform = CRMCommon.Platform;

            CRMTokenResponse objCRMTokenResponse = new CRMTokenResponse();
            objCRMTokenResponse = GetCRMToken(objCRMRequestToken);
        }
        public CRMTokenResponse GetCRMToken(CRMTokenRequest obj)
        {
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

                CRMTokenResponse objCRMTokenResponse = JsonConvert.DeserializeObject<CRMTokenResponse>(ret);

                if (objCRMTokenResponse != null)
                    return objCRMTokenResponse;
                else
                    return null;

            }
            catch (Exception ex)
            {
                //log

                return null;
            }
        }
    }

}
