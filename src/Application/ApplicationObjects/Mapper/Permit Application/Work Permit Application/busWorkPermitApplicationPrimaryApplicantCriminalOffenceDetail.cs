using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
 
    public partial class busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail aentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail, this.idoBase);
        }

        public entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);
            return lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail;
        }

        public entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList GetProto(List<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail> lstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail)
        {
            entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList = new entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList();
            foreach (busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail in lstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail)
            {
                lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList.PlstentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.Add(lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList);
            return lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList;
        }
    }
}
