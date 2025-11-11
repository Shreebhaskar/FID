using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
   

    public partial class busWorkPermitApplicationDependentCharactorDeclarationComment
    {
        public void GetBus(entWorkPermitApplicationDependentCharactorDeclarationComment aentWorkPermitApplicationDependentCharactorDeclarationComment)
        {
            Mapper.GetBus(aentWorkPermitApplicationDependentCharactorDeclarationComment, this.idoBase);
        }
        public entWorkPermitApplicationDependentCharactorDeclarationComment GetProto()
        {
            entWorkPermitApplicationDependentCharactorDeclarationComment lentWorkPermitApplicationDependentCharactorDeclarationComment = new entWorkPermitApplicationDependentCharactorDeclarationComment();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationDependentCharactorDeclarationComment);
            CommonMapper.SetMessages(this, lentWorkPermitApplicationDependentCharactorDeclarationComment);
            return lentWorkPermitApplicationDependentCharactorDeclarationComment;
        }
    }
}
