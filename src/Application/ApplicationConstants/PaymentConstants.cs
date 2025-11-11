using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationConstants
{
    public static class PaymentConstants
    {
        public static class OfflinePaymentTransaction
        {
            public static class Message
            {
                public const int is_Mandatory = 1523;
            }

            public static class Label
            {
                public const string SOURCE_REF_VALUE = "source ref value";
                public const string source_primary_key = "SOURCE PRIMARY KEY";
                public const string transaction_amount = "transaction amount";
                public const string ACCOUNT_NUMBER = "account number";
                public const string account_name = "account name";
                public const string BANK_NAME = "bank name";
                public const string NARRATION = "NARRATION";

            }
        }
        public static class Receipt
        {
            public static class SP_Name
            {
                public const string RefNo_SP = "APP_SP_GeneratePaymentReciptRefNo";
            }

            public static class Config
            {
                public const int RefNo_Config_ID = 2010;
                public const string RefNo_Config_Constatnt = "PAYRF";
                public const string RefNo_Config_MetaData = "PaymentReceiptRefNo";

                public const int Payent_mode_ID = 5010;
                public const string Payent_mode_Config_Constatnt = "OFFLN";
                public const string Payent_ONLINE_mode_Config_Constatnt = "DIRTR";

                public const string tin_no = "5455-454";

                public const int Payent_Verification_ID = 5012;

                public const int receipt_type_ID = 5013;
                public const string Customer_Copy = "CUSCY";
                public const string File_Copy = "FILCY";
                public const string Finance_Copy = "FINCY";

                public const int receipt_tin_ID = 5014;
                public const string receipt_tin_value = "RTINO";
                public const string receipt_tin_meta_data = "ReceiptTinNo";

            }

        }

        public static class PaymentVerification
        {
            public static class SP_Name
            {
                public const string RefNo_SP = "APP_SP_GeneratePaymentReciptRefNo";
            }

            public static class Config
            {
                public const int RefNo_Config_ID = 5011;
                public const string RefNo_Config_Constatnt = "PAYCR";
                public const string RefNo_Config_MetaData = "PaymentVerificationOfficer";

                public const int OffPy_Config_ID = 5017;
                public const string OffPy_Config_Constatnt = "OFPYR";
                public const string OffPy_Config_MetaData = "ManualPaymentVerificationOfficer";
            }

        }
        public static class OnlinePayment
        {
            public static class ProviderType
            {
                public const int PROVIDER_TYPE_ID = 5002;
                public const string PRO_TYP_MPISA = "MPISA";
                public const string PRO_TYPE_MYCASH = "MYCSH";
                public const string PRO_TYPE_VISA = "VISA";
                public const string PRO_TYPE_MASTER = "MASTR";
                public const string PRO_TYPE_AME_EXP = "AMREX";
                public const string PRO_TYPE_DIN_CLB = "DICLB";
                public const string PRO_TYPE_BSP_DEB_CRD = "BSPCR";

            }
            public static class PaymentResponseStatus
            {
                public const int PAYMENT_RESPONSE_STATUS_ID = 5007;
                public const string SUCCESS = "SUCSS";
                public const string FAILURE = "FAILR";
                public const string IN_PROGRESS = "INPRO";
                public const string PAY_INITIATED = "PYINI";
            }
            public static class OnlinePaymentVerificationSearch
            {
                public const string permitApplicationNo = "permitApplicationNo";
                public const string applicantName = "applicantName";
                public const string employerIndividualName = "employerIndividualName";
                public const string paymentTransactionNo = "paymentTransactionNo";
                public const string walletBank = "walletBank";
                public const string provider = "provider";
                public const string transactionAmount = "transactionAmount";
                public const string transactionFees = "transactionFees";
                public const string totalTransactionAmount = "totalTransactionAmount";
                public const string transactionInitiationTime = "transactionInitiationTime";

            }
        }
    }
}
