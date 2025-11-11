using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
  
    public partial class busWorkPermitApplicationDeclaration
    {
        public void GetBus(entWorkPermitApplicationDeclaration aentWorkPermitApplicationDeclaration)
        {
            Mapper.GetBus(aentWorkPermitApplicationDeclaration, this.idoBase);

            this.ibusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            if (aentWorkPermitApplicationDeclaration.PentWorkPermitApplicationDocuments != null)
            {
                //  entWorkPermitApplication aentWorkPermitApplication = new entWorkPermitApplication();
                this.ibusWorkPermitApplicationDocuments.GetBus(aentWorkPermitApplicationDeclaration.PentWorkPermitApplicationDocuments);
            }
        }
        public entWorkPermitApplicationDeclaration GetProto()
        {
            entWorkPermitApplicationDeclaration lentWorkPermitApplicationDeclaration = new entWorkPermitApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationDeclaration);


            if (this.ibusWorkPermitApplicationDocuments != null)
            {
                lentWorkPermitApplicationDeclaration.PentWorkPermitApplicationDocuments = new entWorkPermitApplicationDocuments();
                lentWorkPermitApplicationDeclaration.PentWorkPermitApplicationDocuments = this.ibusWorkPermitApplicationDocuments.GetProto();
            }
            else
            {
                lentWorkPermitApplicationDeclaration.PentWorkPermitApplicationDocuments = new entWorkPermitApplicationDocuments();
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationDeclaration);
            return lentWorkPermitApplicationDeclaration;
        }
    }
}
