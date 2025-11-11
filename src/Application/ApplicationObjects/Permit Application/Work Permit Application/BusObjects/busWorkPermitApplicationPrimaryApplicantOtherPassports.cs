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
    public partial class busWorkPermitApplicationPrimaryApplicantOtherPassports : busBase
    {
        public busWorkPermitApplicationPrimaryApplicantOtherPassports()
        {
            idoBase = new cdoWorkPermitApplicationPrimaryApplicantOtherPassports();

        }

        [DataMember]
        public cdoWorkPermitApplicationPrimaryApplicantOtherPassports idoBase { get; set; }



    }
}
