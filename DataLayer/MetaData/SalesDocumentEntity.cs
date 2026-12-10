using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class SalesDocumentEntity
    {
        [DataMember(Name = "salesdocumentId", EmitDefaultValue = false, Order = 0)]
        public Int64 SalesDocumentID { get; set; }
        [DataMember(Name = "originalfilename", EmitDefaultValue = false, Order = 1)]
        public string OriginalFileName { get; set; }
        [DataMember(Name = "slaesdocumentpath", EmitDefaultValue = false, Order = 2)]
        public string SalesDocumentPath { get; set; }
        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 3)]
        public int ImportedFrom { get; set; }
        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 4)]
        public string UpdateDate { get; set; }
        [DataMember(Name = "categoryid", EmitDefaultValue = false, Order = 5)]
        public Int64? CategoryID { get; set; }
        [DataMember(Name = "brandid", EmitDefaultValue = false, Order = 6)]
        public Int64? BrandID { get; set; }
        [DataMember(Name = "styleid", EmitDefaultValue = false, Order = 7)]
        public Int64? StyleID { get; set; }
        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 8)]
        public Int64? ProductID { get; set; }
        [DataMember(Name = "updatedateTime", EmitDefaultValue = false, Order = 9)]
        public DateTime UpdateDateTime { get; set; }

        [DataMember(Name = "itemname", EmitDefaultValue = false, Order = 10)]
        public string ItemName { get; set; }

        [DataMember(Name = "itemdescription", EmitDefaultValue = false, Order = 11)]
        public string ItemDescription { get; set; }



    }
}
