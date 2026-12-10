using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Common;
using DataLayer.ResponseModel;
using Newtonsoft.Json;
using System.Configuration;
using DataLayer.Services;
using DataLayer.Model;
using DataLayer.MetaData;
using System.Data.Entity;

using DataLayer;
using System.IO.Compression;
using System.Data.Entity.Core.Objects;
using System.Data.SQLite;
using System.Data;
using System.Text;



namespace CRMApplication
{
    public partial class CRMFunction : System.Web.UI.Page
    {

        public string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
        public string strTokenMethodName = ConfigurationManager.AppSettings["LoginMethod"];
        public string strMainServicePath = @"D:\Projects\DRL\DRL\DRLService\";
        string strMainPath = @"D:\Projects\DRL\DRL\DRLService\Content\UserFiles\";

        string url = string.Empty;
        string oauth_token = string.Empty;

        public bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        private string LoadHttpPageWithBasicAuthentication(string url, string username, string password)
        {
            Uri myUri = new Uri(url);
            WebRequest myWebRequest = HttpWebRequest.Create(myUri);
            HttpWebRequest myHttpWebRequest = (HttpWebRequest)myWebRequest;
            NetworkCredential myNetworkCredential = new NetworkCredential(username, password);
            ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
            CredentialCache myCredentialCache = new CredentialCache();
            myCredentialCache.Add(myUri, "Basic", myNetworkCredential);
            myHttpWebRequest.PreAuthenticate = true;
            myHttpWebRequest.Credentials = myCredentialCache;
            WebResponse myWebResponse = myWebRequest.GetResponse();
            Stream responseStream = myWebResponse.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(responseStream, Encoding.Default);
            string pageContent = myStreamReader.ReadToEnd();
            responseStream.Close();
            myWebResponse.Close();
            return pageContent;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            
           // double subTotal = 1.2300;
           // string s  = string.Format("{0:0.00}", subTotal);
           // string s = string.Format("{0:N2}", subTotal);
            //LoadHttpPageWithBasicAuthentication("https://fc2468zqr5.drl-ent.com:17980/drlserviceapi.svc/ServiceCheck", @"drlisolated/softweb", "SugarDev2015!!");
           //MakeDBFiles();
        }

        public void MakeDBFiles()
        {
            UserServices objUserServices = new UserServices();
            List<UserMaster> lstUsers = objUserServices.GetUsers();

            DateTime dtStartDate = new DateTime(1900, 1, 1);

            foreach (UserMaster objUserMaster in lstUsers)
            {
                //IPadDBServices objIPADDBServices = new IPadDBServices();
                //objIPADDBServices.MakDBFile(objUserMaster, dtStartDate);
            }
        
        }

        public void DeleteFiles()
        {
            DirectoryInfo d = new DirectoryInfo(strMainPath);//Assuming Test is your Folder
            FileInfo[] Files = d.GetFiles("*.sqlite"); //Getting Text files
            string str = "";
            foreach (FileInfo file in Files)
            {
                if (!file.Name.ToLower().Contains("blank") && file.LastAccessTime < DateTime.Now.AddMinutes(-30))
                {
                    System.IO.File.Delete(strMainPath + file.Name);
                }
            }
        
        }

