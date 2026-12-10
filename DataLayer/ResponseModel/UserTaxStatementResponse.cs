using System.Collections.Generic;
using System.Runtime.Serialization;
using DataLayer.MetaData;
using System;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class UserTaxStatementResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 3)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 4)]
        public List<string> lstError { get; set; }
    }
}
