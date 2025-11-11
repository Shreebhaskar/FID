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
    public partial class busVisitorsVisaApplicationPrimaryApplicantOtherPassports : busBase
    {
        public busVisitorsVisaApplicationPrimaryApplicantOtherPassports() 
        {
            idoBase = new cdoVisitorsVisaApplicationPrimaryApplicantOtherPassports();
        }

        [DataMember]
        public cdoVisitorsVisaApplicationPrimaryApplicantOtherPassports idoBase {  get; set; }
    }
}
