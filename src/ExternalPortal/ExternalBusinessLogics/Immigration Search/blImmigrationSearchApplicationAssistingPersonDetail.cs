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
    public class blImmigrationSearchApplicationAssistingPersonDetailAssistingPersonDetail : blBase
    {
        public blImmigrationSearchApplicationAssistingPersonDetailAssistingPersonDetail(busImmigrationSearchApplicationAssistingPersonDetail abusImmigrationSearchApplicationAssistingPersonDetail) : base(abusImmigrationSearchApplicationAssistingPersonDetail)
        {
            ibusImmigrationSearchApplicationAssistingPersonDetail = abusImmigrationSearchApplicationAssistingPersonDetail;
            iDLBase = new dlBase(abusImmigrationSearchApplicationAssistingPersonDetail.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationAssistingPersonDetail ibusImmigrationSearchApplicationAssistingPersonDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveImmigrationSearchApplicationAssistingPersonDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationAssistingPersonDetail != null && ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase != null)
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
