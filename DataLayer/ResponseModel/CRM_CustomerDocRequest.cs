using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_CustomerDocRequest
    {
        [DataMember(Name = "name", EmitDefaultValue = false, Order = 0)]
        public string name { get; set; }
        [DataMember(Name = "document_name", EmitDefaultValue = false, Order = 1)]
        public string DocumentName { get; set; }
        [DataMember(Name = "description", EmitDefaultValue = false, Order = 2)]
        public string description { get; set; }
        [DataMember(Name = "filename", EmitDefaultValue = false, Order = 3)]
        public string filename { get; set; }
        [DataMember(Name = "fileuri", EmitDefaultValue = false, Order = 4)]
        public string fileuri { get; set; }
        [DataMember(Name = "link_name", EmitDefaultValue = false, Order = 5)]
        public string link_name { get; set; }
        [DataMember(Name = "ids", EmitDefaultValue = false, Order = 6)]
        public List<string> ids { get; set; }
        [DataMember(Name = "CustomerDocumenId", EmitDefaultValue = false, Order = 7)]
        public Int64 CustomerDocumenId { get; set; }
        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 8)]
        public string UserSugarId { get; set; }
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 9)]
        public string SugarCustomerDocId { get; set; }
        [DataMember(Name = "template_type", EmitDefaultValue = false, Order = 10)]
        public string template_type { get; set; }

        
        public string SugarDocId { get; set; }


    }
}
