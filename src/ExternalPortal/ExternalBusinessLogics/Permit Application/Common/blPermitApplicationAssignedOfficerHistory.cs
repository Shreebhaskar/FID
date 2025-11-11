using AdminUtility;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using ITGAdminServiceContract;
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
    public class blPermitApplicationAssignedOfficerHistory : blBase
    {
        public blPermitApplicationAssignedOfficerHistory(busPermitApplicationAssignedOfficerHistory abusPermitApplicationAssignedOfficerHistory) : base(abusPermitApplicationAssignedOfficerHistory)
        {
            ibusPermitApplicationAssignedOfficerHistory = abusPermitApplicationAssignedOfficerHistory;
            iDLBase = new dlBase(abusPermitApplicationAssignedOfficerHistory.idoBase);
        }

        [DataMember]
        public busPermitApplicationAssignedOfficerHistory ibusPermitApplicationAssignedOfficerHistory { get; private set; }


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
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
