using DataLayer.ResponseModel.CrmCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_ContractProgramResponse : CrmCommonService
    {

        [DataMember(Name = "contractprogramid", EmitDefaultValue = false, Order = 0)]
        public Int64 ContractProgramID { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 1)]
        public string Name { get; set; }

        [DataMember(Name = "account_id", EmitDefaultValue = false, Order = 2)]
        public string CustomerSugarId { get; set; }

        [DataMember(Name = "number", EmitDefaultValue = false, Order = 3)]
        public string Number { get; set; }

        [DataMember(Name = "plan", EmitDefaultValue = false, Order = 4)]
        public string Plan { get; set; }

        [DataMember(Name = "year", EmitDefaultValue = false, Order = 5)]
        public string Year { get; set; }

        [DataMember(Name = "effective", EmitDefaultValue = false, Order = 6)]
        public string Effective { get; set; }

        [DataMember(Name = "payment1_request", EmitDefaultValue = false, Order = 7)]
        public string Payment1_Request { get; set; }

        [DataMember(Name = "payment1_check_no", EmitDefaultValue = false, Order = 8)]
        public string Payment1_CheckNo { get; set; }

        [DataMember(Name = "payment1_amount", EmitDefaultValue = false, Order = 9)]
        public string Payment1_Amount { get; set; }

        [DataMember(Name = "payment1_date", EmitDefaultValue = false, Order = 10)]
        public string Payment1_Date { get; set; }
        
        [DataMember(Name = "payment2_request", EmitDefaultValue = false, Order = 11)]
        public string Payment2_Request { get; set; }
        
        [DataMember(Name = "payment2_check_no", EmitDefaultValue = false, Order = 12)]
        public string Payment2_CheckNo { get; set; }
        
        [DataMember(Name = "payment2_amount", EmitDefaultValue = false, Order = 13)]
        public string Payment2_Amount { get; set; }
        
        [DataMember(Name = "payment2_date", EmitDefaultValue = false, Order = 14)]
        public string Payment2_Date { get; set; }
       
        [DataMember(Name = "description", EmitDefaultValue = false, Order = 15)]
        public string Description { get; set; }
        
        [DataMember(Name = "assigned_user_id", EmitDefaultValue = false, Order = 16)]
        public string UserSugarId { get; set; }
        
        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 17)]
        public DateTime? date_entered { get; set; }
        
        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 18)]
        public string UpdatedDate { get; set; }
        
        
    }
}
