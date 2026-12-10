using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class MapClassificationEntity
    {
        [DataMember(Name = "id", EmitDefaultValue = false, Order = 0)]
        public Int32 Id { get; set; }

        [DataMember(Name = "accountclassificationid", EmitDefaultValue = false, Order = 1)]
        public Int32 AccountClassificationId { get; set; }

        [DataMember(Name = "isactive", EmitDefaultValue = false, Order = 2)]
        public int IsActive { get; set; }

        [DataMember(Name = "displayorder", EmitDefaultValue = false, Order = 3)]
        public Int32 DisplayOrder { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 4)]
        public string UpdatedDate { get; set; }

        [DataMember(Name = "mappinimagename", EmitDefaultValue = false, Order = 5)]
        public string MapPinImageName { get; set; }

        [DataMember(Name = "hexcolorcode", EmitDefaultValue = false, Order = 6)]
        public string HexColorCode { get; set; }
    }
}
