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
    public partial class busWorkPermitApplicationOverseasEmployerDetail : busBase
    {
        public busWorkPermitApplicationOverseasEmployerDetail()
        {
            idoBase = new cdoWorkPermitApplicationOverseasEmployerDetail();
            ientAddress = new entAddress();
        }

        [DataMember]
        public cdoWorkPermitApplicationOverseasEmployerDetail idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }


    }
}
