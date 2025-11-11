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
public class cdoInvestorPermitApplicationPrimaryApplicantPreviousPassports : doInvestorPermitApplicationPrimaryApplicantPreviousPassports 
   {
        public cdoInvestorPermitApplicationPrimaryApplicantPreviousPassports()
        {
            country_of_passport_id = MasterConstants.nationality_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }

    }
}
