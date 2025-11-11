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
    public partial class busWorkPermitApplicationPersonCurrentEmployment : busBase
    {
        public busWorkPermitApplicationPersonCurrentEmployment()
        {
            idoBase = new cdoWorkPermitApplicationPersonCurrentEmployment();
            ientAddress = new entAddress();


        }

        [DataMember]
        public cdoWorkPermitApplicationPersonCurrentEmployment idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }



    }
}