        public void MakeUserWiseDBFiles()
        {
        /*    
            UserServices objUserServices = new UserServices();
            List<UserMaster> lstUsers = objUserServices.GetUsers();

            DateTime dtStartDate = new DateTime(1900, 1, 1);
            foreach (UserMaster objUserMaster in lstUsers)
            {

                string subPath = @"Content\UserFiles\"; // your code goes here
                //objLoginResponse.lastSyncUTCDate = DateTime.UtcNow.ToString(Common.StatusErrorResponses.ResponseDateFormat);

                #region "User Master"


                List<UserMasterEntity> lstUsersLogin = objUserServices.GetUsersForLogin(objUserMaster, dtStartDate);

                //insert in DB




                #endregion

                #region "Categories"

                CategoryServices objCategoryServices = new CategoryServices();
                List<CategoryMasterEntity> lstCats = objCategoryServices.GetCategoryLogin(objUserMaster,dtStartDate);
                //insert in DB
                #endregion


                #region "Get Brands"

                BrandStyleService objBrandStyleServices = new BrandStyleService();
                List<BrandMasterEntity> lstBrands = objBrandStyleServices.GetBrandsLogin(objUserMaster, dtStartDate);
                //insert in DB
                #endregion

                #region "Get Styles"

                List<BrandMasterEntity> lstStyles = objBrandStyleServices.GetStylesLogin(objUserMaster, dtStartDate);
                //insert in DB

                #endregion

                #region "Get Products"

                ProductService objProductService = new ProductService();
                List<ProductMasterEntity> lstProducts = objProductService.GetProductsLogin(objUserMaster, dtStartDate);
                //insert in DB

                #endregion

                #region "Get Products Documents"
                List<ProductDocumentConcateEntity> lstProductDocuments = objProductService.GetProductDocumentsLogin(objUserMaster, dtStartDate);
                //insert in DB
                #endregion

                #region "Category Products"
                List<CategoryProductEntity> lstCategoryProduct = new List<CategoryProductEntity>();
                //objLoginResponse.lstProductCategory = lstCategoryProduct;
                #endregion

                #region "Get Roles"
                List<RoleMasterEntity> lstRoles = objUserServices.GetUsersRolesForLogin(objUserMaster, dtStartDate);
                //insert in DB
                

                #endregion

                #region "Record  Resource Type"

                List<RecordResourceTypeEntity> lstRecordResourceType = objUserServices.GetRecordResourceTypeForLogin(objUserMaster, dtStartDate);
                //insert in DB
                


                #endregion

                #region "State Master"

                List<StateMasterEntity> lstStates = objUserServices.GetStatesLogin(objUserMaster, dtStartDate);
                //insert in DB
             
                #endregion

                #region "City Master"

                List<CityMasterEntity> lstCity = objUserServices.GetCityLogin(objUserMaster, dtStartDate);
                //insert in DB
                #endregion

                #region "Get Zones"
                List<ZoneMasterEntity> lstZone = objUserServices.GetZoneLogin(objUserMaster, dtStartDate);
                //insert in DB
               
                #endregion

                #region "Get Regions"

                List<RegionMasterEntity> lstRegions = objUserServices.GetRegionLogin(objUserMaster, dtStartDate);
                //insert in DB

                #endregion

                #region "Territory Master"

                List<TerritoryMasterEntity> lstTerritory = objUserServices.GetTerritoryLogin(objUserMaster, dtStartDate);
                //insert in DB
              
                #endregion
                
                #region "Customers"
                CustomerServices objCustomerServices = new CustomerServices();
                List<CustomerMasterEntity> lstCustomers = objCustomerServices.GetCustomerLogin(objUserMaster, dtStartDate);
                //insert in DB
                #endregion

                #region "Customer Additional Document"
                List<CustomerDocumentEntity> CustomerDocs = objCustomerServices.GetCustomerDocLogin(objUserMaster, dtStartDate);
                //insert in DB
                #endregion

                #region "Orders"

                OrderServices objOrderServices = new OrderServices();
                List<OrderMasterEntity> lstOrderMasters = objOrderServices.GetOrdersLogin(objUserMaster, dtStartDate);
                //insert in DB
                //objLoginResponse.lstOrders = lstOrderMasters;

                #endregion

                #region "Order Details"
                
                List<OrderDetailsEntity> lstOrderDetails = objOrderServices.GetOrderDetailsLogin(objUserMaster, dtStartDate);
                //insert in DB
                //objLoginResponse.lstOrdersDetails = lstOrderDetails;

                #endregion


                #region "Get Call Activity"
                CallActivityServices objCallActivityServices = new CallActivityServices();
                List<CallActivityEntity> lstCallActivity = objCallActivityServices.GetCallActivityLogin(objUserMaster, dtStartDate);
                //insert in DB

                #endregion

                #region "Schedule Routes"
                RouteServices objRouteServices = new RouteServices();
                List<ScheduleRoutesEntity> lstRoutes = objRouteServices.GetRoutesLogin(objUserMaster, dtStartDate);
                //insert in DB
                #endregion

                #region "Route Station"
                List<RouteStationEntity> lstSubRoutes = objRouteServices.GetSubRoutesLogin(objUserMaster, dtStartDate);
                //insert in DB
                #endregion

                #region "Customer Product"
                List<CustomerProductEntity> lstCustomerProducts = objCustomerServices.GetCustomerProductsLogin(objUserMaster, dtStartDate);
                //insert in DB
                
                #endregion

                # region "Supply Chain"
                List<SupplyChainEntity> lstSupplyChain = objCustomerServices.GetSupplyChainLogin(objUserMaster, dtStartDate);
                //insert in DB
                #endregion

                # region "Account Classification"
                List<AccountClassificationTypeMasterEntity>  lstAccountClassification = objCustomerServices.GetAccountClassificationLogin(objUserMaster, dtStartDate);
               //insert in DB
                //objLoginResponse.lstAccountClassificationTypeMaster = lstAccountClassificationTypeMaster;
                #endregion

                #region "Distributer"
                List<DistributerEntity> lstDistributer = new List<DistributerEntity>();
                //objLoginResponse.lstDistributer = lstDistributer;
                #endregion

            }
            */
        }

