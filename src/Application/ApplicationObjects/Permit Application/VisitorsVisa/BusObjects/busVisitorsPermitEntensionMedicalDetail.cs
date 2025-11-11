using Galaxy.BaseObjects;
using Master.Entity;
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
    public partial class busVisitorsPermitEntensionMedicalDetail : busBase
    {
        public busVisitorsPermitEntensionMedicalDetail()
        {
            idoBase = new cdoVisitorsPermitEntensionMedicalDetail();
        }

        [DataMember]
        public cdoVisitorsPermitEntensionMedicalDetail idoBase { get; set; }


        [DataMember]
        public entAddress ihospitalAdress { get; set; }

    }
}
