using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    public class CRM_SupplyChainRequest
    {
         [DataMember(Name = "link_name", EmitDefaultValue = false, Order = 0)]
        public string link_name
        {
            get
            { return "related_child_accounts"; }
        }
         [DataMember(Name = "ids", EmitDefaultValue = false, Order = 1)]
        public List<string> ids { get; set; }
         public string sugarCustomerid { get; set; }
    }
}
