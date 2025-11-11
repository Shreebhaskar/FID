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
    public partial class busInstitutionRegistration : busBase
    {
        public busInstitutionRegistration()
        {
            idoBase = new cdoInstitutionRegistration();
            ilstbusInstitutionRegistrationAssignedOfficerHistory = new List<busInstitutionRegistrationAssignedOfficerHistory>();
            ilstbusInstitutionRegistrationChecklist = new List<busInstitutionRegistrationChecklist>();
            ilstbusInstitutionRegistrationContacts = new List<busInstitutionRegistrationContacts>();
            ilstbusInstitutionRegistrationDocument = new List<busInstitutionRegistrationDocument>();
            ilstbusInstitutionRegistrationEmailHistory = new List<busInstitutionRegistrationEmailHistory>();
            ilstbusInstitutionRegistrationNotes = new List<busInstitutionRegistrationNotes>();
            ilstbusInstitutionRegistrationSearch = new List<busInstitutionRegistrationSearch>();
            ilstbusInstitutionRegistrationStatusHistory = new List<busInstitutionRegistrationStatusHistory>();
            //ibusAddress = new List<busAddress>();
            ibusInstitutionRegistrationPrimaryContact = new busInstitutionRegistrationContacts();
            ientAddress = new entAddress();
        }

        [DataMember]
        public cdoInstitutionRegistration idoBase { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationAssignedOfficerHistory> ilstbusInstitutionRegistrationAssignedOfficerHistory { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationChecklist> ilstbusInstitutionRegistrationChecklist { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationContacts> ilstbusInstitutionRegistrationContacts { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationDocument> ilstbusInstitutionRegistrationDocument { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationEmailHistory> ilstbusInstitutionRegistrationEmailHistory { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationNotes> ilstbusInstitutionRegistrationNotes { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationSearch> ilstbusInstitutionRegistrationSearch { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationStatusHistory> ilstbusInstitutionRegistrationStatusHistory { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public busInstitutionRegistrationContacts ibusInstitutionRegistrationPrimaryContact { get; set; }

        /// <summary>
        /// Work Flow
        /// </summary>
        [DataMember]
        public busWorkflow ibusWorkflow { get; set; }
    }
}
