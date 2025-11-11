using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationPrimaryApplicantEmploymentDetail : busBase
    {
        public busExemptionApplicationPrimaryApplicantEmploymentDetail()
        {
            idoBase = new cdoExemptionApplicationPrimaryApplicantEmploymentDetail();
            ilstbusExemptionApplicationEmployemnetPersonDocuments = new List<busExemptionApplicationDocuments>();
        }
        [DataMember]
        public cdoExemptionApplicationPrimaryApplicantEmploymentDetail idoBase { get; set; }
        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationEmployemnetPersonDocuments { get; set; }


    }
}
