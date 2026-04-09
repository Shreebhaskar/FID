using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using SearchUtility;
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
    public partial class busInvestorPermitApplicationSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "CONCAT(PRAP.SURNAME, PRAP.GIVEN_NAMES)", Operator = "LIKE")]
        public string applicant_name { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "pa.APPLIED_DATE", Operator = ">=")]
        public DateTime? approved_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "pa.APPLIED_DATE", Operator = "<=")]
        public DateTime? approved_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_APPLICATION_NO", Operator = "LIKE")]
        public string registration_ref_no { get; set; }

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
        [ITGSearchColumn(ColumnName = "PRAP.PASSPORT_NUMBER", Operator = "LIKE")]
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
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "CASE WHEN REC.RECEIPT_ID>0 THEN 'Paid' else 'Not Paid' end", Operator = "=")]
        public string payment_status { get; set; }

        [DataMember]
        public string user_login_id { get; set; }

        [DataMember]
        public  string screen_menu_name { get; set; }

        [ITGSearchColumn(ColumnName = "Recom.RECOMMENDED_FOR_VALUE", Operator = "=")]
        public string recommended_for_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ASSOFF.ASSIGNED_DATE", Operator = ">=")]
        public DateTime? assigned_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "ASSOFF.ASSIGNED_DATE", Operator = "<=")]
        public DateTime? assigned_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PER.IBMS_PERMIT_REF_NO", Operator = "LIKE")]
        public string ibms_permit_ref_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "Rec.RECEIPT_DATE", Operator = ">=")]
        public DateTime? payment_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "Rec.RECEIPT_DATE", Operator = "<=")]
        public DateTime? payment_date_to { get; set; }

        [DataMember]
        public long Embassy_Source_Id { get; set; }

        [DataMember]
        public long Institution_Source_Id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_FOR_EMBASSY_ID", Operator = "=")]
        public long applied_for_embassy_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_FOR_INSTITUTION_ID", Operator = "=")]
        public long applied_for_institution_id { get; set; }

        //[DataMember]
        //[ITGSearchColumn(ColumnName = "AP.PERMIT_STATUS_VALUE", Operator = "=")]
        //public string permit_status_value { get; set; }

        public void SetSourceId()
        {
            if (!string.IsNullOrWhiteSpace(applied_by_value) && applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
            {
                Embassy_Source_Id = applied_by_source_id;
                applied_by_source_id = 0;
            }
            else if (!string.IsNullOrWhiteSpace(applied_by_value) && applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
            {
                Institution_Source_Id = applied_by_source_id;
                applied_by_source_id = 0;
            }
        }

        public override string SearchQueryBase()
        {
            string @ListOfPermitCategory = string.Empty;
            string @ListOfApplicationStatus =
            SearchWrapper.GetListofInternalStatusBasedonScreenMenu(screen_menu_name);
            @ListOfPermitCategory =
            SearchWrapper.GetListofPermitCategoryBasedonAppliedby(applied_by_value, applied_by_source_id);

            string str = string.Empty;

            str = @"select PA.WORK_FLOW_ID,
PA.PERMIT_APPLICATION_ID, PA.PERMIT_APPLICATION_NO, PA.PERMIT_NUMBER,PA.END_DATE,PA.START_DATE,PER.PERMIT_STATUS_VALUE,
CASE 
    WHEN PRAP.PASSPORT_NUMBER IS NULL 
    THEN 
        CASE 
            WHEN VRAP.PASSPORT_NUMBER IS NULL 
            THEN 
                CASE 
                    WHEN SRAP.PASSPORT_NUMBER IS NULL
                    THEN RRAP.PASSPORT_NUMBER
                    ELSE SRAP.PASSPORT_NUMBER
                END
            ELSE VRAP.PASSPORT_NUMBER
        END
    ELSE PRAP.PASSPORT_NUMBER
END AS PASSPORT_NUMBER,CASE 
    WHEN CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME) = '' OR CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME) IS NULL 
    THEN 
        CASE 
            WHEN CONCAT(VRAP.GIVEN_NAMES, ' ', VRAP.SURNAME) = '' OR CONCAT(VRAP.GIVEN_NAMES, ' ', VRAP.SURNAME) IS NULL 
            THEN 
                CASE 
                    WHEN CONCAT(SRAP.GIVEN_NAMES, ' ', SRAP.SURNAME) = '' OR CONCAT(SRAP.GIVEN_NAMES, ' ', SRAP.SURNAME) IS NULL
                    THEN
                        CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME)
                    ELSE 
                        CONCAT(SRAP.GIVEN_NAMES, ' ', SRAP.SURNAME)
                END
            ELSE CONCAT(VRAP.GIVEN_NAMES, ' ', VRAP.SURNAME)
        END
    ELSE CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME)
