using DataLayer.MetaData;
using DataLayer.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace DataLayer.ResponseModel.Web
{
    public class POPCategoryService
    {
        #region Global Variable

        private readonly POPCategoryResponse _objPOPCategoryResponse;

        #endregion Global Variable

        #region Constructor

        public POPCategoryService()
        {
            _objPOPCategoryResponse = new POPCategoryResponse();
        }

        #endregion Constructor

        #region Get POP Data By BrandIStyleId

        public POPCategoryResponse GetPOPCategoryData(string BrandIStyleIds)
        {
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    if (!string.IsNullOrEmpty(BrandIStyleIds))
                    {
                        _objPOPCategoryResponse.lstLnkPOPItems = (from lnkPOPItem in dbml.GetPOPCategoryData(BrandIStyleIds)
                                                                  select new LnkPopItems
                                                                  {
                                                                      ID = lnkPOPItem.ID,
                                                                      BrandIStyleID = lnkPOPItem.BrandIStyleID,
                                                                      ProductID = lnkPOPItem.ProductID,
                                                                      IsDeleted = lnkPOPItem.IsDeleted,
                                                                      CreatedDate = lnkPOPItem.CreatedDate,
                                                                      CreatedBy = lnkPOPItem.CreatedBy,
                                                                      UpdatedDate = lnkPOPItem.UpdatedDate,
                                                                      UpdatedBy = lnkPOPItem.UpdatedBy,
                                                                      ProductName = lnkPOPItem.ProductName,
                                                                      Description = lnkPOPItem.Description
                                                                  }).ToList();
                    }
                    else
                    {
                        _objPOPCategoryResponse.lstLnkPOPItems = (from lnkPOPItem in dbml.LnkPOPItems
                                                                  join product in dbml.ProductMasters on lnkPOPItem.ProductID equals product.ProductID
                                                                  into resultedData
                                                                  where lnkPOPItem.IsDeleted != true
                                                                  from finalResultData in resultedData.DefaultIfEmpty()
                                                                  select new LnkPopItems
                                                                  {
                                                                      ID = lnkPOPItem.ID,
                                                                      BrandIStyleID = lnkPOPItem.BrandIStyleID,
                                                                      ProductID = lnkPOPItem.ProductID,
                                                                      IsDeleted = lnkPOPItem.IsDeleted,
                                                                      CreatedDate = lnkPOPItem.CreatedDate,
                                                                      CreatedBy = lnkPOPItem.CreatedBy,
                                                                      UpdatedDate = lnkPOPItem.UpdatedDate,
                                                                      UpdatedBy = lnkPOPItem.UpdatedBy,
                                                                      ProductName = finalResultData.ProductName,
                                                                      Description = finalResultData.Description
                                                                  }).ToList();
                    }

                }
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                _objPOPCategoryResponse.ErrorMsg = string.Empty;
                return _objPOPCategoryResponse;
            }
            catch (Exception ex)
            {
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                _objPOPCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return _objPOPCategoryResponse;
            }
        }

        #endregion Get POP Data By BrandIStyleId


        #region Get Brand Style Master Data

        public POPCategoryResponse GetPOPCategoryMasterData()
        {
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    List<CustomBrandStyleMasterEntity> lstBrandStyleDetails = (from brandDetails in dbml.BrandStyleMasters
                                                                               where brandDetails.ParentID == -77 || brandDetails.BrandStyleName.Contains("POP Category")
                                                                               select new CustomBrandStyleMasterEntity
                                                                               {
                                                                                   BrandIStyleID = brandDetails.BrandIStyleID,
                                                                                   BrandID = brandDetails.BrandIStyleID,
                                                                                   BrandStyleName = brandDetails.BrandStyleName,
                                                                                   Description = brandDetails.Description,
                                                                                   IsDeleted = brandDetails.IsDeleted,
                                                                                   UpdatedDate = brandDetails.UpdatedDate
                                                                               }).ToList();
                    _objPOPCategoryResponse.lstBrandStyleData = lstBrandStyleDetails.ToList();
                }
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                _objPOPCategoryResponse.ErrorMsg = string.Empty;
                return _objPOPCategoryResponse;
            }
            catch (Exception ex)
            {
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                _objPOPCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return _objPOPCategoryResponse;
            }
        }

        #endregion Get Brand Style Master Data

        #region Add/Update Product Data

        public POPCategoryResponse AddUpdateLnkPOPItemData(LnkPopItems objLnkPOPItemEntity)
        {
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    System.Data.Entity.Core.Objects.ObjectParameter paramOutPutMessage = new ObjectParameter("OutputMessage", typeof(string));
                    System.Data.Entity.Core.Objects.ObjectParameter paramPOPItemID = new ObjectParameter("POPItemID", typeof(int));
                    var resultedData = dbml.AddUpdateLnkPOPItems(
                        objLnkPOPItemEntity.ID,
                        objLnkPOPItemEntity.BrandIStyleID,
                        objLnkPOPItemEntity.ProductID,
                        objLnkPOPItemEntity.IsDeleted,
                        objLnkPOPItemEntity.CreatedBy,
                        objLnkPOPItemEntity.UpdatedBy,
                        paramOutPutMessage, paramPOPItemID);
                    if (paramOutPutMessage.Value.ToString().ToLower().Contains("success"))
                    {
                        _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        _objPOPCategoryResponse.ErrorMsg = string.Empty;
                        objLnkPOPItemEntity.ID = !Convert.IsDBNull(paramPOPItemID.Value) ? Convert.ToInt32(paramPOPItemID.Value) : objLnkPOPItemEntity.ID;
                        _objPOPCategoryResponse.lnkPOPItemEntity = objLnkPOPItemEntity;
                    }
                    return _objPOPCategoryResponse;
                }
            }
            catch (Exception ex)
            {
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                _objPOPCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message;
                return _objPOPCategoryResponse;
            }
        }

        #endregion Add/Update Product Data


        #region Check If Product in POP Item already exists

        public POPCategoryResponse CheckIfProductAlreadyExists(LnkPopItems objLnkPOPItemEntity)
        {
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    var resultedData = (from results in dbml.LnkPOPItems
                                        where results.BrandIStyleID == objLnkPOPItemEntity.BrandIStyleID && results.ProductID == objLnkPOPItemEntity.ProductID
                                        && results.IsDeleted != true
                                        select results).ToList();

                    _objPOPCategoryResponse.ErrorMsg = resultedData != null && resultedData.Count() > 0 ? Common.StatusErrorResponses.ResponseStatus400 : string.Empty;
                    return _objPOPCategoryResponse;
                }
            }
            catch (Exception ex)
            {
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                _objPOPCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message;
                return _objPOPCategoryResponse;
            }
        }

        #endregion Check If Product in POP Item already exists


        #region Get POP Category Data by ID

        public POPCategoryResponse GetPOPCategoriesByID(string Id)
        {
            Int64 ParentID = Convert.ToInt64(Id);
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    List<CustomBrandStyleMasterEntity> lstBrandStyleDetails = (from brandDetails in dbml.BrandStyleMasters
                                                                               where brandDetails.ParentID == ParentID && brandDetails.IsDeleted != true
                                                                               select new CustomBrandStyleMasterEntity
                                                                               {
                                                                                   BrandIStyleID = brandDetails.BrandIStyleID,
                                                                                   BrandID = brandDetails.BrandIStyleID,
                                                                                   BrandStyleName = brandDetails.BrandStyleName,
                                                                                   Description = brandDetails.Description,
                                                                                   IsDeleted = brandDetails.IsDeleted,
                                                                                   UpdatedDate = brandDetails.UpdatedDate
                                                                               }).ToList();

                    _objPOPCategoryResponse.lstBrandStyleData = lstBrandStyleDetails;
                }
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                _objPOPCategoryResponse.ErrorMsg = string.Empty;
                return _objPOPCategoryResponse;
            }
            catch (Exception ex)
            {
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                _objPOPCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return _objPOPCategoryResponse;
            }
        }

        #endregion Get POP Category Data by ID


        #region Get POP Category Tree View Data

        public POPCategoryResponse GetPOPCategoryTreeViewData()
        {
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    List<CustomBrandStyleMasterEntity> lstBrandStyleDetails = (from brandDetails in dbml.GetPOPTreeViewData()

                                                                               select new CustomBrandStyleMasterEntity
                                                                               {
                                                                                   BrandIStyleID = brandDetails.BrandIStyleID ?? 0,
                                                                                   ParentID = brandDetails.ParentID ?? 0,
                                                                                   BrandStyleName = brandDetails.BrandStyleName,
                                                                                   Description = brandDetails.Description
                                                                               }).ToList();

                    _objPOPCategoryResponse.lstBrandStyleData = lstBrandStyleDetails;
                }
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                _objPOPCategoryResponse.ErrorMsg = string.Empty;
                return _objPOPCategoryResponse;
            }
            catch (Exception ex)
            {
                _objPOPCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                _objPOPCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return _objPOPCategoryResponse;
            }
        }

        #endregion Get POP Category Tree View Data


        #region Add/Update Brand Master Data for POP Category

        public RackCategoryResponse AddUpdatePOPCategoryData(CustomBrandStyleMasterEntity objRackCategoryMasterEntity)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    System.Data.Entity.Core.Objects.ObjectParameter paramOutPutMessage = new ObjectParameter("OutputMessage", typeof(string));
                    var resultedData = dbml.AddUpdatePOPTreeViewData(objRackCategoryMasterEntity.BrandIStyleID,
                        Common.Library.GetSafeText(objRackCategoryMasterEntity.BrandStyleName),
                        objRackCategoryMasterEntity.ParentID,
                        objRackCategoryMasterEntity.IsBrand,
                        objRackCategoryMasterEntity.ImportedFrom,
                        objRackCategoryMasterEntity.Status,
                        objRackCategoryMasterEntity.PromoID,
                        objRackCategoryMasterEntity.LangID,
                        objRackCategoryMasterEntity.Priority,
                        Common.Library.GetSafeText(objRackCategoryMasterEntity.Description),
                        objRackCategoryMasterEntity.IsDeleted,
                        paramOutPutMessage);
                    if (paramOutPutMessage.Value.ToString().ToLower().Contains("success"))
                    {
                        objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objRackCategoryResponse.ErrorMsg = string.Empty;
                        objRackCategoryResponse.brandStyleEntity = objRackCategoryMasterEntity;
                    }
                    return objRackCategoryResponse;
                }
            }
            catch (Exception ex)
            {
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                objRackCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message;
                return objRackCategoryResponse;
            }
        }

        #endregion Add/Update Brand Master Data
    }
}