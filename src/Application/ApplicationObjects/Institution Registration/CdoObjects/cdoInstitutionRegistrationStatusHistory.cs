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
    public class cdoInstitutionRegistrationStatusHistory : doInstitutionRegistrationStatusHistory
    {
        public cdoInstitutionRegistrationStatusHistory()
        {
            status_id = EmployerRegistrationConstants.EmployerRegistration.status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        public string changed_by_full_name { get; set; }

        [DataMember]
        public string total_tat { get; set; }
    }
}
