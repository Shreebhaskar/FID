using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationDeclaration
    {
        public void GetBus(entVisitorsVisaApplicationDeclaration aentVisitorsVisaApplicationDeclaration)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationDeclaration, this.idoBase);
        }


        public entVisitorsVisaApplicationDeclaration GetProto()
        {
            entVisitorsVisaApplicationDeclaration lentVisitorsVisaApplicationDeclaration = new entVisitorsVisaApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationDeclaration);

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationDeclaration);

            return lentVisitorsVisaApplicationDeclaration;
        }
    }
}
