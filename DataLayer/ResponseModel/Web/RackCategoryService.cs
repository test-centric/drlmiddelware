using DataLayer.MetaData;
using DataLayer.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace DataLayer.ResponseModel.Web
{
    public class RackCategoryService
    {
        #region Constructor

        public RackCategoryService()
        {
        }

        #endregion Constructor

        #region Global Variable

        //private static string strMainPath = Configuration.Configuration.Instance.ProductsImageUrl() + @"\Content\Product\";

        #endregion

        #region Get Brand Style Master Data

        public RackCategoryResponse GetRackCategoryMasterData(int? RowIndex, int? size)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    List<CustomBrandStyleMasterEntity> lstBrandStyleDetails = (from brandDetails in dbml.GetRackCategoryMasterData(RowIndex, size)
                                                                               select new CustomBrandStyleMasterEntity
                                                                               {
                                                                                   BrandIStyleID = brandDetails.BrandIStyleID,
                                                                                   BrandID = brandDetails.BrandIStyleID,
                                                                                   BrandStyleName = brandDetails.BrandStyleName,
                                                                                   Description = brandDetails.Description,
                                                                                   IsDeleted = brandDetails.IsDeleted,
                                                                                   UpdatedDate = brandDetails.UpdatedDate,
                                                                                   ProductID = brandDetails.ProductID,
                                                                                   RackItemID = brandDetails.ID,
                                                                                   ActivateStatus = brandDetails.ActivateStatus,
                                                                                   ProductImageName = brandDetails.ProductName,
                                                                                   ProductImageFileName = brandDetails.ProductName,
                                                                                   SortOrder = brandDetails.SortOrder
                                                                                   //productDocumentsList = (from productDoc in dbml.ProductAdditionalDocuments
                                                                                   //                        where productDoc.ProductID == brandDetails.ProductID && (productDoc.DocumentFilePath.Contains(".jpg") || productDoc.DocumentFilePath.Contains(".jpeg") || productDoc.DocumentFilePath.Contains(".png") || productDoc.DocumentFilePath.Contains(".gif"))
                                                                                   //                        select new ProductDocumentEntity()
                                                                                   //                        {
                                                                                   //                            ImageFileName = productDoc.DocumentFilePath,
                                                                                   //                            ImageName = productDoc.DocumentFilePath
                                                                                   //                        }).ToList()
                                                                               }).ToList();
                    objRackCategoryResponse.lstBrandStyleData = lstBrandStyleDetails.ToList();
                }
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                objRackCategoryResponse.ErrorMsg = string.Empty;
                return objRackCategoryResponse;
            }
            catch (Exception ex)
            {
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                objRackCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objRackCategoryResponse;
            }
        }

        #endregion Get Brand Style Master Data

        #region Get Brand Style Master Data By BrandIStyleId

        public RackCategoryResponse GetRackCategoryMasterDataByCategoryId(int BrandIStyleId)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    var brandStyleData = (from result in dbml.GetRackCategoryMasterDataByCategoryId(BrandIStyleId)
                                          select new CustomBrandStyleMasterEntity
                                          {
                                              BrandIStyleID = result.BrandIStyleID,
                                              BrandStyleName = result.BrandStyleName,
                                              IsDeleted = result.IsDeleted,
                                              Description = result.Description,
                                              UpdatedDate = result.UpdatedDate
                                          });
                    foreach (var item in brandStyleData)
                    {
                        var details = new CustomBrandStyleMasterEntity
                        {
                            BrandIStyleID = item.BrandIStyleID,
                            BrandStyleName = item.BrandStyleName,
                            IsDeleted = item.IsDeleted,
                            Description = item.Description,
                            UpdatedDate = item.UpdatedDate
                        };
                        objRackCategoryResponse.brandStyleEntity = details;
                    }
                }
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                objRackCategoryResponse.ErrorMsg = string.Empty;
                return objRackCategoryResponse;
            }
            catch (Exception ex)
            {
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                objRackCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objRackCategoryResponse;
            }
        }

        #endregion Get Brand Style Master Data By BrandIStyleId

        #region Add/Update Brand Master Data

        public RackCategoryResponse AddUpdateRackCategoryData(CustomBrandStyleMasterEntity objRackCategoryMasterEntity)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    System.Data.Entity.Core.Objects.ObjectParameter paramOutPutMessage = new ObjectParameter("OutputMessage", typeof(string));
                    System.Data.Entity.Core.Objects.ObjectParameter paramBrandIDForProduct = new ObjectParameter("BrandIDForProduct", typeof(int));
                    var resultedData = dbml.AddUpdateRackCategoryMaster(objRackCategoryMasterEntity.BrandIStyleID,
                        Common.Library.GetSafeText(objRackCategoryMasterEntity.BrandStyleName),
                        objRackCategoryMasterEntity.ParentID,
                        objRackCategoryMasterEntity.IsBrand,
                        objRackCategoryMasterEntity.ImportedFrom,
                        objRackCategoryMasterEntity.Status,
                        objRackCategoryMasterEntity.PromoID,
                        objRackCategoryMasterEntity.LangID,
                        objRackCategoryMasterEntity.Priority,
                        Common.Library.GetSafeText(objRackCategoryMasterEntity.Description),
                        objRackCategoryMasterEntity.UpdatedDateForBrand,
                        objRackCategoryMasterEntity.ProductID,
                        objRackCategoryMasterEntity.Price,
                        objRackCategoryMasterEntity.IsPromotional,
                        objRackCategoryMasterEntity.DistributionRecordedDate,
                        objRackCategoryMasterEntity.CreatedDate,
                        objRackCategoryMasterEntity.CatID,
                        objRackCategoryMasterEntity.BrandID,
                        objRackCategoryMasterEntity.StyleID,
                        null,
                        !string.IsNullOrEmpty(objRackCategoryMasterEntity.ItemType) ? Convert.ToInt32(objRackCategoryMasterEntity.ItemType) : 0,
                        objRackCategoryMasterEntity.IsTobbacoProduct,
                        objRackCategoryMasterEntity.IsDeleted,
                        objRackCategoryMasterEntity.ProductAdditionalDocumentID,
                        objRackCategoryMasterEntity.DocumentType,
                        objRackCategoryMasterEntity.IsNew,
                        objRackCategoryMasterEntity.ImageFileName, 0, objRackCategoryMasterEntity.CreatedBy, objRackCategoryMasterEntity.ActivateStatus, null,
                        paramOutPutMessage, paramBrandIDForProduct);
                    if (paramOutPutMessage.Value.ToString().ToLower().Contains("success"))
                    {
                        objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objRackCategoryResponse.ErrorMsg = string.Empty;
                        objRackCategoryMasterEntity.BrandIStyleID = !Convert.IsDBNull(paramBrandIDForProduct.Value) ? Convert.ToInt32(paramBrandIDForProduct.Value) : objRackCategoryMasterEntity.BrandIStyleID;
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

        #region Get Product Data By BrandIStyleId

        public RackCategoryResponse GetRackCategoryDetailData(int BrandIStyleId)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    objRackCategoryResponse.lstLnkRackItems = (from lnkRackItem in dbml.GetRackCategoryDetailData(BrandIStyleId)
                                                               select new MetaData.LnkRackItems
                                                               {
                                                                   ID = lnkRackItem.ID,
                                                                   BrandIStyleID = lnkRackItem.BrandIStyleID,
                                                                   ProductID = lnkRackItem.ProductID,
                                                                   IsDeleted = lnkRackItem.IsDeleted,
                                                                   CreatedDate = lnkRackItem.CreatedDate,
                                                                   CreatedBy = lnkRackItem.CreatedBy,
                                                                   UpdatedDate = lnkRackItem.UpdatedDate,
                                                                   UpdatedBy = lnkRackItem.UpdatedBy,
                                                                   ProductName = lnkRackItem.ProductName,
                                                                   Description = lnkRackItem.Description,
                                                                   Status = lnkRackItem.Status,
                                                                   SortOrder = lnkRackItem.SortOrder,
                                                                   ProductImageName = lnkRackItem.ProductName,
                                                                   ProductImageFileName = lnkRackItem.ProductName
                                                                   //productDocumentsList = (from productDoc in dbml.ProductAdditionalDocuments
                                                                   //                        where productDoc.ProductID == lnkRackItem.ProductID && (productDoc.DocumentFilePath.Contains(".jpg") || productDoc.DocumentFilePath.Contains(".jpeg") || productDoc.DocumentFilePath.Contains(".png") || productDoc.DocumentFilePath.Contains(".gif"))
                                                                   //                        select new ProductDocumentEntity()
                                                                   //                        {
                                                                   //                            ImageFileName = productDoc.DocumentFilePath,
                                                                   //                            ImageName = productDoc.DocumentFilePath
                                                                   //                        }).ToList()
                                                               }).ToList();
                }
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                objRackCategoryResponse.ErrorMsg = string.Empty;
                return objRackCategoryResponse;
            }
            catch (Exception ex)
            {
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                objRackCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objRackCategoryResponse;
            }
        }

        #endregion Get Product Data By BrandIStyleId

        #region Get Product Data By Product Id

        public RackCategoryResponse GetRackCategoryDetailDataBySubCategoryId(int ProductID)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    var rackSubCategoryDetail = (from result in dbml.GetRackCategoryDetailDataBySubCategoryId(ProductID)
                                                 select new ProductMasterEntity
                                                 {
                                                     ProductID = result.ProductID,
                                                     ProductName = result.ProductName,
                                                     IsDeleted = Convert.ToInt32(result.IsDeleted),
                                                     Description = result.Description,
                                                     BrandID = result.BrandID
                                                 });
                    foreach (var item in rackSubCategoryDetail)
                    {
                        var details = new ProductMasterEntity
                        {
                            ProductID = item.ProductID,
                            ProductName = item.ProductName,
                            IsDeleted = Convert.ToInt32(item.IsDeleted),
                            Description = item.Description,
                            BrandID = item.BrandID
                        };
                        objRackCategoryResponse.productMasterEntity = details;
                    }
                }
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                objRackCategoryResponse.ErrorMsg = string.Empty;
                return objRackCategoryResponse;
            }
            catch (Exception ex)
            {
                objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                objRackCategoryResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objRackCategoryResponse;
            }
        }

        #endregion Get Product Data By Product Id

        #region Add/Update Product Data

        public RackCategoryResponse AddUpdateLnkRackItemData(LnkRackItems objLnkRackItemEntity)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    System.Data.Entity.Core.Objects.ObjectParameter paramOutPutMessage = new ObjectParameter("OutputMessage", typeof(string));
                    System.Data.Entity.Core.Objects.ObjectParameter paramRackItemID = new ObjectParameter("RackItemID", typeof(int));
                    var resultedData = dbml.AddUpdateLnkRackItems(
                        objLnkRackItemEntity.ID,
                        objLnkRackItemEntity.BrandIStyleID,
                        objLnkRackItemEntity.ProductID,
                        objLnkRackItemEntity.IsDeleted,
                        objLnkRackItemEntity.CreatedBy,
                        objLnkRackItemEntity.UpdatedBy,
                        paramOutPutMessage, paramRackItemID);
                    if (paramOutPutMessage.Value.ToString().ToLower().Contains("success"))
                    {
                        objRackCategoryResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                        objRackCategoryResponse.ErrorMsg = string.Empty;
                        objLnkRackItemEntity.ID = !Convert.IsDBNull(paramRackItemID.Value) ? Convert.ToInt32(paramRackItemID.Value) : objLnkRackItemEntity.ID;
                        objRackCategoryResponse.lnkRackItemEntity = objLnkRackItemEntity;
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

        #endregion Add/Update Product Data

        #region GetProducts

        public List<ProductMasterEntity> GetProducts(string searchString, long? brandStyleId)
        {
            List<ProductMasterEntity> lstProductMaster = new List<ProductMasterEntity>();
            long productID = 0;
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    if (brandStyleId > 0)
                    {
                        productID = (from lnkProduct in dbml.LnkRackItems
                                     where lnkProduct.BrandIStyleID == brandStyleId && lnkProduct.IsDeleted == false && lnkProduct.IsMainRack == 1
                                     select lnkProduct.ProductID).FirstOrDefault();
                    }
                    if (productID > 0)
                    {
                        lstProductMaster = (from product in dbml.ProductMasters
                                            where product.ProductID != productID && product.ProductName.Contains(searchString)
                                            && product.CatID != -99
                                            && product.IsDeleted == false
                                            select new ProductMasterEntity
                                            {
                                                ProductID = product.ProductID,
                                                ProductName = product.ProductName,
                                                Description = product.Description,
                                                ProductImageFileName = product.ProductName,
                                                ProductImageName = product.ProductName
                                            }).ToList();
                    }
                    else
                    {
                        lstProductMaster = (from product in dbml.ProductMasters
                                            where product.ProductName.Contains(searchString)
                                            && product.IsDeleted == false
                                            && product.CatID != -99
                                            select new ProductMasterEntity
                                            {
                                                ProductID = product.ProductID,
                                                ProductName = product.ProductName,
                                                Description = product.Description,
                                                ProductImageFileName = product.ProductName,
                                                ProductImageName = product.ProductName
                                            }).ToList();

                    }

                    if (lstProductMaster.Count > 0)
                    {
                        foreach (var item in lstProductMaster)
                        {
                            item.ProductImageExists = System.IO.File.Exists(item.ProductImageName);
                        }
                    }
                    return lstProductMaster;
                }

            }
            catch (Exception ex)
            {
                return lstProductMaster;
            }

        }

        #endregion GetProducts

        #region Check If Product in Rack Item already exists

        public RackCategoryResponse CheckIfProductAlreadyExists(LnkRackItems objLnkRackItemEntity)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    var resultedData = (from results in dbml.LnkRackItems
                                        where results.BrandIStyleID == objLnkRackItemEntity.BrandIStyleID && results.ProductID == objLnkRackItemEntity.ProductID
                                        && results.IsDeleted != true
                                        select results).ToList();

                    objRackCategoryResponse.ErrorMsg = resultedData != null && resultedData.Count() > 0 ? Common.StatusErrorResponses.ResponseStatus400 : string.Empty;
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

        #endregion Check If Product in Rack Item already exists

        #region Check If Product in Rack Item already exists

        public RackCategoryResponse CheckIfRackCategoryAlreadyExists(long LnkRackItemProductID)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    var resultedData = (from results in dbml.LnkRackItems
                                        where results.ProductID == LnkRackItemProductID
                                        && results.IsDeleted != true
                                        select results).ToList();

                    objRackCategoryResponse.ErrorMsg = resultedData != null && resultedData.Count() > 0 ? Common.StatusErrorResponses.ResponseStatus400 : string.Empty;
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

        public RackCategoryResponse CheckIfRackProductAlreadyExists(long brandStyleId, long LnkRackItemProductID)
        {
            RackCategoryResponse objRackCategoryResponse = new RackCategoryResponse();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    var resultedData = (from results in dbml.LnkRackItems
                                        where results.BrandIStyleID == brandStyleId
                                        && results.ProductID == LnkRackItemProductID
                                        && results.IsDeleted != true
                                        select results).ToList();

                    objRackCategoryResponse.ErrorMsg = resultedData != null && resultedData.Count() > 0 ? Common.StatusErrorResponses.ResponseStatus400 : string.Empty;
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

        #endregion Check If Product in Rack Item already exists


        #region GetImages

        public List<ProductDocumentEntity> GetImages(long? ProductId)
        {
            List<ProductDocumentEntity> lstProductDocumentList = new List<ProductDocumentEntity>();

            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    lstProductDocumentList = (from productDoc in dbml.ProductAdditionalDocuments
                                              where productDoc.ProductID == ProductId
                                              select new ProductDocumentEntity()
                                              {
                                                  ImageFileName = productDoc.DocumentFilePath
                                              }).ToList();

                    return lstProductDocumentList;
                }

            }
            catch (Exception ex)
            {
                return lstProductDocumentList;
            }

        }

        #endregion GetImages

        #region Activate/Deactivate Rack Item

        public LnkRackItem ActivateDeactivateRackItem(long LnkRackItemId)
        {
            LnkRackItem lnkRackItemEntity = new LnkRackItem();
            bool? activateStatus;
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    lnkRackItemEntity = dbml.LnkRackItems.Find(LnkRackItemId);
                    if (lnkRackItemEntity != null)
                    {
                        lnkRackItemEntity.Status = (bool)lnkRackItemEntity.Status ? false : true;
                        activateStatus = lnkRackItemEntity.Status;
                        lnkRackItemEntity.UpdatedDate = Common.Library.GetCurrentCSTTime();

                        var componentsCount = (from componentsData in dbml.LnkRackItems
                                               where componentsData.BrandIStyleID == lnkRackItemEntity.BrandIStyleID
                                               && componentsData.IsDeleted != true && componentsData.IsMainRack == 0
                                               select componentsData).ToList();
                        foreach (var componentResultData in componentsCount)
                        {
                            lnkRackItemEntity = dbml.LnkRackItems.Find(componentResultData.ID);
                            lnkRackItemEntity.Status = activateStatus;
                            lnkRackItemEntity.UpdatedDate = Common.Library.GetCurrentCSTTime();
                        }
                        dbml.SaveChanges();
                    }

                }
                return lnkRackItemEntity;
            }
            catch (Exception ex)
            {
                return lnkRackItemEntity;
            }

        }
        #endregion Activate/Deactivate Rack Item

        #region Update Lnk Rack Item Sort Position

        public LnkRackItem UpdateLnkRackItemSortOrder(List<LnkRackItems> lstLnkRackItems)
        {
            LnkRackItem lnkRackItemEntity = new LnkRackItem();
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    foreach (var rackItemData in lstLnkRackItems)
                    {
                        lnkRackItemEntity = dbml.LnkRackItems.Find(rackItemData.ID);
                        if (lnkRackItemEntity != null)
                        {
                            lnkRackItemEntity.SortOrder = rackItemData.SortOrder + 1;
                            lnkRackItemEntity.UpdatedDate = Common.Library.GetCurrentCSTTime();
                            dbml.SaveChanges();
                        }
                    }
                }
                return lnkRackItemEntity;
            }
            catch (Exception ex)
            {
                return lnkRackItemEntity;
            }

        }

        #endregion Update Lnk Rack Item Sort Position


        #region Update Main Lnk Rack Item Sort Position

        public bool UpdateMainRackItemSortOrder(List<LnkRackItems> lstLnkRackItems)
        {
            bool isUpdate = false;

            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    foreach (var rackItemData in lstLnkRackItems)
                    {
                        var brandStyleMaster = dbml.BrandStyleMasters.FirstOrDefault(x => x.BrandIStyleID == rackItemData.ID);
                        if (brandStyleMaster != null)
                        {
                            brandStyleMaster.SortOrder = rackItemData.SortOrder + 1;
                            brandStyleMaster.UpdatedDate = Common.Library.GetCurrentCSTTime();
                            dbml.SaveChanges();
                            isUpdate = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return isUpdate;
        }

        #endregion Update Main Lnk Rack Item Sort Position
    }
}