using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails aentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails);

            return lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        public entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist GetProto(List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails, busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails abusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist = new entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist();
            foreach (busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails in lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails)
            {
                lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist.PlstentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.Add(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
            }

            CommonMapper.SetMessages(abusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails, lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist);
            return lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist;
        }
    }
}
