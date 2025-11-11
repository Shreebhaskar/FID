using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails();
        }

        [DataMember]

        public cdoCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails idoBase { get; set; }

    }
}
