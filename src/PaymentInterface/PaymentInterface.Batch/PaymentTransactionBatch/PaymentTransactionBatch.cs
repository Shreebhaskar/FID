using Galaxy.BaseModules;
using Galaxy.BaseObjects;
using Galaxy.Common;
using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;

namespace PaymentInterface.Batch
{
    public class PaymentTransactionBatch
    {
        private static bool CheckIfBatchWillTriggeredorNot()
        {
            try
            {
                string isPaymentBatchNeedToRun = PayBatchUtility.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant
                    (PayBatchConstants.PaymentTransactionBatch.PAYMENT_BATCH_CONFIG_ID, PayBatchConstants.PaymentTransactionBatch.PAYMENT_BATCH_CONST,
                    PayBatchConstants.PaymentTransactionBatch.IS_PAYMENT_BATCH_RUN_META);

                if (isPaymentBatchNeedToRun == "Y")
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return false;
        }
        public void ExecutePaymentPostingBatch()
        {
            try
            {
                bool TriggerBatch = CheckIfBatchWillTriggeredorNot();
                if (TriggerBatch)
                {
                    ProcessPendingTransaction();
                }
            }
            catch (Exception ex)
            {
                PayBatchUtility.LogException("Error At ExecutePaymentPostingBatch() ==> " + ex.Message);
            }
        }
        public void ProcessPendingTransaction()
        {
            try
            {
                entImmigrationPaymentTransactionForPaymentList lentImmigrationPaymentTransactionForPaymentList = PayApiEndPoint.GetInProgressPaymentTransaction();

                if (lentImmigrationPaymentTransactionForPaymentList.IlstentImmigrationPaymentTransactionForPayment != null &&
                    lentImmigrationPaymentTransactionForPaymentList.IlstentImmigrationPaymentTransactionForPayment.Count > 0)
                {
                    foreach (entImmigrationPaymentTransactionForPayment lentImmigrationPaymentTransactionForPayment in lentImmigrationPaymentTransactionForPaymentList.IlstentImmigrationPaymentTransactionForPayment)
                    {
                        string transactiontime = PayBatchUtility.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(
                        PaymentInterfaceConstants.PaymentTransactionBatch.PAYMENT_BATCH_CONFIG_ID, PaymentInterfaceConstants.PaymentTransactionBatch.PAYMENT_BATCH_CONST,
                        PaymentInterfaceConstants.PaymentTransactionBatch.TRANSACTION_TIME_META);

                        double.TryParse(transactiontime, out double transactionInMin);
                        DateTime transactionStartTime = DateTime.MinValue;
                        transactionStartTime = Convert.ToDateTime(lentImmigrationPaymentTransactionForPayment.TransactionStartTime);
                        DateTime expectedCompletionTime = transactionStartTime.AddMinutes(transactionInMin);

                        if (expectedCompletionTime < DateTime.Now)
                        {
                            CheckPaymentTransactionStatus(lentImmigrationPaymentTransactionForPayment);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog("Error At ProcessPendingTransaction() ==> " + ex.Message);
            }
        }
        public void CheckPaymentTransactionStatus(entImmigrationPaymentTransactionForPayment paymentTransaction)
        {
            try
            {
                if (paymentTransaction != null)
                {
                    if (paymentTransaction.ProviderTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYP_MPISA)
                    {
                        CheckMPaisaTransactionStatus(paymentTransaction);
                    }
                    else if (
                        paymentTransaction.ProviderTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_VISA ||
                        paymentTransaction.ProviderTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_MASTER ||
                        paymentTransaction.ProviderTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_AME_EXP ||
                        paymentTransaction.ProviderTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_DIN_CLB ||
                        paymentTransaction.ProviderTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_BSP_DEB_CRD
                        )
                    {
                        // CheckMPaisaTransactionStatus(paymentTransaction);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private entImmigrationPaymentTransactionForPayment CheckMPaisaTransactionStatus(entImmigrationPaymentTransactionForPayment paymentTransaction)
        {
            if(paymentTransaction != null && paymentTransaction.PaymentImmigrationTransactionId > 0)
            {
                return PayApiEndPoint.CheckProviderTransactionStatus(paymentTransaction);
            }
            return new entImmigrationPaymentTransactionForPayment();
        }
    }
}
