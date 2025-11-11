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
    public class blPiUpliftApplicationFees : blBase
    {
        public blPiUpliftApplicationFees(busPiUpliftApplicationFees abusPiUpliftApplicationFees) : base(abusPiUpliftApplicationFees)
        {
            ibusPiUpliftApplicationFees = abusPiUpliftApplicationFees;
            iDLBase = new dlBase(abusPiUpliftApplicationFees.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationFees ibusPiUpliftApplicationFees { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SavePIUpliftApplicationFees()
        {
            try
            {
                if (ibusPiUpliftApplicationFees != null && ibusPiUpliftApplicationFees.idoBase != null)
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
