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

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPIUplift : blBase
    {
        public blPIUplift(busPiUplift abusPiUplift) : base(abusPiUplift)
        {
            ibusPiUplift = abusPiUplift;
            iDLBase = new dlBase(abusPiUplift.idoBase);
        }
        [DataMember]
        public busPiUplift ibusPiUplift { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SavePiUplift()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }


}
