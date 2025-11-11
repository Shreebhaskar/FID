using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busAppealApplicationRequiredInformation : busBase
    {
        public busAppealApplicationRequiredInformation()
        {
            idoBase = new cdoAppealApplicationRequiredInformation();
            ilstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();
            ilstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();
            ilstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();
            ilstbusPermitApplicationRecommendationRejectReason = new List<busPermitApplicationRecommendationRejectReason>();
            ilstbusStudyPermitApplicationDocuments = new List<busStudyPermitApplicationDocuments>();
            ilstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
        }

        [DataMember]
        public cdoAppealApplicationRequiredInformation idoBase { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationDocuments> ilstbusWorkPermitApplicationDocuments { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationDocuments> ilstbusInvestorPermitApplicationDocuments { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationRejectReason> ilstbusPermitApplicationRecommendationRejectReason { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationDocuments> ilstbusVisitorsVisaApplicationDocuments { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationDocuments> ilstbusStudyPermitApplicationDocuments { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationDocuments> ilstbusResidentPermitApplicationDocuments { get; set; }
    }
}