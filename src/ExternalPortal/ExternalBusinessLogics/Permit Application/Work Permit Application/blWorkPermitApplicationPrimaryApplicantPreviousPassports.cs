using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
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
    public class blWorkPermitApplicationPrimaryApplicantPreviousPassports : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantPreviousPassports(busWorkPermitApplicationPrimaryApplicantPreviousPassports abusWorkPermitApplicationPrimaryApplicantPreviousPassports) : base(abusWorkPermitApplicationPrimaryApplicantPreviousPassports)
        {
            ibusWorkPermitApplicationPrimaryApplicantPreviousPassports = abusWorkPermitApplicationPrimaryApplicantPreviousPassports;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantPreviousPassports.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantPreviousPassports ibusWorkPermitApplicationPrimaryApplicantPreviousPassports { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void SavePermitApplicationPreviouspassportdetail()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantPreviousPassports != null && ibusWorkPermitApplicationPrimaryApplicantPreviousPassports.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
