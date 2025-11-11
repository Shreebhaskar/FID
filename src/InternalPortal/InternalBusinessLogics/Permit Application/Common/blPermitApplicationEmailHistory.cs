using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationEmailHistory : blBase
    {
        public blPermitApplicationEmailHistory(busPermitApplicationEmailHistory abusPermitApplicationEmailHistory) : base(abusPermitApplicationEmailHistory)
        {
            ibusPermitApplicationEmailHistory = abusPermitApplicationEmailHistory;
            iDLBase = new dlBase(abusPermitApplicationEmailHistory.idoBase);
        }

        [DataMember]
        public busPermitApplicationEmailHistory ibusPermitApplicationEmailHistory { get; private set; }

        public void SavePermitApplicationEmailHistory()
        {
            try
            {
                if (ibusPermitApplicationEmailHistory != null && ibusPermitApplicationEmailHistory.idoBase != null)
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
