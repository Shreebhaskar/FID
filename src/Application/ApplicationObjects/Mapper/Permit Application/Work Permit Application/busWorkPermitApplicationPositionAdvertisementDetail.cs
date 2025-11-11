using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
   
    public partial class busWorkPermitApplicationPositionAdvertisementDetail
    {
        public void GetBus(entWorkPermitApplicationPositionAdvertisementDetail aentWorkPermitApplicationPositionAdvertisementDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationPositionAdvertisementDetail, this.idoBase);
        }

        public entWorkPermitApplicationPositionAdvertisementDetail GetProto()
        {
            entWorkPermitApplicationPositionAdvertisementDetail lentWorkPermitApplicationPositionAdvertisementDetail = new entWorkPermitApplicationPositionAdvertisementDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPositionAdvertisementDetail);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPositionAdvertisementDetail);
            return lentWorkPermitApplicationPositionAdvertisementDetail;
        }

        public entWorkPermitApplicationPositionAdvertisementDetailList GetProto(List<busWorkPermitApplicationPositionAdvertisementDetail> lstbusWorkPermitApplicationPositionAdvertisementDetail)
        {
            entWorkPermitApplicationPositionAdvertisementDetailList lentWorkPermitApplicationPositionAdvertisementDetailList = new entWorkPermitApplicationPositionAdvertisementDetailList();
            foreach (busWorkPermitApplicationPositionAdvertisementDetail lbusWorkPermitApplicationPositionAdvertisementDetail in lstbusWorkPermitApplicationPositionAdvertisementDetail)
            {
                lentWorkPermitApplicationPositionAdvertisementDetailList.PlstentWorkPermitApplicationPositionAdvertisementDetail.Add(lbusWorkPermitApplicationPositionAdvertisementDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPositionAdvertisementDetailList);
            return lentWorkPermitApplicationPositionAdvertisementDetailList;
        }
    }
}
