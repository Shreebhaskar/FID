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
    public class blCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails(busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails abusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails) : base(abusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails)
        {
            ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails = abusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenApplicationspreviousFijiCitizenship()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails != null && ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails.idoBase != null)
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
