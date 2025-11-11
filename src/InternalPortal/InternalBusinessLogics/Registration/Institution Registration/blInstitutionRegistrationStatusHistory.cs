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
    public class blInstitutionRegistrationStatusHistory : blBase
    {
        public blInstitutionRegistrationStatusHistory(busInstitutionRegistrationStatusHistory abusInstitutionRegistrationStatusHistory) : base(abusInstitutionRegistrationStatusHistory)
        {
            ibusInstitutionRegistrationStatusHistory = abusInstitutionRegistrationStatusHistory;
            iDLBase = new dlBase(abusInstitutionRegistrationStatusHistory.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationStatusHistory ibusInstitutionRegistrationStatusHistory { get; private set; }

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
