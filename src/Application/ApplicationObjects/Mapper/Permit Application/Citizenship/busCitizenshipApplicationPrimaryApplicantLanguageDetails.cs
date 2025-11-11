using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantLanguageDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantLanguageDetails aentCitizenshipApplicationPrimaryApplicantLanguageDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantLanguageDetails, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantLanguageDetails GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantLanguageDetails lentCitizenshipApplicationPrimaryApplicantLanguageDetails = new entCitizenshipApplicationPrimaryApplicantLanguageDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantLanguageDetails);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantLanguageDetails);

            return lentCitizenshipApplicationPrimaryApplicantLanguageDetails;
        }

        public entCitizenshipApplicationPrimaryApplicantLanguageDetailslist GetProto(List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails, busCitizenshipApplicationPrimaryApplicantLanguageDetails abusCitizenshipApplicationPrimaryApplicantLanguageDetails)
        {
            entCitizenshipApplicationPrimaryApplicantLanguageDetailslist lentCitizenshipApplicationPrimaryApplicantLanguageDetailslist = new entCitizenshipApplicationPrimaryApplicantLanguageDetailslist();
            foreach (busCitizenshipApplicationPrimaryApplicantLanguageDetails lbusCitizenshipApplicationPrimaryApplicantLanguageDetails in lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails)
            {
                lentCitizenshipApplicationPrimaryApplicantLanguageDetailslist.PlstentCitizenshipApplicationPrimaryApplicantLanguageDetails.Add(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.GetProto());
            }

            CommonMapper.SetMessages(abusCitizenshipApplicationPrimaryApplicantLanguageDetails, lentCitizenshipApplicationPrimaryApplicantLanguageDetailslist);
            return lentCitizenshipApplicationPrimaryApplicantLanguageDetailslist;
        }
    }
}
