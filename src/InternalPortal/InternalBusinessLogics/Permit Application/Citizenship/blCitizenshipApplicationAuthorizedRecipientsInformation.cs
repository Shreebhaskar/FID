using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationAuthorizedRecipientsInformation : blBase
    {
        public blCitizenshipApplicationAuthorizedRecipientsInformation(busCitizenshipApplicationAuthorizedRecipientsInformation abusCitizenshipApplicationAuthorizedRecipientsInformation) : base(abusCitizenshipApplicationAuthorizedRecipientsInformation)
        {
            ibusCitizenshipApplicationAuthorizedRecipientsInformation = abusCitizenshipApplicationAuthorizedRecipientsInformation;
            iDLBase = new dlBase(abusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationAuthorizedRecipientsInformation ibusCitizenshipApplicationAuthorizedRecipientsInformation { get;  set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenshipApplicationAuthorizedRecipientsInformation()
        {
            try
            {
                if (ibusCitizenshipApplicationAuthorizedRecipientsInformation != null && ibusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase != null)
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
