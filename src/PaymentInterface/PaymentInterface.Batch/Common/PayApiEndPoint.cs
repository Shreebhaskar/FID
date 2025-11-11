using DocumentFormat.OpenXml.Office2016.Excel;
using FNPFSABS_Batch;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using PaymentInterface.Entity;

namespace PaymentInterface.Batch
{
    internal static class PayApiEndPoint
    {
        #region Admin
        public static entconfigValueList GetConfigValuesByConfigId(long request)
        {
            entconfigValueList lentconfigValueList = new entconfigValueList();
            entLongData lentLongData = new entLongData() { Data = request };
            string response = RestUtility.RestPost<entLongData>(lentLongData, "admin/getConfigValuesByConfigId");
            lentconfigValueList = PayBatchUtility.DeSerialize<entconfigValueList>(response);
            return lentconfigValueList;
        }
        public static entConfigMetaDataList GetListOfConfigMetaDataByConfigIdAndConstant(int configId, string configConstant)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            entIntStringData request = new entIntStringData() { Data1 = configId,Data2 = configConstant };
            string response = RestUtility.RestPost<entIntStringData>(request, "admin/getListOfConfigMetaDataByConfigIdAndConstant");
            lentConfigMetaDataList = PayBatchUtility.DeSerialize<entConfigMetaDataList>(response);
            return lentConfigMetaDataList;
        }
        public static void SaveProcessLogForPaymentBatch(string processName,string logType,string logMessage)
        {
            entStringData3 lentStringData3 = new entStringData3();
            lentStringData3.Data1 = processName;
            lentStringData3.Data2 = logType;
            lentStringData3.Data3 = logMessage;

            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            string response = RestUtility.RestPost<entStringData3>(lentStringData3, "admin/saveProcessLogForPaymentBatch");
        }

        #endregion

        #region Transaction

        public static entImmigrationPaymentTransactionForPaymentList GetInProgressPaymentTransaction()
        {
            entImmigrationPaymentTransactionForPaymentList lentImmigrationPaymentTransactionForPaymentList = new entImmigrationPaymentTransactionForPaymentList();
            
            string response = RestUtility.RestGet("PaymentTransaction/getInProgressPaymentTransaction");
            lentImmigrationPaymentTransactionForPaymentList = PayBatchUtility.DeSerialize<entImmigrationPaymentTransactionForPaymentList>(response);
            
            return lentImmigrationPaymentTransactionForPaymentList;
        }
        public static entImmigrationPaymentTransactionForPayment CheckProviderTransactionStatus(entImmigrationPaymentTransactionForPayment request)
        {
            entImmigrationPaymentTransactionForPayment lentImmigrationPaymentTransactionForPayment = new entImmigrationPaymentTransactionForPayment();

            string response = RestUtility.RestPost<entImmigrationPaymentTransactionForPayment>(request, "PaymentTransaction/checkProviderTransactionStatus");
            lentImmigrationPaymentTransactionForPayment = PayBatchUtility.DeSerialize<entImmigrationPaymentTransactionForPayment>(response);

            return lentImmigrationPaymentTransactionForPayment;
        }

        #endregion
    }
}
