using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantDetailsStayInFiji aentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantDetailsStayInFiji GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantDetailsStayInFiji lentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = new entResidentPermitApplicationPrimaryApplicantDetailsStayInFiji();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji);
            return lentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji;
        }
    }

}
