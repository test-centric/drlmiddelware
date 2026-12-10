using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_TokenResponse
    {
         [DataMember(Name = "access_token", EmitDefaultValue = false, Order = 0)]
        public string access_token { get; set; }
         [DataMember(Name = "expires_in", EmitDefaultValue = false, Order = 1)]
        public int expires_in { get; set; }
         [DataMember(Name = "token_type", EmitDefaultValue = false, Order = 2)]
        public string token_type { get; set; }
         [DataMember(Name = "scope", EmitDefaultValue = false, Order =3)]
        public string scope { get; set; }
         [DataMember(Name = "refresh_token", EmitDefaultValue = false, Order = 4)]
        public string refresh_token { get; set; }
         [DataMember(Name = "refresh_expires_in", EmitDefaultValue = false, Order = 5)]
        public int refresh_expires_in { get; set; }
         [DataMember(Name = "download_token", EmitDefaultValue = false, Order = 6)]
        public string download_token { get; set; }
         [DataMember(Name = "error", EmitDefaultValue = false, Order = 7)]
         public string error { get; set; }
        [DataMember(Name = "error_message", EmitDefaultValue = false, Order = 8)]
        public string error_message { get; set; }
            
    }
    [DataContract]
    public class CRM_TokenRequest
    {
         [DataMember(Name = "grant_type", EmitDefaultValue = false, Order = 0)]
        public string grant_type { get; set; }
         [DataMember(Name = "client_id", EmitDefaultValue = false, Order = 1)]
        public string client_id { get; set; }
         [DataMember(Name = "client_secret", EmitDefaultValue = false, Order = 2)]
        public string client_secret { get; set; }
         [DataMember(Name = "username", EmitDefaultValue = false, Order = 3)]
        public string username { get; set; }
         [DataMember(Name = "password", EmitDefaultValue = false, Order = 4)]
        public string password { get; set; }
         [DataMember(Name = "platform", EmitDefaultValue = false, Order = 5)]
        public string platform { get; set; }
    }
}
