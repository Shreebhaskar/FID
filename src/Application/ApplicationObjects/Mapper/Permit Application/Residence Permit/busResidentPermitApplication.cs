using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
 
    public partial class busResidentPermitApplication
    {
        public void GetBus(entResidentPermitApplication aentResidentPermitApplication)
        {
            Mapper.GetBus(aentResidentPermitApplication, this.idoBase);
            this.ibusResidentPermitApplicationPrimaryApplicantDetail = new busResidentPermitApplicationPrimaryApplicantDetail();
            if (aentResidentPermitApplication.PentResidentPermitApplicationPrimaryApplicantDetail != null)
            {
                this.ibusResidentPermitApplicationPrimaryApplicantDetail.GetBus(aentResidentPermitApplication.PentResidentPermitApplicationPrimaryApplicantDetail);
            }

            if (aentResidentPermitApplication.PlstentResidentPermitApplicationDocuments != null && aentResidentPermitApplication.PlstentResidentPermitApplicationDocuments.Count > 0)
            {
                foreach (var obj in aentResidentPermitApplication.PlstentResidentPermitApplicationDocuments)
                {
                    busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
                    lbusResidentPermitApplicationDocuments.GetBus(obj);
                    this.ilstbusResidentPermitApplicationDocuments.Add(lbusResidentPermitApplicationDocuments);
                }
            }

            this.ibusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
            if (aentResidentPermitApplication.PentResidentPermitApplicationDocuments != null)
            {
                this.ibusResidentPermitApplicationDocuments.GetBus(aentResidentPermitApplication.PentResidentPermitApplicationDocuments);
            }

            this.ibusrequiredinforesidentpermitdocuments = new busResidentPermitApplicationDocuments();
            if (aentResidentPermitApplication.PentResidentPermitRequiredInfoDocuments != null)
            {
                this.ibusrequiredinforesidentpermitdocuments.GetBus(aentResidentPermitApplication.PentResidentPermitRequiredInfoDocuments);
            }

            this.ibusPIUpliftDocuments = new busResidentPermitApplicationDocuments();
            if (aentResidentPermitApplication.PentPIUpliftDocuments != null)
            {
                this.ibusPIUpliftDocuments.GetBus(aentResidentPermitApplication.PentPIUpliftDocuments);
            }
        }

        public entResidentPermitApplication GetProto()
        {
            entResidentPermitApplication lentResidentPermitApplication = new entResidentPermitApplication();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplication);
            //lentResidentPermitApplication.CurrentlyOutsideOfFiji = this.idoBase.currently_outside_of_fiji;

            if (this.ibusResidentPermitApplicationPrimaryApplicantDetail != null)
            {
                lentResidentPermitApplication.PentResidentPermitApplicationPrimaryApplicantDetail = new entResidentPermitApplicationPrimaryApplicantDetail();
                lentResidentPermitApplication.PentResidentPermitApplicationPrimaryApplicantDetail = this.ibusResidentPermitApplicationPrimaryApplicantDetail.GetProto();
            }


            if (this.ilstbusResidentPermitApplicationDocuments != null && this.ilstbusResidentPermitApplicationDocuments.Count > 0)
            {
                foreach (busResidentPermitApplicationDocuments obj in this.ilstbusResidentPermitApplicationDocuments)
                {
                    lentResidentPermitApplication.PlstentResidentPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.ibusResidentPermitApplicationDocuments != null)
            {
                lentResidentPermitApplication.PentResidentPermitApplicationDocuments = new entResidentPermitApplicationDocuments();
                lentResidentPermitApplication.PentResidentPermitApplicationDocuments = this.ibusResidentPermitApplicationDocuments.GetProto();
            }


            lentResidentPermitApplication.PentResidentPermitRequiredInfoDocuments = new entResidentPermitApplicationDocuments();
            if (this.ibusrequiredinforesidentpermitdocuments != null)
            {
                lentResidentPermitApplication.PentResidentPermitRequiredInfoDocuments = this.ibusrequiredinforesidentpermitdocuments.GetProto();
            }

            lentResidentPermitApplication.PentPIUpliftDocuments = new entResidentPermitApplicationDocuments();
            if (this.ibusPIUpliftDocuments != null && this.ibusPIUpliftDocuments.idoBase != null && this.ibusPIUpliftDocuments.idoBase.resident_permit_application_document_id > 0)
            {
                lentResidentPermitApplication.PentPIUpliftDocuments = this.ibusPIUpliftDocuments.GetProto();
            }

            CommonMapper.SetMessages(this, lentResidentPermitApplication);
            return lentResidentPermitApplication;
        }
    }
}
