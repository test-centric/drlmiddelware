using DataLayer.Model;
using DataLayer.ResponseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Services
{
    public class CRM_SupplyChainService
    {
        public List<CRM_SupplyChainRequest> GetParentCustemerId(int Pagging, DateTime? dtCurrentUTC)
        {
            List<CRM_SupplyChainRequest> _objCRMSupplyChainRequest = new List<CRM_SupplyChainRequest>();

            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {  
               //  _objCRMSupplyChainRequest = (from cust in dbml.GetSupplyChainForSugarPagging(Pagging)
                _objCRMSupplyChainRequest = (from cust in dbml.GetSupplyChainForSugarPagging(Pagging, dtCurrentUTC)
                                             select new CRM_SupplyChainRequest
                                             {
                                                 sugarCustomerid = cust.Sugarcustomerid,
                                                 ids = (!String.IsNullOrEmpty(cust.parentSugarId) ? cust.parentSugarId.ToString().TrimEnd(',').Split(',').ToList<string>() : null)
                                             }).ToList();
            }
            return _objCRMSupplyChainRequest;
        }


        public void UpdateIsExport(string strSugarCustomerid, DateTime? dtCurrentUTC)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                dbml.UpdateSupplyChain(strSugarCustomerid, dtCurrentUTC);
                dbml.SaveChanges();
            }
        }
    }
}
