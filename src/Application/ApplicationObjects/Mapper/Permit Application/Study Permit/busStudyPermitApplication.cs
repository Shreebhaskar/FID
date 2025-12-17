using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
namespace ApplicationObjects
{ 
    public partial class busStudyPermitApplication
    {
        public void GetBus(entStudyPermitApplication aentStudyPermitApplication)
        {
            Mapper.GetBus(aentStudyPermitApplication, this.idoBase);

            this.ibusStudyPermitApplicationPrimaryApplicantDetail = new busStudyPermitApplicationPrimaryApplicantDetail();
            if (aentStudyPermitApplication.PentStudyPermitApplicationPrimaryApplicantDetail != null)
            {
                this.ibusStudyPermitApplicationPrimaryApplicantDetail.GetBus(aentStudyPermitApplication.PentStudyPermitApplicationPrimaryApplicantDetail);
            }

            if (aentStudyPermitApplication.PlstentStudyPermitApplicationDocuments != null && aentStudyPermitApplication.PlstentStudyPermitApplicationDocuments.Count > 0)
            {
                foreach (var obj in aentStudyPermitApplication.PlstentStudyPermitApplicationDocuments)
                {
                    busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
                    lbusStudyPermitApplicationDocuments.GetBus(obj);
                    this.ilstbusStudyPermitApplicationDocuments.Add(lbusStudyPermitApplicationDocuments);
                }
            }

            this.ibusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
            if (aentStudyPermitApplication.PentStudyPermitApplicationDocuments != null)
            {
                this.ibusStudyPermitApplicationDocuments.GetBus(aentStudyPermitApplication.PentStudyPermitApplicationDocuments);
            }

            this.ibusrequiredinfoStudypermitdocuments = new busStudyPermitApplicationDocuments();
            if (aentStudyPermitApplication.PentStudyPermitRequiredInfoDocuments != null)
            {
                this.ibusrequiredinfoStudypermitdocuments.GetBus(aentStudyPermitApplication.PentStudyPermitRequiredInfoDocuments);
            }

            this.ibusPIUpliftDocuments = new busStudyPermitApplicationDocuments();
            if (aentStudyPermitApplication.PentPIUpliftDocuments != null)
            {
                this.ibusPIUpliftDocuments.GetBus(aentStudyPermitApplication.PentPIUpliftDocuments);
            }
        }

        public entStudyPermitApplication GetProto()
        {
            entStudyPermitApplication lentStudyPermitApplication = new entStudyPermitApplication();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplication);
            if (!string.IsNullOrWhiteSpace(this.idoBase.currently_outside_of_fiji))
            {
                lentStudyPermitApplication.CurrentlyOutsideOfFiji = this.idoBase.currently_outside_of_fiji;

            }

            if (this.ibusStudyPermitApplicationPrimaryApplicantDetail != null)
            {
                lentStudyPermitApplication.PentStudyPermitApplicationPrimaryApplicantDetail = new entStudyPermitApplicationPrimaryApplicantDetail();
                lentStudyPermitApplication.PentStudyPermitApplicationPrimaryApplicantDetail = this.ibusStudyPermitApplicationPrimaryApplicantDetail.GetProto();
            }


            if (this.ilstbusStudyPermitApplicationDocuments != null && this.ilstbusStudyPermitApplicationDocuments.Count > 0)
            {
                foreach (busStudyPermitApplicationDocuments obj in this.ilstbusStudyPermitApplicationDocuments)
                {
                    lentStudyPermitApplication.PlstentStudyPermitApplicationDocuments.Add(obj.GetProto());
                }
            }
            lentStudyPermitApplication.PentStudyPermitApplicationDocuments = new entStudyPermitApplicationDocuments();
            if (this.ibusStudyPermitApplicationDocuments != null)
            {
                lentStudyPermitApplication.PentStudyPermitApplicationDocuments = this.ibusStudyPermitApplicationDocuments.GetProto();
            }
            lentStudyPermitApplication.PentStudyPermitRequiredInfoDocuments = new entStudyPermitApplicationDocuments();
            if (this.ibusrequiredinfoStudypermitdocuments != null)
            {
                lentStudyPermitApplication.PentStudyPermitRequiredInfoDocuments = this.ibusrequiredinfoStudypermitdocuments.GetProto();
            }

            lentStudyPermitApplication.PentPIUpliftDocuments = new entStudyPermitApplicationDocuments();
            if (this.ibusPIUpliftDocuments != null && this.ibusPIUpliftDocuments.idoBase != null && this.ibusPIUpliftDocuments.idoBase.study_permit_application_document_id > 0)
            {
                lentStudyPermitApplication.PentPIUpliftDocuments = this.ibusPIUpliftDocuments.GetProto();
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplication);
            return lentStudyPermitApplication;
        }
    }
}
