using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationDeclaration : busBase
    {
        public busStudyPermitApplicationDeclaration()
        {
            idoBase = new cdoStudyPermitApplicationDeclaration();
        }

        [DataMember]

        public cdoStudyPermitApplicationDeclaration idoBase { get; set; }
    }
}
