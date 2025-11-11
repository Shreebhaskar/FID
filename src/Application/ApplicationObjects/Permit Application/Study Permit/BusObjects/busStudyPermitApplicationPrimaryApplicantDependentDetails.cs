using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantDependentDetails : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantDependentDetails()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantDependentDetails();
            ilstbusStudyPermitApplicationDocuments=new List<busStudyPermitApplicationDocuments> ();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantDependentDetails idoBase { get; set; }

        public List<busStudyPermitApplicationDocuments> ilstbusStudyPermitApplicationDocuments { get; set; }
    }
}
