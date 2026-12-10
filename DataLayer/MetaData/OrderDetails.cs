using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class OrderDetailsEntity
    {
        [DataMember(Name = "orderdetailid", EmitDefaultValue = false, Order = 0)]
        public Int64 OrderDetailID { get; set; }

        [DataMember(Name = "orderid", EmitDefaultValue = false, Order = 1)]
        public Int64 OrderId { get; set; }

        [DataMember(Name = "categoryid", EmitDefaultValue = false, Order = 2)]
        public Int64 CategoryID { get; set; }

        [DataMember(Name = "brandstyleid", EmitDefaultValue = false, Order = 3)]
        public Int64 BrandIStyleID { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 4)]
        public Int64 ProductID { get; set; }

        [DataMember(Name = "quantity", EmitDefaultValue = false, Order = 5)]
        public Int32 Quantity { get; set; }

        [DataMember(Name = "price", EmitDefaultValue = false, Order = 6)]
        public Decimal Price { get; set; }

        [DataMember(Name = "createddatetime", EmitDefaultValue = false, Order = 7)]
        public DateTime CreatedDate { get; set; }

        [DataMember(Name = "updateddatetime", EmitDefaultValue = false, Order = 8)]
        public DateTime UpdatedDate { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 9)]
        public string CreateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 10)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "deviceorderid", EmitDefaultValue = false, Order = 11)]
        public string DeviceOrderId { get; set; }

        [DataMember(Name = "units", EmitDefaultValue = false, Order = 12)]
        public string Units { get; set; }

        [DataMember(Name = "styleid", EmitDefaultValue = false, Order = 13)]
        public Int64 StyleID { get; set; }

        [DataMember(Name = "creditrequest", EmitDefaultValue = false, Order = 14)]
        public string CreditRequest { get; set; }
    }

    [DataContract]
    public class OrderDetailsEntityForSugar : OrderDetailsEntity
    {
        [DataMember(Name = "productname", EmitDefaultValue = false, Order = 0)]
        public string ProductName { get; set; }

        [DataMember(Name = "productdescription", EmitDefaultValue = false, Order = 1)]
        public string ProductDescription { get; set; }

        [DataMember(Name = "brandname", EmitDefaultValue = false, Order = 2)]
        public string BrandName { get; set; }

        [DataMember(Name = "stylename", EmitDefaultValue = false, Order = 3)]
        public string StyleName { get; set; }

        [DataMember(Name = "brandstatus", EmitDefaultValue = false, Order = 4)]
        public int BrandStatus { get; set; }

        [DataMember(Name = "productstatus", EmitDefaultValue = false, Order = 5)]
        public int ProductStatus { get; set; }

        [DataMember(Name = "categoryname", EmitDefaultValue = false, Order = 6)]
        public string CategoryName { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 7)]
        public string UserName { get; set; }

        [DataMember(Name = "umin", EmitDefaultValue = false, Order = 8)]
        public string UOM { get; set; }
    }
}
