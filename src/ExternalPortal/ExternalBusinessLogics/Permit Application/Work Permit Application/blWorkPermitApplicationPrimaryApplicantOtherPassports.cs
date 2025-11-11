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
    public class blWorkPermitApplicationPrimaryApplicantOtherPassports : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantOtherPassports(busWorkPermitApplicationPrimaryApplicantOtherPassports abusWorkPermitApplicationPrimaryApplicantOtherPassports) : base(abusWorkPermitApplicationPrimaryApplicantOtherPassports)
        {
            ibusWorkPermitApplicationPrimaryApplicantOtherPassports = abusWorkPermitApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantOtherPassports.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantOtherPassports ibusWorkPermitApplicationPrimaryApplicantOtherPassports { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveWorkPermitApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantOtherPassports != null && ibusWorkPermitApplicationPrimaryApplicantOtherPassports.idoBase != null)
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
