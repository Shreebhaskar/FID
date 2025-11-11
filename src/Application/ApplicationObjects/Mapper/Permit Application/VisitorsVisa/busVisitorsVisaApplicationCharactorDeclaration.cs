using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial  class busVisitorsVisaApplicationCharactorDeclaration
    {
        public void GetBus(entVisitorsVisaApplicationCharactorDeclaration aentVisitorsVisaApplicationCharactorDeclaration)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationCharactorDeclaration, this.idoBase);
        }


        public entVisitorsVisaApplicationCharactorDeclaration GetProto()
        {
            entVisitorsVisaApplicationCharactorDeclaration lentVisitorsVisaApplicationCharactorDeclaration = new entVisitorsVisaApplicationCharactorDeclaration();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationCharactorDeclaration);

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationCharactorDeclaration);

            return lentVisitorsVisaApplicationCharactorDeclaration;
        }

    }
}
