using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationCharactorDeclaration
    {
        public void GetBus(entCitizenshipApplicationCharactorDeclaration aentCitizenshipApplicationCharactorDeclaration)
        {
            Mapper.GetBus(aentCitizenshipApplicationCharactorDeclaration, this.idoBase);
        }

        public entCitizenshipApplicationCharactorDeclaration GetProto()
        {
            entCitizenshipApplicationCharactorDeclaration lentCitizenshipApplicationCharactorDeclaration = new entCitizenshipApplicationCharactorDeclaration();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationCharactorDeclaration);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationCharactorDeclaration);

            return lentCitizenshipApplicationCharactorDeclaration;
        }
    }
}
