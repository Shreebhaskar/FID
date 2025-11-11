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
    public class blResidentPermitApplicationPrimaryApplicantDetailsStayInFiji : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantDetailsStayInFiji(busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji abusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji) : base(abusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji)
        {
            ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = abusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveResidentPermitApplicationPrimaryApplicantDetailsStayInFiji()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji != null && ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji.idoBase != null)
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
