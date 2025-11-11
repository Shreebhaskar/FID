using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationGroup : busBase
    {
        public busVisitorsVisaApplicationGroup() 
        {
            idoBase = new cdoVisitorsVisaApplicationGroup();
        }

        [DataMember]
        public cdoVisitorsVisaApplicationGroup idoBase { get; set; }
    }
}
