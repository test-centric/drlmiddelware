using System.Collections.Generic;
using System.Runtime.Serialization;
using DataLayer.MetaData;
using  System;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class OrderResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order=0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "orderdata", EmitDefaultValue = false, Order = 2)]
        public List<OrderMasterEntity> OrderMaster { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 3)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 4)]
        public List<string> lstError { get; set; }

    }

    [DataContract]
    public class CustomerProductResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 2)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 3)]
        public List<string> lstError { get; set; }
        
        [DataMember(Name = "customerproduct", EmitDefaultValue = false, Order = 4)]
        public List<CustomerProductUpdateEntity> lstCustomerProduct { get; set; }
        
    }

    [DataContract]
    public class CustomerProductUpdateEntity
    {
        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 0)]
        public Int64 CustomerID { get; set; }
        
        [DataMember(Name = "devicecustomerid", EmitDefaultValue = false, Order = 1)]
        public string DeviceCustomerID { get; set; }
        
        [DataMember(Name = "devicecustomerproductid", EmitDefaultValue = false, Order = 2)]
        public string DeviceCustomerProductID { get; set; }
        
        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 3)]
        public Int64 ProductID { get; set; }

        [DataMember(Name = "lastdistributionrecorddate", EmitDefaultValue = false, Order = 4)]
        public string LastDistributionRecordDate { get; set; }

        [DataMember(Name = "isdeleted", EmitDefaultValue = false, Order = 5)]
        public bool IsDeleted { get; set; }

    }


    [DataContract]
    public class CustomerProductRequest
    {
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "customerproduct", EmitDefaultValue = false, Order = 2)]
        public List<CustomerProductUpdateEntity> lstCustomerProduct { get; set; }

    }

    [DataContract]
    public class OrderHistoryEmailResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "orderdata", EmitDefaultValue = false, Order = 2)]
        public List<OrderHistoryEmailEntity> OrderHistoryEmail { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 3)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 4)]
        public List<string> lstError { get; set; }

    }
    
}






