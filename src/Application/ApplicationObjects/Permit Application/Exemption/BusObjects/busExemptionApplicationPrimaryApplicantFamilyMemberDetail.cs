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
    public partial class busExemptionApplicationPrimaryApplicantFamilyMemberDetail : busBase
    {
        public busExemptionApplicationPrimaryApplicantFamilyMemberDetail()
        {
            idoBase = new cdoExemptionApplicationPrimaryApplicantFamilyMemberDetail();
            ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments = new List<busExemptionApplicationDocuments>();

        }
        [DataMember]
        public cdoExemptionApplicationPrimaryApplicantFamilyMemberDetail idoBase { get; set; }
        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments { get; set; }


    }
}
