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
    public partial class busAgentContact : busBase
    {
        public busAgentContact()
        {
            idoBase = new cdoAgentContact();
            ientAddress = new entAddress();
            ientPhotoFile=new entPhotoFile();
        }

        [DataMember]
        public cdoAgentContact idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public entPhotoFile ientPhotoFile { get; set; }
    }
}
