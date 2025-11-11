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
    public partial class busInstitutionContacts : busBase
    {
        public busInstitutionContacts()
        {
            idoBase = new cdoInstitutionContacts();
            ientAddress = new entAddress();
            ientPhotoFile=new entPhotoFile();

            ilstbusInstitutionContactPermitType = new List<busInstitutionContactPermitType>();
        }


        [DataMember]
        public cdoInstitutionContacts idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public entPhotoFile ientPhotoFile { get; set; }


        [DataMember]
        public List<busInstitutionContactPermitType> ilstbusInstitutionContactPermitType { get; set; }
    }
}
