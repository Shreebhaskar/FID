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
    public partial class busEmployer : busBase
    {
        public busEmployer()
        {
            idoBase = new cdoEmployer();
            ilstbusEmployerAgentLink = new List<busEmployerAgentLink>();
            ilstbusEmployerContacts = new List<busEmployerContacts>();
            ilstbusEmployerDocuments = new List<busEmployerDocuments>();
            //ibusEmployerLogo = new busEmployerLogo();
            ientAddress = new entAddress();
            ientPhotoFile = new entPhotoFile();

            ilstbusAgent = new List<busAgent>();
        }

        [DataMember]
        public cdoEmployer idoBase { get; set; }

        [DataMember]
        public List<busEmployerAgentLink> ilstbusEmployerAgentLink { get; set; }

        [DataMember]
        public List<busEmployerContacts> ilstbusEmployerContacts { get; set; }

        [DataMember]
        public List<busEmployerDocuments> ilstbusEmployerDocuments { get; set; }

        //[DataMember]
        //public busEmployerLogo ibusEmployerLogo { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public entPhotoFile ientPhotoFile { get; set; }


        [DataMember]
        public List<busAgent> ilstbusAgent { get; set; }
    }
}
