using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport : busBase
    {
        public busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport()
        {
            idoBase = new cdoPiUpliftApplicationPrimaryApplicantOtherPreviousPassport();
        }
        [DataMember]

        public cdoPiUpliftApplicationPrimaryApplicantOtherPreviousPassport idoBase { get; set; }
    }
}
