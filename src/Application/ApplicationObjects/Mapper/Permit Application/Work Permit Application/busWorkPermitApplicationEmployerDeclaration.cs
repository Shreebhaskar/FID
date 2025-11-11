using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
 
    public partial class busWorkPermitApplicationEmployerDeclaration
    {
        public void GetBus(entWorkPermitApplicationEmployerDeclaration aentWorkPermitApplicationEmployerDeclaration)
        {
            Mapper.GetBus(aentWorkPermitApplicationEmployerDeclaration, this.idoBase);
        }

        public entWorkPermitApplicationEmployerDeclaration GetProto()
        {
            entWorkPermitApplicationEmployerDeclaration lentWorkPermitApplicationEmployerDeclaration = new entWorkPermitApplicationEmployerDeclaration();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationEmployerDeclaration);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationEmployerDeclaration);
            return lentWorkPermitApplicationEmployerDeclaration;
        }
    }
}
