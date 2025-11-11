using Galaxy.BaseObjects;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails();
            ientResidentialAddress = new entAddress();
            ientPostalAddress = new entAddress();
        }

        [DataMember]
        public  cdoCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails idoBase {  get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }
    }
}
