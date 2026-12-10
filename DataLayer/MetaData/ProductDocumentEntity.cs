using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class ProductDocumentEntity
    {
        private static string strMainPath = Configuration.Configuration.Instance.ProductImageServicePath();
        private static string strlocalPath = Configuration.Configuration.Instance.ServicePath();

        [DataMember(Name = "productadditionaldocumentid", EmitDefaultValue = false, Order = 0)]
        public Int64 ProductAdditionalDocumentID { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 1)]
        public Int64 ProductID { get; set; }

        [DataMember(Name = "documentfilename", EmitDefaultValue = false, Order = 2)]
        public string DocumentFileName { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 3)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "documenttype", Order = 4)]
        public Int32? DocumentType { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 5)]
        public DateTime UpdateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 6)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "langid", Order = 7)]
        public Int32 LangID { get; set; }

        [DataMember(Name = "priority", Order = 8)]
        public Int32 Priority { get; set; }

        [DataMember(Name = "documentfilestream", EmitDefaultValue = false, Order = 9)]
        public string DocumentFileStream { get; set; }

        private string FileName;

        [DataMember(Name = "imagefilename", EmitDefaultValue = false, Order = 10)]
        public string ImageFileName
        {
            get
            {
                return this.FileName;
            }
            set
            {
                FileName = value != null && !string.IsNullOrEmpty(value) ? strMainPath + value.Substring(value.LastIndexOf("/Content")) : string.Empty;
            }
        }

        private string _imageName;
        [DataMember(Name = "imagename", EmitDefaultValue = false, Order = 11)]
        public string ImageName
        {
            get
            {
                return this._imageName;
            }
            set
            {
                _imageName = value != null && !string.IsNullOrEmpty(value) ? strlocalPath + value.Substring(value.LastIndexOf("/Content")) : string.Empty;
            }
        }

    }

    [DataContract]
    public class ProductDocumentConcateEntity
    {
        [DataMember(Name = "productadditionaldocumentid", EmitDefaultValue = false, Order = 0)]
        public string ProductAdditionalDocumentID { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 1)]
        public Int64 ProductID { get; set; }

        [DataMember(Name = "documentfilename", EmitDefaultValue = false, Order = 2)]
        public string DocumentFileName { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 3)]
        public string ImportedFrom { get; set; }

        [DataMember(Name = "documenttype", Order = 4)]
        public string DocumentType { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 5)]
        public DateTime UpdateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 6)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "langid", Order = 7)]
        public string LangID { get; set; }

        [DataMember(Name = "priority", Order = 8)]
        public string Priority { get; set; }

        [DataMember(Name = "status", Order = 9)]
        public string Status { get; set; }

        [DataMember(Name = "isdownload", EmitDefaultValue = true, Order = 10)]
        public int IsDownload { get; set; }
    }

    [DataContract]
    public class ProductDocumentFaceSheetEntity
    {
        [DataMember(Name = "productadditionaldocumentid", EmitDefaultValue = false, Order = 0)]
        public long ProductAdditionalDocumentID { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 1)]
        public long ProductID { get; set; }

        [DataMember(Name = "productname", EmitDefaultValue = false, Order = 2)]
        public string ProductName { get; set; }
    }
}


