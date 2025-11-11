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
    public partial class busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears aentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.IentResidentialAddress;
            }
        }

        public entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears);

            lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.IentResidentialAddress = this.ientResidentialAddress;
            }
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears);

            return lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
        }


        public entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList GetProto(List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears, busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
        {
            entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList = new entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList();
            foreach (busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears in lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
            {
                lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList.PlstentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.Add(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.GetProto());
            }

            CommonMapper.SetMessages(abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears, lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList);
            return lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList;
        }
    }
}
