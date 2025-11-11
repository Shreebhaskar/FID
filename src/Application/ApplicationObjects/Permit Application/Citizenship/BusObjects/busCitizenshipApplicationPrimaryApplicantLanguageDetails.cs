using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantLanguageDetails : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantLanguageDetails()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantLanguageDetails();
        }

        [DataMember]

        public cdoCitizenshipApplicationPrimaryApplicantLanguageDetails idoBase { get; set; }

       
    }
}
