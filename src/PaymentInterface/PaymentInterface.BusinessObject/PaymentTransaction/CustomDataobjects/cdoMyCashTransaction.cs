using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public class cdoMyCashTransaction
    {
        public cdoMyCashTransaction()
        {
           
        }
        [DataMember]
        public string api_key { get; set; }
        [DataMember]
        public string username { get; set; }
        [DataMember]
        public string password { get; set; }
        [DataMember]
        public string method { get; set; }
        [DataMember]
        public string product_id { get; set; }
        [DataMember]
        public string mycash_mobile_no { get; set; }
        
        // MyCash payment response

        [DataMember]
        public int request_id { get; set;
        }
        [DataMember]
        public int response_code { get; set; }

        [DataMember]
        public string message { get; set; }
        
        [DataMember]
        public string reference_number { get; set; }

        [DataMember]
        public string amount_debit { get; set; }

        [DataMember]
        public string amount_credit { get; set; }

        [DataMember]
        public string fee { get; set; }
        [DataMember]
        public string transaction_id { get; set; }


        // MyCash Customer Data

        [DataMember]
        public string otp { get; set; }
        [DataMember]
        public string enc_otp { get; set; }
        
        [DataMember]
        public string customer_contact_no { get; set; }

    }
}
