using System;
using DataLayer.ResponseModel;
using DataLayer.Services;
using DataLayer.MetaData;
using System.Web;
using System.Collections.Generic;
using System.IO;
using Common;
using System.ServiceModel.Web;
using log4net;
using DataLayer;
using System.Web.Script.Serialization;
using System.Threading.Tasks;

namespace DRLService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "DRLServiceAPI" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select DRLServiceAPI.svc or DRLServiceAPI.svc.cs at the Solution Explorer and start debugging.
    public class DRLServiceAPI : IDRLServiceAPI
    {
        public DRLServiceAPI()
        {
            LogFactory.Configure();
        }

        #region "Global Variable"
        readonly ILog _log = LogManager.GetLogger("DRLServiceAPI");
        #endregion

        #region "Sync User/Device Info"
        public DeviceInformationResponse SyncDeviceInformation(DeviceInformationRequest deviceInformation)
        {
            LoginService objLoginService = new LoginService();
            return objLoginService.SyncDeviceInformation(deviceInformation);
        }
        #endregion

        #region "Service Check"

        public bool ServiceCheck()
        {
            return true;
        }


        #endregion

        #region "Login Screen"

        #region "Get Database File"
        /// <summary>
        /// For Login
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse GetDBFile(UserMasterEntity objUserMasterEntity)
        {
            LoginService objLoginService = new LoginService();
            LoginResponse objLoginResponse = objLoginService.GetDBFile(objUserMasterEntity);

            //if (string.IsNullOrEmpty(objLoginResponse.ErrorMsg) && string.IsNullOrEmpty(objLoginResponse.lastSyncUTCDate))
            //    objLoginResponse.lastSyncUTCDate = DateTime.UtcNow.ToString(Common.StatusErrorResponses.ResponseDateFormat);

            //if (!string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
            //    objLoginResponse.lastSyncUTCDate = string.Empty;

            return objLoginResponse;
        }
        #endregion

        #region "Get Database File"
        /// <summary>
        /// For Login
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public GetDBFilePathResponse GetDBFilePath(UserMasterEntity objUserMasterEntity)
        {
            LoginService objLoginService = new LoginService();
            return objLoginService.GetDBFilePath(objUserMasterEntity);
        }
        #endregion

        #region "Get Partial SRC ZIP File"
        /// <summary>
        /// For Partial SRC ZIP File
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse GetPartialSrcZIPFile(UserMasterEntity objUserMasterEntity)
        {
            LoginService objLoginService = new LoginService();
            LoginResponse objLoginResponse = objLoginService.GetPartialSrcZIPFile(objUserMasterEntity);

            return objLoginResponse;
        }
        #endregion

        #region "Get Customer Documents ZIP File"
        /// <summary>
        /// For Customer Document ZIP File
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse GetCustomerDocumentZIPFile(UserMasterEntity objUserMasterEntity)
        {
            LoginService objLoginService = new LoginService();
            LoginResponse objLoginResponse = objLoginService.GetCustomerDocZIPFile(objUserMasterEntity);

            return objLoginResponse;
        }
        #endregion

        #region DeleteUserPartialSyncFile
        public UserPartialFileDeleteResponse DeleteUserPartialSyncFile(UserPartialFileDeleteEntity objUserPartialFileDeleteEntity)
        {
            UserPartialFileDeleteResponse objUserPartialFileDeleteResponse = new LoginService().DeleteUserPartialSyncFile(objUserPartialFileDeleteEntity);

            return objUserPartialFileDeleteResponse;
        }
        #endregion

        #region "Login"
        /// <summary>
        /// For Login
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse TestLoginCheck(UserMasterEntity objUserMasterEntity)
        {
            LoginService objLoginService = new LoginService();
            LoginResponse objLoginResponse = objLoginService.TestLoginCheck(objUserMasterEntity);

            if (string.IsNullOrEmpty(objLoginResponse.ErrorMsg) && string.IsNullOrEmpty(objLoginResponse.lastSyncUTCDate))
                objLoginResponse.lastSyncUTCDate = DateTime.UtcNow.ToString(Common.StatusErrorResponses.ResponseDateFormat);

            if (string.IsNullOrEmpty(objLoginResponse.lastSyncUTCDate) && !string.IsNullOrWhiteSpace(objUserMasterEntity.UpdateDate))
                objLoginResponse.lastSyncUTCDate = objUserMasterEntity.UpdateDate;

            return objLoginResponse;
        }


        /// <summary>
        /// For Login
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse LoginCheck(UserMasterEntity objUserMasterEntity)
        {
            LoginService objLoginService = new LoginService();
            LoginResponse objLoginResponse = objLoginService.LoginCheck(objUserMasterEntity);

            if (string.IsNullOrEmpty(objLoginResponse.ErrorMsg) && string.IsNullOrEmpty(objLoginResponse.lastSyncUTCDate))
                objLoginResponse.lastSyncUTCDate = DateTime.UtcNow.ToString(Common.StatusErrorResponses.ResponseDateFormat);

            if (string.IsNullOrEmpty(objLoginResponse.lastSyncUTCDate) && !string.IsNullOrWhiteSpace(objUserMasterEntity.UpdateDate))
                objLoginResponse.lastSyncUTCDate = objUserMasterEntity.UpdateDate;

            return objLoginResponse;
        }
        #endregion

        #region "Forgot Password"
        /// <summary>
        /// Forgot Password
        /// </summary>
        /// <param name="objUserMasterEntity"></param>
        /// <returns></returns>
        public LoginResponse ForgotPassword(UserMasterEntity objUserMasterEntity)
        {
            LoginService objLoginService = new LoginService();
            bool result = false;

            LoginResponse objLoginResponse = objLoginService.ForgotPassword(objUserMasterEntity);
            if (objLoginResponse.ResponseStatus == Common.StatusErrorResponses.ResponseStatus200)
            {
                string strContent = Common.Library.GetTemplate(HttpContext.Current.Server.MapPath("~/Templates/ForgotPassword.htm"));
                strContent = strContent.Replace("$$name$$", Common.Library.ConvertToTitleCase(objUserMasterEntity.FirstName) + " " + Common.Library.ConvertToTitleCase(objUserMasterEntity.LastName));
                strContent = strContent.Replace("$$username$$", objUserMasterEntity.UserName);
                strContent = strContent.Replace("$$password$$", objUserMasterEntity.PIN);
                //Common.Library.SendEmail(objUserMasterEntity.EmailID, Common.Library.GetConfigValue("emailfrom"), "DRL - Forgot Password", strContent,null);

                if (!string.IsNullOrEmpty(Common.Library.GetSafeText(Convert.ToString(objUserMasterEntity.EmailID))))
                {
                    result = Common.Library.SendEmail(objUserMasterEntity.EmailID, "DRL - Forgot Password", strContent, null);


                }
            }
            return objLoginResponse;
        }
        #endregion
        #endregion

        #region Sync Check
        public UserSyncResponse CheckUserSynced(UserMasterEntity objUserMasterEntity)
        {
            UserSyncResponse Result = new LoginService().CheckUserSynced(objUserMasterEntity);
            return Result;
        }
        #endregion

        #region "Product Catalog Screen"

        #region "Get Category"
        /// <summary>
        /// Get Category
        /// </summary>
        /// <param name="objCategoryMasterEntity"></param>
        /// <returns></returns>
        public ProductCatalogResponse GetCategory(CategoryUserMasterEntity objCategoryMasterEntity)
        {
            ProductCatalogServices objProductCatalogServices = new ProductCatalogServices();
            ProductCatalogResponse objProductCatalogResponse = new ProductCatalogResponse();
            objProductCatalogResponse = objProductCatalogServices.GetCategory(objCategoryMasterEntity);
            return objProductCatalogResponse;
        }
        #endregion

        #region "Get Brands From Category Id"

        /// <summary>
        /// Get Brands
        /// </summary>
        /// <param name="objCategoryMasterEntity"></param>
        /// <returns></returns>
        public ProductCatalogResponse GetBrandsFromCategoryID(CategoryUserMasterEntity objCategoryMasterEntity)
        {
            ProductCatalogServices objProductCatalogServices = new ProductCatalogServices();
            ProductCatalogResponse objProductCatalogResponse = new ProductCatalogResponse();
            objProductCatalogResponse = objProductCatalogServices.GetBrandsFromCategoryID(objCategoryMasterEntity);
            return objProductCatalogResponse;
        }
        #endregion

        #region "Get Styles From Brand Id"

        /// <summary>
        /// Get Styles
        /// </summary>
        /// <param name="objStyleMasterEntity"></param>
        /// <returns></returns>
        public ProductCatalogResponse GetStylesFromBrandID(BrandStyleMasterEntity objStyleMasterEntity)
        {
            ProductCatalogServices objProductCatalogServices = new ProductCatalogServices();
            ProductCatalogResponse objProductCatalogResponse = new ProductCatalogResponse();
            objProductCatalogResponse = objProductCatalogServices.GetStylesFromBrandID(objStyleMasterEntity);
            return objProductCatalogResponse;
        }
        #endregion

        #region "Get Products"

        public ProductResponse GetProducts(ProductUserMasterEntity objProductUserMasterEntity)
        {
            ProductResponse objProducrResponse = new ProductResponse();
            ProductService objProductService = new ProductService();
            objProducrResponse = objProductService.GetProducts(objProductUserMasterEntity);
            return objProducrResponse;

        }
        #endregion

        public ProductDocsResponse GetNewProductsSRC(UserMasterEntity objUserMasterEntity)
        {
            ProductDocsResponse objProductDocsResponse = new ProductDocsResponse();
            ProductService objProductService = new ProductService();
            objProductDocsResponse = objProductService.GetNewProductDocuments(objUserMasterEntity);
            return objProductDocsResponse;
        }

        #region "Get Product Details"
        public ProductResponse GetProductDetails(ProductUserMasterEntity objProductUserMasterEntity)
        {
            ProductResponse objProducrResponse = new ProductResponse();
            ProductService objProductService = new ProductService();
            objProducrResponse = objProductService.GetProductsDetails(objProductUserMasterEntity);
            return objProducrResponse;

        }

        #endregion


        #region "Email Product Details"
        public ProductResponse SendProductEmails(ProductUserMasterEntity objProductUserMasterEntity)
        {
            ProductResponse objProducrResponse = new ProductResponse();
            ProductService objProductService = new ProductService();
            objProducrResponse = objProductService.SendProductEmail(objProductUserMasterEntity);

            if (objProducrResponse.ResponseStatus == Common.StatusErrorResponses.ResponseStatus200.ToString())
            {
                string strContent = Common.Library.GetTemplate(HttpContext.Current.Server.MapPath("~/Templates/ProductEmail.htm"));
                strContent = strContent.Replace("$$productid$$", Convert.ToString(objProducrResponse.lstProducts[0].ProductID));
                strContent = strContent.Replace("$$productname$$", Convert.ToString(objProducrResponse.lstProducts[0].ProductName));
                strContent = strContent.Replace("$$productdescription$$", Convert.ToString(objProducrResponse.lstProducts[0].Description));

                //string strPath = HttpContext.Current.Server.MapPath("~/Content/");
                //if (!string.IsNullOrEmpty(Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.CustomerEmailIds))))
                //{   
                //    System.Net.Mail.Attachment[] objAttachment = new System.Net.Mail.Attachment();

                //    if (!string.IsNullOrEmpty(objProductUserMasterEntity.FactSheetImageOrPDFName))
                //    {   
                //        MailAttachment attach = new MailAttachment(HttpContext.Current.Server.MapPath(strPath + "Product/" + objProductUserMasterEntity.FactSheetImageOrPDFName));

                //    }
                //}

                Common.Library.SendEmail(Common.Library.GetSafeText(Convert.ToString(objProductUserMasterEntity.CustomerEmailIds)), "DRL - Product Details", strContent, null);
                objProducrResponse.lstProducts = null;
                objProducrResponse.lstProductsAddDocs = null;
            }

            return objProducrResponse;

        }

        #endregion

        #endregion

        #region "Get Content of File"
        public FileStreamOperationResponse GetFileContent(FileStreamOperationResponse objIn)
        {
            FileStreamOperationServices objFileServices = new FileStreamOperationServices();
            FileStreamOperationResponse objResponse = new FileStreamOperationResponse();
            objResponse = objFileServices.GetFile(objIn);
            return objResponse;
        }
        #endregion

        #region "Add/Edit Customer"
        public CustomerResponse AddEditCustomer(CustomerUserMasterEntity objCustomerMasterEntity)
        {
            CustomerServices objCustomerServices = new CustomerServices();
            CustomerResponse objCustomerResponse = new CustomerResponse();
            objCustomerResponse = objCustomerServices.AddEditCustomer(objCustomerMasterEntity);
            return objCustomerResponse;
        }
        #endregion

        #region "Add/Edit Contact"
        public ContactResponse AddEditContact(ContactUserMasterEntity objContactMasterEntity)
        {
            ContactServices objContactServices = new ContactServices();
            ContactResponse objContactResponse = new ContactResponse();
            objContactResponse = objContactServices.AddEditContact(objContactMasterEntity);
            return objContactResponse;
        }
        #endregion

        #region "Get Customer"
        public CustomerResponse GetCustomer(GetCustomerUserMasterEntity objCustomerMasterEntity)
        {
            CustomerServices objCustomerServices = new CustomerServices();
            CustomerResponse objCustomerResponse = new CustomerResponse();
            objCustomerResponse = objCustomerServices.GetCustomer(objCustomerMasterEntity, DateTime.UtcNow);
            return objCustomerResponse;
        }
        #endregion

        #region "Add Customer Document"
        public CustomerResponse AddCustomerDocument(GetCustomerUserMasterEntity objCustomerMasterEntity)
        {
            CustomerServices objCustomerServices = new CustomerServices();
            CustomerResponse objCustomerResponse = new CustomerResponse();
            objCustomerResponse = objCustomerServices.AddCustomerDocument(objCustomerMasterEntity);
            return objCustomerResponse;
        }
        #endregion

        #region "Delete Customer Document"
        public CustomerDeleteDocumentEntity DeleteCustomerDocument(CustomerDeleteDocumentEntity objCustomerMasterEntity)
        {
            CustomerServices objCustomerServices = new CustomerServices();
            CustomerDeleteDocumentEntity objCustomerResponse = new CustomerDeleteDocumentEntity();
            objCustomerResponse = objCustomerServices.Deletecustomerdocument(objCustomerMasterEntity);
            return objCustomerResponse;
        }
        #endregion

        #region "Add Order"
        public OrderResponse AddOrder(GetOrderMasterEntity objOrderMasterEntity)
        {

            OrderServices objOrderServices = new OrderServices();
            OrderResponse objOrderResponse = new OrderResponse();
            objOrderResponse = objOrderServices.AddOrder(objOrderMasterEntity);
            return objOrderResponse;
        }
        #endregion

        #region "Add Call Activity"
        public CallActivityResponse AddCallActivity(CallActivityRequest objCallActivity)
        {
            CallActivityServices objCallActivityServices = new CallActivityServices();
            CallActivityResponse objCallResponse = new CallActivityResponse();
            objCallResponse = objCallActivityServices.AddCallActivity(objCallActivity);
            return objCallResponse;
        }
        #endregion

        #region "Change Pin"
        public UserResponse ChangePin(UserMasterEntity objUserMasterEntity)
        {
            UserServices objUserServices = new UserServices();
            UserResponse objUserResponse = new UserResponse();
            objUserResponse = objUserServices.ChangePIN(objUserMasterEntity);
            return objUserResponse;
        }
        #endregion

        #region "Write File"
        public FileStreamOperationResponse WriteFile(FileStreamOperationResponse objIn)
        {
            FileStreamOperationServices objFileServices = new FileStreamOperationServices();
            FileStreamOperationResponse objResponse = new FileStreamOperationResponse();
            objResponse = objFileServices.WriteFile(objIn);
            return objResponse;
        }
        #endregion

        #region "Add User Tax-Statement"
        public UserTaxStatementResponse AddUserTaxStatement(GetUserTaxStatementEntity objUserTaxStatementEntity)
        {
            UserTaxStatementResponse objResponse = new UserTaxStatementResponse();
            UserServices objservice = new UserServices();
            objResponse = objservice.AddUserTaxStatement(objUserTaxStatementEntity);
            return objResponse;
        }
        #endregion

        #region "Add Route"
        public ScheduleRouteResponse AddRoute(ScheduleRouteRequest objScheduleRouteRequest)
        {
            RouteServices objRouteServices = new RouteServices();
            ScheduleRouteResponse objScheduleRouteResponse = new ScheduleRouteResponse();
            objScheduleRouteResponse = objRouteServices.AddRoute(objScheduleRouteRequest);
            return objScheduleRouteResponse;
        }
        #endregion

        #region "Multipart File Download"
        public Stream MultipartFileDownLoad(FileStreamOperationMultipartRequest objIn)
        {
            Stream fs = null;
            try
            {
                if (objIn.FileType == (int)Library.FileType.Product)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/Product") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/Product") + "/" + objIn.FileName, FileMode.Open);
                    }
                }
                else if (objIn.FileType == (int)Library.FileType.Customer)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/Customer") + "/" + objIn.FileName))
                    {
                        //objFile.FileByteStream = Convert.ToBase64String(File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Content/Customer") + "/" + objIN.FileName));

                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/Customer") + "/" + objIn.FileName, FileMode.Open);
                    }
                }
                else if (objIn.FileType == (int)Library.FileType.SalesDocument)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/SalesDocument") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/SalesDocument") + "/" + objIn.FileName, FileMode.Open);
                    }

                }
                //added by ak
                // Added by AK on 22 July 2021. This change is intended to use the multipart download for all the documents types for UWP.
                //    Category = 4,
                //BrandStyle = 5,
                //Signature = 6,
                //CallActivity = 7,

                else if (objIn.FileType == (int)Library.FileType.Category)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/Category") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/Category") + "/" + objIn.FileName, FileMode.Open);
                    }

                }

                else if (objIn.FileType == (int)Library.FileType.BrandStyle)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/BrandStyle") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/BrandStyle") + "/" + objIn.FileName, FileMode.Open);
                    }

                }

                else if (objIn.FileType == (int)Library.FileType.CallActivity)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/CallActivity") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/CallActivity") + "/" + objIn.FileName, FileMode.Open);
                    }

                }

                else if (objIn.FileType == (int)Library.FileType.Signature)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/Signature") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/Signature") + "/" + objIn.FileName, FileMode.Open);
                    }

                }

                else if (objIn.FileType == (int)Library.FileType.Sqllite)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/UserFiles") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/UserFiles") + "/" + objIn.FileName, FileMode.Open);
                    }

                }

                else if (objIn.FileType == (int)Library.FileType.CustomerZip)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/CustomerZip") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/CustomerZip") + "/" + objIn.FileName, FileMode.Open);
                    }

                }

                else if (objIn.FileType == (int)Library.FileType.SignatureZip)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/SignatureZip") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/SignatureZip") + "/" + objIn.FileName, FileMode.Open);
                    }

                }

                else if (objIn.FileType == (int)Library.FileType.SRCZIP)
                {
                    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Content/SRCZIP") + "/" + objIn.FileName))
                    {
                        fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("~/Content/SRCZIP") + "/" + objIn.FileName, FileMode.Open);
                    }

                }

                //end
                return fs;
            }
            catch (Exception ex)
            {
                fs = null;
                return fs;

            }
            finally
            {
                //fs.Close();
                //fs.Dispose();
            }
        }
        #endregion

        #region "Add Customer Product"
        public CustomerProductResponse AddCustomerProduct(CustomerProductRequest objCustomerProductRequest)
        {
            OrderServices objOrderServices = new OrderServices();
            CustomerProductResponse objCustomerProductResponse = objOrderServices.AddCustomerProduct(objCustomerProductRequest);
            return objCustomerProductResponse;
        }
        #endregion

        #region "Multipart File Upload"

        //Code commented by AK due to the metadata load issue. Add new method with stream parameter
        //public FileStreamOperationResponse MultipartFileUpload(string username, string pin, string versionnumber, string filename, Stream stream)
        //{
        //    FileStreamOperationServices objFileServices = new FileStreamOperationServices();
        //    FileStreamOperationResponse objResponse = new FileStreamOperationResponse();
        //    try
        //    {
        //        MultipartParser parser = new MultipartParser(stream);
        //        if (parser.Success)
        //        {
        //            objResponse = objFileServices.MultipartFileUpload(username, pin, versionnumber, filename, parser.FileContents);
        //        }
        //        else
        //        {
        //            objResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg;
        //            objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        objResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
        //        objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
        //    }
        //    return objResponse;
        // new code added
        public FileStreamOperationResponse MultipartFileUpload(Stream stream)
        {
            string username = "";
            string pin = "";
            string versionnumber = "";
            string filename = "";
            FileStreamOperationServices objFileServices = new FileStreamOperationServices();
            FileStreamOperationResponse objResponse = new FileStreamOperationResponse();
            try
            {
                MultipartParser parser = new MultipartParser(stream);
                if (parser.Success)
                {
                    objResponse = objFileServices.MultipartFileUpload(username, pin, versionnumber, filename, parser.FileContents);
                }
                else
                {
                    objResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg;
                    objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                }
            }
            catch (Exception ex)
            {
                objResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                objResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
            }
            return objResponse;

            //DataLayer.MultipartParser parser = new DataLayer.MultipartParser(stream);
            //if (parser.Success)
            //{
            //    FileStreamOperationServices objFileServices = new FileStreamOperationServices();
            //    FileStreamOperationResponse objResponse = new FileStreamOperationResponse();
            //    objResponse = objFileServices.WriteFileMultipart(parser);
            //    return objResponse;

            //    // Save the file
            //    // SaveFile(parser.Filename, parser.ContentType, parser.FileContents);
            //    // File.WriteAllBytes(@"d:\\123d.txt", parser.FileContents);
            //}
            //else
            //{
            //    FileStreamOperationResponse objFile = new FileStreamOperationResponse();
            //    objFile.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg;
            //    objFile.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
            //    return objFile;
            //    //throw new WebException(System.Net.HttpStatusCode.UnsupportedMediaType, "The posted file was not recognised.");
            //}

        }
        #endregion

        #region "Delete Call Activity"
        public CallActivityResponse DeleteCallActivity(CallActivityRequest objCallActivityRequest)
        {
            CallActivityServices objCallActivityServices = new CallActivityServices();
            CallActivityResponse objCallResponse = new CallActivityResponse();
            objCallResponse = objCallActivityServices.DeleteCallActivity(objCallActivityRequest);
            return objCallResponse;

        }
        #endregion

        #region "Delete Routes"
        public ScheduleRouteResponse DeleteRoute(ScheduleRouteRequest objScheduleRouteRequest)
        {
            RouteServices objRouteServices = new RouteServices();
            ScheduleRouteResponse objScheduleRouteResponse = new ScheduleRouteResponse();
            objScheduleRouteResponse = objRouteServices.DeleteRoute(objScheduleRouteRequest);
            return objScheduleRouteResponse;
        }
        #endregion

        #region "Delete Customer Product"
        public CustomerProductResponse DeleteCustomerProduct(CustomerProductRequest objCustomerProductRequest)
        {
            CustomerServices objCustomerServices = new CustomerServices();
            CustomerProductResponse objCustomerProductResponse = new CustomerProductResponse();
            objCustomerProductResponse = objCustomerServices.DeleteCustomerProduct(objCustomerProductRequest);

            return objCustomerProductResponse;

        }
        #endregion

        //public List<SugarOrder> SugarOrder()
        //{
        //    OrderServices objOrderServices = new OrderServices();
        //    List<SugarOrder> lstSugarOrder = new List<SugarOrder>();
        //    lstSugarOrder = objOrderServices.GetSugarOrder();
        //    return lstSugarOrder;
        //}

        //public FileStreamOperationResponse MultipartFileDownLoad(FileStreamOperationResponse objIn)
        //{
        //    //Stream fs = new FileStream(@"d:\\123d.txt", FileMode.Open);
        //    //return fs;
        //    FileStreamOperationServices objFileServices = new FileStreamOperationServices();
        //    FileStreamOperationResponse objResponse = new FileStreamOperationResponse();
        //    objResponse = objFileServices.GetFileMultiparser(objIn);
        //    return objResponse;
        //}


        //#region "Customer Delete Document"

        //public CustomerDeleteDocumentEntity DeleteCustomerDocument(CustomerDeleteDocumentEntity objCustomerUserMasterEntity)
        //{
        //    CustomerServices objCustomerServices = new CustomerServices();
        //    CustomerDeleteDocumentEntity objResponse = objCustomerServices.DeleteCustomerDocument(objCustomerUserMasterEntity);
        //    return objResponse;
        //}
        //#endregion

        #region NearByCustomer
        public NearByCustomerResponse NearByCustomer(NearByCustomerRequest objUserMasterEntity)
        {
            CustomerServices objCustomerServices = new CustomerServices();
            Int64 UserId = 0;
            float Latitude, Longitude = 0;
            Int32 Distance = 0;

            Int64.TryParse(objUserMasterEntity.UserId, out UserId);
            float.TryParse(objUserMasterEntity.longitude, out Longitude);
            float.TryParse(objUserMasterEntity.latitude, out Latitude);
            Int32.TryParse(objUserMasterEntity.distance, out Distance);

            return objCustomerServices.NearByCustomer(Latitude, Longitude, Distance, UserId);
        }
        #endregion

        #region Send Email Order Details

        public OrderHistoryEmailResponse AddOrderHistoryEmail(GetOrderHistoryEmailEntity objOrderHistoryEmailEntity)
        {
            OrderHistoryEmailResponse objOrderHistoryEmailResponse = new OrderHistoryEmailResponse();
            OrderServices objOrderService = new OrderServices();
            objOrderHistoryEmailResponse = objOrderService.AddOrderHistoryEmail(objOrderHistoryEmailEntity);
            return objOrderHistoryEmailResponse;
        }

        #endregion

        #region "Customer Distributors"

        public CustomerDistributorResponse AddCustomerDistributor(GetCustomerDistributorEntity objCustomerDistributorEntity)
        {
            CustomerDistributorResponse objResponse = new CustomerDistributorResponse();
            OrderServices objservice = new OrderServices();
            objResponse = objservice.AddCustomerDistributor(objCustomerDistributorEntity);
            return objResponse;
        }
        #endregion

        #region Get Rack and PopItems for Version 7.2
        public LoginResponse GetRackPopItem(UserMasterEntity objUserMasterEntity)
        {
            LoginService objLoginService = new LoginService();
            LoginResponse objLoginResponse = objLoginService.GetRackPopItem(objUserMasterEntity);

            if (string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
                objLoginResponse.lastSyncUTCDate = DateTime.UtcNow.ToString(Common.StatusErrorResponses.ResponseDateFormat);

            if (!string.IsNullOrEmpty(objLoginResponse.ErrorMsg))
                objLoginResponse.lastSyncUTCDate = string.Empty;

            return objLoginResponse;
        }

        //public FileStreamOperationResponse MultipartFileUpload(string username, string pin, string versionnumber, string filename, Stream stream)
        //{
        //    throw new NotImplementedException();
        //}
        #endregion

        #region "Get Authorization Code"
        public AuthorizationCodeResponse GetAuthorizationCode(AuthorizationCodeEntity objAuthorizationCode)
        {
            LoginService objLoginService = new LoginService();
            AuthorizationCodeResponse authorizationCodeResponse = new AuthorizationCodeResponse();
            authorizationCodeResponse = objLoginService.GetAuthorizationCode(objAuthorizationCode);
            if (authorizationCodeResponse.ErrorMsg != string.Empty)
            {
                string request = objAuthorizationCode == null ? "" : new JavaScriptSerializer().Serialize(objAuthorizationCode);
                string response = authorizationCodeResponse == null ? "" : new JavaScriptSerializer().Serialize(authorizationCodeResponse);

                _log.Error(Convert.ToString(HttpContext.Current.Request.Url));
                _log.Info("Request :" + request);
                _log.Error("Response : " + response);
            }
            return authorizationCodeResponse;
        }
        #endregion

        #region "Get Payment Detail"
        public PaymentDetailResponse GetPaymentDetail(PaymentDetailEntity objPaymentDetail)
        {
            LoginService objLoginService = new LoginService();
            PaymentDetailResponse paymentDetailResponse = new PaymentDetailResponse();
            paymentDetailResponse = objLoginService.GetPaymentDetail(objPaymentDetail);
            if (paymentDetailResponse.ErrorMsg != string.Empty)
            {
                string request = objPaymentDetail == null ? "" : new JavaScriptSerializer().Serialize(objPaymentDetail);
                string response = paymentDetailResponse == null ? "" : new JavaScriptSerializer().Serialize(paymentDetailResponse);

                _log.Error(Convert.ToString(HttpContext.Current.Request.Url));
                _log.Info("Request :" + request);
                _log.Error("Response : " + response);
            }
            return paymentDetailResponse;
        }
        #endregion

        #region "Add/Edit Favorite"
        public FavoriteResponse AddEditFavorite(List<FavoriterEntity> objFavoriteEntity)
        {
            ProductService objProductServices = new ProductService();
            FavoriteResponse objFavoriteResponse = new FavoriteResponse();
            objFavoriteResponse = objProductServices.AddEditFavorite(objFavoriteEntity);
            return objFavoriteResponse;
        }
        #endregion
    }
}
