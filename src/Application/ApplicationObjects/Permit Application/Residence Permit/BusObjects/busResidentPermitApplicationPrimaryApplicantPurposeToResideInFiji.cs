using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji idoBase { get; set; }
    }
}
