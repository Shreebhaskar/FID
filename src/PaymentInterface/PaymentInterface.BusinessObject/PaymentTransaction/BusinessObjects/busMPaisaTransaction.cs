using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public partial class busMPaisaTransaction : busImmigrationPaymentTransaction
    {
        public busMPaisaTransaction()
        {
            mpaisaidoBase = new cdoMPaisaTransaction();
        }
        public cdoMPaisaTransaction mpaisaidoBase { get; set; }
    }
}
