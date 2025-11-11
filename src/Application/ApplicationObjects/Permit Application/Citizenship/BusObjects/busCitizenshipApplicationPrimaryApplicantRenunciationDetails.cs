using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantRenunciationDetails : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantRenunciationDetails()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantRenunciationDetails();
        }

        [DataMember]
        public cdoCitizenshipApplicationPrimaryApplicantRenunciationDetails idoBase { get; set; }
    }
}
