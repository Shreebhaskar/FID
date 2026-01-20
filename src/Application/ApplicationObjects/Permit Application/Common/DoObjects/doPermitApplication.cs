using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_PERMIT_APPLICATION")]
    public class doPermitApplication : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_BY_ID")]
        public int applied_by_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_BY_VALUE")]
        public string applied_by_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_BY_SOURCE_ID")]
        public long applied_by_source_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_FOR_EMPLOYER_ID")]
        public long applied_for_employer_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_TYPE_ID")]
        public int application_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_TYPE_VALUE")]
        public string application_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_TYPE_ID")]
        public int permit_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_TYPE_VALUE")]
        public string permit_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PREVIOUS_PERMIT_ID")]
        public long previous_permit_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_CATEGORY_ID")]
        public int permit_category_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_CATEGORY_VALUE")]
        public string permit_category_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STAGE_ID")]
        public int stage_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STAGE_VALUE")]
        public string stage_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_ACTION_ID")]
        public int current_action_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_ACTION_VALUE")]
        public string current_action_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_DATE")]
        public DateTime? applied_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SUBMITTED_DATE")]
        public DateTime? submitted_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_CATEGORY_ID")]
        public int application_category_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_CATEGORY_VALUE")]
        public string application_category_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ORIGINAL_APPLICATION_ID")]
        public long original_permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_FLOW_ID")]
        public long work_flow_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_MASTER_ID")]
        public long permit_master_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RECOMMENDATION_ID")]
        public int recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RECOMMENDATION_VALUE")]
        public string recommendation_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "START_DATE")]
        public DateTime? start_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "END_DATE")]
        public DateTime? end_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXISITING_PERMIT_NUMBER")]
        public string exisiting_permit_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_NUMBER")]
        public string permit_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_DOCUMENT_UPLOADED")]
        public string is_document_uploaded { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TOTAL_TAT")]
        public string total_tat { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMPLETED_TAT")]
        public string completed_tat { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IBMS_PERMIT_REF_NO")]
        public string ibms_permit_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IBMS_PERMIT_DATA")]
        public string ibms_permit_data { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SUBMITTED_BY_SOURCE_ID")]
        public int submitted_by_source_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SUBMITTED_BY_SOURCE_VALUE")]
        public string submitted_by_source_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SUBMITTED_BY_SOURCE_PRIMARY_KEY")]
        public long submitted_by_source_primary_key { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_BY_SOURCE_ID")]
        public int payment_by_source_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_BY_SOURCE_VALUE")]
        public string payment_by_source_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_BY_SOURCE_PRIMARY_KEY")]
        public long payment_by_source_primary_key { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPROVED_FROM_DATE")]
        public DateTime? approved_from_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPROVED_TO_DATE")]
        public DateTime? approved_to_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXTERNAL_STATUS_ID")]
        public int external_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXTERNAL_STATUS_VALUE")]
        public string external_status_value { get; set; }

        [ITGColumn(ColumnName = "IS_REMARK_TO_BE_IN_LETTER")]
        public string is_remark_to_be_in_letter { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LETTER_REMARKS")]
        public string letter_remarks { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRINCIPAL_APPLICANT_APPLICATION_NUMBER")]
        public string principal_applicant_application_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRINCIPAL_APPLICANT_PERMIT_NUMBER")]
        public string principal_applicant_permit_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRINCIPAL_APPLICANT_PERMIT_TYPE_ID")]
        public int principal_applicant_permit_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRINCIPAL_APPLICANT_PERMIT_TYPE_VALUE")]
        public string principal_applicant_permit_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_FOR_EMBASSY_ID")]
        public long applied_for_embassy_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_FOR_INSTITUTION_ID")]
        public long applied_for_institution_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DID_YOU_OVERSTAY_WITH_EXISTING_PERMIT")]
        public string did_you_overstay_with_existing_permit { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_PI_UPLIFT_APPLIED")]
        public string is_pi_uplift_applied { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "NO_OF_DAYS_VALID")]
        public string no_of_days_valid { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_APPEAL_SUBMIT_VALIDATION_REQUIRED")]
        public string is_appeal_submit_validation_required { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_SUBMIT_TILL_DATE")]
        public DateTime? appeal_submit_till_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_SUBMIT_EXTENDED_BY")]
        public string appeal_submit_extended_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_SUBMIT_EXTENDED_DATE")]
        public DateTime? appeal_submit_extended_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_COMMENTS")]
        public string appeal_comments { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "EXTERNAL_PREVIOUS_STATUS_ID")]
        public int external_previous_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXTERNAL_PREVIOUS_STATUS_VALUE")]
        public string external_previous_status_value { get; set; }
    }
}
