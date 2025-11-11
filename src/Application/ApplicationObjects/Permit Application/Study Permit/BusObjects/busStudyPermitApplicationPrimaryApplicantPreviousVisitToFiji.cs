using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji idoBase { get; set; }
    }
}
