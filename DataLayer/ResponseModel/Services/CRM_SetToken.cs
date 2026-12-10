using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;
using DataLayer.ResponseModel;

namespace DataLayer.Services
{
    public class CRM_SetToken
    {
        public void SetCRMToken(CRM_TokenRequest objCRM_TokenRequest)
        {

            objCRM_TokenRequest.grant_type = CRM_TokenCommon.grant_type;
            objCRM_TokenRequest.client_id = CRM_TokenCommon.client_id;
            objCRM_TokenRequest.client_secret = CRM_TokenCommon.client_secret;
            objCRM_TokenRequest.username = CRM_TokenCommon.username;
            objCRM_TokenRequest.password = CRM_TokenCommon.password;
            objCRM_TokenRequest.platform = CRM_TokenCommon.platform;
          

        }
    }
}
