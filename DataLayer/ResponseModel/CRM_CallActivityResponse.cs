using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Common.Extension;
namespace DataLayer.ResponseModel
{
    [DataContract]
    public class ActivityResponse
    {
        [DataMember(Name = "records", EmitDefaultValue = false, Order = 0)]
        public List<CRM_CallActivityResponse> records { get; set; }
        [DataMember(Name = "next_offset", EmitDefaultValue = false, Order = 1)]
        public String next_offset { get; set; }

    }

    [DataContract]
    public class CRM_CallActivityResponse
    {
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 0)]
        public string name { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 1)]
        public string account_id { get; set; }

        [DataMember(Name = "activity_date", EmitDefaultValue = false, Order = 2)]
        public string activity_date { get; set; }

        [DataMember(Name = "activity_type", EmitDefaultValue = false, Order = 3)]
        public string activity_type { get; set; }

        [DataMember(Name = "amount_purchased", EmitDefaultValue = false, Order = 5)]
        public string amount_purchased { get; set; }

        [DataMember(Name = "objective", EmitDefaultValue = false, Order = 6)]
        public string objective { get; set; }

        [DataMember(Name = "results", EmitDefaultValue = false, Order = 7)]
        public string results { get; set; }

        [DataMember(Name = "notes_comments", EmitDefaultValue = false, Order = 8)]
        public string notes_comments { get; set; }

        [DataMember(Name = "gratis_product_used", EmitDefaultValue = false, Order = 11)]
        public string gratis_product_used { get; set; }


        [DataMember(Name = "account_from_your_list", EmitDefaultValue = false, Order = 13)]
        public string account_from_your_list { get; set; }


        [DataMember(Name = "id", EmitDefaultValue = false, Order = 14)]
        public string SugarCallActivityID { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 15)]
        public string assigned_user_id { get; set; }

        [DataMember(Name = "order_id", EmitDefaultValue = false, Order = 15)]
        public string order_id { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 16)]
        public bool deleted { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 17)]
        public DateTime date_modified { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 18)]
        public string date_entered { get; set; }

        [DataMember(Name = "hours", EmitDefaultValue = false, Order = 19)]
        public int? hours { get; set; }

    }
    [DataContract]
    public class CRM_CallActivityRequest
    {
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 0)]
        public string name { get; set; }
        public string _account_id { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 1)]
        public string account_id
        {
            get
            {
                return _account_id.GetNullToEmpty();
            }
            set
            {
                _account_id = value;
            }
        }
        [DataMember(Name = "activity_date", EmitDefaultValue = false, Order = 2)]
        public DateTime activity_date { get; set; }

        private string _activity_type { get; set; }


        [DataMember(Name = "activity_type", EmitDefaultValue = false, Order = 3)]
        public string activity_type
        {
            get
            {
                return _activity_type;
            }
            set
            {
                _activity_type = value;
                TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
                _activity_type = textInfo.ToTitleCase(_activity_type);
            }
        }

        [DataMember(Name = "account_from_your_list1", EmitDefaultValue = false, Order = 4)]
        public bool account_from_your_list1 { get; set; }
        [DataMember(Name = "amount_purchased", EmitDefaultValue = false, Order = 5)]
        public decimal? amount_purchased { get; set; }
        [DataMember(Name = "objective", EmitDefaultValue = false, Order = 6)]
        public string objective { get; set; }
        [DataMember(Name = "results", EmitDefaultValue = false, Order = 7)]
        public string results { get; set; }

        [DataMember(Name = "GratisProductUsed", EmitDefaultValue = false, Order = 9)]
        public string GratisProductUsed { get; set; }
        [DataMember(Name = "CarSalesSold", EmitDefaultValue = false, Order = 10)]
        public string CarSalesSold { get; set; }
        [DataMember(Name = "gratis_product_used", EmitDefaultValue = false, Order = 11)]
        public string gratis_product_used { get; set; }

        [DataMember(Name = "account_from_your_list", EmitDefaultValue = false, Order = 13)]
        public string account_from_your_list { get; set; }

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 14)]
        public string SugarCallActivityID { get; set; }
        [DataMember(Name = "CustomerID", EmitDefaultValue = false, Order = 15)]
        public Int64 CustomerID { get; set; }
        [DataMember(Name = "CallActivityId", EmitDefaultValue = false, Order = 16)]
        public Int64 CallActivityId { get; set; }
        [DataMember(Name = "order_id", EmitDefaultValue = false, Order = 17)]
        public String OrderID { get; set; }
        [DataMember(Name = "salesman", EmitDefaultValue = false, Order = 18)]
        public string salesman { get; set; }

        [DataMember(Name = "account_name", EmitDefaultValue = false, Order = 19)]
        public string account_name { get; set; }


        [DataMember(Name = "UserID", EmitDefaultValue = false, Order = 20)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 21)]
        public string assigned_user_id { get; set; }


        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 22)]
        public bool deleted { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 23)]
        public DateTime? date_entered { get; set; }

        [DataMember(Name = "hours", EmitDefaultValue = false, Order = 24)]
        public int? hours { get; set; }

        [DataMember(Name = "type", EmitDefaultValue = false, Order = 25)]
        public string type { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 26)]
        public bool isexport { get; set; }

    }

}
