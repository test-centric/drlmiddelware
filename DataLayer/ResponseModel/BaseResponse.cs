using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class BaseResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "issuccess", EmitDefaultValue = false, Order = 2)]
        public bool IsSuccess { get; set; }
    }
}
