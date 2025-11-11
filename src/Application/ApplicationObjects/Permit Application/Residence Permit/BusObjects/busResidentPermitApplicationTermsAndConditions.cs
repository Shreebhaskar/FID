using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationTermsAndConditions : busBase
    {
        public busResidentPermitApplicationTermsAndConditions()
        {
            idoBase = new cdoResidentPermitApplicationTermsAndConditions();

        }

        [DataMember]
        public cdoResidentPermitApplicationTermsAndConditions idoBase { get; set; }
    }
}
