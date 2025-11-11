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
    public class blCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails(busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails abusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails) : base(abusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails)
        {
            ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails = abusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenApplicantParentsBecomingFijiCitizenDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails != null && ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails.idoBase != null)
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
