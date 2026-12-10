using System;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class MasterTableTypeEntity
    {
        [DataMember]
        public byte Id { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public byte DisplayOrder { get; set; }

        [DataMember]
        public byte IsActive { get; set; }

        [DataMember]
        public string CreatedDate { get; set; }

        [DataMember]
        public string UpdatedDate { get; set; }

    }
}


