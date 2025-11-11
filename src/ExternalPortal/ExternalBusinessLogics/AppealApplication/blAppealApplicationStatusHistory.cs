using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAppealApplicationStatusHistory : blBase
    {
        public blAppealApplicationStatusHistory(busAppealApplicationStatusHistory abusAppealApplicationStatusHistory) : base(abusAppealApplicationStatusHistory)
        {
            ibusAppealApplicationStatusHistory = abusAppealApplicationStatusHistory;
            iDLBase = new dlBase(abusAppealApplicationStatusHistory.idoBase);
        }

        [DataMember]
        public busAppealApplicationStatusHistory ibusAppealApplicationStatusHistory { get; private set; }
    }
}
