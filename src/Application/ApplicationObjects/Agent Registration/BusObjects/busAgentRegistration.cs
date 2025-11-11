using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busAgentRegistration : busBase
    {
        public busAgentRegistration()
        {
            idoBase = new cdoAgentRegistration();
            ilstbusAgentRegistrationAssignedOfficerHistory = new List<busAgentRegistrationAssignedOfficerHistory>();
            ilstbusAgentRegistrationChecklist = new List<busAgentRegistrationChecklist>();
            ilstbusAgentRegistrationContact = new List<busAgentRegistrationContact>();
            ilstbusAgentRegistrationDocument = new List<busAgentRegistrationDocument>();
            ilstbusAgentRegistrationEmailHistory = new List<busAgentRegistrationEmailHistory>();
            ilstbusAgentRegistrationNotes = new List<busAgentRegistrationNotes>();
            ilstbusAgentRegistrationSearch = new List<busAgentRegistrationSearch>();
            ilstbusAgentRegistrationStatusHistory = new List<busAgentRegistrationStatusHistory>();
            ibusAgentRegistrationPrimaryContact = new busAgentRegistrationContact();
            ientAddress = new entAddress();
        }

        [DataMember]
        public cdoAgentRegistration idoBase { get; set; }

        [DataMember]
        public List<busAgentRegistrationAssignedOfficerHistory> ilstbusAgentRegistrationAssignedOfficerHistory { get; set; }

        [DataMember]
        public List<busAgentRegistrationChecklist> ilstbusAgentRegistrationChecklist { get; set; }

        [DataMember]
        public List<busAgentRegistrationContact> ilstbusAgentRegistrationContact { get; set; }

        [DataMember]
        public List<busAgentRegistrationDocument> ilstbusAgentRegistrationDocument { get; set; }

        [DataMember]
        public List<busAgentRegistrationEmailHistory> ilstbusAgentRegistrationEmailHistory { get; set; }

        [DataMember]
        public List<busAgentRegistrationNotes> ilstbusAgentRegistrationNotes { get; set; }

        [DataMember]
        public List<busAgentRegistrationSearch> ilstbusAgentRegistrationSearch { get; set; }

        [DataMember]
        public List<busAgentRegistrationStatusHistory> ilstbusAgentRegistrationStatusHistory { get; set; }



        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public busAgentRegistrationContact ibusAgentRegistrationPrimaryContact { get; set; }

        /// <summary>
        /// Work Flow
        /// </summary>
        [DataMember]
        public busWorkflow ibusWorkflow { get; set; }
    }
}
