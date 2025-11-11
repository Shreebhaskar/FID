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
    public class blEmployerRegistrationEmailHistory : blBase
    {
        public blEmployerRegistrationEmailHistory(busEmployerRegistrationEmailHistory abusEmployerRegistrationEmailHistory) : base(abusEmployerRegistrationEmailHistory)
        {
            ibusEmployerRegistrationEmailHistory = abusEmployerRegistrationEmailHistory;
            iDLBase = new dlBase(abusEmployerRegistrationEmailHistory.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationEmailHistory ibusEmployerRegistrationEmailHistory { get; private set; }

        public void OpenEmployerRegistrationEmailHistory()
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
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveEmployerRegistrationEmailHistory()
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
