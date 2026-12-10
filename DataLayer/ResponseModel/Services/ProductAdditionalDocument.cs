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
    public class ProductAdditionalDocumentService
    {

        #region Contructor
        public ProductAdditionalDocumentService()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(ProductAdditionalDocumentService));
        #endregion

        #region "Product Addtional Document"
        public List<ProductDocumentConcateEntity> GetProductAdditionalDocument(string strTerriotyid, DateTime dtUpdate, DateTime dtCurrentUTC)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<ProductDocumentConcateEntity> lstProductDocuments = (from producument in dbml.GetProductAddionalDocumentLogin(strTerriotyid, 0, false, dtUpdate, dtCurrentUTC, null, null, null)
                                                                          select new ProductDocumentConcateEntity
                                                                          {
                                                                              ProductID = producument.Productid,
                                                                              DocumentFileName = producument.DocumentFilePath,
                                                                              DocumentType = producument.DocumentType,
                                                                              ImportedFrom = producument.ImportedFrom,
                                                                              LangID = producument.LangID,
                                                                              Priority = producument.Priority,
                                                                              UpdatedDate = producument.UpdatedDateTime,
                                                                              ProductAdditionalDocumentID = producument.ProductAdditionalDocumentID
                                                                          }).ToList();

                return lstProductDocuments;
            }
        }
        #endregion

        #region "Get New Face Sheets"
        public List<ProductDocumentFaceSheetEntity> GetNewFaceSheet(DateTime dtUpdateDate, DateTime dtCurrentCTC, bool Syncmode = true)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                System.Data.Entity.Core.Objects.ObjectParameter parameter1 = new ObjectParameter("TotalPage", typeof(int));

                List<ProductDocumentFaceSheetEntity> lstProductDocuments = (from ProdDocument in dbml.GetNewFacesheets(Syncmode, dtUpdateDate, dtCurrentCTC, null, null, parameter1)
                                                                            select new ProductDocumentFaceSheetEntity
                                                                            {
                                                                                ProductAdditionalDocumentID = ProdDocument.ProductAdditionalDocumentID,
                                                                                ProductID = ProdDocument.Productid,
                                                                                ProductName = ProdDocument.ProductName
                                                                            }).ToList();

                return lstProductDocuments;
            }
        }
        #endregion

        #region Update Flag FOR new face sheet
        public void UpdateFlagNewFaceSheet(long ProductAdditionalDocumentID)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {

                ProductAdditionalDocument _ProductAdditionalDocument = dbml.ProductAdditionalDocuments.Where(p => p.ProductAdditionalDocumentID == ProductAdditionalDocumentID).FirstOrDefault();

                if (_ProductAdditionalDocument != null)
                {
                    _ProductAdditionalDocument.IsNew = false;

                    dbml.SaveChanges();
                }
            }
        } 
        #endregion
    }
}
