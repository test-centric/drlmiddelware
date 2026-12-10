using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CRM_UserResponse
    {
        [DataMember(Name = "user_id", EmitDefaultValue = false, Order = 0)]
        public Int64 UserID { get; set; }

        [DataMember(Name = "first_name", Order = 1)]
        public string FirstName { get; set; }

        [DataMember(Name = "last_name", Order = 2)]
        public string LastName { get; set; }

        [DataMember(Name = "email1", Order = 3)]
        public string EmailID { get; set; }

        [DataMember(Name = "contactno", Order = 4)]
        public string ContactNo { get; set; }

        [DataMember(Name = "location", Order = 5)]
        public string Location { get; set; }

        [DataMember(Name = "user_name", Order = 6)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", Order = 7)]
        public string PIN { get; set; }

        [DataMember(Name = "roleid", Order = 8)]
        public Int32 RoleID { get; set; }

        [DataMember(Name = "rolename", EmitDefaultValue = false, Order = 9)]
        public string RoleName { get; set; }

        [DataMember(Name = "territoryid", Order = 10)]
        public string TerritoryID { get; set; }

        [DataMember(Name = "territoryname", EmitDefaultValue = false, Order = 11)]
        public string TerritoryName { get; set; }

        [DataMember(Name = "sellerrepresentativetobaccopermitno", Order = 12)]
        public string SellerRepresentativeTobaccoPermitNo { get; set; }

        [DataMember(Name = "managerid", Order = 13)]
        public Int64 ManagerID { get; set; }

        [DataMember(Name = "importedfrom", Order = 14)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "createddate", EmitDefaultValue = false, Order = 15)]
        public DateTime CreatedDate { get; set; }

        [DataMember(Name = "createdby", EmitDefaultValue = false, Order = 16)]
        public Int64 CreatedBy { get; set; }

        [DataMember(Name = "updateddate", EmitDefaultValue = false, Order = 17)]
        public DateTime UpdatedDate { get; set; }

        [DataMember(Name = "updatedby", EmitDefaultValue = false, Order = 18)]
        public Int64 UpdatedBy { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 19)]
        public string UpdateDate { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 20)]
        public string CreateDate { get; set; }

        [DataMember(Name = "zoneid", EmitDefaultValue = false, Order = 21)]
        public Int32 ZoneID { get; set; }

        [DataMember(Name = "regionid", EmitDefaultValue = false, Order = 22)]
        public Int32 RegionID { get; set; }

        [DataMember(Name = "newpin", EmitDefaultValue = false, Order = 23)]
        public string NewPin { get; set; }


        [DataMember(Name = "id", EmitDefaultValue = false, Order = 24)]
        public string sugar_UserId { get; set; }




    }

}
