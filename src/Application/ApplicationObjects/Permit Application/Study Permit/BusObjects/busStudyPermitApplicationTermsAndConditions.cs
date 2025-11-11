using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationTermsAndConditions : busBase
    {
        public busStudyPermitApplicationTermsAndConditions()
        {
            idoBase = new cdoStudyPermitApplicationTermsAndConditions();
        }

        [DataMember]

        public cdoStudyPermitApplicationTermsAndConditions idoBase { get; set; }
    }
}
