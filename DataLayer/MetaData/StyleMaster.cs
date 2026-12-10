using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class CustomStyleMasterEntity
    {
        [DataMember(Name = "styleid", EmitDefaultValue = false, Order = 0)]
        public Int64 StyleID { get; set; }

        [DataMember(Name = "stylename", EmitDefaultValue = false, Order = 1)]
        public string StyleName { get; set; }

        [DataMember(Name = "brandid", EmitDefaultValue = false, Order = 2)]
        public Int64 BrandID { get; set; }

        [DataMember(Name = "brandname", EmitDefaultValue = false, Order = 3)]
        public string BrandName { get; set; }

        [DataMember(Name = "status", EmitDefaultValue = false, Order = 4)]
        public Int32 status { get; set; }
    }
}
