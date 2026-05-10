using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using static ApplicationConstants.EmployerConstants;
using static ApplicationConstants.PermitApplicationConstants;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApplicationConstants
{
    public static class PermitApplicationConstants
    {

        public static class ApplicationDeclaration
        {
            public const string Grevience_Process = "GREVE";
            public const string Grevience_Process_Document = "GRDOC";
        }

        public static class Payment
        {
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
        }
        public static class PermitApplicationsearch
        {
            public const string Permit_Application_No = "permitApplicationNo";
            public const string Applicant_Name = "applicantName";
            public const string Permit_Type = "permitType";
            public const string Payment_Date = "paymentDate";
            public const string Payment_Amount = "paymentAmount";
            public const string Assigned_To_FullName = "assignedToFullName";
            public const string Status = "status";
        }

        public static class MytaskApplicationsearch
        {
            public const string Work_FLow_Name = "workflowName";
            public const string Source_Name = "sourceName";
            public const string Step_Name = "stepName";
            public const string Assigned_Date_Time = "assignedDateTime";
        }

        public static class DocumentType
        {
            public const string Passport_Bio_Data_Page = "CCPBP";
        }

        public static class IBMSConstants
        {
            public const string IBMSIntegrationMetadataName = "IBMSPermitIntegration";
        }

        public static class HigherOfficer
        {
            public const string senior_processing_officer_group = "Senior Processing Officer";
        }

        public static class StudentStatusChangeMailSendOfficer
        {
            public const int student_status_changed_id = 6516;
            public const string study_processing_officer_group = "STPRO";
            public const string senior_immigration_officer_group = "SIOFF";
            public const string manager = "MAGER";
        }



        public static class ReferenceNoConst
        {
            public const int RefNo_Config_ID = 2010;
            public const string RefNo_Config_Constatnt = "PEAPR";
            public const string RefNo_Config_MetaData = "PermitApplicationRefNo";
            public const string Permit_RefNo_Config_Constatnt = "PERTR";
            public const string Permit_RefNo_Config_MetaData = "PermitRefNo";
            public const string Dependent_Permit_RefNo_Config_MetaData = "DependentPermitRefNo";
            public const string work_permit_group_refno_config_constatnt = "WPGRN";
            public const string work_permit_group_refno_config_metaData = "WorkPermitGroupRefNo";
        }
        public static class Workflow_Configuration
        {
            public const int Config_Id = 1000;
            public const string Constant = "PERAP";
            public const string Appeal_Constant = "APPER";
            public const string Investor_Constant = "INPER";
            public const string Appeal_Investor_Constant = "APPIN";
            public const string Appeal_Visitors_Constant = "VPAPL";
            public const string Appeal_Study_Constant = "STYAL";

            public const string onhold_status_value = "ONHLD";
            public const string inprogress_status_value = "INPRG";

            public const string Workflow_Template_MetadataName = "WorkflowTemplateGuid";

            public const string Visitors_Visa_Constant = "VISAP";
            public const string study_permit_Constant = "STUPR";
            public const string resident_permit_Constant = "RESPR";

            public const string Visitors_Permit_extension_Constant = "VPEXT";
            public const string Appeal_resident_Constant = "REAPL";

        }

        public static class PermitApplicationQuestionaries
        {



            public const string Application_New_Regular = "NEWRG";
            public const string Application_New_Appeal = "NEWAP";
            public const string Application_Exe_Regular = "EXERG";
            public const string Application_Exe_Appeal = "EXEAP";



            public const string Locally_registered = "LOCRG";
            public const string Branch_Office_registered_in_Fiji = "BROFJ";
            public const string Organiation_registered_Overseas = "RGOTF";
            public const string Self_Employed = "SEFEM";


            public const string One_year_of_less = "1YROL";
            public const string Three_years = "3YROL";




            public const string International_Regional = "INREO";
            public const string Charitable = "CHARO";
            public const string Non_Profit = "NNPRO";
            public const string Religious = "RELGO";
            public const string Filim_industry = "FLMID";
            public const string Fishing_Maritine_Industry = "FSMRI";
            public const string Education = "EDUID";
            public const string Construction = "CONID";

            public const string Others = "OTHER";
            public const string Group = "GROUP";
            public const string Individual = "INDIV";
            public const string Offsore_Vessel = "MARUS";
            public const string Onsore_Office = "MARUS";

        }


        public static class PermitApplicationType
        {

            public const string One_year_Less = "WPLT1";
            public const string Three_Years = "WP3YA";
            public const string Non_Government = "NGOS";
            public const string Maritine_Fishing = "MCFHV";
            public const string Secondments = "OSEAS";
            public const string Overseas_Employer_or_Employee = "OVEE1";
            public const string TransitVisitorsVisa = "TRNVV";
            public const string HolidayVisitorsVisa = "HOLVV";
            public const string BusinessVisitorsVisa = "BUSVV";
            public const string VisitorsVisaPermitExtension = "VEXTN";
            public const string StudentPermit = "STUPT";
            public const string ResearchPermit = "RERPT";
            public const string InternshipPermit = "INTPR";
            public const string ResidentAssuranceIncome = "RPASI";
            public const string Coextensive = "COEXT";
            public const string SpecialPurpose = "SPCPR";

            public const string ChildFijiCitizen = "COAFZ";
            public const string DiplomaticConsular = "DMRCS";
            public const string DualCitizenship = "DUACZ";
            public const string ExemptionbyDescent = "EXBYD";
            public const string Gazette = "ENGAZ";
            public const string FamilyExemptedPerson = "FAEPR";
            public const string MembersMilitaryForces = "MOMFC";
            public const string CivilServent = "NFCCS";
            public const string officestaffDipolmaticConsular = "OSDOC";
            public const string VKB = "RIVKB";
            public const string SpouseofFijiCitizen = "SAAFZ";


            public const string ChildoftheFijiCitizenBelow18Years = "CHIFC";
            public const string AdoptedForeignChildofaFijiCitizen = "CHILT";
            public const string AChildofwhoseParentsbecomeaFijiCitizen = "CHICT";
            public const string SpouseofaFijiCitizen = "SPOFC";
            public const string FormerCitizen = "FORCT";
            public const string Naturalization = "NATUR";
            public const string ReissueofFijiCitizenshipCertificate = "REISU";
            public const string RenunciationofCitizenshipofFiji = "RENUN";

            public const string ChildofaFijiCitizenbornoutsideFijiAbove18 = "CHIF8";
            public const string AdoptedForeignChildofaFijiCitizenAbove18 = "CHIL8";
            public const string AChildofwhoseParentsbecomeaFijiCitizenAbove18 = "CHIC8";

        }
        public static class RecommendationGroups
        {
            public const string verification_group = "Processing Officer";
            public const string manager_group = "Manager";
            public const string director_group = "Director";
            public const string ps_approval_group = "PS";
            public const string compliance_check_group = "Compliance Officer";
            public const string inspection_group = "Inspection Officer";
            public const string secondary_assessment_group = "Secondary Check Officer";

            public const string permit_application_group_config_metadata_name = "statusflow";
            public const string investor_application_group_config_metadata_name = "investorstatusflow";
            public const string permit_appeal_application_group_config_metadata_name = "appealstatusflow";
            public const string permit_appeal_application_group_config_metadata_name_for_jr = "appealstatusflow2";

            public const string permit_visa_application_group_config_metadata_name = "Visastatusflow";

            public const string permit_visa_Verfication1_group_config_metadata_name = "Visastatusflow1";
            public const string permit_visa_Verfication2_group_config_metadata_name = "Visastatusflow2";
            public const string permit_visa_Verfication3_group_config_metadata_name = "Visastatusflow3";

            public const string permit_visa_group_config_metadata_name = "Visastatusflow";

            public const string study_application_group_config_metadata_name = "Studystatusflow";
            public const string resident_application_group_config_metadata_name = "Residentstatusflow";
            public const string exemption_application_group_config_metadata_name = "Exemptionstatusflow";

            public const string RenunciationofCitizenshipProcessingstatusflow = "RenunciationofCitizenshipProcessingstatusflow";
            public const string ReissuanceofCitizenshipProcessingstatusflow = "ReissuanceofCitizenshipProcessingstatusflow";
            public const string CitizenshipProcessingstatusflow = "CitizenshipProcessingstatusflow";
            public const string PIUpliftProcessingstatusflow = "PIUpliftProcessingstatusflow";
            public const string PIUpliftProcessingstatusflow1 = "PIUpliftProcessingstatusflow1";

            public const string CitizenshipApplicationProcessingOfficerBelow18statusflow = "CitizenshipApplicationProcessingOfficerBelow18statusflow";
            public const string CitizenshipApplicationProcessingOfficerAbove18statusflow = "CitizenshipApplicationProcessingOfficerAbove18statusflow";
            public const string SpouseofaFijiCitizenProcessingOfficerstatusflow = "SpouseofaFijiCitizenProcessingOfficerstatusflow";
            public const string FormerCitizenshipProcessingOfficerstatusflow = "FormerCitizenshipProcessingOfficerstatusflow";
            public const string CitizenshipNaturalizationProcessingOfficerstatusflow = "CitizenshipNaturalizationProcessingOfficerstatusflow";


            public const string PersonalTravelHistoryProcessingOfficerstatusflow = "PersonalTravelHistoryProcessingOfficerstatusflow";
            public const string TravelBanInquiriesProcessingstatusflow = "TravelBanInquiriesProcessingstatusflow";
            public const string PermitHistoryProcessingstatusflow = "PermitHistoryProcessingstatusflow";
            public const string PermitLetterAmendmentProcessingstatusflow = "PermitLetterAmendmentProcessingstatusflow";
            public const string ImmigrationSearchOtherProcessingOfficerstatusflow = "ImmigrationSearchOtherProcessingOfficerstatusflow";
            public const string PassportDetailsProcessingstatusflow = "PassportDetailsProcessingstatusflow";
        }

        public static class ScreenMenuName
        {
            public const string Application_Screen = "APLIC";
            public const string Permit_Screen = "PERMT";
            public const string Payment_Screen = "PAYMT";
        }

        public static class PermitApplication
        {
            public static class ExternalApplication
            {
                public const int external_application_status_id = 4061;
                public const string application_in_progress_description = "Application in Progress";
                public const string pending_submission_status_value = "PENSU";
                public const string application_payment_progress_status_value = "PAYIN";
                public const string Pending_Compliance_Inspection = "PECOI";
                public const string application_in_progress_status_value = "APINP";
                public const string awaiting_assessment = "AWASS";
                public const string awaiting_decision = "AWDEC";
                public const string on_hold_status_value = "ONHLD";
                public const string approved_status_value = "APPRV";
                public const string rejected_status_value = "REJEC";
                public const string application_Cancelled_status_value = "APCAN";
                public const string approved_on_condition_status_value = "APONC";

                public const int Maritl_Status_Spouse = 7001;
                public const int Exemption_Citizenship_Status = 7002;
                public const int Exemption_Relationship_To_Applicant = 7003;
                public const int third_party_assistance = 7005;
                public const int current_valid_permit_types = 7004;
                public const int Exemption_Gazette_types = 7006;
                public const int Exemption_iTaukei_types = 7007;
                public const int Status = 7009;
                public const int permit_category_id_ec = 7010;
            }
            public static class ExemptionApplication
            {

            }

            public const int applied_by_id = 4001;
            public const string applied_by_employer_value = "EMPLR";
            public const string applied_by_agent_value = "AGENT";
            public const string applied_by_individual_value = "INDIL";
            //Embassy
            public const string applied_by_embassy_value = "EMBSY";
            //Institution
            public const string applied_by_institution_value = "INSTU";



            public const int application_type_id = 4002;

            public const int permit_type_id = 4003;
            public const string work_permit_one_year_or_less = "WPLT1";
            public const string work_permit_three_years_or_above = "WP3YA";
            public const string work_permit_ngo = "NGOS";
            public const string work_permit_maritime_and_fishing = "MCFHV";
            public const string work_permit_secondment = "OSEAS";
            public const string TransitVisitorsVisa = "TRNVV";
            public const string HolidayVisitorsVisa = "HOLVV";
            public const string BusinessVisitorsVisa = "BUSVV";
            public const string VisitorsVisaPermitExtension = "VEXTN";

            public const string coextensivepermit_type = "COEXT";

            public const string ChildofaFijiCitizenbornoutsideFiji = "CHIFC";
            public const string AdoptedForeignChildofaFijiCitizen = "CHILT";
            public const string ChildofwhoseParentsbecomeFijiCitizen = "CHICT";
            public const string SpouseofaFijiCitizen = "SPOFC";
            public const string FormerCitizen = "FORCT";
            public const string Naturalization = "NATUR";
            public const string ReissueofFijiCitizenshipCertificate = "REISU";
            public const string RenunciationofCitizenshipofFiji = "RENUN";

            public const string Application_New = "NEW";
            public const string Application_Extention = "EXTEN";
            public const string Application_Balance = "BALAN";

            public const int permit_category_id = 4004;
            public const string work_permit_category = "WRKPR";
            public const string Investor_permit_category = "INVPR";
            public const string Visitors_Visa_category = "VISPR";
            public const string Study_permit_category = "STUPR";
            public const string resident_permit_category = "RESPR";
            public const string exemption_category = "EXPTY";
            public const string citizenship_category = "CITZN";
            public const string PIUplift_Category = "PIUPL";
            public const string Immigration_Search_Category = "IMMSC";

            public const int permit_application_stage_id = 4005;
            public const string manager_review_stage_value = "MANRE";
            public const string verification_stage_value = "VERFI";
            public const string director_review_stage_value = "DIRRE";
            public const string ps_approval_stage_value = "PSAPP";
            public const string compliance_check_stage_value = "COMCH";
            public const string inspection_stage_value = "INSPC";
            public const string secondary_assessment_stage_value = "SECAS";
            public const string senior_officer_review_stage_value = "SNORE";
            public const string minister_review_stage_value = "MINRE";


            public const int permit_application_status_id = 4006;
            public const string pending_submission_status_value = "PENSU";
            public const string application_in_progress_status_value = "APINP";
            public const string application_in_progress_description = "Application in Progress";
            public const string manager_review_in_progress_status_value = "MRINP";
            public const string director_review_in_progress_status_value = "DRINP";
            public const string ps_approval_in_progress_status_value = "PSINP";
            public const string compliance_check_in_progress_status_value = "COINP";
            public const string Inspection_in_progress_status_value = "ININP";
            public const string secondary_assessment_in_progress_status_value = "SAINP";
            public const string on_hold_status_value = "ONHLD";
            public const string approved_status_value = "APPRV";
            public const string rejected_status_value = "REJEC";
            public const string application_payment_progress_status_value = "PAYIN";
            public const string senior_officer_review_in_progress_status_value = "SOINP";
            public const string minister_review_in_progress_status_value = "MIINP";
            public const string application_Cancelled_status_value = "APCAN";
            public const string on_hold_for_confirmation_status_value = "ONHFC";
            public const string on_hold_for_principal_applicant_approval = "OHPRA";
            public const string approved_on_condition_status_value = "APONC";

            public const int permit_application_current_action_id = 4007;

            public const int permit_application_recommondation_id = 4008;
            public const string verification_recommendation_value = "VERIF";
            public const string manager_review_recommendation_value = "MANRE";
            public const string director_review_recommendation_value = "DIRRE";
            public const string ps_approval_recommendation_value = "PSAPP";
            public const string recommending_for_compliance_check_recommendation_value = "REFCC";
            public const string recommending_for_inspection_recommendation_value = "REFIN";
            public const string approved_recommendation_value = "APPRV";
            public const string rejected_recommendation_value = "REJEC";
            public const string reassign_for_manager_review_recommendation_value = "RAFMR";
            public const string reassign_for_verification_recommendation_value = "RAFVR";
            public const string reassign_for_director_review_recommendation_value = "RAFDR";
            public const string secondary_assessment_recommendation_value = "SECAS";
            public const string senior_officer_review_recommendation_value = "SEORE";
            public const string on_hold_recommendation_value = "ONHLD";
            public const string minister_review_recommendation_value = "MINRE";
            public const string reassign_for_senior_officer_review_recommendation_value = "RESOR";
            public const string reassign_for_ps_review_recommendation_value = "REPSR";
            public const string cancelled_recommendation_value = "CANCL";
            public const string on_hold_for_confirmation_recommendation_value = "ONHFC";
            public const string approved_on_condition_recommendation_value = "APONC";
            public const string Schedule_Interview = "SCHIV";
            public const string reassign_minister_review_recommendation_value = "RAMIN";

            public const int permit_application_next_action_id = 4009;
            public const string pending_manager_review_action_value = "PENMR";
            public const string on_hold_action_value = "ONHLD";
            public const string pending_complaince_check_action_value = "PENCC";
            public const string pending_inspection_action_value = "PENIN";
            public const string pending_director_review_action_value = "PENDR";
            public const string pending_verification_action_value = "PENVE";
            public const string pending_ps_approval_action_value = "PENPS";
            public const string issuance_of_permit_action_value = "ISOPR";
            public const string issuance_of_rejection_letter_action_value = "ISORL";
            public const string pending_secondary_assessment_action_value = "PENSA";
            public const string pending_customer_response_action_value = "PENCR";
            public const string pending_senior_officer_review_action_value = "PESOR";
            public const string pending_minister_review_action_value = "PENMW";
            public const string application_cancelled_action_value = "APCAN";
            public const string on_hold_for_confirmation_action_value = "ONHFC";
            public const string approved_on_condition_action_value = "APONC"; 
            public const string issuance_of_citizenship_action_value = "ISOCT";
            public const string Pending_Interview_Schedule = "PEINT";
            public const string issuance_of_PIUplift = "ISPIU";
            public const string issuance_of_ImmigrationSearch = "IMMLT";

            public const int document_for_id = 4010;
            public const string document_for_primary_applicant_value = "PRIAP";
            public const string document_for_dependent_value = "DEPEN";
            public const string document_for_employer_value = "EMPLR";
            public const string document_for_required_value = "REQIN";
            public const string document_for_assist_value = "ASSIT";
            public const string document_for_self_value = "SELF";
            public const string document_for_work_value = "WRKPR";
            public const string document_for_investor_value = "INVPR";
            public const string document_for_additional_info = "ADIFO";
            public const string document_for_declaration_document = "DEDOC";
            public const string document_for_declaration = "DECLR";
            public const string document_for_guardian = "GUADI";
            public const string document_for_exempted = "EXMPR";
            public const string document_for_family_member = "FCFMB";
            public const string document_for_Authorized_Person = "AUTHO";
            public const string document_for_currrent_cancellation_letter = "LFPCR";
			 public const string document_for_Reference_details = "REFDT";
            public const string document_for_PI_uplift = "PIDOC";

            public const int document_type_id = 4011;

            public const int type_of_permit_id = 4012;
            public const int duration_id = 4013;
            public const int remuneration_id = 4014;
            public const int allowance_id = 4015;
            public const int employee_declaration_id = 4016;
            public const int employer_declaration_id = 4017;
            public const int Applicant_Employed_with_Organization_id = 4018;
            public const int Applying_for_period_id = 4019;
            public const int Type_of_Industry_Organization_id = 4020;
            public const int Applicant_type_id = 4021;

            public const int Applicant_Category_id = 4023;
            public const string regular_application_category = "REGLR";
            public const string appeal_application_category = "APPEL";
            public const string appeal_application_category_Period = "PERIOD";
            public const string Extension_application_catory = "EXTEN";

            public const int Check_List_type_id = 4021;
            public const int Check_List_For_id = 4023;

            public const int rejection_reason_id = 4024;
            public const string other_reject_reason_value = "OTHER";
            public const string section_reject_reason_value = "ACPIS";

            public const int document_status_id = 4025;
            public const int recommended_for_id = 4026;
            public const string approved_recommended_for_value = "APPRV";
            public const string rejected_recommended_for_value = "REJEC";
            public const string cancelled_recommendation_for_value = "CANCL";
            public const string pcc_not_clear = "PCCNC";
            public const string medical_certificate_not_clear = "MCINC";
            public const string primary_applicant_in_controversial_list = "PAACL";

            public const string isBlacklistMetadataName = "IsBlacklist";
            public const string status_flow_metadata_name = "statusflow";
            public const string investor_status_flow_metadata_name = "investorstatusflow";
            public const string appeal_status_flow_metadata_name = "appealstatusflow";
            public const string appeal_status_flow2_metadata_name = "appealstatusflow2";


            public const int Purpose_of_application_id = 4028;
            public const int Duration_id = 4029;
            public const int remuneration_Currency_id = 4030;
            public const int Currency_id = 4030;
            public const int Benifit_id = 4031;
            public const int permit_application_group_config_id = 4032;
            public const string work_permit_group_config_const = "WPGRC";
            public const string Visitors_visa_permit_group_config_const = "VGRPC";
            public const string Study_permit_group_config_const = "STPER";
            public const string Citizenship_group_config_const = "CITSN";
            public const string exemption_permit_group_config_const = "EXMGC";
            public const string PIUplift_group_config_const = "PICOG";
            public const int Remuneration_Period_id = 4040;

            public const int permit_validity_type_id = 4034;
            public const string date_range_permit_validity_type_value = "DATRN";
            public const string until_date_permit_validity_type_value = "UNTDT";
            public const string fixed_period_permit_validity_type_value = "FIXPR";

            public const int permit_status_id = 4033;
            public const int exemption_application_status_id = 7011;
            public const string permit_status_value = "INPRG";

            public const int Type_Of_Business_id = 4035;
            public const int Nature_Of_Business_id = 4036;
            public const int document_rejection_reason_id = 4038;
            public const int onhold_reason_id = 4037;
            public const int Payment_Status = 4039;


            public const int PermitApplicationConfigIDForDMS = 1001;
            public const string PermitApplicationConfigValueforDMS = "PRTAP";
            public const string ISExistingPermitValidation = "ISExistingPermitValidation";
            public const string IsNewTypeValidation = "IsNewTypeValidation";
            public const string ActiveStatusForpermit = "ACTVE";
            public const string RejectedStatusForpermit = "REJTD";
            public const string InActiveStatusForpermit = "INACT";
            public const string InProgressStatusForpermit = "INPRG";
            public const int Qualification_id = 4041;
            public const int Experience_id = 4042;
            public const string residence_permit_for_dependent_value = "RESPR";
            public const string DependentchildMaximumAge = "DependentChildMaxAge";
            public const string IsIBMSreNoGenerated = "IsIBMSreNoGenerated";
            public const string exemption_for_dependent_value = "EXPTY";
            public const string IsIBMSPermitValidationRequired = "IsIBMSPermitValidationRequired";
            public const string IsIBMSPermitValidationRequiredForpiuplift = "IsIBMSPermitValidationRequiredForpiuplift";

            public const string IsIBMSPermitValidationRequiredForImmigrationSerarch = "IsIBMSPermitValidationRequiredForImmigrationSerarch";

            public const string ReissuanceofCitizenship = "CITRE";
            public const string RenunciationofCitizenship = "CITRU";






            public const int Experience_Type_id = 4056;
            public const string required_exp_value = "REQRE";
            public const string applicant_exp_value = "APPLI";


            public const int Qualification_Type_id = 4057;
            public const string required_qua_value = "REQRE";
            public const string applicant_qua_value = "APPLI";


            public const int remark_id = 4062;
            public const string other_remark_type = "OTHER";
            public const string investor_new_remark_type = "AF3G1";
            public const string extension_given_after_new_passport_remark_type = "EPINP";
            public const string no_further_extension_remark_type = "NFEGA";

            public const int StudyPermitInstituteType = 4064;
            public const int studyPermitInstitutionName = 4065;

            public const int StudyPermitSecondarySchoolType = 4072;

            public const int StudyPermitSponsershiptype = 4073;

            public const int StudyPermitSponsershipsType = 4066;
            public const string Resident_permit_group_config_const = "RPGCG";

            public const int citizenship_rejection_reason_id = 4091;

            public const int ImmigrationSearchExemptionByDescentTypes = 4092;
            public const int Load_permit_category_for_report_id = 4095;

            public const int AppealApplicationSubmissionflagaccess = 4096;
            public const string AppealApplicationSubmissionflag  = "APLSU";
            public const string AppealApplicationSubmissionflagmetadata = "AppealSubmissionflagaccess";


            public const string AppealFlowDDLstatus = "AppealFlowDDLstatus";
            public const string AppealFlowJuniorOfficerDDLstatus = "AppealFlowJuniorOfficerDDLstatus";
            public const string CitizenshipMinisterReviewForNaturalization = "CitizenshipMinisterReviewForNaturalization";
            public const string CitizenshipMinisterReview = "CitizenshipMinisterReview";
            public const string CitizenshipMinisterReviewForRenenciation = "CitizenshipMinisterReviewForRenenciation";
            public const string CitizenshipPSReview = "CitizenshipPSReview";
            public const string CitizenshipRessignForDirectorReview = "CitizenshipRessignForDirectorReview";
            public const string CitizenshipManagerReview = "CitizenshipManagerReview";
            public const string CitizenshipManagerReviewForNaturalization = "CitizenshipManagerReviewForNaturalization";
            public const string CitizenshipManagerReviewSeniorOfficerReview = "CitizenshipManagerReviewSeniorOfficerReview";
            public const string CitizenshipVerificaionReview = "CitizenshipVerificaionReview";

            public const int CitizenshipteamApprovalEmailID = 4098;
            public const string CitizenshipteamApprovalEmailValue = "CITEM";
            public const string CitzenshipApprovalEmail = "CitzenshipApprovalEmail";
            public const string CitzenshipApprovalCCEmail = "CitzenshipApprovalCCEmail";
            public static class PI_Uplift
            {
                public const int permit_category_id = 4087;
                public const string work_permit_category = "WRKPI";
                public const string Investor_permit_category = "INVPI";
                public const string Visitors_Visa_category = "VISPI";
                public const string Study_permit_category = "STUPI";
                public const string resident_permit_category = "RESPI";
                public const string exemption_category = "EXPPI";


                public const string ToapplyforStudentPermit = "STDEP";
                public const string ToapplyasaCoExtensiveresidenttoanimmediatefamily = "COEGT";
                public const string SpecialPurposeResidentonMedicalGrounds = "STMDG";
                public const string SpecialPurposeResidentaccompanyingsomeonewhoonSpecial = "STUSL";
                public const string VisitorpermitforHolidaypurpose = "VIHOL";
                public const string VisitorpermitasaShipCrewMember = "CROMD";
                public const string ResearchPermit = "STURM";
                public const string InternshipPermit= "STUIP";
                public const string AccompanyingmemberfortheSpecialpurposetoresideonmedicalgrounds = "ACEMG";
                public const string OTHER = "OTHER";
                public const string ResidentYatchee = "YETCH";
                public const string ResidentonAssuredIncome = "ASSUR";

                public const int ComplianceteamConfigurationId = 4097;
                public const string ComplianceteamConfigurationValue = "COMPN";
                public const string ComplianceTeamEmailID = "ComplianceTeamEmailID";
                public const string NoOfDayAterRejectedtobeNotify = "NoOfDayAterRejectedtobeNotify";

                public const string BorderMailForCC = "imm-border@govnet.gov.fj";

            }

            public static class Immigration_Search
            {
                public const string PersonalTravelHistory = "ISPER";
                public const string TravelBanInquiries = "ISTRV";
                public const string PassportDetails = "ISPAS";
                public const string PermitHistory = "ISHIS";
                public const string PermitLetterAmendment = "ISLET";
                public const string Others = "OTHER";
                public const string ConfirmationofFijiCitizenship = "CONFJ";
                public const string CalculationforPeriodofResidence = "CALRE";
                public const string SpouseofFijiCitizenCalculation = "SPCTZ";
                public const string ChildofFijiCitizenabove18LateRegistration = "CHFHC";
                public const string Naturalization = "IMNAT";
                public const string RenewalOfIndianPassport = "RENIN";
                public const string CCNFijiCitizenshipCertificateNumber = "CCNUM";
                public const string ExemptionbyDescent = "EXDES";
                public const string DirectQualifyforFijiCitizenshipDQ = "DIRQL";
                public const string ChildrenBorninFiji = "CHBOR";
                public const string NoObjectionLetter = "NOOBJ";
                public const string ConfirmationofDualCitizenship = "CONDU";
                public const string OCIOverseasCitizenofIndia = "OCUIM";

            }
        }


        public static class VisitorsVisaApplication
        {
            public const int VisitorsVisaEntryType = 4050;
            public const string SingleEntry = "SINET";
            public const string MultipleEntry = "MULET";

            public const int VisitorsVisaType = 4051;
            public const string VisitingFriendsorRelatives = "VISFR";
            public const string Tourist = "TOURS";
            public const string AccompanyingFamilymemberonaBusinessTrip = "ACCFM";
            public const string CrewmemberofaShippingVesselorYacht = "CREWM";

            public const int VisitorsHolidayVisaSubType = 4052;
            public const string SelfSponsoredbyanAccompanyingFamilyMember = "SELFS";
            public const string SponsoredbyFamilyRelativeorFriendinFiji = "SPONF";

            public const int natureofvisitorsvisagroup = 4053;
            public const string BusinessAppointmentMeeting = "BUSMT";
            public const string ConventionEducation = "CONEV";
            public const string Investment = "INVES";

            public const int ResultofPreviousAppliedVisitorVisa = 4054;
            public const string Granted = "GRANT";
            public const string Refused = "REFUS";

            public const int ReasonsforVisitorVisaPermitExtension = 4055;
            public const int VisitorVisaPermitExtensionFinancialSupport = 4056;
            public const int VisitorVisaExtensionFinancialSupporttype = 4057;


            public const int VisitorsVisaContactRelationship = 4059;
            public const int EmployerType = 4058;

            public const string permitValidPeriod = "PermitVaildPeriod";
            public const string MaximumPermitDays = "MaximumPermitDays";

            public const int Staytypeinfiji = 4063;
            public const int VisitorsVisaBussinessDaysConfiguration = 4067;

            public const int VisitorsVisaTransitDuration = 4068;
        }


        public static class WorkPermitSteps
        {
            public static class OneYearOrLess
            {
                public const string step_no_1_1 = "1.1";
                public const string step_no_1_2 = "1.2";
                public const string step_no_1_3 = "1.3";
                public const string step_no_2 = "2";
                public const string step_no_3 = "3";
                public const string step_no_4 = "4";
                public const string step_no_5 = "5";
                public const string step_no_6 = "6";
                public const string step_no_7 = "7";
                public const string step_no_8 = "8";

                public const string PrimryApplicant = "PRAPP";
                public const string PassportrDetail = "PRPAS";
                public const string PRrimaryApplicantAddressDetail = "PRADR";
                public const string prmianryApplicantQuestions = "PRQUE";
                public const string ApplcatoinEmployer = "APEMP";
                public const string EmployeeContract = "EMPCN";
                public const string OverSeasEmployer = "OVRSE";
            }
        }
        public static class ExemptionSteps
        {
            public static class steps
            {
                public const string step_no_1_1 = "1.1";
                public const string step_no_1_2 = "1.2";
                public const string step_no_1_3 = "1.3";
                public const string step_no_2 = "2";
                public const string step_no_3 = "3";
                public const string step_no_4 = "4";
                public const string step_no_5 = "5";
                public const string step_no_6 = "6";
                public const string step_no_7 = "7";
                public const string step_no_8 = "8";

                public const string PrimryApplicant = "PRAPP";
                public const string PassportrDetail = "PRPAS";
                public const string PRrimaryApplicantAddressDetail = "PRADR";
                public const string GuardianDetails = "PRGUD";
                public const string ImmediateFamilyMember = "PRIFM";
                public const string FamilyMemberDetail = "PRFMD";
                public const string AuthorizedReceiptInformation = "PRARI";
                public const string Employementdetail = "PREMD";
                public const string ExemptedDetail = "PREXD";
                public const string AssistancePerson = "PRAPI";
                public const string AdditionalInfo = "PRADI";
                public const string current_permit = "PAECR";

            }
        }


        public static class InvestorPermitSteps
        {
            public const string step_no_1_1 = "1.1";
            public const string step_no_1_2 = "1.2";
            public const string step_no_1_3 = "1.3";
            public const string step_no_2 = "2";
            public const string step_no_3 = "3";
            public const string step_no_4 = "4";
            public const string step_no_5 = "5";
            public const string step_no_6 = "6";
            public const string step_no_7 = "7";
            public const string step_no_8 = "8";

            public const string PrimryApplicant = "PRAPP";
            public const string PassportrDetail = "PRPAS";
            public const string PRrimaryApplicantAddressDetail = "PRADR";
            public const string prmianryApplicantQuestions = "PRQUE";
            public const string ApplcatoinEmployer = "APEMP";
            public const string EmployeeContract = "EMPCN";
            public const string OverSeasEmployer = "OVRSE";
        }

        public static class VisitorsVisaPermitSteps
        {
            public const string PrimryApplicant = "PRAPP";
            public const string PassportrDetail = "PRPAS";
            public const string ApplicantOccupationDetails = "PRADR";
            public const string ApplicantDependentsDetails = "DEPEN";
            public const string StayDetailsInfiji = "APEMP";
            public const string PrimaryApplicantTravelDetails = "EMPCN";
            public const string PrimaryApplicantContactMemberinFiji = "OVRSE";

            public const string PrimaryApplicantAddressinFiji = "ADDRS";
            public const string ExtensionPermitDetails = "ENTPD";
            public const string ExtensionFinancialDetails = "EXTFD";

            public const string AdditionalInfo = "PRADD";
            public const string requiredInfo = "REQIF";
            public const string MedicalDetails = "MEDCL";

        }

        public static class StudyPermitSteps
        {
            public const string PrimryApplicant = "PRAPP";
            public const string PassportrDetail = "PRPAS";
            public const string ApplicantAddressDetails = "PRADR";
            public const string ApplicantDependentsDetails = "DEPEN";
            public const string institutionDetails = "APEMP";
            public const string RearchDetails = "EMPCN";
            public const string InternshipDetails = "OVRSE";
            public const string AdditionalDetails = "PRADD";
            public const string PIDocumentDetails = "PIDOC";
        }
        public static class ResidentPermitSteps
        {
            public const string PrimryApplicant = "PRAPP";
            public const string PassportrDetail = "PRPAS";
            public const string ApplicantAddressDetails = "PRADR";
            public const string ApplicantDependentsDetails = "DEPEN";
            public const string institutionDetails = "APEMP";
            public const string RearchDetails = "EMPCN";
            public const string InternshipDetails = "OVRSE";
            public const string AdditionalDetails = "PRADD";
            public const string requiredInfo = "REQIF";
            public const string ApplicantAssuredIncomeDetails = "ASSIC";
            public const string ApplicantSpecialPurposeDetails = "SPDEL";
        }

        public static class CitizenshipSteps
        {
            public const string parentsholdingfijiDetails = "PRAFJ";
            public const string AuthorizedRecipientsInformation = "ATHUR";
            public const string AssistanceDetails = "ASSDT";
            public const string ForeignChildAdopted = "FRECH";
            public const string ApplicantspreviousFijiCitizenship = "PREVI";
            public const string ReferenceDetails = "REFER";
            public const string MarriageAndEntryIntoFijiDetails = "MARRI";
            public const string CitizenshipByNaturalization = "NATUR";
            public const string ApplicantParentsBecomingFijiCitizenDetails = "BEFIJ";
            public const string ApplicantRenunciationDetails = "RENUN";
            public const string LoosePossessionOfCertificateDetails = "LOSDT";
            public const string CitizenshipCollectionDetails = "CITCL";
            public const string PrimaryApplicant = "PRIYT";
            public const string CitizenshipbyRegistration = "CITRG";
        }

        public static class MandatoryValidationName
        {
            public const string preferred_title_name = "Preferred Title";
            public const string other_title_name = "Other Title";
            public const string given_name_name = "Given Name(s)";
            public const string sur_name_name = "Surname";
            public const string gender_name = "Gender";
            public const string date_of_birth_name = "Date of Birth";
            public const string nationality_name = "Nationality";
            public const string other_nationality_name = "Other Nationality";
            public const string martial_status_name = "Martial Status";
            public const string date_of_entry_name = "Date of Entry";
            public const string port_of_entry_name = "Port of Entry";
            public const string type_of_permit_name = "Type of Permit";
            public const string date_of_expiry_name = "Date of Expiry";
            public const string passport_number_name = "Passport Number";
            public const string place_of_issue_name = "Place of Issue";
            public const string date_of_issue_name = "Date of Issue";
            public const string country_of_passport_name = "Country of Passport";
            public const string other_country_of_passport_name = "Other Country";
            public const string from_date_name = "From Date";
            public const string to_date_name = "To Date";
            public const string date_of_criminal_offence_name = "Date of Criminal Offence";
            public const string sentence_name = "Sentence";
            public const string offence_name = "Offence";
            public const string relationship_name = "Relationship";
            public const string position_of_employee_name = "Position of Employee";
            public const string duties_of_employee_name = "Duties of Position";
            public const string experience_needed_for_position_name = "Experience needed for Position";
            public const string qualificaton_needed_for_position_name = "Qualification needed for Position";
            public const string primary_applicant_qualification_name = "Applicant Qualification";
            public const string reason_why_local_applicants_not_suitable_name = "Reason why this position can't be filled by Fiji Citizens";
            public const string reason_why_position_cannot_filled_by_local_name = "Reason why local applicant's is not suitable";
            public const string training_plan_for_local_applicants_name = "Training plan for local person";
            public const string newspaper_name_name = "Newspaper Name";
            public const string result_name = "Result";
            public const string number_of_applicants_name = "Number of Applicants";
            public const string email_id_name = "Email Id";
            public const string contact_no_name = "Contact Number";
            public const string date_of_arrival_in_fiji = "Date of arrival in Fiji";
            public const string date_of_departure = "Date of departure";
            public const string reason_of_extension_value = "Reason of Visitors Visa extension";
            public const string destination_country_after_leaving_fiji_value = "destination country after leaving fiji";
            public const string expiration_date_of_flight_ticket = "Expiration date of flight ticket";
            public const string financial_datails = "Financial datails";
            public const string is_support_by_someone = "Is Support by Someone";
            public const string full_name = "full_name";
            public const string Place_of_birth = "Place of Birth ";
        }

        public static class SP_Name
        {
            public const string APP_SP_ValidateCommonWorkPermitApplicationPrimaryApplicantDetailSave = "APP_SP_ValidateCommonWorkPermitApplicationPrimaryApplicantDetailSave";
            public const string APP_SP_LoadAllDocumentsBasedOnReferenceType = "APP_SP_LoadAllDocumentsBasedOnReferenceType";

            public const string RefNo_SP = "APP_SP_GeneratePermitApplicationRefNo";
            public const string Permit_RefNo_SP = "APP_SP_GeneratePermitRefNo";
            public const string Dependent_Permit_RefNo_SP = "APP_SP_GenerateDependentPermitRefNo";
            public const string RefNoVisitorsVisa_SP = "APP_SP_GenerateVisitorsVisaApplicationRefNo";
            public const string PermitVisitorsVisa_RefNo_SP = "APP_SP_GenerateVisitorsVisaPermitRefNo";
            public const string GenerateStudyPermitApplicationRefNo = "APP_SP_GenerateStudyPermitApplicationRefNo";
            public const string GenerateExemptionApplicationRefNo = "APP_SP_GenerateExemptionApplicationRefNo";
            public const string GenerateResidentPermitApplicationRefNo = "APP_SP_GenerateResidentPermitApplicationRefNo";
            public const string APP_SP_ValidateCommonInvestorPermitApplicationPrimaryApplicantDetailSave = "APP_SP_ValidateCommonInvestorPermitApplicationPrimaryApplicantDetailSave";
            public const string APP_SP_GenerateCitizenshipApplicationRefNo = "APP_SP_GenerateCitizenshipApplicationRefNo";
            public const string APP_SP_GeneratePIUpliftApplicationRefNo = "APP_SP_GeneratePIUpliftApplicationRefNo";

            public const string APP_SP_LoadAllPermitApplicationChilds = "APP_SP_LoadAllPermitApplicationChilds";
            public const string APP_SP_GetPermitApplicationIdByPrimaryApplicantId = "APP_SP_GetPermitApplicationIdByPrimaryApplicantId";
            public const string APP_SP_GetInvesterPermitApplicationIdByPrimaryApplicantId = "APP_SP_GetInvestorPermitApplicationIdByPrimaryApplicantId";
            public const string APP_SP_LoadAllWorkPermitApplicationDocumentsDetails = "APP_SP_LoadAllWorkPermitApplicationDocumentsDetails";
            public const string APP_SP_SaveWorkPermitApplicationDocumentsDetailRejectionReason = "APP_SP_SaveWorkPermitApplicationDocumentsDetailRejectionReason";
            public const string APP_SP_SaveInvestorPermitApplicationDocumentsDetailRejectionReason = "APP_SP_SaveInvestorPermitApplicationDocumentsDetailRejectionReason";
            public const string APP_SP_LoadAllInvestorPermitApplicationDocumentsDetails = "APP_SP_LoadAllInvestorPermitApplicationDocumentsDetails";
            public const string APP_SP_LoadAllPermitApplicationRecommendationCustomerResponseDocumentDetails = "APP_SP_LoadAllPermitApplicationRecommendationCustomerResponseDocumentDetails";
            public const string APP_SP_SavePermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = "APP_SP_SavePermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason";
            public const string App_Sp_LoadInProgressPermitApplicationForReport = "App_Sp_LoadInProgressPermitApplicationForReport";
            public const string APP_SP_SetIsPaymentFlag = "APP_SP_SetIsPaymentFlag";
            public const string APP_SP_UpdatePermitTableWhenPermitDetailsEditedinInternal = "APP_SP_UpdatePermitTableWhenPermitDetailsEditedinInternal";
            public const string APP_SP_UpdateExemptionTableWhenExemptionDetailsEditedinInternal = "APP_SP_UpdateExemptionTableWhenExemptionDetailsEditedinInternal";
            public const string APP_SP_UpdateExemptionTableWhenExemptionDetailsEditedinInternal2 = "APP_SP_UpdateExemptionTableWhenExemptionDetailsEditedinInternal2";
            public const string APP_SP_SaveVisitorsVisaApplicationDocumentsDetailRejectionReason = "APP_SP_SaveVisitorsVisaApplicationDocumentsDetailRejectionReason";
            public const string APP_SP_LoadAllVisitorsVisaApplicationDocumentsDetails = "APP_SP_LoadAllVisitorsVisaApplicationDocumentsDetails";
            public const string APP_SP_GetPermitApplicationIdByPrimaryApplicantIdForDependent = "APP_SP_GetPermitApplicationIdByPrimaryApplicantIdForDependent";
            public const string APP_SP_SaveStudyPermitApplicationDocumentsDetailRejectionReason = "APP_SP_SaveStudyPermitApplicationDocumentsDetailRejectionReason";
            public const string APP_SP_LoadAllStudyPermitApplicationDocumentsDetails = "APP_SP_LoadAllStudyPermitApplicationDocumentsDetails";
            public const string APP_SP_GetPermitApplicationIdByPrimaryApplicantIdForDependentForStudyPermit = "APP_SP_GetPermitApplicationIdByPrimaryApplicantIdForDependentForStudyPermit";
            public const string APP_SP_SaveresidentPermitApplicationDocumentsDetailRejectionReason = "APP_SP_SaveresidentPermitApplicationDocumentsDetailRejectionReason";
            public const string APP_SP_LoadAllresidentPermitApplicationDocumentsDetails = "APP_SP_LoadAllresidentPermitApplicationDocumentsDetails";
            public const string APP_SP_LoadResidentPermitApplicationPrimaryApplicantDetails = "APP_SP_LoadResidentPermitApplicationPrimaryApplicantDetails";
            public const string APP_SP_LoadAllcitizenshipApplicationDocumentsDetails = "APP_SP_LoadAllcitizenshipApplicationDocumentsDetails";
            public const string APP_SP_SaveExemptionApplicationDocumentsDetailRejectionReason = "APP_SP_SaveExemptionApplicationDocumentsDetailRejectionReason";
            public const string APP_SP_LoadAllExemptionApplicationDocumentsDetails = "APP_SP_LoadAllExemptionApplicationDocumentsDetails";
            public const string APP_SP_SaveCitizenshipApplicationDocumentsDetailRejectionReason = "APP_SP_SaveCitizenshipApplicationDocumentsDetailRejectionReason";
            public const string APP_SP_LoadAllPIUpliftApplicationDocumentsDetails = "APP_SP_LoadAllPIUpliftApplicationDocumentsDetails";
            public const string APP_SP_SavePIUpliftApplicationDocumentsDetailRejectionReason = "APP_SP_SavePIUpliftApplicationDocumentsDetailRejectionReason";
            public const string APP_SP_SaveImmigrationSearchApplicationDocumentsDetailRejectionReason = "APP_SP_SaveImmigrationSearchApplicationDocumentsDetailRejectionReason";

        }

        public static class Proof_Document
        {
            public const string Proof_Document_Metadataname = "IS_FOR_PROOF";
            public const string Document_for_LocalPerson_Proof = "PERPF";
        }
        public static class ExcelConstants
        {
            // app in progress weekly report
            public static List<string> APP_IN_PROGRESS_WEEKLY_REPORT_COLUMNS = new List<string>()
                    { "Application No","Application Type","Employer Name","Applicant Name","Applied Date","Assigned Date",
                        "Total No Of Days From Applied Date","Total No Of Days From Assigned Date"};

            public const string APP_IN_PROGRESS_WEEKLY_REPORT_NAME = "Officer Task Report";
            public const string APP_IN_PROGRESS_WEEKLY_REPORT_PATH = "Officer Task Report";
        }

        public static class Document_Tooltip
        {
            public const string Document_Tooltip_Metadataname = "TOOL_TIP";
        }
        public static class Permit
        {
            public static class Permit_Change_Request
            {
                public const int PERMIT_CHANGE_REQUEST_ID = 4060;
                public const string PERMIT_CHANGE_REQUEST_PENDING = "PENDG";
                public const string PERMIT_CHANGE_REQUEST_APPLIED = "APPLD";

                
                public const string PERMIT_CHANGE_REQUEST_OFFICER_CONST = "PEGRC";
                public const string PERMIT_CHANGE_REQUEST_OFFICER_META = "PermitChangeRequestOfficer";
                public const string PERMIT_CHANGE_REQUEST_MANAGER_META = "PermitChangeRequestManager";
                public const string PERMIT_CHANGE_REQUEST_PS_META = "PermitChangeRequestPS";
                public const string PERMIT_CHANGE_REQUEST_DIRECTOR_META = "PermitChangeRequestDirector";
                public const string PERMIT_CHANGE_REQUEST_MINISTER_META = "PermitChangeRequestMinister";

                public const string Y = "Y";
                public const string N = "N";
            }

            public static class PermitSearch
            {
                public const string PERMIT_NO = "permit_no";
                public const string PERMIT_APP_NO = "permit_app_no";
                public const string APPLICANT_NAME = "applicant_name";
                public const string PERMIT_TYPE = "permit_type";
                public const string START_DATE = "start_date";
                public const string PAYMENT_DATE = "payment_date";
                public const string PERMIT_STATUS = "permit_status";
            }
        }

        //Exemption
        public static class Exemption
        {
            public const string fiji = "FJI";
            public const int workingdays = 21;
            public const string marital_status = "NEMAR";

            public static class ExemptionSearch
            {
                public const string IBMS_EXEMPTION_NO = "ibms_exemption_ref_no";
                public const string PERMIT_APP_NO = "permit_application_no";
                public const string APPLICANT_NAME = "applicant_name";
                public const string EXEMPTION_TYPE = "exemption_type";
                public const string START_DATE = "start_date";
                public const string PAYMENT_DATE = "payment_date";
                public const string EXEMPTION_STATUS = "exemption_status";
            }
            public static class Exemption_Change_Request
            {
                public const int EXEMPTION_CHANGE_REQUEST_ID = 4060;
                public const string EXEMPTION_CHANGE_REQUEST_PENDING = "PENDG";
                public const string EXEMPTION_CHANGE_REQUEST_APPLIED = "APPLD";


                public const string EXEMPTION_CHANGE_REQUEST_OFFICER_CONST = "PEGRC";
                public const string EXEMPTION_CHANGE_REQUEST_OFFICER_META = "PermitChangeRequestOfficer";
                public const string EXEMPTION_CHANGE_REQUEST_MANAGER_META = "PermitChangeRequestManager";
                public const string EXEMPTION_CHANGE_REQUEST_PS_META = "ExemptionChangeRequestPS";
                public const string EXEMPTION_CHANGE_REQUEST_DIRECTOR_META = "ExemptionChangeRequestDirector";
                public const string EXEMPTION_CHANGE_REQUEST_MINISTER_META = "ExemptionChangeRequestMinister";

                public const string Y = "Y";
                public const string N = "N";
            }
           
        }        
        public static class ResidentPermit
        {
            public const int Special_purpose = 4070;
            public const int Purpose_Reside_Relationship = 4059;
            public const int LegalstatusType = 4071;

        }

        public static class Citizenship
        {
            public const int TypeofAssistancetocompleteapplication = 4080;
            //public const int TypeofAssistancetocompleteapplication = 4073;
            public const int FormerCitizenthrough = 4074;
            public const int Proofofpreviouscitizenship = 4075;
            public const int LanguageKnowledge = 4076;
            public const int CitizenshipAgeType = 4077;
            public const int CitizenshipSubtype = 4078;
            public const int Typeofcitizemshiploose = 4079;
            public const int citizemshipAuthorizedPerson = 4081;
            public const int InterviewScheduleSlotPicker = 4082;


        }

        public static class PI_Uplift
        {
            public const int ReasonforapplyingPIUplift = 4085;
            public const int PermitCategoryPI = 4086;
            public const int PIUpliftPermitCategory = 4087;
            public const int PIUpliftcurrentlocation = 4088;
            public const int PIUpliftPurpose = 4089;
        }

        public static class ImmigrationSearch
        {
            public const int ImmigrationSearchType = 4090;
            public const int ImmigrationSearchExemption = 4093;
            public const int Sourceofacqurianceoffijicitizenship = 4094;
        }

        public static class PermitStatus
        {
            public const string Activestatus = "10";
            public const string MALE = "MALE";
            public const string FEMALE = "FEMAL";


        }
        public static class PermitTypess
        {
            public const string Work_Permit = "WP";
            public const string Visitor_permit = "VP";
        }
        public static class PpolicePortal
        {
            public const string AuthorizedLogionUserMetadataName = "AuthorizedLoginOfficerForPolicePortal";
            public const int AuthorizedLogionUserGroupId = 5502;
            public const string AuthorizedLogionUserGroupConst = "PPLOH";

        }
        public class GroupConstants
        {
            public const string Minister_Designation_Value = "MINTR";
        }
    }
}
