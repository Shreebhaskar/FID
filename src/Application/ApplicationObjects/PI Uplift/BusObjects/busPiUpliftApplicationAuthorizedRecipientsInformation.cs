using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationAuthorizedRecipientsInformation : busBase
    {
        public busPiUpliftApplicationAuthorizedRecipientsInformation()
        {
            idoBase = new cdoPiUpliftApplicationAuthorizedRecipientsInformation();
            ientbussinessAddress = new entAddress();
            ientBusinessorResidentialAddress = new entAddress();
        }
        [DataMember]

        public cdoPiUpliftApplicationAuthorizedRecipientsInformation idoBase { get; set; }


        [DataMember]
        public entAddress ientbussinessAddress { get; set; }


        [DataMember]
        public entAddress ientBusinessorResidentialAddress { get; set; }
    }
}
