using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "ART")]
    public partial class busPermitApplicationPaymentReceiptSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "ART.RECEIPT_NO", Operator = "like")]
        public string receipt_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_APPLICATION_NO", Operator = "like")]
        public string permit_application_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ART.PAYMENT_MODE_VALUE", Operator = "=")]
        public string payment_mode_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ART.RECEIPT_DATE", Operator = ">=")]
        public DateTime? receipt_from_Date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ART.RECEIPT_DATE", Operator = "<=")]
        public DateTime? receipt_to_Date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PRAP.GIVEN_NAMES", Operator = "like")]
        public string applicant_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ART.CASHIER_NAME", Operator = "like")]
        public string cashier_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ART.PERMIT_TYPE_VALUE", Operator = "=")]
        public string permit_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_CATEGORY_VALUE", Operator = "=")]
        public string permit_category_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLICATION_TYPE_VALUE", Operator = "=")]
        public string application_type_value { get; set; }


        [DataMember]
        public bool isortorder { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }



        public override string SearchQueryBase()
        {
            string str = string.Empty;
            str = @"SELECT ART.*,
    dbo.GetConfigDescription(ART.PAYMENT_MODE_VALUE, ART.PAYMENT_MODE_ID) AS PAYMENT_DESCRIPTION,
    dbo.GetConfigDescription(ART.PERMIT_TYPE_VALUE, ART.PERMIT_TYPE_ID) AS PERMIT_TYPE_DESCRIPTION,
    PA.PERMIT_APPLICATION_NO,
    CASE 
        WHEN CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME) = '' 
        THEN CASE 
            WHEN CONCAT(APAP.GIVEN_NAMES, ' ', APAP.SURNAME) = '' 
                THEN CONCAT(VAPAP.GIVEN_NAMES, ' ', VAPAP.SURNAME)
            ELSE CONCAT(APAP.GIVEN_NAMES, ' ', APAP.SURNAME)
        END
        ELSE CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME)
    END AS APPLICANT_NAME,
	case when PA.STATUS_VALUE ='APINP' then 'Y' else 'N' end IS_CHANGEABLE
FROM 
    APP_RECEIPT ART WITH(NOLOCK)
LEFT JOIN  APP_PERMIT_APPLICATION PA WITH(NOLOCK)  ON PA.PERMIT_APPLICATION_ID = ART.PERMIT_APPLICATION_ID
LEFT JOIN APP_WORK_PERMIT_APPLICATION WPAI WITH(NOLOCK)  ON WPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
LEFT JOIN APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL PRAP WITH(NOLOCK)  ON PRAP.WORK_PERMIT_APPLICATION_ID = WPAI.WORK_PERMIT_APPLICATION_ID
LEFT JOIN APP_INVESTOR_PERMIT_APPLICATION AIP WITH(NOLOCK) ON AIP.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
LEFT JOIN  APP_INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL APAP WITH(NOLOCK) ON APAP.INVESTOR_PERMIT_APPLICATION_ID = AIP.INVESTOR_PERMIT_APPLICATION_ID
LEFT JOIN APP_VISITORS_VISA_APPLICATION VAIP WITH(NOLOCK) ON VAIP.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
LEFT JOIN  APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL VAPAP WITH(NOLOCK) ON VAPAP.VISITORS_VISA_APPLICATION_ID = VAIP.VISITORS_VISA_APPLICATION_ID";
            return str;
        }
    }

    [Serializable]
    [ITGResultSetBase]

    public partial class busPermitApplicationPaymentReceiptSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [ITGResultSetColumn(ColumnName = "RECEIPT_ID")]
        public long receipt_id { get; set; }

        [ITGResultSetColumn(ColumnName = "RECEIPT_NO")]
        public string receipt_no { get; set; }

        [ITGResultSetColumn(ColumnName = "RECEIPT_DATE")]
        public DateTime? receipt_date { get; set; }

        [ITGResultSetColumn(ColumnName = "PAYMENT_DESCRIPTION")]
        public string payment_description { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_TYPE_DESCRIPTION")]
        public string permit_type_description { get; set; }

        [ITGResultSetColumn(ColumnName = "TOTAL_PAID_AMOUNT")]
        public decimal total_paid_amount { get; set; }

        [ITGResultSetColumn(ColumnName = "CASHIER_NAME")]
        public string cashier_name { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICANT_NAME")]
        public string applicant_name { get; set; }
        [ITGResultSetColumn(ColumnName = "IS_CHANGEABLE")]
        public string is_changeable { get; set; }

    }
}


