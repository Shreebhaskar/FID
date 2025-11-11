using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
   
    public partial class busResidentPermitApplicationFees : busBase
    {
        public busResidentPermitApplicationFees()
        {
            idoBase = new cdoResidentPermitApplicationFees();

        }

        [DataMember]
        public cdoResidentPermitApplicationFees idoBase { get; set; }
    }
}
