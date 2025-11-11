using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchFees : blBase
    {
        public blImmigrationSearchFees(busImmigrationSearchFees abusImmigrationSearchFees) : base(abusImmigrationSearchFees)
        {
            ibusImmigrationSearchFees = abusImmigrationSearchFees;
            iDLBase = new dlBase(abusImmigrationSearchFees.idoBase);
        }
        [DataMember]
        public busImmigrationSearchFees ibusImmigrationSearchFees { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveImmigrationSearchFees()
        {
            try
            {
                if (ibusImmigrationSearchFees != null && ibusImmigrationSearchFees.idoBase != null)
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
