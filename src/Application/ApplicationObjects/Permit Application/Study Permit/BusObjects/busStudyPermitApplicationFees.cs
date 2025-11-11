using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationFees : busBase
    {
        public busStudyPermitApplicationFees()
        {
            idoBase = new cdoStudyPermitApplicationFees();
        }

        [DataMember]

        public cdoStudyPermitApplicationFees idoBase { get; set; }
    }
}
