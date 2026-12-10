using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class RouteEntity
    {
        [DataMember(Name = "routeid", EmitDefaultValue = false, Order = 0)]
        public Int64 RouteID { get; set; }

        [DataMember(Name = "routename", EmitDefaultValue = false, Order = 1)]
        public string RouteName { get; set; }

        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 2)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "routedescription", EmitDefaultValue = false, Order = 3)]
        public Int64 RouteDescription { get; set; }

        [DataMember(Name = "PlannedDateTime", EmitDefaultValue = false, Order = 4)]
        public DateTime PlannedDateTime { get; set; }

        [DataMember(Name = "PlannedDate", EmitDefaultValue = false, Order = 5)]
        public string PlannedDate { get; set; }

        [DataMember(Name = "housenumber", EmitDefaultValue = false, Order = 6)]
        public string HouseNumber { get; set; }

        [DataMember(Name = "streetname", EmitDefaultValue = false, Order = 7)]
        public string StreetName { get; set; }

        [DataMember(Name = "cityid", EmitDefaultValue = false, Order = 8)]
        public Int64 CityID { get; set; }

        [DataMember(Name = "zipcode", EmitDefaultValue = false, Order = 9)]
        public string ZipCode { get; set; }

        [DataMember(Name = "latitude", EmitDefaultValue = false, Order = 10)]
        public string Latitude { get; set; }

        [DataMember(Name = "longitude", EmitDefaultValue = false, Order = 11)]
        public string Longitude { get; set; }

        [DataMember(Name = "addressname", EmitDefaultValue = false, Order = 12)]
        public string AddressName { get; set; }

        [DataMember(Name = "routetype", EmitDefaultValue = false, Order = 13)]
        public string RouteType { get; set; }
        
        [DataMember(Name = "UpdateDateTime", EmitDefaultValue = false, Order = 14)]
        public DateTime UpdateDateTime { get; set; }

        [DataMember(Name = "UpdateDate", EmitDefaultValue = false, Order = 15)]
        public string UpdateDate { get; set; }

    }
}
