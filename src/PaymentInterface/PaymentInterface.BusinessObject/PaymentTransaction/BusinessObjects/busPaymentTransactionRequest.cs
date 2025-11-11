using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public class busPaymentTransactionRequest : busBase
    {
        [DataMember]
        public string source_ref_value { get; set; }
        [DataMember]
        public long source_primary_key { get; set; }
        [DataMember]
        public string return_url { get; set; }
        [DataMember]
        public string PayAmount { get; set; }
        [DataMember]
        public string SourceRefNo { get; set; }

        [DataMember]
        public string ClientCode { get; set; }
    }
}
