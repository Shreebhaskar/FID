using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails();
        }

        [DataMember]

        public cdoCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails idoBase { get; set; }
    }
}
