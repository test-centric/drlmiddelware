using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class OrderMasterEntity
    {
        [DataMember(Name = "orderid", EmitDefaultValue = false, Order = 0)]
        public Int64 OrderID { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 1)]
        public Int64 CustomerID { get; set; }

        [DataMember(Name = "customerdistributorid", EmitDefaultValue = false, Order = 2)]
        public Int64 CustomerDistributorID { get; set; }

        [DataMember(Name = "deviceorderid", EmitDefaultValue = false, Order = 3)]
        public string DeviceOrderID { get; set; }

        [DataMember(Name = "devicecustomerid", EmitDefaultValue = false, Order = 4)]
        public string DeviceCustomerID { get; set; }

        [DataMember(Name = "salestype", EmitDefaultValue = false, Order = 5)]
        public Int32 SalesType { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 6)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "isexported", EmitDefaultValue = false, Order = 7)]
        public int IsExported { get; set; }

        [DataMember(Name = "orderaddress", EmitDefaultValue = false, Order = 8)]
        public string OrderAddress { get; set; }

        [DataMember(Name = "ordercityid", EmitDefaultValue = false, Order = 9)]
        public string OrderCityID { get; set; }

        [DataMember(Name = "orderzipcode", EmitDefaultValue = false, Order = 10)]
        public string OrderZipCode { get; set; }

        [DataMember(Name = "retailerlicense", EmitDefaultValue = false, Order = 11)]
        public string RetailerLicense { get; set; }

        [DataMember(Name = "retailersalestaxcertificate", EmitDefaultValue = false, Order = 12)]
        public string RetailerSalesTaxCertificate { get; set; }

        [DataMember(Name = "republicsalesrepository", EmitDefaultValue = false, Order = 13)]
        public string RepublicSalesRepository { get; set; }

        [DataMember(Name = "customstatement", EmitDefaultValue = false, Order = 14)]
        public string CustomStatement { get; set; }

        [DataMember(Name = "customershippingcityid", EmitDefaultValue = false, Order = 15)]
        public string CustomerShippingCityID { get; set; }

        [DataMember(Name = "customershippingzipcode", EmitDefaultValue = false, Order = 16)]
        public string CustomerShippingZipCode { get; set; }

        [DataMember(Name = "prebookshipdatetime", EmitDefaultValue = false, Order = 17)]
        public DateTime? PrebookShipDateTime { get; set; }

        [DataMember(Name = "prebookshipdate", EmitDefaultValue = false, Order = 18)]
        public string PrebookShipDate { get; set; }

        [DataMember(Name = "customersignaturefileName", EmitDefaultValue = false, Order = 19)]
        public string CustomerSignatureFileName { get; set; }

        [DataMember(Name = "customercomment", EmitDefaultValue = false, Order = 20)]
        public string CustomerComment { get; set; }


        [DataMember(Name = "emailrecipients", EmitDefaultValue = false, Order = 21)]
        public string EmailRecipients { get; set; }

        [DataMember(Name = "isorderemailsent", EmitDefaultValue = false, Order = 22)]
        public bool IsOrderEmailSent { get; set; }

        [DataMember(Name = "isoderconfirmed", EmitDefaultValue = false, Order = 23)]
        public bool IsOrderConfirmed { get; set; }

        [DataMember(Name = "createddatetime", EmitDefaultValue = false, Order = 24)]
        public DateTime CreatedDate { get; set; }

        [DataMember(Name = "createdby", EmitDefaultValue = false, Order = 25)]
        public Int64 CreatedBy { get; set; }

        [DataMember(Name = "updateddatetime", EmitDefaultValue = false, Order = 26)]
        public DateTime UpdatedDate { get; set; }

        [DataMember(Name = "updatedby", EmitDefaultValue = false, Order = 27)]
        public Int64 UpdatedBy { get; set; }

        [DataMember(Name = "devicedistid", EmitDefaultValue = false, Order = 28)]
        public string DeviceDistributorID { get; set; }

        [DataMember(Name = "orderdetails", EmitDefaultValue = false, Order = 29)]
        public List<OrderDetailsEntity> OrderDetails { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 30)]
        public string CreateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 31)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "customername", EmitDefaultValue = false, Order = 32)]
        public string CustomerName { get; set; }

        [DataMember(Name = "sellername", EmitDefaultValue = false, Order = 33)]
        public string SellerName { get; set; }

        [DataMember(Name = "sellerreptobaccopermitno", EmitDefaultValue = false, Order = 34)]
        public string SellerRepTobaccoPermitNo { get; set; }

        [DataMember(Name = "zoneid", EmitDefaultValue = false, Order = 35)]
        public Int32 ZoneID { get; set; }

        [DataMember(Name = "regionid", EmitDefaultValue = false, Order = 36)]
        public Int32 RegionID { get; set; }

        [DataMember(Name = "territoryid", EmitDefaultValue = false, Order = 37)]
        public Int32 TerritoryID { get; set; }

        [DataMember(Name = "openorderstatus", EmitDefaultValue = false, Order = 38)]
        public bool? OpenOrderstatus { get; set; }

        [DataMember(Name = "invoicenumber", EmitDefaultValue = false, Order = 39)]
        public string InvoiceNumber { get; set; }

        [DataMember(Name = "ordernumber", EmitDefaultValue = false, Order = 40)]
        public string OrderNumber { get; set; }

        [DataMember(Name = "orderstateid", EmitDefaultValue = false, Order = 41)]
        public Int32? OrderStateID { get; set; }

        [DataMember(Name = "statetobaccolicense", EmitDefaultValue = false, Order = 42)]
        public string StateTobaccoLicense { get; set; }

        [DataMember(Name = "customershippingstateid", EmitDefaultValue = false, Order = 43)]
        public Int32? CustomerShippingStateID { get; set; }


        [DataMember(Name = "orderdatetime", EmitDefaultValue = false, Order = 44)]
        public DateTime OrderDateTime { get; set; }

        [DataMember(Name = "orderdate", EmitDefaultValue = false, Order = 45)]
        public string OrderDate { get; set; }


        [DataMember(Name = "grandtotal", EmitDefaultValue = false, Order = 46)]
        public string GrandTotal { get; set; }

        [DataMember(Name = "customerparentid", EmitDefaultValue = false, Order = 47)]
        public Int64 CustomerParentID { get; set; }

        [DataMember(Name = "purchaseordernumber", EmitDefaultValue = false, Order = 48)]
        public string PurchaseOrderNumber { get; set; }

        [DataMember(Name = "printname", EmitDefaultValue = false, Order = 49)]
        public string PrintName { get; set; }

        [DataMember(Name = "IsVoided", EmitDefaultValue = true, Order = 50)]
        public int IsVoided { get; set; }

        [DataMember(Name = "IsDownload", EmitDefaultValue = true, Order = 51)]
        public int IsDownload { get; set; }

        [DataMember(Name = "transactionid", EmitDefaultValue = true, Order = 52)]
        public string TransactionId { get; set; }

        [DataMember(Name = "transactionstatus", EmitDefaultValue = true, Order = 53)]
        public string TransactionStatus { get; set; }

        [DataMember(Name = "tenderID", EmitDefaultValue = true, Order = 54)]
        public string TenderID { get; set; }

        [DataMember(Name = "authresultcode", EmitDefaultValue = true, Order = 55)]
        public string AuthResultCode { get; set; }

        [DataMember(Name = "receiptnumber", EmitDefaultValue = true, Order = 56)]
        public string ReceiptNumber { get; set; }

        [DataMember(Name = "createdat", EmitDefaultValue = true, Order = 57)]
        public string CreatedAt { get; set; }

        [DataMember(Name = "cardbrand", EmitDefaultValue = true, Order = 58)]
        public string CardBrand { get; set; }

        [DataMember(Name = "cclastfourdigit", EmitDefaultValue = true, Order = 59)]
        public string CCLastFourDigit { get; set; }

        [DataMember(Name = "shippingcompany", EmitDefaultValue = true, Order = 60)]
        public string ShippingCompany { get; set; }

        [DataMember(Name = "trackingnumber", EmitDefaultValue = true, Order = 61)]
        public string TrackingNumber { get; set; }

        [DataMember(Name = "trackingurl", EmitDefaultValue = true, Order = 62)]
        public string TrackingURL { get; set; }
        [DataMember(Name = "retaildistributornumber", EmitDefaultValue = true, Order = 63)]
        public string RetailDistributorNumber { get; set; }
    }

    [DataContract]
    public class OrderUserMasterEntity : OrderMasterEntity
    {

        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 0)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "username", EmitDefaultValue = false, Order = 1)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 2)]
        public string PIN { get; set; }

        [DataMember(Name = "customeremailids", EmitDefaultValue = false, Order = 11)]
        public string CustomerEmailIds { get; set; }

        [DataMember(Name = "memocontent", EmitDefaultValue = false, Order = 11)]
        public string MemoContent { get; set; }

    }

    [DataContract]
    public class OrderHistoryEmailEntity
    {
        [DataMember(Name = "Id", Order = 2)]
        public Int64 Id { get; set; }

        [DataMember(Name = "DeviceOrderID", Order = 2)]
        public string DeviceOrderID { get; set; }

        [DataMember(Name = "EmailID", Order = 3)]
        public string EmailID { get; set; }

        [DataMember(Name = "MemoField", Order = 4)]
        public string MemoField { get; set; }

        [DataMember(Name = "IsEmailSent", Order = 5)]
        public bool IsEmailSent { get; set; }

        [DataMember(Name = "UpdatedDate", Order = 6)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "DeviceOrderEmailID", Order = 7)]
        public string DeviceOrderEmailID { get; set; }

        [DataMember(Name = "IsExported", Order = 8)]
        public int IsExported { get; set; }

        [DataMember(Name = "UserID", Order = 9)]
        public Int64? UserID { get; set; }

    }


    [DataContract]
    public class GetOrderHistoryEmailEntity
    {
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "orderhistoryemaildata", EmitDefaultValue = false, Order = 2)]
        public List<OrderHistoryEmailEntity> lstOrderHistoryEmail { get; set; }
    }

    [DataContract]
    public class GetOrderMasterEntity
    {

        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "orderdata", EmitDefaultValue = false, Order = 2)]
        public List<OrderMasterEntity> lstOrders { get; set; }
    }

    [DataContract]
    public class GetCustomerProductEntity
    {

        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "orderdata", EmitDefaultValue = false, Order = 2)]
        public List<CustomerProductEntity> lstOrders { get; set; }
    }


}
