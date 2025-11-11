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

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization(busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization abusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization) : base(abusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization)
        {
            ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization = abusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenApplicationsCitizenshipByNaturalization()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization != null && ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization.idoBase != null)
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
