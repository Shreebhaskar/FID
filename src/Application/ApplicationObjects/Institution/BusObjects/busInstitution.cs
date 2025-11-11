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
    public partial class busInstitution : busBase
    {
        public busInstitution()
        {
            idoBase = new cdoInstitution();
            ilstbusInstitutionContacts = new List<busInstitutionContacts>();
            ilstbusInstitutionDocuments = new List<busInstitutionDocuments>();
            //ibusInstitutionLogo = new busInstitutionLogo();
            ientAddress = new entAddress();
            ientPhotoFile = new entPhotoFile();
        }

        [DataMember]
        public cdoInstitution idoBase { get; set; }

        [DataMember]
        public List<busInstitutionContacts> ilstbusInstitutionContacts { get; set; }

        [DataMember]
        public List<busInstitutionDocuments> ilstbusInstitutionDocuments { get; set; }

        //[DataMember]
        //public busInstitutionLogo ibusInstitutionLogo { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }

        [DataMember]
        public entPhotoFile ientPhotoFile { get; set; }
    }
}
