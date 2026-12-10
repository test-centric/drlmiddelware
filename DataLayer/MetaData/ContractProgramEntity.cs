using System;
using System.Runtime.Serialization;


namespace DataLayer.MetaData
{
    public class ContractProgramEntity
    {
        [DataMember(Name = "CustomerID", EmitDefaultValue = false, Order = 0)]
        public long? CustomerID { get; set; }

        [DataMember(Name = "ContractID", EmitDefaultValue = false, Order = 1)]
        public int? ContractID { get; set; }

        [DataMember(Name = "ContractPlanType", EmitDefaultValue = false, Order = 2)]
        public string ContractPlanType { get; set; }

        [DataMember(Name = "Year", EmitDefaultValue = false, Order = 3)]
        public string Year { get; set; }

        [DataMember(Name = "ContractDate", EmitDefaultValue = false, Order = 4)]
        public string ContractDate { get; set; }

        [DataMember(Name = "ContractFirstHalfRequestNo", EmitDefaultValue = false, Order = 5)]
        public int? ContractFirstHalfRequestNo { get; set; }

        [DataMember(Name = "ContractFirstHalfTotalAmount", EmitDefaultValue = false, Order = 6)]
        public decimal? ContractFirstHalfTotalAmount { get; set; }

        [DataMember(Name = "ContractSecondHalfRequestNo", EmitDefaultValue = false, Order = 7)]
        public int? ContractSecondHalfRequestNo { get; set; }

        [DataMember(Name = "ContractSecondHalfTotalAmount", EmitDefaultValue = false, Order = 8)]
        public decimal? ContractSecondHalfTotalAmount { get; set; }

        [DataMember(Name = "FirstQuarterRequestNo", EmitDefaultValue = false, Order = 9)]
        public int? FirstQuarterRequestNo { get; set; }

        [DataMember(Name = "FirstQuarterTotalAmount", EmitDefaultValue = false, Order = 10)]
        public decimal? FirstQuarterTotalAmount { get; set; }

        [DataMember(Name = "SecondQuarterRequestNo", EmitDefaultValue = false, Order = 11)]
        public int? SecondQuarterRequestNo { get; set; }

        [DataMember(Name = "SecondQuarterTotalAmount", EmitDefaultValue = false, Order = 12)]
        public decimal? SecondQuarterTotalAmount { get; set; }

        [DataMember(Name = "ThirdQuarterRequestNo", EmitDefaultValue = false, Order = 13)]
        public int? ThirdQuarterRequestNo { get; set; }

        [DataMember(Name = "ThirdQuarterTotalAmount", EmitDefaultValue = false, Order = 14)]
        public decimal? ThirdQuarterTotalAmount { get; set; }

        [DataMember(Name = "FourthQuarterRequestNo", EmitDefaultValue = false, Order = 15)]
        public int? FourthQuarterRequestNo { get; set; }

        [DataMember(Name = "FourthQuarterTotalAmount", EmitDefaultValue = false, Order = 16)]
        public decimal? FourthQuarterTotalAmount { get; set; }
    }
}
