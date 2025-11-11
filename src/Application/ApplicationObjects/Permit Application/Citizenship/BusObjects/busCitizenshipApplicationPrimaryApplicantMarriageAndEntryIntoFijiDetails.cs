using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails();
        }

        [DataMember]

        public cdoCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails idoBase { get; set; }
    }
}
