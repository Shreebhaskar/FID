using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationPrimaryApplicantStayDetail
    {
        public void GetBus(entVisitorsVisaApplicationPrimaryApplicantStayDetail aentVisitorsVisaApplicationPrimaryApplicantStayDetail)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationPrimaryApplicantStayDetail, this.idoBase);

            this.ientStayAddressInFiji = new entAddress();
            if (aentVisitorsVisaApplicationPrimaryApplicantStayDetail.IentStayAddressInFiji != null)
            {
                this.ientStayAddressInFiji = aentVisitorsVisaApplicationPrimaryApplicantStayDetail.IentStayAddressInFiji;
            }
        }


        public entVisitorsVisaApplicationPrimaryApplicantStayDetail GetProto()
        {
            entVisitorsVisaApplicationPrimaryApplicantStayDetail lentVisitorsVisaApplicationPrimaryApplicantStayDetail = new entVisitorsVisaApplicationPrimaryApplicantStayDetail();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationPrimaryApplicantStayDetail);

            lentVisitorsVisaApplicationPrimaryApplicantStayDetail.IentStayAddressInFiji = new entAddress();
            if (this.ientStayAddressInFiji != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantStayDetail.IentStayAddressInFiji = this.ientStayAddressInFiji;
            }

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationPrimaryApplicantStayDetail);

            return lentVisitorsVisaApplicationPrimaryApplicantStayDetail;
        }
    }
}
