using ApplicationConstants;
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
    public class cdoPermitApplication : doPermitApplication
    {
        public cdoPermitApplication()
        {
            applied_by_id = PermitApplicationConstants.PermitApplication.applied_by_id;
            application_type_id = PermitApplicationConstants.PermitApplication.application_type_id;
            permit_type_id = PermitApplicationConstants.PermitApplication.permit_type_id;
            permit_category_id = PermitApplicationConstants.PermitApplication.permit_category_id;
            stage_id = PermitApplicationConstants.PermitApplication.permit_application_stage_id;
            current_action_id = PermitApplicationConstants.PermitApplication.permit_application_next_action_id;
            status_id = PermitApplicationConstants.PermitApplication.permit_application_status_id;
            application_category_id = PermitApplicationConstants.PermitApplication.Applicant_Category_id;
            recommendation_id = PermitApplicationConstants.PermitApplication.permit_application_recommondation_id;
            is_document_uploaded = MasterConstants.NoConst;
            submitted_by_source_id = PermitApplicationConstants.PermitApplication.applied_by_id;
            payment_by_source_id = PermitApplicationConstants.PermitApplication.applied_by_id;
            is_payment_btn_show = MasterConstants.NoConst;

            external_status_id = PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id;
            is_remark_to_be_in_letter = MasterConstants.NoConst;
            principal_applicant_permit_type_id = PermitApplicationConstants.PermitApplication.permit_category_id;

            is_approved_date_validate = MasterConstants.NoConst;
            external_previous_status_id = PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string applied_by_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string application_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_category_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string submitted_by_source_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string payment_by_source_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string stage_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string current_action_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string external_status_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string application_category_description { get; set; }

        [DataMember]
        public string step_no { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string recommendation_description { get; set; }

        [DataMember]
        public string Reference_Type { get; set; }

        [DataMember]
        [ITGIgnoreProto]
        public bool bln_show_self_assign_btn { get; set; }

        [DataMember]
        [ITGIgnoreProto]
        public bool bln_show_re_assign_btn { get; set; }

        [DataMember]
        [ITGIgnoreProto]
        public bool bln_is_assigned_officer { get; set; }

        [DataMember]
        public string str_expiry_comment { get; set; }

        [DataMember]
        public string assigned_by_full_name { get; set; }

        [DataMember]
        public string is_qualified_employer { get; set; }

        [DataMember]
        public string is_payment_btn_show { get; set; }

        [DataMember]
        public DateTime? assigned_Date { get; set; }

        [DataMember]
        [ITGIgnoreProto]
        public bool bln_enable_edit { get; set; }

        [DataMember]
        public DateTime? ReferenceDOB { get; set; }

        [DataMember]
        public long total_application_count { get; set; }

        [DataMember]
        public long total_approved_count { get; set; }

        [DataMember]
        public long total_rejected_count { get; set; }

        [DataMember]
        public long approved_Percentage { get; set; }

        [DataMember]
        public long reject_Percentage { get; set; }
        [DataMember]
        public long pending_Percentage { get; set; }


        // For Report 
        [DataMember]
        public string employer_name { get; set; }
        [DataMember]
        public string applicant_name { get; set; }
        [DataMember]
        public string assigned_to { get; set; }
        [DataMember]
        public string assigned_to_full_name { get; set; }
        [DataMember]
        public int no_of_days_from_applied_date { get; set; }
        [DataMember]
        public int no_of_days_from_assigned_date { get; set; }

        [DataMember]
        public string rejected_application_number { get; set; }

        [DataMember]
        public string internal_header_permit_type { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string principal_applicant_permit_type_description { get; set; }

        [DataMember]
        public string is_approved_date_validate { get; set; }

        [DataMember]
        public string applied_by_name { get; set; }
        [DataMember]
        public string applied_by_ref_no { get; set; }

        [DataMember]
        public long applied_by_agent_id { get; set; }

        [DataMember]
        public string applied_for_employer_name { get; set; }
        [DataMember]
        public string applied_for_employer_no { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string external_previous_status_description { get; set; }

        [DataMember]
        public string appeal_submit_extended_by_full_name { get; set; }

        [DataMember]
        public string in_minister_group { get; set; }

        [DataMember]
        public string permit_status_value { get; set; }

        [DataMember]
        public string is_permit_active { get; set; }

    }
}
