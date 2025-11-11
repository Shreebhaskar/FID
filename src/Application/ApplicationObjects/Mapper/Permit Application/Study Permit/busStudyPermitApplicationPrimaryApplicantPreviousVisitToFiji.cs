using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji aentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji, this.idoBase);
        }

        public entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji);
            return lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji;
        }

        public entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList GetProto(List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji,busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList = new entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList();
            foreach (busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji in lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji)
            {
                lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList.PlstentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.Add(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto());
            }

            CommonMapper.SetMessages(abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji, lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList);
            return lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList;
        }
    }
}
