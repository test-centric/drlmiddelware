using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class FavoriterEntity
    {
        
        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 0)]
        public long UserId { get; set; }

        [DataMember(Name = "productid", EmitDefaultValue = false, Order = 1)]
        public long ProductID { get; set; }

        [DataMember(Name = "isdeleted", EmitDefaultValue = false, Order = 2)]
        public bool? IsDeleted { get; set; } = false;

        [DataMember(Name = "createdby", EmitDefaultValue = false, Order = 3)]
        public Int64? CreatedBy { get; set; }

        public DateTime CreateDateTime { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 4)]
        public string CreateDate { get; set; }

        [DataMember(Name = "updatedby", EmitDefaultValue = false, Order = 5)]
        public Int64? UpdatedBy { get; set; }

        public DateTime UpdateDateTime { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 6)]
        public string Updatedate { get; set; }

        [DataMember(Name = "isexported", EmitDefaultValue = false, Order = 6)]
        public string isExported { get; set; }

        [DataMember(Name = "favoriteid", EmitDefaultValue = false, Order = 7)]
        public string FavoriteID { get; set; }



    }

}
