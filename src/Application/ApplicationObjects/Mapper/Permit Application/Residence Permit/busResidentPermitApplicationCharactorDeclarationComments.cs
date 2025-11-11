using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationCharactorDeclarationComments
    {
        public void GetBus(entResidentPermitApplicationCharactorDeclarationComments aentResidentPermitApplicationCharactorDeclarationComments)
        {
            Mapper.GetBus(aentResidentPermitApplicationCharactorDeclarationComments, this.idoBase);
        }

        public entResidentPermitApplicationCharactorDeclarationComments GetProto()
        {
            entResidentPermitApplicationCharactorDeclarationComments lentResidentPermitApplicationCharactorDeclarationComments = new entResidentPermitApplicationCharactorDeclarationComments();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationCharactorDeclarationComments);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationCharactorDeclarationComments);
            return lentResidentPermitApplicationCharactorDeclarationComments;
        }
    }

}
