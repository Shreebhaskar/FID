using Galaxy.BaseObjects;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            ientResidentialAddress = new entAddress();
            ientSpouseAddress = new entAddress();
        }

        [DataMember]
        public cdoStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade idoBase { get; set; }


        [DataMember]
        public entAddress ientResidentialAddress { get; set; }

        [DataMember]
        public entAddress ientSpouseAddress { get; set; }
    }
}
