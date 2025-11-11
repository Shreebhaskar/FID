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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationPrimaryApplicantRenunciationDetails : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantRenunciationDetails(busCitizenshipApplicationPrimaryApplicantRenunciationDetails abusCitizenshipApplicationPrimaryApplicantRenunciationDetails) : base(abusCitizenshipApplicationPrimaryApplicantRenunciationDetails)
        {
            ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails = abusCitizenshipApplicationPrimaryApplicantRenunciationDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantRenunciationDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantRenunciationDetails ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenApplicantRenunciationDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails != null && ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails.idoBase != null)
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
