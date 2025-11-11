using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantContactDetailInFiji 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantContactDetailInFiji aentStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantContactDetailInFiji, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantContactDetailInFiji.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentStudyPermitApplicationPrimaryApplicantContactDetailInFiji.IentResidentialAddress;
            }
        }

        public entStudyPermitApplicationPrimaryApplicantContactDetailInFiji GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantContactDetailInFiji lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new entStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji);

            lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji.IentResidentialAddress = this.ientResidentialAddress;
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji);
            return lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji;
        }

        public entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList GetProto(List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji, busStudyPermitApplicationPrimaryApplicantContactDetailInFiji abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList lentStudyPermitApplicationPrimaryApplicantContactDetailInFijiList = new entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList();
            foreach (busStudyPermitApplicationPrimaryApplicantContactDetailInFiji lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji in lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
            {
                lentStudyPermitApplicationPrimaryApplicantContactDetailInFijiList.PlstentStudyPermitApplicationPrimaryApplicantContactDetailInFiji.Add(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto());
            }

            CommonMapper.SetMessages(abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji, lentStudyPermitApplicationPrimaryApplicantContactDetailInFijiList);
            return lentStudyPermitApplicationPrimaryApplicantContactDetailInFijiList;
        }
    }
}
