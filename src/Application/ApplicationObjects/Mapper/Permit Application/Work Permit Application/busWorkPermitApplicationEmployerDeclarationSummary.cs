using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{

    
    public partial class busWorkPermitApplicationEmployerDeclarationSummary
    {
        public void GetBus(entWorkPermitApplicationEmployerDeclarationSummary aentbusWorkPermitApplicationEmployerDeclarationSummary)
        {
            Mapper.GetBus(aentbusWorkPermitApplicationEmployerDeclarationSummary, this.idoBase);
            if (aentbusWorkPermitApplicationEmployerDeclarationSummary.PlstentWorkPermitApplicationEmployerDeclaration != null && aentbusWorkPermitApplicationEmployerDeclarationSummary.PlstentWorkPermitApplicationEmployerDeclaration.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationEmployerDeclaration in aentbusWorkPermitApplicationEmployerDeclarationSummary.PlstentWorkPermitApplicationEmployerDeclaration)
                {
                    busWorkPermitApplicationEmployerDeclaration lbusWorkPermitApplicationEmployerDeclarationSummary = new busWorkPermitApplicationEmployerDeclaration();
                    lbusWorkPermitApplicationEmployerDeclarationSummary.GetBus(lPentWorkPermitApplicationEmployerDeclaration);
                    this.ilstbusWorkPermitApplicationEmployerDeclaration.Add(lbusWorkPermitApplicationEmployerDeclarationSummary);
                }
            }
        }

        public entWorkPermitApplicationEmployerDeclarationSummary GetProto()
        {
            entWorkPermitApplicationEmployerDeclarationSummary lentbusWorkPermitApplicationEmployerDeclarationSummary = new entWorkPermitApplicationEmployerDeclarationSummary();
            Mapper.GetProto(this.idoBase, lentbusWorkPermitApplicationEmployerDeclarationSummary);
            if (this.ilstbusWorkPermitApplicationEmployerDeclaration != null && this.ilstbusWorkPermitApplicationEmployerDeclaration.Count > 0)
            {
                foreach (busWorkPermitApplicationEmployerDeclaration obj in this.ilstbusWorkPermitApplicationEmployerDeclaration)
                {
                    lentbusWorkPermitApplicationEmployerDeclarationSummary.PlstentWorkPermitApplicationEmployerDeclaration.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentbusWorkPermitApplicationEmployerDeclarationSummary);
            return lentbusWorkPermitApplicationEmployerDeclarationSummary;
        }
    }
}
