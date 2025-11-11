using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails : doCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails
    {
        public cdoCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails()
        {
            preferred_title_id = MasterConstants.preferred_title_id;
            gender_id = MasterConstants.gender_id;
            nationality_id = MasterConstants.nationality_id;
            country_of_passport_id = MasterConstants.nationality_id;
            marital_status_id = MasterConstants.marital_status_id;
            preferred_title_id = MasterConstants.preferred_title_id;
            country_of_citizenship_id = MasterConstants.nationality_id;
            type_of_existing_permit_id = PermitApplicationConstants.PermitApplication.permit_category_id;
            is_any_other_name = MasterConstants.NoConst;
            is_any_other_passport = MasterConstants.NoConst;
            is_any_previous_passports = MasterConstants.NoConst;
            relationship_of_fiji_citizenship_id = 7003;
            relationship_of_fiji_citizenship_proof_type_id = 7002;
            type_of_entered_into_fiji_permit_id = PermitApplicationConstants.PermitApplication.permit_category_id;
            other_country_of_citizenship_id = MasterConstants.nationality_id;
            country_of_birth_id = MasterConstants.nationality_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string preferred_title_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string nationality_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_citizenship_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string marital_status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_existing_permit_description { get; set; }


        [DataMember]
        public string last_edited_by_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_of_fiji_citizenship_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_of_fiji_citizenship_proof_type_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_entered_into_fiji_permit_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string other_country_of_citizenship_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_birth_description { get; set; }

    }
}
