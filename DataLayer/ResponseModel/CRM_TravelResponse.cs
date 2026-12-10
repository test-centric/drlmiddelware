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
    public class CRM_TravelResponse : CrmCommonService
    {
        [DataMember(Name = "travelid", EmitDefaultValue = false, Order = 0)]
        public Int64 TravelID { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string Name { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 2)]
        public string CustomerSugarId { get; set; }

        [DataMember(Name = "customer_name", EmitDefaultValue = false, Order = 3)]
        public string CustomerName { get; set; }

        [DataMember(Name = "r", EmitDefaultValue = false, Order = 4)]
        public string R { get; set; }

        [DataMember(Name = "market_area", EmitDefaultValue = false, Order = 5)]
        public string MarketArea { get; set; }

        [DataMember(Name = "net_points", EmitDefaultValue = false, Order = 6)]
        public string NetPoints { get; set; }

        [DataMember(Name = "awards", EmitDefaultValue = false, Order = 7)]
        public string Awards { get; set; }

        [DataMember(Name = "next", EmitDefaultValue = false, Order = 8)]
        public string Next { get; set; }

        [DataMember(Name = "needed_points", EmitDefaultValue = false, Order = 9)]
        public string NeededPoint { get; set; }

        [DataMember(Name = "tp", EmitDefaultValue = false, Order = 10)]
        public string Tp { get; set; }

        [DataMember(Name = "tp_level", EmitDefaultValue = false, Order = 11)]
        public string Tp_Travel { get; set; }

        [DataMember(Name = "earned_points", EmitDefaultValue = false, Order = 12)]
        public string EarnedPoints { get; set; }

        [DataMember(Name = "bonus_points", EmitDefaultValue = false, Order = 13)]
        public string BonusPoints { get; set; }

        [DataMember(Name = "travel_goal", EmitDefaultValue = false, Order = 14)]
        public string TravelGoal { get; set; }

        [DataMember(Name = "meeting", EmitDefaultValue = false, Order = 15)]
        public string Meeting { get; set; }

        [DataMember(Name = "city", EmitDefaultValue = false, Order = 16)]
        public string City { get; set; }

        [DataMember(Name = "state", EmitDefaultValue = false, Order = 17)]
        public string State { get; set; }

        [DataMember(Name = "travelers_name", EmitDefaultValue = false, Order = 18)]
        public string TravelerName { get; set; }

        [DataMember(Name = "travelers_title", EmitDefaultValue = false, Order = 19)]
        public string TravelerTitle { get; set; }

        [DataMember(Name = "year", EmitDefaultValue = false, Order = 20)]
        public string Year { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 21)]
        public string Description { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 22)]
        public string UserSugarId { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 23)]
        public DateTime? date_entered { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 24)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "customer_num", EmitDefaultValue = false, Order = 25)]
        public string CustomerNumber { get; set; }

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

        [DataMember(Name = "contact_address", EmitDefaultValue = false, Order = 31)]
        public string Contact_Address { get; set; }

        [DataMember(Name = "contact_email", EmitDefaultValue = false, Order = 32)]
        public string Contact_Email { get; set; }

        [DataMember(Name = "contact_phone", EmitDefaultValue = false, Order = 33)]
        public string Contact_Phone { get; set; }

        [DataMember(Name = "contact_fax", EmitDefaultValue = false, Order = 34)]
        public string Contact_Fax { get; set; }

        [DataMember(Name = "register_date", EmitDefaultValue = false, Order = 35)]
        public DateTime? RegisterDate { get; set; }
    }

    [DataContract]
    public class TravelListResponse
    {
        [DataMember(Name = "records", EmitDefaultValue = false, Order = 1)]
        public List<CRM_TravelListResponse> records { get; set; }
        [DataMember(Name = "next_offset", EmitDefaultValue = false, Order = 2)]
        public String next_offset { get; set; }
    }

    [DataContract]
    public class CRM_TravelListResponse : CrmCommonService
    {

        [DataMember(Name = "travelid", EmitDefaultValue = false, Order = 0)]
        public Int64 TravelID { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string Name { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 2)]
        public string CustomerSugarId { get; set; }

        [DataMember(Name = "customer_name", EmitDefaultValue = false, Order = 3)]
        public string CustomerName { get; set; }

        [DataMember(Name = "r", EmitDefaultValue = false, Order = 4)]
        public string R { get; set; }

        [DataMember(Name = "market_area", EmitDefaultValue = false, Order = 5)]
        public string MarketArea { get; set; }

        [DataMember(Name = "net_points", EmitDefaultValue = false, Order = 6)]
        public string NetPoints { get; set; }

        [DataMember(Name = "awards", EmitDefaultValue = false, Order = 7)]
        public string Awards { get; set; }

        [DataMember(Name = "next", EmitDefaultValue = false, Order = 8)]
        public string Next { get; set; }

        [DataMember(Name = "needed_points", EmitDefaultValue = false, Order = 9)]
        public string NeededPoint { get; set; }

        [DataMember(Name = "tp", EmitDefaultValue = false, Order = 10)]
        public string Tp { get; set; }

        [DataMember(Name = "tp_level", EmitDefaultValue = false, Order = 11)]
        public string Tp_Travel { get; set; }

        [DataMember(Name = "earned_points", EmitDefaultValue = false, Order = 12)]
        public string EarnedPoints { get; set; }

        [DataMember(Name = "bonus_points", EmitDefaultValue = false, Order = 13)]
        public string BonusPoints { get; set; }

        [DataMember(Name = "travel_goal", EmitDefaultValue = false, Order = 14)]
        public string TravelGoal { get; set; }

        [DataMember(Name = "meeting", EmitDefaultValue = false, Order = 15)]
        public string Meeting { get; set; }

        [DataMember(Name = "city", EmitDefaultValue = false, Order = 16)]
        public string City { get; set; }

        [DataMember(Name = "state", EmitDefaultValue = false, Order = 17)]
        public string State { get; set; }

        [DataMember(Name = "travelers_name", EmitDefaultValue = false, Order = 18)]
        public string TravelerName { get; set; }

        [DataMember(Name = "travelers_title", EmitDefaultValue = false, Order = 19)]
        public string TravelerTitle { get; set; }

        [DataMember(Name = "year", EmitDefaultValue = false, Order = 20)]
        public string Year { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 21)]
        public string Description { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 22)]
        public string UserSugarId { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 23)]
        public string date_entered { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 24)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "customer_num", EmitDefaultValue = false, Order = 25)]
        public string CustomerNumber { get; set; }

        [DataMember(Name = "travelers_address", EmitDefaultValue = false, Order = 26)]
        public string TravelerAddress { get; set; }

        [DataMember(Name = "travelers_email", EmitDefaultValue = false, Order = 27)]
        public string TravelerEmail { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 29)]
        public bool isexport { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 30)]
        public bool Deleted { get; set; }

        [DataMember(Name = "contact_address", EmitDefaultValue = false, Order = 31)]
        public string Contact_Address { get; set; }

        [DataMember(Name = "contact_email", EmitDefaultValue = false, Order = 32)]
        public string Contact_Email { get; set; }

        [DataMember(Name = "contact_phone", EmitDefaultValue = false, Order = 33)]
        public string Contact_Phone { get; set; }

        [DataMember(Name = "contact_fax", EmitDefaultValue = false, Order = 34)]
        public string Contact_Fax { get; set; }

        [DataMember(Name = "register_date", EmitDefaultValue = false, Order = 35)]
        public string RegisterDate { get; set; }
    }
}
