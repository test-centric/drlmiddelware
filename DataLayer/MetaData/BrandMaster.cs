using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class BrandMasterEntity
    {
        [DataMember(Name = "brandid", EmitDefaultValue = false, Order = 0)]
        public Int64 BrandID { get; set; }

        [DataMember(Name = "brandname", EmitDefaultValue = false, Order = 1)]
        public string BrandName { get; set; }

        [DataMember(Name = "categoryid", EmitDefaultValue = false, Order = 2)]
        public Int64 CategoryID { get; set; }

        //[DataMember(Name = "categoryname", EmitDefaultValue = false, Order = )]
        //public string CategoryName { get; set; }

        [DataMember(Name = "status", EmitDefaultValue = false, Order = 3)]
        public Int32 status { get; set; }

        [DataMember(Name = "imagefilename", EmitDefaultValue = false, Order = 4)]
        public string ImageFileName { get; set; }

        [DataMember(Name = "imagefilenamestream", EmitDefaultValue = false, Order = 5)]
        public string ImageFileNameStream { get; set; }

        [DataMember(Name = "promoid", EmitDefaultValue = false, Order = 6)]
        public Int32? PromoID { get; set; }

        [DataMember(Name = "langid", EmitDefaultValue = false, Order = 7)]
        public Int32? LangID { get; set; }

        [DataMember(Name = "priority", EmitDefaultValue = false, Order = 8)]
        public Int32? Priority { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 9)]
        public DateTime UpdatedDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 10)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "styleid", EmitDefaultValue = false, Order = 11)]
        public Int64 StyleID { get; set; }

        [DataMember(Name = "stylename", EmitDefaultValue = false, Order = 12)]
        public string StyleName { get; set; }

        [DataMember(Name = "isdownload", EmitDefaultValue = true, Order = 13)]
        public int IsDownload { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = true, Order = 14)]
        public string Description { get; set; }

        [DataMember(Name = "isdeleted", EmitDefaultValue = true, Order = 15)]
        public bool? IsDeleted { get; set; }

        [DataMember(Name = "ispoporder", EmitDefaultValue = true, Order = 16)]
        public bool? IsPopOrder { get; set; }

        [DataMember(Name = "sortorder", EmitDefaultValue = false, Order = 17)]
        public int? SortOrder { get; set; }
    }

    [DataContract]
    public class CustomBrandStyleMasterEntity
    {
        private static string strMainPath = Configuration.Configuration.Instance.ProductImageServicePath() + @"/Content/Product/";
        private static string strlocalPath = Configuration.Configuration.Instance.ServicePath() + @"\Content\Product\";

        [DataMember(Name = "brandstyleid", EmitDefaultValue = false, Order = 0)]
        public Int64 BrandIStyleID { get; set; }

        [DataMember(Name = "brandname", EmitDefaultValue = false, Order = 1)]
        public string BrandStyleName { get; set; }

        [DataMember(Name = "categoryid", EmitDefaultValue = false, Order = 2)]
        public Int64 ParentID { get; set; }

        [DataMember(Name = "isbrand", Order = 3)]
        public bool IsBrand { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 4)]
        public bool ImportedFrom { get; set; }

        [DataMember(Name = "status", EmitDefaultValue = false, Order = 5)]
        public Int32 Status { get; set; }

        [DataMember(Name = "imagefilename", EmitDefaultValue = false, Order = 6)]
        public string ImageFileName { get; set; }

        [DataMember(Name = "imagefilenamestream", EmitDefaultValue = false, Order = 7)]
        public string ImageFileNameStream { get; set; }

        [DataMember(Name = "promoid", EmitDefaultValue = false, Order = 8)]
        public Int32? PromoID { get; set; }

        [DataMember(Name = "langid", EmitDefaultValue = false, Order = 9)]
        public Int32? LangID { get; set; }

        [DataMember(Name = "prioriry", EmitDefaultValue = false, Order = 10)]
        public Int32? Priority { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 11)]
        public DateTime? UpdatedDate { get; set; }

        [DataMember(Name = "updatedatetime", EmitDefaultValue = false, Order = 12)]
        public string UpdateDateTime { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = true, Order = 12)]
        public string Description { get; set; }

        [DataMember(Name = "isdeleted", EmitDefaultValue = true, Order = 13)]
        public bool IsDeleted { get; set; }

        [DataMember(Name = "documenttype", EmitDefaultValue = true, Order = 14)]
        public int DocumentType { get; set; }

        [DataMember(Name = "isnew", EmitDefaultValue = true, Order = 15)]
        public bool IsNew { get; set; }

        [DataMember(Name = "updateddateforbrand", EmitDefaultValue = false, Order = 11)]
        public DateTime? UpdatedDateForBrand { get; set; }

        [DataMember(Name = "productadditionaldocumentid", EmitDefaultValue = true, Order = 16)]
        public int ProductAdditionalDocumentID { get; set; }

        [DataMember(Name = "brandid", EmitDefaultValue = false, Order = 17)]
        public Int64? BrandID { get; set; }

        [DataMember(Name = "productid", Order = 18)]
        public Int64? ProductID { get; set; }

        [DataMember(Name = "price", Order = 19)]
        public Decimal Price { get; set; }

        [DataMember(Name = "ispromotional", Order = 20)]
        public bool IsPromotional { get; set; }

        [DataMember(Name = "distributionrecordeddate", EmitDefaultValue = false, Order = 21)]
        public DateTime? DistributionRecordedDate { get; set; }

        [DataMember(Name = "createddatetime", EmitDefaultValue = false, Order = 22)]
        public DateTime? CreatedDate { get; set; }

        [DataMember(Name = "catid", EmitDefaultValue = false, Order = 23)]
        public Int64? CatID { get; set; }

        [DataMember(Name = "istobaccoproduct", EmitDefaultValue = false, Order = 24)]
        public bool? IsTobbacoProduct { get; set; }

        [DataMember(Name = "uom", EmitDefaultValue = false, Order = 25)]
        public string UOM { get; set; }

        [DataMember(Name = "styleid", EmitDefaultValue = false, Order = 26)]
        public Int64? StyleID { get; set; }

        [DataMember(Name = "itemtype", EmitDefaultValue = false, Order = 27)]
        public string ItemType { get; set; }

        [DataMember(Name = "createdby", EmitDefaultValue = false, Order = 28)]
        public int CreatedBy { get; set; }

        [DataMember(Name = "productdocumentslist", EmitDefaultValue = false, Order = 29)]
        public List<ProductDocumentEntity> productDocumentsList { get; set; }

        [DataMember(Name = "rackitemid", EmitDefaultValue = false, Order = 30)]
        public Int64 RackItemID { get; set; }

        [DataMember(Name = "activatestatus", EmitDefaultValue = false, Order = 31)]
        public bool? ActivateStatus { get; set; }

        private string _productImageFileName { get; set; }

        private string _value = "";
        [DataMember(Name = "productimagefilename", EmitDefaultValue = false, Order = 32)]
        public string ProductImageFileName
        {
            get
            {
                return this._productImageFileName;
            }
            set
            {
                _value = (value != null && !string.IsNullOrEmpty(value)) ? value.Trim() : "";
                _productImageFileName = _value != null && !string.IsNullOrEmpty(_value) ? _value.Substring(_value.Length - 2) == "EA" ? strMainPath + "EA-" + _value.Remove(_value.Length - 2) + ".jpg" : _value.Substring(_value.Length - 2) == "IP" ? strMainPath + "IP-" + _value.Remove(_value.Length - 2) + ".jpg" : _value.Substring(_value.Length - 2) != "FS" ? strMainPath + "FS-" + _value + ".jpg" : strMainPath + "FS" + "-" + _value.Remove(_value.Length - 2) + ".jpg" : string.Empty;
            }
        }

        private string _productImageName;
        private string _productImagevalue = "";
        [DataMember(Name = "productimagename", EmitDefaultValue = false, Order = 33)]
        public string ProductImageName
        {
            get
            {
                return this._productImageName;
            }
            set
            {
                _productImagevalue = (value != null && !string.IsNullOrEmpty(value)) ? value.Trim() : "";
                _productImageName = _productImagevalue != null && !string.IsNullOrEmpty(_productImagevalue) ? _productImagevalue.Substring(_productImagevalue.Length - 2) == "EA" ? strlocalPath + "EA-" + _productImagevalue.Remove(_productImagevalue.Length - 2) + ".jpg" : _productImagevalue.Substring(_productImagevalue.Length - 2) == "IP" ? strlocalPath + "IP-" + _productImagevalue.Remove(_productImagevalue.Length - 2) + ".jpg" : _productImagevalue.Substring(_productImagevalue.Length - 2) != "FS" ? strlocalPath + "FS-" + _productImagevalue + ".jpg" : strlocalPath + "FS" + "-" + _productImagevalue.Remove(_productImagevalue.Length - 2) + ".jpg" : string.Empty;
            }
        }

        [DataMember(Name = "sortorder", EmitDefaultValue = false, Order = 34)]
        public int? SortOrder { get; set; }
    }
}
