using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationShareHoldingStructureDetail
    {
        public void GetBus(entInvestorPermitApplicationShareHoldingStructureDetail aentInvestorPermitApplicationShareHoldingStructureDetail)
        {
            Mapper.GetBus(aentInvestorPermitApplicationShareHoldingStructureDetail, this.idoBase);
        }

        public entInvestorPermitApplicationShareHoldingStructureDetail GetProto()
        {
            entInvestorPermitApplicationShareHoldingStructureDetail lentInvestorPermitApplicationShareHoldingStructureDetail = new entInvestorPermitApplicationShareHoldingStructureDetail();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationShareHoldingStructureDetail);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationShareHoldingStructureDetail);
            return lentInvestorPermitApplicationShareHoldingStructureDetail;
        }

        public entInvestorPermitApplicationShareHoldingStructureDetailList GetProto(List<busInvestorPermitApplicationShareHoldingStructureDetail> lstbusInvestorPermitApplicationShareHoldingStructureDetail)
        {
            entInvestorPermitApplicationShareHoldingStructureDetailList lentInvestorPermitApplicationShareHoldingStructureDetailList = new entInvestorPermitApplicationShareHoldingStructureDetailList();
            foreach (busInvestorPermitApplicationShareHoldingStructureDetail lbusInvestorPermitApplicationShareHoldingStructureDetail in lstbusInvestorPermitApplicationShareHoldingStructureDetail)
            {
                lentInvestorPermitApplicationShareHoldingStructureDetailList.PlstentInvestorPermitApplicationShareHoldingStructureDetail.Add(lbusInvestorPermitApplicationShareHoldingStructureDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationShareHoldingStructureDetailList);
            return lentInvestorPermitApplicationShareHoldingStructureDetailList;
        }
    }
}
