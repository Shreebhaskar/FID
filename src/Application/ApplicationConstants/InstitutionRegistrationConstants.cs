using System;
using System.Security.Cryptography.X509Certificates;

namespace ApplicationConstants
{
    public static class InstitutionRegistrationConstants
    {
        public static class InstitutionRegistrationsearch
        {
            public const string REGISTRATION_REF_NO = "registrationRefNo";
            public const string ORGANIZATION_NAME = "organizationName";
            public const string ORGANIZATION_TYPE_VALUE = "organizationTypeValue";
            public const string INDUSTRY_TYPE_VALUE = "industry_type_value";
            public const string EMAIL_ID = "emailId";
            public const string CONTACT_NUMBER = "contactMailId";
            public const string STATUS_VALUE = "statusValue";
            public const string APPROVED_DATE = "approvedDate";
            public const string CONTACT_FIRST_NAME = "contact_first_name";
            public const string CONTACT_SUR_NAME = "contact_sur_name";
            public const string CONTACT_MAIL_ID = "contact_mail_id";
        }
        public static class ApplicationGroups
        {
            public const string InstitutionRegistrationGroup = "statusflow";
            public const string Constant = "MEMGR";
            public const string Group_Configuration_Constant = "MEMGR";
            public const string ApplicationGroups_MetadataName = "ApplicationGroups";

            public const string InstitutionRegistrationVerificationGrp = "Senior Immigration Officer";
            public const string InstitutionRegistrationApprovalGrp = "FID Manager";
            public const string InstitutionRegistrationViewGrp = "InstitutionRegistrationViewGroup";
        }
        public static class Workflow_Configuration
        {
            public const int Config_Id = 1000;
            public const string Constant = "INSRE";
            public const string Workflow_Template_MetadataName = "WorkflowTemplateGuid";
        }
        public static class InstitutionRegistration
        {
            public const int organization_type_id = 6501;
            public const int industry_type_id = 6502;
            public const int status_id = 6503;
            public const int checklist_type_id = 6505;
            public const int document_type_id = 6511;
            public const int search_status_id = 6506;
            public const int document_rejection_reason_id = 6512;
            public const int notes_rejection_reason_id = 6513;
            public const int contact_permit_type = 6514;
            public const int institution_type = 4065;

            public const string admin_contact_type = "ADMIN";

        }
        public static class ApplicationStatus
        {
            public const int Status_Id = 6503;
            public const string Pending_Submission = "PEREG";
            public const string Pending_Verification = "PEVER";
            public const string Pending_Approval = "PEAPP";
            public const string Approved = "APPRV";
            public const string Rejected = "REJEC";
            public const string recommond_for_refusal = "REFRE";


            public const string Group_MetaData_Name = "Group";
            public const string AssignedTo_MetaData_Name = "AssignedTo";
        }
        public static class IndustryTypeConstatnt
        {
            public const string Other_Industry = "OTHER";
        }

        public static class OrganizationTypeConstatnt
        {
            public const string Charitable_Trust = "CHATR";
            public const string Religious_Body = "REGBD";
            public const string Non_Profil = "NONPR";
            public const string Internation = "INTAL";
            public const string Regional = "REGAL";
        }

        public static class ReferenceNoConst
        {
            public const int RefNo_Config_ID = 6510;
            public const string RefNo_Config_Constatnt = "INRRF";
            public const string RefNo_Config_MetaData = "InstitutionRegRefNo";
        }
        public static class SP
        {
            public const string RefNo_SP = "APP_SP_GenerateInstitutionRegistrationRefNo";
            public const string APP_SP_SaveInstitutionRegistrationDocumentRejectionReason = "APP_SP_SaveInstitutionRegistrationDocumentRejectionReason";
            public const string APP_SP_LoadAllInstitutionRegistrationDocuments = "APP_SP_LoadAllInstitutionRegistrationDocuments";
            public const string APP_SP_SaveInstitutionRegistrationNotesRejectionReasons = "APP_SP_SaveInstitutionRegistrationNotesRejectionReasons";
        }
        public static class Contacts
        {
            public const string Primary_Contact_Description = "Primary Contact";
        }

        public static class MessageConstants 
        {
            public const long FromMessage_no = 2001;
            public const long ToMessage_no = 2500;
        }

    }

    public static class InstitutionConstants
    {

        public static class ReferenceNoConst
        {
            public const int RefNo_Config_ID = 6510;
            public const string RefNo_Config_Constatnt = "INSRF";
            public const string RefNo_Config_MetaData = "InstitutionRefNo";
        }
        public static class Institution
        {
            public const int organization_type_id = 6501;
            public const int industry_type_id = 6502;
            public const int search_status_id = 6506;
            public const int active_inactive_status_id = 6507;
            public const int contact_type_id = 6508;

            public const int two_fa_mode_id = 1009;
            public const string two_fa_mode_email = "MAIL";
            public const string two_fa_mode_sms = "SMS";
            public const string two_fa_mode_both = "BOTH";

            public const int document_type_id = 6511;
            public const int student_permit_ststus = 6515;

        }

        public static class InstitutionSP
        {
            public const string APP_INT_SP_GetAllChildsOfInstitution = "APP_INT_SP_GetAllChildsOfInstitution";
            public const string APP_SP_ValidateInstitutionAgentLinkSave = "APP_SP_ValidateInstitutionAgentLinkSave";
            public const string APP_SP_GenerateInstitutionRefNo = "APP_SP_GenerateInstitutionRefNo";
        }

        public static class InstitutionStatus
        {
            public const string active_status_value = "ACTIV";
            public const string inactive_status_value = "INACT";

        }
    } 

}
