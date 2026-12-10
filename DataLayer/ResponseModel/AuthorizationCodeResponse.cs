using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class AuthorizationCodeResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 2)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 3)]
        public List<string> lstError { get; set; }

        [DataMember(Name = "authorization", EmitDefaultValue = false, Order = 4)]
        public SquareAuthorization squareAuthorization { get; set; }
    }
    [DataContract]
    public class SquareAuthorization
    {
        [DataMember(Name = "authorizationCode", EmitDefaultValue = false, Order = 0)]
        public string AuthorizationCode { get; set; }

        [DataMember(Name = "expiresat", EmitDefaultValue = false, Order = 1)]
        public string ExpiresAt { get; set; }
    }
    public class AuthorizationModel
    {
        public string authorization_code { get; set; }

        public string expires_at { get; set; }


    }
    public class RefershTokenModel
    {
        public string access_token { get; set; }

        public string token_type { get; set; }
        public string expires_at { get; set; }

        public string merchant_id { get; set; }

        public string refresh_token { get; set; }


    }
}
