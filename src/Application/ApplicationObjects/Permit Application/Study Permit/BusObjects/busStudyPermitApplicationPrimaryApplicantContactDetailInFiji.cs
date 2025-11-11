using Galaxy.BaseObjects;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantContactDetailInFiji : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
            ientResidentialAddress = new entAddress();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantContactDetailInFiji idoBase { get; set; }

        [DataMember]

        public entAddress ientResidentialAddress { get; set; }
    }
}
