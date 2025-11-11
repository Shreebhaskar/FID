using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantOtherPreviousPassport();
        }

        [DataMember]
        public cdoCitizenshipApplicationPrimaryApplicantOtherPreviousPassport idoBase { get; set; }
    }
}
