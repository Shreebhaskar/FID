using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationCharactorDeclarationComments : blBase
    {
        public blStudyPermitApplicationCharactorDeclarationComments(busStudyPermitApplicationCharactorDeclarationComments abusStudyPermitApplicationCharactorDeclarationComments) : base(abusStudyPermitApplicationCharactorDeclarationComments)
        {
            ibusStudyPermitApplicationCharactorDeclarationComments = abusStudyPermitApplicationCharactorDeclarationComments;
            iDLBase = new dlBase(abusStudyPermitApplicationCharactorDeclarationComments.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationCharactorDeclarationComments ibusStudyPermitApplicationCharactorDeclarationComments { get; private set; }
    }
}
