using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationDeclaration
    {
        public void GetBus(entPiUpliftApplicationDeclaration aentPiUpliftApplicationDeclaration)
        {
            Mapper.GetBus(aentPiUpliftApplicationDeclaration, this.idoBase);
        }

        public entPiUpliftApplicationDeclaration GetProto()
        {
            entPiUpliftApplicationDeclaration lentPiUpliftApplicationDeclaration = new entPiUpliftApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationDeclaration);
            CommonMapper.SetMessages(this, lentPiUpliftApplicationDeclaration);

            return lentPiUpliftApplicationDeclaration;
        }
    }
}
