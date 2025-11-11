using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
 
    public class blAgentDocumentsHistory : blBase
    {
        public blAgentDocumentsHistory(busAgentDocumentsHistory abusAgentDocumentsHistory) : base(abusAgentDocumentsHistory)
        {
            ibusAgentDocumentsHistory = abusAgentDocumentsHistory;
            iDLBase = new dlBase(abusAgentDocumentsHistory.idoBase);
        }

        [DataMember]
        public busAgentDocumentsHistory ibusAgentDocumentsHistory { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveAgentDocumentsHistory()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
