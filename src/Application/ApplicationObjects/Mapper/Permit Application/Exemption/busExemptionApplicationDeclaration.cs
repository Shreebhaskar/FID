using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationDeclaration
    {
        public void GetBus(entExemptionApplicationDeclaration aentExemptionApplicationDeclaration)
        {
            Mapper.GetBus(aentExemptionApplicationDeclaration, this.idoBase);

            this.ibusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
            if (aentExemptionApplicationDeclaration.PentExemptionApplicationDocuments != null)
            {
                //  entExemptionApplication aentExemptionApplication = new entExemptionApplication();
                this.ibusExemptionApplicationDocuments.GetBus(aentExemptionApplicationDeclaration.PentExemptionApplicationDocuments);
            }
        }
        public entExemptionApplicationDeclaration GetProto()
        {
            entExemptionApplicationDeclaration lentExemptionApplicationDeclaration = new entExemptionApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationDeclaration);


            if (this.ibusExemptionApplicationDocuments != null)
            {
                lentExemptionApplicationDeclaration.PentExemptionApplicationDocuments = new entExemptionApplicationDocuments();
                lentExemptionApplicationDeclaration.PentExemptionApplicationDocuments = this.ibusExemptionApplicationDocuments.GetProto();
            }
            else
            {
                lentExemptionApplicationDeclaration.PentExemptionApplicationDocuments = new entExemptionApplicationDocuments();
            }

            CommonMapper.SetMessages(this, lentExemptionApplicationDeclaration);
            return lentExemptionApplicationDeclaration;
        }
    }
}
