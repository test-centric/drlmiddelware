using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class AVPMasterEntity
    {
        [DataMember(Name = "avpid", EmitDefaultValue = false, Order = 0)]
        public Int32 AVPID { get; set; }

        [DataMember(Name = "avpname", EmitDefaultValue = false, Order = 1)]
        public string AVPName { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 2)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "isactive", EmitDefaultValue = false, Order = 3)]
        public int IsActive { get; set; }

        [DataMember(Name = "isdeleted", EmitDefaultValue = false, Order = 4)]
        public int IsDeleted { get; set; }
    }

}
