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

namespace DataLayer.Services
{
    public class CustomerDocumentService
    {
        #region Contructor
        public CustomerDocumentService()
        {
            LogFactory.Configure();
        }
        #endregion


        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(CustomerDocumentService));
        #endregion
        
    }
}
