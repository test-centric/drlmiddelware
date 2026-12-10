using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class FileStreamOperationResponse
    {

        //[DataMember(Name = "username", EmitDefaultValue = false)]
        //public string UserName { get; set; }

        //[DataMember(Name = "pin", EmitDefaultValue = false)]
        //public string PIN { get; set; }

        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "originalfilename", EmitDefaultValue = false, Order = 2)]
        public string OriginalFileName { get; set; }

        [DataMember(Name = "filename", EmitDefaultValue = false, Order = 3)]
        public string FileName { get; set; }

        [DataMember(Name = "filetype", EmitDefaultValue = false, Order = 4)]
        public int FileType { get; set; }

        [DataMember(Name = "filestream", EmitDefaultValue = false, Order = 5)]
        public string FileByteStream { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 6)]
        public Int64 CustomerID { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 7)]
        public Int64 ProductID { get; set; }

        [DataMember(Name = "documenttype", EmitDefaultValue = false, Order = 8)]
        public string DocumentType { get; set; }
        
        [DataMember(Name = "success", EmitDefaultValue = false, Order = 9)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 10)]
        public List<string> lstError { get; set; }

        [DataMember(Name = "username", EmitDefaultValue = false,  Order = 11)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false,  Order = 12)]
        public string PIN { get; set; }
        
        [DataMember(Name = "devicedocumentid", EmitDefaultValue = false, Order = 13)]
        public string DeviceCustomerDocumentID { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 14)]
        public string Description { get; set; }

        [DataMember(Name = "devicecustomerid", EmitDefaultValue = false, Order = 15)]
        public string DeviceCustomerID { get; set; }

        [DataMember(Name = "deviceorderid", EmitDefaultValue = false, Order = 16)]
        public string DeviceOrderID { get; set; }

        [DataMember(Name = "DeviceCallActivityID", EmitDefaultValue = false, Order = 17)]
        public string DeviceCallActivityID { get; set; }

        [DataMember(Name = "IsPublishedToChild", EmitDefaultValue = true, Order = 18)]
        public string IsPublishedToChild { get; set; }

        [DataMember(Name = "isdelete", EmitDefaultValue = true, Order = 19)]
        public string IsDelete { get; set; }
    }

    [DataContract]
    public class FileStreamOperationMultipartRequest
    {

        [DataMember(Name = "filename", EmitDefaultValue = false, Order = 3)]
        public string FileName { get; set; }

        [DataMember(Name = "filetype", EmitDefaultValue = false, Order = 4)]
        public int FileType { get; set; }
    }
}
