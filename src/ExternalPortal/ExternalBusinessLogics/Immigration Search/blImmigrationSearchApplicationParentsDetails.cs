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
    public class blImmigrationSearchApplicationParentsDetails : blBase
    {
        public blImmigrationSearchApplicationParentsDetails(busImmigrationSearchApplicationParentsDetails abusImmigrationSearchApplicationParentsDetails) : base(abusImmigrationSearchApplicationParentsDetails)
        {
            ibusImmigrationSearchApplicationParentsDetails = abusImmigrationSearchApplicationParentsDetails;
            iDLBase = new dlBase(abusImmigrationSearchApplicationParentsDetails.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationParentsDetails ibusImmigrationSearchApplicationParentsDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveParentsDetailsforLatebirthregistration()
        {
            try
            {
                if (ibusImmigrationSearchApplicationParentsDetails != null && ibusImmigrationSearchApplicationParentsDetails.idoBase != null)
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
