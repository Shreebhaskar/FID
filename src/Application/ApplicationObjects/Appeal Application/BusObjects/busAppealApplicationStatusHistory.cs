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
    public partial class busAppealApplicationStatusHistory : busBase
    {
        public busAppealApplicationStatusHistory()
        {
            idoBase = new cdoAppealApplicationStatusHistory();
        }

        [DataMember]
        public cdoAppealApplicationStatusHistory idoBase { get; set; }
    }
}
