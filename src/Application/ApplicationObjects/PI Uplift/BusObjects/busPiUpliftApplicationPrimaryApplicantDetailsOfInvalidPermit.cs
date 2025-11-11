using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit : busBase
    {
        public busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit()
        {
            idoBase = new cdoPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit();
        }
        [DataMember]

        public cdoPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit idoBase { get; set; }
    }
}
