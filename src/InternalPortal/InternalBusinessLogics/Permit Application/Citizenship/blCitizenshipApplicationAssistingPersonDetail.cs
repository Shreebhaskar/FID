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
    public class blCitizenshipApplicationAssistingPersonDetail : blBase
    {
        public blCitizenshipApplicationAssistingPersonDetail(busCitizenshipApplicationAssistingPersonDetail abusCitizenshipApplicationAssistingPersonDetail) : base(abusCitizenshipApplicationAssistingPersonDetail)
        {
            ibusCitizenshipApplicationAssistingPersonDetail = abusCitizenshipApplicationAssistingPersonDetail;
            iDLBase = new dlBase(abusCitizenshipApplicationAssistingPersonDetail.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationAssistingPersonDetail ibusCitizenshipApplicationAssistingPersonDetail { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenshipApplicationAssistingPersonDetail()
        {
            try
            {
                if (ibusCitizenshipApplicationAssistingPersonDetail != null && ibusCitizenshipApplicationAssistingPersonDetail.idoBase != null)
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
