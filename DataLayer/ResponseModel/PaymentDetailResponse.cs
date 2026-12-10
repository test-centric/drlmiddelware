using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ResponseModel
{
    [DataContract]
    public class PaymentDetailResponse
    {
        [DataMember(Name = "responsestatus", EmitDefaultValue = false, Order = 0)]
        public string ResponseStatus { get; set; }

        [DataMember(Name = "errormsg", EmitDefaultValue = false, Order = 1)]
        public string ErrorMsg { get; set; }

        [DataMember(Name = "success", EmitDefaultValue = false, Order = 2)]
        public List<string> lstSuccess { get; set; }

        [DataMember(Name = "error", EmitDefaultValue = false, Order = 3)]
        public List<string> lstError { get; set; }

        [DataMember(Name = "paymentdetail", EmitDefaultValue = false, Order = 4)]
        public PaymentDetail paymentDetail { get; set; }
    }
    [DataContract]
    public class PaymentDetail
    {
        [DataMember(Name = "authresultcode", EmitDefaultValue = false, Order = 0)]
        public string AuthResultCode { get; set; }

        [DataMember(Name = "receiptnumber", EmitDefaultValue = false, Order = 1)]
        public string ReceiptNumber { get; set; }

        [DataMember(Name = "cardbrand", EmitDefaultValue = false, Order = 2)]
        public string CardBrand { get; set; }

        [DataMember(Name = "cclastfourdigit", EmitDefaultValue = false, Order = 3)]
        public string CCLastFourDigit { get; set; }
    }

}
