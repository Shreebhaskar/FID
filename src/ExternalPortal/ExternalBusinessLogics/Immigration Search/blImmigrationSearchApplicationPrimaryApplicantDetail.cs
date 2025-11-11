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
    public class blImmigrationSearchApplicationPrimaryApplicantDetail : blBase
    {
        public blImmigrationSearchApplicationPrimaryApplicantDetail(busImmigrationSearchApplicationPrimaryApplicantDetail abusImmigrationSearchApplicationPrimaryApplicantDetail) : base(abusImmigrationSearchApplicationPrimaryApplicantDetail)
        {
            ibusImmigrationSearchApplicationPrimaryApplicantDetail = abusImmigrationSearchApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationPrimaryApplicantDetail ibusImmigrationSearchApplicationPrimaryApplicantDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }

        internal void SaveImmigrationSearchApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationPrimaryApplicantDetail != null && ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase != null)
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
