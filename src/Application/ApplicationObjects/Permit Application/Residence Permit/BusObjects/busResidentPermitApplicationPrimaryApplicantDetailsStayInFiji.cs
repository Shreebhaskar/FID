using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantDetailsStayInFiji();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantDetailsStayInFiji idoBase { get; set; }
    }
}
