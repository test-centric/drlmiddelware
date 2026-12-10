using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web.Script.Services;
using DataLayer.ResponseModel;
using DataLayer.MetaData;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;


namespace DRLService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IDRLServiceAPI" in both code and config file together.
    [ServiceContract]
    [ScriptService]
    public interface IDRLServiceAPI
    {
        #region "Sync Device Information"
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        DeviceInformationResponse SyncDeviceInformation(DeviceInformationRequest deviceInformation);
        #endregion

        #region "Login Screen"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/TestLogin", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        LoginResponse TestLoginCheck(UserMasterEntity objUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/Login", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        LoginResponse LoginCheck(UserMasterEntity objUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/ForgotPassword", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        LoginResponse ForgotPassword(UserMasterEntity objUserMasterEntity);
        #endregion

        #region "Sync Check"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/UserSync", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        UserSyncResponse CheckUserSynced(UserMasterEntity objUserMasterEntity);
        #endregion

        #region "Product Catalog"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetCategory", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ProductCatalogResponse GetCategory(CategoryUserMasterEntity objCategoryMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetBrands", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ProductCatalogResponse GetBrandsFromCategoryID(CategoryUserMasterEntity objCategoryMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetStyles", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ProductCatalogResponse GetStylesFromBrandID(BrandStyleMasterEntity objCategoryMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetProducts", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ProductResponse GetProducts(ProductUserMasterEntity objProductUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetNewProductsSRC", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ProductDocsResponse GetNewProductsSRC(UserMasterEntity objUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetProductDetails", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ProductResponse GetProductDetails(ProductUserMasterEntity objProductUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/SendProductEmails", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ProductResponse SendProductEmails(ProductUserMasterEntity objProductUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddEditCustomer", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CustomerResponse AddEditCustomer(CustomerUserMasterEntity objCustomerMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddEditContact", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ContactResponse AddEditContact(ContactUserMasterEntity objContactMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetCustomer", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CustomerResponse GetCustomer(GetCustomerUserMasterEntity objCustomerMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddCustomerDocument", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CustomerResponse AddCustomerDocument(GetCustomerUserMasterEntity objCustomerMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddOrder", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        OrderResponse AddOrder(GetOrderMasterEntity objOrderMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddCallActivity", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CallActivityResponse AddCallActivity(CallActivityRequest objCallActivityEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/ChangePin", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        UserResponse ChangePin(UserMasterEntity objUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddRoutes", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ScheduleRouteResponse AddRoute(ScheduleRouteRequest objScheduleRouteRequest);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddCustomerProduct", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CustomerProductResponse AddCustomerProduct(CustomerProductRequest objCustomerProductRequest);

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            BodyStyle = WebMessageBodyStyle.Bare,
            RequestFormat = WebMessageFormat.Json,
            UriTemplate = "/MultipartDownload")]
        Stream MultipartFileDownLoad(FileStreamOperationMultipartRequest objIn);

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            BodyStyle = WebMessageBodyStyle.Bare,
            ResponseFormat = WebMessageFormat.Json,
            UriTemplate = "/MultipartUpload")]
        //Commeneted by AK on 03May2021 . To remove the error while downloading the metadta
        // FileStreamOperationResponse MultipartFileUpload(string username, string pin, string versionnumber, string filename, Stream stream);
        FileStreamOperationResponse MultipartFileUpload(Stream stream);


        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/NearByCustomer", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        NearByCustomerResponse NearByCustomer(NearByCustomerRequest objUserMasterEntity);
        #endregion

        #region "Get File Content"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetContent", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        FileStreamOperationResponse GetFileContent(FileStreamOperationResponse objIn);
        #endregion

        #region "File Write"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/WriteFile", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        FileStreamOperationResponse WriteFile(FileStreamOperationResponse objIn);
        #endregion

        #region "Delete Customer Document"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/DeleteCustomerDocument", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CustomerDeleteDocumentEntity DeleteCustomerDocument(CustomerDeleteDocumentEntity objCustomerMasterEntity);
        #endregion

        #region "Service Check"
        [OperationContract]
        [WebInvoke(Method = "GET", UriTemplate = "/ServiceCheck", BodyStyle = WebMessageBodyStyle.Wrapped, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        bool ServiceCheck();
        #endregion

        #region "Delete Call Activity"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/DeleteCallActivity", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CallActivityResponse DeleteCallActivity(CallActivityRequest objCallActivityRequest);
        #endregion

        #region "Delete Route"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/DeleteRoute", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        ScheduleRouteResponse DeleteRoute(ScheduleRouteRequest objCallActivityRequest);
        #endregion

        #region "Delete Customer Product"
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/DeleteCustomerProduct", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CustomerProductResponse DeleteCustomerProduct(CustomerProductRequest objCustomerProductRequest);
        #endregion

        #region Add User Tax Statement
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddUserTaxStatement", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        UserTaxStatementResponse AddUserTaxStatement(GetUserTaxStatementEntity objUserTaxStatementEntity);
        #endregion

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetDBFile", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        LoginResponse GetDBFile(UserMasterEntity objUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetDBFilePath", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        GetDBFilePathResponse GetDBFilePath(UserMasterEntity objUserMasterEntity);


        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetCustomerDocumentZIPFile", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        LoginResponse GetCustomerDocumentZIPFile(UserMasterEntity objUserMasterEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetPartialSrcZIPFile", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        LoginResponse GetPartialSrcZIPFile(UserMasterEntity objUserMasterEntity);

        //[OperationContract]
        //[WebInvoke(Method = "POST", UriTemplate = "/SugarOrder", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        //List<SugarOrder> SugarOrder();

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/DeleteUserPartialSyncFile", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        UserPartialFileDeleteResponse DeleteUserPartialSyncFile(UserPartialFileDeleteEntity objUserPartialFileDeleteEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddOrderHistoryEmail", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        OrderHistoryEmailResponse AddOrderHistoryEmail(GetOrderHistoryEmailEntity objOrderHistoryEmailEntity);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddCustomerDistributor", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        CustomerDistributorResponse AddCustomerDistributor(GetCustomerDistributorEntity objCustomerDistributorEntity);

        #region Get Rack and PopItems for Version 7.2
        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetRackPopItem", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        LoginResponse GetRackPopItem(UserMasterEntity objUserMasterEntity);
        #endregion

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetAuthorizationCode", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        AuthorizationCodeResponse GetAuthorizationCode(AuthorizationCodeEntity objAuthorizationCode);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/GetPaymentDetail", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        PaymentDetailResponse GetPaymentDetail(PaymentDetailEntity objPaymentDetail);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/AddEditFavorite", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        FavoriteResponse AddEditFavorite(List<FavoriterEntity> objFavoriteEntity);

    }

}
