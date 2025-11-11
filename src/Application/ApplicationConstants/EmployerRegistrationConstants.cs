using System;
using System.Security.Cryptography.X509Certificates;

namespace ApplicationConstants
{
    public static class EmployerRegistrationConstants
    {
        public static class EmployerRegistrationsearch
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
            public const string EmployerRegistrationGroup = "statusflow";
            public const string Constant = "MEMGR";
            public const string Group_Configuration_Constant = "MEMGR";
            public const string ApplicationGroups_MetadataName = "ApplicationGroups";

            public const string EmployerRegistrationVerificationGrp = "Senior Immigration Officer";
            public const string EmployerRegistrationApprovalGrp = "FID Manager";
            public const string EmployerRegistrationViewGrp = "EmployerRegistrationViewGroup";
        }
        public static class Workflow_Configuration
        {
            public const int Config_Id = 1000;
            public const string Constant = "EMPRE";
            public const string Workflow_Template_MetadataName = "WorkflowTemplateGuid";
        }
        public static class EmployerRegistration
        {
            public const int organization_type_id = 2001;
            public const int industry_type_id = 2002;
            public const int status_id = 2003;
            public const int checklist_type_id = 2005;
            public const int document_type_id = 2011;
            public const int search_status_id = 2006;
            public const int document_rejection_reason_id = 2012;
            public const int notes_rejection_reason_id = 2013;

            public const string admin_contact_type = "ADMIN";

        }
        public static class ApplicationStatus
        {
            public const int Status_Id = 2003;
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
            public const int RefNo_Config_ID = 2010;
            public const string RefNo_Config_Constatnt = "EMRRF";
            public const string RefNo_Config_MetaData = "EmployerRegRefNo";
        }
        public static class SP
        {
            public const string RefNo_SP = "APP_SP_GenerateEmployerRegistrationRefNo";
            public const string APP_SP_SaveEmployerRegistrationDocumentRejectionReason = "APP_SP_SaveEmployerRegistrationDocumentRejectionReason";
            public const string APP_SP_LoadAllEmployerRegistrationDocuments = "APP_SP_LoadAllEmployerRegistrationDocuments";
            public const string APP_SP_SaveEmployerRegistrationNotesRejectionReasons = "APP_SP_SaveEmployerRegistrationNotesRejectionReasons";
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

    public static class EmployerConstants
    {

        public static class ReferenceNoConst
        {
            public const int RefNo_Config_ID = 2010;
            public const string RefNo_Config_Constatnt = "EMPRF";
            public const string RefNo_Config_MetaData = "EmployerRefNo";
        }
        public static class Employer
        {
            public const int organization_type_id = 2001;
            public const int industry_type_id = 2002;
            public const int search_status_id = 2006;
            public const int active_inactive_status_id = 2007;
            public const int contact_type_id = 2008;

            public const int two_fa_mode_id = 1009;
            public const string two_fa_mode_email = "MAIL";
            public const string two_fa_mode_sms = "SMS";
            public const string two_fa_mode_both = "BOTH";

            public const int document_type_id = 2011;
            public const int contact_permit_type = 2014;

        }

        public static class EmployerSP
        {
            public const string APP_INT_SP_GetAllChildsOfEmployer = "APP_INT_SP_GetAllChildsOfEmployer";
            public const string APP_SP_ValidateEmployerAgentLinkSave = "APP_SP_ValidateEmployerAgentLinkSave";
            public const string APP_SP_GenerateEmployerRefNo = "APP_SP_GenerateEmployerRefNo";
        }
        public static class QualifiedEmployer
        {
            public const int Status_id = 2007;
            public const string active_status_value = "ACTIV";
            public const string inactive_status_value = "INACT";

        }

        public static class EmployerStatus
        {
            public const string active_status_value = "ACTIV";
            public const string inactive_status_value = "INACT";

        }
    } 

}
