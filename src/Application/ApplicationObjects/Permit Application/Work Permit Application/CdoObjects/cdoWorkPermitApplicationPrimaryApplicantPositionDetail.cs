using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoWorkPermitApplicationPrimaryApplicantPositionDetail : doWorkPermitApplicationPrimaryApplicantPositionDetail
    {
        public cdoWorkPermitApplicationPrimaryApplicantPositionDetail()
        {

        }

        [DataMember]
        public string last_edited_by_full_name { get; set; }
    }
}
