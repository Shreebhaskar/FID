using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;


namespace ApplicationObjects
{
    public partial class busAppealApplicationRequiredInformation
    {
        public void GetBus(entAppealApplicationRequiredInformation aentAppealApplicationRequiredInformation)
        {
            Mapper.GetBus(aentAppealApplicationRequiredInformation, this.idoBase);

            if (aentAppealApplicationRequiredInformation.PlstentAppealApplicationRequiredDocuments != null && aentAppealApplicationRequiredInformation.PlstentAppealApplicationRequiredDocuments.Count > 0)
            {
                foreach (var lPermitApplicationRecommendation in aentAppealApplicationRequiredInformation.PlstentAppealApplicationRequiredDocuments)
                {
                    busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
                    lbusWorkPermitApplicationDocuments.GetBus(lPermitApplicationRecommendation);
                    this.ilstbusWorkPermitApplicationDocuments.Add(lbusWorkPermitApplicationDocuments);
                }
            }

            if (aentAppealApplicationRequiredInformation.PlstentInvestorAppealApplicationRequiredDocuments != null && aentAppealApplicationRequiredInformation.PlstentInvestorAppealApplicationRequiredDocuments.Count > 0)
            {
                foreach (var lPermitApplicationRecommendation in aentAppealApplicationRequiredInformation.PlstentInvestorAppealApplicationRequiredDocuments)
                {
                    busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
                    lbusInvestorPermitApplicationDocuments.GetBus(lPermitApplicationRecommendation);
                    this.ilstbusInvestorPermitApplicationDocuments.Add(lbusInvestorPermitApplicationDocuments);
                }
            }

            if (aentAppealApplicationRequiredInformation.PlstentPermitApplicationRecommendationRejectReason != null && aentAppealApplicationRequiredInformation.PlstentPermitApplicationRecommendationRejectReason.Count > 0)
            {
                foreach (var lPermitApplicationRecommendation in aentAppealApplicationRequiredInformation.PlstentPermitApplicationRecommendationRejectReason)
                {
                    busPermitApplicationRecommendationRejectReason lbusPermitApplicationRecommendationRejectReason = new busPermitApplicationRecommendationRejectReason();
                    lbusPermitApplicationRecommendationRejectReason.GetBus(lPermitApplicationRecommendation);
                    this.ilstbusPermitApplicationRecommendationRejectReason.Add(lbusPermitApplicationRecommendationRejectReason);
                }
            }

            if (aentAppealApplicationRequiredInformation.PlstentVisitorsVisaApplicationDocuments != null && aentAppealApplicationRequiredInformation.PlstentVisitorsVisaApplicationDocuments.Count > 0)
            {
                foreach (var lPermitApplicationRecommendation in aentAppealApplicationRequiredInformation.PlstentVisitorsVisaApplicationDocuments)
                {
                    busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
                    lbusVisitorsVisaApplicationDocuments.GetBus(lPermitApplicationRecommendation);
                    this.ilstbusVisitorsVisaApplicationDocuments.Add(lbusVisitorsVisaApplicationDocuments);
                }
            }

            if (aentAppealApplicationRequiredInformation.PlstentStudyPermitApplicationDocuments != null && aentAppealApplicationRequiredInformation.PlstentStudyPermitApplicationDocuments.Count > 0)
            {
                foreach (var lPermitApplicationRecommendation in aentAppealApplicationRequiredInformation.PlstentStudyPermitApplicationDocuments)
                {
                    busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
                    lbusStudyPermitApplicationDocuments.GetBus(lPermitApplicationRecommendation);
                    this.ilstbusStudyPermitApplicationDocuments.Add(lbusStudyPermitApplicationDocuments);
                }
            }

            if (aentAppealApplicationRequiredInformation.PlstentResidentPermitApplicationDocuments != null && aentAppealApplicationRequiredInformation.PlstentResidentPermitApplicationDocuments.Count > 0)
            {
                foreach (var lPermitApplicationRecommendation in aentAppealApplicationRequiredInformation.PlstentResidentPermitApplicationDocuments)
                {
                    busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
                    lbusResidentPermitApplicationDocuments.GetBus(lPermitApplicationRecommendation);
                    this.ilstbusResidentPermitApplicationDocuments.Add(lbusResidentPermitApplicationDocuments);
                }
            }
        }


        public entAppealApplicationRequiredInformation GetProto()
        {
            entAppealApplicationRequiredInformation lentAppealApplicationRequiredInformation = new entAppealApplicationRequiredInformation();
            Mapper.GetProto(this.idoBase, lentAppealApplicationRequiredInformation);

            if (this.ilstbusWorkPermitApplicationDocuments != null && this.ilstbusWorkPermitApplicationDocuments.Count > 0)
            {
                foreach (busWorkPermitApplicationDocuments obj in this.ilstbusWorkPermitApplicationDocuments)
                {
                    lentAppealApplicationRequiredInformation.PlstentAppealApplicationRequiredDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInvestorPermitApplicationDocuments != null && this.ilstbusInvestorPermitApplicationDocuments.Count > 0)
            {
                foreach (busInvestorPermitApplicationDocuments obj in this.ilstbusInvestorPermitApplicationDocuments)
                {
                    lentAppealApplicationRequiredInformation.PlstentInvestorAppealApplicationRequiredDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusPermitApplicationRecommendationRejectReason != null && this.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
            {
                foreach (busPermitApplicationRecommendationRejectReason obj in this.ilstbusPermitApplicationRecommendationRejectReason)
                {
                    lentAppealApplicationRequiredInformation.PlstentPermitApplicationRecommendationRejectReason.Add(obj.GetProto());
                }
            }


            if (this.ilstbusVisitorsVisaApplicationDocuments != null && this.ilstbusVisitorsVisaApplicationDocuments.Count > 0)
            {
                foreach (busVisitorsVisaApplicationDocuments obj in this.ilstbusVisitorsVisaApplicationDocuments)
                {
                    lentAppealApplicationRequiredInformation.PlstentVisitorsVisaApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusStudyPermitApplicationDocuments != null && this.ilstbusStudyPermitApplicationDocuments.Count > 0)
            {
                foreach (busStudyPermitApplicationDocuments obj in this.ilstbusStudyPermitApplicationDocuments)
                {
                    lentAppealApplicationRequiredInformation.PlstentStudyPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusResidentPermitApplicationDocuments != null && this.ilstbusResidentPermitApplicationDocuments.Count > 0)
            {
                foreach (busResidentPermitApplicationDocuments obj in this.ilstbusResidentPermitApplicationDocuments)
                {
                    lentAppealApplicationRequiredInformation.PlstentResidentPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentAppealApplicationRequiredInformation);
            return lentAppealApplicationRequiredInformation;
        }
    }   
}
