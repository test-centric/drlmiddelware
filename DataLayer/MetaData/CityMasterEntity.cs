using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class CityMasterEntity
    {

        [DataMember(Name = "cityid", EmitDefaultValue = false, Order = 0)]
        public Int32 CityID { get; set; }

        [DataMember(Name = "cityname", EmitDefaultValue = false, Order = 1)]
        public string CityName { get; set; }

        [DataMember(Name = "stateid", EmitDefaultValue = false, Order = 2)]
        public Int64 StateID { get; set; }


        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 3)]
        public DateTime Updatedate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 4)]
        public string Updateddate { get; set; }
    }
}
