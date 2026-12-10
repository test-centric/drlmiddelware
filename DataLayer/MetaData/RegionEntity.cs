using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class RegionMasterEntity
    {
        [DataMember(Name = "regionid", EmitDefaultValue = false, Order = 0)]
        public Int32 RegionID { get; set; }

        [DataMember(Name = "regionname", EmitDefaultValue = false, Order = 1)]
        public string RegionName { get; set; }

        [DataMember(Name = "zoneid", EmitDefaultValue = false, Order = 2)]
        public Int32 ZoneID { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 3)]
        public DateTime Updatedate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 4)]
        public string Updateddate { get; set; }

    }
}
