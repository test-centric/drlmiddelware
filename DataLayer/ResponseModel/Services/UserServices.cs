using System;
using System.Collections.Generic;
using System.Linq;
using DataLayer.Model;
using DataLayer.ResponseModel;
using DataLayer.MetaData;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using log4net;
using System.Text;
using DataLayer.ResponseModel.Services;
using System.Linq.Expressions;

namespace DataLayer.Services
{
    public class UserServices
    {
        #region Contructor
        public UserServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(UserServices));
        #endregion

        #region "Change Pin"
        public UserResponse ChangePIN(UserMasterEntity objUserMasterEntity)
        {
            UserResponse objUserResponse = new UserResponse();
            try
            {
                #region "Request Validation"
                if (string.IsNullOrEmpty(objUserMasterEntity.UserName))
                {
                    objUserResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objUserResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objUserResponse;
                }

                if (string.IsNullOrEmpty(objUserMasterEntity.PIN))
                {
                    objUserResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objUserResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objUserResponse;
                }

                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(Convert.ToString(objUserMasterEntity.UserName.ToLower().Trim()));
                    string strPin = Common.Library.GetSafeText(Convert.ToString(objUserMasterEntity.PIN.ToLower().Trim()));
                    string strNewPin = Common.Library.GetSafeText(Convert.ToString(objUserMasterEntity.NewPin.ToLower().Trim()));

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objUserResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objUserResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objUserResponse;
                        }
                        DateTime dtCurrentUTC = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());

