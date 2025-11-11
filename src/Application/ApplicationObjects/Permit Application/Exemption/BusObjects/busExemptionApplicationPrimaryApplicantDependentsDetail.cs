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
    public partial class busExemptionApplicationPrimaryApplicantDependentsDetail : busBase
    {
        public busExemptionApplicationPrimaryApplicantDependentsDetail()
        {
            idoBase = new cdoExemptionApplicationPrimaryApplicantDependentsDetail();
            ilstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
        }
        [DataMember]
        public cdoExemptionApplicationPrimaryApplicantDependentsDetail idoBase { get; set; }

        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationDocuments { get; set; }
      
    }
}
