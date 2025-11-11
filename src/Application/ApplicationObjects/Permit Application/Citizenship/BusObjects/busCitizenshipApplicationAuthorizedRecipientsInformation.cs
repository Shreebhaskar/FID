using Galaxy.BaseObjects;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationAuthorizedRecipientsInformation : busBase
    {
        public busCitizenshipApplicationAuthorizedRecipientsInformation()
        {
            idoBase = new cdoCitizenshipApplicationAuthorizedRecipientsInformation();
            ientbussinessAddress = new entAddress();
            ientBusinessorResidentialAddress = new entAddress();
        }

        [DataMember]
        public cdoCitizenshipApplicationAuthorizedRecipientsInformation idoBase { get; set; }

        [DataMember]
        public entAddress ientbussinessAddress { get; set; }


        [DataMember]
        public entAddress ientBusinessorResidentialAddress { get; set; }
    }
}
