using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{

    [DataContract]
    [Serializable]
    public partial class busExemptionExistingPermitApplication : busBase
    {
        public busExemptionExistingPermitApplication()
        {
            idoBase = new cdoExemptionExistingPermitApplication();
        }
        [DataMember]
        public cdoExemptionExistingPermitApplication idoBase { get; set; }

        
    }
}
