using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class AccountClassificationTypeMasterEntity
    {
        [DataMember(Name = "accountclassificationid", EmitDefaultValue = false, Order = 0)]
        public Int64 AccountClassificationID { get; set; }

        [DataMember(Name = "accountclassificationname", EmitDefaultValue = false, Order = 1)]
        public string AccountClassificationName { get; set; }

        [DataMember(Name = "customertype", EmitDefaultValue = false, Order = 2)]
        public int? CustomerType { get; set; }
    }

    [DataContract]
    public class RankMasterEntity
    {
        [DataMember]
        public Int64 RankID { get; set; }

        [DataMember]
        public string Rank { get; set; }

        [DataMember]
        public DateTime CreatedDate { get; set; }
        [DataMember]
        public string CreatedDateTime { get; set; }

        [DataMember]
        public Int64 CreatedBy { get; set; }

        [DataMember]
        public DateTime UpdatedDate { get; set; }

        [DataMember]
        public Int64 UpdatedBy { get; set; }

        [DataMember]
        public string UpdatedDateTime { get; set; }
    }

    [DataContract]
    public class PositionMasterEntity
    {
        [DataMember]
        public Int64 PositionID { get; set; }

        [DataMember]
        public string Position { get; set; }

        [DataMember]
        public DateTime CreatedDate { get; set; }

        [DataMember]
        public Int64 CreatedBy { get; set; }

        [DataMember]
        public DateTime UpdatedDate { get; set; }

        [DataMember]
        public Int64 UpdatedBy { get; set; }
        [DataMember]
        public string UpdatedDateTime { get; set; }

        [DataMember]
        public string CreatedDateTime { get; set; }
    }
}
