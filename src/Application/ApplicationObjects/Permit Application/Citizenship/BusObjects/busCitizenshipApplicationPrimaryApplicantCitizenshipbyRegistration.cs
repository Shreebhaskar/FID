using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration : busBase
    {
        public  busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration();
        }

        [DataMember]
        public cdoCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration idoBase { get; set; }
    }
}
