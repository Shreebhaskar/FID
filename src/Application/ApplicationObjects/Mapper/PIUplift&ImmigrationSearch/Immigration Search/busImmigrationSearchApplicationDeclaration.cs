using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationDeclaration
    {
        public void GetBus(entImmigrationSearchApplicationDeclaration aentImmigrationSearchApplicationDeclaration)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationDeclaration, this.idoBase);
        }

        public entImmigrationSearchApplicationDeclaration GetProto()
        {
            entImmigrationSearchApplicationDeclaration lentImmigrationSearchApplicationDeclaration = new entImmigrationSearchApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationDeclaration);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationDeclaration);

            return lentImmigrationSearchApplicationDeclaration;
        }
    }
}
