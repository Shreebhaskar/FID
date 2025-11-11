using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail
    {
        public void GetBus(entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail aentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail, this.idoBase);
        }

        public entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail GetProto()
        {
            entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail);

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail);

            return lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail;
        }


        public entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList GetProto(List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail)
        {
            entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList = new entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList();
            foreach (busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail in lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail)
            {
                lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList.PlstentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.Add(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList);
            return lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList;
        }
    }
}
