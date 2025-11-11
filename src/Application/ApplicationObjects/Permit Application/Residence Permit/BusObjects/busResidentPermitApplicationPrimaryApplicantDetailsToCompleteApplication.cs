using Galaxy.BaseObjects;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            ientAddress = new entAddress();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication idoBase { get; set; }
        [DataMember]
        public entAddress ientAddress { get; set; }
    }
}
