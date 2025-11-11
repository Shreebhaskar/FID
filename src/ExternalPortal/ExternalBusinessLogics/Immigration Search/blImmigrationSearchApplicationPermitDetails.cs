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
using Galaxy.Common;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationPermitDetails : blBase
    {
        public blImmigrationSearchApplicationPermitDetails(busImmigrationSearchApplicationPermitDetails abusImmigrationSearchApplicationPermitDetails) : base(abusImmigrationSearchApplicationPermitDetails)
        {
            ibusImmigrationSearchApplicationPermitDetails = abusImmigrationSearchApplicationPermitDetails;
            iDLBase = new dlBase(abusImmigrationSearchApplicationPermitDetails.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationPermitDetails ibusImmigrationSearchApplicationPermitDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveApplicationPrimaryApplicantDetailsOfPermit()
        {
            try
            {
                if (ibusImmigrationSearchApplicationPermitDetails != null && ibusImmigrationSearchApplicationPermitDetails.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
    }
}
