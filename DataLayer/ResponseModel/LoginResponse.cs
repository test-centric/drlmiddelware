using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

using DataLayer.MetaData;
using DataLayer.Model;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class GetDBFilePathResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "dbfilename", EmitDefaultValue = false, Order = 30)]
        public string DBFileName { get; set; }

    }
    [DataContract]
    public class LoginResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "catdata", EmitDefaultValue = false, Order = 2)]
        public ICollection<CategoryMasterEntity> lstcat { get; set; }

        [DataMember(Name = "branddata", EmitDefaultValue = false, Order = 3)]
        public ICollection<BrandMasterEntity> lstBrand { get; set; }

        [DataMember(Name = "styledata", EmitDefaultValue = false, Order = 4)]
        public ICollection<BrandMasterEntity> lstStyle { get; set; }

        [DataMember(Name = "productdata", EmitDefaultValue = false, Order = 5)]
        public ICollection<ProductMasterEntity> lstProduct { get; set; }

        [DataMember(Name = "roledata", EmitDefaultValue = false, Order = 6)]
        public ICollection<RoleMasterEntity> lstRole { get; set; }

        [DataMember(Name = "recordresourcetype", EmitDefaultValue = false, Order = 7)]
        public ICollection<RecordResourceTypeEntity> lstResourceType { get; set; }

        [DataMember(Name = "statemasterdata", EmitDefaultValue = false, Order = 8)]
        public ICollection<StateMasterEntity> lstState { get; set; }

        [DataMember(Name = "citymasterdata", EmitDefaultValue = false, Order = 9)]
        public ICollection<CityMasterEntity> lstCity { get; set; }

        [DataMember(Name = "productrolelinkdata", EmitDefaultValue = false, Order = 10)]
        public ICollection<ProductRoleLinkEntity> lstProductRole { get; set; }

        [DataMember(Name = "regionmasterdata", EmitDefaultValue = false, Order = 11)]
        public ICollection<RegionMasterEntity> lstRegion { get; set; }

        [DataMember(Name = "territorymasterdata", EmitDefaultValue = false, Order = 12)]
        public ICollection<TerritoryMasterEntity> lstTerritoty { get; set; }

        [DataMember(Name = "userdata", EmitDefaultValue = false, Order = 13)]
        public ICollection<UserMasterEntity> lstuser { get; set; }

        [DataMember(Name = "zonemasterdata", EmitDefaultValue = false, Order = 14)]
        public ICollection<ZoneMasterEntity> lstZone { get; set; }

        [DataMember(Name = "customerdata", EmitDefaultValue = false, Order = 15)]
        public ICollection<CustomerMasterEntity> lstCustomer { get; set; }

        [DataMember(Name = "productdocument", EmitDefaultValue = false, Order = 16)]
        public ICollection<ProductDocumentConcateEntity> lstProductDocument { get; set; }

        [DataMember(Name = "categoryproduct", EmitDefaultValue = false, Order = 17)]
        public ICollection<CategoryProductEntity> lstProductCategory { get; set; }

        [DataMember(Name = "customerdocument", EmitDefaultValue = false, Order = 18)]
        public ICollection<CustomerDocumentEntity> lstCustomerDocs { get; set; }

        [DataMember(Name = "orderdata", EmitDefaultValue = false, Order = 19)]
        public ICollection<OrderMasterEntity> lstOrders { get; set; }

        [DataMember(Name = "orderdetails", EmitDefaultValue = false, Order = 20)]
        public ICollection<OrderDetailsEntity> lstOrdersDetails { get; set; }

        [DataMember(Name = "callactivitylist", EmitDefaultValue = false, Order = 21)]
        public ICollection<CallActivityEntity> lstCallActivity { get; set; }

        [DataMember(Name = "scheduleroutes", EmitDefaultValue = false, Order = 22)]
        public ICollection<ScheduleRoutesEntity> lstSchedules { get; set; }

        [DataMember(Name = "customerproduct", EmitDefaultValue = false, Order = 23)]
        public ICollection<CustomerProductEntity> lstCustomerproducts { get; set; }

        [DataMember(Name = "supplychain", EmitDefaultValue = false, Order = 24)]
        public ICollection<SupplyChainEntity> lstSupplyChain { get; set; }

        [DataMember(Name = "accountclassification", EmitDefaultValue = false, Order = 25)]
        public ICollection<AccountClassificationTypeMasterEntity> lstAccountClassificationTypeMaster { get; set; }

        [DataMember(Name = "distributer", EmitDefaultValue = false, Order = 26)]
        public ICollection<DistributerEntity> lstDistributer { get; set; }

        [DataMember(Name = "routestation", EmitDefaultValue = false, Order = 27)]
        public ICollection<RouteStationEntity> lstRouteStation { get; set; }

        [DataMember(Name = "salesdocument", EmitDefaultValue = false, Order = 28)]
        public ICollection<SalesDocumentEntity> lstSalesDocument { get; set; }

        [DataMember(Name = "lastsyncutcdate", EmitDefaultValue = false, Order = 29)]
        public string lastSyncUTCDate { get; set; }

        [DataMember(Name = "dbfilename", EmitDefaultValue = false, Order = 30)]
        public string DBFileName { get; set; }

        [DataMember(Name = "versionnumber", EmitDefaultValue = false, Order = 31)]
        public string VersionNumber { get; set; }

        [DataMember(Name = "toupload", EmitDefaultValue = false, Order = 32)]
        public string ToUpload { get; set; }

        [DataMember(Name = "distributordata", EmitDefaultValue = false, Order = 33)]
        public ICollection<DistributorCustomerMasterEntity> lstDistributor { get; set; }

        [DataMember(Name = "custdocfilename", EmitDefaultValue = false, Order = 34)]
        public string CustDocFileName { get; set; }

        [DataMember(Name = "partialsrcfilename", EmitDefaultValue = false, Order = 34)]
        public string partialsrcfilename { get; set; }

        [DataMember(Name = "taxstatement", EmitDefaultValue = false, Order = 35)]
        public string TaxStatement { get; set; }

        [DataMember(Name = "configurationdata", EmitDefaultValue = false, Order = 33)]
        public ConfigurationMasterEntity objConfigurationM { get; set; }

        [DataMember(Name = "contactdata", EmitDefaultValue = false, Order = 34)]
        public ICollection<ContactMasterEntity> lstContact { get; set; }

        //[DataMember(Name = "CustomerDistributor", EmitDefaultValue = false, Order = 35)]
        //public List<CustomerDistributorEntity> lstCustomerDistributors { get; set; }

        [DataMember(Name = "UserTaxStatementdata", EmitDefaultValue = false, Order = 36)]
        public ICollection<UserTaxStatementEntity> lstUserTaxStatement { get; set; }

        [DataMember(Name = "DeleteRoutes", EmitDefaultValue = false, Order = 37)]
        public List<string> lstDeleteRoutes { get; set; }

        [DataMember(Name = "configurations", EmitDefaultValue = false, Order = 38)]
        public ICollection<ConfigurationEntity> lstConfigurationM { get; set; }

        [DataMember(Name = "ranks", EmitDefaultValue = false, Order = 39)]
        public ICollection<RankMasterEntity> lstRanks { get; set; }

        [DataMember(Name = "positions", EmitDefaultValue = false, Order = 40)]
        public ICollection<PositionMasterEntity> lstPositions { get; set; }

        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 41)]
        public long UserID { get; set; }

        [DataMember(Name = "OrderHistoryEmailData", EmitDefaultValue = false, Order = 36)]
        public ICollection<OrderHistoryEmailEntity> lstOrderHistoryEmail { get; set; }

        [DataMember(Name = "CustomerDistributorData", EmitDefaultValue = false, Order = 36)]
        public ICollection<CustomerDistributorEntity> lstCustomerDistributor { get; set; }

        [DataMember(Name = "LnkRackItem", EmitDefaultValue = false, Order = 37)]
        public ICollection<LnkRackItems> LnkRackItems { get; set; }

        [DataMember(Name = "LnkPopItem", EmitDefaultValue = false, Order = 38)]
        public ICollection<LnkPopItems> LnkPopItems { get; set; }

        [DataMember(Name = "Vrip", EmitDefaultValue = false, Order = 42)]
        public ICollection<VripEntity> ListVrip { get; set; }

        [DataMember(Name = "Travel", EmitDefaultValue = false, Order = 43)]
        public ICollection<TravelEntity> ListTravel { get; set; }

        [DataMember(Name = "FavoriteEntity", EmitDefaultValue = false, Order = 43)]
        public ICollection<GetFavorite_Result> ListFavoriteEntity { get; set; }
        [DataMember(Name = "UserActivityTypeEntity", EmitDefaultValue = false, Order = 44)]
        public ICollection<MasterTableTypeEntity> ListUserActivityType { get; set; }
        [DataMember(Name = "CustomerActivityTypeEntity", EmitDefaultValue = false, Order = 45)]
        public ICollection<MasterTableTypeEntity> ListCustomerActivityType { get; set; }
        [DataMember(Name = "DocumentTypeEntity", EmitDefaultValue = false, Order = 46)]
        public ICollection<MasterTableTypeEntity> ListDocumentType { get; set; }
        [DataMember(Name = "roleid", EmitDefaultValue = false, Order = 47)]
        public int RoleID { get; set; }

        [DataMember(Name = "bdmasterdata", EmitDefaultValue = false, Order = 48)]
        public ICollection<BDMasterEntity> lstBDMaster { get; set; }

        [DataMember(Name = "avpmasterdata", EmitDefaultValue = false, Order = 49)]
        public ICollection<AVPMasterEntity> lstAVPMaster { get; set; }

        [DataMember(Name = "mapclassificationdata", EmitDefaultValue = false, Order = 50)]
        public ICollection<MapClassificationEntity> lstMapClassification { get; set; }
    }

}
