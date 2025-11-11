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

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail : busBase
    {
        public busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail()
        {
            idoBase = new cdoWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();
            ientPrimaryApplicantAddress = new entAddress();
            ientSpouseAddress = new entAddress();
        }

        [DataMember]
        public cdoWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail idoBase { get; set; }

        [DataMember]
        public entAddress ientPrimaryApplicantAddress { get; set; }

        [DataMember]
        public entAddress ientSpouseAddress { get; set; }

    }
}
