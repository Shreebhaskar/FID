using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
 
    public partial class busWorkPermitApplicationLocalPersonAndPositionDetail
    {
        public void GetBus(entWorkPermitApplicationLocalPersonAndPositionDetail aentbusWorkPermitApplicationLocalPersonAndPositionDetail)
        {
            Mapper.GetBus(aentbusWorkPermitApplicationLocalPersonAndPositionDetail, this.idoBase);

            this.ibusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            if (aentbusWorkPermitApplicationLocalPersonAndPositionDetail.PentWorkPermitApplicationDocuments != null)
            {
                ibusWorkPermitApplicationDocuments.GetBus(aentbusWorkPermitApplicationLocalPersonAndPositionDetail.PentWorkPermitApplicationDocuments);
            }
        }

        public entWorkPermitApplicationLocalPersonAndPositionDetail GetProto()
        {
            entWorkPermitApplicationLocalPersonAndPositionDetail lentbusWorkPermitApplicationLocalPersonAndPositionDetail = new entWorkPermitApplicationLocalPersonAndPositionDetail();
            Mapper.GetProto(this.idoBase, lentbusWorkPermitApplicationLocalPersonAndPositionDetail);

            lentbusWorkPermitApplicationLocalPersonAndPositionDetail.PentWorkPermitApplicationDocuments = new entWorkPermitApplicationDocuments();
            if (this.ibusWorkPermitApplicationDocuments != null && this.ibusWorkPermitApplicationDocuments.idoBase != null)
            {
                lentbusWorkPermitApplicationLocalPersonAndPositionDetail.PentWorkPermitApplicationDocuments = this.ibusWorkPermitApplicationDocuments.GetProto();
            }

            CommonMapper.SetMessages(this, lentbusWorkPermitApplicationLocalPersonAndPositionDetail);
            return lentbusWorkPermitApplicationLocalPersonAndPositionDetail;
        }

        public entWorkPermitApplicationLocalPersonAndPositionDetailList GetProto(List<busWorkPermitApplicationLocalPersonAndPositionDetail> lstbusWorkPermitApplicationLocalPersonAndPositionDetail)
        {
            entWorkPermitApplicationLocalPersonAndPositionDetailList lentWorkPermitApplicationLocalPersonAndPositionDetailList = new entWorkPermitApplicationLocalPersonAndPositionDetailList();
            foreach(busWorkPermitApplicationLocalPersonAndPositionDetail lbusWorkPermitApplicationLocalPersonAndPositionDetail in lstbusWorkPermitApplicationLocalPersonAndPositionDetail)
            {
                lentWorkPermitApplicationLocalPersonAndPositionDetailList.PlstentWorkPermitApplicationLocalPersonAndPositionDetail.Add(lbusWorkPermitApplicationLocalPersonAndPositionDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationLocalPersonAndPositionDetailList);
            return lentWorkPermitApplicationLocalPersonAndPositionDetailList;
        }
    }
}
