namespace ApplicationConstants
{
    public static class MasterConstants
    {
        public const string EmployerPortalUserLoginID = "Portal Employeer User";
        public const string AgentPortalUserLoginID = "Portal Agent User";
        public const string IndividualPortalUserLoginID = "Portal Idividual User";
        public const string DefaultPortalRegistrationUser = "Portal Registration User";
        public const string DefaultPContentVerseBatchUser = "ContentVerse Batch";
        //Embassy
        public const string EmbassyPortalUserLoginID = "Portal Employeer User";
        //Institution
        public const string InstitutionPortalUserLoginID = "Portal Employeer User";

        public const string YesConst = "Y";

        public const string NoConst = "N";

        public const string Filled_By_Self = "S";
        public const string Filled_By_Assist = "A";

        public const int two_fa_mode_id = 1009;
        public const string two_fa_mode_email = "MAIL";
        public const string two_fa_mode_sms = "SMS";
        public const string two_fa_mode_both = "BOTH";

        public const int marital_status_id = 1010;

        public const int preferred_title_id = 1011;
        public const string preferred_title_other = "OTHER";

        public const int relationship_id = 1012;
        public const string spouse_relationship_value = "SPOSE";
        public const string son_relationship_value = "SON";
        public const string daughter_relationship_value = "DAGTR";
        public const string father_relationship_value = "FATER";
        public const string mother_relationship_value = "MOTER";

        public const int employment_status_id = 1013;
        public const int gender_id = 1007;

        public const int nationality_id = 1006;
        public const string other_nationality_value = "OTHER";
        public const string other_constant_value = "OTHER";
        public const string rejected_constant_value = "REJEC";
        public const int employer_id = 4058;
        public const int Parent_sp_citizenship_status_id = 7002;
        public const int relation_id = 7003;
        public const int third_party_assistance = 7005;
        public const int current_valid_permit_types = 7004;
        public const int types_of_gazette = 7006;
        public const int status_id = 7009;
        public const int permit_type_id = 7008;
        public const int permit_status_id = 7009;


        public static class common
        {
            public const int ActiveStatusId = 1;
            public const string ActiveStatus = "ACTIV";
            public const string InActiveStatus = "INACT";

            public const string Contact_Type_Admin = "ADMIN";
        }

        public static class GroupName
        {
            public const string senior_immigration_officer_group_name = "Senior Immigration Officer";
        }

        public static class Address
        {
            public const string Country_Metadataname = "Country";
            public const string Country_Type_Metadataname = "CountryType";
            public const string Country_Code_Metadataname = "CountryCode";

            public const string Country_Type_National = "NATIO";
            public const string Country_Type_Foreign = "FOREI";


            public const string Province_Metadataname = "Province";
            public const string Location_Metadataname = "Location";
            public const string Island_Metadataname = "Island";
            public const string Municipality_Metadataname = "Municipality";
            public const string Tikina_Metadataname = "Tikina";
            public const string City_village_Metadataname = "City_or_Village";


            public const int Country_Id = 151;
            public const int Province_Id = 1004;
            public const int Island_Id = 1005;
            public const int Location_Id = 154;
            public const int Municipality_Id = 155;

            public const int Tikina_Id = 1002;
            public const int City_or_Village_Id = 1003;

            
            public static class Type
            {
                public const int Address_Type_Id = 106;

                public const string Home_Address = "OWHSE";
                public const string Permanent_Address = "PERMT";
                public const string Resident_Address = "RESID";
                public const string Address_Type_MetadataName = "AddressType";

            }
            public static class ReferenceType
            {
                public const int ReferenceType_id = 1001;

                public const string Employer_Registration = "EMPRG";
                public const string Employer_Registration_Primary_Contact = "ERGPC";
                public const string Agent_Registration = "AGREG";
                public const string Agent_Registration_Primary_Contact = "ARGPC";
                public const string Employer = "EMPLY";
                public const string Agent = "AGENT";
                public const string permit_primary_applicant = "PEPRA";
                public const string Visitors_Visa_Applicant_Stay = "VISTA";
                public const string permit_primary_applicant_current_employment_address = "PACEA";
                //Embassy
                public const string Embassy_Registration = "EMBRG";
                public const string Embassy_Registration_Primary_Contact = "EMRGC";
                public const string Embassy = "EMBSY";
                //Institution
                public const string Institution_Registration = "EMBRG";
                public const string Institution_Registration_Primary_Contact = "EMRGC";
                public const string Institution = "EMBSY";
            }

            public const string Is_Local_Address = "L";
            public const string Is_Foreign_Address = "F";
        }

        public static class ReferenceType
        {
            public const int ReferenceType_id = 1001;

            public const string Employer_Registration = "EMPRG";
            public const string Employer_Registration_Primary_Contact = "ERGPC";
            public const string Agent_Registration = "AGREG";
            public const string Agent_Registration_Primary_Contact = "ARGPC";
            public const string Employer = "EMPLY";
            public const string Agent = "AGENT";
            public const string Individual = "IDIAL";
            public const string Police_Portal = "POLCR";
            //Embassy
            public const string Embassy_Registration = "EMPRG";
            public const string Embassy_Registration_Primary_Contact = "ERGPC";
            public const string Embassy = "EMPLY";