        public void CreateDownFilesUserWise()
        {
            UserServices objUserServices = new UserServices();
            List<UserMaster> lstUsers = objUserServices.GetUsers();

            foreach (UserMaster objUserMaster in lstUsers)
            {

                //Create User Directrory - if not exists
                string subPath = @"Content\UserFiles\"; // your code goes here
                bool exists = System.IO.Directory.Exists(strMainServicePath + subPath + objUserMaster.UserID);

                if (!exists)
                    System.IO.Directory.CreateDirectory(strMainServicePath + subPath + objUserMaster.UserID);

                exists = System.IO.Directory.Exists(strMainServicePath + subPath + objUserMaster.UserID + @"\Customer");

                if (!exists)
                    System.IO.Directory.CreateDirectory(strMainServicePath + subPath + objUserMaster.UserID + @"\Customer");

                exists = System.IO.Directory.Exists(strMainServicePath + subPath + objUserMaster.UserID + @"\BrandStyle");

                if (!exists)
                    System.IO.Directory.CreateDirectory(strMainServicePath + subPath + objUserMaster.UserID + @"\BrandStyle");

                exists = System.IO.Directory.Exists(strMainServicePath + subPath + objUserMaster.UserID + @"\Category");

                if (!exists)
                    System.IO.Directory.CreateDirectory(strMainServicePath + subPath + objUserMaster.UserID + @"\Category");


                exists = System.IO.Directory.Exists(strMainServicePath + subPath + objUserMaster.UserID + @"\SalesDocument");

                if (!exists)
                    System.IO.Directory.CreateDirectory(strMainServicePath + subPath + objUserMaster.UserID + @"\SalesDocument");



                exists = System.IO.Directory.Exists(strMainServicePath + subPath + objUserMaster.UserID + @"\Product");

                if (!exists)
                    System.IO.Directory.CreateDirectory(strMainServicePath + subPath + objUserMaster.UserID + @"\Product");


                DateTime dt = new DateTime();
                dt = new DateTime(1900, 1, 1);


                #region "Category"
                CategoryServices objCategoryService = new CategoryServices();
                List<CategoryMaster> lstCat = new List<CategoryMaster>();
                lstCat = objCategoryService.GetCategory();


                if (lstCat != null && lstCat.Count > 0)
                {
                    string strCustomrDocumentPath = strMainServicePath + @"Content\Category\";
                    foreach (CategoryMaster objCategoryMaster in lstCat)
                    {

                        if (!string.IsNullOrEmpty(objCategoryMaster.ImageFilePath))
                        {
                            try
                            {
                                if (objCategoryMaster.ImageFilePath.Contains("/"))
                                    System.IO.File.Copy(strCustomrDocumentPath + objCategoryMaster.ImageFilePath.Substring(objCategoryMaster.ImageFilePath.LastIndexOf("/") + 1), strMainServicePath + subPath + objUserMaster.UserID + @"\Category\" + objCategoryMaster.ImageFilePath.Substring(objCategoryMaster.ImageFilePath.LastIndexOf("/") + 1), true);
                            }
                            catch
                            {

                            }
                        }
                    }
                }
                #endregion


                #region "Brand Style"

                BrandStyleService objBrandStyleService = new BrandStyleService();
                List<BrandStyleMaster> lstBrands = new List<BrandStyleMaster>();
                lstBrands = objBrandStyleService.GetBrands();


                if (lstBrands != null && lstBrands.Count > 0)
                {
                    string strCustomrDocumentPath = strMainServicePath + @"Content\BrandStyle\";
                    foreach (BrandStyleMaster objBrandStyleMaster in lstBrands)
                    {

                        if (!string.IsNullOrEmpty(objBrandStyleMaster.ImageFilePath))
                        {
                            try
                            {
                                if (objBrandStyleMaster.ImageFilePath.Contains("/"))
                                    System.IO.File.Copy(strCustomrDocumentPath + objBrandStyleMaster.ImageFilePath.Substring(objBrandStyleMaster.ImageFilePath.LastIndexOf("/") + 1), strMainServicePath + subPath + objUserMaster.UserID + @"\BrandStyle\" + objBrandStyleMaster.ImageFilePath.Substring(objBrandStyleMaster.ImageFilePath.LastIndexOf("/") + 1), true);
                            }
                            catch
                            {

                            }
                        }
                    }
                }

                #endregion
                /*

                #region "Product Additiitional Document"
                ProductAdditionalDocumentService objProductAdditionalDocumentService = new ProductAdditionalDocumentService();
                List<ProductDocumentConcateEntity> lstProductDocument = new List<ProductDocumentConcateEntity>();
                lstProductDocument = objProductAdditionalDocumentService.GetProductAdditionalDocument(objUserMaster.TerritoryID, dt);


                if (lstProductDocument != null && lstProductDocument.Count > 0)
                {

                    foreach (ProductDocumentConcateEntity objProductDocumentConcateEntity in lstProductDocument)
                    {
                        string[] strDocumentArray = objProductDocumentConcateEntity.DocumentFileName.Split('|');

                        foreach (string strFile in strDocumentArray)
                        {
                            if (!string.IsNullOrEmpty(strFile))
                            {
                                try
                                {
                                    //if (strFile.Contains("/") && !strFile.ToLower().Contains("salesdocument"))
                                    //    System.IO.File.Copy(strCustomrDocumentPath + strFile.Substring(strFile.LastIndexOf("/") + 1), strMainServicePath + subPath + objUserMaster.UserID + @"\Product\" + strFile.Substring(strFile.LastIndexOf("/") + 1), true);

                                    if (strFile.ToLower().Contains("product"))
                                    {
                                        string strCustomrDocumentPath = strMainServicePath + @"Content\Product\";
                                        strCustomrDocumentPath = strMainServicePath + @"Content\Product\";
                                        System.IO.File.Copy(strCustomrDocumentPath + strFile.Substring(strFile.LastIndexOf("/") + 1), strMainServicePath + subPath + objUserMaster.UserID + @"\Product\" + strFile.Substring(strFile.LastIndexOf("/") + 1), true);

                                    }

                                    else if (strFile.ToLower().Contains("salesdocument"))
                                    {
                                        string strCustomrDocumentPath = strMainServicePath + @"Content\SalesDocument\";
                                        strCustomrDocumentPath = strMainServicePath + @"Content\SalesDocument\";
                                        System.IO.File.Copy(strCustomrDocumentPath + strFile.Substring(strFile.LastIndexOf("/") + 1), strMainServicePath + subPath + objUserMaster.UserID + @"\SalesDocument\" + strFile.Substring(strFile.LastIndexOf("/") + 1), true);
                                    }

                                }
                                catch
                                {

                                }
                            }
                        }
                    }
                }



                #endregion



                #region "Customer Document"
                CustomerDocumentService objCustomerDocumentServices = new CustomerDocumentService();
                List<CustomerDocumentEntity> lstCustomerDocument = new List<CustomerDocumentEntity>();
                lstCustomerDocument = objCustomerDocumentServices.GetCustomerDocuments(objUserMaster.UserID, dt);


                if (lstCustomerDocument != null && lstCustomerDocument.Count > 0)
                {
                    string strCustomrDocumentPath = strMainServicePath + @"Content\Customer\";
                    foreach (CustomerDocumentEntity objCustomerDocumentEntity in lstCustomerDocument)
                    {
                        string[] strDocumentArray = objCustomerDocumentEntity.CustomerDocumentName.Split('|');
                        string[] blDocumentIsDeleted = objCustomerDocumentEntity.IsDelete.Split('|');
                        int Counter = 0;
                        foreach (string strFile in strDocumentArray)
                        {
                            if (!string.IsNullOrEmpty(strFile))
                            {
                                try
                                {
                                    if (strFile.Contains("/") && Convert.ToString(blDocumentIsDeleted[Counter]).ToLower() == "false")
                                    {
                                        System.IO.File.Copy(strCustomrDocumentPath + strFile.Substring(strFile.LastIndexOf("/") + 1), strMainServicePath + subPath + objUserMaster.UserID + @"\Customer\" + strFile.Substring(strFile.LastIndexOf("/") + 1), true);
                                    }
                                    else if (strFile.Contains("/") && Convert.ToString(blDocumentIsDeleted[Counter]).ToLower() == "true")
                                    {
                                        System.IO.File.Delete(strMainServicePath + subPath + objUserMaster.UserID + @"\Customer\" + strFile.Substring(strFile.LastIndexOf("/") + 1));
                                    }
                                }
                                catch
                                {

                                }
                            }
                            Counter++;
                        }
                    }
                }
                #endregion
                System.IO.File.Delete(strMainServicePath + subPath + objUserMaster.UserID + ".zip");
                ZipFile.CreateFromDirectory(strMainServicePath + subPath + objUserMaster.UserID, strMainServicePath + subPath + objUserMaster.UserID + ".zip", CompressionLevel.Optimal, false);
            */
            }
        }


        #region"Set CRM Token"
        public void SetCRMToken(CRM_TokenRequest objCRM_TokenRequest)
        {

            CRM_TokenResponse objCRMTokenResponse = new CRM_TokenResponse();
            objCRM_TokenRequest.grant_type = CRM_TokenCommon.grant_type;
            objCRM_TokenRequest.client_id = CRM_TokenCommon.client_id;
            objCRM_TokenRequest.client_secret = CRM_TokenCommon.client_secret;
            objCRM_TokenRequest.username = CRM_TokenCommon.username;
            objCRM_TokenRequest.password = CRM_TokenCommon.password;
            objCRM_TokenRequest.platform = CRM_TokenCommon.platform;


        }
        #endregion
        #region "Users Zone Role Territory "
        public void GetUZRTDetails()
        {
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();

            CRM_TokenResponse objCRMTokenResponse = new CRM_TokenResponse();
            CRM_TokenRequest objTokenRequest = new CRM_TokenRequest();
            SetCRMToken(objTokenRequest);

            SugarServiceCall objSugarServiceCall = new SugarServiceCall();
            objCRMTokenResponse = objSugarServiceCall.GetCRMToken(objTokenRequest);

            List<CRM_CustomerRequest> lstCustomerRequest = new List<CRM_CustomerRequest>();
            List<Records> lstCustomerResponse = new List<Records>();
            if (objCRMTokenResponse != null)
            {
                CRM_ZRTResponse objZRTResponse = new CRM_ZRTResponse();
                // Service Number 2 To get User,Zone,Region,Territory data from Sugar.
                //  objZRTResponse = objSugarServiceCall.GetUsersZRTDetails(objCRMTokenResponse);

                //Insert Sugar data into DB.
                //objUZRTService.InsertUTZRDetails(objZRTResponse);


                CRM_CustomerService objservice = new CRM_CustomerService();
                CRM_AccountResponse objAccountResponse = new CRM_AccountResponse();
                // objAccountResponse = objSugarServiceCall.GetAccountIds(objCRMTokenResponse);

                CRM_CustomerResponse objCustomerResponse = new CRM_CustomerResponse();
                //Service No 8 (WS URL) To Get Customer Data From User.
                objCustomerResponse = objservice.GetCustomerAccountIdsByDate(objCRMTokenResponse);

                // Get Customer List by Lastupdatedate.
                lstCustomerRequest = objUZRTService.GetCustomerListForSugar();
                //No USE
                // lstCustomerResponse = objUZRTService.GetSugarCustomerList();
            }
            if (lstCustomerRequest != null && lstCustomerRequest.Count > 0)
            {
                // Service No 15 To post Customermaster (DB) Record into Sugar.
                //objSugarServiceCall.PostCustomerDetailsIntoSugar(objCRMTokenResponse, lstCustomerRequest);
                //objUZRTService.UpdateSugarUpdateDate();

                //No Use
                //  objSugarServiceCall.PostCustomerDetails(objCRMTokenResponse, lstCustomerResponse);


            }

        }
        #endregion
        #region "Route List"

        public void CreateRouteList()
        {
            CRM_RouteListService objRouteservice = new CRM_RouteListService();
            CRM_TokenResponse objCRMTokenResponse = new CRM_TokenResponse();
            CRM_TokenRequest objTokenRequest = new CRM_TokenRequest();
            SetCRMToken(objTokenRequest);

            SugarServiceCall objSugarServiceCall = new SugarServiceCall();
            objCRMTokenResponse = objSugarServiceCall.GetCRMToken(objTokenRequest);

            //// No USE
            // objRouteListResponse = objSugarServiceCall.GetCustomerAccountIdForRoute(objCRMTokenResponse);

            ///Take This

            if (objCRMTokenResponse != null)
            {
                CRM_RouteListRequest objRouteRequest = new CRM_RouteListRequest();
                CRM_RouteListResponse objRouteListResponse = new CRM_RouteListResponse();
                //Record By Date
                // Service No 7(WsURL) to get Sugar record.
                objSugarServiceCall.GetRouteListDataByDate(objCRMTokenResponse);


                //Record By Id
                //objSugarServiceCall.GetSingleRouteListwithRelatedAccounts(objCRMTokenResponse);
                // objSugarServiceCall.GetRouteListwithRelatedAccounts(objTokenRequest);
                // objSugarServiceCall.GetRouteListwithRelatedAccounts(objCRMTokenResponse);

                List<SugarRouteList> lstScheduleRoutes = new List<SugarRouteList>();
                //Get Scheduleroutes list by lastupdated Date.
                lstScheduleRoutes = objRouteservice.GetSugarScheduleRouteList();


                #region "linq"
                //  List<CRM_RouteListRequest> lstScheduleRoutesData = new List<CRM_RouteListRequest>();
                // var data = lstScheduleRoutes.GroupBy(x => new { x.Name, x.route_date, x.Link_Name }).ToDictionary(x => x.Key, y => string.Join(",", y.Select(n => n.SugarCustomerId)));
                //lstScheduleRoutes.GroupBy(x => new { x.RouteID, x.Name, x.route_date, x.Link_Name, x.AssociatedInternalSalesGuy, x.Description }).ToList().ForEach(x =>
                //{
                //    lstScheduleRoutesData.Add(new CRM_RouteListRequest()
                //    {

                //        name = x.Key.Name,
                //        route_date = Convert.ToDateTime(x.Key.route_date),
                //        assigned_user_id = Convert.ToInt64(x.Key.AssociatedInternalSalesGuy).ToString(),
                //        link_name = x.Key.Link_Name,
                //        ids = string.Join(",", x.Select(n => n.SugarCustomerId)),
                //        RouteID = x.Key.RouteID,
                //        description = x.Key.Description

                //    });
                //});
                #endregion


                if (lstScheduleRoutes != null && lstScheduleRoutes.Count > 0)
                {
                    //Service No 4 To post Db REcords into sugar.
                    objSugarServiceCall.AddScheduleRouteRecordsINTOSugar(objCRMTokenResponse, lstScheduleRoutes);
                    //objRouteservice.UpdateSugarUpdateDate();

                    //no use
                    //  objSugarServiceCall.AddSugarRoute(objCRMTokenResponse, lstScheduleRoutesData);


                }
            }

        }
        #endregion
        #region Call Activities()
        public void AddSugarCallActivities()
        {


            CallActivityServices objCallactivityService = new CallActivityServices();
            List<CRM_CallActivityRequest> lstCallActivity = new List<CRM_CallActivityRequest>();
            //Get call activity list by last updated Date.
            lstCallActivity = objCallactivityService.GetSugarCallActivities();
            if (lstCallActivity != null && lstCallActivity.Count > 0)
            {
                ActivityResponse objActivityResponse = new ActivityResponse();
                CRM_TokenResponse objCRMTokenResponse = new CRM_TokenResponse();
                CRM_TokenRequest objTokenRequest = new CRM_TokenRequest();
                SetCRMToken(objTokenRequest);
                SugarServiceCall objSugarServiceCall = new SugarServiceCall();
                objCRMTokenResponse = objSugarServiceCall.GetCRMToken(objTokenRequest);
                if (objCRMTokenResponse != null)
                {
                    //service No 6 to post data into sugar
                    objSugarServiceCall.CreateCallActivitiesIntoSugar(objCRMTokenResponse, lstCallActivity);

                    // To Get DATA 
                    //SErvice No 13 (WSURL) To get data from sugar
                    objActivityResponse = objSugarServiceCall.GetCallActivityRecordsBYDate(objCRMTokenResponse);
                    //To Post DATA

                    //To Update Last Date
                    //objCallactivityService.UpdateSugarUpdateDate();
                }

                // No Use
                //   objCallactivityService.AddSugarCallActivity(objActivityResponse);
            }

        }

        #endregion
        #region "Add Order"

        public void AddSugarOrders()
        {
            OrderServices objOrderServices = new OrderServices();
            List<SugarOrder> lstSugarOrder = new List<SugarOrder>();
            lstSugarOrder = objOrderServices.GetSugarOrder();

            if (lstSugarOrder != null && lstSugarOrder.Count > 0)
            {
                CRM_TokenResponse objCRMTokenResponse = new CRM_TokenResponse();
                CRM_TokenRequest objTokenRequest = new CRM_TokenRequest();
                SetCRMToken(objTokenRequest);

                SugarServiceCall objSugarServiceCall = new SugarServiceCall();
                objCRMTokenResponse = objSugarServiceCall.GetCRMToken(objTokenRequest);

                objSugarServiceCall.AddOrdersToSugar(objCRMTokenResponse, lstSugarOrder);
                //objOrderServices.UpdateSugarUpdateDate();

            }

        }
        #endregion
        #region "CorporateProgram"
        public void AddSugarCorporateProgram()
        {
            CorporateService objCoporateServices = new CorporateService();
            List<SugarCorporateOrder> lstCorporateProgram = new List<SugarCorporateOrder>();
            lstCorporateProgram = objCoporateServices.GetSugarCorporateProgram();
            if (lstCorporateProgram != null && lstCorporateProgram.Count > 0)
            {
                CRM_TokenResponse objCRMTokenResponse = new CRM_TokenResponse();
                CRM_TokenRequest objTokenRequest = new CRM_TokenRequest();
                SetCRMToken(objTokenRequest);

                SugarServiceCall objSugarServiceCall = new SugarServiceCall();
                objCRMTokenResponse = objSugarServiceCall.GetCRMToken(objTokenRequest);
                if (objCRMTokenResponse != null)
                {
                    //Post Data To Sugar
                    objSugarServiceCall.AddCorporateProgram(objCRMTokenResponse, lstCorporateProgram);
                    // objCoporateServices.UpdateSugarUpdateDate();
                }
            }




        }
        #endregion
        #region Create Document For Sugar"
        public void CreateDocumentForSugar()
        {
            UserZoneRegionTerritoryService objUZRTService = new UserZoneRegionTerritoryService();
            CRM_TokenResponse objCRMTokenResponse = new CRM_TokenResponse();
            CRM_TokenRequest objTokenRequest = new CRM_TokenRequest();
            SetCRMToken(objTokenRequest);
            SugarServiceCall objSugarServiceCall = new SugarServiceCall();
            objCRMTokenResponse = objSugarServiceCall.GetCRMToken(objTokenRequest);
            List<CRM_CustomerDocRequest> lstCustomerDocRequest = new List<CRM_CustomerDocRequest>();
            lstCustomerDocRequest = objUZRTService.GetCustomerDocumentForUser();
            if (objCRMTokenResponse != null && lstCustomerDocRequest != null && lstCustomerDocRequest.Count > 0)
            {
                //service no 12 
                SugarServiceCall objservice = new SugarServiceCall();
                objSugarServiceCall.PostCustomerDocumentIntoSugar(objCRMTokenResponse, lstCustomerDocRequest);
            }
        }
        #endregion




    }

}