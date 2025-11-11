using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationPrimaryApplicantSpouseResidentialDetail : busBase
    {
        public busExemptionApplicationPrimaryApplicantSpouseResidentialDetail()
        {
            idoBase = new cdoExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
            ientPrimaryApplicantAddress=new entAddress();
            ientSpouseAddress=new entAddress();
        }
        [DataMember]
        public cdoExemptionApplicationPrimaryApplicantSpouseResidentialDetail idoBase { get; set; }
        [DataMember]
        public entAddress ientPrimaryApplicantAddress { get; set; }
        [DataMember]
        public entAddress ientSpouseAddress { get; set; }
    }
}
