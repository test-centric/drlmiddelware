using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class GetUserTaxStatementEntity
    {
        [DataMember(Name = "username", Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "versionnumber", EmitDefaultValue = false, Order = 2)]
        public string VersionNumber { get; set; }

        [DataMember(Name = "UserTaxStatement", EmitDefaultValue = false, Order = 3)]
        public List<UserTaxStatementEntity> lstUserTaxStatement { get; set; }
    }

    [DataContract]
    public class UserTaxStatementEntity
    {
        [DataMember(Name = "DeviceUserTaxStatementID", EmitDefaultValue = false, Order = 0)]
        public string DeviceUserTaxStatementID { get; set; }

        [DataMember(Name = "UserID", EmitDefaultValue = false, Order = 1)]
        public long UserID { get; set; }

        [DataMember(Name = "Title", EmitDefaultValue = false, Order = 2)]
        public string Title { get; set; }

        [DataMember(Name = "Description", EmitDefaultValue = false, Order = 3)]
        public string Description { get; set; }

        [DataMember(Name = "IsExported", EmitDefaultValue = true, Order = 4)]
        public int IsExported { get; set; }

        [DataMember(Name = "IsDeleted", EmitDefaultValue = true, Order = 5)]
        public int IsDeleted { get; set; }

        public DateTime CreateDate { get; set; }

        [DataMember(Name = "CreatedDate", EmitDefaultValue = false, Order = 6)]
        public string CreatedDate { get; set; }

        [DataMember(Name = "CreatedBy", EmitDefaultValue = false, Order = 7)]
        public string CreatedBy { get; set; }

        public DateTime Updatedate { get; set; }

        [DataMember(Name = "UpdatedDate", EmitDefaultValue = false, Order = 8)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "UpdatedBy", EmitDefaultValue = false, Order = 9)]
        public string UpdatedBy { get; set; }
    }
}
