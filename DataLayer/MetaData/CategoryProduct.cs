using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class CategoryProductEntity
    {
        [DataMember(Name = "StyleID", EmitDefaultValue = false, Order = 0)]
        public Int64 StyleID { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 1)]
        public Int64 ProductID { get; set; }

        [DataMember(Name = "StyleName", EmitDefaultValue = false, Order = 2)]
        public string StyleName { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 3)]
        public DateTime UpdatedDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 4)]
        public string UpdateDate { get; set; }

    }
}
