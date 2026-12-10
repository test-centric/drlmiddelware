using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class ZoneMasterEntity
    {
        [DataMember(Name = "zoneid", EmitDefaultValue = false, Order = 0)]
        public Int32 ZoneID { get; set; }

        [DataMember(Name = "zonename", EmitDefaultValue = false, Order = 1)]
        public string ZoneName { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 2)]
        public DateTime UpdateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 3)]
        public string UpdatedDate { get; set; }
        [DataMember(Name = "avpid", EmitDefaultValue = false, Order = 4)]
        public int? AVPID { get; set; }
        [DataMember(Name = "isactive", EmitDefaultValue = false, Order = 5)]
        public int IsActive { get; set; }
        [DataMember(Name = "isdeleted", EmitDefaultValue = false, Order = 6)]
        public int IsDeleted { get; set; }
    }

}
