using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationPrimaryApplicantDependentsDetail
    {
        public void GetBus(entVisitorsVisaApplicationPrimaryApplicantDependentsDetail aentVisitorsVisaApplicationPrimaryApplicantDependentsDetail)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationPrimaryApplicantDependentsDetail, this.idoBase);
        }

        public entVisitorsVisaApplicationPrimaryApplicantDependentsDetail GetProto()
        {
            entVisitorsVisaApplicationPrimaryApplicantDependentsDetail lentVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new entVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationPrimaryApplicantDependentsDetail);

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationPrimaryApplicantDependentsDetail);

            return lentVisitorsVisaApplicationPrimaryApplicantDependentsDetail;
        }

        public entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList GetProto(List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail)
        {
            entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList = new entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList();
            foreach (busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail in lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList.PlstentVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Add(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList);
            return lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList;
        }


    }
}



    
