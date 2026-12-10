using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{

    [DataContract]
    public class SugarOrder
    {
        [DataMember(Name = "name", Order = 0)]
        public string Name { get; set; }

        [DataMember(Name = "purchase_order_num", Order = 1)]
        public string OrderNo { get; set; }


        [DataMember(Name = "republic_sales_rep", Order = 2)]
        public string republic_sales_rep { get; set; }

        public Int64 OrderID { get; set; }

        [DataMember(Name = "account_id", Order = 3)]
        public string CustomerID { get; set; }

        [DataMember(Name = "seller_name", Order = 4)]
        public string SellerName { get; set; }

        [DataMember(Name = "seller_rep_tobbacco_permit", Order = 6)]
        public string SellerRepTobaccoPermitNo { get; set; }

        [DataMember(Name = "customer_address_street", Order = 7)]
        public string CustomerAddrerssStreet { get; set; }

        [DataMember(Name = "customer_address_city", Order = 8)]
        public string CustomerAddressCity { get; set; }


        [DataMember(Name = "customer_address_state", Order = 9)]
        public string CustomerAddressState { get; set; }


        [DataMember(Name = "customer_address_postalcode", Order = 10)]
        public string CustomerAddressPostalCode { get; set; }

        [DataMember(Name = "customer_address_country", Order = 11)]
        public string CustomerAddressCountry { get; set; }

        [DataMember(Name = "sales_type", Order = 12)]
        public string SalesType{ get; set; }

        [DataMember(Name = "distributor", Order = 13)]
        public string Distributor { get; set; }

        [DataMember(Name = "state_tobbacco_license", Order = 15)]
        public string StateTobbacoLicense { get; set; }

        [DataMember(Name = "city", Order = 16)]
        public string City { get; set; }

        [DataMember(Name = "retailer_license", Order = 17)]
        public string RetailerLicense { get; set; }

        [DataMember(Name = "state", Order = 18)]
        public string State { get; set; }

        [DataMember(Name = "retailer_sales_tax_certificate", Order = 19)]
        public string RetailerSalesTaxCertificate { get; set; }

        [DataMember(Name = "zip", Order = 20)]
        public string Zip { get; set; }

        [DataMember(Name = "custom_statement", Order = 21)]
        public string CustomStatement { get; set; }

        [DataMember(Name = "email_to", Order = 23)]
        public string EmailTo { get; set; }

        [DataMember(Name = "invoice_num", Order = 24)]
        public string InvoiceNum { get; set; }

        [DataMember(Name = "rma_num", Order = 25)]
        public string RmaNum { get; set; }

        [DataMember(Name = "group_name", Order = 26)]
        public List<string> GroupName { get; set; }

        [DataMember(Name = "group_group_number", Order = 27)]
        public List<string> GroupGroupNumber { get; set; }

        [DataMember(Name = "group_deleted", Order = 28)]
        public List<string> GroupDeleted { get; set; }



        [DataMember(Name = "product_brand", Order = 29)]
        public List<string> ProductBrand { get; set; }

        [DataMember(Name = "product_style", Order = 30)]
        public List<string> ProductStyle { get; set; }

        [DataMember(Name = "product_item_number", Order = 31)]
        public List<string> ProductItemNumber { get; set; }

        [DataMember(Name = "product_item_description", Order = 32)]
        public List<string> ProductItemDescription { get; set; }

        [DataMember(Name = "product_product_qty", Order = 33)]
        public List<string> Quantity { get; set; }

        [DataMember(Name = "product_price", Order = 34)]
        public List<string> Price { get; set; }


        [DataMember(Name = "product_product_total_price", Order = 35)]
        public List<string> ProductTotalPtice { get; set; }

        [DataMember(Name = "product_group_number", Order = 36)]
        public List<string> ProductGroupNumber { get; set; }

        [DataMember(Name = "product_deleted", Order = 37)]
        public List<string> ProductDeleted { get; set; }

        [DataMember(Name = "group_total_amount", Order = 38)]
        public List<string> GroupTotalAmount { get; set; }

        [DataMember(Name = "discount", Order = 39)]
        public Decimal Discount { get; set; }

        [DataMember(Name = "um", Order = 40)]
        public string UOM { get; set; }

        [DataMember(Name = "total_amount", Order = 41)]
        public Decimal TotalAmount { get; set; }

        [DataMember(Name = "customer_signature", Order = 42)]
        public string CustomerSignature { get; set; }

        [DataMember(Name = "comment", Order = 43)]
        public string Comment { get; set; }


        [DataMember(Name = "product_category", Order = 44)]
        public List<string> ProductCategory { get; set; }

        [DataMember(Name = "assigned_user_id", Order = 45)]
        public string AssignedUerID { get; set; }



        [DataMember(Name = "id", Order = 46)]
        public string SugarCRMOrderID { get; set; }

        [DataMember(Name = "order_date", Order = 47)]
        public DateTime OrderDate { get; set; }

        [DataMember(Name = "prebook_ship_date", Order = 48)]
        public DateTime? PrebookShipdate { get; set; }

        [DataMember(Name = "openorderstatus", Order = 49)]
        public String openorderstatus
        {
            get
            {
                if (localopenorderstatus == null)
                {
                    return String.Empty;
                }
                return localopenorderstatus.ToString().Trim().ToLower();
            }
        }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 50)]
        public DateTime? date_entered { get; set; }


        [DataMember(Name = "purchaseordernumber", Order = 51)]
        public string purchaseordernumber { get; set; }

        public bool? localopenorderstatus { get; set; }

        //[DataMember(Name = "orderdetails", Order = 44)]
        //public List<List<OrderDetailsEntity>> OrderDetails { get; set; }   


    }

}
