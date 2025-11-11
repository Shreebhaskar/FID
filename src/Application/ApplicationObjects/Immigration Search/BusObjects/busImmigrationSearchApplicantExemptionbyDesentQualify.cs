using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicantExemptionbyDesentQualify : busBase
    {
        public busImmigrationSearchApplicantExemptionbyDesentQualify()
        {
            idoBase = new cdoImmigrationSearchApplicantExemptionbyDesentQualify();
        }

        [DataMember]
        public cdoImmigrationSearchApplicantExemptionbyDesentQualify idoBase { get; set; }
    }
}
