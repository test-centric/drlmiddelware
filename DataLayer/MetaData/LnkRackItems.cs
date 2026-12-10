using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class LnkRackItems
    {
        private static string strMainPath = Configuration.Configuration.Instance.ProductImageServicePath() + @"/Content/Product/";
        private static string strlocalPath = Configuration.Configuration.Instance.ServicePath() + @"\Content\Product\";

        [DataMember(Name = "ID", EmitDefaultValue = false, Order = 1)]
        public Int64 ID { get; set; }
        [DataMember(Name = "BrandId", EmitDefaultValue = false, Order = 2)]
        public Int64 BrandIStyleID { get; set; }
        [DataMember(Name = "ProductID", EmitDefaultValue = false, Order = 3)]
        public Int64 ProductID { get; set; }
        [DataMember(Name = "IsDeleted", EmitDefaultValue = false, Order = 4)]
        public bool? IsDeleted { get; set; }
        [DataMember(Name = "CreatedDate", EmitDefaultValue = false, Order = 5)]
        public DateTime CreatedDate { get; set; }
        [DataMember(Name = "CreatedBy", EmitDefaultValue = false, Order = 6)]
        public Int64? CreatedBy { get; set; }
        [DataMember(Name = "UpdatedBy", EmitDefaultValue = false, Order = 7)]
        public Int64? UpdatedBy { get; set; }
        [DataMember(Name = "UpdatedDate", EmitDefaultValue = false, Order = 8)]
        public DateTime? UpdatedDate { get; set; }
        [DataMember(Name = "ProductName", EmitDefaultValue = false, Order = 9)]
        public string ProductName { get; set; }
        [DataMember(Name = "Description", EmitDefaultValue = false, Order = 10)]
        public string Description { get; set; }
        [DataMember(Name = "Status", EmitDefaultValue = false, Order = 11)]
        public bool? Status { get; set; }
        [DataMember(Name = "SortOrder", EmitDefaultValue = false, Order = 12)]
        public int? SortOrder { get; set; }
        [DataMember(Name = "productdocumentslist", EmitDefaultValue = false, Order = 13)]
        public List<ProductDocumentEntity> productDocumentsList { get; set; }

        private string _productImageFileName { get; set; }
        private string _value = "";
        [DataMember(Name = "productimagefilename", EmitDefaultValue = false, Order = 14)]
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
        [DataMember(Name = "productimagename", EmitDefaultValue = false, Order = 15)]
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
    }
}
