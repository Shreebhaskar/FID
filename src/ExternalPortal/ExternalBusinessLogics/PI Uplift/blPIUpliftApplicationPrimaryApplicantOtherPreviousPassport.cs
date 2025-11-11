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
    public class blPiUpliftApplicationPrimaryApplicantOtherPreviousPassport : blBase
    {
        public blPiUpliftApplicationPrimaryApplicantOtherPreviousPassport(busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport abusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport) : base(abusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport)
        {
            ibusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport = abusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport;
            iDLBase = new dlBase(abusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport ibusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SavePIupliftApplicationPrimaryApplicantOtherPreviousPassport()
        {
            try
            {
                if (ibusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport != null && ibusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport.idoBase != null)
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
