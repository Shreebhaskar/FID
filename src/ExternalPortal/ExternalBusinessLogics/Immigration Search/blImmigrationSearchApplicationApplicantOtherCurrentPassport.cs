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
    public class blImmigrationSearchApplicationApplicantOtherCurrentPassport : blBase
    {
        public blImmigrationSearchApplicationApplicantOtherCurrentPassport(busImmigrationSearchApplicationApplicantOtherCurrentPassport abusImmigrationSearchApplicationApplicantOtherCurrentPassport) : base(abusImmigrationSearchApplicationApplicantOtherCurrentPassport)
        {
            ibusImmigrationSearchApplicationApplicantOtherCurrentPassport = abusImmigrationSearchApplicationApplicantOtherCurrentPassport;
            iDLBase = new dlBase(abusImmigrationSearchApplicationApplicantOtherCurrentPassport.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationApplicantOtherCurrentPassport ibusImmigrationSearchApplicationApplicantOtherCurrentPassport { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveImmigrationSearchPrimaryApplicantOtherCurrentPassport()
        {
            try
            {
                if (ibusImmigrationSearchApplicationApplicantOtherCurrentPassport != null && ibusImmigrationSearchApplicationApplicantOtherCurrentPassport.idoBase != null)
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
