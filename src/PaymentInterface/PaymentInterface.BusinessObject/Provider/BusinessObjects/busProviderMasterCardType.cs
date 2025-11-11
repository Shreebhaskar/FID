using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public partial class busProviderMasterCardType : busBase
    {
        public busProviderMasterCardType()
        {
            idoBase = new cdoProviderMasterCardType();
            ibusProviderCardTypeTransactionCharges = new busProviderCardTypeTransactionCharges();
            ilstbusProviderCardTypeTransactionCharges = new List<busProviderCardTypeTransactionCharges>();
        }
        [DataMember]
        public cdoProviderMasterCardType idoBase { get; set; }

        [DataMember]
        public busProviderCardTypeTransactionCharges ibusProviderCardTypeTransactionCharges { get; set; }
        [DataMember]
        public List<busProviderCardTypeTransactionCharges> ilstbusProviderCardTypeTransactionCharges { get; set; }
    }
}
