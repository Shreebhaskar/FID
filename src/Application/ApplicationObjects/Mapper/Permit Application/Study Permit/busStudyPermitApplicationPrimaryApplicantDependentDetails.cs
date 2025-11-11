using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantDependentDetails 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantDependentDetails aentStudyPermitApplicationPrimaryApplicantDependentDetails)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantDependentDetails, this.idoBase);
        }

        public entStudyPermitApplicationPrimaryApplicantDependentDetails GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantDependentDetails lentStudyPermitApplicationPrimaryApplicantDependentDetails = new entStudyPermitApplicationPrimaryApplicantDependentDetails();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantDependentDetails);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantDependentDetails);
            return lentStudyPermitApplicationPrimaryApplicantDependentDetails;
        }

        public entStudyPermitApplicationPrimaryApplicantDependentDetailsList GetProto(List<busStudyPermitApplicationPrimaryApplicantDependentDetails> lstbusStudyPermitApplicationPrimaryApplicantDependentDetails, busStudyPermitApplicationPrimaryApplicantDependentDetails llbusStudyPermitApplicationPrimaryApplicantDependentDetails)
        {
            entStudyPermitApplicationPrimaryApplicantDependentDetailsList lentStudyPermitApplicationPrimaryApplicantDependentDetailsList = new entStudyPermitApplicationPrimaryApplicantDependentDetailsList();
            foreach (busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails in lstbusStudyPermitApplicationPrimaryApplicantDependentDetails)
            {
                lentStudyPermitApplicationPrimaryApplicantDependentDetailsList.PlstentStudyPermitApplicationPrimaryApplicantDependentDetails.Add(lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetProto());
            }

            CommonMapper.SetMessages(llbusStudyPermitApplicationPrimaryApplicantDependentDetails, lentStudyPermitApplicationPrimaryApplicantDependentDetailsList);
            return lentStudyPermitApplicationPrimaryApplicantDependentDetailsList;
        }

    }
}
