using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using SearchUtility;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ApplicationObjects
{

    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "PA")]
    public partial class busExternalPermitApplicationSearch : busBaseSearch
    {
       
        public void SetAgentSourceId()
        {
            if (!string.IsNullOrWhiteSpace(applied_by_value) && applied_by_value == "AGENT")
            {
                Agent_Source_Id = applied_by_source_id;
                applied_by_source_id = 0;
            }
        }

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

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.EXTERNAL_STATUS_VALUE", Operator = "=")]
        public string external_status_value { get; set; }

        [ITGSearchColumn(ColumnName = "PA.APPLIED_BY_SOURCE_ID", Operator = "=")]
        public long applied_by_source_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ASSOFF.ASSIGNED_TO", Operator = "=")]
        public string assigned_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "Rec.RECEIPT_DATE", Operator = "=")]
        public DateTime? receipt_date { get; set; }  
        
        [DataMember]
        [ITGSearchColumn(ColumnName = "PER.PERMIT_STATUS_VALUE", Operator = "=")]
        public string permit_status_value { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        [DataMember]
        public long Agent_Source_Id { get; set; }

        [DataMember]
        public string user_login_id { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "REC.PAYMENT_STATUS", Operator = "=")]
        public string payment_status { get; set; }

        [DataMember]
        public  string screen_menu_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_FOR_EMBASSY_ID", Operator = "=")]
        public long applied_for_embassy_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_FOR_INSTITUTION_ID", Operator = "=")]
        public long applied_for_institution_id { get; set; }


        public override string SearchQueryBase()
        {
            string @ListOfPermitCategory = string.Empty;
            string @ListOfApplicationStatus =
            //string.Empty;
            SearchWrapper.GetListofExternalStatusBasedonScreenMenu(screen_menu_name);

            if(applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
            {
                applied_by_source_id = Agent_Source_Id;
                 @ListOfPermitCategory =
         //string.Empty;
         SearchWrapper.GetListofPermitCategoryBasedonAppliedby(applied_by_value, applied_by_source_id);
                applied_by_source_id = 0;
            }
            else
            {
                 @ListOfPermitCategory =
            //string.Empty;
            SearchWrapper.GetListofPermitCategoryBasedonAppliedby(applied_by_value, applied_by_source_id);
            }                    

            string query = string.Empty;
            if (!string.IsNullOrWhiteSpace(applied_by_value) && applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
            {
                query = @"select distinct PA.WORK_FLOW_ID,
PA.PERMIT_APPLICATION_ID, PA.PERMIT_APPLICATION_NO, PA.PERMIT_NUMBER,PA.END_DATE,PA.START_DATE,
CASE 
    WHEN PRAP.PASSPORT_NUMBER IS NULL 
    THEN 
        CASE 
            WHEN RRAP.PASSPORT_NUMBER IS NULL 
            THEN NULL 
            ELSE RRAP.PASSPORT_NUMBER
        END
    ELSE PRAP.PASSPORT_NUMBER
END AS PASSPORT_NUMBER,
CASE 
    WHEN (CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME) = '' OR CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME) IS NULL)
    THEN 
        CASE 
            WHEN (CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME) = '' OR CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME) IS NULL)
            THEN 
                NULL  
            ELSE CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME)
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
 CASE 
    WHEN Rec.RECEIPT_DATE IS NULL 
    THEN Rec.RECEIPT_DATE 
    ELSE FORMAT(Rec.RECEIPT_DATE, 'dd MMM yyyy HH:mm') 
END AS RECEIPT_DATE,

CASE 
    WHEN ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0) = 0.00
    THEN 
        CASE 
            WHEN ISNULL(RPFEE.TOTAL_FEE, 0) = 0.00
            THEN 0.00
            ELSE ISNULL(RPFEE.TOTAL_FEE, 0)
        END
    ELSE ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0)
END AS TRANSACTION_AMOUNT,

