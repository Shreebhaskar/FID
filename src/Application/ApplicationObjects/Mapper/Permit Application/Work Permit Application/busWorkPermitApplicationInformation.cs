using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
namespace ApplicationObjects
{ 
    public partial class busWorkPermitApplication
    {
        public void GetBus(entWorkPermitApplication aentWorkPermitApplication)
        {
            Mapper.GetBus(aentWorkPermitApplication, this.idoBase);

            this.ibusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationPrimaryApplicantDetail();
            if (aentWorkPermitApplication.PentWorkPermitApplicationPrimaryApplicantDetail != null)
            {
                //  entWorkPermitApplication aentWorkPermitApplication = new entWorkPermitApplication();
                this.ibusWorkPermitApplicationPrimaryApplicantDetail.GetBus(aentWorkPermitApplication.PentWorkPermitApplicationPrimaryApplicantDetail);
            }

            this.ibusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            if (aentWorkPermitApplication.PentWorkPermitApplicationDocuments != null)
            {
                //  entWorkPermitApplication aentWorkPermitApplication = new entWorkPermitApplication();
                this.ibusWorkPermitApplicationDocuments.GetBus(aentWorkPermitApplication.PentWorkPermitApplicationDocuments);
            }

            this.ibusWorkPermitApplicationGroup = new busWorkPermitApplicationGroup();
            if (aentWorkPermitApplication.PentWorkPermitApplicationGroup != null)
            {
                //  entWorkPermitApplication aentWorkPermitApplication = new entWorkPermitApplication();
                this.ibusWorkPermitApplicationGroup.GetBus(aentWorkPermitApplication.PentWorkPermitApplicationGroup);
            }

            if (aentWorkPermitApplication.LentWorkPermitApplicationQuestions != null && aentWorkPermitApplication.LentWorkPermitApplicationQuestions.Count > 0)
            {
                foreach (var lentWorkPermitApplicationQuestions in aentWorkPermitApplication.LentWorkPermitApplicationQuestions)
                {
                    busWorkPermitApplicationQuestions lbusWorkPermitApplicationQuestions = new busWorkPermitApplicationQuestions();
                    lbusWorkPermitApplicationQuestions.GetBus(lentWorkPermitApplicationQuestions);
                    this.ilstbusWorkPermitApplicationQuestions.Add(lbusWorkPermitApplicationQuestions);
                }
            }

            if (aentWorkPermitApplication.PlstentWorkPermitApplicationChecklist != null && aentWorkPermitApplication.PlstentWorkPermitApplicationChecklist.Count > 0)
            {
                foreach (var lentappfee in aentWorkPermitApplication.PlstentWorkPermitApplicationChecklist)
                {
                    busWorkPermitApplicationChecklist lbusWorkPermitApplicationChecklist = new busWorkPermitApplicationChecklist();
                    lbusWorkPermitApplicationChecklist.GetBus(lentappfee);
                    this.ilstbusWorkPermitApplicationChecklist.Add(lbusWorkPermitApplicationChecklist);
                }
            }

            if (aentWorkPermitApplication.PlstentWorkPermitApplicationFees != null && aentWorkPermitApplication.PlstentWorkPermitApplicationFees.Count > 0)
            {
                foreach (var lentappfee in aentWorkPermitApplication.PlstentWorkPermitApplicationFees)
                {
                    busWorkPermitApplicationFees lbusWorkPermitApplicationFees = new busWorkPermitApplicationFees();
                    lbusWorkPermitApplicationFees.GetBus(lentappfee);
                    this.ilstbusWorkPermitApplicationFees.Add(lbusWorkPermitApplicationFees);
                }
            }

            this.ibusPIUpliftDocuments = new busWorkPermitApplicationDocuments();
            if (aentWorkPermitApplication.PentPIUpliftDocuments != null)
            {
                this.ibusPIUpliftDocuments.GetBus(aentWorkPermitApplication.PentPIUpliftDocuments);
            }
        }

        public entWorkPermitApplication GetProto()
        {
            entWorkPermitApplication lentWorkPermitApplication = new entWorkPermitApplication();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplication);
            if (!string.IsNullOrWhiteSpace(this.idoBase.currently_outside_of_fiji))
            {
                lentWorkPermitApplication.CurrentlyOutsideOfFiji = this.idoBase.currently_outside_of_fiji;

            }

            if (this.ibusWorkPermitApplicationPrimaryApplicantDetail != null)
            {
                lentWorkPermitApplication.PentWorkPermitApplicationPrimaryApplicantDetail = new entWorkPermitApplicationPrimaryApplicantDetail();
                lentWorkPermitApplication.PentWorkPermitApplicationPrimaryApplicantDetail = this.ibusWorkPermitApplicationPrimaryApplicantDetail.GetProto();
            }
            else
            {
                lentWorkPermitApplication.PentWorkPermitApplicationPrimaryApplicantDetail = new entWorkPermitApplicationPrimaryApplicantDetail();
            }

            if (this.ibusWorkPermitApplicationDocuments != null)
            {
                lentWorkPermitApplication.PentWorkPermitApplicationDocuments = new entWorkPermitApplicationDocuments();
                lentWorkPermitApplication.PentWorkPermitApplicationDocuments = this.ibusWorkPermitApplicationDocuments.GetProto();
            }
            else
            {
                lentWorkPermitApplication.PentWorkPermitApplicationDocuments = new entWorkPermitApplicationDocuments();
            }

            lentWorkPermitApplication.PentWorkPermitApplicationGroup = new entWorkPermitApplicationGroup();
            if (this.ibusWorkPermitApplicationGroup != null)
            {
                lentWorkPermitApplication.PentWorkPermitApplicationGroup = this.ibusWorkPermitApplicationGroup.GetProto();
            }

            if (this.ilstbusWorkPermitApplicationQuestions != null && this.ilstbusWorkPermitApplicationQuestions.Count > 0)
            {
                foreach (busWorkPermitApplicationQuestions obj in this.ilstbusWorkPermitApplicationQuestions)
                {
                    lentWorkPermitApplication.LentWorkPermitApplicationQuestions.Add(obj.GetProto());
                }
            }
           
            if (this.ilstbusWorkPermitApplicationChecklist != null && this.ilstbusWorkPermitApplicationChecklist.Count > 0)
            {
                foreach (busWorkPermitApplicationChecklist obj in this.ilstbusWorkPermitApplicationChecklist)
                {
                    lentWorkPermitApplication.PlstentWorkPermitApplicationChecklist.Add(obj.GetProto());
                }
            }

            if (this.ilstbusWorkPermitApplicationFees != null && this.ilstbusWorkPermitApplicationFees.Count > 0)
            {
                foreach (busWorkPermitApplicationFees obj in this.ilstbusWorkPermitApplicationFees)
                {
                    lentWorkPermitApplication.PlstentWorkPermitApplicationFees.Add(obj.GetProto());
                }
            }

            lentWorkPermitApplication.PentPIUpliftDocuments = new entWorkPermitApplicationDocuments();
            if (this.ibusPIUpliftDocuments != null && this.ibusPIUpliftDocuments.idoBase != null  && this.ibusPIUpliftDocuments.idoBase.work_permit_application_document_id >0)
            {
                lentWorkPermitApplication.PentPIUpliftDocuments = this.ibusPIUpliftDocuments.GetProto();
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplication);
            return lentWorkPermitApplication;
        }
    }
}
