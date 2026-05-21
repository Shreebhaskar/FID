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
    [ITGSearchBase(AliasName = "PA")]
    public partial class busVisitorsVisaApplicationSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "CONCAT(VRAP.SURNAME, VRAP.GIVEN_NAMES)", Operator = "LIKE")]
        public string applicant_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_DATE", Operator = ">=")]
        public DateTime? approved_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_DATE", Operator = "<=")]
        public DateTime? approved_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_APPLICATION_NO", Operator = "LIKE")]
        public string permit_application_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_BY_VALUE", Operator = "=")]
        public string applied_by_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLICATION_STATUS_VALUE", Operator = "=")]
        public string application_status_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLICATION_TYPE_VALUE", Operator = "=")]
        public string application_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_TYPE_VALUE", Operator = "=")]
        public string permit_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLICATION_CATEGORY_VALUE", Operator = "=")]
        public string application_category_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_CATEGORY_VALUE", Operator = "=")]
        public string permit_category_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_DATE", Operator = ">=")]
        public DateTime? applied_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_DATE", Operator = "<=")]
        public DateTime? applied_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.START_DATE", Operator = ">=")]
        public DateTime? start_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.START_DATE", Operator = "<=")]
        public DateTime? start_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.END_DATE", Operator = ">=")]
        public DateTime? end_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.END_DATE", Operator = "<=")]
        public DateTime? end_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_NUMBER", Operator = "LIKE")]
        public string permit_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "VRAP.PASSPORT_NUMBER", Operator = "LIKE")]
        public string passport_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_FOR_EMPLOYER_ID", Operator = "=")]
        public long applied_for_employer_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [ITGSearchColumn(ColumnName = "PA.APPLIED_BY_SOURCE_ID", Operator = "=")]
        public long applied_by_source_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ASSOFF.ASSIGNED_TO", Operator = "=")]
        public string assigned_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "Rec.RECEIPT_DATE", Operator = "=")]
        public string receipt_date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "VPAI.ENTRY_TYPE_VALUE", Operator = "=")]
        public string entry_type_value { get; set; }


        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }
        [DataMember]


        [ITGSearchColumn(ColumnName = "REC.PAYMENT_STATUS", Operator = "=")]
        public string payment_status { get; set; }

        [DataMember]
        public string user_login_id { get; set; }
        [DataMember]


        [ITGSearchColumn(ColumnName = "ASSOFF.ASSIGNED_DATE", Operator = ">=")]
        public DateTime? assigned_date_from { get; set; }

        [DataMember]


        [ITGSearchColumn(ColumnName = "ASSOFF.ASSIGNED_DATE", Operator = "<=")]
        public DateTime? assigned_date_to { get; set; }


        [ITGSearchColumn(ColumnName = "APVG.VISITORS_VISA_GROUP_REF_NO", Operator = "=")]
        public string visitors_visa_group_ref_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "Rec.RECEIPT_DATE", Operator = ">=")]
        public DateTime? payment_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "Rec.RECEIPT_DATE", Operator = "<=")]
        public DateTime? payment_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "Rec.RECEIPT_NO", Operator = "=")]
        public string payment_receipt_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APV.PERMIT_STATUS_VALUE", Operator = "=")]
        public string permit_status_value { get; set; }

        //[DataMember]
        //[ITGSearchColumn(ColumnName = "CASE WHEN PA.PERMIT_CATEGORY_VALUE = 'VISPR' AND PA.APPLICATION_TYPE_VALUE = 'NEW' THEN APV.PERMIT_STATUS_VALUE WHEN PA.PERMIT_CATEGORY_VALUE = 'VISPR' AND PA.APPLICATION_TYPE_VALUE = 'EXTEN' THEN AP.PERMIT_STATUS_VALUE END", Operator = "=")]
        //public string permit_status_value { get; set; }

        [ITGSearchColumn(ColumnName = "Recom.RECOMMENDED_FOR_VALUE", Operator = "=")]
        public string recommended_for_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.IBMS_PERMIT_REF_NO", Operator = "LIKE")]
        public string ibms_permit_ref_no { get; set; }

        public override string SearchQueryBase()
        {
            string str = string.Empty;

            str = @"select PA.WORK_FLOW_ID,
PA.PERMIT_APPLICATION_ID, PA.PERMIT_APPLICATION_NO, PA.PERMIT_NUMBER,PA.END_DATE,PA.START_DATE,
VRAP.PASSPORT_NUMBER,CONCAT(VRAP.GIVEN_NAMES,' ', VRAP.SURNAME) as APPLICANT_NAME,dbo.GetConfigDescriptionValues(PA.APPLICATION_TYPE_ID,
PA.APPLICATION_TYPE_VALUE) APPLICATION_TYPE_DESCRIPTION,
PA.PERMIT_CATEGORY_VALUE,
 CASE
    WHEN PA.APPLICATION_TYPE_VALUE = 'NEW' THEN 
        dbo.GetConfigDescriptionValues(PA.PERMIT_TYPE_ID, PA.PERMIT_TYPE_VALUE)
    ELSE 
        dbo.GetConfigDescriptionValues(4003, 'VEXTN')
END AS PERMIT_TYPE_DESCRIPTION,
dbo.GetConfigDescriptionValues(PA.PERMIT_CATEGORY_ID,PA.PERMIT_CATEGORY_VALUE) PERMIT_CATEGORY_DESCRIPTION,
dbo.GetConfigDescriptionValues(PA.APPLICATION_CATEGORY_ID,PA.APPLICATION_CATEGORY_VALUE) APPLICATION_CATEGORY_DESCRIPTION,
dbo.GetConfigDescriptionValues(VPAI.ENTRY_TYPE_ID,VPAI.ENTRY_TYPE_VALUE) ENTRY_TYPE_DESCRIPTION,
PA.APPLIED_DATE,
Rec.RECEIPT_NO,Rec.RECEIPT_ID,
case when Rec.RECEIPT_DATE is null then Rec.RECEIPT_DATE else format(Rec.RECEIPT_DATE,'dd MMM yyyy HH:mm')end RECEIPT_DATE,
CASE WHEN REC.RECEIPT_ID>0 THEN 'Paid' else 'Not Paid' end PAYMENT_STATUS,
PA.TOTAL_TAT TOTAL_TAT, PA.COMPLETED_TAT COMPLETED_TAT,PA.STATUS_VALUE as STATUS_VALUE,
--ISNULL(APFEEV.FEES_AMOUNT,0)+ISNULL(APFEEV.TAX_AMOUNT,0)+ ISNULL(ISFEEV.FEES_AMOUNT,0) +ISNULL(ISFEEV.TAX_AMOUNT,0)AS TRANSACTION_AMOUNT,
ISNULL(APFEEV.TOTAL_FEE,0)+ISNULL(ISFEEV.TOTAL_FEE,0) as TRANSACTION_AMOUNT,
dbo.GetConfigDescriptionValues(PA.STATUS_ID,PA.STATUS_VALUE) STATUS_DESCRIPTION,
AOPT.OFFLINE_PAYMENT_TRANSACTION_ID,ASSOFF.ASSIGNED_DATE, ASSOFF.ASSIGNED_TO_FULL_NAME, ASSOFF.ASSIGNED_TO,
dbo.APP_FN_GetWhetherToShowPaymentProcessButton(PA.PERMIT_APPLICATION_ID,'" + user_login_id + @"')
as IS_PAYMENT_BTN_SHOW,VPAI.ENTRY_TYPE_VALUE,
CASE 
    WHEN PA.PERMIT_CATEGORY_VALUE = 'VISPR' AND PA.APPLICATION_TYPE_VALUE = 'NEW'  
        THEN APV.PERMIT_STATUS_VALUE
    WHEN PA.PERMIT_CATEGORY_VALUE = 'VISPR' AND PA.APPLICATION_TYPE_VALUE = 'EXTEN' 
        THEN AP.PERMIT_STATUS_VALUE
END AS PERMIT_STATUS_VALUE,
CASE 
    WHEN PA.PERMIT_CATEGORY_VALUE = 'VISPR' AND PA.APPLICATION_TYPE_VALUE = 'NEW'  
        THEN dbo.GetConfigDescriptionValues(APV.PERMIT_STATUS_ID, APV.PERMIT_STATUS_VALUE)
    WHEN PA.PERMIT_CATEGORY_VALUE = 'VISPR' AND PA.APPLICATION_TYPE_VALUE = 'EXTEN' 
        THEN dbo.GetConfigDescriptionValues(AP.PERMIT_STATUS_ID, AP.PERMIT_STATUS_VALUE)
END AS PERMIT_STATUS_DESCRIPTION,APVG.VISITORS_VISA_GROUP_REF_NO,
PA.APPLICATION_TYPE_VALUE,dbo.GetConfigDescriptionValues(4003,'VEXTN') VISITOR_EXTENSION_DESCRIPTION,AP.IBMS_PERMIT_REF_NO 
from APP_PERMIT_APPLICATION PA WITH(NOLOCK)
left join APP_VISITORS_VISA_APPLICATION VPAI WITH(NOLOCK) on VPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL VRAP WITH(NOLOCK) on VRAP.VISITORS_VISA_APPLICATION_ID = VPAI.VISITORS_VISA_APPLICATION_ID
OUTER APPLY [dbo].[App_Fn_GetReceiptDetailsByPermitId] (pa.PERMIT_APPLICATION_ID) Rec  
outer apply (select top 1 * from APP_OFFLINE_PAYMENT_TRANSACTION Rec WITH(NOLOCK) where Rec.SOURCE_PRIMARY_KEY = PA.PERMIT_APPLICATION_ID order by OFFLINE_PAYMENT_TRANSACTION_ID desc) AOPT 
left join APP_EMPLOYER_CONTACTS EC WITH(NOLOCK) on EC.EMPLOYER_CONTACT_ID=PA.APPLIED_BY_SOURCE_ID
left join APP_EMPLOYER EMP WITH(NOLOCK) on EMP.EMPLOYER_ID=EC.EMPLOYER_ID
left join APP_VISA APV  WITH(NOLOCK) ON APV.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
LEFT JOIN APP_VISITORS_VISA_APPLICATION_GROUP APVG WITH(NOLOCK) ON APVG.VISITORS_VISA_APPLICATION_GROUP_ID = VPAI.VISITORS_VISA_APPLICATION_GROUP_ID
left join APP_PERMIT AP  WITH(NOLOCK) ON AP.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left outer join (select FEES_AMOUNT,WPAF.VISITORS_VISA_APPLICATION_ID,WPAF.TAX_AMOUNT,TOTAL_FEE from APP_VISITORS_VISA_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'SINET'
) APFEEV ON APFEEV.VISITORS_VISA_APPLICATION_ID=VPAI.VISITORS_VISA_APPLICATION_ID
left outer join (select FEES_AMOUNT,WPAF.VISITORS_VISA_APPLICATION_ID,WPAF.TAX_AMOUNT,TOTAL_FEE from APP_VISITORS_VISA_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'MULET'
) ISFEEV ON ISFEEV.VISITORS_VISA_APPLICATION_ID=VPAI.VISITORS_VISA_APPLICATION_ID
outer apply (select top 1 * from APP_PERMIT_APPLICATION_RECOMMENDATION Recom WITH(NOLOCK) 
where Recom.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID order by PERMIT_APPLICATION_RECOMMENDATION_ID desc) Recom
outer apply 
(select top 1 *, dbo.GetUserFullNameByUserLoginId(ASSIGNED_TO) as ASSIGNED_TO_FULL_NAME from APP_PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY with(nolock) where PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
order by PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY_ID desc) ASSOFF";
            return str;
        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busVisitorsVisaApplicationSearchSet : busResultSet
    {

        [DataMember]
        [ITGResultSetColumn(ColumnName = "WORK_FLOW_ID")]
        public long work_flow_id { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_NUMBER")]
        public string permit_number { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICANT_NAME")]
        public string applicant_name { get; set; }

        [ITGResultSetColumn(ColumnName = "PASSPORT_NUMBER")]
        public string passport_number { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICATION_TYPE_DESCRIPTION")]
        public string application_type_description { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_TYPE_DESCRIPTION")]
        public string permit_type_description { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLIED_DATE")]
        public DateTime? applied_date { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_CATEGORY_VALUE")]
        public string permit_category_value { get; set; }

        [ITGResultSetColumn(ColumnName = "RECEIPT_NO")]
        public string payment_receipt_no { get; set; }

        [ITGResultSetColumn(ColumnName = "RECEIPT_ID")]
        public long payment_receipt_id { get; set; }

        [ITGResultSetColumn(ColumnName = "RECEIPT_DATE")]
        public DateTime? payment_receipt_date { get; set; }

        [ITGResultSetColumn(ColumnName = "TRANSACTION_AMOUNT")]
        public decimal payment_amount { get; set; }

        [ITGResultSetColumn(ColumnName = "PAYMENT_STATUS")]
        public string payment_status_description { get; set; }

        [ITGResultSetColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [ITGResultSetColumn(ColumnName = "STATUS_DESCRIPTION")]
        public string status_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "COMPLETED_TAT")]
        public string completed_tat { get; set; }

        [ITGResultSetColumn(ColumnName = "TOTAL_TAT")]
        public string total_tat { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "END_DATE")]
        public DateTime? end_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "START_DATE")]
        public DateTime? start_date { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_CATEGORY_DESCRIPTION")]
        public string permit_category_description { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICATION_CATEGORY_DESCRIPTION")]
        public string application_category_description { get; set; }


        [ITGResultSetColumn(ColumnName = "OFFLINE_PAYMENT_TRANSACTION_ID")]
        public long offline_payment_transaction_id { get; set; }


        [DataMember]
        [ITGResultSetColumn(ColumnName = "ASSIGNED_TO_FULL_NAME")]
        public string assigned_to_full_name { get; set; }


        [DataMember]
        [ITGResultSetColumn(ColumnName = "IS_PAYMENT_BTN_SHOW")]
        public string is_payment_btn_show { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "ASSIGNED_DATE")]
        public DateTime? assigned_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "ENTRY_TYPE_DESCRIPTION")]
        public string entry_type_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "ENTRY_TYPE_VALUE")]
        public string entry_type_value { get; set; }


        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_STATUS_VALUE")]
        public string permit_status_value { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_STATUS_DESCRIPTION")]
        public string permit_status_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "VISITORS_VISA_GROUP_REF_NO")]
        public string visitors_visa_group_ref_no { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "APPLICATION_TYPE_VALUE")]
        public string application_type_value { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "VISITOR_EXTENSION_DESCRIPTION")]
        public string visitor_extension_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "IBMS_PERMIT_REF_NO")]
        public string ibms_permit_ref_no { get; set; }


    }
}


