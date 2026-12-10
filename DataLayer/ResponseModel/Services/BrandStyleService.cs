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

    public class BrandStyleService
    {
        #region Contructor
        public BrandStyleService()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(BrandStyleService));
        #endregion


        #region "Get Brands"
        public List<BrandStyleMaster> GetBrands()
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                List<BrandStyleMaster> lstbrand = (from x in dbml.BrandStyleMasters
                                                   select x).ToList();

                return lstbrand;
            }
        }
        #endregion

        #region "Get Brands Login"
        public List<BrandMasterEntity> GetBrandsLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<BrandMasterEntity> lstBrands = (from x in dbml.BrandStyleMasters
                                                     where x.UpdatedDate > dtStartDate
                                                     && x.IsBrand == true
                                                     orderby x.BrandIStyleID
                                                     select new BrandMasterEntity
                                                     {
                                                         BrandID = x.BrandIStyleID,
                                                         BrandName = x.BrandStyleName,
                                                         CategoryID = x.ParentID,
                                                         ImageFileName = x.ImageFilePath,
                                                         status = x.Status,
                                                         PromoID = x.PromoID,
                                                         LangID = x.LangID,
                                                         Priority = x.Priority,
                                                         UpdatedDate = x.UpdatedDate,
                                                         Description = x.Description,
                                                         IsDeleted = x.IsDeleted,
                                                         IsPopOrder = x.IsPopOrder,
                                                         SortOrder = x.SortOrder
                                                         //ImageFileNameStream = x.ImageFilePath != null ? Common.Library.GetFileByteStream(x.ImageFilePath, (int)Common.Library.FileType.BrandStyle) : string.Empty,
                                                     }).ToList();

                lstBrands = (from x in lstBrands
                             select new BrandMasterEntity
                             {
                                 BrandID = x.BrandID,
                                 BrandName = x.BrandName,
                                 CategoryID = x.CategoryID,
                                 ImageFileName = x.ImageFileName,
                                 status = x.status,
                                 PromoID = x.PromoID,
                                 LangID = x.LangID,
                                 Priority = x.Priority,
                                 UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                 Description = x.Description,
                                 IsDeleted = x.IsDeleted,
                                 IsPopOrder = x.IsPopOrder,
                                 SortOrder = x.SortOrder
                                 //ImageFileNameStream = x.ImageFileNameStream
                             }).ToList();

                return lstBrands;
            }
        }
        #endregion

        #region "Get Styles Login"
        public List<BrandMasterEntity> GetStylesLogin(UserMaster objUserMaster, DateTime dtStartDate)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<BrandMasterEntity> lstStyles = (from x in dbml.StyleMasters
                                                     where x.UpdatedDate > dtStartDate
                                                     orderby x.StyleID
                                                     select new BrandMasterEntity
                                                     {
                                                         BrandID = x.StyleID,
                                                         BrandName = x.StyleName,
                                                         CategoryID = x.ParentID,
                                                         //ImageFileName = x.ImageFileName,
                                                         status = x.Status,
                                                         PromoID = x.PromoID,
                                                         LangID = x.LangID,
                                                         Priority = x.Priority,
                                                         UpdatedDate = x.UpdatedDate
                                                     }).ToList();

                lstStyles = (from x in lstStyles
                             select new BrandMasterEntity
                             {
                                 StyleID = x.BrandID,
                                 StyleName = x.BrandName,
                                 CategoryID = x.CategoryID,
                                 //ImageFileName = x.ImageFileName,
                                 status = x.status,
                                 PromoID = x.PromoID,
                                 LangID = x.LangID,
                                 Priority = x.Priority,
                                 UpdatedDate = x.UpdatedDate
                             }).ToList();

                return lstStyles;
            }
        }
        #endregion


    }
}
