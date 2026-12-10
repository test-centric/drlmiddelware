using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class ScheduleRoutesEntity
    {
        [DataMember(Name = "routeid", EmitDefaultValue = false, Order = 0)]
        public Int64 RouteID { get; set; }


        [DataMember(Name = "routename", EmitDefaultValue = false, Order = 1)]
        public string RouteName { get; set; }

        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 2)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "routedescription", EmitDefaultValue = false, Order = 3)]
        public string RouteDescription { get; set; }

        [DataMember(Name = "planneddatetime", EmitDefaultValue = false, Order = 4)]
        public DateTime PlannedDateTime { get; set; }

        [DataMember(Name = "housenumber", EmitDefaultValue = false, Order = 5)]
        public string HouseNumber { get; set; }

        [DataMember(Name = "streetname", EmitDefaultValue = false, Order = 6)]
        public string StreetName { get; set; }

        [DataMember(Name = "cityid", EmitDefaultValue = false, Order = 7)]
        public string CityID { get; set; }

        [DataMember(Name = "zipcode", EmitDefaultValue = false, Order = 8)]
        public string ZipCode { get; set; }

        [DataMember(Name = "latitude", EmitDefaultValue = false, Order = 9)]
        public string Latitude { get; set; }

        [DataMember(Name = "longitude", EmitDefaultValue = false, Order = 10)]
        public string Longitude { get; set; }

        [DataMember(Name = "addressname", EmitDefaultValue = false, Order = 11)]
        public string AddressName { get; set; }


        [DataMember(Name = "routetype", EmitDefaultValue = false, Order = 12)]
        public string RouteType { get; set; }

        [DataMember(Name = "updatedatetime", EmitDefaultValue = false, Order = 13)]
        public DateTime? UpdatedDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 14)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "planneddate", EmitDefaultValue = false, Order = 15)]
        public string PlannedDate { get; set; }

        [DataMember(Name = "devicerouteid", EmitDefaultValue = false, Order = 16)]
        public string DeviceRouteID { get; set; }

        //[DataMember(Name = "name", EmitDefaultValue = false, Order = 17)]
        //public string Sugar_Name { get; set; }

        //[DataMember(Name = "route_date", EmitDefaultValue = false, Order = 18)]
        //public DateTime? Sugar_route_date { get; set; }

        //[DataMember(Name = "link_name", EmitDefaultValue = false, Order = 19)]
        //public string sugar_linkName { get; set; }

        //[DataMember(Name = "ids", EmitDefaultValue = false, Order = 20)]
        //public string Sugar_Ids { get; set; }

        //[DataMember(Name = "discription", EmitDefaultValue = false, Order = 21)]
        //public string Sugar_Discription { get; set; }

        [DataMember(Name = "customrdata", EmitDefaultValue = false, Order = 22)]
        public List<Int64> lstCustomers { get; set; }

        [DataMember(Name = "isdeleted", EmitDefaultValue = false, Order = 23)]
        public bool? IsDeleted { get; set; }

        [DataMember(Name = "CreatedDateTime", EmitDefaultValue = false, Order = 24)]
        public DateTime CreatedDateTime { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 25)]
        public string CreatedDate { get; set; }

        [DataMember(Name = "startdate", EmitDefaultValue = false, Order = 26)]
        public string StartDate { get; set; }

        [DataMember(Name = "enddate", EmitDefaultValue = false, Order = 27)]
        public string EndDate { get; set; }


        [DataMember(Name = "startdatetime", EmitDefaultValue = false, Order = 28)]
        public DateTime? StartDateTime { get; set; }

        [DataMember(Name = "enddatetime", EmitDefaultValue = false, Order = 29)]
        public DateTime? EndDateTime { get; set; }

        [DataMember(Name = "idAssignToTSM", EmitDefaultValue = true, Order = 30)]
        public Int64 AssignTSMID { get; set; }
    }


    [DataContract]
    public class RouteStationEntity
    {
        [DataMember(Name = "routestationid", EmitDefaultValue = false, Order = 0)]
        public Int64 RouteStationID { get; set; }
        [DataMember(Name = "routeid", EmitDefaultValue = false, Order = 1)]
        public Int64 RouteId { get; set; }
        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 2)]
        public Int64 UserID { get; set; }
        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 3)]
        public Int64 CustomerID { get; set; }
        [DataMember(Name = "DeviceRouteId", EmitDefaultValue = false, Order = 4)]
        public string DeviceRouteId { get; set; }
    }
}
