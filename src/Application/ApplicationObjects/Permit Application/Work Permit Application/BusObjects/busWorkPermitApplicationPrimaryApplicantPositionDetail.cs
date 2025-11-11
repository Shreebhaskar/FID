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
    public partial class busWorkPermitApplicationPrimaryApplicantPositionDetail : busBase
    {
        public busWorkPermitApplicationPrimaryApplicantPositionDetail()
        {
            idoBase = new cdoWorkPermitApplicationPrimaryApplicantPositionDetail();
            ilstbusWorkPermitApplicationLocalPersonAndPositionDetail = new List<busWorkPermitApplicationLocalPersonAndPositionDetail>();
            ilstbusWorkPermitApplicationPositionAdvertisementDetail = new List<busWorkPermitApplicationPositionAdvertisementDetail>();
        }

        [DataMember]
        public cdoWorkPermitApplicationPrimaryApplicantPositionDetail idoBase { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationLocalPersonAndPositionDetail> ilstbusWorkPermitApplicationLocalPersonAndPositionDetail { get; set; } 
        [DataMember]
        public List<busWorkPermitApplicationPositionAdvertisementDetail> ilstbusWorkPermitApplicationPositionAdvertisementDetail { get; set; }

        



    }
}
