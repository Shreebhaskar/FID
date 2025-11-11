using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport : busBase
    {
        public busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport()
        {
            idoBase = new cdoPiUpliftApplicationPrimaryApplicantOtherCurrentPassport();
        }
        [DataMember]

        public cdoPiUpliftApplicationPrimaryApplicantOtherCurrentPassport idoBase { get; set; }
    }
}
