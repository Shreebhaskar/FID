using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicantExemptionbyDesentQualify : doImmigrationSearchApplicantExemptionbyDesentQualify
    {
        public cdoImmigrationSearchApplicantExemptionbyDesentQualify()
        {
            reason_id = 4092;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string reason_description { get; set; }
    }
}
