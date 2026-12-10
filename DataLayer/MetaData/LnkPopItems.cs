using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class LnkPopItems
    {
        [DataMember(Name = "ID", EmitDefaultValue = false, Order = 1)]
        public Int64 ID { get; set; }
        [DataMember(Name = "BrandId", EmitDefaultValue = false, Order = 2)]
        public Int64 BrandIStyleID { get; set; }
        [DataMember(Name = "ProductID", EmitDefaultValue = false, Order = 3)]
        public Int64 ProductID { get; set; }
        [DataMember(Name = "IsDeleted", EmitDefaultValue = false, Order = 4)]
        public bool? IsDeleted { get; set; }
        [DataMember(Name = "CreatedDate", EmitDefaultValue = false, Order = 5)]
        public DateTime CreatedDate { get; set; }
        [DataMember(Name = "CreatedBy", EmitDefaultValue = false, Order = 6)]
        public Int64? CreatedBy { get; set; }
        [DataMember(Name = "UpdatedBy", EmitDefaultValue = false, Order = 7)]
        public Int64? UpdatedBy { get; set; }
        [DataMember(Name = "UpdatedDate", EmitDefaultValue = false, Order = 8)]
        public DateTime? UpdatedDate { get; set; }
        [DataMember(Name = "ProductName", EmitDefaultValue = false, Order = 9)]
        public string ProductName { get; set; }
        [DataMember(Name = "Description", EmitDefaultValue = false, Order = 10)]
        public string Description { get; set; }
        [DataMember(Name = "Hierarchy1", EmitDefaultValue = false, Order = 11)]
        public Int64? Hierarchy1 { get; set; }
        [DataMember(Name = "Hierarchy2", EmitDefaultValue = false, Order = 12)]
        public Int64? Hierarchy2 { get; set; }
        [DataMember(Name = "Hierarchy3", EmitDefaultValue = false, Order = 13)]
        public Int64? Hierarchy3 { get; set; }
        [DataMember(Name = "Hierarchy4", EmitDefaultValue = false, Order = 14)]
        public Int64? Hierarchy4 { get; set; }
        [DataMember(Name = "Hierarchy5", EmitDefaultValue = false, Order = 15)]
        public Int64? Hierarchy5 { get; set; }
    }
}
