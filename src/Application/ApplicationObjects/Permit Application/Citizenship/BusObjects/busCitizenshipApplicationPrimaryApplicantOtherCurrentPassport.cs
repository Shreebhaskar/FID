using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantOtherCurrentPassport();
        }

        [DataMember]
        public cdoCitizenshipApplicationPrimaryApplicantOtherCurrentPassport idoBase { get; set; }
    }
}
