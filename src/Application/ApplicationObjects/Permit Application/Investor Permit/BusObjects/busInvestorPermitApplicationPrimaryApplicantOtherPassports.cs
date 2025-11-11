using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationPrimaryApplicantOtherPassports : busBase
    {
        public busInvestorPermitApplicationPrimaryApplicantOtherPassports()
        {
            idoBase = new cdoInvestorPermitApplicationPrimaryApplicantOtherPassports();
        }

        [DataMember]
        public cdoInvestorPermitApplicationPrimaryApplicantOtherPassports idoBase { get; set; }
    }
}