            //Institution
            public const string Institution_Registration = "EMPRG";
            public const string Institution_Registration_Primary_Contact = "ERGPC";
            public const string Institution = "EMPLY";
        }
        public static class SP
        {
            public const string GetAddressListByAddressIds = "APP_SP_GetAddressListByAddressIds";
            public const string GetDocumentFileListByDocumentFileIds = "APP_SP_GetDocumentFileListByDocumentFileIds";
            public const string GetPhotoFileListByPhotoFileIds = "APP_SP_GetPhotoFileListByPhotoFileIds";

            public const string GetDocumentFileAndChildsByDocumentFileId = "APP_SP_GetDocumentFileAndChildsByDocumentFileId";
            public const string GetPhotoFileAndChildsByPhotoFileId = "APP_SP_GetPhotoFileAndChildsByPhotoFileId";
        }


        public static class Document
        {
            //public const string DocumentExpiryMetatdataNmae = "ExpiryMonth";
            public const string DocumentExpiryMetatdataNmae = "ExpiryLimitDays";

            public const int DocumentExpiryDefaultMonth = 3;


        }

        public static class DMS
        {
            public static class ReferenceType
            {
                public const int ReferenceType_id = 1001;

                public const string Employer_Registration = "EMPRG";
                public const string Employer_Registration_Primary_Contact = "ERGPC";
                public const string Agent_Registration = "AGREG";
                public const string Agent_Registration_Primary_Contact = "ARGPC";
                public const string Employer = "EMPLY";
                public const string Agent = "AGENT";
                public const string Work_Permit_Application = "WOPAP";

                public const string Permit_Application = "PRTAP";
                public const string InvestorPermit_Application = "INVPR";

                public const string DMS_CabinetID_Meta_data = "DMS_Cabinet_ID";
                public const string DMS_DrawerID__Meta_data = "DMS_Drawer_ID";
                public const string DMS_Cabinet_Name_Meta_data = "DMS_Cabinet_Name";
                public const string DMS_Drawer_Name__Meta_data = "DMS_Drawer_Name";
                public const string DMS_DocumentType_Meta_data = "DMS_Document_Type";

                //Embassy
                public const string Embassy_Registration = "EMPRG";
                public const string Embassy_Registration_Primary_Contact = "ERGPC";
                public const string Embassy = "EMPLY";

                //Institution
                public const string Institution_Registration = "EMPRG";
                public const string Institution_Registration_Primary_Contact = "ERGPC";
                public const string Institution = "EMPLY";

            }
            public const string NOde_Type_Drawer = "drawer";
            public const string NOde_Type_cabinet = "cabinet";
            public const string NOde_Type_Folder = "folder";

        }

        public static class MessageApplicationCommonConstants
        {
            public const long FromMessage_no = 1501;
            public const long ToMessage_no = 2000;
        }

        public static class CommonOTPValidation
        {
            public const int Application_Common_Configuration_Id = 1008;

            public const string Employer_Common_Configuration_Const = "EMCCN";
            public const string Agent_Common_Configuration_Const = "AGCCN";
            public const string Individual_Common_Configuration_Const = "IUCCN";

            public const string OTP_Expiry_Minutes_Metadata_Name = "OTP Expiry Minutes";

            public const string Link_Expiry_Minutes_Metadata_Name = "Link Expiry Minutes";

            //Embassy
            public const string Embassy_Common_Configuration_Const = "EMCCN";
            //Institution
            public const string Institution_Common_Configuration_Const = "EMCCN";

        }

        public static class ApplicationCommonConfig
        {
            public const int Application_Common_Configuration_Id = 1008;

            public const string Employer_Common_Configuration_Const = "EMCCN";
            public const string Agent_Common_Configuration_Const = "AGCCN";
            public const string Individual_Common_Configuration_Const = "IUCCN";

            public const string OTP_Expiry_Minutes_Metadata_Name = "OTP Expiry Minutes";
            public const string Link_Expiry_Minutes_Metadata_Name = "Link Expiry Minutes";

            public const string permit_application_group_config = "PAGCG";
            public const string relieving_officer_group_metadata_name = "Relieving Officer Group Name";
        }

        public static class Const_SP_Names
        {
            public const string App_SP_loadTikinabasedonProvinveIsland = "App_SP_loadTikinabasedonProvinveIsland";
            public const string App_SP_loadAllIslandandbasedonProvince = "App_SP_loadAllIslandandbasedonProvince";
            public const string GetAllVillageByTikinaId = "App_Sp_GetAllVillageByTikinaId";
            public static string GetAllVillage = "App_Sp_GetAllVillage";
            public static string GetAllMProvince = "App_Sp_GetAllMProvince";
        }

        public static class File_format
        {
            public const int file_format = 1023;
        }
    }
}
