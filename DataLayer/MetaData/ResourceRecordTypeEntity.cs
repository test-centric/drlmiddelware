using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class RecordResourceTypeEntity
    {

        [DataMember(Name = "resourcetypeid", EmitDefaultValue = false, Order = 0)]
        public Int32 ResourceTypeID { get; set; }

        [DataMember(Name = "resourcename", EmitDefaultValue = false, Order = 1)]
        public string ResourceName { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 2)]
        public DateTime Updatedate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 3)]
        public string Updateddate { get; set; }

    }
}
