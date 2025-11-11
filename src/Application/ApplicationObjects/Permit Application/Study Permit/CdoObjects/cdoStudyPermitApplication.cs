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
    public class cdoStudyPermitApplication : doStudyPermitApplication
    {
        public cdoStudyPermitApplication()
        {
            currently_outside_of_fiji = MasterConstants.YesConst;
            study_institute_type_id = PermitApplicationConstants.PermitApplication.StudyPermitInstituteType;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string purpose_of_application_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string study_institute_type_description { get; set; }
    }
}
