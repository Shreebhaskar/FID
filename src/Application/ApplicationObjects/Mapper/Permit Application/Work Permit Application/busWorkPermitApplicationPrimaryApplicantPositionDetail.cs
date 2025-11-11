using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
 
    public partial class busWorkPermitApplicationPrimaryApplicantPositionDetail
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantPositionDetail aentWorkPermitApplicationPrimaryApplicantPositionDetail)
        {
            //entWorkPermitApplicationPrimaryApplicantPositionDetail lentWorkPermitApplicationPrimaryApplicantPositionDetail = new entWorkPermitApplicationPrimaryApplicantPositionDetail();
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantPositionDetail, this.idoBase);

            if (aentWorkPermitApplicationPrimaryApplicantPositionDetail.PlstentWorkPermitApplicationLocalPersonAndPositionDetail != null && aentWorkPermitApplicationPrimaryApplicantPositionDetail.PlstentWorkPermitApplicationLocalPersonAndPositionDetail.Count > 0)
            {
                foreach (var lentWorkPermitApplicationLocalPersonAndPositionDetail in aentWorkPermitApplicationPrimaryApplicantPositionDetail.PlstentWorkPermitApplicationLocalPersonAndPositionDetail)
                {
                    busWorkPermitApplicationLocalPersonAndPositionDetail lbusWorkPermitApplicationLocalPersonAndPositionDetail = new busWorkPermitApplicationLocalPersonAndPositionDetail();
                    lbusWorkPermitApplicationLocalPersonAndPositionDetail.GetBus(lentWorkPermitApplicationLocalPersonAndPositionDetail);
                    this.ilstbusWorkPermitApplicationLocalPersonAndPositionDetail.Add(lbusWorkPermitApplicationLocalPersonAndPositionDetail);
                }
            }

            if (aentWorkPermitApplicationPrimaryApplicantPositionDetail.PlstentWorkPermitApplicationPositionAdvertisementDetail != null && aentWorkPermitApplicationPrimaryApplicantPositionDetail.PlstentWorkPermitApplicationPositionAdvertisementDetail.Count > 0)
            {
                foreach (var lentWorkPermitApplicationPositionAdvertisementDetail in aentWorkPermitApplicationPrimaryApplicantPositionDetail.PlstentWorkPermitApplicationPositionAdvertisementDetail)
                {
                    busWorkPermitApplicationPositionAdvertisementDetail lbusWorkPermitApplicationPositionAdvertisementDetail = new busWorkPermitApplicationPositionAdvertisementDetail();
                    lbusWorkPermitApplicationPositionAdvertisementDetail.GetBus(lentWorkPermitApplicationPositionAdvertisementDetail);
                    this.ilstbusWorkPermitApplicationPositionAdvertisementDetail.Add(lbusWorkPermitApplicationPositionAdvertisementDetail);
                }
            }
        }

        public entWorkPermitApplicationPrimaryApplicantPositionDetail GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantPositionDetail lentWorkPermitApplicationPrimaryApplicantPositionDetail = new entWorkPermitApplicationPrimaryApplicantPositionDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantPositionDetail);

            if (this.ilstbusWorkPermitApplicationLocalPersonAndPositionDetail != null && this.ilstbusWorkPermitApplicationLocalPersonAndPositionDetail.Count > 0)
            {
                foreach (busWorkPermitApplicationLocalPersonAndPositionDetail obj in this.ilstbusWorkPermitApplicationLocalPersonAndPositionDetail)
                {
                    lentWorkPermitApplicationPrimaryApplicantPositionDetail.PlstentWorkPermitApplicationLocalPersonAndPositionDetail.Add(obj.GetProto());
                }
            }
            if (this.ilstbusWorkPermitApplicationPositionAdvertisementDetail != null && this.ilstbusWorkPermitApplicationPositionAdvertisementDetail.Count > 0)
            {
                foreach (busWorkPermitApplicationPositionAdvertisementDetail obj in this.ilstbusWorkPermitApplicationPositionAdvertisementDetail)
                {
                    lentWorkPermitApplicationPrimaryApplicantPositionDetail.PlstentWorkPermitApplicationPositionAdvertisementDetail.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantPositionDetail);
            return lentWorkPermitApplicationPrimaryApplicantPositionDetail;
        }
    }
}
