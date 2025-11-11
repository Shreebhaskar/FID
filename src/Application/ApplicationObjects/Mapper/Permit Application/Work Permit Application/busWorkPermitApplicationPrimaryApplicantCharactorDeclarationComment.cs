using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment aentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment, this.idoBase);
        }
        public entWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment lentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment = new entWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment);
            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment);
            return lentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment;
        }
    }
}
