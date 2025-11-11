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
    public class cdoExemption : doExemption
    {
        public cdoExemption()
        {
            natioanlity_id = MasterConstants.nationality_id;
            exemption_type_id = PermitApplicationConstants.PermitApplication.permit_type_id;
            exemption_category_id = PermitApplicationConstants.PermitApplication.permit_category_id;
            exemption_status_id = PermitApplicationConstants.PermitApplication.permit_status_id;
            gender_id = MasterConstants.gender_id;
            application_type_id = PermitApplicationConstants.PermitApplication.application_type_id;
            applicant_type_id = PermitApplicationConstants.PermitApplication.document_for_id;
            is_status_updated = MasterConstants.NoConst;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string natioanlity_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string exemption_status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string exemption_category_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string exemption_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string application_type_description { get; set; }


        [DataMember]
        public string permit_application_status { get; set; }

        [DataMember]
        public string permit_application_no { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }

        [DataMember]
        public string navigation_type { get; set; }
    }
}
