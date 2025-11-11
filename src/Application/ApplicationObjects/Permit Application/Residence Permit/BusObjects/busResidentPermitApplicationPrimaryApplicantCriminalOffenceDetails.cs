using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails idoBase { get; set; }
    }
}
