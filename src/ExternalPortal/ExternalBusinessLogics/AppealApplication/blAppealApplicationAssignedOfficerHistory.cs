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
    public class blAppealApplicationAssignedOfficerHistory : blBase
    {
        public blAppealApplicationAssignedOfficerHistory(busAppealApplicationAssignedOfficerHistory abusAppealApplicationAssignedOfficerHistory) : base(abusAppealApplicationAssignedOfficerHistory)
        {
            ibusAppealApplicationAssignedOfficerHistory = abusAppealApplicationAssignedOfficerHistory;
            iDLBase = new dlBase(abusAppealApplicationAssignedOfficerHistory.idoBase);
        }

        [DataMember]
        public busAppealApplicationAssignedOfficerHistory ibusAppealApplicationAssignedOfficerHistory { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveAssignedOfficerHistory()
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
