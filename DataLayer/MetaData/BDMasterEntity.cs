using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class BDMasterEntity
    {
        [DataMember(Name = "bdid", EmitDefaultValue = false, Order = 0)]
        public Int32 BDID { get; set; }

        [DataMember(Name = "bdname", EmitDefaultValue = false, Order = 1)]
        public string BDName { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 2)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "approver", EmitDefaultValue = false, Order = 3)]
        public int? Approver { get; set; }

        [DataMember(Name = "isactive", EmitDefaultValue = false, Order = 4)]
        public int IsActive { get; set; }

        [DataMember(Name = "isdeleted", EmitDefaultValue = false, Order = 5)]
        public int IsDeleted { get; set; }
    }

}
