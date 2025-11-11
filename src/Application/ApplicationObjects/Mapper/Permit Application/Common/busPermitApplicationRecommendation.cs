using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busPermitApplicationRecommendation
    {
        public void GetBus(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            Mapper.GetBus(aentPermitApplicationRecommendation, this.idoBase);

            this.ibusPermitApplicationRecommendationDocument = new busPermitApplicationRecommendationDocument();
            if (aentPermitApplicationRecommendation.PentPermitApplicationRecommendationDocument != null)
            {
                this.ibusPermitApplicationRecommendationDocument.GetBus(aentPermitApplicationRecommendation.PentPermitApplicationRecommendationDocument);
            }

            this.ilstbusPermitApplicationRecommendationOnhold = new List<busPermitApplicationRecommendationOnhold>();
            if (aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationOnhold != null && aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationOnhold.Count > 0)
            {
                foreach (entPermitApplicationRecommendationOnhold lentPermitApplicationRecommendationOnhold in aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationOnhold)
                {
                    busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = new busPermitApplicationRecommendationOnhold();
                    lbusPermitApplicationRecommendationOnhold.GetBus(lentPermitApplicationRecommendationOnhold);
                    this.ilstbusPermitApplicationRecommendationOnhold.Add(lbusPermitApplicationRecommendationOnhold);
                }
            }

            this.ilstbusPermitApplicationRecommendationCheckList = new List<busPermitApplicationRecommendationCheckList>();
            if (aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationCheckList != null && aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationCheckList.Count > 0)
            {
                foreach (entPermitApplicationRecommendationCheckList lentPermitApplicationRecommendationCheckList in aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationCheckList)
                {
                    busPermitApplicationRecommendationCheckList lbusPermitApplicationRecommendationCheckList = new busPermitApplicationRecommendationCheckList();
                    lbusPermitApplicationRecommendationCheckList.GetBus(lentPermitApplicationRecommendationCheckList);
                    this.ilstbusPermitApplicationRecommendationCheckList.Add(lbusPermitApplicationRecommendationCheckList);
                }
            }

            this.ilstbusPermitApplicationRecommendationRejectReason = new List<busPermitApplicationRecommendationRejectReason>();
            if (aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationRejectReason != null && aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationRejectReason.Count > 0)
            {
                foreach (entPermitApplicationRecommendationRejectReason lentPermitApplicationRecommendationRejectReason in aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationRejectReason)
                {
                    busPermitApplicationRecommendationRejectReason lbusPermitApplicationRecommendationRejectReason = new busPermitApplicationRecommendationRejectReason();
                    lbusPermitApplicationRecommendationRejectReason.GetBus(lentPermitApplicationRecommendationRejectReason);
                    this.ilstbusPermitApplicationRecommendationRejectReason.Add(lbusPermitApplicationRecommendationRejectReason);
                }
            }

            this.ilstbusPermitApplicationRecommendationDocument = new List<busPermitApplicationRecommendationDocument>();
            if (aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationDocument != null && aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationDocument.Count > 0)
            {
                foreach (entPermitApplicationRecommendationDocument lentPermitApplicationRecommendationDocument in aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationDocument)
                {
                    busPermitApplicationRecommendationDocument lbusPermitApplicationRecommendationDocument = new busPermitApplicationRecommendationDocument();
                    lbusPermitApplicationRecommendationDocument.GetBus(lentPermitApplicationRecommendationDocument);
                    this.ilstbusPermitApplicationRecommendationDocument.Add(lbusPermitApplicationRecommendationDocument);
                }
            }

            this.ilstbusPermitApplicationRecommendationRemark = new List<busPermitApplicationRecommendationRemark>();
            if (aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationRemark != null && aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationRemark.Count > 0)
            {
                foreach (entPermitApplicationRecommendationRemark lentPermitApplicationRecommendationRemark in aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationRemark)
                {
                    busPermitApplicationRecommendationRemark lbusPermitApplicationRecommendationRemark = new busPermitApplicationRecommendationRemark();
                    lbusPermitApplicationRecommendationRemark.GetBus(lentPermitApplicationRecommendationRemark);
                    this.ilstbusPermitApplicationRecommendationRemark.Add(lbusPermitApplicationRecommendationRemark);
                }
            }

            this.ilstbusPermitApplicationRecommendationConditionalApprove = new List<busPermitApplicationRecommendationConditionalApprove>();
            if (aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationConditionalApprove != null && aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationConditionalApprove.Count > 0)
            {
                foreach (entPermitApplicationRecommendationConditionalApprove lentPermitApplicationRecommendationConditionalApprove in aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationConditionalApprove)
                {
                    busPermitApplicationRecommendationConditionalApprove lbusPermitApplicationRecommendationConditionalApprove = new busPermitApplicationRecommendationConditionalApprove();
                    lbusPermitApplicationRecommendationConditionalApprove.GetBus(lentPermitApplicationRecommendationConditionalApprove);
                    this.ilstbusPermitApplicationRecommendationConditionalApprove.Add(lbusPermitApplicationRecommendationConditionalApprove);
                }
            }

            this.ilstbusPermitApplicationRecommendationInterviewSchedule = new List<busPermitApplicationRecommendationInterviewSchedule>();
            if (aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationInterviewSchedule != null && aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationInterviewSchedule.Count > 0)
            {
                foreach (entPermitApplicationRecommendationInterviewSchedule lentPermitApplicationRecommendationInterviewSchedule in aentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationInterviewSchedule)
                {
                    busPermitApplicationRecommendationInterviewSchedule lbusPermitApplicationRecommendationInterviewSchedule = new busPermitApplicationRecommendationInterviewSchedule();
                    lbusPermitApplicationRecommendationInterviewSchedule.GetBus(lentPermitApplicationRecommendationInterviewSchedule);
                    this.ilstbusPermitApplicationRecommendationInterviewSchedule.Add(lbusPermitApplicationRecommendationInterviewSchedule);
                }
            }

            this.ibusPermitApplicationRecommendationInterviewSchedule = new busPermitApplicationRecommendationInterviewSchedule();
            if (aentPermitApplicationRecommendation.PentPermitApplicationRecommendationInterviewSchedule != null)
            {
                this.ibusPermitApplicationRecommendationInterviewSchedule.GetBus(aentPermitApplicationRecommendation.PentPermitApplicationRecommendationInterviewSchedule);
            }


            this.ilstbusImmigrationSearchApplicantExemptionbyDesentQualify = new List<busImmigrationSearchApplicantExemptionbyDesentQualify>();
            if (aentPermitApplicationRecommendation.LstentImmigrationSearchApplicantExemptionbyDesentQualify != null && aentPermitApplicationRecommendation.LstentImmigrationSearchApplicantExemptionbyDesentQualify.Count > 0)
            {
                foreach (entImmigrationSearchApplicantExemptionbyDesentQualify obj in aentPermitApplicationRecommendation.LstentImmigrationSearchApplicantExemptionbyDesentQualify)
                {
                    busImmigrationSearchApplicantExemptionbyDesentQualify lbusImmigrationSearchApplicantExemptionbyDesentQualify = new busImmigrationSearchApplicantExemptionbyDesentQualify();
                    lbusImmigrationSearchApplicantExemptionbyDesentQualify.GetBus(obj);
                    this.ilstbusImmigrationSearchApplicantExemptionbyDesentQualify.Add(lbusImmigrationSearchApplicantExemptionbyDesentQualify);
                }
            }

            this.ibusImmigrationSearchApplication = new busImmigrationSearchApplication();
            if (aentPermitApplicationRecommendation.PentImmigrationSearchApplication != null)
            {
                this.ibusImmigrationSearchApplication.GetBus(aentPermitApplicationRecommendation.PentImmigrationSearchApplication);
            }
        }

        public entPermitApplicationRecommendation GetProto()
        {
            entPermitApplicationRecommendation lentPermitApplicationRecommendation = new entPermitApplicationRecommendation();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendation);

            if (this.iDDLStatus != null && this.iDDLStatus.Count > 0)
            {
                lentPermitApplicationRecommendation.PlstRecommendation.AddRange(this.iDDLStatus);
            }

            lentPermitApplicationRecommendation.PentPermitApplicationRecommendationDocument = new entPermitApplicationRecommendationDocument();
            if (this.ibusPermitApplicationRecommendationDocument != null)
            {
                lentPermitApplicationRecommendation.PentPermitApplicationRecommendationDocument = this.ibusPermitApplicationRecommendationDocument.GetProto();
            }
            if (this.ilstbusPermitApplicationRecommendationCheckList != null && this.ilstbusPermitApplicationRecommendationCheckList.Count > 0)
            {
                foreach (busPermitApplicationRecommendationCheckList obj in this.ilstbusPermitApplicationRecommendationCheckList)
                {
                    lentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationCheckList.Add(obj.GetProto());
                }
            }
            if (this.ilstbusPermitApplicationRecommendationRejectReason != null && this.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
            {
                foreach (busPermitApplicationRecommendationRejectReason obj in this.ilstbusPermitApplicationRecommendationRejectReason)
                {
                    lentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationRejectReason.Add(obj.GetProto());
                }
            }
            if (this.ilstbusPermitApplicationRecommendationOnhold != null && this.ilstbusPermitApplicationRecommendationOnhold.Count > 0)
            {
                foreach (busPermitApplicationRecommendationOnhold obj in this.ilstbusPermitApplicationRecommendationOnhold)
                {
                    lentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationOnhold.Add(obj.GetProto());
                }
            }
            if (this.ilstbusPermitApplicationRecommendationDocument != null && this.ilstbusPermitApplicationRecommendationDocument.Count > 0)
            {
                foreach (busPermitApplicationRecommendationDocument obj in this.ilstbusPermitApplicationRecommendationDocument)
                {
                    lentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationDocument.Add(obj.GetProto());
                }
            }
            if (this.ilstbusPermitApplicationRecommendationRemark != null && this.ilstbusPermitApplicationRecommendationRemark.Count > 0)
            {
                foreach (busPermitApplicationRecommendationRemark obj in this.ilstbusPermitApplicationRecommendationRemark)
                {
                    lentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationRemark.Add(obj.GetProto());
                }
            }

            if (this.ilstbusPermitApplicationRecommendationConditionalApprove != null && this.ilstbusPermitApplicationRecommendationConditionalApprove.Count > 0)
            {
                foreach (busPermitApplicationRecommendationConditionalApprove obj in this.ilstbusPermitApplicationRecommendationConditionalApprove)
                {
                    lentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationConditionalApprove.Add(obj.GetProto());
                }
            }

            if (this.ilstbusPermitApplicationRecommendationInterviewSchedule != null && this.ilstbusPermitApplicationRecommendationInterviewSchedule.Count > 0)
            {
                foreach (busPermitApplicationRecommendationInterviewSchedule obj in this.ilstbusPermitApplicationRecommendationInterviewSchedule)
                {
                    lentPermitApplicationRecommendation.PlstentPermitApplicationRecommendationInterviewSchedule.Add(obj.GetProto());
                }
            }

            lentPermitApplicationRecommendation.PentPermitApplicationRecommendationInterviewSchedule = new entPermitApplicationRecommendationInterviewSchedule();
            if (this.ibusPermitApplicationRecommendationInterviewSchedule != null)
            {
                lentPermitApplicationRecommendation.PentPermitApplicationRecommendationInterviewSchedule = this.ibusPermitApplicationRecommendationInterviewSchedule.GetProto();
            }

            if (this.ilstbusImmigrationSearchApplicantExemptionbyDesentQualify != null && this.ilstbusImmigrationSearchApplicantExemptionbyDesentQualify.Count > 0)
            {
                foreach (busImmigrationSearchApplicantExemptionbyDesentQualify obj in this.ilstbusImmigrationSearchApplicantExemptionbyDesentQualify)
                {
                    lentPermitApplicationRecommendation.LstentImmigrationSearchApplicantExemptionbyDesentQualify.Add(obj.GetProto());
                }
            }

            lentPermitApplicationRecommendation.PentImmigrationSearchApplication = new entImmigrationSearchApplication();
            if (this.ibusImmigrationSearchApplication != null)
            {
                lentPermitApplicationRecommendation.PentImmigrationSearchApplication = this.ibusImmigrationSearchApplication.GetProto();
            }

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendation);
            return lentPermitApplicationRecommendation;
        }
    }
}
