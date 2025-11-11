using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
   
    public partial class busWorkPermitApplicationEmployeeContractDetail
    {
        public void GetBus(entWorkPermitApplicationEmployeeContractDetail aentWorkPermitApplicationEmployeeContractDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationEmployeeContractDetail, this.idoBase);

            if (aentWorkPermitApplicationEmployeeContractDetail.PlstentWorkPermitApplicationEmployeeContractBenefitDetail != null && aentWorkPermitApplicationEmployeeContractDetail.PlstentWorkPermitApplicationEmployeeContractBenefitDetail.Count > 0)
            {
                foreach (var lentWorkPermitApplicationEmployeeContractBenefitDetail in aentWorkPermitApplicationEmployeeContractDetail.PlstentWorkPermitApplicationEmployeeContractBenefitDetail)
                {
                    busWorkPermitApplicationEmployeeContractBenefitDetail lbusWorkPermitApplicationEmployeeContractBenefitDetail = new busWorkPermitApplicationEmployeeContractBenefitDetail();
                    lbusWorkPermitApplicationEmployeeContractBenefitDetail.GetBus(lentWorkPermitApplicationEmployeeContractBenefitDetail);
                    this.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail.Add(lbusWorkPermitApplicationEmployeeContractBenefitDetail);
                }
            }
        }

        public entWorkPermitApplicationEmployeeContractDetail GetProto()
        {
            entWorkPermitApplicationEmployeeContractDetail lentWorkPermitApplicationEmployeeContractDetail = new entWorkPermitApplicationEmployeeContractDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationEmployeeContractDetail);


            if (this.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail != null && this.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail.Count > 0)
            {
                foreach (busWorkPermitApplicationEmployeeContractBenefitDetail obj in this.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail)
                {
                    lentWorkPermitApplicationEmployeeContractDetail.PlstentWorkPermitApplicationEmployeeContractBenefitDetail.Add(obj.GetProto());
                }
            }


            CommonMapper.SetMessages(this, lentWorkPermitApplicationEmployeeContractDetail);
            return lentWorkPermitApplicationEmployeeContractDetail;
        }
    }
}
