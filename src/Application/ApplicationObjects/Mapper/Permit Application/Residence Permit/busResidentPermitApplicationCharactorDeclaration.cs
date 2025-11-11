using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationCharactorDeclaration
    {
        public void GetBus(entResidentPermitApplicationCharactorDeclaration aentResidentPermitApplicationCharactorDeclaration)
        {
            Mapper.GetBus(aentResidentPermitApplicationCharactorDeclaration, this.idoBase);
        }

        public entResidentPermitApplicationCharactorDeclaration GetProto()
        {
            entResidentPermitApplicationCharactorDeclaration lentResidentPermitApplicationCharactorDeclaration = new entResidentPermitApplicationCharactorDeclaration();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationCharactorDeclaration);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationCharactorDeclaration);
            return lentResidentPermitApplicationCharactorDeclaration;
        }
    }

}
