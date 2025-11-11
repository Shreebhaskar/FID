using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationCharacterDeclaration
    {
        public void GetBus(entInvestorPermitApplicationCharacterDeclaration aentInvestorPermitApplicationCharacterDeclaration)
        {
            Mapper.GetBus(aentInvestorPermitApplicationCharacterDeclaration, this.idoBase);
        }

        public entInvestorPermitApplicationCharacterDeclaration GetProto()
        {
            entInvestorPermitApplicationCharacterDeclaration lentInvestorPermitApplicationCharacterDeclaration = new entInvestorPermitApplicationCharacterDeclaration();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationCharacterDeclaration);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationCharacterDeclaration);
            return lentInvestorPermitApplicationCharacterDeclaration;
        }
    }
}
