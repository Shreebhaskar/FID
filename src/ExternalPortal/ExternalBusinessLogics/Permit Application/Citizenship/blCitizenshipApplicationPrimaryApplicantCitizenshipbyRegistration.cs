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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration(busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration abusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration) : base(abusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration)
        {
            ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration = abusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenApplicantCitizenshipbyRegistrationDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration != null && ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
