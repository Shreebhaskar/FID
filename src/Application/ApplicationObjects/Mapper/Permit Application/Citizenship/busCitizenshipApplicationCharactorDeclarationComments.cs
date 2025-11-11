using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationCharactorDeclarationComments
    {
        public void GetBus(entCitizenshipApplicationCharactorDeclarationComments aentCitizenshipApplicationCharactorDeclarationComments)
        {
            Mapper.GetBus(aentCitizenshipApplicationCharactorDeclarationComments, this.idoBase);
        }

        public entCitizenshipApplicationCharactorDeclarationComments GetProto()
        {
            entCitizenshipApplicationCharactorDeclarationComments lentCitizenshipApplicationCharactorDeclarationComments = new entCitizenshipApplicationCharactorDeclarationComments();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationCharactorDeclarationComments);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationCharactorDeclarationComments);

            return lentCitizenshipApplicationCharactorDeclarationComments;
        }
    }
}
