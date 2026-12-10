using DataLayer.MetaData;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.ResponseModel
{
    public class POPCategoryResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "lnkpopitems", EmitDefaultValue = false, Order = 2)]
        public List<LnkPopItems> lstLnkPOPItems { get; set; }

        [DataMember(Name = "productadditionaldocument", EmitDefaultValue = false, Order = 3)]
        public List<ProductDocumentEntity> lstProductDocuments { get; set; }

        [DataMember(Name = "productmasterentity", EmitDefaultValue = false, Order = 4)]
        public ProductMasterEntity productMasterEntity { get; set; }

        [DataMember(Name = "lnkpopitementity", EmitDefaultValue = false, Order = 5)]
        public LnkPopItems lnkPOPItemEntity { get; set; }

        [DataMember(Name = "lstbrandstyledata", EmitDefaultValue = false, Order = 6)]
        public List<CustomBrandStyleMasterEntity> lstBrandStyleData { get; set; }
    }
}