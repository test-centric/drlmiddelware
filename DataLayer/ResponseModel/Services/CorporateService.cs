using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.MetaData;
using DataLayer.Model;
using DataLayer.ResponseModel;
using Common.Extension;
using System.Data.Entity.Core.Objects;
using log4net;
namespace DataLayer.Services
{
    public class CorporateService
    {
        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(CorporateService));
        List<string> lstSuccess = new List<string>();
        List<string> lstError = new List<string>();
        #endregion

        #region "Update Sugar Corporate Program Ids"
        public void UpdateSugarVripId(Int64 VripId, string strSugarId)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                Vrip objVrip = (from x in dbml.Vrips
                                where x.VripID == VripId
                                select x).FirstOrDefault();


                objVrip.SugarId = strSugarId;
                objVrip.IsExported = true;
                dbml.SaveChanges();
            }
        }

        public void UpdateSugarTravelId(Int64 TravelId, string strSugarId)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                Travel objTravel = (from x in dbml.Travels
                                    where x.TravelID == TravelId
                                    select x).FirstOrDefault();


                objTravel.SugarId = strSugarId;
                objTravel.IsExported = true;
                dbml.SaveChanges();
            }
        }

        public void UpdateSugarPromotionId(Int64 PromotionId, string strSugarId)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                Promotion objPromotion = (from x in dbml.Promotions
                                          where x.PromotionID == PromotionId
                                          select x).FirstOrDefault();


                objPromotion.SugarId = strSugarId;
                objPromotion.IsExported = true;
                dbml.SaveChanges();
            }
        }

        public void UpdateSugarContractProgramId(Int64 ContractProgramId, string strSugarId)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                ContractProgram objContractProgram = (from x in dbml.ContractPrograms
                                                      where x.ContractProgramID == ContractProgramId
                                                      select x).FirstOrDefault();


                objContractProgram.SugarId = strSugarId;
                objContractProgram.IsExported = true;
                dbml.SaveChanges();
            }
        }
        #endregion

        #region "Get Sugar Corporate Program"
        public List<SugarCorporateOrder> GetSugarCorporateProgram()
        {
            List<SugarCorporateOrder> lstSugarCrporateProgram = new List<SugarCorporateOrder>();
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                lstSugarCrporateProgram = (from CP in dbml.GetCorporateProgramForSugar()
                                           select new SugarCorporateOrder
                                           {
                                               corporateprogramid = CP.CorporateProgramId,
                                               Name = CP.Name,
                                               Description = CP.Description,
                                               Number = CP.Number,
                                               Plan = CP.Plan,
                                               Year = CP.Year,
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
                                               AccountID = Convert.ToString(CP.AccountID),
                                               Vrip = CP.Vrip,
                                               Level = CP.Level,
                                               PD = CP.PD,
                                               Cs_Lyr = CP.Cs_Lyr,
                                               Target = CP.Target,
                                               Cs_Ytd = CP.Cs_Ytd,
                                               Cs_Needed = CP.Cs_Needed,
                                               Qualified = CP.Qualified,
                                               Rebate = CP.Rebate,
                                               contact_id = Convert.ToString(CP.ContactID),
                                               Strret_Address = CP.Strret_Address,
                                               Zip = CP.Zip,
                                               Vrip_Year = CP.Vrip_Year
                                           }).ToList();
            }

            return lstSugarCrporateProgram;
        }
        #endregion

        #region "Update Corporate Program Update Date"
        public void SetSyncDate(string objServiceName, DateTime? syncDate = null)
        {
            UpdateSyncDate.SetCurrentSyncDate(objServiceName, syncDate);
        }
        #endregion

    }
}
