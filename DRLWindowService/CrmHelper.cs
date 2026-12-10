using Common;
using DataLayer.ResponseModel;
using DataLayer.Services;
using log4net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DRLWindowService
{
    public class CrmHelper
    {
        private static CrmHelper _crmHelper;

        public static CrmHelper  Instance
        {
            get
            {
                if (_crmHelper == null)
                {
                    _crmHelper = new CrmHelper();
                }
                return _crmHelper;
            }
        }

        private static readonly ILog log = LogManager.GetLogger(typeof(CrmHelper));

        public  String CrmServerURL { private set; get; }
        public  String CrmLoginMethod { private set; get; }


        #region constructor
        private CrmHelper()
        {
            CrmServerURL = DataLayer.Configuration.Configuration.Instance.SugarURL();
            CrmLoginMethod= DataLayer.Configuration.Configuration.Instance.LoginMethod();
        }
        #endregion

        #region Public Method
        public CRM_TokenResponse CreateNewToken()
        {
            try
            {
                //It will create Request
                CRM_TokenRequest objTokenRequest = CreateTokenRequest();
                CRM_TokenResponse objCRMTokenResponse = GetCRMToken(objTokenRequest);
                if (objCRMTokenResponse != null && String.IsNullOrEmpty(objCRMTokenResponse.error))
                {
                    return objCRMTokenResponse;
                }
                
            }
            catch (Exception ex)
            {
                log.Error("CrmHelper:" + ex.Message);
            }
            return null;

        }
        #endregion

        #region Private Methods
        private CRM_TokenRequest CreateTokenRequest()
        {
            CRM_TokenRequest requestobj = new CRM_TokenRequest();
            requestobj.grant_type = CRM_TokenCommon.grant_type;
            requestobj.client_id = CRM_TokenCommon.client_id;
            requestobj.client_secret = CRM_TokenCommon.client_secret;
            requestobj.username = CRM_TokenCommon.username;
            requestobj.password = CRM_TokenCommon.password;
            requestobj.platform = CRM_TokenCommon.platform;
            return requestobj;
        }
        public bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }


        private CRM_TokenResponse GetCRMToken(CRM_TokenRequest crmTokenRequest)
        {
            string requestURL = CrmServerURL + CrmLoginMethod;
            try
            {
                string ret = string.Empty;
                StreamWriter requestWriter;
                var webRequest = System.Net.WebRequest.Create(requestURL) as HttpWebRequest;
                if (webRequest != null)
                {
                    webRequest.Method = "POST";
                    System.Net.ServicePointManager.Expect100Continue = false;
                    webRequest.ServicePoint.Expect100Continue = false;
                    ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                    webRequest.Timeout = 20000;
                    webRequest.ContentType = "application/json; charset=utf-8";


                    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    {
                        requestWriter.Write(JsonConvert.SerializeObject(crmTokenRequest));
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
            }
            catch
            {
                throw;
            }
            return null;
        }
        #endregion
    }
}
