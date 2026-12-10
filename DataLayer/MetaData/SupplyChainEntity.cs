using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class SupplyChainEntity
    {
        [DataMember(Name = "supplychainid", EmitDefaultValue = false, Order = 0)]
        public Int64 SupplyChainID { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 1)]
        public Int64 CustomerID { get; set; }

        [DataMember(Name = "customerparentid", EmitDefaultValue = false, Order = 2)]
        public Int64 CustomerParentID { get; set; }


        [DataMember(Name = "createdateTime", EmitDefaultValue = false, Order = 3)]
        public DateTime CreateDateTime { get; set; }

        [DataMember(Name = "updatedateTime", EmitDefaultValue = false, Order = 4)]
        public DateTime UpdateDateTime { get; set; }

        [DataMember(Name = "customername", EmitDefaultValue = false, Order = 5)]
        public string CustomerName { get; set; }


        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 6)]
        public string CreateDate { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 7)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "customernumber", EmitDefaultValue = false, Order = 8)]
        public string CustomerNumber { get; set; }

        [DataMember(Name = "distributorid", EmitDefaultValue = false, Order = 9)]
        public string DistributorID { get; set; }
    }
}
