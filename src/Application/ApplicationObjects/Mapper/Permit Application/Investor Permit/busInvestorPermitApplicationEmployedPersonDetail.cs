using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationEmployedPersonDetail
    {
        public void GetBus(entInvestorPermitApplicationEmployedPersonDetail aentInvestorPermitApplicationEmployedPersonDetail)
        {
            Mapper.GetBus(aentInvestorPermitApplicationEmployedPersonDetail, this.idoBase);
        }

        public entInvestorPermitApplicationEmployedPersonDetail GetProto()
        {
            entInvestorPermitApplicationEmployedPersonDetail lentInvestorPermitApplicationEmployedPersonDetail = new entInvestorPermitApplicationEmployedPersonDetail();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationEmployedPersonDetail);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationEmployedPersonDetail);
            return lentInvestorPermitApplicationEmployedPersonDetail;
        }

        public entInvestorPermitApplicationEmployedPersonDetailList GetProto(List<busInvestorPermitApplicationEmployedPersonDetail> lstbusInvestorPermitApplicationEmployedPersonDetail)
        {
            entInvestorPermitApplicationEmployedPersonDetailList lentInvestorPermitApplicationEmployedPersonDetailList = new entInvestorPermitApplicationEmployedPersonDetailList();
            foreach (busInvestorPermitApplicationEmployedPersonDetail lbusInvestorPermitApplicationEmployedPersonDetail in lstbusInvestorPermitApplicationEmployedPersonDetail)
            {
                lentInvestorPermitApplicationEmployedPersonDetailList.PlstentInvestorPermitApplicationEmployedPersonDetail.Add(lbusInvestorPermitApplicationEmployedPersonDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationEmployedPersonDetailList);
            return lentInvestorPermitApplicationEmployedPersonDetailList;
        }
    }
}
