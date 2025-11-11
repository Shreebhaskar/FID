using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
 
    public partial class busInvestorPermitApplicationAssistingPersonDeclarationComment
    {
        public void GetBus(entInvestorPermitApplicationAssistingPersonDeclarationComment aentInvestorPermitApplicationAssistingPersonDeclarationComment)
        {
            Mapper.GetBus(aentInvestorPermitApplicationAssistingPersonDeclarationComment, this.idoBase);
        }
        public entInvestorPermitApplicationAssistingPersonDeclarationComment GetProto()
        {
            entInvestorPermitApplicationAssistingPersonDeclarationComment lentInvestorPermitApplicationDeclarationComment = new entInvestorPermitApplicationAssistingPersonDeclarationComment();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationDeclarationComment);
            CommonMapper.SetMessages(this, lentInvestorPermitApplicationDeclarationComment);
            return lentInvestorPermitApplicationDeclarationComment;
        }
    }
}
