using Galaxy.BaseObjects;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies idoBase { get; set; }


        [DataMember]

        public entAddress  ientResearchConductedAddress { get; set; }
    }
}
