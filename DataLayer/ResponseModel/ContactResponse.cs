using System.Runtime.Serialization;
using DataLayer.MetaData;
using System.Collections.Generic;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class ContactResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "customerdata", EmitDefaultValue = false, Order = 2)]
        public List<CustomerUserMasterEntity> lstCustomers { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 3)]
        public List<string> lstSuccessCustomers { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 4)]
        public List<string> lstErrorCustomers { get; set; }

        [DataMember(Name = "contactmasterdata", EmitDefaultValue = false, Order = 5)]
        public List<ContactMasterEntity> lstContactsData { get; set; }
    }
}
