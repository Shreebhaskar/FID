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
    public class blImmigrationSearchApplicantPassportDetails : blBase
    {
        public blImmigrationSearchApplicantPassportDetails(busImmigrationSearchApplicantPassportDetails abusImmigrationSearchApplicantPassportDetails) : base(abusImmigrationSearchApplicantPassportDetails)
        {
            ibusImmigrationSearchApplicantPassportDetails = abusImmigrationSearchApplicantPassportDetails;
            iDLBase = new dlBase(abusImmigrationSearchApplicantPassportDetails.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicantPassportDetails ibusImmigrationSearchApplicantPassportDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveImmigrationSearchApplicantPassportDetails()
        {
            try
            {
                if (ibusImmigrationSearchApplicantPassportDetails != null && ibusImmigrationSearchApplicantPassportDetails.idoBase != null)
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
