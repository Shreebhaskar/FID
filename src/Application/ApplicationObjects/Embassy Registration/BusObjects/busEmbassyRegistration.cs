using Master.Entity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Galaxy.Workflow.Runtime;


namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmbassyRegistration : busBase
    {
        public busEmbassyRegistration()
        {
            idoBase = new cdoEmbassyRegistration();
            ilstbusEmbassyRegistrationAssignedOfficerHistory = new List<busEmbassyRegistrationAssignedOfficerHistory>();
            ilstbusEmbassyRegistrationChecklist = new List<busEmbassyRegistrationChecklist>();
            ilstbusEmbassyRegistrationContacts = new List<busEmbassyRegistrationContacts>();
            ilstbusEmbassyRegistrationDocument = new List<busEmbassyRegistrationDocument>();
            ilstbusEmbassyRegistrationEmailHistory = new List<busEmbassyRegistrationEmailHistory>();
            ilstbusEmbassyRegistrationNotes = new List<busEmbassyRegistrationNotes>();
            ilstbusEmbassyRegistrationSearch = new List<busEmbassyRegistrationSearch>();
            ilstbusEmbassyRegistrationStatusHistory = new List<busEmbassyRegistrationStatusHistory>();
            //ibusAddress = new List<busAddress>();
            ibusEmbassyRegistrationPrimaryContact = new busEmbassyRegistrationContacts();
            ientAddress = new entAddress();
        }

        [DataMember]
        public cdoEmbassyRegistration idoBase { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationAssignedOfficerHistory> ilstbusEmbassyRegistrationAssignedOfficerHistory { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationChecklist> ilstbusEmbassyRegistrationChecklist { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationContacts> ilstbusEmbassyRegistrationContacts { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationDocument> ilstbusEmbassyRegistrationDocument { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationEmailHistory> ilstbusEmbassyRegistrationEmailHistory { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationNotes> ilstbusEmbassyRegistrationNotes { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationSearch> ilstbusEmbassyRegistrationSearch { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationStatusHistory> ilstbusEmbassyRegistrationStatusHistory { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public busEmbassyRegistrationContacts ibusEmbassyRegistrationPrimaryContact { get; set; }

        /// <summary>
        /// Work Flow
        /// </summary>
        [DataMember]
        public busWorkflow ibusWorkflow { get; set; }
    }
}
