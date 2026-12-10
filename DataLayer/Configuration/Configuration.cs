using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Configuration
{
    public class Configuration
    {
        private static Configuration _configuration;

        private const string _LoginMethod = "LoginMethod";
        private const string _GetUsersZRTDetails = "GetUsersZRTDetails";
        private const string _CorporatePrograms = "CorporatePrograms";
        private const string _SugarOrders = "SugarOrders";
        private const string _RouteList = "RouteList";
        private const string _Accounts = "Accounts";
        private const string _CallActivities = "CallActivities";
        private const string _Users = "Users";
        private const string _Contacts = "Contacts";
        private const string _Notes = "Notes";
        private const string _CreateDocument = "createDocument";
        private const string _CrmRecordPerPage = "CrmRecordPerPage";
        private const string _GetAccountListWithRelatedData = "getAccountListwithRelatedData";
        private const string _AccountGetInfoApi = "AccountGetInfoApi";
        private const string _GetContactListWithRelatedData = "getContactListwithRelatedData";
        private const string _GetNoteListWithRelatedData = "getNoteListwithRelatedData";
        private const string _GetRouteListWithRelatedData = "getRouteListswithRelatedData";
        private const string _GetVripListWithRelatedData = "getVripListwithRelatedData";
        private const string _GetTravelListWithRelatedData = "getTravelListwithRelatedData";
        private const string _Vrip = "Vrip";
        private const string _Travel = "Travel";
        private const string _Promotion = "Promotion";
        private const string _ContractProgram = "ContractProgram";
        private const string _DefaultPagingLot = "DefaultPagingLot";
        private const string _CallActivityPagingLot = "CallActivityPagingLot";
        private const string _ServicePath = "ServicePath";
        private const string _WebBaseUrl = "WebBaseUrl";
        private const string _ProductImageServicePath = "ProductImageServicePath";

        private Configuration() { }

        public static Configuration Instance
        {
            get
            {
                if (_configuration == null)
                {
                    _configuration = new Configuration();
                }
                return _configuration;
            }
        }
        //public String SugarURL()
        //{
        //    return GetAppSettingByKey(_SugarURL);
        //}

        public String CrmRecordPerPage()
        {
            return GetAppSettingByKey(_CrmRecordPerPage, "50");
        }

        public String LoginMethod()
        {
            return GetAppSettingByKey(_LoginMethod, "oauth2/token");
        }
        public String GetUsersZRTDetails()
        {
            return GetAppSettingByKey(_GetUsersZRTDetails, "GetUsersZRTDetails");
        }
        public String CorporatePrograms()
        {
            return GetAppSettingByKey(_CorporatePrograms, "CorporatePrograms");
        }
        public String SugarOrders()
        {
            return GetAppSettingByKey(_SugarOrders, "Orders");
        }
        public String RouteList()
        {
            return GetAppSettingByKey(_RouteList, "RouteList");
        }
        public String Accounts()
        {
            return GetAppSettingByKey(_Accounts, "Accounts");
        }
        public String CallActivities()
        {
            return GetAppSettingByKey(_CallActivities, "CallActivities");
        }
        public String Users()
        {
            return GetAppSettingByKey(_Users, "Users");
        }
        public String Contacts()
        {
            return GetAppSettingByKey(_Contacts, "Contacts");
        }
        public String Notes()
        {
            return GetAppSettingByKey(_Notes, "Notes");
        }
        public String GetAccountListWithRelatedData()
        {
            return GetAppSettingByKey(_GetAccountListWithRelatedData, "getAccountListwithRelatedData");
        }
        public String AccountGetInfoApi()
        {
            return GetAppSettingByKey(_AccountGetInfoApi, "AccountGetInfoApi");
        }
        public String GetContactListWithRelatedData()
        {
            return GetAppSettingByKey(_GetContactListWithRelatedData, "getContactListwithRelatedData");
        }
        public String GetNoteListWithRelatedData()
        {
            return GetAppSettingByKey(_GetNoteListWithRelatedData, "getNoteListwithRelatedData");
        }
        public String GetRouteListWithRelatedData()
        {
            return GetAppSettingByKey(_GetRouteListWithRelatedData, "getRouteListswithRelatedData");
        }
        public String GetVripListWithRelatedData()
        {
            return GetAppSettingByKey(_GetVripListWithRelatedData, "getVripListswithRelatedData");
        }
        public String GetTravelListWithRelatedData()
        {
            return GetAppSettingByKey(_GetTravelListWithRelatedData, "getTravelListwithRelatedData");
        }
        public String CreateDocument()
        {
            return GetAppSettingByKey(_CreateDocument, "createDocument");
        }
        public String Vrip()
        {
            return GetAppSettingByKey(_Vrip, "Vrip");
        }
        public String Travel()
        {
            return GetAppSettingByKey(_Travel, "Travel");
        }
        public String Promotion()
        {
            return GetAppSettingByKey(_Promotion, "Promotions");
        }
        public String ContractProgram()
        {
            return GetAppSettingByKey(_ContractProgram, "ContractsPrograms");
        }
        public String DefaultPagingLot()
        {
            return GetAppSettingByKey(_DefaultPagingLot, "DefaultPagingLot");
        }
        public String CallActivityPagingLot()
        {
            return GetAppSettingByKey(_CallActivityPagingLot, "CallActivityPagingLot");
        }

        public String ServicePath()
        {
            return GetAppSettingByKey(_ServicePath, "ServicePath");
        }

        public String WebBaseUrl()
        {
            return GetAppSettingByKey(_WebBaseUrl, "WebBaseUrl");
        }

        public String ProductImageServicePath()
        {
            return GetAppSettingByKey(_ProductImageServicePath, "ProductImageServicePath");
        }
        #region Private Method
        private String GetAppSettingByKey(String key, String defaultValue = null)
        {
            String configValue = defaultValue;
            if (String.IsNullOrEmpty(key))
            {
                return configValue;
            }
            else
            {
                if (ConfigurationManager.AppSettings.HasKeys() && ConfigurationManager.AppSettings.AllKeys.Where(x => x.Equals(key)).Count() > 0)
                {

                    configValue = ConfigurationManager.AppSettings.GetValues(key).FirstOrDefault();
                }
            }
            return configValue;
        }
        #endregion
    }
}
