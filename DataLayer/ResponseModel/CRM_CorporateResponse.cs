using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_CorporateResponse
    {
        [DataMember(Name = "corporateprogramid", EmitDefaultValue = false, Order = 0)]
        public Int64 CorporateProgramId { get; set; }
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string name { get; set; }
        [DataMember(Name = "description", EmitDefaultValue = false, Order = 2)]
        public string description { get; set; }
        [DataMember(Name = "number", EmitDefaultValue = false, Order = 3)]
        public int number { get; set; }
        [DataMember(Name = "plan", EmitDefaultValue = false, Order = 4)]
        public string plan { get; set; }
        [DataMember(Name = "year", EmitDefaultValue = false, Order = 5)]
        public string year { get; set; }
        [DataMember(Name = "Effective", EmitDefaultValue = false, Order = 6)]
        public DateTime Effective { get; set; }
        [DataMember(Name = "Payment1_Request", EmitDefaultValue = false, Order = 7)]
        public int Payment1_Request { get; set; }
        [DataMember(Name = "Payment1_Check_No", EmitDefaultValue = false, Order = 8)]
        public int Payment1_Check_No { get; set; }
        [DataMember(Name = "Payment1_Amount", EmitDefaultValue = false, Order = 9)]
        public decimal Payment1_Amount { get; set; }
        [DataMember(Name = "Payment1_Date", EmitDefaultValue = false, Order = 10)]
        public DateTime Payment1_Date { get; set; }
        [DataMember(Name = "Payment2_Request", EmitDefaultValue = false, Order = 11)]
        public int Payment2_Request { get; set; }
        [DataMember(Name = "Payment2_Check_No", EmitDefaultValue = false, Order = 12)]
        public int Payment2_Check_No { get; set; }
        [DataMember(Name = "Payment2_Amount", EmitDefaultValue = false, Order = 13)]
        public decimal Payment2_Amount { get; set; }
        [DataMember(Name = "Payment2_Date", EmitDefaultValue = false, Order = 14)]
        public DateTime Payment2_Date { get; set; }
        [DataMember(Name = "Net_Points", EmitDefaultValue = false, Order = 15)]
        public int Net_Points { get; set; }
        [DataMember(Name = "R", EmitDefaultValue = false, Order = 16)]
        public string R { get; set; }
        [DataMember(Name = "Market_Area", EmitDefaultValue = false, Order = 17)]
        public string Market_Area { get; set; }
        [DataMember(Name = "Awards", EmitDefaultValue = false, Order = 18)]
        public string Awards { get; set; }
        [DataMember(Name = "Next", EmitDefaultValue = false, Order = 19)]
        public string Next { get; set; }
        [DataMember(Name = "Needed_point", EmitDefaultValue = false, Order = 20)]
        public int Needed_point { get; set; }
        [DataMember(Name = "TP", EmitDefaultValue = false, Order = 21)]
        public string TP { get; set; }
        [DataMember(Name = "TP_level", EmitDefaultValue = false, Order = 22)]
        public string TP_level { get; set; }
        [DataMember(Name = "Earned_Point", EmitDefaultValue = false, Order = 23)]
        public int Earned_Point { get; set; }
        [DataMember(Name = "Bonus_Point", EmitDefaultValue = false, Order = 24)]
        public int Bonus_Point { get; set; }
        [DataMember(Name = "Travel_Goal", EmitDefaultValue = false, Order = 25)]
        public string Travel_Goal { get; set; }
        [DataMember(Name = "Meeting", EmitDefaultValue = false, Order = 26)]
        public string Meeting { get; set; }
        [DataMember(Name = "City", EmitDefaultValue = false, Order = 27)]
        public string City { get; set; }
        [DataMember(Name = "State", EmitDefaultValue = false, Order = 28)]
        public string State { get; set; }
        [DataMember(Name = "Travelers_Name", EmitDefaultValue = false, Order = 29)]
        public string Travelers_Name { get; set; }
        [DataMember(Name = "Traveleres_Title", EmitDefaultValue = false, Order = 30)]
        public string Traveleres_Title { get; set; }
        [DataMember(Name = "AccountID", EmitDefaultValue = false, Order = 31)]
        public Int64 AccountID { get; set; }
        [DataMember(Name = "Vrip", EmitDefaultValue = false, Order = 32)]
        public string Vrip { get; set; }
        [DataMember(Name = "Level", EmitDefaultValue = false, Order = 33)]
        public string Level { get; set; }
        [DataMember(Name = "PD", EmitDefaultValue = false, Order = 34)]
        public int PD { get; set; }
        [DataMember(Name = "Cs_Lyr", EmitDefaultValue = false, Order = 35)]
        public int Cs_Lyr { get; set; }
        [DataMember(Name = "Target", EmitDefaultValue = false, Order = 36)]
        public int Target { get; set; }
        [DataMember(Name = "Cs_Ytd", EmitDefaultValue = false, Order = 37)]
        public double Cs_Ytd { get; set; }
        [DataMember(Name = "Cs_Needed", EmitDefaultValue = false, Order = 38)]
        public int Cs_Needed { get; set; }
        [DataMember(Name = "Qualified", EmitDefaultValue = false, Order = 39)]
        public string Qualified { get; set; }
        [DataMember(Name = "Rebate", EmitDefaultValue = false, Order = 40)]
        public decimal Rebate { get; set; }
        [DataMember(Name = "contact_id", EmitDefaultValue = false, Order = 41)]
        public string contact_id { get; set; }
        [DataMember(Name = "Strret_Address", EmitDefaultValue = false, Order = 42)]
        public string Strret_Address { get; set; }
        [DataMember(Name = "Zip", EmitDefaultValue = false, Order = 43)]
        public string Zip { get; set; }
        [DataMember(Name = "Vrip_Year", EmitDefaultValue = false, Order = 44)]
        public string Vrip_Year { get; set; }

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 45)]
        public string SugarCorporateProgramID { get; set; }
    }
    [DataContract]
    public class CRM_CorporateRequest
    {
        [DataMember(Name = "corporateprogramid", EmitDefaultValue = false, Order = 0)]
        public int CorporateProgramId { get; set; }
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string name { get; set; }
        [DataMember(Name = "description", EmitDefaultValue = false, Order = 2)]
        public string description { get; set; }
        [DataMember(Name = "number", EmitDefaultValue = false, Order = 3)]
        public int number { get; set; }
        [DataMember(Name = "plan", EmitDefaultValue = false, Order = 4)]
        public string plan { get; set; }
        [DataMember(Name = "year", EmitDefaultValue = false, Order = 5)]
        public string year { get; set; }
        [DataMember(Name = "Effective", EmitDefaultValue = false, Order = 6)]
        public DateTime Effective { get; set; }
        [DataMember(Name = "Payment1_Request", EmitDefaultValue = false, Order = 7)]
        public int Payment1_Request { get; set; }
        [DataMember(Name = "Payment1_Check_No", EmitDefaultValue = false, Order = 8)]
        public int Payment1_Check_No { get; set; }
        [DataMember(Name = "Payment1_Amount", EmitDefaultValue = false, Order = 9)]
        public decimal Payment1_Amount { get; set; }
        [DataMember(Name = "Payment1_Date", EmitDefaultValue = false, Order = 10)]
        public DateTime Payment1_Date { get; set; }
        [DataMember(Name = "Payment2_Request", EmitDefaultValue = false, Order = 11)]
        public int Payment2_Request { get; set; }
        [DataMember(Name = "Payment2_Check_No", EmitDefaultValue = false, Order = 12)]
        public int Payment2_Check_No { get; set; }
        [DataMember(Name = "Payment2_Amount", EmitDefaultValue = false, Order = 13)]
        public decimal Payment2_Amount { get; set; }
        [DataMember(Name = "Payment2_Date", EmitDefaultValue = false, Order = 14)]
        public DateTime Payment2_Date { get; set; }
        [DataMember(Name = "Net_Points", EmitDefaultValue = false, Order = 15)]
        public int Net_Points { get; set; }
        [DataMember(Name = "R", EmitDefaultValue = false, Order = 16)]
        public string R { get; set; }
        [DataMember(Name = "Market_Area", EmitDefaultValue = false, Order = 17)]
        public string Market_Area { get; set; }
        [DataMember(Name = "Awards", EmitDefaultValue = false, Order = 18)]
        public string Awards { get; set; }
        [DataMember(Name = "Next", EmitDefaultValue = false, Order = 19)]
        public string Next { get; set; }
        [DataMember(Name = "Needed_point", EmitDefaultValue = false, Order = 20)]
        public int Needed_point { get; set; }
        [DataMember(Name = "TP", EmitDefaultValue = false, Order = 21)]
        public string TP { get; set; }
        [DataMember(Name = "TP_level", EmitDefaultValue = false, Order = 22)]
        public string TP_level { get; set; }
        [DataMember(Name = "Earned_Point", EmitDefaultValue = false, Order = 23)]
        public int Earned_Point { get; set; }
        [DataMember(Name = "Bonus_Point", EmitDefaultValue = false, Order = 24)]
        public int Bonus_Point { get; set; }
        [DataMember(Name = "Travel_Goal", EmitDefaultValue = false, Order = 25)]
        public string Travel_Goal { get; set; }
        [DataMember(Name = "Meeting", EmitDefaultValue = false, Order = 26)]
        public string Meeting { get; set; }
        [DataMember(Name = "City", EmitDefaultValue = false, Order = 27)]
        public string City { get; set; }
        [DataMember(Name = "State", EmitDefaultValue = false, Order = 28)]
        public string State { get; set; }
        [DataMember(Name = "Travelers_Name", EmitDefaultValue = false, Order = 29)]
        public string Travelers_Name { get; set; }
        [DataMember(Name = "Traveleres_Title", EmitDefaultValue = false, Order = 30)]
        public string Traveleres_Title { get; set; }
        [DataMember(Name = "AccountID", EmitDefaultValue = false, Order = 31)]
        public Int64 AccountID { get; set; }
        [DataMember(Name = "Vrip", EmitDefaultValue = false, Order = 32)]
        public string Vrip { get; set; }
        [DataMember(Name = "Level", EmitDefaultValue = false, Order = 33)]
        public string Level { get; set; }
        [DataMember(Name = "PD", EmitDefaultValue = false, Order = 34)]
        public int PD { get; set; }
        [DataMember(Name = "Cs_Lyr", EmitDefaultValue = false, Order = 35)]
        public int Cs_Lyr { get; set; }
        [DataMember(Name = "Target", EmitDefaultValue = false, Order = 36)]
        public int Target { get; set; }
        [DataMember(Name = "Cs_Ytd", EmitDefaultValue = false, Order = 37)]
        public double Cs_Ytd { get; set; }
        [DataMember(Name = "Cs_Needed", EmitDefaultValue = false, Order = 38)]
        public int Cs_Needed { get; set; }
        [DataMember(Name = "Qualified", EmitDefaultValue = false, Order = 39)]
        public string Qualified { get; set; }
        [DataMember(Name = "Rebate", EmitDefaultValue = false, Order = 40)]
        public decimal Rebate { get; set; }
        [DataMember(Name = "contact_id", EmitDefaultValue = false, Order = 41)]
        public Int64 contact_id { get; set; }
        [DataMember(Name = "Strret_Address", EmitDefaultValue = false, Order = 42)]
        public string Strret_Address { get; set; }
        [DataMember(Name = "Zip", EmitDefaultValue = false, Order = 43)]
        public string Zip { get; set; }
        [DataMember(Name = "Vrip_Year", EmitDefaultValue = false, Order = 44)]
        public string Vrip_Year { get; set; }
    }
}
