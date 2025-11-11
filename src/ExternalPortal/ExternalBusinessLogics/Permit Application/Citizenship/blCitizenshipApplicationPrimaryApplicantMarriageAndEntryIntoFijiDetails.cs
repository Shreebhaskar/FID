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
    public class blCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails(busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails abusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails) : base(abusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails)
        {
            ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails = abusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenApplicationsMarriageAndEntryIntoFijiDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails != null && ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails.idoBase != null)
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
