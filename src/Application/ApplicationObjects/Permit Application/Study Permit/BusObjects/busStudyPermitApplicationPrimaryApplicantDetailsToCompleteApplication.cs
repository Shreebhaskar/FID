using Galaxy.BaseObjects;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            ientAddress = new entAddress();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }
    }
}

