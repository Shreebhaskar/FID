using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationAssistingPersonDeclaration
    {
        public void GetBus(entInvestorPermitApplicationAssistingPersonDeclaration aInvestorPermitApplicationAssistingPersonDeclaration)
        {
            Mapper.GetBus(aInvestorPermitApplicationAssistingPersonDeclaration, this.idoBase);
        }

        public entInvestorPermitApplicationAssistingPersonDeclaration GetProto()
        {
            entInvestorPermitApplicationAssistingPersonDeclaration lentInvestorPermitApplicationAssistingPersonDeclaration = new entInvestorPermitApplicationAssistingPersonDeclaration();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationAssistingPersonDeclaration);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationAssistingPersonDeclaration);
            return lentInvestorPermitApplicationAssistingPersonDeclaration;
        }
    }
}
