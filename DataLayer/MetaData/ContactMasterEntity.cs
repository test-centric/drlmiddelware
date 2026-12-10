using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataLayer.MetaData
{
    [DataContract]
    public class ContactMasterEntity
    {
        [DataMember(Name = "contactid", EmitDefaultValue = false, Order = 0)]
        public Int64 ContactID { get; set; }

        [DataMember(Name = "devicecontactid", EmitDefaultValue = false, Order = 1)]
        public string DeviceContactID { get; set; }

        [DataMember(Name = "devicecustomerid", EmitDefaultValue = false, Order = 2)]
        public string DeviceCustomerID { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 3)]
        public Int64 CustomerID { get; set; }

        [DataMember(Name = "contactname", EmitDefaultValue = false, Order = 4)]
        public string ContactName { get; set; }

        [DataMember(Name = "contactrole", EmitDefaultValue = false, Order = 5)]
        public string ContactRole { get; set; }

        [DataMember(Name = "contactemail", EmitDefaultValue = false, Order = 6)]
        public string ContactEmail { get; set; }

        [DataMember(Name = "contactphone", EmitDefaultValue = false, Order = 7)]
        public string ContactPhone { get; set; }

        [DataMember(Name = "contactfax", EmitDefaultValue = false, Order = 15)]
        public string ContactFax { get; set; }

        [DataMember(Name = "importedfrom", EmitDefaultValue = false, Order = 8)]
        public Int32 ImportedFrom { get; set; }

        [DataMember(Name = "isexported", EmitDefaultValue = false, Order = 9)]
        public bool IsExported { get; set; }

        [DataMember(Name = "deleted", EmitDefaultValue = true, Order = 10)]
        public bool IsDeleted { get; set; }

        [DataMember(Name = "createdby", EmitDefaultValue = false, Order = 11)]
        public Int64? CreatedBy { get; set; }

        public DateTime CreateDateTime { get; set; }

        [DataMember(Name = "createdate", EmitDefaultValue = false, Order = 12)]
        public string CreateDate { get; set; }

        [DataMember(Name = "updatedby", EmitDefaultValue = false, Order = 13)]
        public Int64? UpdatedBy { get; set; }

        public DateTime UpdateDateTime { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 14)]
        public string Updatedate { get; set; }

        [DataMember(Name = "rankid", EmitDefaultValue = false, Order = 15)]
        public Int64? RankID { get; set; }

        [DataMember(Name = "positionid", EmitDefaultValue = false, Order = 16)]
        public Int64? PositionID { get; set; }

        [DataMember(Name = "FirstName", EmitDefaultValue = false, Order = 17)]
        public string FirstName { get; set; }

        [DataMember(Name = "LastName", EmitDefaultValue = false, Order = 18)]
        public string LastName { get; set; }

        [DataMember(Name = "ContactCellPhone", EmitDefaultValue = false, Order = 19)]
        public string ContactCellPhone { get; set; }

        [DataMember(Name = "ContactNote", EmitDefaultValue = false, Order = 20)]
        public string ContactNote { get; set; }

    }

    [DataContract]
    public class ContactUserMasterEntity
    {
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "contactdata", EmitDefaultValue = false, Order = 2)]
        public List<ContactMasterEntity> lstContacts { get; set; }

    }
}
