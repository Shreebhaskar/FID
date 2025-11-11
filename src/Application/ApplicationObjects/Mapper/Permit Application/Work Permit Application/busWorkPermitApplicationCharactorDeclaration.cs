using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busWorkPermitApplicationCharactorDeclaration
    {
        public void GetBus(entWorkPermitApplicationCharactorDeclaration aentWorkPermitApplicationCharactorDeclaration)
        {
            Mapper.GetBus(aentWorkPermitApplicationCharactorDeclaration, this.idoBase);
        }
        public entWorkPermitApplicationCharactorDeclaration GetProto()
        {
            entWorkPermitApplicationCharactorDeclaration lentWorkPermitApplicationCharactorDeclaration = new entWorkPermitApplicationCharactorDeclaration();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationCharactorDeclaration);
            CommonMapper.SetMessages(this, lentWorkPermitApplicationCharactorDeclaration);
            return lentWorkPermitApplicationCharactorDeclaration;
        }
    }
}
