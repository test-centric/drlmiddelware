using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using DataLayer.ResponseModel.CrmCommon;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_ContactListResponse
    {
        [DataMember(Name = "records", EmitDefaultValue = false, Order = 0)]
        public List<CRM_ContactResponse> records { get; set; }
        [DataMember(Name = "next_offset", EmitDefaultValue = false, Order = 1)]
        public string next_offset { get; set; }
    }

    [DataContract]
    public class CRM_ContactResponse
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 1)]
        public string SugarContactId { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 2)]
        public string SugarCustomerId { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 3)]
        public string name { get; set; }
      
        [DataMember(Name = "email1", EmitDefaultValue = false, Order = 4)]
        public string email1 { get; set; }

        [DataMember(Name = "phone_work", EmitDefaultValue = false, Order = 5)]
        public string phone_work { get; set; }

        [DataMember(Name = "contact_role", EmitDefaultValue = false, Order = 6)]
        public string contact_role { get; set; }

        [DataMember(Name = "phone_fax", EmitDefaultValue = false, Order = 12)]
        public string phone_fax { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 7)]
        public bool deleted { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 8)]
        public string DateEntered { get; set; }

        [DataMember(Name = "created_by", EmitDefaultValue = false, Order = 9)]
        public string CreatedBy { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 10)]
        public string date_modified { get; set; }

        [DataMember(Name = "modified_user_id", EmitDefaultValue = false, Order = 11)]
        public string UpdatedBy { get; set; }
    }

    [DataContract]
    public class CRM_ContactRequest
    {   
        public long ContactID { get; set; }

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 2)]
        public string SugarContactId { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 3)]
        public string SugarCustomerId { get; set; }

        [DataMember(Name = "first_name", EmitDefaultValue = false, Order = 4)]
        public string name { get; set; }

        [DataMember(Name = "email1", EmitDefaultValue = false, Order = 5)]
        public string email1 { get; set; }

        [DataMember(Name = "phone_work", EmitDefaultValue = false, Order = 6)]
        public string phone_work { get; set; }

        [DataMember(Name = "contact_role", EmitDefaultValue = false, Order = 7)]
        public string contact_role { get; set; }
        
        [DataMember(Name = "phone_fax", EmitDefaultValue = false, Order = 14)]
        public string phone_fax { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 8)]
        public bool deleted { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 9)]
        public DateTime date_entered { get; set; }

        [DataMember(Name = "created_by", EmitDefaultValue = false, Order = 10)]
        public string CreatedBy { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 11)]
        public DateTime date_modified { get; set; }

        [DataMember(Name = "modified_user_id", EmitDefaultValue = false, Order = 12)]
        public string UpdatedBy { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 13)]
        public bool isexport { get; set; }
    }
}
