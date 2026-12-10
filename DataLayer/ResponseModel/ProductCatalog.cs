using System.Collections.Generic;
using System.Runtime.Serialization;
using DataLayer.MetaData;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class ProductCatalogResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "categorydata", EmitDefaultValue = false, Order = 2)]
        public List<CategoryUserMasterEntity> lstCategory { get; set; }

        [DataMember(Name = "branddata", EmitDefaultValue = false, Order = 3)]
        public List<CustomBrandStyleMasterEntity> lstBrand { get; set; }

        [DataMember(Name = "styledata", EmitDefaultValue = false, Order = 4)]
        public List<CustomBrandStyleMasterEntity> lstStyle { get; set; }

    }

}
