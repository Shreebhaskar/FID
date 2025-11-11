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
    public class blImmigrationSearchApplicantPermitDetails : blBase
    {
        public blImmigrationSearchApplicantPermitDetails(busImmigrationSearchApplicantPermitDetails abusImmigrationSearchApplicantPermitDetails) : base(abusImmigrationSearchApplicantPermitDetails)
        {
            ibusImmigrationSearchApplicantPermitDetails = abusImmigrationSearchApplicantPermitDetails;
            iDLBase = new dlBase(abusImmigrationSearchApplicantPermitDetails.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicantPermitDetails ibusImmigrationSearchApplicantPermitDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveImmigrationSearchApplicantPermitDetails()
        {
            try
            {
                if (ibusImmigrationSearchApplicantPermitDetails != null && ibusImmigrationSearchApplicantPermitDetails.idoBase != null)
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
