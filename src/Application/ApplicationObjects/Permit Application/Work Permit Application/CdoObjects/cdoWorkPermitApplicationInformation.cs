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
    public class cdoWorkPermitApplication : doWorkPermitApplication
    {
        public cdoWorkPermitApplication()
        {
            currently_outside_of_fiji = MasterConstants.YesConst;
            purpose_of_application_id = PermitApplicationConstants.PermitApplication.Purpose_of_application_id;

            application_type_questioner_id = PermitApplicationConstants.PermitApplication.application_type_id;
            applicant_employed_with_organiaztion_questioner_id = PermitApplicationConstants.PermitApplication.Applicant_Employed_with_Organization_id;
            applying_period_id = PermitApplicationConstants.PermitApplication.Applying_for_period_id;
            industry_type_questioner_id = PermitApplicationConstants.PermitApplication.Type_of_Industry_Organization_id;
            applicant_type_questioner_id = PermitApplicationConstants.PermitApplication.Applicant_type_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string purpose_of_application_description { get; set; }


        //Config_id=4002
        [DataMember]
        [ITGConfigValueDescription]
        public string application_type_questioner_description { get; set; }


        //Config_id=4018
        [DataMember]
        [ITGConfigValueDescription]
        public string applicant_employed_with_organiaztion_questioner_description { get; set; }


        //Config_id=4019
        [DataMember]
        [ITGConfigValueDescription]
        public string applying_period_description { get; set; }

        //Config_id=4020
        [DataMember]
        [ITGConfigValueDescription]
        public string industry_type_questioner_description { get; set; }

        //Config_id=4021
        [DataMember]
        [ITGConfigValueDescription]
        public string applicant_type_questioner_description { get; set; }

    }
}