CASE WHEN REC.RECEIPT_ID>0 THEN 'Paid' else 'Not Paid' end PAYMENT_STATUS,
PA.TOTAL_TAT TOTAL_TAT, PA.COMPLETED_TAT COMPLETED_TAT,
PA.EXTERNAL_STATUS_VALUE,
dbo.GetConfigDescriptionValues(PA.EXTERNAL_STATUS_ID,PA.EXTERNAL_STATUS_VALUE) STATUS_DESCRIPTION,
AOPT.OFFLINE_PAYMENT_TRANSACTION_ID, ASSOFF.ASSIGNED_TO_FULL_NAME, ASSOFF.ASSIGNED_TO,ASSOFF.ASSIGNED_DATE,PER.IBMS_PERMIT_REF_NO,
dbo.GetConfigDescriptionValues(PER.PERMIT_STATUS_ID,PER.PERMIT_STATUS_VALUE) PERMIT_STATUS_DESCRIPTION,
dbo.APP_FN_GetWhetherToShowPaymentProcessButton(PA.PERMIT_APPLICATION_ID,'"" + user_login_id + @""') as IS_PAYMENT_BTN_SHOW
from APP_PERMIT_APPLICATION PA WITH(NOLOCK)


left  join APP_WORK_PERMIT_APPLICATION WPAI WITH(NOLOCK) on WPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID 
left join APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL PRAP  WITH(NOLOCK)on PRAP.WORK_PERMIT_APPLICATION_ID = WPAI.WORK_PERMIT_APPLICATION_ID
 left join APP_RESIDENT_PERMIT_APPLICATION RSAI WITH(NOLOCK) on RSAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
 left join APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL RRAP WITH(NOLOCK) on RRAP.RESIDENT_PERMIT_APPLICATION_ID =
RSAI.RESIDENT_PERMIT_APPLICATION_ID
 
 -- Filter by EXTERNAL_STATUS_VALUE and PERMIT_CATEGORY_VALUE inside JOIN
INNER JOIN (
    SELECT DISTINCT PERMIT_APPLICATION_ID 
    FROM APP_PERMIT_APPLICATION WITH (NOLOCK)
    WHERE EXTERNAL_STATUS_VALUE IN  (" + @ListOfApplicationStatus + @")
      AND PERMIT_CATEGORY_VALUE IN  (" + @ListOfPermitCategory + @")
) FilteredStatus
    ON FilteredStatus.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID

-- Filter by Agent ID logic moved to JOIN
INNER JOIN (
    SELECT AGENT_CONTACT_ID 
    FROM APP_AGENT_CONTACT AGC WITH (NOLOCK)
    WHERE AGENT_ID = (
        SELECT TOP 1 AGENT_ID 
        FROM APP_AGENT_CONTACT WITH (NOLOCK)
        WHERE AGENT_CONTACT_ID = (" + Agent_Source_Id + @")
    )
) AgentFilter
    ON PA.APPLIED_BY_SOURCE_ID in
(select AGENT_CONTACT_ID from APP_AGENT_CONTACT AGC with(nolock)
 where AGENT_ID=(select distinct top 1 AGENT_ID from APP_AGENT_CONTACT with(nolock) where 
AGENT_CONTACT_ID=(" + Agent_Source_Id + @"))) 



outer apply (select top 1 * from APP_RECEIPT Rec WITH(NOLOCK) where Rec.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID order by RECEIPT_ID desc) REc 
outer apply (select top 1 * from APP_OFFLINE_PAYMENT_TRANSACTION Rec WITH(NOLOCK) where Rec.SOURCE_PRIMARY_KEY = PA.PERMIT_APPLICATION_ID order by OFFLINE_PAYMENT_TRANSACTION_ID desc) AOPT  

left join APP_EMPLOYER_CONTACTS EC WITH(NOLOCK) on EC.EMPLOYER_CONTACT_ID=PA.APPLIED_BY_SOURCE_ID
left join APP_EMPLOYER EMP WITH(NOLOCK) on EMP.EMPLOYER_ID=EC.EMPLOYER_ID

