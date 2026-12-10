using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class RoleMasterEntity
    {

        [DataMember(Name = "roleid", EmitDefaultValue = false, Order = 0)]
        public Int32 RoleID { get; set; }

        [DataMember(Name = "rolename", EmitDefaultValue = false, Order = 1)]
        public string RoleName { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 2)]
        public DateTime Updatedate { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 3)]
        public string Updateddate { get; set; }
    }

}
