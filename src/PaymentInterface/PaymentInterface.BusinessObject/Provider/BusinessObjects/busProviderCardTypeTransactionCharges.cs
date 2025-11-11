using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace PaymentInterface.BusinessObjects
{
    public class busProviderCardTypeTransactionCharges : busBase
    {
        public busProviderCardTypeTransactionCharges()
        {
            idoBase = new cdoProviderCardTypeTransactionCharges();
        }
        [DataMember]
        public cdoProviderCardTypeTransactionCharges idoBase { get; set; }
    }
}
