using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busWorkPermitApplicationGroup : busBase
    {
        public busWorkPermitApplicationGroup()
        {
            idoBase = new cdoWorkPermitApplicationGroup();
        }

        [DataMember]
        public cdoWorkPermitApplicationGroup idoBase { get; set; }
    }
}
