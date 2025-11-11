using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
   

    public partial class busInvestorPermitApplicationDependentCharactorDeclarationComment
    {
        public void GetBus(entInvestorPermitApplicationDependentCharactorDeclarationComment aentInvestorPermitApplicationDependentCharactorDeclarationComment)
        {
            Mapper.GetBus(aentInvestorPermitApplicationDependentCharactorDeclarationComment, this.idoBase);
        }
        public entInvestorPermitApplicationDependentCharactorDeclarationComment GetProto()
        {
            entInvestorPermitApplicationDependentCharactorDeclarationComment lentInvestorPermitApplicationDependentCharactorDeclarationComment = new entInvestorPermitApplicationDependentCharactorDeclarationComment();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationDependentCharactorDeclarationComment);
            CommonMapper.SetMessages(this, lentInvestorPermitApplicationDependentCharactorDeclarationComment);
            return lentInvestorPermitApplicationDependentCharactorDeclarationComment;
        }
    }
}
