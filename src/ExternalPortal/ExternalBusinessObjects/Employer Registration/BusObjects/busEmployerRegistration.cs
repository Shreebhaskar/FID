using Master.Entity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Galaxy.Workflow.Runtime;


namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmployerRegistration : busBase
    {
        public busEmployerRegistration()
        {
            idoBase = new cdoEmployerRegistration();
            ilstbusEmployerRegistrationAssignedOfficerHistory = new List<busEmployerRegistrationAssignedOfficerHistory>();
            ilstbusEmployerRegistrationChecklist = new List<busEmployerRegistrationChecklist>();
            ilstbusEmployerRegistrationContacts = new List<busEmployerRegistrationContacts>();
            ilstbusEmployerRegistrationDocument = new List<busEmployerRegistrationDocument>();
            ilstbusEmployerRegistrationEmailHistory = new List<busEmployerRegistrationEmailHistory>();
            ilstbusEmployerRegistrationNotes = new List<busEmployerRegistrationNotes>();
            ilstbusEmployerRegistrationSearch = new List<busEmployerRegistrationSearch>();
            ilstbusEmployerRegistrationStatusHistory = new List<busEmployerRegistrationStatusHistory>();
            //ibusAddress = new List<busAddress>();
            ientAddress = new entAddress();
            ibusEmployerRegistrationPrimaryContact = new busEmployerRegistrationContacts();
        }

        [DataMember]
        public cdoEmployerRegistration idoBase { get; set; }

        [DataMember]
        public List<busEmployerRegistrationAssignedOfficerHistory> ilstbusEmployerRegistrationAssignedOfficerHistory { get; set; }

        [DataMember]
        public List<busEmployerRegistrationChecklist> ilstbusEmployerRegistrationChecklist { get; set; }

        [DataMember]
        public List<busEmployerRegistrationContacts> ilstbusEmployerRegistrationContacts { get; set; }

        [DataMember]
        public List<busEmployerRegistrationDocument> ilstbusEmployerRegistrationDocument { get; set; }

        [DataMember]
        public List<busEmployerRegistrationEmailHistory> ilstbusEmployerRegistrationEmailHistory { get; set; }

        [DataMember]
        public List<busEmployerRegistrationNotes> ilstbusEmployerRegistrationNotes { get; set; }

        [DataMember]
        public List<busEmployerRegistrationSearch> ilstbusEmployerRegistrationSearch { get; set; }

        [DataMember]
        public List<busEmployerRegistrationStatusHistory> ilstbusEmployerRegistrationStatusHistory { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public busEmployerRegistrationContacts ibusEmployerRegistrationPrimaryContact { get; set; }

        /// <summary>
        /// Work Flow
        /// </summary>
        [DataMember]
        public busWorkflow ibusWorkflow { get; set; }
    }
}
