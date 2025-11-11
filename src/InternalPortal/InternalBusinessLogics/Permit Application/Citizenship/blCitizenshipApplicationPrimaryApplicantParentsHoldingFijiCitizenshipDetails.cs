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
    public class blCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails(busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails abusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails) : base(abusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails)
        {
            ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails = abusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        internal void SaveCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails != null && ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase != null)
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
