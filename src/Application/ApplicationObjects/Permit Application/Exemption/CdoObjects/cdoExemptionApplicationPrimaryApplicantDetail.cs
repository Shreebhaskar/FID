using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoExemptionApplicationPrimaryApplicantDetail : doExemptionApplicationPrimaryApplicantDetail
    {
        public cdoExemptionApplicationPrimaryApplicantDetail()
        {
            preferred_title_id = MasterConstants.preferred_title_id;
            gender_id = MasterConstants.gender_id;
            nationality_id = MasterConstants.nationality_id;
            country_of_passport_id = MasterConstants.nationality_id;
            marital_status_id = MasterConstants.marital_status_id;
            preferred_title_id = MasterConstants.preferred_title_id;
            gender_id = MasterConstants.gender_id; ;
            nationality_id = MasterConstants.nationality_id; ;
            country_of_passport_id = MasterConstants.nationality_id; ;
            marital_status_id = MasterConstants.marital_status_id; ;
            //type_of_existing_permit_id = PermitApplicationConstants.PermitApplication.type_of_permit_id;
            type_of_existing_permit_id = PermitApplicationConstants.PermitApplication.permit_category_id;
            is_any_criminal_offence = MasterConstants.NoConst;
            is_any_other_name = MasterConstants.NoConst;
            is_any_other_passport = MasterConstants.NoConst;
            is_any_previous_passports = MasterConstants.NoConst;
            is_investor = MasterConstants.NoConst;
            is_previous_visit_to_fiji = MasterConstants.NoConst;
            country_of_birth_id = MasterConstants.nationality_id;
            country_of_citizenship_id = MasterConstants.nationality_id;           
            current_valid_permit_type_id = MasterConstants.current_valid_permit_types;
            types_of_gazette_id=MasterConstants.types_of_gazette;

        }

        [DataMember]
        [ITGConfigValueDescription]
        public string preferred_title_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string types_of_gazette_description { get; set; }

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
        public string marital_status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_existing_permit_description { get; set; }

        [DataMember]
        public string last_edited_by_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_birth_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_citizenship_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string current_valid_permit_type_description { get; set; }

    }
}
