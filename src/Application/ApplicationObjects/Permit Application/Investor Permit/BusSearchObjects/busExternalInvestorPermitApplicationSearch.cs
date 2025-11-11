using ApplicationConstants;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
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
    public partial class busExternalInvestorPermitApplicationSearch : busBaseSearch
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
        [ITGSearchColumn(ColumnName = "PA.EXTERNAL_STATUS_VALUE", Operator = "=")]
        public string EXTERNAL_STATUS_VALUE { get; set; }

        [ITGSearchColumn(ColumnName = "PA.APPLIED_BY_SOURCE_ID", Operator = "=")]
        public long applied_by_source_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ASSOFF.ASSIGNED_TO", Operator = "=")]
        public string assigned_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "Rec.RECEIPT_DATE", Operator = "=")]
        public string receipt_date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PER.PERMIT_STATUS_VALUE", Operator = "=")]
        public string permit_status_value { get; set; }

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
        public string screen_menu_name { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_CATEGORY_VALUE", Operator = "!=")]
        public string permit_category_Visa_value { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "SPINS.NAME_OF_INSTITUTION_VALUE", Operator = "=")]
        public string name_of_institution_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "SPINS.NAME_OF_SPONSOR_VALUE", Operator = "=")]
        public string name_of_sponsor_value { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_FOR_EMBASSY_ID", Operator = "=")]
        public long applied_for_embassy_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.APPLIED_FOR_INSTITUTION_ID", Operator = "=")]
        public long applied_for_institution_id { get; set; }



        public override string SearchQueryBase()
        {
            string @ListOfApplicationStatus =SearchWrapper.GetListofExternalStatusBasedonScreenMenu(screen_menu_name);

           

            string @ListOfPermitCategory =SearchWrapper.GetListofPermitCategoryBasedonAppliedby(applied_by_value,applied_by_source_id);



            string str = string.Empty;

            str = @"select PA.WORK_FLOW_ID,PA.PERMIT_APPLICATION_ID, PA.PERMIT_APPLICATION_NO, PA.PERMIT_NUMBER,PA.END_DATE,PA.START_DATE,
CASE 
WHEN PA.PERMIT_CATEGORY_VALUE ='INVPR' THEN PRAP.PASSPORT_NUMBER
WHEN PA.PERMIT_CATEGORY_VALUE ='STUPR' THEN SRAP.PASSPORT_NUMBER
WHEN PA.PERMIT_CATEGORY_VALUE ='RESPR' THEN RRAP.PASSPORT_NUMBER
WHEN PA.PERMIT_CATEGORY_VALUE ='VISPR' THEN VRAP.PASSPORT_NUMBER
WHEN PA.PERMIT_CATEGORY_VALUE ='EXPTY' THEN ERAP.PASSPORT_NUMBER
WHEN PA.PERMIT_CATEGORY_VALUE ='CITZN' THEN CRAP.PASSPORT_NUMBER
WHEN PA.PERMIT_CATEGORY_VALUE ='PIUPL' THEN IRAP.PASSPORT_NUMBER
WHEN PA.PERMIT_CATEGORY_VALUE ='IMMSC' THEN MIRAP.PASSPORT_NUMBER
ELSE '' END PASSPORT_NUMBER,case
WHEN PA.PERMIT_CATEGORY_VALUE ='INVPR' THEN CONCAT(PRAP.GIVEN_NAMES, ' ', PRAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='STUPR' THEN CONCAT(SRAP.GIVEN_NAMES, ' ', SRAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='RESPR' THEN CONCAT(RRAP.GIVEN_NAMES, ' ', RRAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='VISPR' THEN CONCAT(VRAP.GIVEN_NAMES, ' ', VRAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='EXPTY' THEN CONCAT(ERAP.GIVEN_NAMES, ' ', ERAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='CITZN' THEN CONCAT(CRAP.GIVEN_NAMES, ' ', CRAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='PIUPL' THEN CONCAT(IRAP.GIVEN_NAMES, ' ', IRAP.SURNAME)
WHEN PA.PERMIT_CATEGORY_VALUE ='IMMSC' THEN CONCAT(MIRAP.GIVEN_NAMES, ' ', MIRAP.SURNAME)
ELSE '' END APPLICANT_NAME,
IV.CONFIG_CONST_DESCRIPTION AS APPLICATION_TYPE_DESCRIPTION,
PA.APPLICATION_TYPE_VALUE,PA.PERMIT_CATEGORY_VALUE,
CASE  
     WHEN PA.APPLICATION_TYPE_VALUE = 'EXTEN' and PA.PERMIT_CATEGORY_VALUE ='VISPR' THEN dbo.GetConfigDescriptionValues(4003,'VEXTN')
	 when PA.PERMIT_TYPE_VALUE ='OTHER' AND PA.PERMIT_CATEGORY_VALUE ='IMMSC' THEN dbo.GetConfigDescriptionValues(MIAI.IMMIGRATION_SEARCH_TYPE_ID,MIAI.IMMIGRATION_SEARCH_TYPE_VALUE)
     ELSE dbo.GetConfigDescriptionValues(PA.PERMIT_TYPE_ID,PA.PERMIT_TYPE_VALUE)
	 END AS PERMIT_TYPE_DESCRIPTION,

dbo.GetConfigDescriptionValues(PA.PERMIT_CATEGORY_ID,PA.PERMIT_CATEGORY_VALUE) PERMIT_CATEGORY_DESCRIPTION,
dbo.GetConfigDescriptionValues(PA.APPLICATION_CATEGORY_ID,PA.APPLICATION_CATEGORY_VALUE) APPLICATION_CATEGORY_DESCRIPTION,PA.APPLIED_DATE,
Rec.RECEIPT_NO,Rec.RECEIPT_ID,
case when Rec.RECEIPT_DATE is null then Rec.RECEIPT_DATE else format(Rec.RECEIPT_DATE,'dd MMM yyyy HH:mm')end RECEIPT_DATE,
CASE 
WHEN PA.PERMIT_CATEGORY_VALUE ='INVPR' THEN ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0)
WHEN PA.PERMIT_CATEGORY_VALUE ='STUPR' THEN ISNULL(SPFEE.TOTAL_FEE, 0)
WHEN PA.PERMIT_CATEGORY_VALUE ='RESPR' THEN ISNULL(RPFEE.TOTAL_FEE, 0)+ ISNULL(RPFEI.TOTAL_FEE,0)
WHEN PA.PERMIT_CATEGORY_VALUE ='VISPR' THEN ISNULL(APFEEV.FEES_AMOUNT, 0) + ISNULL(ISFEEV.FEES_AMOUNT, 0)+isnull(APFEEV.TAX_AMOUNT, 0)+ISNULL(ISFEEV.TAX_AMOUNT, 0)
WHEN PA.PERMIT_CATEGORY_VALUE ='EXPTY' THEN 0.00
WHEN PA.PERMIT_CATEGORY_VALUE ='CITZN' THEN ISNULL(CPFEE.TOTAL_FEE, 0)+ISNULL(CPFEI.TOTAL_FEE, 0)
WHEN PA.PERMIT_CATEGORY_VALUE ='PIUPL' THEN ISNULL(IPFE.TOTAL_FEE, 0) + ISNULL(IPFEE.TOTAL_FEE, 0)
WHEN PA.PERMIT_CATEGORY_VALUE ='IMMSC' THEN ISNULL(IMPFE.TOTAL_FEE, 0) + ISNULL(IMFEE.TOTAL_FEE, 0)
ELSE 0.00 END TRANSACTION_AMOUNT,
--CASE 
--    WHEN ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0) = 0.00 THEN 
--        CASE 
--            WHEN ISNULL(APFEEV.FEES_AMOUNT, 0) + ISNULL(ISFEEV.FEES_AMOUNT, 0)+isnull(APFEEV.TAX_AMOUNT, 0)+ISNULL(ISFEEV.TAX_AMOUNT, 0) = 0.00 THEN 
--                CASE 
--                    WHEN ISNULL(SPFEE.TOTAL_FEE, 0) = 0.00 
--                         AND (ISNULL(VSAI.IS_EXEMPTED_FOR_PAYMENT, '') = '' OR VSAI.IS_EXEMPTED_FOR_PAYMENT = 'N') 
--                    THEN 
--                        CASE 
--                            WHEN ISNULL(RPFEE.TOTAL_FEE, 0) = 0.00 
--							THEN ISNULL(CPFEE.TOTAL_FEE, 0)+ISNULL(CPFEI.TOTAL_FEE, 0)
--                            ELSE ISNULL(RPFEE.TOTAL_FEE, 0)+ ISNULL(RPFEI.TOTAL_FEE,0)
--                        END
--                    ELSE SPFEE.TOTAL_FEE
--                END
--            ELSE 
--                ISNULL(APFEEV.FEES_AMOUNT, 0) + ISNULL(ISFEEV.FEES_AMOUNT, 0) +isnull(APFEEV.TAX_AMOUNT, 0)+ISNULL(ISFEEV.TAX_AMOUNT, 0)
--        END
--    ELSE 
--        ISNULL(ISFEE.TOTAL_FEE, 0) + ISNULL(APFEE.TOTAL_FEE, 0)
--END AS TRANSACTION_AMOUNT,
CASE WHEN REC.RECEIPT_ID>0 THEN 'Paid' else 'Not Paid' end PAYMENT_STATUS,
PA.TOTAL_TAT TOTAL_TAT, PA.COMPLETED_TAT COMPLETED_TAT,
PA.EXTERNAL_STATUS_VALUE,
--dbo.GetConfigDescriptionValues(PA.EXTERNAL_STATUS_ID,PA.EXTERNAL_STATUS_VALUE) STATUS_DESCRIPTION,
AOPT.OFFLINE_PAYMENT_TRANSACTION_ID, ASSOFF.ASSIGNED_TO_FULL_NAME, ASSOFF.ASSIGNED_TO,PER.IBMS_PERMIT_REF_NO,PER.PERMIT_ID,
dbo.GetConfigDescriptionValues(PER.PERMIT_STATUS_ID,PER.PERMIT_STATUS_VALUE) PERMIT_STATUS_DESCRIPTION,
dbo.GetConfigDescriptionValues(ASPE.STATUS_ID,ASPE.STATUS_VALUE) STUDENT_PERMIT_STATUS_DESCRIPTION,
ASPE.STUDENT_PERMIT_STATUS_ID,IV1.CONFIG_CONST_DESCRIPTION AS STATUS_DESCRIPTION,
dbo.APP_FN_GetWhetherToShowPaymentProcessButton(PA.PERMIT_APPLICATION_ID,'" + user_login_id + @"') as IS_PAYMENT_BTN_SHOW
from APP_PERMIT_APPLICATION PA WITH(NOLOCK)
left join APP_INVESTOR_PERMIT_APPLICATION WPAI WITH(NOLOCK) on WPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID

and PA.EXTERNAL_STATUS_VALUE IN  (" + @ListOfApplicationStatus + @")
and PA.PERMIT_CATEGORY_VALUE IN  (" + @ListOfPermitCategory + @")
left join APP_INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL PRAP  WITH(NOLOCK)on PRAP.INVESTOR_PERMIT_APPLICATION_ID = WPAI.INVESTOR_PERMIT_APPLICATION_ID


left join APP_VISITORS_VISA_APPLICATION VPAI WITH(NOLOCK) on VPAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL VRAP WITH(NOLOCK) on VRAP.VISITORS_VISA_APPLICATION_ID = VPAI.VISITORS_VISA_APPLICATION_ID


left join APP_STUDY_PERMIT_APPLICATION VSAI WITH(NOLOCK) on VSAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL SRAP WITH(NOLOCK) on SRAP.STUDY_PERMIT_APPLICATION_ID = VSAI.STUDY_PERMIT_APPLICATION_ID
left join APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_INSTITUTION_DETAILS SPINS WITH(NOLOCK) on SPINS.STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = SRAP.STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID


left join APP_RESIDENT_PERMIT_APPLICATION RSAI WITH(NOLOCK) on RSAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL RRAP WITH(NOLOCK) on RRAP.RESIDENT_PERMIT_APPLICATION_ID = RSAI.RESIDENT_PERMIT_APPLICATION_ID

left join APP_EXEMPTION_APPLICATION ESAI WITH(NOLOCK) on ESAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL ERAP WITH(NOLOCK) on ERAP.EXEMPTION_APPLICATION_ID = ESAI.EXEMPTION_APPLICATION_ID

left join APP_CITIZENSHIP_APPLICATION CSAI WITH(NOLOCK) on CSAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL CRAP WITH(NOLOCK) on CRAP.CITIZENSHIP_APPLICATION_ID = CSAI.CITIZENSHIP_APPLICATION_ID

left join APP_PI_UPLIFT_APPLICATION ISAI WITH(NOLOCK) on ISAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_PI_UPLIFT_APPLICATION_PRIMARY_APPLICANT_DETAIL IRAP WITH(NOLOCK) on IRAP.PI_UPLIFT_APPLICATION_ID = ISAI.PI_UPLIFT_APPLICATION_ID

left join APP_IMMIGRATION_SEARCH_APPLICATION MIAI WITH(NOLOCK) on MIAI.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL MIRAP WITH(NOLOCK) on MIRAP.IMMIGRATION_SEARCH_APPLICATION_ID = MIAI.IMMIGRATION_SEARCH_APPLICATION_ID


outer apply (select top 1 * from APP_RECEIPT Rec WITH(NOLOCK) where Rec.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID order by RECEIPT_ID desc) Rec 
outer apply (select top 1 * from APP_OFFLINE_PAYMENT_TRANSACTION Rec WITH(NOLOCK) where Rec.SOURCE_PRIMARY_KEY = PA.PERMIT_APPLICATION_ID order by OFFLINE_PAYMENT_TRANSACTION_ID desc) AOPT 

left outer join (select TOTAL_FEE,WPAF.INVESTOR_PERMIT_APPLICATION_ID from APP_INVESTOR_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' ) APFEE ON APFEE.INVESTOR_PERMIT_APPLICATION_ID=WPAI.INVESTOR_PERMIT_APPLICATION_ID

left outer join (select TOTAL_FEE,WPAF.INVESTOR_PERMIT_APPLICATION_ID from APP_INVESTOR_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'ISSFE') ISFEE ON ISFEE.INVESTOR_PERMIT_APPLICATION_ID=WPAI.INVESTOR_PERMIT_APPLICATION_ID

left outer join (select FEES_AMOUNT,WPAF.VISITORS_VISA_APPLICATION_ID,WPAF.TAX_AMOUNT from APP_VISITORS_VISA_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'SINET') APFEEV ON APFEEV.VISITORS_VISA_APPLICATION_ID=VPAI.VISITORS_VISA_APPLICATION_ID

left outer join (select FEES_AMOUNT,WPAF.VISITORS_VISA_APPLICATION_ID,WPAF.TAX_AMOUNT from APP_VISITORS_VISA_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'MULET') ISFEEV ON ISFEEV.VISITORS_VISA_APPLICATION_ID=VPAI.VISITORS_VISA_APPLICATION_ID

left outer join (select TOTAL_FEE,WPAF.STUDY_PERMIT_APPLICATION_ID from APP_STUDY_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' ) SPFEE ON SPFEE.STUDY_PERMIT_APPLICATION_ID =VSAI.STUDY_PERMIT_APPLICATION_ID

left outer join (select sum(WPAF.TOTAL_FEE)TOTAL_FEE,WPAF.RESIDENT_PERMIT_APPLICATION_ID from APP_RESIDENT_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' group by wpaf.RESIDENT_PERMIT_APPLICATION_ID) RPFEE ON RPFEE.RESIDENT_PERMIT_APPLICATION_ID =RSAI.RESIDENT_PERMIT_APPLICATION_ID
left outer join (select sum(WPAF.TOTAL_FEE)TOTAL_FEE,WPAF.RESIDENT_PERMIT_APPLICATION_ID from APP_RESIDENT_PERMIT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'ISSFE' group by wpaf.RESIDENT_PERMIT_APPLICATION_ID) RPFEI ON RPFEI.RESIDENT_PERMIT_APPLICATION_ID =RSAI.RESIDENT_PERMIT_APPLICATION_ID
left outer join (select TOTAL_FEE,WPAF.CITIZENSHIP_APPLICATION_ID from APP_CITIZENSHIP_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' ) CPFEE ON CPFEE.CITIZENSHIP_APPLICATION_ID =CSAI.CITIZENSHIP_APPLICATION_ID
left outer join (select TOTAL_FEE,WPAF.CITIZENSHIP_APPLICATION_ID from APP_CITIZENSHIP_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'ISSFE' ) CPFEI ON CPFEI.CITIZENSHIP_APPLICATION_ID =CSAI.CITIZENSHIP_APPLICATION_ID

left outer join (select TOTAL_FEE,WPAF.PI_UPLIFT_APPLICATION_ID from APP_PI_UPLIFT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' ) IPFE ON IPFE.PI_UPLIFT_APPLICATION_ID =ISAI.PI_UPLIFT_APPLICATION_ID

left outer join (select TOTAL_FEE,WPAF.PI_UPLIFT_APPLICATION_ID from APP_PI_UPLIFT_APPLICATION_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'ISSFE' ) IPFEE ON IPFEE.PI_UPLIFT_APPLICATION_ID = ISAI.PI_UPLIFT_APPLICATION_ID

left outer join (select TOTAL_FEE,WPAF.IMMIGRATION_SEARCH_APPLICATION_ID from APP_IMMIGRATION_SEARCH_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'APLFE' ) IMPFE ON IMPFE.IMMIGRATION_SEARCH_APPLICATION_ID =MIAI.IMMIGRATION_SEARCH_APPLICATION_ID

left outer join (select TOTAL_FEE,WPAF.IMMIGRATION_SEARCH_APPLICATION_ID from APP_IMMIGRATION_SEARCH_FEES WPAF WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL PMFD WITH(NOLOCK) ON PMFD.PERMIT_MASTER_FEES_DETAIL_ID=WPAF.PERMIT_MASTER_FEES_DETAIL_ID
WHERE PMFD.FEES_TYPE_VALUE= 'ISSFE' ) IMFEE ON IMFEE.IMMIGRATION_SEARCH_APPLICATION_ID = MIAI.IMMIGRATION_SEARCH_APPLICATION_ID

 outer apply (select top 1 * from APP_PERMIT with(nolock) where PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID and APPLICANT_TYPE_VALUE='PRIAP') PER

outer apply (select top 1 *, dbo.GetUserFullNameByUserLoginId(ASSIGNED_TO) as ASSIGNED_TO_FULL_NAME from APP_PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY 
with(nolock) where PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID order by PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY_ID desc) ASSOFF

outer apply (select top 1 * from APP_STUDENT_PERMIT_STATUS with(nolock) where PERMIT_NO = PER.PERMIT_NUMBER order by STUDENT_PERMIT_STATUS_ID desc) ASPE
left join itg_config_value IV with(nolock) on IV.CONFIG_ID = PA.APPLICATION_TYPE_ID AND IV.CONFIG_CONSTANT = PA.APPLICATION_TYPE_VALUE 
left join itg_config_value IV1 with(nolock) on IV1.CONFIG_ID = PA.EXTERNAL_STATUS_ID AND IV1.CONFIG_CONSTANT = PA.EXTERNAL_STATUS_VALUE 
left join itg_config_value IV2 with(nolock) on IV2.CONFIG_ID = PA.PERMIT_CATEGORY_ID AND IV2.CONFIG_CONSTANT = PA.PERMIT_CATEGORY_VALUE";

            return str;
        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busExternalInvestorPermitApplicationSearchSet : busResultSet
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

        [ITGResultSetColumn(ColumnName = "EXTERNAL_STATUS_VALUE")]
        public string external_status_value { get; set; }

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
        [ITGResultSetColumn(ColumnName = "IBMS_PERMIT_REF_NO")]
        public string ibms_permit_ref_no { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "APPLICATION_TYPE_VALUE")]
        public string application_type_value { get; set; }

        //External Permit Screen
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_STATUS_DESCRIPTION")]
        public string permit_status_description { get; set; }


        //External Permit Screen-Student Permit Status popup
        [DataMember]
        [ITGResultSetColumn(ColumnName = "STUDENT_PERMIT_STATUS_ID")]
        public long student_permit_status_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "STUDENT_PERMIT_STATUS_DESCRIPTION")]
        public string student_permit_status_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "PERMIT_ID")]
        public long permit_id { get; set; }
    }
}
