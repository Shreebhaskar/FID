using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication aentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication, this.idoBase);
            this.ientAddress = new entAddress();
            if (aentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.IentAddress != null)
            {
                this.ientAddress = aentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.IentAddress;
            }
        }

        public entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
            lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.IentAddress = new entAddress();
            if (this.ientAddress != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.IentAddress = this.ientAddress;
            }

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
            return lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
        }
        public entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList GetProto(List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication, busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication abusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList = new entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList();
            foreach (busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication in lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
            {
                lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList.PlstentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Add(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto());
            }

            CommonMapper.SetMessages(abusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication, lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList);
            return lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList;
        }
    }

}
