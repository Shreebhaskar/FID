using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
  
    public partial class busWorkPermitApplicationPrimaryApplicantQualification
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantQualification aentWorkPermitApplicationPrimaryApplicantQualification)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantQualification, this.idoBase);
        }
        public entWorkPermitApplicationPrimaryApplicantQualification GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantQualification lentWorkPermitApplicationPrimaryApplicantQualification = new entWorkPermitApplicationPrimaryApplicantQualification();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantQualification);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantQualification);
            return lentWorkPermitApplicationPrimaryApplicantQualification;
        }
        public entWorkPermitApplicationPrimaryApplicantQualificationList GetProto(List<busWorkPermitApplicationPrimaryApplicantQualification> lstbusWorkPermitApplicationPrimaryApplicantQualification)
        {
            entWorkPermitApplicationPrimaryApplicantQualificationList lentWorkPermitApplicationPrimaryApplicantQualificationList = new entWorkPermitApplicationPrimaryApplicantQualificationList();
            foreach (busWorkPermitApplicationPrimaryApplicantQualification lbusWorkPermitApplicationPrimaryApplicantQualification in lstbusWorkPermitApplicationPrimaryApplicantQualification)
            {
                lentWorkPermitApplicationPrimaryApplicantQualificationList.PlstentWorkPermitApplicationPrimaryApplicantQualification.Add(lbusWorkPermitApplicationPrimaryApplicantQualification.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantQualificationList);
            return lentWorkPermitApplicationPrimaryApplicantQualificationList;
        }        

    }
}
