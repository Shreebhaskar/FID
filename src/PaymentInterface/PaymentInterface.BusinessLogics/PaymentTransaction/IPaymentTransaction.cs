using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessLogics
{
    public interface IPaymentProcessing
    {
        busImmigrationPaymentTransaction CalculatePaymentTransactionFees(entImmigrationPaymentTransactionForPayment request);
        busImmigrationPaymentTransaction CreatePaymentTransaction(entImmigrationPaymentTransactionForPayment request);
        busImmigrationPaymentTransaction SavePaymentTransactionResponse(entImmigrationPaymentTransactionForPayment request);
        busImmigrationPaymentTransaction CheckProviderTransactionStatus(entImmigrationPaymentTransactionForPayment request);
        busImmigrationPaymentTransaction GetProviderTransactionStatusResponse (entImmigrationPaymentTransactionForPayment request);
        busImmigrationPaymentTransaction CancelPaymentTransaction(long request);
    }

    public static class PaymentProcessing
    {
        public static busImmigrationPaymentTransaction CalculatePaymentTransactionFees(IPaymentProcessing iPaymentProcessing, entImmigrationPaymentTransactionForPayment aentImmigrationPaymentTransactionForPayment)
        {
            return iPaymentProcessing.CalculatePaymentTransactionFees(aentImmigrationPaymentTransactionForPayment);
        }
        public static busImmigrationPaymentTransaction CreatePaymentTransaction(IPaymentProcessing iPaymentProcessing, entImmigrationPaymentTransactionForPayment aentImmigrationPaymentTransactionForPayment)
        {
            return iPaymentProcessing.CreatePaymentTransaction(aentImmigrationPaymentTransactionForPayment);
        }
        public static busImmigrationPaymentTransaction SavePaymentTransactionResponse(IPaymentProcessing iPaymentProcessing, entImmigrationPaymentTransactionForPayment aentImmigrationPaymentTransactionForPayment)
        {
            return iPaymentProcessing.SavePaymentTransactionResponse(aentImmigrationPaymentTransactionForPayment);
        }
        public static busImmigrationPaymentTransaction CheckProviderTransactionStatus(IPaymentProcessing iPaymentProcessing, entImmigrationPaymentTransactionForPayment aentImmigrationPaymentTransactionForPayment)
        {
            return iPaymentProcessing.CheckProviderTransactionStatus(aentImmigrationPaymentTransactionForPayment);
        }
        public static busImmigrationPaymentTransaction CancelPaymentTransaction(IPaymentProcessing iPaymentProcessing, long request)
        {
            return iPaymentProcessing.CancelPaymentTransaction(request);
        }
    }
}
