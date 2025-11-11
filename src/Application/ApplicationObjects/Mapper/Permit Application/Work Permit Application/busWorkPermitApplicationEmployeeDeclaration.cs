using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{ 
    public partial class busWorkPermitApplicationEmployeeDeclaration
    {
        public void GetBus(entWorkPermitApplicationEmployeeDeclaration aentWorkPermitApplicationEmployeeDeclaration)
        {
            Mapper.GetBus(aentWorkPermitApplicationEmployeeDeclaration, this.idoBase);
        }

        public entWorkPermitApplicationEmployeeDeclaration GetProto()
        {
            entWorkPermitApplicationEmployeeDeclaration lentWorkPermitApplicationEmployeeDeclaration = new entWorkPermitApplicationEmployeeDeclaration();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationEmployeeDeclaration);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationEmployeeDeclaration);
            return lentWorkPermitApplicationEmployeeDeclaration;
        }
    }
}
