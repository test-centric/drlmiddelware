using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.MetaData
{
    [DataContract]
    public class NearByCustomer
    {
        [DataMember(Name = "customername", EmitDefaultValue = false, Order = 0)]
        public String CustomerName { get; set; }

        [DataMember(Name = "address", EmitDefaultValue = false, Order = 1)]
        public String Address { get; set; }

        [DataMember(Name = "cityname", EmitDefaultValue = false, Order = 2)]
        public String City { get; set; }

        [DataMember(Name = "statename", EmitDefaultValue = false, Order = 3)]
        public String State { get; set; }

        [DataMember(Name = "zipcode", EmitDefaultValue = false, Order = 4)]
        public String zipcode { get; set; }

        [DataMember(Name = "latitude", EmitDefaultValue = false, Order = 5)]
        public String Latitude { get; set; }

        [DataMember(Name = "longitude", EmitDefaultValue = false, Order = 6)]
        public String Longitude { get; set; }

        [DataMember(Name = "customerid", EmitDefaultValue = false, Order = 7)]
        public String CustomerID { get; set; }
    }
    [DataContract]
    public class NearByCustomerRequest
    {
        [DataMember(Name = "userid", EmitDefaultValue = false, Order = 0)]
        public String UserId { get; set; }

        [DataMember(Name = "latitude", EmitDefaultValue = false, Order = 1)]
        public String latitude { get; set; }

        [DataMember(Name = "longitude", EmitDefaultValue = false, Order = 2)]
        public String longitude { get; set; }

        [DataMember(Name = "distance", EmitDefaultValue = false, Order = 3)]
        public String distance { get; set; }
    }
}
