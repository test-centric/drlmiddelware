using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class VripEntity
    {

        [DataMember(Name = "vripid", EmitDefaultValue = false, Order = 0)]
        public Int64 VripID { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 1)]
        public Int64? CustomerID { get; set; }
        
        [DataMember(Name = "customername", EmitDefaultValue = false, Order = 2)]
        public string CustomerName { get; set; }

        [DataMember(Name = "vrip", EmitDefaultValue = false, Order = 3)]
        public string Vrip { get; set; }

        [DataMember(Name = "level", EmitDefaultValue = false, Order = 4)]
        public string Level { get; set; }

        [DataMember(Name = "pd", EmitDefaultValue = false, Order = 5)]
        public string Pd { get; set; }

        [DataMember(Name = "cslyr", EmitDefaultValue = false, Order = 6)]
        public int? CSLYR { get; set; }

        [DataMember(Name = "target", EmitDefaultValue = false, Order = 8)]
        public int? Target { get; set; }

        [DataMember(Name = "csytd", EmitDefaultValue = false, Order = 9)]
        public decimal? CSYTD { get; set; }

        [DataMember(Name = "csneeded", EmitDefaultValue = false, Order = 10)]
        public int? CSNeeded { get; set; }

        [DataMember(Name = "qualified", EmitDefaultValue = false, Order = 11)]
        public string Qualified { get; set; }

        [DataMember(Name = "rebate", EmitDefaultValue = false, Order = 12)]
        public decimal? Rebate { get; set; }

        [DataMember(Name = "contactname", EmitDefaultValue = false, Order = 13)]
        public string ContactName { get; set; }

        [DataMember(Name = "streetaddress", EmitDefaultValue = false, Order = 14)]
        public string StreetAddress { get; set; }

        [DataMember(Name = "city", EmitDefaultValue = false, Order = 15)]
        public string City { get; set; }

        [DataMember(Name = "state", EmitDefaultValue = false, Order = 16)]
        public string State { get; set; }

        [DataMember(Name = "zip", EmitDefaultValue = false, Order = 17)]
        public string Zip { get; set; }

        [DataMember(Name = "year", EmitDefaultValue = false, Order = 18)]
        public string Year { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 19)]
        public string Description { get; set; }

        [DataMember(Name = "assignuserid", EmitDefaultValue = false, Order = 20)]
        public string AssignedUserID { get; set; }

        [DataMember(Name = "createddatetime", EmitDefaultValue = false, Order = 21)]
        public DateTime CreatedDateTime { get; set; }

        [DataMember(Name = "createddate", EmitDefaultValue = false, Order = 22)]
        public string CreatedDate { get; set; }

        [DataMember(Name = "updateddatetime", EmitDefaultValue = false, Order = 23)]
        public string UpdatedDateTime { get; set; }

        [DataMember(Name = "sugarvripid", EmitDefaultValue = false, Order = 24)]
        public string SugarVripID { get; set; }

        [DataMember(Name = "contact", EmitDefaultValue = false, Order = 25)]
        public string Contact { get; set; }

        [DataMember(Name = "vripname", EmitDefaultValue = false, Order = 256)]
        public string VripName { get; set; }
    }
}


