using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class ProductRoleLinkEntity
    {

        [DataMember(Name = "productrolelinkid", EmitDefaultValue = false, Order = 0)]
        public Int64 ProductRoleLinkID { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 1)]
        public Int64 ProductID { get; set; }

        [DataMember(Name = "roleid", EmitDefaultValue = false, Order = 2)]
        public Int32 RoleID { get; set; }

        [DataMember(Name = "status", EmitDefaultValue = true, Order = 3)]
        public bool Status { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 3)]
        public DateTime? Updatedate { get; set; }
    }

}
