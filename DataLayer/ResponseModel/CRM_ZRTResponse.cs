using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Common.Extension;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_AddOrderResponse
    {

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 2)]
        public string SugarOrderID { get; set; }


        [DataMember(Name = "name", EmitDefaultValue = false, Order = 3)]
        public string OrderName { get; set; }


        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 4)]
        public string DateCreated { get; set; }


        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 5)]
        public string DateModified { get; set; }

        [DataMember(Name = "modified_user_id", EmitDefaultValue = false, Order = 6)]
        public string ModifiedUserID { get; set; }


        [DataMember(Name = "modified_by_name", EmitDefaultValue = false, Order = 7)]
        public string ModifiedByName { get; set; }


        [DataMember(Name = "created_by", EmitDefaultValue = false, Order = 8)]
        public string CreatedBy { get; set; }


        [DataMember(Name = "created_by_name", EmitDefaultValue = false, Order = 9)]
        public string CreatedByName { get; set; }


        [DataMember(Name = "doc_owner", EmitDefaultValue = false, Order = 10)]
        public string DocOwner { get; set; }


        [DataMember(Name = "user_favorites", EmitDefaultValue = false, Order = 11)]
        public string UserFavorites { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 12)]
        public string Description { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 13)]
        public bool Deleted { get; set; }

        [DataMember(Name = "invoice_num", EmitDefaultValue = false, Order = 14)]
        public string InvoiceNum { get; set; }


        [DataMember(Name = "rma_num", EmitDefaultValue = false, Order = 15)]
        public string RMANum { get; set; }


        [DataMember(Name = "um", EmitDefaultValue = false, Order = 16)]
        public string Um { get; set; }


        [DataMember(Name = "order_date", EmitDefaultValue = false, Order = 17)]
        public string OrderDate { get; set; }


        [DataMember(Name = "discount", EmitDefaultValue = false, Order = 18)]
        public string Discount { get; set; }


        [DataMember(Name = "purchase_order_num", EmitDefaultValue = false, Order = 18)]
        public string PurChaseOrderNum { get; set; }



        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 19)]
        public string SugarCustomerID { get; set; }


        [DataMember(Name = "account", EmitDefaultValue = false, Order = 20)]
        public string Account { get; set; }


        [DataMember(Name = "customer_name", EmitDefaultValue = false, Order = 21)]
        public string CustomerName { get; set; }

        [DataMember(Name = "customer_address_street", EmitDefaultValue = false, Order = 22)]
        public string CustomerAddressStreet { get; set; }

        [DataMember(Name = "customer_address_city", EmitDefaultValue = false, Order = 23)]
        public string CustomerAddressCity { get; set; }

        [DataMember(Name = "customer_address_state", EmitDefaultValue = false, Order = 24)]
        public string CustomerAddressState { get; set; }


        [DataMember(Name = "customer_address_postalcode", EmitDefaultValue = false, Order = 25)]
        public string CustomerAddressPostalCode { get; set; }


        [DataMember(Name = "customer_address_country", EmitDefaultValue = false, Order = 26)]
        public string CustomerAddressPostalCountry { get; set; }

        [DataMember(Name = "republic_sales_rep", EmitDefaultValue = false, Order = 27)]
        public string RepublicSalesRep { get; set; }



        [DataMember(Name = "seller_name", EmitDefaultValue = false, Order = 28)]
        public string SellerName { get; set; }


        [DataMember(Name = "seller_rep_tobbacco_permit", EmitDefaultValue = false, Order = 29)]
        public string SellerRepTobaccoPermit { get; set; }

        [DataMember(Name = "republic_tobbacco_permit", EmitDefaultValue = false, Order = 30)]
        public string RepublicTobaccoPermit { get; set; }

        [DataMember(Name = "state_tobbacco_license", EmitDefaultValue = false, Order = 31)]
        public string StateTobaccoLicense { get; set; }

        [DataMember(Name = "retailer_license", EmitDefaultValue = false, Order = 32)]
        public string RetailerLicense { get; set; }

        [DataMember(Name = "retailer_sales_tax_certificate", EmitDefaultValue = false, Order = 33)]
        public string RetailerSalesTaxCertificate { get; set; }


        [DataMember(Name = "custom_statement", EmitDefaultValue = false, Order = 34)]
        public string CustomStatement { get; set; }


        [DataMember(Name = "email_to", EmitDefaultValue = false, Order = 35)]
        public string EmailTo { get; set; }

        [DataMember(Name = "prebook_ship_date", EmitDefaultValue = false, Order = 36)]
        public string PrebeeokShipDate { get; set; }


        [DataMember(Name = "city", EmitDefaultValue = false, Order = 37)]
        public string City { get; set; }


        [DataMember(Name = "state", EmitDefaultValue = false, Order = 38)]
        public string State { get; set; }


        [DataMember(Name = "zip", EmitDefaultValue = false, Order = 39)]
        public string Zip { get; set; }

        [DataMember(Name = "line_items", EmitDefaultValue = false, Order = 40)]
        public string LineItems { get; set; }


        [DataMember(Name = "total_amount", EmitDefaultValue = false, Order = 41)]
        public string TotalAmount { get; set; }


        [DataMember(Name = "currency_id", EmitDefaultValue = false, Order = 42)]
        public string CurrencyId { get; set; }

        [DataMember(Name = "customer_signature", EmitDefaultValue = false, Order = 43)]
        public string CustomerSignature { get; set; }

        [DataMember(Name = "comment", EmitDefaultValue = false, Order = 44)]
        public string Commnet { get; set; }

        [DataMember(Name = "distributor", EmitDefaultValue = false, Order = 45)]
        public string Distributor { get; set; }

        [DataMember(Name = "non_cash_sale", EmitDefaultValue = false, Order = 46)]
        public string NonCashSale { get; set; }

        [DataMember(Name = "cash_sale", EmitDefaultValue = false, Order = 47)]
        public bool CashSale { get; set; }


        [DataMember(Name = "_acl", EmitDefaultValue = false, Order = 48)]
        public object _Acl { get; set; }

        [DataMember(Name = "_module", EmitDefaultValue = false, Order = 49)]
        public string _Module { get; set; }
    }

    [DataContract]
    public class KeyAccountManager
    {
        [DataMember(Name = "key_account_id", EmitDefaultValue = false, Order = 0)]
        public List<string> key_account_id { get; set; }
    }
    [DataContract]
    public class CRM_ZRTResponse
    {
        [DataMember(Name = "users", EmitDefaultValue = false, Order = 0)]
        public List<Users> users { get; set; }
        [DataMember(Name = "territories", EmitDefaultValue = false, Order = 1)]
        public List<Territories> territories { get; set; }
        [DataMember(Name = "regions", EmitDefaultValue = false, Order = 2)]
        public List<Regions> regions { get; set; }
        [DataMember(Name = "zones", EmitDefaultValue = false, Order = 3)]
        public List<Zones> zones { get; set; }
    }
    [DataContract]
    public class CRM_ZRTRequest
    {
        [DataMember(Name = "UpdateDate", EmitDefaultValue = false, Order = 0)]
        public DateTime UpdateDate { get; set; }
        [DataMember(Name = "oauth_token", EmitDefaultValue = false, Order = 1)]
        public string oauth_token { get; set; }
    }
    [DataContract]
    public class Users : CRM_ZRTResponse
    {
        [DataMember(Name = "user_id", EmitDefaultValue = false, Order = 0)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "first_name", Order = 1)]
        public string FirstName { get; set; }

        [DataMember(Name = "last_name", Order = 2)]
        public string LastName { get; set; }

        [DataMember(Name = "email1", Order = 3)]
        public string EmailID { get; set; }

        [DataMember(Name = "contactno", Order = 4)]
        public string ContactNo { get; set; }

        [DataMember(Name = "location", Order = 5)]
        public string Location { get; set; }

        [DataMember(Name = "user_name", Order = 6)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", Order = 7)]
        public string PIN { get; set; }

        [DataMember(Name = "roleid", Order = 8)]
        public Int32 RoleID { get; set; }

        [DataMember(Name = "user_role", EmitDefaultValue = false, Order = 9)]
        public string RoleName { get; set; }

        [DataMember(Name = "user_territories", Order = 10)]
        public string TerritoryID { get; set; }

        [DataMember(Name = "territoryname", EmitDefaultValue = false, Order = 11)]
        public string TerritoryName { get; set; }

        [DataMember(Name = "sellerrepresentativetobaccopermitno", Order = 12)]
        public string SellerRepresentativeTobaccoPermitNo { get; set; }

        [DataMember(Name = "reports_to_id", Order = 13)]
        public string ManagerID { get; set; }

        [DataMember(Name = "importedfrom", Order = 14)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "createddate", EmitDefaultValue = false, Order = 15)]
        public DateTime CreatedDate { get; set; }

        [DataMember(Name = "createdby", EmitDefaultValue = false, Order = 16)]
        public Int64 CreatedBy { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 17)]
        public DateTime UpdatedDate { get; set; }

        [DataMember(Name = "updatedby", EmitDefaultValue = false, Order = 18)]
        public Int64 UpdatedBy { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 19)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 20)]
        public string CreateDate { get; set; }

        [DataMember(Name = "zoneid", EmitDefaultValue = false, Order = 21)]
        public Int32 ZoneID { get; set; }

        [DataMember(Name = "regionid", EmitDefaultValue = false, Order = 22)]
        public Int32 RegionID { get; set; }

        [DataMember(Name = "newpin", EmitDefaultValue = false, Order = 23)]
        public string NewPin { get; set; }

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 24)]
        public string sugar_UserId { get; set; }

        [DataMember(Name = "default_team", EmitDefaultValue = false, Order = 23)]
        public string DefTerritoryId { get; set; }

        

        public String SugarCustoemrList
        {
            get
            {
                if (CustomerIds != null && CustomerIds.Count() > 0)
                {
                    return CustomerIds.ToComma(x => x);
                }
                return null;
            }
        }
        [DataMember(Name = "key_account_id", EmitDefaultValue = false, Order = 24)]
        public List<string> CustomerIds{get;set;}
        //public List<string> CustomerIds
        //{
        //    get
        //    {
        //        return new List<string>(){  "676bc047-693d-9b27-a7fc-55096334ffb8",
        //                                    "4e86df6b-bfc1-1427-1e68-5509635e222e",
        //                                    "2f1a29d0-288c-342b-9125-550963a96670",
        //                                    "f1c12556-72ec-e39d-aacd-55096304f4e7", 
        //                                    "d0f1e5bb-87dd-1089-965f-5509633bf333",
        //                                    "b6c120f8-7312-765f-7d58-5509636b7037",
        //                                    "bf7f9954-9251-17a3-330c-5509d8d31f60"};
        //    }
        //}

        [DataMember(Name = "is_admin", EmitDefaultValue = false, Order = 25)]
        public string is_admin { get; set; }


        [DataMember(Name = "status", EmitDefaultValue = false, Order = 26)]
        public string status { get; set; }


    }
    [DataContract]
    public class Territories : CRM_ZRTResponse
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }
        [DataMember(Name = "region_id", EmitDefaultValue = false, Order = 1)]
        public string region_id { get; set; }
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 2)]
        public string name { get; set; }


    }
    [DataContract]
    public class Regions : CRM_ZRTResponse
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }
        [DataMember(Name = "zone_id", EmitDefaultValue = false, Order = 1)]
        public string zone_id { get; set; }
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 2)]
        public string name { get; set; }


    }
    [DataContract]
    public class Zones : CRM_ZRTResponse
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string name { get; set; }


    }
    public class ZoneMasterEntityNew
    {
        [DataMember(Name = "ZoneId", EmitDefaultValue = false, Order = 0)]
        public int ZoneId { get; set; }
        [DataMember(Name = "ZoneName", EmitDefaultValue = false, Order = 1)]
        public string ZoneName { get; set; }
        [DataMember(Name = "UpdateDate", EmitDefaultValue = false, Order = 2)]
        public DateTime UpdateDate { get; set; }
        [DataMember(Name = "Sugar_Id", EmitDefaultValue = false, Order = 3)]
        public Int64 Sugar_Id { get; set; }
        [DataMember(Name = "ImportedFrom", EmitDefaultValue = false, Order = 4)]
        public int ImportedFrom { get; set; }
    }
}







