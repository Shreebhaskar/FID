using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationPrimaryApplicantExemptedPersonDetail : busBase
    {
        public busExemptionApplicationPrimaryApplicantExemptedPersonDetail()
        {
            idoBase = new cdoExemptionApplicationPrimaryApplicantExemptedPersonDetail();
            ilstbusExemptionApplicationExemptedpersonDocuments= new List<busExemptionApplicationDocuments>();
        }
        [DataMember]
        public cdoExemptionApplicationPrimaryApplicantExemptedPersonDetail idoBase { get; set; }
        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationExemptedpersonDocuments { get; set; }

    }
}
