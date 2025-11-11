using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationCharactorDeclaration : busBase
    {
        public busStudyPermitApplicationCharactorDeclaration()
        {
            idoBase = new cdoStudyPermitApplicationCharactorDeclaration();
        }

        [DataMember]

        public cdoStudyPermitApplicationCharactorDeclaration idoBase { get; set; }
    }
}
