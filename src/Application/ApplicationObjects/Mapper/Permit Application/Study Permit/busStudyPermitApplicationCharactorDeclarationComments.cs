using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationCharactorDeclarationComments 
    {
        public void GetBus(entStudyPermitApplicationCharactorDeclarationComments aentStudyPermitApplicationCharactorDeclarationComments)
        {
            Mapper.GetBus(aentStudyPermitApplicationCharactorDeclarationComments, this.idoBase);
        }

        public entStudyPermitApplicationCharactorDeclarationComments GetProto()
        {
            entStudyPermitApplicationCharactorDeclarationComments lentStudyPermitApplicationCharactorDeclarationComments = new entStudyPermitApplicationCharactorDeclarationComments();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationCharactorDeclarationComments);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationCharactorDeclarationComments);
            return lentStudyPermitApplicationCharactorDeclarationComments;
        }
    }
}
