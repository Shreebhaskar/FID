using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails : busBase
    { 
        public busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails();
        }

        [DataMember]
        public cdoCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails idoBase { get; set; }
    }
}
