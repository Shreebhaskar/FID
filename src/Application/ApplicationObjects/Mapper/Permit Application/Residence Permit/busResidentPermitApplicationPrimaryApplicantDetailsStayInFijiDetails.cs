using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails aentResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails lentResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails = new entResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails);
            return lentResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails;
        }
    }
}
