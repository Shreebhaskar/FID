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
    public class busPersonPassportDetail : busBase
    {

        public busPersonPassportDetail()
        {
            idoBase = new cdoPersonPassportDetail();
        }

        [DataMember]
        public cdoPersonPassportDetail idoBase { get; set; }
    }
}
