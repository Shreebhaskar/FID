using PaymentInterface.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public class busBSPTransaction : busImmigrationPaymentTransaction
    {
        public busBSPTransaction()
        {
            bspidoBase = new cdoBSPTransaction();
        }
        public cdoBSPTransaction bspidoBase { get; set; }
    }
}
