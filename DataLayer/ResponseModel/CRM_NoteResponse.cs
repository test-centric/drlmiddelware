using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using DataLayer.ResponseModel.CrmCommon;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_NoteListResponse
    {
        [DataMember(Name = "records", EmitDefaultValue = false, Order = 0)]
        public List<CRM_NoteResponse> records { get; set; }
        [DataMember(Name = "next_offset", EmitDefaultValue = false, Order = 1)]
        public string next_offset { get; set; }
    }

    [DataContract]
    public class CRM_NoteResponse
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 1)]
        public string SugarNoteId { get; set; }

        [DataMember(Name = "parent_id", EmitDefaultValue = false, Order = 2)]
        public string SugarCustomerId { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 3)]
        public string Subject { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 4)]
        public string NoteDescription { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 5)]
        public bool deleted { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 6)]
        public string DateEntered { get; set; }

        [DataMember(Name = "created_by", EmitDefaultValue = false, Order = 7)]
        public string CreatedBy { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 8)]
        public string date_modified { get; set; }

        [DataMember(Name = "modified_user_id", EmitDefaultValue = false, Order = 9)]
        public string UpdatedBy { get; set; }
    }

    [DataContract]
    public class CRM_NoteRequest
    {
        public long NoteID { get; set; }

        [DataMember(Name = "id", EmitDefaultValue = false, Order = 1)]
        public string SugarNoteId { get; set; }

        [DataMember(Name = "parent_id", EmitDefaultValue = false, Order = 2)]
        public string SugarCustomerId { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = false, Order = 3)]
        public string Subject { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false, Order = 4)]
        public string NoteDescription { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = false, Order = 5)]
        public bool deleted { get; set; }

        [DataMember(Name = "date_entered", EmitDefaultValue = false, Order = 6)]
        public DateTime date_entered { get; set; }

        [DataMember(Name = "created_by", EmitDefaultValue = false, Order = 7)]
        public string CreatedBy { get; set; }

        [DataMember(Name = "date_modified", EmitDefaultValue = false, Order = 8)]
        public DateTime date_modified { get; set; }

        [DataMember(Name = "modified_user_id", EmitDefaultValue = false, Order = 9)]
        public string UpdatedBy { get; set; }

        [DataMember(Name = "isexport", EmitDefaultValue = false, Order = 10)]
        public bool isexport { get; set; }

        [DataMember(Name = "parent_type", EmitDefaultValue = false, Order = 11)]
        public string SugarModule { get; set; }
    }
}
