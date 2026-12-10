using System.Collections.Generic;
using System.Runtime.Serialization;
using DataLayer.MetaData;
using System;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class UserSyncResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "IsSync", EmitDefaultValue = true, Order = 2)]
        public bool IsSync { get; set; }

        [DataMember(Name = "isusersync", EmitDefaultValue = true, Order = 3)]
        public bool IsUserSync { get; set; }     

        [DataMember(Name = "customeridsremovelist", EmitDefaultValue = true, Order = 4)]
        public List<long> CustomerIDsRemoveList { get; set; }
        
        [DataMember(Name = "lastusersyncutcdate", EmitDefaultValue = false, Order = 5)]
        public string lastUserSyncUTCDate { get; set; }

        [DataMember(Name = "lastusersyncterritoryutcdate", EmitDefaultValue = false, Order = 5)]
        public string lastUserSyncTerritoryUTCDate { get; set; }

        [DataMember(Name = "dbfilename", EmitDefaultValue = false, Order = 6)]
        public string DBFileName { get; set; }

        [DataMember(Name = "useridslist", EmitDefaultValue = true, Order = 7)]
        public List<long> UserIDsList { get; set; }

        [DataMember(Name = "usermsg", EmitDefaultValue = false, Order = 8)]
        public string UserMsg { get; set; }
    }
}
