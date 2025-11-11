using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationDocuments
    {
        public void GetBus(entInvestorPermitApplicationDocuments aentInvestorPermitApplicationDocuments)
        {
            Mapper.GetBus(aentInvestorPermitApplicationDocuments, this.idoBase);

            if (aentInvestorPermitApplicationDocuments.PlstentInvestorPermitApplicationDocumentsDetail != null && aentInvestorPermitApplicationDocuments.PlstentInvestorPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationEmployeeDeclaration in aentInvestorPermitApplicationDocuments.PlstentInvestorPermitApplicationDocumentsDetail)
                {
                    busInvestorPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
                    lbusWorkPermitApplicationDocumentsDetail.GetBus(lPentWorkPermitApplicationEmployeeDeclaration);
                    this.ilstbusInvestorPermitApplicationDocumentsDetail.Add(lbusWorkPermitApplicationDocumentsDetail);
                }
            }

            if (aentInvestorPermitApplicationDocuments.PentDDLData != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentInvestorPermitApplicationDocuments.PentDDLData;
            }
        }

        public entInvestorPermitApplicationDocuments GetProto()
        {
            entInvestorPermitApplicationDocuments lentInvestorPermitApplicationDocuments = new entInvestorPermitApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationDocuments);

            if (this.ilstbusInvestorPermitApplicationDocumentsDetail != null && this.ilstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach (busInvestorPermitApplicationDocumentsDetail obj in this.ilstbusInvestorPermitApplicationDocumentsDetail)
                {
                    lentInvestorPermitApplicationDocuments.PlstentInvestorPermitApplicationDocumentsDetail.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentInvestorPermitApplicationDocuments.PentDDLData = new ITGCommonServiceContract.entDDLClass();
                lentInvestorPermitApplicationDocuments.PentDDLData = this.ientDDLClass;
            }
            else
            {
                lentInvestorPermitApplicationDocuments.PentDDLData = new ITGCommonServiceContract.entDDLClass();
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationDocuments);
            return lentInvestorPermitApplicationDocuments;
        }
    }
}
