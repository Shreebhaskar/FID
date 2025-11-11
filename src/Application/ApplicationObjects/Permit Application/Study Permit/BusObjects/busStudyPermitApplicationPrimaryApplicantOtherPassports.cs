using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantOtherPassports : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantOtherPassports()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantOtherPassports();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantOtherPassports idoBase { get; set; }
    }
}
