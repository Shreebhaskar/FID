using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerRegistrationStatusHistory : blBase
    {
        public blEmployerRegistrationStatusHistory(busEmployerRegistrationStatusHistory abusEmployerRegistrationStatusHistory) : base(abusEmployerRegistrationStatusHistory)
        {
            ibusEmployerRegistrationStatusHistory = abusEmployerRegistrationStatusHistory;
            iDLBase = new dlBase(abusEmployerRegistrationStatusHistory.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationStatusHistory ibusEmployerRegistrationStatusHistory { get; private set; }

        internal void SaveStatusHistory()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
