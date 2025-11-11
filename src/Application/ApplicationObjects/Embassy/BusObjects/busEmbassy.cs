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
    public partial class busEmbassy : busBase
    {
        public busEmbassy()
        {
            idoBase = new cdoEmbassy();
            ilstbusEmbassyContacts = new List<busEmbassyContacts>();
            ilstbusEmbassyDocuments = new List<busEmbassyDocuments>();
            //ibusEmbassyLogo = new busEmbassyLogo();
            ientAddress = new entAddress();
            ientPhotoFile = new entPhotoFile();

            ilstbusAgent = new List<busAgent>();
        }

        [DataMember]
        public cdoEmbassy idoBase { get; set; }

        [DataMember]
        public List<busEmbassyContacts> ilstbusEmbassyContacts { get; set; }

        [DataMember]
        public List<busEmbassyDocuments> ilstbusEmbassyDocuments { get; set; }

        //[DataMember]
        //public busEmbassyLogo ibusEmbassyLogo { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public entPhotoFile ientPhotoFile { get; set; }


        [DataMember]
        public List<busAgent> ilstbusAgent { get; set; }
    }
}
