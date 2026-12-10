using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class TravelEntity
    {
        [DataMember(Name = "travelid", EmitDefaultValue = false, Order = 0)]
        public Int64 TravelID { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string Name { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 2)]
        public Int64? CustomerID { get; set; }

        [DataMember(Name = "customername", EmitDefaultValue = false, Order = 3)]
        public string CustomerName { get; set; }

        [DataMember(Name = "r", EmitDefaultValue = false, Order = 4)]
        public string R { get; set; }
        [DataMember(Name = "marketarea", EmitDefaultValue = false, Order = 5)]
        public string MarketArea { get; set; }
        [DataMember(Name = "netpoints", EmitDefaultValue = false, Order = 6)]
        public int? NetPoints { get; set; }
        [DataMember(Name = "awards", EmitDefaultValue = false, Order = 7)]
        public string Awards { get; set; }
        [DataMember(Name = "next", EmitDefaultValue = false, Order = 8)]
        public string Next { get; set; }

        [DataMember(Name = "neededpoint", EmitDefaultValue = false, Order = 9)]
        public int? NeededPoint { get; set; }

        [DataMember(Name = "Tp", EmitDefaultValue = false, Order = 10)]
        public string Tp { get; set; }

        [DataMember(Name = "tp_travel", EmitDefaultValue = false, Order = 11)]
        public string Tp_Travel { get; set; }

        [DataMember(Name = "earnedpoints", EmitDefaultValue = false, Order = 12)]
        public int? EarnedPoints { get; set; }

        [DataMember(Name = "bonuspoints", EmitDefaultValue = false, Order = 13)]
        public int? BonusPoints { get; set; }

        [DataMember(Name = "travelgoal", EmitDefaultValue = false, Order = 14)]
        public string TravelGoal { get; set; }

        [DataMember(Name = "meeting", EmitDefaultValue = false, Order = 15)]
        public string Meeting { get; set; }

        [DataMember(Name = "city", EmitDefaultValue = false, Order = 16)]
        public string City { get; set; }

        [DataMember(Name = "state", EmitDefaultValue = false, Order = 17)]
        public string State { get; set; }

        [DataMember(Name = "travelername", EmitDefaultValue = false, Order = 18)]
        public string TravelerName { get; set; }

        [DataMember(Name = "travelertitle", EmitDefaultValue = false, Order = 19)]
        public string TravelerTitle { get; set; }

        [DataMember(Name = "year", EmitDefaultValue = false, Order = 20)]
        public string Year { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 21)]
        public string Description { get; set; }

        [DataMember(Name = "assigneduserid", EmitDefaultValue = false, Order = 22)]
        public Int64 AssignedUserID { get; set; }

        [DataMember(Name = "createddate", EmitDefaultValue = false, Order = 23)]
        public DateTime CreatedDate { get; set; }
        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 24)]
        public DateTime UpdatedDate { get; set; }
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 25)]
        public string SugarTravelID { get; set; }


    }
}
