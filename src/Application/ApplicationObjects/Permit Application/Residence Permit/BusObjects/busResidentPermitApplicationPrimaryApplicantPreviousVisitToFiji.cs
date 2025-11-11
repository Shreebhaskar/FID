using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji idoBase { get; set; }
    }
}
