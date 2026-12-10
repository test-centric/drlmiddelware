using DataLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Services
{
    public static class UpdateSyncDate
    {
        #region "Get Sync Date"
        public static DateTime GetSyncDate(String serviceName)
        {
            DateTime dt = Common.Library.GetCurrentCSTTime();
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                dt = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                SugarUpdated objSugarUpdated = new SugarUpdated();

                objSugarUpdated = (from x in dbml.SugarUpdateds
                                   where x.ServiceName.Equals(serviceName, StringComparison.CurrentCultureIgnoreCase)
                                   select x).FirstOrDefault();

                if (objSugarUpdated != null)
                {
                    dt = objSugarUpdated.LastUpdatedDate;
                }
            }
            return dt;
        }
        #endregion

        #region "Set Sync Date"
        public static void SetCurrentSyncDate(String serviceName, DateTime? lastSyncDate = null)
        {

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                SugarUpdated objSugarUpdated = new SugarUpdated();

                objSugarUpdated = (from x in dbml.SugarUpdateds
                                   where x.ServiceName.Equals(serviceName, StringComparison.CurrentCultureIgnoreCase)
                                   select x).FirstOrDefault();

                if (lastSyncDate != null)
                {
                    if (objSugarUpdated != null)
                    {
                        objSugarUpdated.LastUpdatedDate = lastSyncDate.Value;
                        dbml.SaveChanges();
                    }
                    else
                    {
                        objSugarUpdated = new SugarUpdated();
                        objSugarUpdated.ServiceName = serviceName;
                        objSugarUpdated.LastUpdatedDate = lastSyncDate.Value;
                        dbml.SugarUpdateds.Add(objSugarUpdated);
                        dbml.SaveChanges();
                    }
                }
                else
                {
                    if (objSugarUpdated == null)
                    {
                        objSugarUpdated = new SugarUpdated();
                        objSugarUpdated.ServiceName = serviceName;
                        objSugarUpdated.LastUpdatedDate = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault()).AddMinutes(Common.Library.GetSugarTimeDiff());
                        dbml.SugarUpdateds.Add(objSugarUpdated);
                        dbml.SaveChanges();
                    }
                    else
                    {
                        objSugarUpdated.LastUpdatedDate = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault()).AddMinutes(Common.Library.GetSugarTimeDiff());
                        dbml.SaveChanges();
                    }
                }
            }
        }
        #endregion

    }
}
