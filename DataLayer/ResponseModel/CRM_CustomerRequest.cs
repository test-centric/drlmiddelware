using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    public class TeamRequest
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string name { get; set; }

    }
    public class email
    {
        [DataMember(Name = "email_address", EmitDefaultValue = false, Order = 0)]
        public string email_address { get; set; }
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string name { get; set; }

        [DataMember(Name = "primary_address", EmitDefaultValue = false, Order = 1)]
        public bool primary_address { get { return true; } }



    }

    [DataContract]
    public class SugarUTC
    {
        [DataMember(Name = "time", EmitDefaultValue = false, Order = 0)]
        public string time { get; set; }
    }
    [DataContract]
    public class CRM_CustomerRequest
    {

        [DataMember(Name = "my_favorite", EmitDefaultValue = false, Order = 0)]
        public string my_favorite { get; set; }

        [DataMember(Name = "following", EmitDefaultValue = false, Order = 1)]
        public string following { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 2)]
        public string name { get; set; }

        [DataMember(Name = "doc_owner", EmitDefaultValue = false, Order = 5)]
        public string doc_owner { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 6)]
        public string description { get; set; }

        [DataMember(Name = "team_count", EmitDefaultValue = false, Order = 7)]
        public string team_count { get; set; }

        [DataMember(Name = "team_name", EmitDefaultValue = false, Order = 8)]
        public List<TeamRequest> lstteam { get; set; }

        [DataMember(Name = "email1", EmitDefaultValue = false, Order = 9)]
        public string email1 { get; set; }

        [DataMember(Name = "email2", EmitDefaultValue = false, Order = 10)]
        public string email2 { get; set; }

        [DataMember(Name = "email_opt_out", EmitDefaultValue = false, Order = 11)]
        public string email_opt_out { get; set; }

        [DataMember(Name = "email_addresses_non_primary", EmitDefaultValue = false, Order = 12)]
        public string email_addresses_non_primary { get; set; }

        [DataMember(Name = "facebook", EmitDefaultValue = false, Order = 13)]
        public string facebook { get; set; }

        [DataMember(Name = "twitter", EmitDefaultValue = false, Order = 14)]
        public string twitter { get; set; }

        [DataMember(Name = "googleplus", EmitDefaultValue = false, Order = 15)]
        public string googleplus { get; set; }

        [DataMember(Name = "account_type", EmitDefaultValue = false, Order = 16)]
        public string account_type { get; set; }

        [DataMember(Name = "industry", EmitDefaultValue = false, Order = 17)]
        public string industry { get; set; }

        [DataMember(Name = "annual_revenue", EmitDefaultValue = false, Order = 18)]
        public string annual_revenue { get; set; }

        [DataMember(Name = "phone_fax", EmitDefaultValue = false, Order = 19)]
        public string phone_fax { get; set; }

        [DataMember(Name = "billing_address_street", EmitDefaultValue = false, Order = 20)]
        public string billing_address_street { get; set; }

        [DataMember(Name = "billing_address_street_2", EmitDefaultValue = false, Order = 21)]
        public string billing_address_street_2 { get; set; }

        [DataMember(Name = "billing_address_street_3", EmitDefaultValue = false, Order = 22)]
        public string billing_address_street_3 { get; set; }

        [DataMember(Name = "billing_address_city", EmitDefaultValue = false, Order = 23)]
        public string billing_address_city { get; set; }

        [DataMember(Name = "billing_address_state", EmitDefaultValue = false, Order = 24)]
        public string billing_address_state { get; set; }

        [DataMember(Name = "billing_address_postalcode", EmitDefaultValue = false, Order = 25)]
        public string billing_address_postalcode { get; set; }

        [DataMember(Name = "billing_address_country", EmitDefaultValue = false, Order = 26)]
        public string billing_address_country { get; set; }

        [DataMember(Name = "rating", EmitDefaultValue = false, Order = 27)]
        public string rating { get; set; }

        [DataMember(Name = "phone_alternate", EmitDefaultValue = false, Order = 28)]
        public string phone_alternate { get; set; }

        [DataMember(Name = "website", EmitDefaultValue = false, Order = 29)]
        public string website { get; set; }

        [DataMember(Name = "ownership", EmitDefaultValue = false, Order = 30)]
        public string ownership { get; set; }

        [DataMember(Name = "employees", EmitDefaultValue = false, Order = 31)]
        public string employees { get; set; }

        [DataMember(Name = "shipping_address_street", EmitDefaultValue = false, Order = 32)]
        public string shipping_address_street { get; set; }

        [DataMember(Name = "shipping_address_street_2", EmitDefaultValue = false, Order = 33)]
        public string shipping_address_street_2 { get; set; }

        [DataMember(Name = "shipping_address_street_3", EmitDefaultValue = false, Order = 34)]
        public string shipping_address_street_3 { get; set; }

        [DataMember(Name = "shipping_address_street_4", EmitDefaultValue = false, Order = 35)]
        public string shipping_address_street_4 { get; set; }

        [DataMember(Name = "shipping_address_city", EmitDefaultValue = false, Order = 36)]
        public string shipping_address_city { get; set; }

        [DataMember(Name = "shipping_address_state", EmitDefaultValue = false, Order = 37)]
        public string shipping_address_state { get; set; }

        [DataMember(Name = "shipping_address_postalcode", EmitDefaultValue = false, Order = 38)]
        public string shipping_address_postalcode { get; set; }

        [DataMember(Name = "shipping_address_country", EmitDefaultValue = false, Order = 39)]
        public string shipping_address_country { get; set; }

        [DataMember(Name = "parent_id", EmitDefaultValue = false, Order = 40)]
        public string parent_id { get; set; }

        [DataMember(Name = "sic_code", EmitDefaultValue = false, Order = 41)]
        public string sic_code { get; set; }

        [DataMember(Name = "duns_num", EmitDefaultValue = false, Order = 42)]
        public string duns_num { get; set; }



        [DataMember(Name = "campaign_id", EmitDefaultValue = false, Order = 43)]
        public string campaign_id { get; set; }

        [DataMember(Name = "customer_number", EmitDefaultValue = false, Order = 44)]
        public string customer_number { get; set; }

        [DataMember(Name = "trade_type", EmitDefaultValue = false, Order = 45)]
        public string trade_type { get; set; }

        [DataMember(Name = "buy_type", EmitDefaultValue = false, Order = 46)]
        public string buy_type { get; set; }

        [DataMember(Name = "account_type_new", EmitDefaultValue = false, Order = 47)]
        public string account_type_new
        {
            get
            {
                if (this.AccountType == 2)
                    return "Indirect";
                else if (this.AccountType == 1)
                    return "Direct";
                else
                    return String.Empty;
            }
        }

        [DataMember(Name = "account_classification", EmitDefaultValue = false, Order = 48)]
        public string account_classification { get; set; }

        [DataMember(Name = "physical_address_street", EmitDefaultValue = false, Order = 49)]
        public string physical_address_street { get; set; }

        [DataMember(Name = "physical_address_city", EmitDefaultValue = false, Order = 50)]
        public string physical_address_city { get; set; }

        [DataMember(Name = "physical_address_state", EmitDefaultValue = false, Order = 51)]
        public string physical_address_state { get; set; }

        [DataMember(Name = "physical_address_postalcode", EmitDefaultValue = false, Order = 52)]
        public string physical_address_postalcode { get; set; }

        [DataMember(Name = "physical_address_country", EmitDefaultValue = false, Order = 53)]
        public string physical_address_country { get; set; }

        [DataMember(Name = "parent_account_id", EmitDefaultValue = false, Order = 54)]
        public string parent_account_id { get; set; }

        [DataMember(Name = "child_account_id", EmitDefaultValue = false, Order = 55)]
        public string child_account_id { get; set; }

        [DataMember(Name = "store_count", EmitDefaultValue = false, Order = 56)]
        public string store_count { get; set; }


        [DataMember(Name = "account_responsibility", EmitDefaultValue = false, Order = 57)]
        public string account_responsibility { get; set; }

        [DataMember(Name = "broker", EmitDefaultValue = false, Order = 58)]
        public string broker { get; set; }

        [DataMember(Name = "buyer", EmitDefaultValue = false, Order = 59)]
        public string buyer { get; set; }

        [DataMember(Name = "manager_name", EmitDefaultValue = false, Order = 60)]
        public string manager_name { get; set; }

        [DataMember(Name = "phone_office", EmitDefaultValue = false, Order = 61)]
        public string phone_office { get; set; }


        [DataMember(Name = "emailID", EmitDefaultValue = false, Order = 61)]
        public string EmaiId { get; set; }

        [DataMember(Name = "MailingAddressCity", EmitDefaultValue = false, Order = 62)]
        public string MailingAddressCity { get; set; }


        [DataMember(Name = "MailingAddressStateID", EmitDefaultValue = false, Order = 63)]
        public String MailingAddressState { get; set; }

        [DataMember(Name = "ShippingAddressCity", EmitDefaultValue = false, Order = 64)]
        public string ShippingAddressCity { get; set; }

        [DataMember(Name = "ShippingAddressStateID", EmitDefaultValue = false, Order = 65)]
        public int? ShippingAddressStateID { get; set; }


        [DataMember(Name = "PhysicalAddressCity", EmitDefaultValue = false, Order = 66)]
        public string PhysicalAddressCity { get; set; }

        [DataMember(Name = "PhysicalAddressStateID", EmitDefaultValue = false, Order = 67)]
        public string PhysicalAddressState { get; set; }


        [DataMember(Name = "created_by", EmitDefaultValue = false, Order = 68)]
        public string CreatedBy { get; set; }

        [DataMember(Name = "modified_user_id", EmitDefaultValue = false, Order = 68)]
        public string UpdatedBy { get; set; }

        [DataMember(Name = "territory_id", EmitDefaultValue = false, Order = 69)]
        public string territory_id { get; set; }

        [DataMember(Name = "CustomerID", EmitDefaultValue = false, Order = 70)]
        public long? CustomerID { get; set; }

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 71)]
        public string SugarCustomerId { get; set; }

        [DataMember(Name = "email", EmitDefaultValue = false, Order = 72)]
        public List<email> email
        {
            get
            {
                return new List<email>() { new DataLayer.ResponseModel.email() { email_address = this.email1 } };
            }

        }




        [DataMember(Name = "AccountType", EmitDefaultValue = false, Order = 73)]
        public int? AccountType { get; set; }



        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 74)]
        public string assigned_user_id { get; set; }


        [DataMember(Name = "StoreCount", EmitDefaultValue = false, Order = 75)]
        public int? StoreCount { get; set; }

        [DataMember(Name = "AC", EmitDefaultValue = false, Order = 76)]
        public int? AC { get; set; }

        //[DataMember(Name = "sugarcontactid", EmitDefaultValue = false, Order = 95)]
        //public string SugarContactId { get; set; }

        //[DataMember(Name = "contact_name", EmitDefaultValue = false, Order = 77)]
        //public string ContactName { get; set; }

        //[DataMember(Name = "contact_role", EmitDefaultValue = false, Order = 78)]
        //public string ContactRole { get; set; }

        //[DataMember(Name = "contact_email", EmitDefaultValue = false, Order = 79)]
        //public string ContactEmail { get; set; }

        //[DataMember(Name = "contact_phone", EmitDefaultValue = false, Order = 80)]
        //public string ContactPhone { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 81)]
        public DateTime date_modified { get; set; }

        [DataMember(Name = "ranking", EmitDefaultValue = false, Order = 82)]
        public String ranking { get; set; }


        public bool LocalCreatePermanent { get; set; }

        [DataMember(Name = "create_permanent", EmitDefaultValue = false, Order = 83)]
        public string create_permanent
        {
            get
            {
                return LocalCreatePermanent.ToString().ToLower();

            }
        }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 84)]
        public bool deleted { get; set; }

        [DataMember(Name = "internal_sales_guy", EmitDefaultValue = false, Order = 85)]
        public String internal_sales_guy { get; set; }


        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 86)]
        public DateTime date_entered { get; set; }



        [DataMember(Name = "ytdcurrentyear", EmitDefaultValue = false, Order = 87)]
        public Decimal? ytdcurrentyear { get; set; }

        [DataMember(Name = "ytdlastyear", EmitDefaultValue = false, Order = 88)]
        public Decimal? ytdlastyear { get; set; }

        [DataMember(Name = "ytdcasescurrentyear", EmitDefaultValue = false, Order = 89)]
        public int? ytdcasescurrentyear { get; set; }

        [DataMember(Name = "ytdcaseslastyear", EmitDefaultValue = false, Order = 90)]
        public int? ytdcaseslastyear { get; set; }

        [DataMember(Name = "varianceytd", EmitDefaultValue = false, Order = 91)]
        public Decimal? varianceytd { get; set; }

        [DataMember(Name = "variancemtd", EmitDefaultValue = false, Order = 92)]
        public Decimal? variancemtd { get; set; }


        [DataMember(Name = "type", EmitDefaultValue = false, Order = 93)]
        public string type { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 94)]
        public bool isexport { get; set; }
    }



    //[DataContract]
    //public class store
    //{
    //    [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
    //    public string id { get; set; }
    //}
    [DataContract]
    public class SupplyChain1
    {
        [DataMember(Name = "SupplyChainID", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }
        [DataMember(Name = "CustomerID", EmitDefaultValue = false, Order = 1)]
        public string CustomerID { get; set; }
        [DataMember(Name = "CustomerParentID", EmitDefaultValue = false, Order = 2)]
        public string CustomerParentID { get; set; }


    }
    //[DataContract]
    //public class contacts1
    //{
    //    [DataMember(Name = "name", EmitDefaultValue = false, Order = 0)]
    //    public string name { get; set; }
    //    [DataMember(Name = "city", EmitDefaultValue = false, Order = 1)]
    //    public string city { get; set; }
    //    [DataMember(Name = "state", EmitDefaultValue = false, Order = 2)]
    //    public string state { get; set; }
    //    //[DataMember(Name = "email", EmitDefaultValue = false, Order = 3)]
    //    //public string email { get; set; }
    //    [DataMember(Name = "OfficePhone", EmitDefaultValue = false, Order = 3)]
    //    public string OfficePhone { get; set; }
    //    [DataMember(Name = "email", EmitDefaultValue = false, Order = 4)]
    //    public List<Email> lstdocuments { get; set; }
    //}
    //[DataContract]
    //public class Email
    //{
    //    [DataMember(Name = "email_address", EmitDefaultValue = false, Order = 0)]
    //    public string EmailAddress { get; set; }
    //}
    //[DataContract]
    //public class documents
    //{
    //    [DataMember(Name = "Name", EmitDefaultValue = false, Order = 0)]
    //    public string Name { get; set; }

    //    [DataMember(Name = "File", EmitDefaultValue = false, Order = 1)]
    //    public string File { get; set; }

    //    [DataMember(Name = "Category", EmitDefaultValue = false, Order = 2)]
    //    public string Category { get; set; }

    //    [DataMember(Name = "Source", EmitDefaultValue = false, Order = 3)]
    //    public string Source { get; set; }

    //    [DataMember(Name = "status", EmitDefaultValue = false, Order = 4)]
    //    public string status { get; set; }

    //    [DataMember(Name = "publishDate", EmitDefaultValue = false, Order = 5)]
    //    public DateTime publishDate { get; set; }


    //}
}

