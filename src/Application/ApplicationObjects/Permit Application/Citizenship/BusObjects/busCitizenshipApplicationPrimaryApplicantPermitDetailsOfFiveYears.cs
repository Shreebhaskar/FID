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
    public partial class busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears();
            ientResidentialAddress = new entAddress();
        }

        [DataMember]
        public cdoCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears idoBase { get; set; }


        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
    }
}
