using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Common;
using DataLayer.Model;
using DataLayer.ResponseModel;
using log4net;
using Newtonsoft.Json;
using Common.Extension;
namespace DataLayer.Services
{
    public class CRM_RouteListService
    {
        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(CRM_RouteListService));
        List<string> lstSuccess = new List<string>();
        List<string> lstError = new List<string>();
        #endregion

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

        public bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        #region "Get CRM Token"
        public CRM_TokenResponse GetCRMToken(CRM_TokenRequest obj)
        {
            string strServerURL = ConfigurationManager.AppSettings["SugarURL"];
            string strTokenMethodName = ConfigurationManager.AppSettings["LoginMethod"];
            string url = strServerURL + strTokenMethodName;
            try
            {
                string ret = string.Empty;
                StreamWriter requestWriter;

                var webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                if (webRequest != null)
                {
                    webRequest.Method = "POST";
                    System.Net.ServicePointManager.Expect100Continue = false;
                    ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);

                    
                    webRequest.ServicePoint.Expect100Continue = false;
                    webRequest.Timeout = 20000;
                    webRequest.ContentType = "application/json; charset=utf-8";


                    using (requestWriter = new StreamWriter(webRequest.GetRequestStream()))
                    {
                        requestWriter.Write(JsonConvert.SerializeObject(obj));
                    }
                }

                HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                Stream resStream = resp.GetResponseStream();
                StreamReader reader = new StreamReader(resStream);
                ret = reader.ReadToEnd();

                CRM_TokenResponse objCRMTokenResponse = JsonConvert.DeserializeObject<CRM_TokenResponse>(ret);

                if (objCRMTokenResponse != null)
                {

                    return objCRMTokenResponse;
                }
                else
                    return null;

            }
            catch (Exception ex)
            {
                //log

                return null;
            }
        }
        #endregion

        #region "Get Sugar Route"

        public List<SugarRouteList> GetSugarScheduleRouteListPagging(int Pagging, DateTime? dtCurrentUTC, StringBuilder sb)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                //List<SugarRouteList> listRoute = (from schedules in dbml.GetSugarScheduleRouteForSugarPagging(Pagging)
                 List<SugarRouteList> listRoute = (from schedules in dbml.GetSugarScheduleRouteForSugarPagging(Pagging, dtCurrentUTC,sb.ToString())
                                                  select new SugarRouteList
                                                  {
                                                      Name = schedules.RouteName,
                                                      route_date = schedules.PlannedDate,
                                                      link_name = "accounts_routelist",
                                                      description = schedules.RouteDescription,
                                                      Ids = !String.IsNullOrEmpty(schedules.SugarCustomerId) ? schedules.SugarCustomerId.TrimEnd(',').Split(',').ToList<string>() : null,
                                                      RouteID = schedules.RouteID,
                                                      assigned_user_id = schedules.AssignedUserId,
                                                      ScheduleRoutesSugarId = schedules.ScheduleRoutesSugarId,
                                                      deleted = schedules.Deleted,
                                                      date_entered = schedules.CreatedDate,
                                                      start_date = schedules.StartDate,
                                                      end_date = schedules.EndDate,
                                                      type = "service",
                                                      isexport = true
                                                  }).ToList();

                return listRoute;

            }

        }

        public List<SugarRouteList> GetSugarScheduleRouteList()
        {



            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {


                List<SugarRouteList> listRoute = (from schedules in dbml.GetSugarScheduleRouteForSugar()
                                                  select new SugarRouteList
                                                  {
                                                      Name = schedules.RouteName,
                                                      route_date = schedules.PlannedDate,
                                                      link_name = "accounts_routelist",

                                                      description = schedules.RouteDescription,
                                                      SugarCustomerId = !String.IsNullOrEmpty(schedules.SugarCustomerId) ? schedules.SugarCustomerId.TrimEnd(',') : null,
                                                      RouteID = schedules.RouteID,
                                                      assigned_user_id = schedules.AssignedUserId


                                                  }).ToList();



                listRoute = (from schedules in listRoute
                             select new SugarRouteList
                             {
                                 Name = schedules.Name,
                                 route_date = schedules.route_date,
                                 assigned_user_id = schedules.assigned_user_id,
                                 link_name = "accounts_routelist",
                                 Ids = !String.IsNullOrEmpty(schedules.SugarCustomerId) ? schedules.SugarCustomerId.Split(',').ToList<string>() : null,
                                 RouteID = schedules.RouteID,
                                 description = schedules.description
                             }).ToList();

                return listRoute;

            }

        }
        #endregion

        #region AddSugarRoute"
        public void ADDSugarSchduleRoute(RouteListResponse objRouteResponse)
        {

            System.Data.Entity.Core.Objects.ObjectParameter paramRouteID = new ObjectParameter("RouteID", typeof(int));
            System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));
            try
            {
                foreach (var _currentRoute in objRouteResponse.records)
                {
                    Int64 UserId = 0;
                    using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                    {

                        ScheduleRoute objsc = new ScheduleRoute();
                        objsc = (from sc in dbml.ScheduleRoutes
                                 where sc.Sugar_Ids.Equals(_currentRoute.Sugar_Ids, StringComparison.CurrentCultureIgnoreCase)
                                 select sc).FirstOrDefault();

                        Common.Library.OperationMode operation_mode = Common.Library.OperationMode.Edit;

                        if (objsc == null)
                        {
                            operation_mode = Common.Library.OperationMode.Add;
                        }
                        else
                        {
                            paramRouteID.Value = objsc.RouteID;
                            if (_currentRoute.Deleted)
                            {
                                UpdateSugarId(objsc.RouteID, null, true,true);
                                continue;
                            }
                        }

                        if (operation_mode == Common.Library.OperationMode.Add && _currentRoute.Deleted)
                            continue;


                        string routetype = string.Empty;
                        string strCityId = string.Empty;

                        StringBuilder CustomerIds = new StringBuilder();


                        foreach (var _currentCustomer in _currentRoute.AccountsRouteList)
                        {
                            CustomerMaster objcm = new CustomerMaster();
                            objcm = (from c in dbml.CustomerMasters
                                     where c.SugarCustomerId.Equals(_currentCustomer.ID, StringComparison.CurrentCultureIgnoreCase)
                                     select c).FirstOrDefault();
                            if (objcm != null)
                            {
                                CustomerIds.Append(objcm.CustomerID);
                                CustomerIds.Append(',');
                            }
                        }

                        string Customerid = CustomerIds.ToString().TrimEnd(',');

                        UserMaster objUM = new UserMaster();
                        objUM = (from um in dbml.UserMasters
                                 where um.Sugar_UserId.Equals(_currentRoute.AssignedUserId, StringComparison.CurrentCultureIgnoreCase)
                                 select um).FirstOrDefault();
                        if (objUM != null)
                            UserId = objUM.UserID;



                        DateTime? dtDateCreated = null;
                        try
                        {
                            CultureInfo us = new CultureInfo("en-US");
                            dtDateCreated = DateTime.ParseExact(_currentRoute.date_entered.Substring(0, _currentRoute.date_entered.IndexOf('+')), Common.StatusErrorResponses.ServiceDateFormat, us);
                        }
                        catch
                        {
                            try
                            {
                                dtDateCreated = Convert.ToDateTime(_currentRoute.date_entered);
                            
                            }
                            catch
                            {
                                dtDateCreated = Common.Library.GetCurrentCSTTime();
                            }
                        }


                        DateTime? dtStartDate= null;
                        try
                        {
                            CultureInfo us = new CultureInfo("en-US");
                            dtStartDate = DateTime.ParseExact(_currentRoute.start_date.Substring(0, _currentRoute.start_date.IndexOf('+')), Common.StatusErrorResponses.ServiceDateFormat, us);
                        }
                        catch
                        {
                            try
                            {
                                dtStartDate = Convert.ToDateTime(_currentRoute.start_date);
                            }
                            catch
                            { 
                            
                            }
                            //dtStartDate = Common.Library.GetCurrentCSTTime();
                        }

                        DateTime? dtEndDate = null;
                        try
                        {
                            CultureInfo us = new CultureInfo("en-US");
                            dtEndDate = DateTime.ParseExact(_currentRoute.end_date.Substring(0, _currentRoute.end_date.IndexOf('+')), Common.StatusErrorResponses.ServiceDateFormat, us);
                        }
                        catch
                        {
                            try
                            {
                                dtEndDate = Convert.ToDateTime(_currentRoute.end_date);
                            }
                            catch
                            {

                            }

                            //dtEndDate = Common.Library.GetCurrentCSTTime();
                        }




                        dbml.InsertSugarSceduleRoute
                                           (
                                           (int)operation_mode,
                                           Common.Library.GetSafeText(_currentRoute.RouteName.GetNullToEmpty()),
                                           UserId,
                                           Common.Library.GetSafeText(_currentRoute.Sugar_Discription.GetNullToEmpty()),
                                           _currentRoute.PlannedDateTime.ToDRLDateTime(),
                                           _currentRoute.HouseNumber.GetNullToEmpty(),
                                           Common.Library.GetSafeText(_currentRoute.StreetName.GetNullToEmpty()),
                                           strCityId,
                                           Common.Library.GetSafeText(_currentRoute.ZipCode.GetNullToEmpty()),
                                           Common.Library.GetSafeText(_currentRoute.Latitude.GetNullToEmpty()),
                                           Common.Library.GetSafeText(_currentRoute.Longitude.GetNullToEmpty()),
                                           Common.Library.GetSafeText(_currentRoute.AddressName.GetNullToEmpty()),
                                           Common.Library.GetSafeText(routetype),
                                            Customerid,
                                           _currentRoute.Sugar_Ids,
                                           paramOutputMessage,
                                           paramRouteID, dtDateCreated,dtStartDate, dtEndDate);

                        //  dbml.SaveChanges();
                        if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                            lstSuccess.Add(paramRouteID.Value.ToString());
                        else
                            lstError.Add(paramRouteID.Value.ToString() + paramOutputMessage.Value.ToString());


                    }
                }

            }
            catch (Exception ex)
            {
                log.Error(ex);
                lstError.Add(paramRouteID.Value.ToString());
                log.Error("RouteSugarToLocal " + ex.Message);
                throw;
            }


        }


        #endregion

        #region "Update route Update Date"
        public void SetSyncDate(DateTime? syncDate = null)
        {
            UpdateSyncDate.SetCurrentSyncDate(Common.ServiceName.RouteList, syncDate);
        }
        public void UpdateSugarUpdateDate()
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                SugarUpdated objSugarUpdated = new SugarUpdated();

                objSugarUpdated = (from x in dbml.SugarUpdateds
                                   where x.ServiceName == "RouteList"
                                   select x).FirstOrDefault();

                if (objSugarUpdated != null)
                {
                    objSugarUpdated.LastUpdatedDate = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault()).AddMinutes(Common.Library.GetSugarTimeDiff());
                    dbml.SaveChanges();
                }
                else
                {
                    objSugarUpdated.ServiceName = "RouteList";
                    objSugarUpdated.LastUpdatedDate = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault()).AddMinutes(Common.Library.GetSugarTimeDiff());
                    dbml.SugarUpdateds.Add(objSugarUpdated);
                    dbml.SaveChanges();
                }

            }
        }


        #endregion

        #region "Update Sugar Route Ids"

        public void UpdateSugarId(Int64 RouteId, string strSugarId, bool isDeleted = false, bool UpdateDate=false)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                ScheduleRoute obj = (from x in dbml.ScheduleRoutes
                                     where x.RouteID == RouteId
                                     select x).FirstOrDefault();

                if (UpdateDate)
                    obj.UpdateDate = Common.Library.GetCurrentCSTTime();

                obj.IsExported = true;
                obj.Sugar_Ids = strSugarId;
                obj.IsDeleted = isDeleted;
                dbml.SaveChanges();
            }
        }


        #endregion

        #region "Get Last Update Date For RouteList"
        public DateTime GetLastUpdateDateForUser(string strServicename)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                DateTime LastUpdateDate = Common.Library.GetCurrentCSTTime();
                SugarUpdated obj = (from x in dbml.SugarUpdateds
                                    where x.ServiceName == strServicename
                                    select x).FirstOrDefault();
                if (obj != null)
                    LastUpdateDate = obj.LastUpdatedDate;

                return LastUpdateDate;
            }


        }
        #endregion

        #region "Get one RouteID
        public string GetsugarRouteIdForDetail()
        {

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                string SugarRouteId = string.Empty;
                ScheduleRoute obj = (from x in dbml.ScheduleRoutes
                                     where x.Sugar_Ids == "d25b730d-6f26-d62d-29ec-54f04b8d8e59"
                                     select x).FirstOrDefault();
                if (obj != null)
                    SugarRouteId = obj.Sugar_Ids;

                return SugarRouteId;
            }


        }

        #endregion

    }
}
