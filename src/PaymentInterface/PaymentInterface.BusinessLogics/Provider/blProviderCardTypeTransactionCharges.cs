using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using PaymentInterface.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessLogics
{
    public class blProviderCardTypeTransactionCharges : blBase
    {
        public blProviderCardTypeTransactionCharges(busProviderCardTypeTransactionCharges abusProviderCardTypeTransactionCharges) : base(abusProviderCardTypeTransactionCharges)
        {
            ibusProviderCardTypeTransactionCharges = abusProviderCardTypeTransactionCharges;
        }
        public busProviderCardTypeTransactionCharges ibusProviderCardTypeTransactionCharges { get; set; }
    }
}
