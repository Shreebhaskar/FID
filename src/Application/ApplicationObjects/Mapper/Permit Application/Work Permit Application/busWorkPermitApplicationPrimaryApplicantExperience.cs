using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{ 
  
    public partial class busWorkPermitApplicationPrimaryApplicantExperience
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantExperience aentWorkPermitApplicationPrimaryApplicantExperience)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantExperience, this.idoBase);
        }
        public entWorkPermitApplicationPrimaryApplicantExperience GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantExperience lentWorkPermitApplicationPrimaryApplicantExperience = new entWorkPermitApplicationPrimaryApplicantExperience();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantExperience);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantExperience);
            return lentWorkPermitApplicationPrimaryApplicantExperience;
        }
        public entWorkPermitApplicationPrimaryApplicantExperienceList GetProto(List<busWorkPermitApplicationPrimaryApplicantExperience> lstbusWorkPermitApplicationPrimaryApplicantExperience)
        {
            entWorkPermitApplicationPrimaryApplicantExperienceList lentWorkPermitApplicationPrimaryApplicantExperienceList = new entWorkPermitApplicationPrimaryApplicantExperienceList();
            foreach (busWorkPermitApplicationPrimaryApplicantExperience lbusWorkPermitApplicationPrimaryApplicantExperience in lstbusWorkPermitApplicationPrimaryApplicantExperience)
            {
                lentWorkPermitApplicationPrimaryApplicantExperienceList.PlstentWorkPermitApplicationPrimaryApplicantExperience.Add(lbusWorkPermitApplicationPrimaryApplicantExperience.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantExperienceList);
            return lentWorkPermitApplicationPrimaryApplicantExperienceList;
        }
    }
}
