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


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SavePermitApplicationEmailHistory()
        {
            try
            {
                Save();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
