using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class RackCategoryMasterEntity
    {
        [DataMember(Name = "id", Order = 0)]
        public long Id { get; set; }

        [DataMember(Name = "description", Order = 1)]
        public string Description { get; set; }

        [DataMember(Name = "createddate", Order = 2)]
        public DateTime? CreatedDate { get; set; }

        [DataMember(Name = "isdeleted", Order = 3)]
        public bool? IsDeleted { get; set; }

        [DataMember(Name = "updateddate", Order = 4)]
        public DateTime? UpdatedDate { get; set; }

        [DataMember(Name = "rackfilecontents", EmitDefaultValue = false, Order = 5)]
        public List<RackImagesEntity> rackFileContents { get; set; }

        [DataMember(Name = "rackimageid", EmitDefaultValue = false, Order = 6)]
        public string RackImageId { get; set; }

    }
    [DataContract]
    public class RackCategoryDetailEntity
    {
        [DataMember(Name = "subcategoryId")]
        public long Id { get; set; }

        [DataMember(Name = "subcategorydescription")]
        public string Description { get; set; }

        [DataMember(Name = "itemnumber")]
        public string ItemNumber { get; set; }

        [DataMember(Name = "quantity")]
        public long? Quantity { get; set; }

        public long RackCategoryId { get; set; }

        [DataMember(Name = "createddate")]
        public DateTime? CreatedDate { get; set; }

        [DataMember(Name = "isdeleted")]
        public bool? IsDeleted { get; set; }

        [DataMember(Name = "updateddate")]
        public DateTime? UpdatedDate { get; set; }

        public List<RackImagesEntity> fileContents { get; set; }

        //public string Image { get; set; }

        public string RackImageIds { get; set; }

        //public List<RackCategoryDetailEntity> fileContents { get; set; }

    }

    [DataContract]
    public class RackImagesEntity
    {
        public long Id { get; set; }
        public long RackCategoryMasterId { get; set; }
        public long RackCategoryDetailId { get; set; }
        public string Image { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }
}