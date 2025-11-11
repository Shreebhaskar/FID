using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment
    {
        public void GetBus(entInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment aInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment)
        {
            Mapper.GetBus(aInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment, this.idoBase);
        }
        public entInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment GetProto()
        {
            entInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment lentInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment = new entInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment);
            CommonMapper.SetMessages(this, lentInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment);
            return lentInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment;
        }
    }
}
