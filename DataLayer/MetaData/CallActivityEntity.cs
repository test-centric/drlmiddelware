using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class CallActivityEntity
    {
        [DataMember(Name = "callactivityid", EmitDefaultValue = false, Order = 0)]
        public Int64 CallActivityID { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 1)]
        public Int64 CustomerID { get; set; }

        [DataMember(Name = "devicecustomerid", EmitDefaultValue = false, Order = 2)]
        public string DeviceCustomerID { get; set; }

        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 3)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "calldatetime", EmitDefaultValue = false, Order = 4)]
        public DateTime CallDateTime { get; set; }

        [DataMember(Name = "activitytype", EmitDefaultValue = false, Order = 5)]
        public string ActivityType { get; set; }

        [DataMember(Name = "objective", EmitDefaultValue = false, Order = 6)]
        public string Objective { get; set; }

        [DataMember(Name = "result", EmitDefaultValue = false, Order = 7)]
        public string Result { get; set; }

        [DataMember(Name = "comments", EmitDefaultValue = false, Order = 8)]
        public string Comments { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 9)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "isexported", EmitDefaultValue = false, Order = 10)]
        public int IsExported { get; set; }

        [DataMember(Name = "CreateDatetime", EmitDefaultValue = false, Order = 11)]
        public DateTime CreateDateTime { get; set; }

        [DataMember(Name = "UpdateDateTime", EmitDefaultValue = false, Order = 12)]
        public DateTime UpdateDateTime { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 13)]
        public string CreateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 14)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "calldate", EmitDefaultValue = false, Order = 15)]
        public string CallDate { get; set; }

        [DataMember(Name = "isthisaccountfromyourlist", EmitDefaultValue = false, Order = 16)]
        public bool IsThisAccountFromYourList { get; set; }

        [DataMember(Name = "gratisproductused", EmitDefaultValue = false, Order = 17)]
        public string GratisProductUsed { get; set; }

        [DataMember(Name = "devicecallactivityid", EmitDefaultValue = false, Order = 18)]
        public string DeviceCallActivityID { get; set; }

        [DataMember(Name = "catsalessold", EmitDefaultValue = false, Order = 19)]
        public string CarSalesSold { get; set; }

        [DataMember(Name = "grandtotal", EmitDefaultValue = false, Order = 20)]
        public decimal Amount { get; set; }


        [DataMember(Name = "orderid", EmitDefaultValue = false, Order = 21)]
        public Int64? OrderID { get; set; }

        [DataMember(Name = "orderdeviceid", EmitDefaultValue = false, Order = 22)]
        public String OrderDeviceID { get; set; }


        [DataMember(Name = "isdeleted", EmitDefaultValue = false, Order = 23)]
        public bool? IsDeleted { get; set; }

        [DataMember(Name = "deviceorderid", EmitDefaultValue = false, Order = 24)]
        public string DeviceOrderID { get; set; }

        [DataMember(Name = "customerdeviceid", EmitDefaultValue = false, Order = 25)]
        public string CustomerDeviceId { get; set; }

        [DataMember(Name = "hours", EmitDefaultValue = false, Order = 26)]
        public int Hours { get; set; }

        [DataMember(Name = "territoryid", EmitDefaultValue = false, Order = 27)]
        public string TerritoryId { get; set; }

        [DataMember(Name = "territoryname", EmitDefaultValue = false, Order = 28)]
        public string TerritoryName { get; set; }

        [DataMember(Name = "IsVoided", EmitDefaultValue = true, Order = 29)]
        public int IsVoided { get; set; }

        [DataMember(Name = "WholesaleInvoiceFilePath", EmitDefaultValue = false, Order = 30)]
        public string WholesaleInvoiceFilePath { get; set; }

        [DataMember(Name = "IsDownload", EmitDefaultValue = true, Order = 31)]
        public int IsDownload { get; set; }

        [DataMember(Name = "IsVoidedSync", EmitDefaultValue = true, Order = 32)]
        public int IsVoidedSync { get; set; }

        [DataMember(Name = "ConsumerActivationEngagement", EmitDefaultValue = true, Order = 33)]
        public int? ConsumerActivationEngagement { get; set; }

        [DataMember(Name = "MarketsVisited", EmitDefaultValue = true, Order = 34)]
        public string MarketsVisited { get; set; }
        [DataMember(Name = "CallsMadeVsGoal", EmitDefaultValue = true, Order = 35)]
        public string CallsMadeVsGoal { get; set; }
        [DataMember(Name = "NewCustomerAcquisitions", EmitDefaultValue = true, Order = 36)]
        public string NewCustomerAcquisitions { get; set; }
        [DataMember(Name = "KeyWinsSummary", EmitDefaultValue = true, Order = 37)]
        public string KeyWinsSummary { get; set; }
        [DataMember(Name = "ChallengesAndFeedback", EmitDefaultValue = true, Order = 38)]
        public string ChallengesAndFeedback { get; set; }
        [DataMember(Name = "NextCyclePlan", EmitDefaultValue = true, Order = 39)]
        public string NextCyclePlan { get; set; }
        [DataMember(Name = "NextWeekPlan", EmitDefaultValue = true, Order = 40)]
        public string NextWeekPlan { get; set; }
    }
}
