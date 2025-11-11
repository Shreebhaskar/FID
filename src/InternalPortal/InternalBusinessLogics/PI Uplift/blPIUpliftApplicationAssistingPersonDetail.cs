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
    public class blPiUpliftApplicationAssistingPersonDetail : blBase
    {
        public blPiUpliftApplicationAssistingPersonDetail(busPiUpliftApplicationAssistingPersonDetail abusPiUpliftApplicationAssistingPersonDetail) : base(abusPiUpliftApplicationAssistingPersonDetail)
        {
            ibusPiUpliftApplicationAssistingPersonDetail = abusPiUpliftApplicationAssistingPersonDetail;
            iDLBase = new dlBase(abusPiUpliftApplicationAssistingPersonDetail.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationAssistingPersonDetail ibusPiUpliftApplicationAssistingPersonDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SavePIUpliftApplicationAssistingPersonDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationAssistingPersonDetail != null && ibusPiUpliftApplicationAssistingPersonDetail.idoBase != null)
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
