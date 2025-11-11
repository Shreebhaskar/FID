using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationDeclaration
    {
        public void GetBus(entResidentPermitApplicationDeclaration aentResidentPermitApplicationDeclaration)
        {
            Mapper.GetBus(aentResidentPermitApplicationDeclaration, this.idoBase);
        }

        public entResidentPermitApplicationDeclaration GetProto()
        {
            entResidentPermitApplicationDeclaration lentResidentPermitApplicationDeclaration = new entResidentPermitApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationDeclaration);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationDeclaration);
            return lentResidentPermitApplicationDeclaration;
        }
    }
}
