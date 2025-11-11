using Galaxy.Common;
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
    public class cdoImmigrationPaymentTransaction : doImmigrationPaymentTransaction
    {
        public cdoImmigrationPaymentTransaction()
        {
            source_ref_id = PaymentInterfaceConstants.Payment_Transaction.SourceRef.SOURCE_REF_ID;
            provider_type_id = PaymentInterfaceConstants.ProviderMaster.ProviderType.PROVIDER_TYPE_ID;
            payment_response_code_id = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.PAYMENT_RESPONSE_STATUS_ID;
            transaction_status_id = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.PG_TRANSACTION_STATUS_ID;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string source_ref_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string provider_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string payment_response_code_description { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string transaction_status_description { get; set; }
        [DataMember]
        public decimal TotalPayableAmount { get; set; }
        [DataMember]
        public string PaymentGatewayUrl { get; set; }
        [DataMember]
        public string client_navigation_url { get; set; }

        //BSP 
        [DataMember]
        public byte[] ExportToExcelFileContent { get; set; }

        [DataMember]
        public string ExportToExcelFileContent_base64 { get; set; }

        [DataMember]
        public string otp { get; set; }

        [DataMember]
        public string token { get; set; }

        // MPaisa
        [DataMember]
        public string merchant_id { get; set; }

        [DataMember]
        public string secretKey { get; set; }

        // For Batch
        [DataMember]
        public string receiptResponse {  get; set; }
        [DataMember]
        public string receiptURL { get; set; }  

    }
}
