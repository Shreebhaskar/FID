using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationCharactorDeclaration 
    {
        public void GetBus(entStudyPermitApplicationCharactorDeclaration aentStudyPermitApplicationCharactorDeclaration)
        {
            Mapper.GetBus(aentStudyPermitApplicationCharactorDeclaration, this.idoBase);
        }

        public entStudyPermitApplicationCharactorDeclaration GetProto()
        {
            entStudyPermitApplicationCharactorDeclaration lentStudyPermitApplicationCharactorDeclaration = new entStudyPermitApplicationCharactorDeclaration();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationCharactorDeclaration);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationCharactorDeclaration);
            return lentStudyPermitApplicationCharactorDeclaration;
        }
    }
}
