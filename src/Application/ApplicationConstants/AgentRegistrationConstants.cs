namespace ApplicationConstants
{
    public static class AgentRegistrationConstants
    {

        public static class AgentRegistrationsearch
        {
            public const string REGISTRATION_REF_NO = "agentRegistrationRefNo";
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
            public const string AgentRegistrationGroup = "statusflow";
            public const string Constant = "MEMGR";
            public const string Group_Configuration_Constant = "MEMGR";
            public const string ApplicationGroups_MetadataName = "ApplicationGroups";

            public const string AgentRegistrationVerificationGrp = "Senior Immigration Officer";
            public const string AgentRegistrationApprovalGrp = "FID Manager";
            public const string AgentRegistrationViewGrp = "AgentRegistrationViewGroup";
        }

        public static class AgentRegistration
        {
            public const int organization_type_id = 2501;
            public const int industry_type_id = 2502;
            public const int status_id = 2503;
            public const int document_type_id = 2511;
            public const int checklist_type_id = 2505;            
            public const int search_status_id = 2506;
            public const int document_rejection_reason_id = 2512;
            public const int notes_rejection_reason_id = 2513;

        }

        public static class ApplicationStatus
        {
            public const int Status_Id = 2503;
            //public const string Pending_Submission = "PESUB";
            public const string Pending_Submission = "PEREG";
            public const string Pending_Verification = "PEVER";
            public const string Pending_Approval = "PEAPP";
            public const string recommond_for_refusal = "REFRE";
            public const string Approved = "APPRV";
            public const string Rejected = "REJEC";


            public const string Group_MetaData_Name = "Group";
            public const string AssignedTo_MetaData_Name = "AssignedTo";
        }

        public static class IndustryTypeConstatnt
        {
            public const string Other_Industry = "OTHER";
        }

        public static class ReferenceNoConst
        {
            public const int RefNo_Config_ID = 2510;
            public const string RefNo_Config_Constatnt = "AGTRF";
            public const string RefNo_Config_MetaData = "AgentRegRefNo";
        }

        public static class SP
        {
            public const string RefNo_SP = "APP_SP_GenerateAgentRegistrationRefNo";
            public const string APP_SP_SaveAgentRegistrationDocumentRejectionReason = "APP_SP_SaveAgentRegistrationDocumentRejectionReason";
            public const string APP_SP_LoadAllAgentRegistrationDocuments = "APP_SP_LoadAllAgentRegistrationDocuments";
            public const string APP_SP_SaveAgentRegistrationNotesRejectionReasons = "APP_SP_SaveAgentRegistrationNotesRejectionReasons";
        }

        public static class Contacts
        {
            public const string Primary_Contact_Description = "Primary Contact";
        }

        public static class Workflow_Configuration
        {
            public const int Config_Id = 1000;
            public const string Constant = "AGTRE";
            public const string Workflow_Template_MetadataName = "WorkflowTemplateGuid";
        }

        public static class MessageConstants
        {
            public const long FromMessage_no = 2501;
            public const long ToMessage_no = 3000;
        }

    }

    public static class AgentConstants
    {


        public static class ReferenceNoConst
        {
            public const int RefNo_Config_ID = 2510;
            public const string RefNo_Config_Constatnt = "AGNRF";
            public const string RefNo_Config_MetaData = "AgentRefNo";
        }
        public static class Agent
        {
            public const int organization_type_id = 2501;
            public const int industry_type_id = 2502;
            public const int search_status_id = 2506;
            public const int active_inactive_status_id = 2507;
            public const int contact_type_id = 2508;
            
            public const int two_fa_mode_id = 1009;
            public const string two_fa_mode_email = "MAIL";
            public const string two_fa_mode_sms = "SMS";
            public const string two_fa_mode_both = "BOTH";
            public const int document_type_id = 2511;
        }

        public static class AgentSP
        {
            public const string APP_INT_SP_GetAllChildsOfAgent = "APP_INT_SP_GetAllChildsOfAgent";
            public const string APP_SP_GenerateAgentRefNo = "APP_SP_GenerateAgentRefNo";
        }
    }

}
