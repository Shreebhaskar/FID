using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmbassyRegistrationEmailHistory : blBase
    {
        public blEmbassyRegistrationEmailHistory(busEmbassyRegistrationEmailHistory abusEmbassyRegistrationEmailHistory) : base(abusEmbassyRegistrationEmailHistory)
        {
            ibusEmbassyRegistrationEmailHistory = abusEmbassyRegistrationEmailHistory;
            iDLBase = new dlBase(abusEmbassyRegistrationEmailHistory.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        [DataMember]
        public busEmbassyRegistrationEmailHistory ibusEmbassyRegistrationEmailHistory { get; private set; }

        public void OpenEmbassyRegistrationEmailHistory()
        {
            try
            {
                Open();
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        internal void SaveEmbassyRegistrationEmailHistory()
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
