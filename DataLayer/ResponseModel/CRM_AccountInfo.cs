using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_AccountInfo
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public string ID { get; set; }

        [DataMember(Name = "customer_number", EmitDefaultValue = false, Order = 1)]
        public string CustomerNumber { get; set; }

        [DataMember(Name = "territory_id", EmitDefaultValue = false, Order = 2)]
        public string TerritoryID { get; set; }

        [DataMember(Name = "team_id", EmitDefaultValue = false, Order = 3)]
        public string TeamID { get; set; }

        [DataMember(Name = "team_set_id", EmitDefaultValue = false, Order = 4)]
        public string TeamSetID { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 5)]
        public string Deleted { get; set; }        
        public long CustomerId { get; set; }

    }
}
