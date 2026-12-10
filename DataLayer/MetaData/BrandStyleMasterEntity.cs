using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class StyleMasterEntity
    {
        [DataMember(Name = "styleid", EmitDefaultValue = false, Order = 0)]
        public Int64 StyleID { get; set; }

        [DataMember(Name = "stylename", EmitDefaultValue = false, Order = 1)]
        public string StyleName { get; set; }

        [DataMember(Name = "brandid", EmitDefaultValue = false, Order = 2)]
        public Int64 BrandID { get; set; }

        //[DataMember(Name = "brandname", EmitDefaultValue = false, Order = )]
        //public string BrandName { get; set; }

        [DataMember(Name = "status", EmitDefaultValue = false, Order = 3)]
        public Int32 status { get; set; }

        [DataMember(Name = "updateddatetime", EmitDefaultValue = false, Order = 4)]
        public DateTime UpdatedDateTime { get; set; }

    }

    [DataContract]
    public class BrandStyleMasterEntity : StyleMasterEntity
    {
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 2)]
        public string UpdateDate { get; set; }
    }

}


