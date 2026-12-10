using DataLayer.Model;
using DataLayer.ResponseModel;
using DataLayer.MetaData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using log4net;


namespace DataLayer.Services
{
    public class ProductCatalogServices
    {
        #region Contructor
        public ProductCatalogServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(ProductCatalogServices));
        #endregion

        #region "Get Category"

        /// <summary>
        /// To Get Categories
        /// Pass 0 to get All Categories
        /// </summary>
        /// <param name="objCategoryMasterEntity"></param>
        /// <returns></returns>
        public ProductCatalogResponse GetCategory(CategoryUserMasterEntity objCategoryMasterEntity)
        {
            ProductCatalogResponse objProductCatalogResponse = new ProductCatalogResponse();
            try
            {
                #region "Request Validation"
                if (string.IsNullOrEmpty(objCategoryMasterEntity.UserName))
                {
                    objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductCatalogResponse;
                }

                if (string.IsNullOrEmpty(objCategoryMasterEntity.PIN))
                {
                    objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductCatalogResponse;
                }

                if (string.IsNullOrEmpty(objCategoryMasterEntity.UpdateDate))
                    objCategoryMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                else
                {
                    CultureInfo us = new CultureInfo("en-US");
                    try
                    {
                        objCategoryMasterEntity.UpdatedDate = DateTime.ParseExact(objCategoryMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);

                        if (objCategoryMasterEntity.UpdatedDate > Common.Library.GetCurrentCSTTime())
                        {
                            objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                            objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                            return objProductCatalogResponse;
                        }
                    }
                    catch
                    {
                        objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                        objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        return objProductCatalogResponse;
                    }
                }

                #endregion

                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCategoryMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCategoryMasterEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    //if (objUserMaster != null)
                    //{
                    //    List<CategoryUserMasterEntity> lstCats = new List<CategoryUserMasterEntity>();
                    //                               lstCats = (from x in dbml.GetCatRoleWise(objUserMaster.RoleID)
                    //                   where x.UpdatedDate > objCategoryMasterEntity.UpdatedDate
                    //                   && (objCategoryMasterEntity.CategoryID == 0  || x.CategoryID == objCategoryMasterEntity.CategoryID)
                    //                   select new CategoryUserMasterEntity
                    //                                              {

                    //                                                  CategoryID = x.CategoryID,
                    //                                                  Categoryname = x.CategoryName,
                    //                                                  ParentCategoryID = x.ParentCategoryID,
                    //                                                  status = x.CategoryStatus,
                    //                                                  ImageFileName = x.ImageFilePath,
                    //                                                  PromoID = x.PromoID,
                    //                                                  LangID = x.LangID,
                    //                                                  Priority = x.Priority,
                    //                                                  UpdateDate = x.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat)
                    //                                              }).ToList();
                    //        objProductCatalogResponse.lstCategory = lstCats;
                        

                    //    if (lstCats == null || lstCats.Count == 0)
                    //    {
                    //        objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                    //        objProductCatalogResponse.ErrorMsg = string.Empty;
                    //    }
                    //    else
                    //    {
                    //        objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                    //        objProductCatalogResponse.ErrorMsg = string.Empty;
                    //        objProductCatalogResponse.lstCategory = lstCats;
                    //    }
                    //}
                    //else
                    //{
                    //    objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                    //    objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                    //    return objProductCatalogResponse;
                    //}

                }
                return objProductCatalogResponse;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objProductCatalogResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objProductCatalogResponse;
            }
        }

        #endregion

        #region "Get Brands From CategoryID"

        /// <summary>
        /// Get Brands Of Specific Category
        /// </summary>
        /// <param name="objCategoryMasterEntity"></param>
        /// <returns></returns>
        public ProductCatalogResponse GetBrandsFromCategoryID(CategoryUserMasterEntity objCategoryMasterEntity)
        {
            ProductCatalogResponse objProductCatalogResponse = new ProductCatalogResponse();
            try
            {
                List<CustomBrandStyleMasterEntity> lstBrands = new List<CustomBrandStyleMasterEntity>();

                #region "Request Validation"
                if (string.IsNullOrEmpty(objCategoryMasterEntity.UserName))
                {
                    objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductCatalogResponse;
                }

                if (string.IsNullOrEmpty(objCategoryMasterEntity.PIN))
                {
                    objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductCatalogResponse;
                }

                if (string.IsNullOrEmpty(objCategoryMasterEntity.UpdateDate))
                    objCategoryMasterEntity.UpdatedDate = new DateTime(1900, 1, 1);
                else
                {
                    CultureInfo us = new CultureInfo("en-US");
                    try
                    {
                        objCategoryMasterEntity.UpdatedDate = DateTime.ParseExact(objCategoryMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);

                        if (objCategoryMasterEntity.UpdatedDate > Common.Library.GetCurrentCSTTime())
                        {
                            objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                            objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                            return objProductCatalogResponse;
                        }
                    }
                    catch
                    {
                        objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                        objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                        return objProductCatalogResponse;
                    }
                }
                #endregion

                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCategoryMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCategoryMasterEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        //Get All Brands
                        lstBrands = (from brandstyle in dbml.GetBrandsRoleWise(objUserMaster.RoleID)
                                     where brandstyle.IsBrand == true && brandstyle.UpdatedDate > objCategoryMasterEntity.UpdatedDate
                                     && (objCategoryMasterEntity.CategoryID == 0 || brandstyle.ParentID == objCategoryMasterEntity.CategoryID)
                                      && (objCategoryMasterEntity.BrandID == 0 || brandstyle.BrandIStyleID == objCategoryMasterEntity.BrandID)
                                     select new CustomBrandStyleMasterEntity
                                     {
                                         BrandIStyleID = brandstyle.BrandIStyleID,
                                         BrandStyleName = brandstyle.BrandStyleName,
                                         ParentID = brandstyle.ParentID,
                                         IsBrand = brandstyle.IsBrand,
                                         Status = brandstyle.Status,
                                         PromoID = brandstyle.PromoID,
                                         LangID = brandstyle.LangID,
                                         Priority = brandstyle.Priority,
                                         UpdateDateTime = brandstyle.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                         ImageFileName = brandstyle.ImageFilePath,
                                         Description = brandstyle.Description                                         
                                     }).ToList();

                        //foreach (CustomBrandStyleMasterEntity obj in lstBrands)
                        //{
                        //    obj.ImageFileNameStream = obj.ImageFileName != null ? Common.Library.GetFileByteStream(obj.ImageFileName, (int)Common.Library.FileType.BrandStyle) : string.Empty;
                        //}

                        objProductCatalogResponse.lstBrand = lstBrands;

                        if (lstBrands == null || lstBrands.Count == 0)
                        {
                            objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objProductCatalogResponse.ErrorMsg = string.Empty;
                        }
                        else
                        {
                            objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objProductCatalogResponse.ErrorMsg = string.Empty;
                            objProductCatalogResponse.lstBrand = lstBrands;
                        }
                    }
                    else
                    {
                        objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objProductCatalogResponse;
                    }
                }
                return objProductCatalogResponse;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objProductCatalogResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objProductCatalogResponse;
            }
        }

        #endregion

        #region "Get Styles From Brand Id"
        /// <summary>
        /// Get Styles For Specific Brand
        /// </summary>
        /// <param name="objStyleMasterEntity"></param>
        /// <returns></returns>
        public ProductCatalogResponse GetStylesFromBrandID(BrandStyleMasterEntity objStyleMasterEntity)
        {
            ProductCatalogResponse objProductCatalogResponse = new ProductCatalogResponse();
            try
            {
                List<CustomBrandStyleMasterEntity> lstStyles = new List<CustomBrandStyleMasterEntity>();

                #region "Request Validation"
                if (string.IsNullOrEmpty(objStyleMasterEntity.UserName))
                {
                    objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                    objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductCatalogResponse;
                }

                if (string.IsNullOrEmpty(objStyleMasterEntity.PIN))
                {
                    objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                    objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                    return objProductCatalogResponse;
                }

                if (string.IsNullOrEmpty(objStyleMasterEntity.UpdateDate))
                    objStyleMasterEntity.UpdatedDateTime = new DateTime(1900, 1, 1);
                else
                {
                    CultureInfo us = new CultureInfo("en-US");
                    try
                    {
                        objStyleMasterEntity.UpdatedDateTime = DateTime.ParseExact(objStyleMasterEntity.UpdateDate, Common.StatusErrorResponses.ResponseDateFormat, us);

                        if (objStyleMasterEntity.UpdatedDateTime > Common.Library.GetCurrentCSTTime())
                        {
                            objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UpdateDateShouldNotGreaterThanCurrentTime;
                            objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                            return objProductCatalogResponse;
                        }
                    }
                    catch
                    {
                        objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate;
                        objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                        return objProductCatalogResponse;
                    }
                }
                #endregion

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strUserName = Common.Library.GetSafeText(Convert.ToString(objStyleMasterEntity.UserName.ToLower().Trim()));
                    string strPin = Common.Library.GetSafeText(Convert.ToString(objStyleMasterEntity.PIN.ToLower().Trim()));


                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        lstStyles = (from brandstyle in dbml.GetStylesRoleWise(objUserMaster.RoleID)
                                     where brandstyle.IsBrand == false
                                     && (objStyleMasterEntity.BrandID == 0 || brandstyle.ParentID == objStyleMasterEntity.BrandID)
                                     && (objStyleMasterEntity.StyleID == 0 || brandstyle.BrandIStyleID == objStyleMasterEntity.StyleID)
                                     && brandstyle.UpdatedDate > objStyleMasterEntity.UpdatedDateTime
                                     select new CustomBrandStyleMasterEntity
                                     {
                                         BrandIStyleID = brandstyle.BrandIStyleID,
                                         BrandStyleName = brandstyle.BrandStyleName,
                                         ParentID = brandstyle.ParentID,
                                         IsBrand = brandstyle.IsBrand,
                                         Status = brandstyle.Status,
                                         PromoID = brandstyle.PromoID,
                                         LangID = brandstyle.LangID,
                                         Priority = brandstyle.Priority,
                                         UpdatedDate = brandstyle.UpdatedDate,
                                         Description = brandstyle.Description

                                     }).ToList();

                        lstStyles = (from brandstyle in lstStyles
                                     select new CustomBrandStyleMasterEntity
                                     {
                                         BrandIStyleID = brandstyle.BrandIStyleID,
                                         BrandStyleName = brandstyle.BrandStyleName,
                                         ParentID = brandstyle.ParentID,
                                         IsBrand = brandstyle.IsBrand,
                                         Status = brandstyle.Status,
                                         PromoID = brandstyle.PromoID,
                                         LangID = brandstyle.LangID,
                                         Priority = brandstyle.Priority,
                                         UpdateDateTime = brandstyle.UpdatedDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                         Description = brandstyle.Description
                                     }).ToList();



                        if (lstStyles == null || lstStyles.Count == 0)
                        {
                            objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.NoStyleForThisBrand;
                        }
                        else
                        {
                            objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objProductCatalogResponse.ErrorMsg = string.Empty;
                            objProductCatalogResponse.lstStyle = lstStyles;
                        }
                    }
                    else
                    {

                        objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objProductCatalogResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objProductCatalogResponse;
                    }

                }
                return objProductCatalogResponse;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objProductCatalogResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objProductCatalogResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objProductCatalogResponse;

            }
            #endregion

        }
    }
}


