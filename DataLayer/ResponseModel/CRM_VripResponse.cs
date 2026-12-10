using DataLayer.ResponseModel.CrmCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_VripResponse : CrmCommonService
    {
        [DataMember(Name = "vripid", EmitDefaultValue = false, Order = 0)]
        public Int64 VripID { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 1)]
        public string CustomerSugarId { get; set; }

        [DataMember(Name = "vrip", EmitDefaultValue = false, Order = 3)]
        public string Vrip { get; set; }

        [DataMember(Name = "level", EmitDefaultValue = false, Order = 4)]
        public string Level { get; set; }

        [DataMember(Name = "pd", EmitDefaultValue = false, Order = 5)]
        public string Pd { get; set; }

        [DataMember(Name = "cs_lyr", EmitDefaultValue = false, Order = 6)]
        public string CSLYR { get; set; }

        [DataMember(Name = "target", EmitDefaultValue = false, Order = 7)]
        public string Target { get; set; }

        [DataMember(Name = "cs_ytd", EmitDefaultValue = false, Order = 8)]
        public string CSYTD { get; set; }

        [DataMember(Name = "cs_needed", EmitDefaultValue = false, Order = 9)]
        public string CSNeeded { get; set; }

        [DataMember(Name = "qualified", EmitDefaultValue = false, Order = 10)]
        public string Qualified { get; set; }

        [DataMember(Name = "rebate", EmitDefaultValue = false, Order = 11)]
        public string Rebate { get; set; }

        [DataMember(Name = "contact", EmitDefaultValue = false, Order = 12)]
        public string ContactName { get; set; }

        [DataMember(Name = "street_address", EmitDefaultValue = false, Order = 13)]
        public string StreetAddress { get; set; }

        [DataMember(Name = "city", EmitDefaultValue = false, Order = 14)]
        public string City { get; set; }

        [DataMember(Name = "state", EmitDefaultValue = false, Order = 15)]
        public string State { get; set; }

        [DataMember(Name = "zip", EmitDefaultValue = false, Order = 16)]
        public string Zip { get; set; }

        [DataMember(Name = "year", EmitDefaultValue = false, Order = 17)]
        public string Year { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 18)]
        public string Description { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 19)]
        public string UserSugarId { get; set; }

        [DataMember(Name = "createddatetime", EmitDefaultValue = false, Order = 20)]
        public string CreatedDateTime { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 21)]
        public DateTime? date_entered { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 22)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 25)]
        public string VripName { get; set; }

        [DataMember(Name = "travelers_address", EmitDefaultValue = false, Order = 26)]
        public string TravelerAddress { get; set; }

        [DataMember(Name = "travelers_email", EmitDefaultValue = false, Order = 27)]
        public string TravelerEmail { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 28)]
        public bool Deleted { get; set; }

        [DataMember(Name = "type", EmitDefaultValue = false, Order = 29)]
        public string type { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 30)]
        public bool isexport { get; set; }

        [DataMember(Name = "bonus_points", EmitDefaultValue = false, Order = 31)]
        public int? BonusPoints { get; set; }

        [DataMember(Name = "register_date", EmitDefaultValue = false, Order = 32)]
        public DateTime? RegisterDate { get; set; }
    }

    [DataContract]
    public class VripListResponse
    {
        [DataMember(Name = "records", EmitDefaultValue = false, Order = 1)]
        public List<CRM_VripListResponse> records { get; set; }
        [DataMember(Name = "next_offset", EmitDefaultValue = false, Order = 2)]
        public String next_offset { get; set; }
    }

    [DataContract]
    public class CRM_VripListResponse : CrmCommonService
    {
        [DataMember(Name = "vripid", EmitDefaultValue = false, Order = 0)]
        public Int64 VripID { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 1)]
        public string CustomerSugarId { get; set; }

        [DataMember(Name = "vrip", EmitDefaultValue = false, Order = 3)]
        public string Vrip { get; set; }

        [DataMember(Name = "level", EmitDefaultValue = false, Order = 4)]
        public string Level { get; set; }

        [DataMember(Name = "pd", EmitDefaultValue = false, Order = 5)]
        public string Pd { get; set; }

        [DataMember(Name = "cs_lyr", EmitDefaultValue = false, Order = 6)]
        public string CSLYR { get; set; }

        [DataMember(Name = "target", EmitDefaultValue = false, Order = 7)]
        public string Target { get; set; }

        [DataMember(Name = "cs_ytd", EmitDefaultValue = false, Order = 8)]
        public string CSYTD { get; set; }

        [DataMember(Name = "cs_needed", EmitDefaultValue = false, Order = 9)]
        public string CSNeeded { get; set; }

        [DataMember(Name = "qualified", EmitDefaultValue = false, Order = 10)]
        public string Qualified { get; set; }

        [DataMember(Name = "rebate", EmitDefaultValue = false, Order = 11)]
        public string Rebate { get; set; }

        [DataMember(Name = "contact", EmitDefaultValue = false, Order = 12)]
        public string ContactName { get; set; }

        [DataMember(Name = "street_address", EmitDefaultValue = false, Order = 13)]
        public string StreetAddress { get; set; }

        [DataMember(Name = "city", EmitDefaultValue = false, Order = 14)]
        public string City { get; set; }

        [DataMember(Name = "state", EmitDefaultValue = false, Order = 15)]
        public string State { get; set; }

        [DataMember(Name = "zip", EmitDefaultValue = false, Order = 16)]
        public string Zip { get; set; }

        [DataMember(Name = "year", EmitDefaultValue = false, Order = 17)]
        public string Year { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 18)]
        public string Description { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 19)]
        public string UserSugarId { get; set; }

        [DataMember(Name = "createddatetime", EmitDefaultValue = false, Order = 20)]
        public string CreatedDateTime { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 21)]
        public string date_entered { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 22)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 25)]
        public string VripName { get; set; }

        [DataMember(Name = "travelers_address", EmitDefaultValue = false, Order = 26)]
        public string TravelerAddress { get; set; }

        [DataMember(Name = "travelers_email", EmitDefaultValue = false, Order = 27)]
        public string TravelerEmail { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 29)]
        public bool isexport { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 30)]
        public bool Deleted { get; set; }

        [DataMember(Name = "is_deactive", EmitDefaultValue = false, Order = 31)]
        public bool IsDeactive { get; set; }

        [DataMember(Name = "bonus_points", EmitDefaultValue = false, Order = 32)]
        public int? BonusPoints { get; set; }

        [DataMember(Name = "register_date", EmitDefaultValue = false, Order = 33)]
        public string RegisterDate { get; set; }
    }
}
