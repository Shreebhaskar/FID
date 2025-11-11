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
    public class blPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit : blBase
    {
        public blPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit(busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit abusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit) : base(abusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit)
        {
            ibusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit = abusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit;
            iDLBase = new dlBase(abusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit ibusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SavePiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit()
        {
            try
            {
                if(ibusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit != null && ibusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit.idoBase != null)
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
