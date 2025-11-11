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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPiUpliftApplicationAuthorizedRecipientsInformation : blBase
    {
        public blPiUpliftApplicationAuthorizedRecipientsInformation(busPiUpliftApplicationAuthorizedRecipientsInformation abusPiUpliftApplicationAuthorizedRecipientsInformation) : base(abusPiUpliftApplicationAuthorizedRecipientsInformation)
        {
            ibusPiUpliftApplicationAuthorizedRecipientsInformation = abusPiUpliftApplicationAuthorizedRecipientsInformation;
            iDLBase = new dlBase(abusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationAuthorizedRecipientsInformation ibusPiUpliftApplicationAuthorizedRecipientsInformation { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SavePIUpliftApplicationAuthorizedRecipientsInformation()
        {
            try
            {
                if (ibusPiUpliftApplicationAuthorizedRecipientsInformation != null && ibusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase != null)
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
