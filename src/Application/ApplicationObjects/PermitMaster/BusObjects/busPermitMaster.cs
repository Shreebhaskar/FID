using Galaxy.BaseObjects;
using Galaxy.Common;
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
    public class busPermitMaster : busBase
    {

        public busPermitMaster()
        {
            idoBase = new cdoPermitMaster();

            ilstbusPermitMasterApplicationDeclaration = new List<busPermitMasterApplicationDeclaration>();
            ilstbusPermitMasterCharacterDeclaration = new List<busPermitMasterCharacterDeclaration>();
            ilstbusPermitMasterChecklist = new List<busPermitMasterChecklist>();
            ilstbusPermitMasterDocument = new List<busPermitMasterDocument>();
            ilstbusPermitMasterFees = new List<busPermitMasterFees>();
            ilstbusPermitMasterQuestions = new List<busPermitMasterQuestions>();
        }

        [DataMember]
        public cdoPermitMaster idoBase { get; set; }

        [DataMember]
        public List<busPermitMasterApplicationDeclaration> ilstbusPermitMasterApplicationDeclaration { get; set; }

        [DataMember]
        public List<busPermitMasterCharacterDeclaration> ilstbusPermitMasterCharacterDeclaration { get; set; }

        [DataMember]
        public List<busPermitMasterChecklist> ilstbusPermitMasterChecklist { get; set; }

        [DataMember]
        public List<busPermitMasterDocument> ilstbusPermitMasterDocument { get; set; }

        [DataMember]
        public List<busPermitMasterFees> ilstbusPermitMasterFees { get; set; }

        [DataMember]
        public List<busPermitMasterQuestions> ilstbusPermitMasterQuestions { get; set; }      

    }
}
