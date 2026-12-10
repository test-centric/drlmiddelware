using System;
using System.Runtime.Serialization;


namespace DataLayer.MetaData
{
    public class PromotionEntity
    {
 
        [DataMember(Name = "CustomerID", EmitDefaultValue = false, Order = 0)]
        public long? CustomerID { get; set; }

        [DataMember(Name = "Number", EmitDefaultValue = false, Order = 1)]
        public int? Number { get; set; }

        [DataMember(Name = "Plan", EmitDefaultValue = false, Order = 2)]
        public string Plan { get; set; }

        [DataMember(Name = "Effective", EmitDefaultValue = false, Order = 3)]
        public DateTime? Effective { get; set; }

        [DataMember(Name = "PromoEndDate", EmitDefaultValue = false, Order = 4)]
        public DateTime? PromoEndDate { get; set; }

        [DataMember(Name = "FirstHalfRequestNo", EmitDefaultValue = false, Order =5)]
        public int? FirstHalfRequestNo { get; set; }

        [DataMember(Name = "FirstHalfTotalAmount", EmitDefaultValue = false, Order = 6)]
        public decimal? FirstHalfTotalAmount { get; set; }

        [DataMember(Name = "FirstHalfCheckNo", EmitDefaultValue = false, Order = 7)]
        public string FirstHalfCheckNo { get; set; }

        [DataMember(Name = "FirstHalfCheckDate", EmitDefaultValue = false, Order = 8)]
        public DateTime? FirstHalfCheckDate { get; set; }

        [DataMember(Name = "SecondHalfRequestNo", EmitDefaultValue = false, Order = 9)]
        public int? SecondHalfRequestNo { get; set; }

        [DataMember(Name = "SecondHalfTotalAmount", EmitDefaultValue = false, Order = 10)]
        public decimal? SecondHalfTotalAmount { get; set; }

        [DataMember(Name = "SecondHalfCheckNo", EmitDefaultValue = false, Order = 11)]
        public string SecondHalfCheckNo { get; set; }

        [DataMember(Name = "SecondHalfCheckDate", EmitDefaultValue = false, Order = 12)]
        public DateTime? SecondHalfCheckDate { get; set; }

        [DataMember(Name = "Year", EmitDefaultValue = false, Order = 13)]
        public string Year { get; set; }
    }
}
