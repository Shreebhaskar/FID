using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{ 
    public partial class busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization();
        }

        [DataMember]
        public cdoCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization idoBase {  get; set; }
    }
}
