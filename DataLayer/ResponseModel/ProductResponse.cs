using System.Collections.Generic;
using DataLayer.MetaData;
using System.Runtime.Serialization;



namespace DataLayer.ResponseModel
{
    [DataContract]
    public class ProductResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "productdata", EmitDefaultValue = false, Order = 2)]
        public List<ProductUserMasterEntity> lstProducts { get; set; }

        [DataMember(Name = "productdocs", EmitDefaultValue = false, Order = 3)]
        public List<ProductUserDocumentEntity> lstProductsAddDocs { get; set; }

        [DataMember(Name = "categoryproduct", EmitDefaultValue = false, Order = 4)]
        public List<CategoryProductEntity> lstCategoryProduct { get; set; }
    }

    [DataContract]
    public class ProductDocsResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "catdata", EmitDefaultValue = false, Order = 2)]
        public List<CategoryMasterEntity> lstcat { get; set; }

        [DataMember(Name = "branddata", EmitDefaultValue = false, Order = 3)]
        public List<BrandMasterEntity> lstBrand { get; set; }

        [DataMember(Name = "productdocs", EmitDefaultValue = false, Order = 4)]
        public List<ProductDocumentConcateEntity> lstProductDocument { get; set; }

        [DataMember(Name = "configurationdata", EmitDefaultValue = false, Order = 5)]
        public ConfigurationMasterEntity objConfigurationM { get; set; }

        [DataMember(Name = "configurations", EmitDefaultValue = false, Order = 6)]
        public List<ConfigurationEntity> lstConfigurationM { get; set; }
    }
}
