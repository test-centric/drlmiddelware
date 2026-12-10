using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DataLayer.MetaData;
using DataLayer.Model;
using DataLayer.ResponseModel;
using Newtonsoft.Json;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using log4net;

namespace DataLayer.Services
{
    public class CRM_Services
    {
        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(CRM_Services));
        List<string> lstSuccess = new List<string>();
        List<string> lstError = new List<string>();
        SugarUpdateEntity objUpdateEntity = new SugarUpdateEntity();
        
        #endregion
        
        #region "CRMTokenResponse"
        public CRM_TokenResponse CRMTokenResponse()
        {
            CRM_TokenResponse objtokenResponse = new CRM_TokenResponse();
            return objtokenResponse;
        }
        #endregion
        
        #region "Get Corporate Program Details"
        public List<CPEntity> GetCorporateProgramDetails(List<CPEntity> objlistCP)
        {

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                objlistCP = (from CP in dbml.CorporatePrograms

                             select new CPEntity
                                        {
                                            CorporateProgramId = CP.CorporateProgramId,
                                            name = CP.Name,
                                            description = CP.Description,
                                            number = CP.Number,
                                            plan = CP.Plan,
                                            year = CP.Year,
                                            Effective = CP.Effective,
                                            Payment1_Request = CP.Payment1_Request,
                                            Payment1_Check_No = CP.Payment1_Check_No,
                                            Payment1_Amount = CP.Payment1_Amount,
                                            Payment1_Date = CP.Payment1_Date,
                                            Payment2_Request = CP.Payment2_Request,
                                            Payment2_Check_No = CP.Payment2_Check_No,
                                            Payment2_Amount = CP.Payment2_Amount,
                                            Payment2_Date = CP.Payment2_Date,
                                            Net_Points = CP.Net_Points,
                                            R = CP.R,
                                            Market_Area = CP.Market_Area,
                                            Awards = CP.Awards,
                                            Next = CP.Next,
                                            Needed_point = CP.Needed_point,
                                            TP = CP.TP,
                                            TP_level = CP.TP_level,
                                            Earned_Point = CP.Earned_Point,
                                            Bonus_Point = CP.Bonus_Point,
                                            Travel_Goal = CP.Travel_Goal,
                                            Meeting = CP.Meeting,
                                            City = CP.City,
                                            State = CP.State,
                                            Travelers_Name = CP.Travelers_Name,
                                            Traveleres_Title = CP.Traveleres_Title,
                                            // AccountID = CP.AccountID,
                                            Vrip = CP.Vrip,
                                            Level = CP.Level,
                                            PD = CP.PD,
                                            Cs_Lyr = CP.Cs_Lyr,
                                            Target = CP.Target,
                                            Cs_Ytd = CP.Cs_Ytd,
                                            Cs_Needed = CP.Cs_Needed,
                                            Qualified = CP.Qualified,
                                            Rebate = CP.Rebate,
                                            // contact_id = CP.ContactID,
                                            Strret_Address = CP.Strret_Address,
                                            Zip = CP.Zip,
                                            Vrip_Year = CP.Vrip_Year

                                        }).ToList();




                return objlistCP;
            }


        }
        #endregion

        #region "Set Accounts IDs"
        public CRM_RouteListRequest SetAccountIDs(CRM_AccountResponse objCRM_AccountResponse)
        {
            CRM_RouteListRequest objRouteRequest = new CRM_RouteListRequest();

            StringBuilder sbids = new StringBuilder();


            for (int i = 0; i < objCRM_AccountResponse.records.Count; i++)
            {
                sbids.Append(objCRM_AccountResponse.records[i].id.ToString());
                sbids.Append(',');


            }

           // objRouteRequest.ids = Convert.ToInt64(sbids);
           // objRouteRequest.ids.TrimEnd(',');
            InsertRouteList(objRouteRequest);
            return objRouteRequest;
        }
        #endregion

        #region "Insert Route List Records"
        public void InsertRouteList(CRM_RouteListRequest objRouteRequest)
        {
            DateTime? dtUpdateDate = DateTime.Now;
            DateTime? dtPlanDate = DateTime.Now;
            DateTime? dtSRouteDate = DateTime.Now;
            System.Data.Entity.Core.Objects.ObjectParameter paramRouteId = new ObjectParameter("RouteID", typeof(int));
            System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));
            try
            {

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    //dbml.InsertSugarSceduleRoute("Route",
                    //                              1, "Discription", dtPlanDate, "HouseNumber", "strretName", 1, "12345", "Latitude", "longitude", "AddressName",
                    //                                "RouteType", dtUpdateDate, "Sugar_Name", dtSRouteDate, objRouteRequest.ids,  "5", paramOutputMessage, paramRouteId);
                    dbml.SaveChanges();
                    if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                    {
                        lstSuccess.Add(paramRouteId.ToString());
                        //  dbml.InsertSugarUpdate("RouteList", dtUpdateDate);
                        //  dbml.SaveChanges();
                    }
                    else
                        lstError.Add(paramRouteId.ToString() + paramOutputMessage.Value.ToString());
                }

            }
            catch (Exception ex)
            {
                log.Error(ex);
                lstError.Add(paramRouteId.ToString());
                throw;
            }


        }
        #endregion

        #region "Get Route List"
        public List<ScheduleRoutesEntity> GetScheduleRouteList(List<ScheduleRoutesEntity> objlistRoute)
        {

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                objlistRoute = (from schedules in dbml.ScheduleRoutes
                                select new ScheduleRoutesEntity
                                {
                                    AddressName = schedules.AddressName,
                                    CityID = schedules.City,
                                    HouseNumber = schedules.HouseNumber,
                                    Latitude = schedules.Latitude,
                                    Longitude = schedules.Longitude,
                                    PlannedDateTime = schedules.PlannedDate,
                                    RouteDescription = schedules.RouteDescription,
                                    RouteID = schedules.RouteID,
                                    RouteName = schedules.RouteName,
                                    RouteType = schedules.RouteType,
                                    StreetName = schedules.StreetName,
                                    UpdatedDate = schedules.UpdateDate,
                                    UserID = schedules.UserID,
                                    ZipCode = schedules.ZipCode
                                }).ToList();
                return objlistRoute;

            }
        }
        #endregion

        #region "Get Order List"
        public List<OrderMasterEntity> GetCorporateProgramDetails(List<OrderMasterEntity> objlistOrderMaster)
        {

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                objlistOrderMaster = (from order in dbml.OrderMasters
                                      //where order.UpdatedDate > objUserMasterEntity.UpdatedDate
                                      select new OrderMasterEntity
                                      {
                                          OrderID = order.OrderID,
                                          CustomerID = order.CustomerID,
                                          CreatedBy = order.CreatedBy,
                                          CreateDate = order.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                         // CustomerShippingCityID = order.CustomerShippingCityID,
                                          CustomerShippingZipCode = order.CustomerShippingZipCode,
                                          CustomerSignatureFileName = order.CustomerSignatureFilePath,
                                          CustomerComment = order.CustomStatement,
                                          DeviceOrderID = order.DeviceOrderID,
                                          DeviceCustomerID = order.DeviceCustomerID,
                                          DeviceDistributorID = order.CustomerDeviceDistributorID,
                                          EmailRecipients = order.EmailRecipients,
                                          IsOrderConfirmed = order.IsOrderConfirmed,
                                          IsOrderEmailSent = order.IsOrderEmailSent,
                                          OrderAddress = order.OrderAddress,
                                          //OrderCityID = order.OrderCityId,
                                          OrderZipCode = order.OrderZipCode,
                                          PrebookShipDateTime = order.PrebookShipDate,
                                          RepublicSalesRepository = order.RepublicSalesRepository,
                                          RetailerLicense = order.RetailerLicense,
                                          RetailerSalesTaxCertificate = order.RetailerSalesTaxCertificate,
                                          SalesType = order.SalesType,
                                          UpdatedBy = order.UpdatedBy.Value,
                                          UpdateDate = order.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                          CustomerName = Convert.ToString(order.CustomerName),
                                          SellerName = Convert.ToString(order.SellerName),
                                          SellerRepTobaccoPermitNo = Convert.ToString(order.SellerRepTobaccoPermitNo),
                                          ZoneID = order.ZoneID,
                                          RegionID = order.RegionID,
                                          TerritoryID = order.TerritoryID
                                      }).ToList();
                return objlistOrderMaster;
            }
        }
        #endregion
    }
}
