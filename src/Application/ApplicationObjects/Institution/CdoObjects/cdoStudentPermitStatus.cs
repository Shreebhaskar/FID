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
    public class cdoStudentPermitStatus : dostudentpermitstatus
    {
        public cdoStudentPermitStatus()
        {
            status_id = InstitutionConstants.Institution.student_permit_ststus;            
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }
    }
}
