using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
 

    public partial class busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantPreviousVisitDetail aentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail, this.idoBase);
        }

        public entWorkPermitApplicationPrimaryApplicantPreviousVisitDetail GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantPreviousVisitDetail lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = new entWorkPermitApplicationPrimaryApplicantPreviousVisitDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail);
            return lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail;
        }

        public entWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList GetProto(List<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail> lstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail)
        {
            entWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList = new entWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList();
            foreach (busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail in lstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail)
            {
                lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList.PlstentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.Add(lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList);
            return lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList;
        }
    }
}
