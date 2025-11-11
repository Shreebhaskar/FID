using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantOtherPassports 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantOtherPassports aentStudyPermitApplicationPrimaryApplicantOtherPassports)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantOtherPassports, this.idoBase);
        }

        public entStudyPermitApplicationPrimaryApplicantOtherPassports GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantOtherPassports lentStudyPermitApplicationPrimaryApplicantOtherPassports = new entStudyPermitApplicationPrimaryApplicantOtherPassports();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantOtherPassports);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantOtherPassports);
            return lentStudyPermitApplicationPrimaryApplicantOtherPassports;
        }
    }
}
