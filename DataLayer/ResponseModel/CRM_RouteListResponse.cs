using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class SugarRouteList
    {
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 0)]
        public string Name { get; set; }
        [DataMember(Name = "route_date", EmitDefaultValue = false, Order = 1)]
        public DateTime? route_date { get; set; }
        [DataMember(Name = "link_name", EmitDefaultValue = false, Order = 2)]
        public string link_name { get; set; }
        [DataMember(Name = "ids", EmitDefaultValue = false, Order = 3)]
        public List<string> Ids { get; set; }
        [DataMember(Name = "description", EmitDefaultValue = false, Order = 4)]
        public string description { get; set; }
        [DataMember(Name = "RouteId", EmitDefaultValue = false, Order = 5)]
        public Int64 RouteID { get; set; }
        [DataMember(Name = "CustomerID", EmitDefaultValue = false, Order = 6)]
        public Int64 CustomerID { get; set; }
        [DataMember(Name = "SugarCustomerId", EmitDefaultValue = false, Order = 7)]
        public string SugarCustomerId { get; set; }
        //[DataMember(Name = "AssociatedInternalSalesGuy", EmitDefaultValue = false, Order = 8)]
        //public Int64 AssociatedInternalSalesGuy { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 9)]
        public string assigned_user_id { get; set; }

        [DataMember(Name = "UserID", EmitDefaultValue = false, Order = 10)]
        public Int64 UserID { get; set; }


        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 11)]
        public bool deleted { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 12)]
        public DateTime? date_entered { get; set; }


        [DataMember(Name = "start_date", EmitDefaultValue = false, Order = 13)]
        public DateTime? start_date { get; set; }


        [DataMember(Name = "end_date", EmitDefaultValue = false, Order = 14)]
        public DateTime? end_date { get; set; }


        [DataMember(Name = "type", EmitDefaultValue = false, Order = 15)]
        public string type { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 16)]
        public bool isexport { get; set; }

        public String ScheduleRoutesSugarId { get; set; }



    }
    [DataContract]
    public class RouteListResponse
    {
        [DataMember(Name = "records", EmitDefaultValue = false, Order = 1)]
        public List<CRM_RouteListResponse> records { get; set; }
        [DataMember(Name = "next_offset", EmitDefaultValue = false, Order = 2)]
        public String next_offset { get; set; }

    }

    [DataContract]
    public class TempRouteListResponse
    {
        [DataMember(Name = "record", EmitDefaultValue = false, Order = 1)]
        public CRM_RouteListResponse records { get; set; }
    }

    [DataContract]
    public class CRM_RouteListResponse
    {
        //[DataMember(Name = "name", EmitDefaultValue = false, Order = 0)]
        //public string name { get; set; }
        //[DataMember(Name = "route_date", EmitDefaultValue = false, Order = 1)]
        //public DateTime route_date { get; set; }
        //[DataMember(Name = "link_name", EmitDefaultValue = false, Order = 2)]
        //public string link_name { get; set; }
        //[DataMember(Name = "ids", EmitDefaultValue = false, Order = 3)]
        //public string ids { get; set; }
        //[DataMember(Name = "routeid", EmitDefaultValue = false, Order = 0)]
        //public Int64 RouteID { get; set; }


        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string RouteName { get; set; }

        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 2)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "routedescription", EmitDefaultValue = false, Order = 3)]
        public string RouteDescription { get; set; }

        [DataMember(Name = "route_date", EmitDefaultValue = false, Order = 4)]
        public string PlannedDateTime { get; set; }

        [DataMember(Name = "housenumber", EmitDefaultValue = false, Order = 5)]
        public string HouseNumber { get; set; }

        [DataMember(Name = "streetname", EmitDefaultValue = false, Order = 6)]
        public string StreetName { get; set; }

        [DataMember(Name = "cityid", EmitDefaultValue = false, Order = 7)]
        public Int32 CityID { get; set; }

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

        [DataMember(Name = "UpdateDatetime", EmitDefaultValue = false, Order = 13)]
        public DateTime UpdateDateTime { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 14)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "planneddate", EmitDefaultValue = false, Order = 15)]
        public string PlannedDate { get; set; }

        [DataMember(Name = "devicerouteid", EmitDefaultValue = false, Order = 16)]
        public string DeviceRouteID { get; set; }

        [DataMember(Name = "sname", EmitDefaultValue = false, Order = 17)]
        public string Sugar_Name { get; set; }

        [DataMember(Name = "route_date1", EmitDefaultValue = false, Order = 18)]
        public DateTime? Sugar_route_date { get; set; }

        [DataMember(Name = "link_name1", EmitDefaultValue = false, Order = 19)]
        public string sugar_linkName { get; set; }

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 20)]
        public string Sugar_Ids { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 21)]
        public string Sugar_Discription { get; set; }

        [DataMember(Name = "created_by", EmitDefaultValue = false, Order = 22)]
        public string createdby { get; set; }

        [DataMember(Name = "accounts_routelist", EmitDefaultValue = false, Order = 23)]
        public List<routestations> AccountsRouteList { get; set; }

        [DataMember(Name = "RouteID", EmitDefaultValue = false, Order = 24)]
        public Int64 RouteID { get; set; }

        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 25)]
        public string AssignedUserId { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 26)]
        public bool Deleted { get; set; }


        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 27)]
        public DateTime date_modified { get; set; }


        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 28)]
        public string date_entered { get; set; }


        [DataMember(Name = "start_date", EmitDefaultValue = false, Order = 29)]
        public string start_date { get; set; }


        [DataMember(Name = "end_date", EmitDefaultValue = false, Order = 30)]
        public string end_date { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 31)]
        public bool isexport { get; set; }

    }
    [DataContract]
    public class routestations
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string ID { get; set; }
    }
    [DataContract]
    public class CRM_RouteListRequest
    {
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 0)]
        public string name { get; set; }
        [DataMember(Name = "route_date", EmitDefaultValue = false, Order = 1)]
        public DateTime route_date { get; set; }
        [DataMember(Name = "link_name", EmitDefaultValue = false, Order = 2)]
        public string link_name { get; set; }
        [DataMember(Name = "ids", EmitDefaultValue = false, Order = 3)]
        public string ids { get; set; }
        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 4)]
        public string assigned_user_id { get; set; }
        [DataMember(Name = "Routeid", EmitDefaultValue = false, Order = 5)]
        public Int64 RouteID { get; set; }
        [DataMember(Name = "description", EmitDefaultValue = false, Order = 6)]
        public string description { get; set; }

    }
    [DataContract]
    public class CRM_AccountRequest
    {
        [DataMember(Name = "oauth_token", EmitDefaultValue = false, Order = 0)]
        public string oauth_token { get; set; }
        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 1)]
        public DateTime UpdateDate { get; set; }


    }
    [DataContract]
    public class CRM_AccountResponse
    {
        [DataMember(Name = "records1", EmitDefaultValue = false, Order = 0)]
        public List<Records1> records { get; set; }

    }
    public class Records1 : CRM_AccountResponse
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string id { get; set; }

    }




}
