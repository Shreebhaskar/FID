using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public class cdoEmployerRegistrationChecklist : doEmployerRegistrationChecklist
    {
        public cdoEmployerRegistrationChecklist()
        {
            checklist_type_id = EmployerRegistrationConstants.EmployerRegistration.checklist_type_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string checklist_type_description { get; set; }

        [DataMember]
        public string checked_by_full_name { get; set; }
    }
}
