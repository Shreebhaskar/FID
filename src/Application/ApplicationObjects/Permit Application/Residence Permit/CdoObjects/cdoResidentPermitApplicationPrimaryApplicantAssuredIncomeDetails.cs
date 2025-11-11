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
    public class cdoResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails : doResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails
    {
        public cdoResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails()
        {
            transfer_frequency_id = 4029;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string transfer_frequency_description { get; set; }
    }
}

