using DataLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel.Services
{
    public static class AuditCustomerLog
    {
        public static void AddCustomerLog(AuditCustomer objAuditCustomer)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                dbml.AuditCustomers.Add(objAuditCustomer);
                dbml.SaveChanges();
            }
        }
    }

    public static class AuditContactLog
    {
        public static void AddContactLog(AuditContact objAuditContact)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                dbml.AuditContacts.Add(objAuditContact);
                dbml.SaveChanges();
            }
        }
    }

    public static class AuditUserTaxLog
    {
        public static void AddUserTaxLog(AuditUserTax objAuditUserTax)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                dbml.AuditUserTaxes.Add(objAuditUserTax);
                dbml.SaveChanges();
            }
        }
    }

    public static class CommonAuditLog
    {
        #region AddIPADSyncAuditLog
        public static void AddIPADSyncAuditLog(IPADSyncData objIPADSyncData)
        {
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    dbml.IPADSyncDatas.Add(objIPADSyncData);
                    dbml.SaveChanges();
                }
            }
            catch (Exception ex)
            {
            
            }
        }
        #endregion

        #region AddIPADSyncAuditLog
        public static void AddIPADSyncAuditExceptionLog(long UserID, string strUserName, string strPassword, string exMessage, string versionNumber = null)
        {
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    IPADSyncData objIPADSyncData = new IPADSyncData();
                    if (UserID > 0)
                        objIPADSyncData.UserId = UserID;
                    else
                        objIPADSyncData.UserId = 0;
                    objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;

                    if (!string.IsNullOrEmpty(strUserName))
                        objIPADSyncData.LoginUserName = strUserName;
                    if (!string.IsNullOrEmpty(strPassword))
                        objIPADSyncData.LoginPassword = strPassword;

                    objIPADSyncData.ErrorMsg = exMessage;
                    objIPADSyncData.VersionNumber = versionNumber;

                    dbml.IPADSyncDatas.Add(objIPADSyncData);
                    dbml.SaveChanges();
                }
            }
            catch (Exception ex)
            {

            }
        }
        #endregion


        #region AddIPADSyncAuditCustomerLog
        public static void AddIPADSyncCustomerProductLog(long UserID, int CustomerCount, string CustomerSuccessCount, string CustomerErrorCount)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                IPADSyncData objIPADSyncData = new IPADSyncData();
                objIPADSyncData.UserId = UserID;
                objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                objIPADSyncData.LoginProduct = CustomerCount;
                objIPADSyncData.SuccessMsg = CustomerSuccessCount;
                objIPADSyncData.ErrorMsg = CustomerErrorCount;

                dbml.IPADSyncDatas.Add(objIPADSyncData);
                dbml.SaveChanges();
            }
        }
        #endregion

        #region AddIPADSyncAuditCustomerLog
        public static void AddIPADSyncAuditCustomerLog(long UserID, int CustomerCount, string CustomerSuccessCount, string CustomerErrorCount)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                IPADSyncData objIPADSyncData = new IPADSyncData();
                objIPADSyncData.UserId = UserID;
                objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                objIPADSyncData.AddEditCustomer = CustomerCount;
                objIPADSyncData.SuccessMsg = CustomerSuccessCount;
                objIPADSyncData.ErrorMsg = CustomerErrorCount;

                dbml.IPADSyncDatas.Add(objIPADSyncData);
                dbml.SaveChanges();
            }
        }
        #endregion

        #region AddIPADSyncAuditContactLog
        public static void AddIPADSyncAuditContactLog(long UserID, int ContactCount, string ContactSuccessCount, string ContactErrorCount)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                IPADSyncData objIPADSyncData = new IPADSyncData();
                objIPADSyncData.UserId = UserID;
                objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                objIPADSyncData.AddEditContact = ContactCount;
                objIPADSyncData.SuccessMsg = ContactSuccessCount;
                objIPADSyncData.ErrorMsg = ContactErrorCount;

                dbml.IPADSyncDatas.Add(objIPADSyncData);
                dbml.SaveChanges();
            }
        }
        #endregion

        #region AddIPADSyncCustomerDocumentLog
        public static void AddIPADSyncCustomerDocumentLog(long UserID, int CustomerDocumentCount, string CustomerDocumentSuccessCount, string CustomerDocumentErrorCount, int Mode)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                IPADSyncData objIPADSyncData = new IPADSyncData();
                objIPADSyncData.UserId = UserID;
                objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                if (Mode == 1)
                    objIPADSyncData.AddCustomerDocument = CustomerDocumentCount;
                else if (Mode == 2)
                    objIPADSyncData.DeleteCustomerDocument = CustomerDocumentCount;
                objIPADSyncData.SuccessMsg = CustomerDocumentSuccessCount;
                objIPADSyncData.ErrorMsg = CustomerDocumentErrorCount;

                dbml.IPADSyncDatas.Add(objIPADSyncData);
                dbml.SaveChanges();
            }
        }
        #endregion

        #region AddIPADSyncAuditOrderLog
        public static void AddIPADSyncAuditOrderLog(long UserID, int OrderCount, string OrderSuccessCount, string OrderErrorCount)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                IPADSyncData objIPADSyncData = new IPADSyncData();
                objIPADSyncData.UserId = UserID;
                objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                objIPADSyncData.AddOrder = OrderCount;
                objIPADSyncData.SuccessMsg = OrderSuccessCount;
                objIPADSyncData.ErrorMsg = OrderErrorCount;

                dbml.IPADSyncDatas.Add(objIPADSyncData);
                dbml.SaveChanges();
            }
        }
        #endregion

        #region AddIPADSyncAuditCallActivityLog
        public static void AddIPADSyncAuditCallActivityLog(long UserID, int CallActivityCount, string CallActivitySuccessCount, string CallActivityErrorCount, int Mode)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                IPADSyncData objIPADSyncData = new IPADSyncData();
                objIPADSyncData.UserId = UserID;
                objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                if (Mode == 1)
                    objIPADSyncData.AddEditCallActivity = CallActivityCount;
                else if (Mode == 2)
                    objIPADSyncData.DeleteCallActivity = CallActivityCount;

                objIPADSyncData.SuccessMsg = CallActivitySuccessCount;
                objIPADSyncData.ErrorMsg = CallActivityErrorCount;

                dbml.IPADSyncDatas.Add(objIPADSyncData);
                dbml.SaveChanges();
            }
        }
        #endregion

        #region AddIPADSyncAuditScheduleRouteLog
        public static void AddIPADSyncAuditScheduleRouteLog(long UserID, int ScheduleRouteCount, string ScheduleRouteSuccessCount, string ScheduleRouteErrorCount, int Mode)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                IPADSyncData objIPADSyncData = new IPADSyncData();
                objIPADSyncData.UserId = UserID;
                objIPADSyncData.SyncCurrentDateTime = DateTime.UtcNow;
                if (Mode == 1)
                    objIPADSyncData.AddEditScheduleRoute = ScheduleRouteCount;
                else if (Mode == 2)
                    objIPADSyncData.DeleteScheduleRoutes = ScheduleRouteCount;

                objIPADSyncData.SuccessMsg = ScheduleRouteSuccessCount;
                objIPADSyncData.ErrorMsg = ScheduleRouteErrorCount;

                dbml.IPADSyncDatas.Add(objIPADSyncData);
                dbml.SaveChanges();
            }
        }
        #endregion
    }
}
