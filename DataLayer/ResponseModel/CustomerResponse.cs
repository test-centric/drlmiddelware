using System.Runtime.Serialization;
using DataLayer.MetaData;
using System.Collections.Generic;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CustomerResponse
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

        [DataMember(Name = "contactsuccess", EmitDefaultValue = false, Order = 5)]
        public List<string> lstSuccessContacts { get; set; }

        [DataMember(Name = "contacterror", EmitDefaultValue = false, Order = 6)]
        public List<string> lstErrorContacts { get; set; }

        [DataMember(Name = "customerdistsuccess", EmitDefaultValue = false, Order = 5)]
        public List<string> lstSuccessCustomerDist { get; set; }

        [DataMember(Name = "customerdisterror", EmitDefaultValue = false, Order = 6)]
        public List<string> lstErrorCustomerDist { get; set; }

        [DataMember(Name = "customermasterdata", EmitDefaultValue = false, Order = 7)]
        public List<CustomerMasterEntity> lstCustomersData { get; set; }
    }

    [DataContract]
    public class NearByCustomerResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "customerdata", EmitDefaultValue = false, Order = 2)]
        public List<NearByCustomer> lstCustomers { get; set; }
    }

    [DataContract]
    public class CustomerDistributorResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "customerdistributordata", EmitDefaultValue = false, Order = 2)]
        public List<CustomerDistributorEntity> lstCustomerDistributor { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 3)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 4)]
        public List<string> lstError { get; set; }

    }
}
