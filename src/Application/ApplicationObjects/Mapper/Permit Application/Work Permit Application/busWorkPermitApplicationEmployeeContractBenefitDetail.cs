using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
   
    public partial class busWorkPermitApplicationEmployeeContractBenefitDetail
    {
        public void GetBus(entWorkPermitApplicationEmployeeContractBenefitDetail aentWorkPermitApplicationEmployeeContractBenefitDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationEmployeeContractBenefitDetail, this.idoBase);           
        }

        public entWorkPermitApplicationEmployeeContractBenefitDetail GetProto()
        {
            entWorkPermitApplicationEmployeeContractBenefitDetail lentWorkPermitApplicationEmployeeContractBenefitDetail = new entWorkPermitApplicationEmployeeContractBenefitDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationEmployeeContractBenefitDetail);


            CommonMapper.SetMessages(this, lentWorkPermitApplicationEmployeeContractBenefitDetail);
            return lentWorkPermitApplicationEmployeeContractBenefitDetail;
        }
    }
}
