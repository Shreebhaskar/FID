using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantOtherPassports : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantOtherPassports()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantOtherPassports();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantOtherPassports idoBase { get; set; }
    }
}
