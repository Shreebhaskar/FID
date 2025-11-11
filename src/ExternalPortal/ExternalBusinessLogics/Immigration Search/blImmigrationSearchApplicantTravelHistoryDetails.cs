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
    public class blImmigrationSearchApplicantTravelHistoryDetails : blBase
    {
        public blImmigrationSearchApplicantTravelHistoryDetails(busImmigrationSearchApplicantTravelHistoryDetails abusImmigrationSearchApplicantTravelHistoryDetails) : base(abusImmigrationSearchApplicantTravelHistoryDetails)
        {
            ibusImmigrationSearchApplicantTravelHistoryDetails = abusImmigrationSearchApplicantTravelHistoryDetails;
            iDLBase = new dlBase(abusImmigrationSearchApplicantTravelHistoryDetails.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicantTravelHistoryDetails ibusImmigrationSearchApplicantTravelHistoryDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveImmigrationSearchApplicantTravelHistoryDetails()
        {
            try
            {
                if(ibusImmigrationSearchApplicantTravelHistoryDetails != null && ibusImmigrationSearchApplicantTravelHistoryDetails.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
