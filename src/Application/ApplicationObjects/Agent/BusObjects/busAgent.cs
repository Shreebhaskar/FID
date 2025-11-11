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
    public partial class busAgent : busBase
    {
        public busAgent()
        {
            idoBase = new cdoAgent();
            ilstbusAgentContact = new List<busAgentContact>();
            ilstbusAgentDocuments = new List<busAgentDocuments>();
            ibusAgentLogo = new busAgentLogo();
            ientAddress = new entAddress();
            ilstbusEmployer = new List<busEmployer>();
            ientPhotoFile=new entPhotoFile();
            ilstbusPermitApplication = new List<busPermitApplication>();

        }

        [DataMember]
        public cdoAgent idoBase { get; set; }

        [DataMember]
        public List<busAgentContact> ilstbusAgentContact { get; set; }

        [DataMember]
        public List<busAgentDocuments> ilstbusAgentDocuments { get; set; }

        [DataMember]
        public List<busEmployer> ilstbusEmployer { get; set; }

        [DataMember]
        public busAgentLogo ibusAgentLogo { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }
        
        [DataMember]
        public entPhotoFile ientPhotoFile { get; set; }

        [DataMember]
        public List<busPermitApplication> ilstbusPermitApplication { get; set; }

        
    }
}
