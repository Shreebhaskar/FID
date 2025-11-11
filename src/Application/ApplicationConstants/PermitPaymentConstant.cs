using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationConstants
{
    public static class PermitPaymentConstant
    {
        public static class PermitPaymentReceiptConstantSearch
        {
            public const string permit_application_no = "permitApplicationNo";
            public const string applicant_name = "applicantName";
            public const string permit_type_description = "permitTypeDescription";
            public const string receipt_no = "receiptNo";
            public const string receipt_date = "receiptDate";
            public const string payment_description = "paymentDescription";
        }
        public static class PermitOfflinePaymentConstantSearch
        {
            public const string permit_application_no = "permitApplicationNo";
            public const string applicant_name = "applicantName";
            public const string permit_type_description = "permitTypeDescription";
            public const string status_description = "statusDescription";
            public const string receipt_no = "receiptNo";
            public const string is_payment_verified = "isPaymentVerified";
        }
    }

    public static class PermitPaymentConstQuery 
    {
        public static string GetPermitApplicationByIdOrStatus(long permit_application_id,string status)
        {
            if (permit_application_id <= 0 && string.IsNullOrWhiteSpace(status))
                return string.Empty;

            string text = @"SELECT PA.PERMIT_APPLICATION_ID,PA.PERMIT_APPLICATION_NO,
            PA.STATUS_VALUE,
            CASE WHEN PRAP.NATIONALITY_VALUE IS NOT NULL OR PRAP.NATIONALITY_VALUE !=''
            THEN PRAP.NATIONALITY_VALUE ELSE  APAP.NATIONALITY_VALUE END NATIONALITY_VALUE,
            
            CASE WHEN PRAP.PASSPORT_NUMBER IS NOT NULL OR PRAP.PASSPORT_NUMBER !=''
            THEN PRAP.PASSPORT_NUMBER ELSE APAP.PASSPORT_NUMBER END PASSPORT_NUMBER
            
            FROM   APP_PERMIT_APPLICATION PA WITH(NOLOCK)  
            LEFT JOIN APP_WORK_PERMIT_APPLICATION WPAI WITH(NOLOCK)  ON WPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
            LEFT JOIN APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL PRAP WITH(NOLOCK)  ON PRAP.WORK_PERMIT_APPLICATION_ID = WPAI.WORK_PERMIT_APPLICATION_ID
            LEFT JOIN APP_INVESTOR_PERMIT_APPLICATION AIP WITH(NOLOCK) ON AIP.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
            LEFT JOIN  APP_INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL APAP WITH(NOLOCK) ON APAP.INVESTOR_PERMIT_APPLICATION_ID = AIP.INVESTOR_PERMIT_APPLICATION_ID
            ";

            if (permit_application_id > 0 && !string.IsNullOrWhiteSpace(status))
            {
                text = text + " " + $"where PA.PERMIT_APPLICATION_ID = {permit_application_id} and PA.STATUS_VALUE ={status}";
            }

            if (permit_application_id > 0)
            {
                text = text + " " + $"where PA.PERMIT_APPLICATION_ID = {permit_application_id}";
            }
            else if (!string.IsNullOrWhiteSpace(status))
            {
                text = text + " " + $"where PA.STATUS_VALUE ='{status}'";
            }
            return text;
        }
    }

}
