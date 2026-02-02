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
    public partial class busInvestorPermitApplication
    {
        public void GetBus(entInvestorPermitApplication aentInvestorPermitApplication)
        {
            Mapper.GetBus(aentInvestorPermitApplication, this.idoBase);

            this.ibusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationPrimaryApplicantDetail();
            if (aentInvestorPermitApplication.PentInvestorPermitApplicationPrimaryApplicantDetail != null)
            {

                this.ibusInvestorPermitApplicationPrimaryApplicantDetail.GetBus(aentInvestorPermitApplication.PentInvestorPermitApplicationPrimaryApplicantDetail);
            }

            this.ibusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
            if (aentInvestorPermitApplication.PentInvestorPermitApplicationDocuments != null)
            {

                this.ibusInvestorPermitApplicationDocuments.GetBus(aentInvestorPermitApplication.PentInvestorPermitApplicationDocuments);
            }

            if (aentInvestorPermitApplication.PlstentInvestorPermitApplicationFees != null && aentInvestorPermitApplication.PlstentInvestorPermitApplicationFees.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail in aentInvestorPermitApplication.PlstentInvestorPermitApplicationFees)
                {
                    busInvestorPermitApplicationFees lbusInvestorPermitApplicationFees = new busInvestorPermitApplicationFees();
                    lbusInvestorPermitApplicationFees.GetBus(lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);
                    this.ilstbusInvestorPermitApplicationFees.Add(lbusInvestorPermitApplicationFees);
                }
            }

            this.ibusPIUpliftDocuments = new busInvestorPermitApplicationDocuments();
            if (aentInvestorPermitApplication.PentPIUpliftDocuments != null)
            {
                this.ibusPIUpliftDocuments.GetBus(aentInvestorPermitApplication.PentPIUpliftDocuments);
            }
        }

        public entInvestorPermitApplication GetProto()
        {
            entInvestorPermitApplication lentInvestorPermitApplication = new entInvestorPermitApplication();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplication);

            if (this.ibusInvestorPermitApplicationPrimaryApplicantDetail != null)
            {
                lentInvestorPermitApplication.PentInvestorPermitApplicationPrimaryApplicantDetail = new entInvestorPermitApplicationPrimaryApplicantDetail();
                lentInvestorPermitApplication.PentInvestorPermitApplicationPrimaryApplicantDetail = this.ibusInvestorPermitApplicationPrimaryApplicantDetail.GetProto();
            }
            else
            {
                lentInvestorPermitApplication.PentInvestorPermitApplicationPrimaryApplicantDetail = new entInvestorPermitApplicationPrimaryApplicantDetail();
            }

            if (this.ibusInvestorPermitApplicationDocuments != null)
            {
                lentInvestorPermitApplication.PentInvestorPermitApplicationDocuments = new entInvestorPermitApplicationDocuments();
                lentInvestorPermitApplication.PentInvestorPermitApplicationDocuments = this.ibusInvestorPermitApplicationDocuments.GetProto();
            }
            else
            {
                lentInvestorPermitApplication.PentInvestorPermitApplicationDocuments = new entInvestorPermitApplicationDocuments();
            }

            if (this.ilstbusInvestorPermitApplicationFees != null && this.ilstbusInvestorPermitApplicationFees.Count > 0)
            {
                foreach (busInvestorPermitApplicationFees obj in this.ilstbusInvestorPermitApplicationFees)
                {
                    lentInvestorPermitApplication.PlstentInvestorPermitApplicationFees.Add(obj.GetProto());
                }
            }

            lentInvestorPermitApplication.PentPIUpliftDocuments = new entInvestorPermitApplicationDocuments();
            if (this.ibusPIUpliftDocuments != null && this.ibusPIUpliftDocuments.idoBase != null && this.ibusPIUpliftDocuments.idoBase.investor_permit_application_document_id > 0)
            {
                lentInvestorPermitApplication.PentPIUpliftDocuments = this.ibusPIUpliftDocuments.GetProto();
            }
            else
            {
                lentInvestorPermitApplication.PentPIUpliftDocuments = new entInvestorPermitApplicationDocuments();
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplication);
            return lentInvestorPermitApplication;

        }
    }
}
