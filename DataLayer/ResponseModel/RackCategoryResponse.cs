using DataLayer.MetaData;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class RackCategoryResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "brandstyledata", EmitDefaultValue = false, Order = 2)]
        public List<CustomBrandStyleMasterEntity> lstBrandStyleData { get; set; }

        [DataMember(Name = "lnkrackitems", EmitDefaultValue = false, Order = 3)]
        public List<LnkRackItems> lstLnkRackItems { get; set; }

        [DataMember(Name = "brandstyleentity", EmitDefaultValue = false, Order = 4)]
        public CustomBrandStyleMasterEntity brandStyleEntity { get; set; }

        [DataMember(Name = "productadditionaldocument", EmitDefaultValue = false, Order = 5)]
        public List<ProductDocumentEntity> lstProductDocuments { get; set; }

        [DataMember(Name = "productmasterentity", EmitDefaultValue = false, Order = 6)]
        public ProductMasterEntity productMasterEntity { get; set; }

        [DataMember(Name = "lnkrackitementity", EmitDefaultValue = false, Order = 7)]
        public LnkRackItems lnkRackItemEntity { get; set; }
    }
}