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
    public class blCitizenshipApplicationPrimaryApplicantOtherCurrentPassport : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantOtherCurrentPassport(busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport abusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport) : base(abusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport)
        {
            ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport = abusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveCitizenshipApplicationPrimaryApplicantOtherCurrentPassport()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport != null && ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport.idoBase != null)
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
