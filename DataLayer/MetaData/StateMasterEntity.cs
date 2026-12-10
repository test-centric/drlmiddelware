using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class StateMasterEntity
    {

        [DataMember(Name = "stateid", Order = 0)]
        public Int32 StateID { get; set; }

        [DataMember(Name = "statename", Order = 1)]
        public string StateName { get; set; }

        [DataMember(Name = "customstatement", Order = 2)]
        public string CustomStatement { get; set; }

        [DataMember(Name = "updatedatetime", EmitDefaultValue = false, Order = 3)]
        public DateTime Updatedate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 4)]
        public string Updateddate { get; set; }
    }
}
