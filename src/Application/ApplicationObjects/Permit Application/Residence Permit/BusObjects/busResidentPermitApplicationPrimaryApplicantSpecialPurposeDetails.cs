using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails idoBase { get; set; }
    }
}
