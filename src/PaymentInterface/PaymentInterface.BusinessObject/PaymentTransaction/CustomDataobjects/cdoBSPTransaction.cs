using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public class cdoBSPTransaction 
    {
        public cdoBSPTransaction()
        {
        }

        [DataMember]
        public decimal bsp_visa_debit_card_transaction_charge { get; set; }

        [DataMember]
        public decimal bsp_visa_credit_card_transaction_charge { get; set; }

        [DataMember]
        public decimal other_card_transaction_charge { get; set; }

        [DataMember]
        public decimal bsp_visa_debit_card_payable_amount { get; set; }

        [DataMember]
        public decimal bsp_visa_credit_card_payable_amount { get; set; }

        [DataMember]
        public decimal other_cards_payable_amount { get; set; }

        [DataMember]
        public string merchant_id { get; set; }

        [DataMember]
        public string merchant_secret_key { get; set; }

        [DataMember]
        public string mersecure_key { get; set; }

        [DataMember]
        public string transaction_id { get; set; }
    }
}