LEFT OUTER JOIN (SELECT TOTAL_FEE, WPAF.WORK_PERMIT_APPLICATION_ID 
                 FROM APP_WORK_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK)
                 LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) 
                    ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID = WPAF.PERMIT_MASTER_FEES_DETAIL_ID
                 WHERE PMFD.FEES_TYPE_VALUE = 'APLFE') APFEE 
       ON APFEE.WORK_PERMIT_APPLICATION_ID = WPAI.WORK_PERMIT_APPLICATION_ID
LEFT OUTER JOIN (SELECT TOTAL_FEE, WPAF.WORK_PERMIT_APPLICATION_ID 
                 FROM APP_WORK_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK)
                 LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) 
                    ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID = WPAF.PERMIT_MASTER_FEES_DETAIL_ID
                 WHERE PMFD.FEES_TYPE_VALUE = 'ISSFE') ISFEE 
       ON ISFEE.WORK_PERMIT_APPLICATION_ID = WPAI.WORK_PERMIT_APPLICATION_ID
	   		 
	   left outer join (select sum(WPAF.TOTAL_FEE)TOTAL_FEE,WPAF.RESIDENT_PERMIT_APPLICATION_ID from APP_RESIDENT_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' group by wpaf.RESIDENT_PERMIT_APPLICATION_ID
) RPFEE ON RPFEE.RESIDENT_PERMIT_APPLICATION_ID =RSAI.RESIDENT_PERMIT_APPLICATION_ID

 outer apply (select top 1 * from APP_PERMIT
		 with(nolock) where PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID and APPLICANT_TYPE_VALUE='PRIAP') PER

outer apply (select top 1 *, dbo.GetUserFullNameByUserLoginId(ASSIGNED_TO) as ASSIGNED_TO_FULL_NAME from APP_PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY with(nolock) where PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
order by PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY_ID desc) ASSOFF";
            }
            else
            {
                query = @"SELECT PA.WORK_FLOW_ID,
       PA.PERMIT_APPLICATION_ID, 
       PA.PERMIT_APPLICATION_NO, 
       PA.PERMIT_NUMBER,
       PA.END_DATE,
       PA.START_DATE,
	   CASE
WHEN PA.PERMIT_CATEGORY_VALUE ='WRKPR' THEN PRAP.PASSPORT_NUMBER
WHEN PA.PERMIT_CATEGORY_VALUE ='RESPR' THEN RRAP.PASSPORT_NUMBER 
WHEN PA.PERMIT_CATEGORY_VALUE ='EXPTY' THEN ERAP.PASSPORT_NUMBER 
ELSE '' END PASSPORT_NUMBER,
--CASE 
--    WHEN PRAP.PASSPORT_NUMBER IS NULL 
--    THEN 
--        CASE 
--            WHEN RRAP.PASSPORT_NUMBER IS NULL 
--            THEN NULL 
--            ELSE RRAP.PASSPORT_NUMBER
--        END
--    ELSE PRAP.PASSPORT_NUMBER
--END AS PASSPORT_NUMBER,
CASE
WHEN PA.PERMIT_CATEGORY_VALUE ='WRKPR' THEN CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='RESPR' THEN CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='EXPTY' THEN CONCAT(ERAP.GIVEN_NAMES, ' ', ERAP.SURNAME)
ELSE '' END APPLICANT_NAME,
--CASE 
--    WHEN (CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME) = '' OR CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME) IS NULL)
--    THEN 
--        CASE 
--            WHEN (CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME) = '' OR CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME) IS NULL)
--            THEN 
--                NULL  
--            ELSE CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME)
--        END
--    ELSE CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME)
--END AS APPLICANT_NAME,
       dbo.GetConfigDescriptionValues(PA.APPLICATION_TYPE_ID, PA.APPLICATION_TYPE_VALUE) AS APPLICATION_TYPE_DESCRIPTION,
       PA.PERMIT_CATEGORY_VALUE,
	   PER.PERMIT_ID,
       dbo.GetConfigDescriptionValues(PA.PERMIT_TYPE_ID, PA.PERMIT_TYPE_VALUE) AS PERMIT_TYPE_DESCRIPTION,
       dbo.GetConfigDescriptionValues(PA.PERMIT_CATEGORY_ID, PA.PERMIT_CATEGORY_VALUE) AS PERMIT_CATEGORY_DESCRIPTION,
       dbo.GetConfigDescriptionValues(PA.APPLICATION_CATEGORY_ID, PA.APPLICATION_CATEGORY_VALUE) AS APPLICATION_CATEGORY_DESCRIPTION,
       PA.APPLIED_DATE,
       Rec.RECEIPT_NO,
       Rec.RECEIPT_ID,
	   CASE 
    WHEN Rec.RECEIPT_DATE IS NULL 
    THEN Rec.RECEIPT_DATE 
    ELSE FORMAT(Rec.RECEIPT_DATE, 'dd MMM yyyy HH:mm') 
