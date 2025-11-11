using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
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
    public class blPermitApplicationStatusHistory : blBase
    {
        public blPermitApplicationStatusHistory(busPermitApplicationStatusHistory abusPermitApplicationStatusHistory) : base(abusPermitApplicationStatusHistory)
        {
            ibusPermitApplicationStatusHistory = abusPermitApplicationStatusHistory;
            iDLBase = new dlBase(abusPermitApplicationStatusHistory.idoBase);
        }

        [DataMember]
        public busPermitApplicationStatusHistory ibusPermitApplicationStatusHistory { get; private set; }


        internal void SaveStatusHistory()
        {
            try
            {
                if (ibusPermitApplicationStatusHistory != null && ibusPermitApplicationStatusHistory.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
