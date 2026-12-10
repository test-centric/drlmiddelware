using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class CustomerDocumentEntity
    {
        [DataMember(Name = "customerdocumentid", EmitDefaultValue = false, Order = 0)]
        public Int64 CustomerDocumentID { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 1)]
        public Int64 CustomerID { get; set; }

        [DataMember(Name = "originalfilename", EmitDefaultValue = false, Order = 2)]
        public string OriginalFileName { get; set; }

        [DataMember(Name = "customerdocumentname", EmitDefaultValue = false, Order = 3)]
        public string CustomerDocumentName { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 4)]
        public Int32? ImportedFrom { get; set; }

        [DataMember(Name = "isexported", EmitDefaultValue = false, Order = 5)]
        public bool? IsExported { get; set; }

        [DataMember(Name = "responsecreatedatetime", EmitDefaultValue = false, Order = 6)]
        public DateTime? CreateDateTime { get; set; }

        [DataMember(Name = "responseupdatedatetime", EmitDefaultValue = false, Order = 7)]
        public DateTime? UpdateDateTime { get; set; }

        [DataMember(Name = "createdatetime", EmitDefaultValue = false, Order = 8)]
        public string ResponseCreateDateTime { get; set; }

        [DataMember(Name = "updatedatetime", EmitDefaultValue = false, Order = 9)]
        public string ResponseUpdateDateTime { get; set; }

        [DataMember(Name = "documenttype", EmitDefaultValue = false, Order = 10)]
        public string DocumentType { get; set; }

        [DataMember(Name = "CustomerDocumentIDConcate", EmitDefaultValue = false, Order = 11)]
        public string CustomerDocumentIDConcate { get; set; }

        [DataMember(Name = "devicedocumentid", EmitDefaultValue = false, Order = 12)]
        public string DeviceDocumentID { get; set; }

        [DataMember(Name = "isdelete", EmitDefaultValue = false, Order = 13)]
        public string IsDelete { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 14)]
        public string Description { get; set; }

        [DataMember(Name = "isdownload", EmitDefaultValue = true, Order = 15)]
        public int IsDownload { get; set; }

        [DataMember(Name = "ispublishedtochild", EmitDefaultValue = true, Order = 16)]
        public string IsPublishedToChild { get; set; }

    }

    [DataContract]
    public class CustomerUserDocumentEntity : CustomerDocumentEntity
    {
        [DataMember(Name = "filestream", EmitDefaultValue = false)]
        public string FileStream { get; set; }

        //[DataMember(Name = "description", EmitDefaultValue = false)]
        //public string Description { get; set; }

    }

}
