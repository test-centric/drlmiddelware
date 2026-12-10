using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{

    [DataContract]
    public class CRM_CustomerResponse
    {
        [DataMember(Name = "records", EmitDefaultValue = false, Order = 0)]
        public List<Records> records { get; set; }
        [DataMember(Name = "next_offset", EmitDefaultValue = false, Order = 1)]
        public string next_offset { get; set; }


    }
    [DataContract]
    public class Records : CRM_CustomerResponse
    {

        [DataMember(Name = "CustomerID", EmitDefaultValue = false, Order = 0)]
        public long? CustomerID { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string CustomerName { get; set; }

        [DataMember(Name = "account_type", EmitDefaultValue = false, Order = 2)]
        public string AccountType { get; set; }

        [DataMember(Name = "parent_id1", EmitDefaultValue = false, Order = 3)]
        public string DistributorID { get; set; }

        [DataMember(Name = "account_responsibility", EmitDefaultValue = false, Order = 4)]
        public string AccountResponsibility { get; set; }

        [DataMember(Name = "account_classification", EmitDefaultValue = false, Order = 5)]
        public string AccountClassification { get; set; }

        [DataMember(Name = "phone_fax", EmitDefaultValue = false, Order = 6)]
        public string Fax { get; set; }

        [DataMember(Name = "phone_office", EmitDefaultValue = false, Order = 7)]
        public string Phone { get; set; }

        [DataMember(Name = "emailID", EmitDefaultValue = false, Order = 8)]
        public string EmailID { get; set; }

        [DataMember(Name = "team", EmitDefaultValue = false, Order = 9)]
        public Int32 Team { get; set; }


        [DataMember(Name = "TerritoryID", EmitDefaultValue = false, Order = 10)]
        public String TerritoryID { get; set; }

        [DataMember(Name = "broker", EmitDefaultValue = false, Order = 11)]
        public string Broker { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 12)]
        public string AssignUserId { get; set; }

        [DataMember(Name = "buyer", EmitDefaultValue = false, Order = 13)]
        public string Buyer { get; set; }

        [DataMember(Name = "storecount", EmitDefaultValue = false, Order = 18)]
        public Int32 StoreCount { get; set; }

        [DataMember(Name = "child_account_id", EmitDefaultValue = false, Order = 19)]
        public string child_account_id { get; set; }

        [DataMember(Name = "manager_name", EmitDefaultValue = false, Order = 20)]
        public string ManagerName { get; set; }

        [DataMember(Name = "DeviceCustomerID", EmitDefaultValue = false, Order = 22)]
        public string DeviceCustomerID { get; set; }

        [DataMember(Name = "isexported", EmitDefaultValue = false, Order = 23)]
        public bool? IsExported { get; set; }

        [DataMember(Name = "physical_address_street", EmitDefaultValue = false, Order = 24)]
        public string PhysicalAddress { get; set; }

        [DataMember(Name = "physical_address_city", EmitDefaultValue = false, Order = 25)]
        public string PhysicalAddressCity { get; set; }

        [DataMember(Name = "physical_address_state", EmitDefaultValue = false, Order = 26)]
        public string PhysicalAddressStateID { get; set; }

        [DataMember(Name = "physical_address_postalcode", EmitDefaultValue = false, Order = 27)]
        public string PhysicalAddressZipCode { get; set; }

        [DataMember(Name = "billing_address_street", EmitDefaultValue = false, Order = 28)]
        public string MailingAddress { get; set; }

        [DataMember(Name = "billing_address_city", EmitDefaultValue = false, Order = 29)]
        public string MailingAddressCity { get; set; }

        [DataMember(Name = "billing_address_state", EmitDefaultValue = false, Order = 30)]
        public string MailingAddressStateID { get; set; }

        [DataMember(Name = "billing_address_postalcode", EmitDefaultValue = false, Order = 31)]
        public string MailingAddressZipCode { get; set; }

        [DataMember(Name = "shipping_address_street", EmitDefaultValue = false, Order = 32)]
        public string ShippingAddress { get; set; }

        [DataMember(Name = "shipping_address_city", EmitDefaultValue = false, Order = 33)]
        public string ShippingAddressCity { get; set; }

        [DataMember(Name = "shipping_address_state", EmitDefaultValue = false, Order = 34)]
        public string ShippingAddressStateID { get; set; }

        [DataMember(Name = "shipping_address_postalcode", EmitDefaultValue = false, Order = 35)]
        public string ShippingAddressZipCode { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 36)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "cdate", EmitDefaultValue = false, Order = 37)]
        public DateTime? CreatedDate { get; set; }

        [DataMember(Name = "created_by", EmitDefaultValue = false, Order = 38)]
        public string CreatedBy { get; set; }

        [DataMember(Name = "udate", EmitDefaultValue = false, Order = 39)]
        public DateTime? UpdatedDate { get; set; }

        [DataMember(Name = "updatedby", EmitDefaultValue = false, Order = 40)]
        public string UpdatedBy { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 41)]
        public string CreateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 42)]
        public string Updatedate { get; set; }



        [DataMember(Name = "parent_id2", EmitDefaultValue = false, Order = 43)]
        public string DeviceDistributorCustomerID { get; set; }

        [DataMember(Name = "zoneid", EmitDefaultValue = false, Order = 44)]
        public Int32 ZoneID { get; set; }

        [DataMember(Name = "regionid", EmitDefaultValue = false, Order = 45)]
        public Int32 RegionID { get; set; }

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 46)]
        public string SugarCustomerId { get; set; }

        [DataMember(Name = "team_name", EmitDefaultValue = false, Order = 47)]
        public List<team> lstteam { get; set; }

        [DataMember(Name = "store_count", EmitDefaultValue = false, Order = 48)]
        public string store_count { get; set; }

        [DataMember(Name = "related_child_accounts", EmitDefaultValue = false, Order = 49)]
        public List<SupplyChain> lstSupplyChain { get; set; }

        //[DataMember(Name = "contacts", EmitDefaultValue = false, Order = 50)]
        //public List<contacts> lstcontacts { get; set; }

        [DataMember(Name = "documents", EmitDefaultValue = false, Order = 51)]
        public List<documents> lstdocuments { get; set; }

        [DataMember(Name = "account_type_new", EmitDefaultValue = false, Order = 52)]
        public string AccountTypeNew { get; set; }

        public Common.Library.CustomerType CustomerType
        {
            get
            {
                if (AccountTypeNew.Equals("Indirect", StringComparison.CurrentCultureIgnoreCase))
                {
                    return Common.Library.CustomerType.InDirectCustomer;
                }
                else
                {
                    return Common.Library.CustomerType.DistributorDirectCustomer;
                }
            }
        }

        [DataMember(Name = "team_count", EmitDefaultValue = false, Order = 9)]
        public string TeamCount { get; set; }

        [DataMember(Name = "parent_id", EmitDefaultValue = false, Order = 53)]
        public String parent_id { get; set; }


        [DataMember(Name = "email", EmitDefaultValue = false, Order = 54)]
        public List<emaillist> lstemail { get; set; }

        [DataMember(Name = "territory_id", EmitDefaultValue = false, Order = 55)]
        public string territory_id { get; set; }


        [DataMember(Name = "customer_number", EmitDefaultValue = false, Order = 55)]
        public string CustomerNumber { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 56)]
        public DateTime date_modified { get; set; }

        [DataMember(Name = "internal_sales_guy", EmitDefaultValue = false)]
        public String internal_sales_guy { get; set; }

        [DataMember(Name = "create_permanent", EmitDefaultValue = false)]
        public String create_permanent { get; set; }

        public bool? LocalCreatePermanent
        {

            get
             {
                 bool _CreatePer=false;
                 if(!String.IsNullOrEmpty(create_permanent))
                 {
                     switch (create_permanent.ToLower())
                     {
                         case "true":
                         case "1":
                             _CreatePer = true;
                             break;
                         default:
                             _CreatePer = false;
                             break;

                     }
                 }
                 return _CreatePer;
                 
             }
        }

        [DataMember(Name = "ranking", EmitDefaultValue = false)]
        public String ranking { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false)]
        public bool deleted { get; set; }
        
        [DataMember(Name = "date_entered", EmitDefaultValue = false)]
        public string DateEntered { get; set; }



        [DataMember(Name = "ytdcurrentyear", EmitDefaultValue = false)]
        public Decimal? ytdcurrentyear { get; set; }

        [DataMember(Name = "ytdlastyear", EmitDefaultValue = false)]
        public Decimal? ytdlastyear { get; set; }

        [DataMember(Name = "ytdcasescurrentyear", EmitDefaultValue = false)]
        public int? ytdcasescurrentyear { get; set; }

        [DataMember(Name = "ytdcaseslastyear", EmitDefaultValue = false)]
        public int? ytdcaseslastyear { get; set; }

        [DataMember(Name = "varianceytd", EmitDefaultValue = false)]
        public Decimal? varianceytd { get; set; }

        [DataMember(Name = "variancemtd", EmitDefaultValue = false)]
        public Decimal? variancemtd { get; set; }
        
        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string description { get; set; }

    }
    [DataContract]
    public class team
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }
    }
    [DataContract]
    public class store
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }
    }
    [DataContract]
    public class SupplyChain
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }
        [DataMember(Name = "CustomerID", EmitDefaultValue = false, Order = 1)]
        public string CustomerID { get; set; }
        [DataMember(Name = "parent_account_id", EmitDefaultValue = false, Order = 2)]
        public string CustomerParentID { get; set; }
    }

    [DataContract]
    public class contacts
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 6)]
        public string SugarContactId { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 0)]
        public string name { get; set; }

        [DataMember(Name = "city", EmitDefaultValue = false, Order = 1)]
        public string city { get; set; }

        [DataMember(Name = "state", EmitDefaultValue = false, Order = 2)]
        public string state { get; set; }

        [DataMember(Name = "email1", EmitDefaultValue = false, Order = 3)]
        public string email1 { get; set; }

        [DataMember(Name = "phone_work", EmitDefaultValue = false, Order = 4)]
        public string phone_work { get; set; }

        [DataMember(Name = "contact_role", EmitDefaultValue = false, Order = 5)]
        public string contact_role { get; set; }
    }

    [DataContract]
    public class emaillist
    {

        [DataMember(Name = "email_address", EmitDefaultValue = false, Order = 0)]
        public string EmailAddress { get; set; }
    }

    [DataContract]
    public class documents
    {
        [DataMember(Name = "document_name", EmitDefaultValue = false, Order = 0)]
        public string document_name { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string name { get; set; }

        [DataMember(Name = "Category", EmitDefaultValue = false, Order = 2)]
        public string Category { get; set; }

        [DataMember(Name = "Source", EmitDefaultValue = false, Order = 3)]
        public string Source { get; set; }

        [DataMember(Name = "status", EmitDefaultValue = false, Order = 4)]
        public string status { get; set; }

        [DataMember(Name = "publishDate", EmitDefaultValue = false, Order = 5)]
        public DateTime publishDate { get; set; }


    }

}
