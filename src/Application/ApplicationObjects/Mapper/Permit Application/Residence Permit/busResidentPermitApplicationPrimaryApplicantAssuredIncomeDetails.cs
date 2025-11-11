using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails aentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails);
            return lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails;
        }


        public entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList GetProto(List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails, busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails abusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails)
        {
            entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList = new entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList();
            foreach (busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails in lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails)
            {
                lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList.PlstentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.Add(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.GetProto());
            }

            CommonMapper.SetMessages(abusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails, lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList);
            return lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList;
        }
    }

}
