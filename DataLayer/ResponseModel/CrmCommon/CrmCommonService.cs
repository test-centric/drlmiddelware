using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel.CrmCommon
{
    [DataContract]
    public class CrmCommonService
    {
        [DataMember(Name = "id", EmitDefaultValue = false)]
        public string SugarId { get; set; }
    }
}
