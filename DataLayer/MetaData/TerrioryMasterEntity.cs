using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{

    [DataContract]
    public class TerritoryMasterEntity
    {
        [DataMember(Name = "territoryid", EmitDefaultValue = false, Order = 0)]
        public Int32 TerritoryID { get; set; }

        [DataMember(Name = "territoryname", EmitDefaultValue = false, Order = 1)]
        public string TerritoryName { get; set; }

        [DataMember(Name = "regionid", EmitDefaultValue = false, Order = 2)]
        public Int32 RegionID { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 3)]
        public DateTime UpdateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 4)]
        public string UpdatedDate { get; set; }
        [DataMember(Name = "bdid", EmitDefaultValue = false, Order = 5)]
        public int? BDID { get; set; }
        [DataMember(Name = "isactive", EmitDefaultValue = false, Order = 6)]
        public int? IsActive { get; set; }
        [DataMember(Name = "isdeleted", EmitDefaultValue = false, Order = 7)]
        public int? IsDeleted { get; set; }

    }

}
