using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class DistributerEntity
    {
        [DataMember(Name = "distributerId", EmitDefaultValue = false, Order = 0)]
        public string DistributerId { get; set; }
        [DataMember(Name = "distributerName", EmitDefaultValue = false, Order = 1)]
        public string DistributerName { get; set; }
    }
}
