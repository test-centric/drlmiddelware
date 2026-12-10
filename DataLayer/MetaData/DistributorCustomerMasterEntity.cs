using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class DistributorCustomerMasterEntity
    {
        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 0)]
        public Int64 CustomerID { get; set; }

        [DataMember(Name = "customername", EmitDefaultValue = false, Order = 1)]
        public string CustomerName { get; set; }

        [DataMember(Name = "accounttype", EmitDefaultValue = false, Order = 2)]
        public Int32 AccountType { get; set; }

        [DataMember(Name = "distributorid", EmitDefaultValue = false, Order = 3)]
        public string DistributorID { get; set; }

        [DataMember(Name = "accountresponsibility", EmitDefaultValue = false, Order = 4)]
        public string AccountResponsibility { get; set; }

        [DataMember(Name = "accountclassification", EmitDefaultValue = false, Order = 5)]
        public Int32 AccountClassification { get; set; }

        [DataMember(Name = "fax", EmitDefaultValue = false, Order = 6)]
        public string Fax { get; set; }

        [DataMember(Name = "phone", EmitDefaultValue = false, Order = 7)]
        public string Phone { get; set; }

        [DataMember(Name = "emailid", EmitDefaultValue = false, Order = 8)]
        public string EmailID { get; set; }

        [DataMember(Name = "team", EmitDefaultValue = false, Order = 9)]
        public Int32? Team { get; set; }

        [DataMember(Name = "territoryid", EmitDefaultValue = false, Order = 10)]
        public Int32? TerritoryID { get; set; }

        [DataMember(Name = "broker", EmitDefaultValue = false, Order = 11)]
        public string Broker { get; set; }

        [DataMember(Name = "associatedinternalsalesguy", EmitDefaultValue = false, Order = 12)]
        public string AssociatedInternalSalesGuy { get; set; }

        [DataMember(Name = "assignuserid", EmitDefaultValue = false, Order = 62)]
        public string AssignUserId { get; set; }

        [DataMember(Name = "buyer", EmitDefaultValue = false, Order = 13)]
        public string Buyer { get; set; }

        [DataMember(Name = "storecount", EmitDefaultValue = false, Order = 18)]
        public Int32? StoreCount { get; set; }

        [DataMember(Name = "supplychainid", EmitDefaultValue = false, Order = 19)]
        public Int64? SupplyChainID { get; set; }

        [DataMember(Name = "managername", EmitDefaultValue = false, Order = 20)]
        public string ManagerName { get; set; }

        [DataMember(Name = "generalcomments", EmitDefaultValue = false, Order = 21)]
        public string GeneralComments { get; set; }

        [DataMember(Name = "devicecustomerid", EmitDefaultValue = false, Order = 22)]
        public string DeviceCustomerID { get; set; }

        [DataMember(Name = "isexported", EmitDefaultValue = false, Order = 23)]
        public bool? IsExported { get; set; }

        [DataMember(Name = "physicaladdress", EmitDefaultValue = false, Order = 24)]
        public string PhysicalAddress { get; set; }

        [DataMember(Name = "physicaladdresscityid", EmitDefaultValue = false, Order = 25)]
        public string PhysicalAddressCityID { get; set; }

        [DataMember(Name = "physicaladdressstateid", EmitDefaultValue = false, Order = 26)]
        public Int32? PhysicalAddressStateID { get; set; }

        [DataMember(Name = "physicaladdresszipcode", EmitDefaultValue = false, Order = 27)]
        public string PhysicalAddressZipCode { get; set; }

        [DataMember(Name = "mailingaddress", EmitDefaultValue = false, Order = 28)]
        public string MailingAddress { get; set; }

        [DataMember(Name = "mailingaddresscityid", EmitDefaultValue = false, Order = 29)]
        public string MailingAddressCityID { get; set; }

        [DataMember(Name = "mailingaddressstateid", EmitDefaultValue = false, Order = 30)]
        public Int32? MailingAddressStateID { get; set; }

        [DataMember(Name = "mailingaddresszipcode", EmitDefaultValue = false, Order = 31)]
        public string MailingAddressZipCode { get; set; }

        [DataMember(Name = "shippingaddress", EmitDefaultValue = false, Order = 32)]
        public string ShippingAddress { get; set; }

        [DataMember(Name = "shippingaddresscityid", EmitDefaultValue = false, Order = 33)]
        public string ShippingAddressCityID { get; set; }

        [DataMember(Name = "shippingaddressstateid", EmitDefaultValue = false, Order = 34)]
        public Int32? ShippingAddressStateID { get; set; }

        [DataMember(Name = "shippingaddresszipcode", EmitDefaultValue = false, Order = 35)]
        public string ShippingAddressZipCode { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 36)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "cdate", EmitDefaultValue = false, Order = 37)]
        public DateTime? CreatedDate { get; set; }

        [DataMember(Name = "createdby", EmitDefaultValue = false, Order = 38)]
        public long CreatedBy { get; set; }

        [DataMember(Name = "udate", EmitDefaultValue = false, Order = 39)]
        public DateTime? UpdatedDate { get; set; }

        [DataMember(Name = "updatedby", EmitDefaultValue = false, Order = 40)]
        public long? UpdatedBy { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 41)]
        public string CreateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 42)]
        public string Updatedate { get; set; }

        //[DataMember(Name = "customerdocs", EmitDefaultValue = false, Order = 43)]
        //public List<CustomerUserDocumentEntity> lstCustomerDocs { get; set; }

        [DataMember(Name = "devicedistributorcustomerid", EmitDefaultValue = false, Order = 44)]
        public string DeviceDistributorCustomerID { get; set; }

        [DataMember(Name = "zoneid", EmitDefaultValue = false, Order = 45)]
        public Int32? ZoneID { get; set; }

        [DataMember(Name = "regionid", EmitDefaultValue = false, Order = 46)]
        public Int32? RegionID { get; set; }

        [DataMember(Name = "iscreatepermanent", EmitDefaultValue = false, Order = 47)]
        public bool? IsCreatePermanent { get; set; }

        [DataMember(Name = "customerparentid", EmitDefaultValue = false, Order = 48)]
        public string CustomerParentID { get; set; }

        [DataMember(Name = "supplychainids", EmitDefaultValue = false, Order = 49)]
        public List<string> SupplyChainIDs { get; set; }

        [DataMember(Name = "customernumber", EmitDefaultValue = false, Order = 50)]
        public string CustomerNumber { get; set; }

        [DataMember(Name = "parentid", EmitDefaultValue = false, Order = 51)]
        public Int64 ParentID { get; set; }

        [DataMember(Name = "ranking", EmitDefaultValue = false, Order = 52)]
        public string ranking { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 53)]
        public bool? deleted { get; set; }

        [DataMember(Name = "longitude", EmitDefaultValue = false, Order = 54)]
        public Nullable<double> Longitude { get; set; }

        [DataMember(Name = "latitude", EmitDefaultValue = false, Order = 55)]
        public Nullable<double> Latitude { get; set; }

        [DataMember(Name = "ytdcurrentyear", EmitDefaultValue = false, Order = 56)]
        public Decimal? YTDCurrentYear { get; set; }

        [DataMember(Name = "ytdlastyear", EmitDefaultValue = false, Order = 57)]
        public Decimal? YTDLastYear { get; set; }

        [DataMember(Name = "ytdcasescurrentyear", EmitDefaultValue = false, Order = 58)]
        public int? YTDCasesCurrentYear { get; set; }

        [DataMember(Name = "ytdcaseslastyear", EmitDefaultValue = false, Order = 59)]
        public int? YTDCasesLastYear { get; set; }

        [DataMember(Name = "varianceytd", EmitDefaultValue = false, Order = 60)]
        public Decimal? VarianceYTD { get; set; }

        [DataMember(Name = "variancemtd", EmitDefaultValue = false, Order = 61)]
        public Decimal? VarianceMTD { get; set; }

        [DataMember(Name = "statetobaccolicense", EmitDefaultValue = false, Order = 62)]
        public string StateTobaccoLicense { get; set; }

        [DataMember(Name = "retailerlicense", EmitDefaultValue = false, Order = 63)]
        public string RetailerLicense { get; set; }

        [DataMember(Name = "retailersalestaxcertificate", EmitDefaultValue = false, Order = 64)]
        public string RetailerSalesTaxCertificate { get; set; }

        [DataMember(Name = "buytype", Order = 65)]
        public string BuyType { get; set; }

        [DataMember(Name = "ispayer", Order = 66)]
        public bool IsPayer { get; set; }
    }
}
