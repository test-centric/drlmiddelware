using System.Runtime.Serialization;
using DataLayer.MetaData;
using System.Collections.Generic;
using System;


namespace DataLayer.ResponseModel
{
    [DataContract]
    public class CallActivityResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 2)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 3)]
        public List<string> lstError { get; set; }

        [DataMember(Name = "callactivity", EmitDefaultValue = false, Order = 4)]
        public List<CallActivityEntity> lstCallActivity { get; set; }
    }

    [DataContract]
    public class CallActivityRequest
    {
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 0)]
        public string UserName { get; set; }

        [DataMember(Name = "pin", EmitDefaultValue = false, Order = 1)]
        public string PIN { get; set; }

        [DataMember(Name = "callactivitydata", EmitDefaultValue = false, Order = 2)]
        public List<CallActivityEntity> lstCallActivity { get; set; }

        [DataMember(Name = "updatedate", EmitDefaultValue = false, Order = 3)]
        public string UpdateDate { get; set; }
    }

}
