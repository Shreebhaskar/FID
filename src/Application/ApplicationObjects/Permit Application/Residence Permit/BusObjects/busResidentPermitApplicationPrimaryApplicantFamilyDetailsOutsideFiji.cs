using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji idoBase { get; set; }
    }
}
