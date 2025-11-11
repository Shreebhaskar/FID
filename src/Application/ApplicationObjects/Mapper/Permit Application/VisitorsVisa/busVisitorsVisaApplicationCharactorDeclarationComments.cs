using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationCharactorDeclarationComments
    {
        public void GetBus(entVisitorsVisaApplicationCharactorDeclarationComments aentVisitorsVisaApplicationCharactorDeclarationComments)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationCharactorDeclarationComments, this.idoBase);
        }


        public entVisitorsVisaApplicationCharactorDeclarationComments GetProto()
        {
            entVisitorsVisaApplicationCharactorDeclarationComments lentVisitorsVisaApplicationCharactorDeclarationComments = new entVisitorsVisaApplicationCharactorDeclarationComments();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationCharactorDeclarationComments);

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationCharactorDeclarationComments);

            return lentVisitorsVisaApplicationCharactorDeclarationComments;
        }

    }
}
