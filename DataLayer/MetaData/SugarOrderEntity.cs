using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class SugarOrderEntity
    {
        public List<OrderMasterEntity> lstOrders { get; set; }
    }
}
