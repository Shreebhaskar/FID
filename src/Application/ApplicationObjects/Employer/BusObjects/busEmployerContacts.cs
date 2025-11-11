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
    public partial class busEmployerContacts : busBase
    {
        public busEmployerContacts()
        {
            idoBase = new cdoEmployerContacts();
            ientAddress = new entAddress();
            ientPhotoFile=new entPhotoFile();

            ilstbusEmployerContactPermitType = new List<busEmployerContactPermitType>();
        }


        [DataMember]
        public cdoEmployerContacts idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public entPhotoFile ientPhotoFile { get; set; }

        [DataMember]
        public List<busEmployerContactPermitType> ilstbusEmployerContactPermitType { get; set; }
    }
}
