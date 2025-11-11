using Galaxy.BaseObjects;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{ 
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busPermitApplicationRecommendation : busBase
    {
        public busPermitApplicationRecommendation()
        {
            idoBase = new cdoPermitApplicationRecommendation();
            iDDLStatus = new List<entDDLClass>();
            ilstbusPermitApplicationRecommendationOnhold = new List<busPermitApplicationRecommendationOnhold>();
            ilstbusPermitApplicationRecommendationCheckList = new List<busPermitApplicationRecommendationCheckList>();
            ibusPermitApplicationRecommendationDocument = new busPermitApplicationRecommendationDocument();
            ilstbusPermitApplicationRecommendationRejectReason = new List<busPermitApplicationRecommendationRejectReason>();
            ilstbusPermitApplicationRecommendationDocument = new List<busPermitApplicationRecommendationDocument>();
            ilstbusPermitApplicationRecommendationRemark = new List<busPermitApplicationRecommendationRemark>();
            ilstbusPermitApplicationRecommendationConditionalApprove = new List<busPermitApplicationRecommendationConditionalApprove>();
            ilstbusPermitApplicationRecommendationInterviewSchedule = new List<busPermitApplicationRecommendationInterviewSchedule>();
            ibusPermitApplicationRecommendationInterviewSchedule = new busPermitApplicationRecommendationInterviewSchedule();
            ilstbusImmigrationSearchApplicantExemptionbyDesentQualify = new List<busImmigrationSearchApplicantExemptionbyDesentQualify>();
            ibusImmigrationSearchApplication = new busImmigrationSearchApplication();
        }


        
        [DataMember]
        public cdoPermitApplicationRecommendation idoBase { get; set; }

        [DataMember]
        public List<entDDLClass> iDDLStatus { get; set; }

        [DataMember]
        public busPermitApplicationRecommendationDocument ibusPermitApplicationRecommendationDocument { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationOnhold> ilstbusPermitApplicationRecommendationOnhold { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationCheckList> ilstbusPermitApplicationRecommendationCheckList { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationRejectReason> ilstbusPermitApplicationRecommendationRejectReason { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationDocument> ilstbusPermitApplicationRecommendationDocument { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationRemark> ilstbusPermitApplicationRecommendationRemark { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationConditionalApprove> ilstbusPermitApplicationRecommendationConditionalApprove { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationInterviewSchedule> ilstbusPermitApplicationRecommendationInterviewSchedule { get; set; }

        [DataMember]
        public busPermitApplicationRecommendationInterviewSchedule ibusPermitApplicationRecommendationInterviewSchedule { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicantExemptionbyDesentQualify> ilstbusImmigrationSearchApplicantExemptionbyDesentQualify { get; set; }

        [DataMember]
        public busImmigrationSearchApplication ibusImmigrationSearchApplication { get; set; }
    }
}