END AS RECEIPT_DATE,

CASE 
    WHEN ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0) = 0.00
    THEN 
        CASE 
            WHEN ISNULL(RPFEE.TOTAL_FEE, 0) = 0.00
            THEN 0.00
            ELSE ISNULL(RPFEE.TOTAL_FEE, 0)
        END
    ELSE ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0)
END AS TRANSACTION_AMOUNT,
     
    CASE WHEN REC.RECEIPT_ID>0 THEN 'Paid' else 'Not Paid' end PAYMENT_STATUS,
       PA.TOTAL_TAT, 
       PA.COMPLETED_TAT,
       PA.EXTERNAL_STATUS_VALUE,
       dbo.GetConfigDescriptionValues(PA.EXTERNAL_STATUS_ID, PA.EXTERNAL_STATUS_VALUE) AS STATUS_DESCRIPTION,
       AOPT.OFFLINE_PAYMENT_TRANSACTION_ID, 
       ASSOFF.ASSIGNED_TO_FULL_NAME, ASSOFF.ASSIGNED_TO,ASSOFF.ASSIGNED_DATE,PER.IBMS_PERMIT_REF_NO,
dbo.GetConfigDescriptionValues(PER.PERMIT_STATUS_ID,PER.PERMIT_STATUS_VALUE) PERMIT_STATUS_DESCRIPTION,
dbo.APP_FN_GetWhetherToShowPaymentProcessButton(PA.PERMIT_APPLICATION_ID,'') as IS_PAYMENT_BTN_SHOW
FROM APP_PERMIT_APPLICATION PA WITH(NOLOCK)
LEFT JOIN APP_WORK_PERMIT_APPLICATION WPAI WITH(NOLOCK) 
       ON WPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID 
and PA.EXTERNAL_STATUS_VALUE IN  (" + @ListOfApplicationStatus + @")
and PA.PERMIT_CATEGORY_VALUE IN  (" + @ListOfPermitCategory + @")
LEFT JOIN APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL PRAP WITH(NOLOCK) 
       ON PRAP.WORK_PERMIT_APPLICATION_ID = WPAI.WORK_PERMIT_APPLICATION_ID

left join APP_RESIDENT_PERMIT_APPLICATION RSAI WITH(NOLOCK) on RSAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL RRAP WITH(NOLOCK) on RRAP.RESIDENT_PERMIT_APPLICATION_ID = RSAI.RESIDENT_PERMIT_APPLICATION_ID

left join APP_EXEMPTION_APPLICATION ESAI WITH(NOLOCK) on ESAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL ERAP WITH(NOLOCK) on ERAP.EXEMPTION_APPLICATION_ID = ESAI.EXEMPTION_APPLICATION_ID

OUTER APPLY [dbo].[App_Fn_GetReceiptDetailsByPermitId] (pa.PERMIT_APPLICATION_ID) Rec
OUTER APPLY (SELECT TOP 1 * 
             FROM APP_OFFLINE_PAYMENT_TRANSACTION Rec WITH(NOLOCK) 
             WHERE Rec.SOURCE_PRIMARY_KEY = PA.PERMIT_APPLICATION_ID 
             ORDER BY OFFLINE_PAYMENT_TRANSACTION_ID DESC) AOPT