END AS APPLICANT_NAME,
dbo.GetConfigDescriptionValues(PA.APPLICATION_TYPE_ID,
PA.APPLICATION_TYPE_VALUE) APPLICATION_TYPE_DESCRIPTION,
PA.PERMIT_CATEGORY_VALUE,
dbo.GetConfigDescriptionValues(PA.PERMIT_TYPE_ID,PA.PERMIT_TYPE_VALUE) PERMIT_TYPE_DESCRIPTION,
dbo.GetConfigDescriptionValues(PA.PERMIT_CATEGORY_ID,PA.PERMIT_CATEGORY_VALUE) PERMIT_CATEGORY_DESCRIPTION,
dbo.GetConfigDescriptionValues(PA.APPLICATION_CATEGORY_ID,PA.APPLICATION_CATEGORY_VALUE) APPLICATION_CATEGORY_DESCRIPTION,
PA.APPLIED_DATE,
Rec.RECEIPT_NO,Rec.RECEIPT_ID,
case when Rec.RECEIPT_DATE is null then Rec.RECEIPT_DATE else format(Rec.RECEIPT_DATE,'dd MMM yyyy HH:mm')end RECEIPT_DATE,
CASE 
    WHEN ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0) = 0.00
    THEN 
        CASE 
            WHEN ISNULL(APFEEV.FEES_AMOUNT, 0) + ISNULL(ISFEEV.FEES_AMOUNT, 0) = 0.00
            THEN 
                CASE 
                   WHEN (ISNULL(SPFEE.TOTAL_FEE, 0) = 0.00 or ISNULL(SPFEE.TOTAL_FEE, 0) = null) and (isnull(VSAI.IS_EXEMPTED_FOR_PAYMENT,'')='' or VSAI.IS_EXEMPTED_FOR_PAYMENT ='N')
					then
                    ISNULL(RPFEE.TOTAL_FEE,0)
                     ELSE 
                     ISNULL(SPFEE.TOTAL_FEE, 0)
                END
            ELSE 
                ISNULL(APFEEV.FEES_AMOUNT, 0) + ISNULL(ISFEEV.FEES_AMOUNT, 0)
        END
    ELSE 
        ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0)
END AS TRANSACTION_AMOUNT,
CASE WHEN REC.RECEIPT_ID>0 THEN 'Paid' else 'Not Paid' end PAYMENT_STATUS,
PA.TOTAL_TAT TOTAL_TAT, PA.COMPLETED_TAT COMPLETED_TAT,
PA.STATUS_VALUE,
dbo.GetConfigDescriptionValues(PA.STATUS_ID,PA.STATUS_VALUE) STATUS_DESCRIPTION,
AOPT.OFFLINE_PAYMENT_TRANSACTION_ID, ASSOFF.ASSIGNED_TO_FULL_NAME, ASSOFF.ASSIGNED_TO,PER.IBMS_PERMIT_REF_NO,ASSOFF.ASSIGNED_DATE,PER.PERMIT_ID,
dbo.ITG_FN_CalculateTotalCompletedTATForWorkflow(PA.WORK_FLOW_ID) as COMPLETED_TAT_MINUTES,
dbo.ITG_FN_CalculateTotalConfiguredTATForWorkflow(PA.WORK_FLOW_ID) as TOTAL_TAT_MINUTES,
dbo.APP_FN_GetWhetherToShowPaymentProcessButton(PA.PERMIT_APPLICATION_ID,'" + user_login_id + @"') as IS_PAYMENT_BTN_SHOW
from APP_PERMIT_APPLICATION PA WITH(NOLOCK)
left join APP_INVESTOR_PERMIT_APPLICATION WPAI WITH(NOLOCK) on WPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
and PA.STATUS_VALUE IN  (" + @ListOfApplicationStatus + @")
and PA.PERMIT_CATEGORY_VALUE IN  (" + @ListOfPermitCategory + @")
left join APP_INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL PRAP  WITH(NOLOCK)on PRAP.INVESTOR_PERMIT_APPLICATION_ID = WPAI.INVESTOR_PERMIT_APPLICATION_ID



left join APP_VISITORS_VISA_APPLICATION VPAI WITH(NOLOCK) on VPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL VRAP WITH(NOLOCK) on VRAP.VISITORS_VISA_APPLICATION_ID = VPAI.VISITORS_VISA_APPLICATION_ID

left join APP_STUDY_PERMIT_APPLICATION VSAI WITH(NOLOCK) on VSAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL SRAP WITH(NOLOCK) on SRAP.STUDY_PERMIT_APPLICATION_ID = VSAI.STUDY_PERMIT_APPLICATION_ID
left join APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_INSTITUTION_DETAILS SPINS WITH(NOLOCK) on SPINS.STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = SRAP.STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID


