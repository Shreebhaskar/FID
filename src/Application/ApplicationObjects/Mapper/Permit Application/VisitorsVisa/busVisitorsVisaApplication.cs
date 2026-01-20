using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplication
    {
        public void GetBus(entVisitorsVisaApplication aentVisitorsVisaApplication)
        {
            Mapper.GetBus(aentVisitorsVisaApplication, this.idoBase);

            if (aentVisitorsVisaApplication.PlstentVisitorsVisaApplicationDocuments != null && aentVisitorsVisaApplication.PlstentVisitorsVisaApplicationDocuments.Count > 0)
            {
                foreach (var obj in aentVisitorsVisaApplication.PlstentVisitorsVisaApplicationDocuments)
                {
                    busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
                    lbusVisitorsVisaApplicationDocuments.GetBus(obj);
                    this.ilstbusVisitorsVisaApplicationDocument.Add(lbusVisitorsVisaApplicationDocuments);
                }
            }


            this.ibusVisitorsVisaApplicationPrimaryApplicantDetail = new busVisitorsVisaApplicationPrimaryApplicantDetail();
            if (aentVisitorsVisaApplication.PentVisitorsVisaApplicationPrimaryApplicantDetail != null)
            {
                this.ibusVisitorsVisaApplicationPrimaryApplicantDetail.GetBus(aentVisitorsVisaApplication.PentVisitorsVisaApplicationPrimaryApplicantDetail);
            }

            if (aentVisitorsVisaApplication.PlstentVisitorsVisaApplicationFees != null && aentVisitorsVisaApplication.PlstentVisitorsVisaApplicationFees.Count > 0)
            {
                foreach(var obj in aentVisitorsVisaApplication.PlstentVisitorsVisaApplicationFees)
                {
                    busVisitorsVisaApplicationFees lbusVisitorsVisaApplicationFees = new busVisitorsVisaApplicationFees();
                    lbusVisitorsVisaApplicationFees.GetBus(obj);
                    this.ilstbusVisitorsVisaApplicationFees.Add(lbusVisitorsVisaApplicationFees);
                }
            }

            this.ibusVisitorsVisaApplicationGroup = new busVisitorsVisaApplicationGroup();
            if (aentVisitorsVisaApplication.PentVisitorsVisaApplicationGroup != null)
            {
                this.ibusVisitorsVisaApplicationGroup.GetBus(aentVisitorsVisaApplication.PentVisitorsVisaApplicationGroup);
            }

            this.ibusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
            if (aentVisitorsVisaApplication.PentVisitorsVisaApplicationDocuments != null)
            {
                this.ibusVisitorsVisaApplicationDocuments.GetBus(aentVisitorsVisaApplication.PentVisitorsVisaApplicationDocuments);
            }


            this.ibusrequiredinfovisitorspermitdocuments = new busVisitorsVisaApplicationDocuments();
            if (aentVisitorsVisaApplication.PentVisitorsPermitRequiredInfoDocuments != null)
            {
                this.ibusrequiredinfovisitorspermitdocuments.GetBus(aentVisitorsVisaApplication.PentVisitorsPermitRequiredInfoDocuments);
            }

            this.ibusPIUpliftDocuments = new busVisitorsVisaApplicationDocuments();
            if (aentVisitorsVisaApplication.PentPIUpliftDocuments != null)
            {
                this.ibusPIUpliftDocuments.GetBus(aentVisitorsVisaApplication.PentPIUpliftDocuments);
            }
        }


        public entVisitorsVisaApplication GetProto()
        {
            entVisitorsVisaApplication lentVisitorsVisaApplication = new entVisitorsVisaApplication();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplication);


            if (this.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null)
            {
                lentVisitorsVisaApplication.PentVisitorsVisaApplicationPrimaryApplicantDetail = this.ibusVisitorsVisaApplicationPrimaryApplicantDetail.GetProto();
            }

            if (this.ilstbusVisitorsVisaApplicationDocument != null && this.ilstbusVisitorsVisaApplicationDocument.Count > 0)
            {
                foreach (busVisitorsVisaApplicationDocuments obj in this.ilstbusVisitorsVisaApplicationDocument)
                {
                    lentVisitorsVisaApplication.PlstentVisitorsVisaApplicationDocuments.Add(obj.GetProto());
                }
            }


            if (this.ilstbusVisitorsVisaApplicationFees != null && this.ilstbusVisitorsVisaApplicationFees.Count > 0)
            {
                foreach (busVisitorsVisaApplicationFees obj in this.ilstbusVisitorsVisaApplicationFees)
                {
                    lentVisitorsVisaApplication.PlstentVisitorsVisaApplicationFees.Add(obj.GetProto());
                }
            }

            if (this.ibusVisitorsVisaApplicationGroup != null)
            {
                lentVisitorsVisaApplication.PentVisitorsVisaApplicationGroup = this.ibusVisitorsVisaApplicationGroup.GetProto();
            }

            if (this.ibusVisitorsVisaApplicationDocuments != null)
            {
                lentVisitorsVisaApplication.PentVisitorsVisaApplicationDocuments = this.ibusVisitorsVisaApplicationDocuments.GetProto();
            }

            if (this.ibusrequiredinfovisitorspermitdocuments != null)
            {
                lentVisitorsVisaApplication.PentVisitorsPermitRequiredInfoDocuments = this.ibusrequiredinfovisitorspermitdocuments.GetProto();
            }

            lentVisitorsVisaApplication.PentPIUpliftDocuments = new entVisitorsVisaApplicationDocuments();
            if (this.ibusPIUpliftDocuments != null && this.ibusPIUpliftDocuments.idoBase != null && this.ibusPIUpliftDocuments.idoBase.visitors_visa_application_documents_id > 0)
            {
                lentVisitorsVisaApplication.PentPIUpliftDocuments = this.ibusPIUpliftDocuments.GetProto();
            }

            CommonMapper.SetMessages(this, lentVisitorsVisaApplication);
            return lentVisitorsVisaApplication;
        }
    }
}
