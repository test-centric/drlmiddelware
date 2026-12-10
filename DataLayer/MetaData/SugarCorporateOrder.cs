using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace DataLayer.MetaData
{
    [DataContract]
    public class SugarCorporateOrder
    {

        [DataMember(Name = "name", Order = 0)]
        public string Name { get; set; }
        [DataMember(Name = "description", Order = 1)]
        public string Description { get; set; }
        [DataMember(Name = "number", Order = 2)]
        public int Number { get; set; }
        [DataMember(Name = "plan", Order = 3)]
        public string Plan { get; set; }
        [DataMember(Name = "year", Order = 4)]
        public string Year { get; set; }
        [DataMember(Name = "effective", Order = 5)]
        public DateTime Effective { get; set; }
        [DataMember(Name = "payment1_request", Order = 6)]
        public int Payment1_Request { get; set; }
        [DataMember(Name = "payment1_check_no", Order = 7)]
        public int Payment1_Check_No { get; set; }
        [DataMember(Name = "payment1_amount", Order = 8)]
        public decimal Payment1_Amount { get; set; }
        [DataMember(Name = "payment1_date", Order = 9)]
        public DateTime Payment1_Date { get; set; }
        [DataMember(Name = "payment2_request", Order = 10)]
        public int Payment2_Request { get; set; }
        [DataMember(Name = "payment2_check_no", Order = 11)]
        public int Payment2_Check_No { get; set; }
        [DataMember(Name = "payment2_amount", EmitDefaultValue = false, Order = 12)]
        public decimal Payment2_Amount { get; set; }
        [DataMember(Name = "payment2_date", Order = 13)]
        public DateTime Payment2_Date { get; set; }
        [DataMember(Name = "net_points", Order = 14)]
        public int Net_Points { get; set; }
        [DataMember(Name = "r", Order = 15)]
        public string R { get; set; }
        [DataMember(Name = "market_area", Order = 16)]
        public string Market_Area { get; set; }
        [DataMember(Name = "awards", Order = 17)]
        public string Awards { get; set; }
        [DataMember(Name = "next", Order = 18)]
        public string Next { get; set; }
        [DataMember(Name = "needed_points", Order = 19)]
        public int Needed_point { get; set; }
        [DataMember(Name = "tp", Order = 20)]
        public string TP { get; set; }
        [DataMember(Name = "tp_level", EmitDefaultValue = false, Order = 21)]
        public string TP_level { get; set; }
        [DataMember(Name = "earned_points", Order = 22)]
        public int Earned_Point { get; set; }
        [DataMember(Name = "bonus_points", Order = 23)]
        public int Bonus_Point { get; set; }
        [DataMember(Name = "travel_goal", Order = 24)]
        public string Travel_Goal { get; set; }
        [DataMember(Name = "meeting", Order = 25)]
        public string Meeting { get; set; }
        [DataMember(Name = "city", Order = 26)]
        public string City { get; set; }
        [DataMember(Name = "state", Order = 27)]
        public string State { get; set; }
        [DataMember(Name = "travelers_name", Order = 28)]
        public string Travelers_Name { get; set; }
        [DataMember(Name = "travelers_title", Order = 29)]
        public string Traveleres_Title { get; set; }
        [DataMember(Name = "account_id", Order = 30)]
        public string AccountID { get; set; }
        [DataMember(Name = "vrip", Order = 31)]
        public string Vrip { get; set; }
        [DataMember(Name = "level", Order = 32)]
        public string Level { get; set; }
        [DataMember(Name = "pd", Order = 33)]
        public int PD { get; set; }
        [DataMember(Name = "cs_lyr", Order = 34)]
        public int Cs_Lyr { get; set; }
        [DataMember(Name = "target", Order = 35)]
        public int Target { get; set; }
        [DataMember(Name = "cs_ytd", Order = 36)]
        public double Cs_Ytd { get; set; }
        [DataMember(Name = "cs_needed", Order = 37)]
        public int Cs_Needed { get; set; }
        [DataMember(Name = "qualified", Order = 38)]
        public string Qualified { get; set; }
        [DataMember(Name = "rebate", Order = 39)]
        public decimal Rebate { get; set; }
        [DataMember(Name = "contact_id", Order = 40)]
        public string contact_id { get; set; }
        [DataMember(Name = "street_address", Order = 41)]
        public string Strret_Address { get; set; }
        [DataMember(Name = "zip", Order = 42)]
        public string Zip { get; set; }
        [DataMember(Name = "vrip_year", Order = 43)]
        public string Vrip_Year { get; set; }
        [DataMember(Name = "corporateprogramid", Order = 44)]
        public Int64 corporateprogramid { get; set; }
    }
}
