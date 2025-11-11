using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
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
    public class blResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails(busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails abusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails) : base(abusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails)
        {
            ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = abusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void SavePrimaryApplicantSpecialPurposeDetails()
        {
            if(ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails != null)
            {
                Save();
            }
        }
    }
}