LEFT JOIN APP_EMPLOYER_CONTACTS EC WITH(NOLOCK) 
       ON EC.EMPLOYER_CONTACT_ID = PA.APPLIED_BY_SOURCE_ID
LEFT JOIN APP_EMPLOYER EMP WITH(NOLOCK) 
       ON EMP.EMPLOYER_ID = EC.EMPLOYER_ID


LEFT OUTER JOIN (SELECT TOTAL_FEE, WPAF.WORK_PERMIT_APPLICATION_ID 
                 FROM APP_WORK_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK)
                 LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) 
                    ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID = WPAF.PERMIT_MASTER_FEES_DETAIL_ID
                 WHERE PMFD.FEES_TYPE_VALUE = 'APLFE') APFEE 
       ON APFEE.WORK_PERMIT_APPLICATION_ID = WPAI.WORK_PERMIT_APPLICATION_ID
LEFT OUTER JOIN (SELECT TOTAL_FEE, WPAF.WORK_PERMIT_APPLICATION_ID 
                 FROM APP_WORK_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK)
                 LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) 
                    ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID = WPAF.PERMIT_MASTER_FEES_DETAIL_ID
                 WHERE PMFD.FEES_TYPE_VALUE = 'ISSFE') ISFEE 
       ON ISFEE.WORK_PERMIT_APPLICATION_ID = WPAI.WORK_PERMIT_APPLICATION_ID
	   		 
	   left outer join (select sum(WPAF.TOTAL_FEE)TOTAL_FEE,WPAF.RESIDENT_PERMIT_APPLICATION_ID from APP_RESIDENT_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' group by wpaf.RESIDENT_PERMIT_APPLICATION_ID
) RPFEE ON RPFEE.RESIDENT_PERMIT_APPLICATION_ID =RSAI.RESIDENT_PERMIT_APPLICATION_ID

 outer apply (select top 1 * from APP_PERMIT
		 with(nolock) where PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID and APPLICANT_TYPE_VALUE='PRIAP') PER

OUTER APPLY (SELECT TOP 1 *, dbo.GetUserFullNameByUserLoginId(ASSIGNED_TO) AS ASSIGNED_TO_FULL_NAME 
             FROM APP_PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY WITH(NOLOCK) 
             WHERE PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
             ORDER BY PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY_ID DESC) ASSOFF";

 }

            return query;


        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busExternalPermitApplicationSearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "WORK_FLOW_ID")]
        public long work_flow_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_NUMBER")]
        public string permit_number { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "APPLICANT_NAME")]
        public string applicant_name { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PASSPORT_NUMBER")]
        public string passport_number { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_CATEGORY_VALUE")]
        public string permit_category_value { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "APPLICATION_TYPE_DESCRIPTION")]
        public string application_type_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_TYPE_DESCRIPTION")]
        public string permit_type_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "APPLIED_DATE")]
        public DateTime? applied_date { get; set; }

        //[ITGResultSetColumn(ColumnName = "TRANSACTION_END_TIME")]
        //public DateTime? payment_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "RECEIPT_NO")]
        public string payment_receipt_no { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "RECEIPT_ID")]
        public long payment_receipt_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "RECEIPT_DATE")]
        public DateTime? payment_receipt_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "TRANSACTION_AMOUNT")]
        public decimal payment_amount { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PAYMENT_STATUS")]
        public string payment_status_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "STATUS_DESCRIPTION")]
        public string status_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "EXTERNAL_STATUS_VALUE")]
        public string external_status_value { get; set; }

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

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_CATEGORY_DESCRIPTION")]
        public string permit_category_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "APPLICATION_CATEGORY_DESCRIPTION")]
        public string application_category_description { get; set; }


        [DataMember]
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
        [ITGResultSetColumn(ColumnName = "IBMS_PERMIT_REF_NO")]
        public string ibms_permit_ref_no { get; set; }

        //External Permit Screen
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_STATUS_DESCRIPTION")]
        public string permit_status_description { get; set; }
    }
}

