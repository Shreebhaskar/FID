
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    public class cdoProviderCardTypeTransactionCharges : doProviderCardTypeTransactionCharges
    {
        public cdoProviderCardTypeTransactionCharges()
        {

        }
    }
}
