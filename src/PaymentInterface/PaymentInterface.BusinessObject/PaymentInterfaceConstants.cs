using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public static class PaymentInterfaceConstants
    {
        public static class LogType
        {
            public const int LOG_TYPE_ID = 7;
            public const string LOG_TYPE_CONST = "LOGTY";
            public const string SUMMARY_TYPE_CONST = "SUMRY";
            public const string DETAIL_TYPE_CONST = "DETIL";

            public const string BATCH_PROCESS_NAME = "Payment Status Status Checker Batch";

            public static string DETAIL_LOG_MESSAGE = "Summary";
            public static string SUMMARY_LOG_MESSAGE = "Detail";

        }

        public static class Common
        {
            public const string Yes = "Y";
            public const string No = "N";
            public const int ClientloginAttempt = 0;
            public const string Time_Format = "HHmmss";

            public static class ConfiguredGroup
            {
                public const int PaymentAlter_Config_ID = 5011;
                public const string PaymentAlter_Config_Constatnt = "PAYCR";
                public const string PaymentAlter_Config_MetaData = "PaymentVerificationOfficer";
            }
        }
        public static class ProviderMaster
        {
            public static class ProviderCategory
            {
                public const int PROVIDER_CATEGORY_ID = 5001;
                public const string CATEGORY_WALLET = "WALET";
                public const string CATEGORY_BANK = "BANK";
                public const string CATEGORY_CARD = "CARD";
            }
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
            public static class ProviderStatus
            {
                public const int PROVIDER_STATUS_ID = 5003;
                public const string ACTIVE = "ACTIV";
                public const string IN_ACTIVE = "INACT";
            }
            public static class CardTypeName
            {
                public const int CARD_TYPE_NAME_ID = 5004;
                public const string MPAISA_WALLET = "MPSAV";
                public const string MYCASH_WALLET = "MYCSV";

                public const string BSP_DEBIT_CARD = "BSCRD";
                public const string BSP_VISA_CARD = "VISA";
                public const string BSP_MASTER_CARD = "MASTR";
                public const string BSP_AME_EXP_CARD = "AMREX";
                public const string BSP_DIN_CLU_CARD = "DNRCL";

            }
            public static class CardType
            {
                public const int CARD_TYPE_ID = 5005;
                public const string VISA = "VISA";
                public const string MASTER = "MASTR";
                public const string AMERICAN_EXPRESS = "AMREX";
                public const string DINNERS_CLUB = "DNRCL";
                public const string BSP_DEBIT_CARD = "BSPCR";

            }
        }
        public static class Payment_Transaction
        {
            public static class SourceRef
            {
                public const int SOURCE_REF_ID = 5006;
                public const string PERMIT_APP = "PERAP";
            }

            public static class PaymentResponseStatus
            {
                public const int PAYMENT_RESPONSE_STATUS_ID = 5007;
                public const string SUCCESS = "SUCSS";
                public const string FAILURE = "FAILR";
                public const string IN_PROGRESS = "INPRO";
                public const string PAY_INITIATED = "PYINI";
            }
            public static class TransactionStatus
            {
                public const int PG_TRANSACTION_STATUS_ID = 5008;
                public const string TRANSACTION_STATUS_CREATED = "CRTED";
                public const string TRANSACTION_STATUS_REQUEST_INITIATED = "RQINT";
                public const string TRANSACTION_STATUS_RESPONSE_RECEIVED = "RSRVD";
            }

            // Payment Response Code
            //public const int PG_Response_Code_Id = 602;
            //public const string PG_Success_Code = "100";
            //public const string PG_Invalid_Input_Code = "101";
            //public const string PG_Invalid_Client_Code_Code = "102";
            //public const string PG_Duplicate_Order_Number_Code = "103";
            //public const string PG_Invalid_Order_Id_Code = "104";
            //public const string PG_Invalid_Amount_Code = "105";
            //public const string PG_Invalid_Return_Url_Code = "106";
            //public const string PG_Client_Code_Mismatch_Code = "107";
            //public const string PG_Transaction_Not_Supported_Code = "108";
            //public const string PG_Internal_Error_Code = "109";
            //public const string PG_Payment_Failed_Code = "110";
            //public const string PG_Payment_Requested_Code = "111";
            //public const string PG_Transaction_Expired_Code = "112";
            //public const string PG_Invalid_OTP_Code = "113";
            //public const string PG_Cancelled_Transaction = "114";



            public static class MPAISA
            {
                public const string Pending = "PENDING";
                public const string Success = "SUCCESS";
                public const string AuthenticationFailed = "Authentication Failed";
                public const string NoAccountAssociated = "No MPAiSA Account Associated with this Number";
                public const string TransactionNotFound = "Transaction Not Found";
                public const string TransactionMismatch = "Transaction Mismatch";
                public const string OTP_AuthFailed = "OTP Authentication Failed";
                public const string BusinessAccountNotExist = "Business Account does not exist";
                public const string NotEnoughBalance = "Customer does not have enough balance";
                public const string InvalidInput = "Invalid Input";
                public const string RequestAlreadyExists = "Request already exists and inprogress";
                public const string CancelledTransaction = "Cancelled Transaction";
                public const string TransactionCompleted = "Transaction Completed Successfully";
                public const string TransactionFailed = "Transaction Failed";
                public const string Recaptcha_Failed = "Recaptcha Failed";
                public const string TooManyFailedAttempts = "Too many Failed Attempts";
                public const string MPaisaTransactionFailed = "MPaisa transaction failed";
                public const string PaymentReceived = "Payment Received";
                public const string MemberAccountUpdated = "FNPF Member Account Updated";
                public const string PaymentDeclined = "Payment Declined";
                public const string TransactionCancelled = "MPAISA Transaction Cancelled";
                public const string InadequateBalance = "MPAISA account has inadequate balance";
                public const string AccountNotExists = "MPAISA account does not exist";
                public const string OrderIdInvalid = "Order id invalid";

            }
            public static class MyCash
            {
                public const string MN_Payment_Request = "paymentRequest";
                public const string MN_SendOTP = "sendOTP";
                public const string MN_Approve_Payment = "approvePayment";

                public const string success = "Success";
                public const string PaymentRequestCompleted = "Payment Request Completed.";
                public const string APIKeyError = "API Key Error";
                public const string InvalidUserKey = "Invalid User key (User is not matching API key passed)";
                public const string InvalidMethodPassed = "Invalid Method passed";
                public const string MyCashPaymentSystemError = "MyCash Payment system error";
                public const string InvalidProductID = "Invalid Product ID";
                public const string MandatoryParameterIsEmpty = "Mandatory parameter is empty";
                public const string InvalidCustomerMobileNumber = "Invalid customer mobile number";

            }
        }
        public static class Exception_Messages
        {
            public const string Ex_Not_Valid_Base_64 = "The input is not a valid Base-64 string";
        }
        public class PaymentTransactionBatch
        {
            public const int PAYMENT_BATCH_CONFIG_ID = 5015;
            public const string PAYMENT_BATCH_CONST = "PYBTH";
            public const string PAYMENT_BATCH_TIMEOUT_META = "PaymentBatchTimeout";
            public const string IS_PAYMENT_BATCH_RUN_META = "IsPaymentNeedsToRun";
            public const string TRANSACTION_TIME_META = "TransactionTime";
        }
        

    }
}
