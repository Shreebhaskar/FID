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
    public class blPiUpliftApplicationPrimaryApplicantOtherCurrentPassport : blBase
    {
        public blPiUpliftApplicationPrimaryApplicantOtherCurrentPassport(busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport abusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport) : base(abusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport)
        {
            ibusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport = abusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport;
            iDLBase = new dlBase(abusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport ibusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SavePIUpliftApplicationPrimaryApplicantOtherCurrentPassport()
        {
            try
            {
                if (ibusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport != null && ibusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport.idoBase != null)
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
