using System;
using System.Collections.Generic;
using System.Linq;
using DataLayer.ResponseModel;
using DataLayer.Model;
using DataLayer.MetaData;
using System.Globalization;
using log4net;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Net;
using Common;
using System.Data.SqlClient;
using Common.Extension;
using System.Runtime.Serialization;

namespace DataLayer.Services
{


    [DataContract]
    public class AutheticateUser
    {
        [DataMember(Name = "username", EmitDefaultValue = false)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false)]
        public string PIN { get; set; }

        [DataMember(Name = "autheticateerrmsg", EmitDefaultValue = false)]
        public string AutheticateErrorMsg { get; set; }
    }

    public static class CommonService
    {
        #region "Get Current UTC Time"

        public static DateTime GetCurrentUTCTime()
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                return Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
            }
        }

        #endregion        

        #region "Get User Authorize for Trimmed SQLLITE"

        public static bool IsUserAuthorizeFor2YearTrimmedSqlLite(long userId)
        {
            bool result = true;
            string trimmedUsers = Common.Library.GetConfigValue("TrimmedSqlLiteGenerationForUsers");
            if (!string.IsNullOrWhiteSpace(trimmedUsers))
            {
                IEnumerable<long> users = trimmedUsers.Split(new char[] { ',' }).Select(x => Convert.ToInt64(x));
                result = users.Any(x => x == userId);
            }
            return result;
        }

        #endregion    
    }
}
