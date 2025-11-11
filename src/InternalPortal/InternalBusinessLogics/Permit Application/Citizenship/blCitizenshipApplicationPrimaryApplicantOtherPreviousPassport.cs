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

namespace InternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationPrimaryApplicantOtherPreviousPassport : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantOtherPreviousPassport(busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport abusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport) : base(abusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport)
        {
            ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport = abusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveCitizenshipApplicationPrimaryApplicantOtherPreviousPassport()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport != null && ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport.idoBase != null)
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
