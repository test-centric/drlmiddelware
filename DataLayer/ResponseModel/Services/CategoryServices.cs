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
    public class CategoryServices
    {
        #region Contructor
        public CategoryServices()
        {
            LogFactory.Configure();
        }
        #endregion


        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(CategoryServices));
        #endregion


        public List<CategoryMaster> GetCategory()
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                List<CategoryMaster> lstCat = (from x in dbml.CategoryMasters
                                               select x).ToList();

                return lstCat;
            }
        }


        public List<CategoryMasterEntity> GetCategoryLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                #region "Get Categories"
                List<CategoryMasterEntity> lstCats = (from x in dbml.CategoryMasters
                                                      where x.UpdatedDate > dtStartDate
                                                      select new CategoryMasterEntity
                                                      {
                                                          CategoryID = x.CategoryID,
                                                          Categoryname = x.CategoryName,
                                                          ParentCategoryID = x.ParentCategoryID,
                                                          status = x.CategoryStatus,
                                                          ImageFileName = x.ImageFilePath,
                                                          PromoID = x.PromoID,
                                                          LangID = x.LangID,
                                                          Priority = x.Priority,
                                                          UpdatedDate = x.UpdatedDate,
                                                          ERPCategoryID = x.ERPCategoryID == null ? 0 : x.ERPCategoryID.Value
                                                          //ImageFileNameStream = x.ImageFilePath != null ? Common.Library.GetFileByteStream(x.ImageFilePath, (int)Common.Library.FileType.Category) : string.Empty,
                                                      }).ToList();



                lstCats = (from x in lstCats
                           select new CategoryMasterEntity
                           {
                               CategoryID = x.CategoryID,
                               Categoryname = x.Categoryname,
                               ParentCategoryID = x.ParentCategoryID,
                               status = x.status,
                               ImageFileName = x.ImageFileName,
                               PromoID = x.PromoID,
                               LangID = x.LangID,
                               Priority = x.Priority,
                               UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                               ERPCategoryID = x.ERPCategoryID
                               //ImageFileNameStream = x.ImageFileNameStream,
                           }).ToList();

                //here
                //objLoginResponse.lstcat = lstCats;
                return lstCats;
                #endregion
            }

        }
    }
}
