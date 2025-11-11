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
    public class cdoEmployerRegistrationNotes : doEmployerRegistrationNotes
    {
        public cdoEmployerRegistrationNotes()
        {
            status_id = EmployerRegistrationConstants.EmployerRegistration.status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        public string entered_by_full_name { get; set; }
    }
}
