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
    public class cdoWorkPermitApplicationEmployerDetail : doWorkPermitApplicationEmployerDetail
    {
        public cdoWorkPermitApplicationEmployerDetail()
        {
            industry_type_id = EmployerRegistrationConstants.EmployerRegistration.industry_type_id;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string industry_type_description { get; set; }
    }
}