left join APP_RESIDENT_PERMIT_APPLICATION RSAI WITH(NOLOCK) on RSAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL RRAP WITH(NOLOCK) on RRAP.RESIDENT_PERMIT_APPLICATION_ID = RSAI.RESIDENT_PERMIT_APPLICATION_ID


outer apply (select top 1 * from APP_RECEIPT Rec WITH(NOLOCK) where Rec.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID order by RECEIPT_ID desc) Rec 

outer apply (select top 1 * from APP_PERMIT_APPLICATION_RECOMMENDATION Recom WITH(NOLOCK) 
where Recom.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID order by PERMIT_APPLICATION_RECOMMENDATION_ID desc) Recom

outer apply (select top 1 * from APP_OFFLINE_PAYMENT_TRANSACTION Rec WITH(NOLOCK) where Rec.SOURCE_PRIMARY_KEY = PA.PERMIT_APPLICATION_ID order by OFFLINE_PAYMENT_TRANSACTION_ID desc) AOPT 

left join APP_EMPLOYER_CONTACTS EC WITH(NOLOCK) on EC.EMPLOYER_CONTACT_ID=PA.APPLIED_BY_SOURCE_ID
left join APP_EMPLOYER EMP WITH(NOLOCK) on EMP.EMPLOYER_ID=EC.EMPLOYER_ID


left outer join (select TOTAL_FEE,WPAF.INVESTOR_PERMIT_APPLICATION_ID from APP_INVESTOR_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' 
) APFEE ON APFEE.INVESTOR_PERMIT_APPLICATION_ID=WPAI.INVESTOR_PERMIT_APPLICATION_ID
left outer join (select TOTAL_FEE,WPAF.INVESTOR_PERMIT_APPLICATION_ID from APP_INVESTOR_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'ISSFE'
) ISFEE ON ISFEE.INVESTOR_PERMIT_APPLICATION_ID=WPAI.INVESTOR_PERMIT_APPLICATION_ID
left outer join (select FEES_AMOUNT,WPAF.VISITORS_VISA_APPLICATION_ID from APP_VISITORS_VISA_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'SINET'
) APFEEV ON APFEEV.VISITORS_VISA_APPLICATION_ID=VPAI.VISITORS_VISA_APPLICATION_ID
left outer join (select FEES_AMOUNT,WPAF.VISITORS_VISA_APPLICATION_ID from APP_VISITORS_VISA_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'MULET'
) ISFEEV ON ISFEEV.VISITORS_VISA_APPLICATION_ID=VPAI.VISITORS_VISA_APPLICATION_ID
left outer join (select TOTAL_FEE,WPAF.STUDY_PERMIT_APPLICATION_ID from APP_STUDY_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' 
) SPFEE ON SPFEE.STUDY_PERMIT_APPLICATION_ID =VSAI.STUDY_PERMIT_APPLICATION_ID

left outer join (select sum(WPAF.TOTAL_FEE)TOTAL_FEE,WPAF.RESIDENT_PERMIT_APPLICATION_ID from APP_RESIDENT_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' group by wpaf.RESIDENT_PERMIT_APPLICATION_ID
) RPFEE ON RPFEE.RESIDENT_PERMIT_APPLICATION_ID =RSAI.RESIDENT_PERMIT_APPLICATION_ID


LEFT JOIN  APP_PERMIT PER
	 with(nolock) on PER.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
	 and APPLICANT_TYPE_VALUE='PRIAP'

outer apply 
(select top 1 *, dbo.GetUserFullNameByUserLoginId(ASSIGNED_TO) as ASSIGNED_TO_FULL_NAME from APP_PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY with(nolock) where PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
order by PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY_ID desc) ASSOFF";
            
            return str;
        }
    }
     //outer apply(select top 1 * from APP_PERMIT

     //    with(nolock) where PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID and APPLICANT_TYPE_VALUE = 'PRIAP') PER
    [Serializable]
    [ITGResultSetBase]
    public partial class busInvestorPermitApplicationSearchSet : busResultSet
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

        //[ITGResultSetColumn(ColumnName = "TRANSACTION_END_TIME")]
        //public DateTime? payment_date { get; set; }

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
        [ITGResultSetColumn(ColumnName = "PERMIT_CATEGORY_VALUE")]
        public string permit_category_value { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "ASSIGNED_DATE")]
        public DateTime? assigned_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "IBMS_PERMIT_REF_NO")]
        public string ibms_permit_ref_no { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "COMPLETED_TAT_MINUTES")]
        public int completed_tat_minutes { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "TOTAL_TAT_MINUTES")]
        public int total_tat_minutes { get; set; }

        [DataMember]
        public string color_code { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_ID")]
        public long permit_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_STATUS_VALUE")]
        public string permit_status_value { get; set; }

    }
}
