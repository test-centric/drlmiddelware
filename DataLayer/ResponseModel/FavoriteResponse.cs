using System.Runtime.Serialization;
using DataLayer.MetaData;
using System.Collections.Generic;


namespace DataLayer.ResponseModel
{
    [DataContract]
    public class FavoriteResponse
    {
         [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

    }
}
