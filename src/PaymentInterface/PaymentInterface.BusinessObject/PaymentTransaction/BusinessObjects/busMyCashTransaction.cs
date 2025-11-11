using PaymentInterface.BusinessObjects;

namespace PaymentInterface.BusinessObjects
{
    public  class busMyCashTransaction : busImmigrationPaymentTransaction
    {
        public busMyCashTransaction()
        {
            mycashidoBase = new cdoMyCashTransaction();
        }
        public cdoMyCashTransaction mycashidoBase { get; set; }
    }
}
