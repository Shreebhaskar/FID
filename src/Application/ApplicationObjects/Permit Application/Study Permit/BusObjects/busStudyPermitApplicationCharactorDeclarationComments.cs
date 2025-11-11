using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationCharactorDeclarationComments : busBase
    {
        public busStudyPermitApplicationCharactorDeclarationComments()
        {
            idoBase = new cdoStudyPermitApplicationCharactorDeclarationComments();
        }

        [DataMember]

        public cdoStudyPermitApplicationCharactorDeclarationComments idoBase { get; set; }
    }
}
