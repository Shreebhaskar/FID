using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails aentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails);
            return lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        public entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist GetProto(List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails, busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails abusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist = new entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist();
            foreach (busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails in lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails)
            {
                lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist.PlstentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.Add(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
            }

            CommonMapper.SetMessages(abusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails, lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist);
            return lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist;
        }
    }
}
