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
    public class cdoInstitutionRegistrationAssignedOfficerHistory : doInstitutionRegistrationAssignedOfficerHistory
    {
        public cdoInstitutionRegistrationAssignedOfficerHistory()
        {
            status_id = EmployerRegistrationConstants.EmployerRegistration.status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string assigned_by_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string assigned_to_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

    }
}
