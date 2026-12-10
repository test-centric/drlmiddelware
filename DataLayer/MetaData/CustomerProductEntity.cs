using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class CustomerProductEntity
    {

        [DataMember(Name = "customerproductid", EmitDefaultValue = false, Order = 0)]
        public Int64 CustomerProductID { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 1)]
        public Int64 CustomerID { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 2)]
        public Int64 ProductID { get; set; }

        [DataMember(Name = "lastdistributionrecordDateTime", EmitDefaultValue = false, Order = 3)]
        public DateTime LastDistributionRecordDateTime { get; set; }

        [DataMember(Name = "updateDateTime", EmitDefaultValue = false, Order = 4)]
        public DateTime UpdateDateTime { get; set; }

        [DataMember(Name = "lastdistributionrecordDate", EmitDefaultValue = false, Order = 5)]
        public string LastDistributionRecordDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 6)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "isdeleted", Order = 7)]
        public int IsDeleted { get; set; }
    }
}
