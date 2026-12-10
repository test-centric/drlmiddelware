using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class CategoryMasterEntity
    {

        [DataMember(Name = "categoryid", EmitDefaultValue = false, Order = 0)]
        public Int64 CategoryID { get; set; }

        [DataMember(Name = "categoryname", EmitDefaultValue = false, Order = 1)]
        public string Categoryname { get; set; }

        [DataMember(Name = "parentcategoryid", Order = 2)]
        public Int64 ParentCategoryID { get; set; }

        [DataMember(Name = "status", Order = 3)]
        public Int32 status { get; set; }

        [DataMember(Name = "imagefilename", Order = 4)]
        public string ImageFileName { get; set; }

        [DataMember(Name = "imagefilenamestream", EmitDefaultValue = false, Order = 5)]
        public string ImageFileNameStream { get; set; }

        [DataMember(Name = "promoid", Order = 6)]
        public Int32? PromoID { get; set; }

        [DataMember(Name = "langid", Order = 7)]
        public Int32? LangID { get; set; }

        [DataMember(Name = "prioriry", Order = 8)]
        public Int32? Priority { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 9)]
        public DateTime UpdatedDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 10)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "erpcategoryid", EmitDefaultValue = false, Order = 11)]
        public Int32 ERPCategoryID { get; set; }

        [DataMember(Name = "isdownload", EmitDefaultValue = true, Order = 12)]
        public int IsDownload { get; set; }
    }


    [DataContract]
    public class CategoryUserMasterEntity : CategoryMasterEntity
    {
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "brandid", EmitDefaultValue = false, Order = 2)]
        public Int64 BrandID { get; set; }
    }

}


