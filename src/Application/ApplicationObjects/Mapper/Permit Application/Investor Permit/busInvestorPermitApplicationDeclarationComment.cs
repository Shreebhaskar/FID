using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
 
    public partial class busInvestorPermitApplicationDeclarationComment
    {
        public void GetBus(entInvestorPermitApplicationDeclarationComment aentInvestorPermitApplicationDeclarationComment)
        {
            Mapper.GetBus(aentInvestorPermitApplicationDeclarationComment, this.idoBase);
        }
        public entInvestorPermitApplicationDeclarationComment GetProto()
        {
            entInvestorPermitApplicationDeclarationComment lentInvestorPermitApplicationDeclarationComment = new entInvestorPermitApplicationDeclarationComment();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationDeclarationComment);
            CommonMapper.SetMessages(this, lentInvestorPermitApplicationDeclarationComment);
            return lentInvestorPermitApplicationDeclarationComment;
        }
    }
}