                        objUserMaster.PIN = strNewPin;
                        objUserMaster.UpdatedDate = dtCurrentUTC;
                        dbml.SaveChanges();
                        objUserResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objUserResponse.ErrorMsg = string.Empty;
                    }
                    else
                    {
                        objUserResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objUserResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objUserResponse;
                    }
                }
                return objUserResponse;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objUserResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objUserResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objUserResponse;
            }

        }

        #endregion

        #region "Get Users"


        public List<UserMaster> GetUsers()
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                List<UserMaster> lstUsers = new List<UserMaster>();

                //lstUsers = (from x in dbml.UserMasters
                //            where x.PIN != "1234" && x.PIN != "0"
                //            select x).ToList();

                lstUsers = (from x in dbml.UserMasters
                            where x.PIN.Length == 4
                            select x).ToList();

                //int[] userids = new int[] { 12, 29, 136, 143, 323 };

                //lstUsers = dbml.UserMasters.Where(x => userids.Any(y => y == x.UserID)).ToList();

                return lstUsers;
            }

        }

        public List<UserMaster> GetActiveUsers(Expression<Func<UserMaster, bool>> paramExpression = null)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                IQueryable<UserMaster> query = dbml.UserMasters.Where(x => x.PIN.Length == 4 && x.IsInActive == false && x.IsDeleted==false);
                if (paramExpression != null)
                {
                    query = query.Where(paramExpression);
                }
                return query.ToList();
            }
        }

        #endregion

        #region "Get User For Login"

        public List<UserMasterEntity> GetUsersForLogin(UserMaster objUserMaster, DateTime dt)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                List<UserMasterEntity> lstUsers = (from x in dbml.UserMasters
                                                   where (x.UserID == objUserMaster.UserID)
                                                   && x.UpdatedDate > dt
                                                   select new UserMasterEntity
                                                   {
                                                       UserID = x.UserID,
                                                       UserName = x.UserName,
                                                       RoleID = x.RoleID,
                                                       FirstName = x.FirstName,
                                                       LastName = x.LastName,
                                                       EmailID = x.EmailID,
                                                       ContactNo = x.ContactNo,
                                                       CreatedBy = x.CreatedBy,
                                                       CreatedDate = x.CreatedDate,
                                                       ImportedFrom = x.ImportedFrom,
                                                       Location = x.Location,
                                                       ManagerID = x.ManagerID,
                                                       PIN = x.PIN,
                                                       SellerRepresentativeTobaccoPermitNo = x.SellerRepresentativeTobaccoPermitNo,
                                                       TerritoryID = x.TerritoryID,
                                                       UpdatedBy = x.UpdatedBy,
                                                       UpdatedDate = Convert.ToDateTime(x.UpdatedDate),
                                                       ZoneID = x.ZoneID,
                                                       RegionID = x.RegionID,
                                                       DefTerritoryId = x.DefTerritoryId

                                                   }).ToList();

                lstUsers = (from x in lstUsers
                            select new UserMasterEntity
                            {
                                UserID = x.UserID,
                                UserName = x.UserName,
                                RoleID = x.RoleID,
                                FirstName = x.FirstName,
                                LastName = x.LastName,
                                EmailID = x.EmailID,
                                ContactNo = x.ContactNo,
                                CreatedBy = x.CreatedBy,
                                CreateDate = x.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                ImportedFrom = x.ImportedFrom,
                                Location = x.Location,
                                ManagerID = x.ManagerID,
                                PIN = x.PIN,
                                SellerRepresentativeTobaccoPermitNo = x.SellerRepresentativeTobaccoPermitNo,
                                TerritoryID = (x.RoleID == (int)Common.Library.UserRole.RegionManager || x.RoleID == (int)Common.Library.UserRole.ZoneManager) ? (x.DefTerritoryId != null ? x.DefTerritoryId.ToString() : x.TerritoryID) : x.TerritoryID,
                                UpdatedBy = x.UpdatedBy,
                                UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                ZoneID = x.ZoneID,
                                RegionID = x.RegionID
                            }).ToList();

                return lstUsers;
            }

        }

        #endregion

        #region "Get Roles For Login"
        public List<RoleMasterEntity> GetUsersRolesForLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                var lstRoles = (from role in dbml.RoleMasters
                                where role.UpdatedDate > dtStartDate
                                select new
                                {
                                    RoleID = role.RoleID,
                                    RoleName = role.RoleName,
                                    Updatedate = role.UpdatedDate
                                }).ToList();

                return (from role in lstRoles
                        select new RoleMasterEntity
                        {
                            RoleID = role.RoleID,
                            RoleName = role.RoleName,
                            Updateddate = role.Updatedate.HasValue ? role.Updatedate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : ""
                        }).ToList();
            }
        }
        #endregion

        #region "Record Resource Type"

        public List<RecordResourceTypeEntity> GetRecordResourceTypeForLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<RecordResourceTypeEntity> lstRecordResourType = (from x in dbml.RecordResourceTypes
                                                                      where x.UpdateDate > dtStartDate
                                                                      select new RecordResourceTypeEntity
                                                                      {
                                                                          ResourceTypeID = x.ResourceTypeID,
                                                                          ResourceName = x.ResourceName,
                                                                          Updatedate = x.UpdateDate
                                                                      }).ToList();


                lstRecordResourType = (from x in lstRecordResourType
                                       select new RecordResourceTypeEntity
                                       {
                                           ResourceTypeID = x.ResourceTypeID,
                                           ResourceName = x.ResourceName,
                                           Updateddate = x.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                                       }).ToList();

                return lstRecordResourType;
            }
        }

        #endregion

        #region "State Master"

        public List<StateMasterEntity> GetStatesLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<StateMasterEntity> lstStates = (from x in dbml.StateMasters
                                                     where x.UpdateDate > dtStartDate
                                                     select new StateMasterEntity
                                                     {
                                                         StateID = x.StateID,
                                                         StateName = x.StateCode,
                                                         //  CustomStatement = x.CustomStatement,
                                                         Updatedate = x.UpdateDate
                                                     }).ToList();

                lstStates = (from x in lstStates
                             select new StateMasterEntity
                             {
                                 StateID = x.StateID,
                                 StateName = x.StateName,
                                 CustomStatement = x.CustomStatement,
                                 Updateddate = x.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                             }).ToList();


                return lstStates;
            }
        }


        #endregion

        #region "City Master"

        public List<CityMasterEntity> GetCityLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                List<CityMasterEntity> lstCity = (from x in dbml.CityMasters
                                                  where x.UpdateDate > dtStartDate
                                                  select new CityMasterEntity
                                                  {
                                                      CityID = x.CityID,
                                                      CityName = x.CityName,
                                                      StateID = x.StateID,
                                                      Updatedate = x.UpdateDate
                                                  }).ToList();

                lstCity = (from x in lstCity
                           select new CityMasterEntity
                           {
                               CityID = x.CityID,
                               CityName = x.CityName,
                               StateID = x.StateID,
                               Updateddate = x.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                           }).ToList();

                return lstCity;

            }
        }


        #endregion

        #region "Get Zones"

        public List<ZoneMasterEntity> GetZoneLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                List<ZoneMasterEntity> lstZone = (from x in dbml.ZoneMasters
                                                  where x.UpdateDate > dtStartDate
                                                  select new ZoneMasterEntity
                                                  {
                                                      ZoneID = x.ZoneID,
                                                      ZoneName = x.ZoneName,
                                                      UpdateDate = x.UpdateDate
                                                  }).ToList();

                lstZone = (from x in lstZone
                           select new ZoneMasterEntity
                           {
                               ZoneID = x.ZoneID,
                               ZoneName = x.ZoneName,
                               UpdatedDate = x.UpdateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                           }).ToList();
                return lstZone;
            }
        }



        #endregion

        #region "Get Regions"

        public List<RegionMasterEntity> GetRegionLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<RegionMasterEntity> lstRegions = (from x in dbml.RegionMasters
                                                       where x.UpdateDate > dtStartDate
                                                       select new RegionMasterEntity
                                                       {
                                                           RegionID = x.RegionID,
                                                           RegionName = x.Regioname,
                                                           ZoneID = x.ZoneID,
                                                           Updatedate = x.UpdateDate
                                                       }).ToList();

                lstRegions = (from x in lstRegions
                              select new RegionMasterEntity
                              {
                                  RegionID = x.RegionID,
                                  RegionName = x.RegionName,
                                  ZoneID = x.ZoneID,
                                  Updateddate = x.Updatedate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                              }).ToList();
                return lstRegions;
            }
        }


        #endregion

        #region "Territory Master"

        public List<TerritoryMasterEntity> GetTerritoryLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<TerritoryMasterEntity> lstTerritory = (from x in dbml.TerritoryMasters
                                                            where x.UpdateDate > dtStartDate
                                                            select new TerritoryMasterEntity
                                                            {
                                                                TerritoryID = x.TerritoryID,
                                                                TerritoryName = x.TerritoryName,
                                                                RegionID = x.RegionID,
                                                                UpdateDate = x.UpdateDate
                                                            }).ToList();

                lstTerritory = (from x in lstTerritory
                                select new TerritoryMasterEntity
                                {
                                    TerritoryID = x.TerritoryID,
                                    TerritoryName = x.TerritoryName,
                                    RegionID = x.RegionID,
                                    UpdatedDate = x.UpdateDate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                                }).ToList();

                return lstTerritory;
            }
        }


        #endregion

        #region "Validate Add UserTaxStatement"
        public UserTaxStatementResponse ValidateAddUserTaxStatement(GetUserTaxStatementEntity objUserTaxStatementEntity)
        {
            UserTaxStatementResponse objUserTaxStatementResponse = new UserTaxStatementResponse();
            #region "Request Validation"
            if (string.IsNullOrEmpty(objUserTaxStatementEntity.UserName))
            {
                objUserTaxStatementResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objUserTaxStatementResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objUserTaxStatementResponse;
            }

            if (string.IsNullOrEmpty(objUserTaxStatementEntity.PIN))
            {
                objUserTaxStatementResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objUserTaxStatementResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objUserTaxStatementResponse;
            }

            if (objUserTaxStatementEntity.lstUserTaxStatement.Count == 0)
            {
                objUserTaxStatementResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserTaxStatementInfoRequired;
                objUserTaxStatementResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                return objUserTaxStatementResponse;
            }
            #endregion

            return objUserTaxStatementResponse;
        }
        #endregion

        #region Add User Tax Statement
        public UserTaxStatementResponse AddUserTaxStatement(GetUserTaxStatementEntity objUserTaxStatementEntity)
        {
            UserTaxStatementResponse objUserTaxStatementResponse = new UserTaxStatementResponse();

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            objUserTaxStatementResponse = ValidateAddUserTaxStatement(objUserTaxStatementEntity);

            if (!string.IsNullOrEmpty(objUserTaxStatementResponse.ErrorMsg))
                return objUserTaxStatementResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(objUserTaxStatementEntity.UserName.ToLower().Trim());
                string strPin = Common.Library.GetSafeText(Convert.ToString(objUserTaxStatementEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();
                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objUserTaxStatementResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objUserTaxStatementResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objUserTaxStatementResponse;
                        }

                        List<UserTaxStatementEntity> lstUserTaxEntities = new List<UserTaxStatementEntity>();
                        lstUserTaxEntities = objUserTaxStatementEntity.lstUserTaxStatement;
                        if (lstUserTaxEntities != null)
                        {
                            foreach (UserTaxStatementEntity objUserTaxStatement in objUserTaxStatementEntity.lstUserTaxStatement)
                            {
                                System.Data.Entity.Core.Objects.ObjectParameter paramUserTaxStatementId = new ObjectParameter("UserTaxStatementId", typeof(Int64));
                                System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                try
                                {
                                    UserTaxStatement objUserTaxStatementCheck = new UserTaxStatement();
                                    objUserTaxStatementCheck = (from userTaxCheck in dbml.UserTaxStatements
                                                                where userTaxCheck.DeviceUserTaxStatementID == objUserTaxStatement.DeviceUserTaxStatementID
                                                                select userTaxCheck).FirstOrDefault();

                                    DateTime? dtDateCreated = null;
                                    bool IsValid = true;

                                    try
                                    {
                                        CultureInfo us = new CultureInfo("en-US");
                                        dtDateCreated = DateTime.ParseExact(objUserTaxStatement.CreatedDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                    }
                                    catch (Exception ex)
                                    {
                                        IsValid = false;
                                        log.Error("LN::514 -" + ex?.Message);

                                        #region Audit UserTax Logs
                                        AuditUserTax objAuditUserTax = new AuditUserTax();
                                        objAuditUserTax.UserID = objUserMaster.UserID;
                                        objAuditUserTax.AuditDateTime = DateTime.UtcNow;
                                        objAuditUserTax.UserTaxStatementID = objUserTaxStatement.DeviceUserTaxStatementID;
                                        objAuditUserTax.ErrorMsg = ex.Message.ToString();
                                        AuditUserTaxLog.AddUserTaxLog(objAuditUserTax);
                                        #endregion

                                        lstError.Add(objUserTaxStatement.DeviceUserTaxStatementID + " - " + objUserTaxStatement.CreatedDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate);
                                        sbError.Append(objUserTaxStatement.DeviceUserTaxStatementID + " - " + objUserTaxStatement.CreatedDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate + ",");
                                    }

                                    bool _IsDeleted = false;
                                    if (objUserTaxStatement.IsDeleted == 1)
                                        _IsDeleted = true;

                                    if (objUserTaxStatementCheck == null && IsValid)
                                    {
                                        //objUserTaxStatement.IsDeleted = 0;

                                        dbml.AddUpdateUserTaxStatementIpad(objUserTaxStatement.DeviceUserTaxStatementID, objUserTaxStatement.UserID,
                                               objUserTaxStatement.Title, objUserTaxStatement.Description, objUserMaster.UserID, dtDateCreated, false, _IsDeleted,
                                               paramUserTaxStatementId, paramOutputMessage);


                                        if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                        {
                                            lstSuccess.Add(objUserTaxStatement.DeviceUserTaxStatementID);
                                            sbSuccess.Append(objUserTaxStatement.DeviceUserTaxStatementID + ",");
                                        }
                                        else
                                        {
                                            lstError.Add(objUserTaxStatement.DeviceUserTaxStatementID + " " + paramOutputMessage.Value.ToString());
                                            sbError.Append(objUserTaxStatement.DeviceUserTaxStatementID + " " + paramOutputMessage.Value.ToString() + ",");
                                        }
                                    }
                                    else if (IsValid)
                                    {

                                        dbml.AddUpdateUserTaxStatementIpad(objUserTaxStatement.DeviceUserTaxStatementID, objUserTaxStatement.UserID,
                                               objUserTaxStatement.Title, objUserTaxStatement.Description, objUserMaster.UserID, dtDateCreated, false, _IsDeleted,
                                               paramUserTaxStatementId, paramOutputMessage);

                                        if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                        {
                                            lstSuccess.Add(objUserTaxStatement.DeviceUserTaxStatementID);
                                            sbSuccess.Append(objUserTaxStatement.DeviceUserTaxStatementID + ",");
                                        }
                                        else
                                        {
                                            lstError.Add(objUserTaxStatement.DeviceUserTaxStatementID + " " + paramOutputMessage.Value.ToString());
                                            sbError.Append(objUserTaxStatement.DeviceUserTaxStatementID + " " + paramOutputMessage.Value.ToString() + ",");
                                        }
                                    }
                                    else
                                    {
                                        lstError.Add(objUserTaxStatement.DeviceUserTaxStatementID);
                                        sbError.Append(objUserTaxStatement.DeviceUserTaxStatementID + ",");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    lstError.Add(objUserTaxStatement.DeviceUserTaxStatementID + " " + ex.Message.ToString());
                                    sbError.Append(objUserTaxStatement.DeviceUserTaxStatementID + " " + ex.Message.ToString() + ",");
                                }
                            }

                            objUserTaxStatementResponse.lstSuccess = lstSuccess;
                            objUserTaxStatementResponse.lstError = lstError;

                            objUserTaxStatementResponse.ErrorMsg = string.Empty;
                            objUserTaxStatementResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                            return objUserTaxStatementResponse;
                        }
                        else
                        {
                            objUserTaxStatementResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objUserTaxStatementResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ContactInfoRequired;

                            AuditUserTax objAuditUserTax = new AuditUserTax();
                            objAuditUserTax.UserID = objUserMaster.UserID;
                            objAuditUserTax.AuditDateTime = DateTime.UtcNow;
                            objAuditUserTax.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserTaxStatementInfoRequired;
                            AuditUserTaxLog.AddUserTaxLog(objAuditUserTax);

                            return objUserTaxStatementResponse;
                        }
                    }
                    else
                    {
                        objUserTaxStatementResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objUserTaxStatementResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;

                        AuditUserTax objAuditUserTax = new AuditUserTax();
                        objAuditUserTax.UserID = objUserMaster.UserID;
                        objAuditUserTax.AuditDateTime = DateTime.UtcNow;
                        objAuditUserTax.LoginUserName = strUserName;
                        objAuditUserTax.LoginPassword = strPin;
                        objAuditUserTax.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        AuditUserTaxLog.AddUserTaxLog(objAuditUserTax);

                        return objUserTaxStatementResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("LN::627 -" + ex?.Message);

                try
                {
                    #region Audit Customer Logs
                    string strUserName = Common.Library.GetSafeText(Convert.ToString(objUserTaxStatementEntity.UserName.ToLower().Trim()));
                    string strPin = Common.Library.GetSafeText(Convert.ToString(objUserTaxStatementEntity.PIN.ToLower().Trim()));

                    using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                    {
                        #region Audit UserTax Logs
                        AuditUserTax objAuditUserTax = new AuditUserTax();
                        objAuditUserTax.AuditDateTime = DateTime.UtcNow;
                        objAuditUserTax.LoginUserName = strUserName;
                        objAuditUserTax.LoginPassword = strPin;
                        objAuditUserTax.ErrorMsg = ex.Message.ToString();
                        AuditUserTaxLog.AddUserTaxLog(objAuditUserTax);
                        #endregion
                    }
                    #endregion

                    #region Audit IPAD Sync Logs
                    CommonAuditLog.AddIPADSyncAuditExceptionLog(0, strUserName, strPin, ex.Message.ToString());
                    #endregion
                }
                catch (Exception e)
                {
                }

                objUserTaxStatementResponse.lstSuccess = lstSuccess;
                objUserTaxStatementResponse.lstError = lstError;
                objUserTaxStatementResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objUserTaxStatementResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();

                return objUserTaxStatementResponse;
            }
        }
        #endregion


        #region "Get User customer"

        public List<UserCustomer> GetUserCustomerss()
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                List<UserCustomer> lstUserCustomers = new List<UserCustomer>();

                lstUserCustomers = (from x in dbml.UserCustomers
                                    select x).ToList();

                return lstUserCustomers;
            }

        }
        #endregion

    }
}
