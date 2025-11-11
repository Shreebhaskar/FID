using Galaxy.BaseObjects;
using Galaxy.Workflow.Runtime;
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
    public partial class busAppealApplication : busBase
    {
        public busAppealApplication()
        {
            idoBase = new cdoAppealApplication();
            ibusPermitApplication = new busPermitApplication();
            ilstbusAppealApplicationRecommendation = new List<busAppealApplicationRecommendation>();
            ilstbusAppealApplicationDocuments = new List<busAppealApplicationDocuments>();
            ilstbusAppealApplicationCheckList = new List<busAppealApplicationCheckList>();
            ilstbusAppealApplicationAssignedOfficerHistory = new List<busAppealApplicationAssignedOfficerHistory>();
            ilstbusAppealApplicationStatusHistory = new List<busAppealApplicationStatusHistory>();
            ilstbusAppealApplicationEmailHistory = new List<busAppealApplicationEmailHistory>();

            ibusWorkflow=new busWorkflow();
        }

        [DataMember]
        public cdoAppealApplication idoBase { get; set; }

        [DataMember]
        public busPermitApplication ibusPermitApplication { get; set; }

        [DataMember]
        public List<busAppealApplicationRecommendation> ilstbusAppealApplicationRecommendation { get; set; }

        [DataMember]
        public List<busAppealApplicationCheckList> ilstbusAppealApplicationCheckList { get; set; }

        [DataMember]
        public List<busAppealApplicationDocuments> ilstbusAppealApplicationDocuments { get; set; }  

        [DataMember]
        public List<busAppealApplicationAssignedOfficerHistory> ilstbusAppealApplicationAssignedOfficerHistory { get; set; }

        [DataMember]
        public List<busAppealApplicationStatusHistory> ilstbusAppealApplicationStatusHistory { get; set; }

        [DataMember]
        public List<busAppealApplicationEmailHistory> ilstbusAppealApplicationEmailHistory { get; set; }

        /// <summary>
        /// Work Flow
        /// </summary>
        [DataMember]
        public busWorkflow ibusWorkflow { get; set; }

    }
}
