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
    public class blInstitutionRegistrationEmailHistory : blBase
    {
        public blInstitutionRegistrationEmailHistory(busInstitutionRegistrationEmailHistory abusInstitutionRegistrationEmailHistory) : base(abusInstitutionRegistrationEmailHistory)
        {
            ibusInstitutionRegistrationEmailHistory = abusInstitutionRegistrationEmailHistory;
            iDLBase = new dlBase(abusInstitutionRegistrationEmailHistory.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        [DataMember]
        public busInstitutionRegistrationEmailHistory ibusInstitutionRegistrationEmailHistory { get; private set; }

        public void OpenInstitutionRegistrationEmailHistory()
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

        internal void SaveInstitutionRegistrationEmailHistory()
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
