using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationDeclaration
    {
        public void GetBus(entInvestorPermitApplicationDeclaration aentInvestorPermitApplicationDeclaration)
        {
            Mapper.GetBus(aentInvestorPermitApplicationDeclaration, this.idoBase);
        }

        public entInvestorPermitApplicationDeclaration GetProto()
        {
            entInvestorPermitApplicationDeclaration lentInvestorPermitApplicationDeclaration = new entInvestorPermitApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationDeclaration);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationDeclaration);
            return lentInvestorPermitApplicationDeclaration;
        }
    }
}
