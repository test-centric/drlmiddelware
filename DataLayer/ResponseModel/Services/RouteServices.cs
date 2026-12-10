using System;
using System.Collections.Generic;
using System.Linq;
using DataLayer.ResponseModel;
using DataLayer.MetaData;
using DataLayer.Model;
using System.Data.Entity.Core.Objects;
using log4net;
using System.Globalization;
using System.Text;
using DataLayer.ResponseModel.Services;

namespace DataLayer.Services
{

    public class RouteServices
    {
        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(RouteServices));
        List<string> lstSuccess = new List<string>();
        List<string> lstError = new List<string>();
        #endregion

        #region Contructor
        public RouteServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Delete Schedule Route"
        public ScheduleRouteResponse DeleteRoute(ScheduleRouteRequest objScheduleRouteRequest)
        {
            ScheduleRouteResponse objRouteResponse = new ScheduleRouteResponse();
            objRouteResponse = AddRouteValidation(objScheduleRouteRequest);

            if (!string.IsNullOrEmpty(objRouteResponse.ErrorMsg))
                return objRouteResponse;

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objScheduleRouteRequest.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objScheduleRouteRequest.PIN.ToLower().Trim()));
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objRouteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objRouteResponse;
                        }

                        List<ScheduleRoutesEntity> lstRoutes = new List<ScheduleRoutesEntity>();
                        lstRoutes = objScheduleRouteRequest.lstRoutes;

                        if (lstRoutes != null)
                        {
                            foreach (ScheduleRoutesEntity objRoute in lstRoutes)
                            {
                                try
                                {

                                    System.Data.Entity.Core.Objects.ObjectParameter parameOutPutMessage = new ObjectParameter("OutputMessage", typeof(string));
                                    dbml.DeleteSceduleRoute(objRoute.DeviceRouteID, parameOutPutMessage);

                                    if (parameOutPutMessage.Value.ToString().ToLower().Contains("success"))
                                    {
                                        lstSuccess.Add(objRoute.DeviceRouteID);
                                        sbSuccess.Append(objRoute.DeviceRouteID + ",");
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(objRoute.DeviceRouteID))
                                        {
                                            lstError.Add(objRoute.DeviceRouteID + " " + parameOutPutMessage.Value.ToString());
                                            sbError.Append(objRoute.DeviceRouteID + " " + parameOutPutMessage.Value.ToString() + ",");
                                        }
                                        else
                                        {
                                            lstError.Add(objRoute.DeviceRouteID + " " + " Please Provide Device Route ID");
                                            sbError.Append(objUserMaster.UserID + "-" + objRoute.DeviceRouteID + " " + " Please Provide Device Route ID" + ",");
                                        }

                                        log.Info(objUserMaster.UserID + "-" + objRoute.DeviceRouteID + " " + parameOutPutMessage.Value.ToString());

                                    }

                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                    lstError.Add(objRoute.DeviceRouteID + " " + ex.Message.ToString());
                                    sbError.Append(objRoute.DeviceRouteID + " " + ex.Message.ToString() + ",");
                                    log.Info(objUserMaster.UserID + "-" + objRoute.DeviceRouteID + " " + ex.Message.ToString());
                                }
                            }
                            objRouteResponse.lstSuccess = lstSuccess;
                            objRouteResponse.lstError = lstError;
                            objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objRouteResponse.ErrorMsg = string.Empty;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditCallActivityLog(objUserMaster.UserID, lstRoutes.Count, sbSuccess.ToString(), sbError.ToString(), 2);
                            #endregion

                            return objRouteResponse;
                        }
                        else
                        {
                            objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objRouteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.RouteDataRequired;
                            sbError.Append(App_GlobalResources.ResMessagesEnglish.RouteDataRequired);

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditCallActivityLog(objUserMaster.UserID, 0, sbSuccess.ToString(), App_GlobalResources.ResMessagesEnglish.RouteDataRequired, 2);
                            #endregion

                            return objRouteResponse;
                        }
                    }
                    else
                    {
                        objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objRouteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        sbError.Append(App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect);

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncAuditCallActivityLog(objUserMaster.UserID, 0, sbSuccess.ToString(), App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect, 2);
                        #endregion

                        return objRouteResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                //log.Error(ex);//Kiran
                #region Audit Route Logs
                AuditRouteLogUserNotLogin(ex.Message.ToString());
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", ex.Message.ToString());
                #endregion

                objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objRouteResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objRouteResponse;
            }
        }
        #endregion

        #region "Add Route Validation"
        public ScheduleRouteResponse AddRouteValidation(ScheduleRouteRequest objScheduleRouteRequest)
        {
            ScheduleRouteResponse objRouteResponse = new ScheduleRouteResponse();
            #region "Request Validation"
            if (string.IsNullOrEmpty(objScheduleRouteRequest.UserName))
            {
                objRouteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

            }
            if (string.IsNullOrEmpty(objScheduleRouteRequest.PIN))
            {
                objRouteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            }
            return objRouteResponse;
            #endregion
        }
        #endregion

        #region "Add Route"
        public ScheduleRouteResponse AddRoute(ScheduleRouteRequest objScheduleRouteRequest)
        {
            ScheduleRouteResponse objRouteResponse = new ScheduleRouteResponse();
            objRouteResponse = AddRouteValidation(objScheduleRouteRequest);

            if (!string.IsNullOrEmpty(objRouteResponse.ErrorMsg))
                return objRouteResponse;

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objScheduleRouteRequest.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objScheduleRouteRequest.PIN.ToLower().Trim()));
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objRouteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objRouteResponse;
                        }

                        List<ScheduleRoutesEntity> lstRoutes = new List<ScheduleRoutesEntity>();
                        lstRoutes = objScheduleRouteRequest.lstRoutes;

                        if (lstRoutes != null)
                        {
                            foreach (ScheduleRoutesEntity objRoute in lstRoutes)
                            {
                                List<Int64> lstCustomrIds = new List<Int64>();
                                lstCustomrIds = objRoute.lstCustomers;
                                StringBuilder sb = new StringBuilder();
                                if (lstCustomrIds != null)
                                {
                                    foreach (Int64 intCustomerid in lstCustomrIds)
                                        sb.Append(Convert.ToString(intCustomerid) + ",");
                                }
                                else sb.Append("");

                                try
                                {
                                    bool IsValid = true;
                                    DateTime? dtPlannedDate = null;
                                    try
                                    {
                                        CultureInfo us = new CultureInfo("en-US");
                                        dtPlannedDate = DateTime.ParseExact(objRoute.PlannedDate, Common.StatusErrorResponses.CallDateFormat, us);
                                    }
                                    catch (Exception ex)
                                    {
                                        IsValid = false;
                                        log.Error("LN::251 -" + ex?.Message);
                                        #region Audit Route Logs
                                        AuditRouteLog(dbml, objUserMaster, objRoute, ex.Message.ToString());
                                        #endregion

                                        lstError.Add(objRoute.DeviceRouteID + " " + App_GlobalResources.ResMessagesEnglish.InvalidRoutePlanDate);
                                        log.Info(objUserMaster.UserID + "-" + objRoute.DeviceRouteID + " " + App_GlobalResources.ResMessagesEnglish.InvalidRoutePlanDate);
                                        sbError.Append(objUserMaster.UserID + "-" + objRoute.DeviceRouteID + " " + App_GlobalResources.ResMessagesEnglish.InvalidRoutePlanDate + ",");
                                    }

                                    DateTime? dtDateCreated = null;
                                    try
                                    {
                                        CultureInfo us = new CultureInfo("en-US");
                                        dtDateCreated = DateTime.ParseExact(objRoute.CreatedDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                    }
                                    catch (Exception ex)
                                    {
                                        IsValid = false;
                                        log.Error("LN::270 -" + ex?.Message);
                                        #region Audit Route Logs
                                        AuditRouteLog(dbml, objUserMaster, objRoute, ex.Message.ToString());
                                        #endregion

                                        lstError.Add(objRoute.DeviceRouteID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate);
                                        sbError.Append(objRoute.DeviceRouteID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate + ",");
                                    }

                                    DateTime? dtStartDate = null;
                                    if (!string.IsNullOrEmpty(objRoute.StartDate))
                                    {
                                        try
                                        {
                                            CultureInfo us = new CultureInfo("en-US");
                                            dtStartDate = DateTime.ParseExact(objRoute.StartDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                        }
                                        catch (Exception ex)
                                        {
                                            IsValid = false;
                                            log.Error("LN::290 -" + ex?.Message);
                                            #region Audit Route Logs
                                            AuditRouteLog(dbml, objUserMaster, objRoute, ex.Message.ToString());
                                            #endregion

                                            lstError.Add(objRoute.DeviceRouteID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidStartDate);
                                            sbError.Append(objRoute.DeviceRouteID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidStartDate + ",");
                                        }
                                    }


                                    DateTime? dtEndDate = null;
                                    if (!string.IsNullOrEmpty(objRoute.EndDate))
                                    {
                                        try
                                        {
                                            CultureInfo us = new CultureInfo("en-US");
                                            dtEndDate = DateTime.ParseExact(objRoute.EndDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                        }
                                        catch (Exception ex)
                                        {
                                            IsValid = false;
                                            log.Error("LN::312 -" + ex?.Message);
                                            #region Audit Route Logs
                                            AuditRouteLog(dbml, objUserMaster, objRoute, ex.Message.ToString());
                                            #endregion

                                            lstError.Add(objRoute.DeviceRouteID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidEndDate);
                                            sbError.Append(objRoute.DeviceRouteID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidEndDate + ",");
                                        }
                                    }

                                    if (dtEndDate != null && dtStartDate != null && dtEndDate < dtStartDate)
                                    {
                                        IsValid = false;
                                        lstError.Add(objRoute.DeviceRouteID + "-" + App_GlobalResources.ResMessagesEnglish.RouteEndDateGreaterThenStartDate);
                                        sbError.Append(objRoute.DeviceRouteID + "-" + App_GlobalResources.ResMessagesEnglish.RouteEndDateGreaterThenStartDate + ",");
                                    }


                                    if (IsValid)
                                    {

                                        System.Data.Entity.Core.Objects.ObjectParameter paramRouteID = new ObjectParameter("RouteID", typeof(Int64));
                                        System.Data.Entity.Core.Objects.ObjectParameter parameOutPutMessage = new ObjectParameter("OutputMessage", typeof(string));

                                        ScheduleRoute objScheduleRoutes = (from x in dbml.ScheduleRoutes
                                                                           where x.DeviceRouteID.ToLower() == objRoute.DeviceRouteID.ToLower()
                                                                           select x).FirstOrDefault();

                                        DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());


                                        dbml.InsertSceduleRoute
                                       (Common.Library.GetSafeText(objRoute.RouteName), objUserMaster.UserID, objRoute.AssignTSMID, Common.Library.GetSafeText(objRoute.RouteDescription)
                                       , dtPlannedDate.Value, Common.Library.GetSafeText(objRoute.HouseNumber), Common.Library.GetSafeText(objRoute.StreetName), objRoute.CityID
                                      , Common.Library.GetSafeText(objRoute.ZipCode), Common.Library.GetSafeText(objRoute.Latitude), Common.Library.GetSafeText(objRoute.Longitude)
                                        , Common.Library.GetSafeText(objRoute.AddressName), Common.Library.GetSafeText(objRoute.RouteType), dtCurrentUTC, sb.ToString()
                                     , Common.Library.GetSafeText(objRoute.DeviceRouteID), parameOutPutMessage, paramRouteID, dtDateCreated,
                                     dtStartDate, dtEndDate, objRoute.IsDeleted);


                                        if (parameOutPutMessage.Value.ToString().ToLower().Contains("success"))
                                        {
                                            lstSuccess.Add(objRoute.DeviceRouteID);
                                            sbSuccess.Append(objRoute.DeviceRouteID + ",");
                                        }
                                        else
                                        {
                                            lstError.Add(objRoute.DeviceRouteID + " " + parameOutPutMessage.Value.ToString());
                                            log.Info(objUserMaster.UserID + "-" + objRoute.DeviceRouteID + " " + parameOutPutMessage.Value.ToString());
                                            sbError.Append(objRoute.DeviceRouteID + " " + parameOutPutMessage.Value.ToString() + ",");
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    log.Error("LN::367 -" + ex?.Message);
                                    #region Audit Route Logs
                                    AuditRouteLog(dbml, objUserMaster, objRoute, ex.Message.ToString());
                                    #endregion

                                    lstError.Add(objRoute.DeviceRouteID + " " + ex.Message.ToString());
                                    log.Info(objUserMaster.UserID + "-" + objRoute.DeviceRouteID + " " + ex.Message.ToString());
                                    sbError.Append(objRoute.DeviceRouteID + " " + ex.Message.ToString());
                                }
                            }
                            objRouteResponse.lstSuccess = lstSuccess;
                            objRouteResponse.lstError = lstError;
                            objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objRouteResponse.ErrorMsg = string.Empty;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditCallActivityLog(objUserMaster.UserID, lstRoutes.Count, sbSuccess.ToString(), sbError.ToString(), 1);
                            #endregion

                            return objRouteResponse;
                        }
                        else
                        {
                            objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objRouteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.RouteDataRequired;
                            return objRouteResponse;
                        }
                    }
                    else
                    {
                        objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objRouteResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objRouteResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LN::405 -" + ex?.Message);
                #region Audit Route Logs
                AuditRouteLogUserNotLogin(ex.Message.ToString());
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", ex.Message.ToString());
                #endregion

                objRouteResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objRouteResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objRouteResponse;
            }
        }
        #endregion

        #region ScheduleRoute
        public List<ScheduleRoutesEntity> GetScheduleRouteList()
        {

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<ScheduleRoutesEntity> objlistRoute = (from schedules in dbml.ScheduleRoutes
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
                                                               // UpdateDate = schedules.UpdateDate,
                                                               UserID = schedules.UserID,
                                                               ZipCode = schedules.ZipCode


                                                           }).ToList();
                return objlistRoute;

            }
        }
        #endregion

        #region "Get Routes Login"
        public List<ScheduleRoutesEntity> GetRoutesLogin(UserMaster objUserMaster, DateTime dtStart)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<ScheduleRoutesEntity> lstSchedules = (from schedules in dbml.ScheduleRoutes
                                                           where schedules.UserID == objUserMaster.UserID && schedules.UpdateDate > dtStart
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
                                                               ZipCode = schedules.ZipCode,
                                                               IsDeleted = schedules.IsDeleted,
                                                               DeviceRouteID = schedules.DeviceRouteID

                                                           }).ToList();

                lstSchedules = (from schedules in lstSchedules
                                select new ScheduleRoutesEntity
                                {
                                    AddressName = schedules.AddressName,
                                    CityID = schedules.CityID,
                                    HouseNumber = schedules.HouseNumber,
                                    Latitude = schedules.Latitude,
                                    Longitude = schedules.Longitude,
                                    //PlannedDate = schedules.PlannedDateTime.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                    RouteDescription = schedules.RouteDescription,
                                    RouteID = schedules.RouteID,
                                    RouteName = schedules.RouteName,
                                    RouteType = schedules.RouteType,
                                    StreetName = schedules.StreetName,
                                    UpdateDate = schedules.UpdatedDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                    UserID = schedules.UserID,
                                    ZipCode = schedules.ZipCode,
                                    IsDeleted = schedules.IsDeleted,
                                    DeviceRouteID = schedules.DeviceRouteID
                                }).ToList();
                return lstSchedules;
            }
        }
        #endregion

        #region "Get Sub Routes Login"
        public List<RouteStationEntity> GetSubRoutesLogin(UserMaster objUserMaster, DateTime dtStart)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<RouteStationEntity> lstRouteStation = (from routestation in dbml.RouteStations
                                                            join sc in dbml.ScheduleRoutes on routestation.RouteId equals sc.RouteID
                                                            where routestation.UserID == objUserMaster.UserID
                                                            && sc.UpdateDate > dtStart
                                                            select new RouteStationEntity
                                                            {
                                                                RouteStationID = routestation.RouteStationID,
                                                                RouteId = routestation.RouteId,
                                                                UserID = routestation.UserID,
                                                                CustomerID = routestation.CustomerID
                                                            }).ToList();

                lstRouteStation = (from routestation in lstRouteStation
                                   select new RouteStationEntity
                                   {
                                       RouteStationID = routestation.RouteStationID,
                                       RouteId = routestation.RouteId,
                                       UserID = routestation.UserID,
                                       CustomerID = routestation.CustomerID
                                   }).ToList();
                return lstRouteStation;
            }
        }

        #endregion

        #region AuditRouteLog
        private void AuditRouteLog(DRLRepubicTobaccoEntities dbml, UserMaster objUserMaster, ScheduleRoutesEntity objRoute, string ErrorMsg)
        {
            AuditRoute objAuditRoute = new AuditRoute();
            objAuditRoute.UserID = objUserMaster.UserID;
            objAuditRoute.AuditDateTime = DateTime.UtcNow;
            objAuditRoute.RouteID = objRoute.RouteID;
            objAuditRoute.ErrorMsg = ErrorMsg;
            objAuditRoute.Mode = -1;

            dbml.AuditRoutes.Add(objAuditRoute);
            dbml.SaveChanges();
        }
        #endregion

        #region AuditRouteLogUserNotLogin
        private void AuditRouteLogUserNotLogin(string ErrorMsg)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                AuditRoute objAuditRoute = new AuditRoute();
                objAuditRoute.UserID = 0;
                objAuditRoute.AuditDateTime = DateTime.UtcNow;
                objAuditRoute.RouteID = 0;
                objAuditRoute.ErrorMsg = ErrorMsg;
                objAuditRoute.Mode = -1;

                dbml.AuditRoutes.Add(objAuditRoute);
                dbml.SaveChanges();
            }
        }
        #endregion
    }
}








