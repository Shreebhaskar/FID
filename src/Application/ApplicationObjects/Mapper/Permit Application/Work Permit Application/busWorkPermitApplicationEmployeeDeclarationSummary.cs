using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busWorkPermitApplicationEmployeeDeclarationSummary
    {
        public void GetBus(entWorkPermitApplicationEmployeeDeclarationSummary aentWorkPermitApplicationEmployeeDeclarationSummary)
        {
            Mapper.GetBus(aentWorkPermitApplicationEmployeeDeclarationSummary, this.idoBase);
            if (aentWorkPermitApplicationEmployeeDeclarationSummary.PlstentWorkPermitApplicationEmployeeDeclaration != null && aentWorkPermitApplicationEmployeeDeclarationSummary.PlstentWorkPermitApplicationEmployeeDeclaration.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationEmployeeDeclaration in aentWorkPermitApplicationEmployeeDeclarationSummary.PlstentWorkPermitApplicationEmployeeDeclaration)
                {
                    busWorkPermitApplicationEmployeeDeclaration lbusWorkPermitApplicationEmployeeDeclaration = new busWorkPermitApplicationEmployeeDeclaration();
                    lbusWorkPermitApplicationEmployeeDeclaration.GetBus(lPentWorkPermitApplicationEmployeeDeclaration);
                    this.ilstbusWorkPermitApplicationEmployeeDeclaration.Add(lbusWorkPermitApplicationEmployeeDeclaration);
                }
            }
        }

        public entWorkPermitApplicationEmployeeDeclarationSummary GetProto()
        {
            entWorkPermitApplicationEmployeeDeclarationSummary lentWorkPermitApplicationEmployeeDeclarationSummary = new entWorkPermitApplicationEmployeeDeclarationSummary();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationEmployeeDeclarationSummary);

            if (this.ilstbusWorkPermitApplicationEmployeeDeclaration != null && this.ilstbusWorkPermitApplicationEmployeeDeclaration.Count > 0)
            {
                foreach (busWorkPermitApplicationEmployeeDeclaration obj in this.ilstbusWorkPermitApplicationEmployeeDeclaration)
                {
                    lentWorkPermitApplicationEmployeeDeclarationSummary.PlstentWorkPermitApplicationEmployeeDeclaration.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationEmployeeDeclarationSummary);
            return lentWorkPermitApplicationEmployeeDeclarationSummary;
        }
    }
}
