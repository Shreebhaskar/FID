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
    public class cdoInstitution : doInstitution
    {
        public cdoInstitution()
        {
            organization_type_id = InstitutionConstants.Institution.organization_type_id;
            industry_type_id = InstitutionConstants.Institution.industry_type_id;
            status_id = MasterConstants.common.ActiveStatusId;
            is_listed_institution = MasterConstants.NoConst;

            institution_type_id = InstitutionRegistrationConstants.InstitutionRegistration.institution_type;

        }

        [DataMember]
        [ITGConfigValueDescription]
        public string organization_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string industry_type_description { get; set; }

        [DataMember]
        public long total_application_count { get; set; }

        [DataMember]
        public long total_approved_count { get; set; }

        [DataMember]
        public long total_rejected_count { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        public string is_qualified_employer { get; set; }

        [DataMember]
        public string token { get; set; }


        [DataMember]
        public long approved_Percentage { get; set; }

        [DataMember]
        public long reject_Percentage { get; set; }

        [DataMember]
        public long pending_Percentage { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string institution_type_description { get; set; }
    }
}
