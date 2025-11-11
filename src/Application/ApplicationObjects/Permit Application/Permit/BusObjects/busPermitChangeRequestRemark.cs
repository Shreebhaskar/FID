using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitChangeRequestRemark : busBase
    {
        public busPermitChangeRequestRemark()
        {
            idoBase = new cdoPermitChangeRequestRemark();
        }

        [DataMember]
        public cdoPermitChangeRequestRemark idoBase { get; set; }
    }
} 
