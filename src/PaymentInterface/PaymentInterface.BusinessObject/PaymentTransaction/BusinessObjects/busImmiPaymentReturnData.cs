using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public class busImmiPaymentReturnData
    {
        [DataMember]
        public string source_ref_value { get; set; }
        [DataMember]
        public long source_primary_key { get; set; }
        [DataMember]
        public string bank_name { get; set; }
        [DataMember]
        public string transaction_date { get; set; }
        [DataMember]
        public decimal debitamount { get; set; }
        [DataMember]
        public string responsecode { get; set; }
        [DataMember]
        public string responsemessage { get; set; }
        [DataMember]
        public string transactionno { get; set; }
        [DataMember]
        public string narration { get; set; }

        [DataMember]
        public string client_code { get; set; }
    }
}
