using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication aentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication, this.idoBase);

            this.ientAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.IentAddress != null)
            {
                this.ientAddress = aentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.IentAddress;
            }
        }

        public entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication);

            lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.IentAddress = new entAddress();
            if (this.ientAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.IentAddress = this.ientAddress;
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
            return lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
        }

        public entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList GetProto(List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication,busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList = new entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList();
            foreach (busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication in lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
            {
                lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList.PlstentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Add(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto());
            }

            CommonMapper.SetMessages(abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication, lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList);
            return lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList;
        }
    }
}
