using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class AuthorizationCodeEntity
    {
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "access_token", EmitDefaultValue = false, Order = 2)]
        public string AccessToken { get; set; }

        [DataMember(Name = "expires_at", EmitDefaultValue = false, Order = 3)]
        public string ExpiresAt { get; set; }

        [DataMember(Name = "merchant_id", EmitDefaultValue = false, Order = 4)]
        public string MerchantId { get; set; }

        [DataMember(Name = "refresh_token", EmitDefaultValue = false, Order = 5)]
        public string RefreshToken { get; set; }

        [DataMember(Name = "token_type", EmitDefaultValue = false, Order = 6)]
        public string TokenType { get; set; }
        [DataMember(Name = "client_id", EmitDefaultValue = false, Order = 7)]
        public string ClientId { get; set; }

        [DataMember(Name = "client_secret", EmitDefaultValue = false, Order = 8)]
        public string ClientSecret { get; set; }
    }
}
