using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationPrimaryApplicantPreviousPassports : busBase
    {
        public busInvestorPermitApplicationPrimaryApplicantPreviousPassports()
        {
            idoBase = new cdoInvestorPermitApplicationPrimaryApplicantPreviousPassports();
        }

        [DataMember]
        public cdoInvestorPermitApplicationPrimaryApplicantPreviousPassports idoBase { get; set; }
    }
}
