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

namespace DataLayer.Services
{
    public class IPADSyncService
    {
        #region Contructor
        public IPADSyncService()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(IPADSyncService));
        #endregion


        #region "Sync Logs"
        /// <summary>
        /// To Sync Logs
        /// </summary>
        public void AddLogs(IPADSyncData objIPADSyncData)
        {   
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {   
                dbml.IPADSyncDatas.Add(objIPADSyncData);
                dbml.SaveChanges();
            }
        }
        #endregion

    }
}




