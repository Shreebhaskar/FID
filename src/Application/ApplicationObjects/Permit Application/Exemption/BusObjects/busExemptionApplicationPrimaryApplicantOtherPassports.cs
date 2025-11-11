using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationPrimaryApplicantOtherPassports : busBase
    {
        public busExemptionApplicationPrimaryApplicantOtherPassports()
        {
            idoBase = new cdoExemptionApplicationPrimaryApplicantOtherPassports();
        }
        [DataMember]
        public cdoExemptionApplicationPrimaryApplicantOtherPassports idoBase { get; set; }
    }
}
