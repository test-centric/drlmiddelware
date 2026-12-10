using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class ProductMasterEntity
    {
        private static string strMainPath = Configuration.Configuration.Instance.ProductImageServicePath() + @"/Content/Product/";
        private static string strlocalPath = Configuration.Configuration.Instance.ServicePath() + @"\Content\Product\";

        [DataMember(Name = "productid", Order = 0)]
        public Int64? ProductID { get; set; }

        [DataMember(Name = "productname", Order = 1)]
        public string ProductName { get; set; }

        [DataMember(Name = "description", Order = 2)]
        public string Description { get; set; }

        [DataMember(Name = "styleid", EmitDefaultValue = false, Order = 3)]
        public Int64? StyleID { get; set; }

        [DataMember(Name = "promoid", EmitDefaultValue = false, Order = 8)]
        public Int32? PromoID { get; set; }

        [DataMember(Name = "stylename", EmitDefaultValue = false, Order = 4)]
        public string StyleName { get; set; }

        [DataMember(Name = "price", Order = 5)]
        public Decimal Price { get; set; }

        [DataMember(Name = "ispromotional", Order = 6)]
        public bool IsPromotional { get; set; }

        [DataMember(Name = "importedfrom", Order = 7)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "distributionrecordeddate", EmitDefaultValue = false, Order = 8)]
        public DateTime? DistributionRecordedDate { get; set; }

        [DataMember(Name = "prioriry", EmitDefaultValue = false, Order = 10)]
        public Int32? Priority { get; set; }

        [DataMember(Name = "createddatetime", EmitDefaultValue = false, Order = 9)]
        public DateTime? CreatedDate { get; set; }


        [DataMember(Name = "updateddatetime", EmitDefaultValue = false, Order = 10)]
        public DateTime? UpdatedDate { get; set; }


        [DataMember(Name = "status", EmitDefaultValue = true, Order = 11)]
        public Int32 status { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 12)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 13)]
        public string CreatedDateTime { get; set; }

        [DataMember(Name = "distributiondatetime", EmitDefaultValue = false, Order = 14)]
        public string DistributionDateTime { get; set; }

        [DataMember(Name = "langid", Order = 15)]
        public int LangID { get; set; }

        [DataMember(Name = "distribution", EmitDefaultValue = false, Order = 16)]
        public Int64? Distribution { get; set; }

        [DataMember(Name = "productdocument", EmitDefaultValue = false, Order = 17)]
        public List<ProductDocumentEntity> lstProDocument { get; set; }

        [DataMember(Name = "documentfilepathconcate", EmitDefaultValue = false, Order = 18)]
        public string ConcateDocumentFilePath { get; set; }

        [DataMember(Name = "documenttypeconcate", EmitDefaultValue = false, Order = 19)]
        public string ConcateDocumentType { get; set; }

        [DataMember(Name = "documentupdatedateconcate", EmitDefaultValue = false, Order = 20)]
        public string ConcateDocumentUpdateDate { get; set; }

        [DataMember(Name = "brandid", EmitDefaultValue = false, Order = 21)]
        public Int64? BrandID { get; set; }

        [DataMember(Name = "catid", EmitDefaultValue = false, Order = 22)]
        public Int64? CatID { get; set; }

        [DataMember(Name = "istobaccoproduct", EmitDefaultValue = false, Order = 23)]
        public bool? IsTobbacoProduct { get; set; }

        [DataMember(Name = "uom", EmitDefaultValue = false, Order = 24)]
        public string UOM { get; set; }

        [DataMember(Name = "IsDeleted", EmitDefaultValue = false, Order = 25)]
        public int IsDeleted { get; set; }

        [DataMember(Name = "SRCHoneySellable", EmitDefaultValue = false, Order = 32)]
        public bool? SRCHoneySellable { get; set; }

        [DataMember(Name = "SRCHoneyReturnable", EmitDefaultValue = false, Order = 33)]
        public bool? SRCHoneyReturnable { get; set; }


        [DataMember(Name = "itemtype", EmitDefaultValue = false, Order = 26)]
        public string ItemType { get; set; }


        [DataMember(Name = "documenttype", EmitDefaultValue = true, Order = 14)]
        public int DocumentType { get; set; }

        [DataMember(Name = "isnew", EmitDefaultValue = true, Order = 15)]
        public bool IsNew { get; set; }

        [DataMember(Name = "productadditionaldocumentid", EmitDefaultValue = true, Order = 16)]
        public int ProductAdditionalDocumentID { get; set; }

        [DataMember(Name = "imagefilename", EmitDefaultValue = false, Order = 6)]
        public string ImageFileName { get; set; }

        [DataMember(Name = "imageids", EmitDefaultValue = false, Order = 27)]
        public string ImageIds { get; set; }

        [DataMember(Name = "productdocumentslist", EmitDefaultValue = false, Order = 28)]
        public List<ProductDocumentEntity> productDocumentsList { get; set; }


        private string _productImageFileName { get; set; }

        private string _value = "";
        [DataMember(Name = "productimagefilename", EmitDefaultValue = false, Order = 29)]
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
        [DataMember(Name = "productimagename", EmitDefaultValue = false, Order = 30)]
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

        [DataMember(Name = "productimageexists", EmitDefaultValue = false, Order = 31)]
        public bool ProductImageExists { get; set; }

        [DataMember(Name = "SRCCanIOrder", EmitDefaultValue = false, Order = 34)]
        public bool? SRCCanIOrder { get; set; }
        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 35)]
        public Int64? CustomerID { get; set; }

    }

    [DataContract]
    public class ProductUserMasterEntity : ProductMasterEntity
    {

        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 0)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "username", EmitDefaultValue = false, Order = 1)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 2)]
        public string PIN { get; set; }

        //[DataMember(Name = "productfactsheetimagefilestream", EmitDefaultValue = false, Order = 3)]
        //public string ProductFactSheetImageStream { get; set; }

        //[DataMember(Name = "impimagenamestream", EmitDefaultValue = false, Order = 4)]
        //public string ImpImageNameStream { get; set; }

        //[DataMember(Name = "retailimagestream", EmitDefaultValue = false, Order = 5)]
        //public string RetailImageStream { get; set; }

        [DataMember(Name = "pagesize", EmitDefaultValue = false, Order = 6)]
        public Int32? PageSize { get; set; }

        [DataMember(Name = "pageno", EmitDefaultValue = false, Order = 7)]
        public Int32? PageNo { get; set; }

        [DataMember(Name = "orderby", EmitDefaultValue = false, Order = 8)]
        public string OrderBy { get; set; }

        [DataMember(Name = "searchtext", EmitDefaultValue = false, Order = 9)]
        public string SearchText { get; set; }

        [DataMember(Name = "ispromotionalsearch", EmitDefaultValue = false, Order = 10)]
        public bool? IsPromotionalSearch { get; set; }

        [DataMember(Name = "customeremailids", EmitDefaultValue = false, Order = 11)]
        public string CustomerEmailIds { get; set; }

    }

    [DataContract]
    public class ProductUserDocumentEntity : ProductDocumentEntity
    {
        [DataMember(Name = "documentstream", EmitDefaultValue = false, Order = 0)]
        public string DocumentStream { get; set; }
    }
}
