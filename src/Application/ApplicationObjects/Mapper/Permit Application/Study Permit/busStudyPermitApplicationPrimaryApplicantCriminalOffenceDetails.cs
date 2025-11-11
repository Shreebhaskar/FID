using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails aentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails, this.idoBase);
        }

        public entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails);
            return lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        public entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList GetProto(List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails, busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList = new entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList();
            foreach (busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails in lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails)
            {
                lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList.PlstentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.Add(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
            }

            CommonMapper.SetMessages(abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails, lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList);
            return lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList;
        }
    }
}
