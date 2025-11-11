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

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationApplicantOtherPreviousPassport : blBase
    {
        public blImmigrationSearchApplicationApplicantOtherPreviousPassport(busImmigrationSearchApplicationApplicantOtherPreviousPassport abusImmigrationSearchApplicationApplicantOtherPreviousPassport) : base(abusImmigrationSearchApplicationApplicantOtherPreviousPassport)
        {
            ibusImmigrationSearchApplicationApplicantOtherPreviousPassport = abusImmigrationSearchApplicationApplicantOtherPreviousPassport;
            iDLBase = new dlBase(abusImmigrationSearchApplicationApplicantOtherPreviousPassport.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationApplicantOtherPreviousPassport ibusImmigrationSearchApplicationApplicantOtherPreviousPassport { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveImmigrationSearchPrimaryApplicantOtherPreviousPassport()
        {
            try
            {
                if (ibusImmigrationSearchApplicationApplicantOtherPreviousPassport != null && ibusImmigrationSearchApplicationApplicantOtherPreviousPassport.idoBase != null)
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
