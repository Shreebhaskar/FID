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
    public class blCitizenshipApplicationPrimaryApplicantReferenceDetails : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantReferenceDetails(busCitizenshipApplicationPrimaryApplicantReferenceDetails abusCitizenshipApplicationPrimaryApplicantReferenceDetails) : base(abusCitizenshipApplicationPrimaryApplicantReferenceDetails)
        {
            ibusCitizenshipApplicationPrimaryApplicantReferenceDetails = abusCitizenshipApplicationPrimaryApplicantReferenceDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantReferenceDetails ibusCitizenshipApplicationPrimaryApplicantReferenceDetails { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenApplicationsReferenceDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantReferenceDetails != null && ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase != null)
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
