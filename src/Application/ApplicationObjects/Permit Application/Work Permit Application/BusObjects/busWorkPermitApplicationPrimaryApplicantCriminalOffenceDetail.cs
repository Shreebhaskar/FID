using Galaxy.BaseObjects;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail : busBase
    {
        public busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail()
        {
            idoBase = new cdoWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail();

        }

        [DataMember]
        public cdoWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail idoBase { get; set; }



    }
}
