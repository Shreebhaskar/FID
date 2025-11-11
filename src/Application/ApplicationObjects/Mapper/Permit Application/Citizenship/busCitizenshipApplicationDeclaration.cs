using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationDeclaration
    {
        public void GetBus(entCitizenshipApplicationDeclaration aentCitizenshipApplicationDeclaration)
        {
            Mapper.GetBus(aentCitizenshipApplicationDeclaration, this.idoBase);
        }

        public entCitizenshipApplicationDeclaration GetProto()
        {
            entCitizenshipApplicationDeclaration lentCitizenshipApplicationDeclaration = new entCitizenshipApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationDeclaration);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationDeclaration);

            return lentCitizenshipApplicationDeclaration;
        }
    }
}
