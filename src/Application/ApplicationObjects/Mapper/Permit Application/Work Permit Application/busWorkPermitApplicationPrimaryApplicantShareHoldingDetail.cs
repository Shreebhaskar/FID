using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
   
    public partial class busWorkPermitApplicationPrimaryApplicantShareHoldingDetail
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantShareHoldingDetail aentWorkPermitApplicationPrimaryApplicantShareHoldingDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantShareHoldingDetail, this.idoBase);
        }

        public entWorkPermitApplicationPrimaryApplicantShareHoldingDetail GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantShareHoldingDetail lentWorkPermitApplicationPrimaryApplicantShareHoldingDetail = new entWorkPermitApplicationPrimaryApplicantShareHoldingDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantShareHoldingDetail);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantShareHoldingDetail);
            return lentWorkPermitApplicationPrimaryApplicantShareHoldingDetail;
        }
    }
}
