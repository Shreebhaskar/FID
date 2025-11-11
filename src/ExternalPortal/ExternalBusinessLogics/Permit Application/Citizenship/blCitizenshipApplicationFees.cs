using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Drawing.Charts;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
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
    public class blCitizenshipApplicationFees : blBase
    {
        public blCitizenshipApplicationFees(busCitizenshipApplicationFees abusCitizenshipApplicationFees) : base(abusCitizenshipApplicationFees)
        {
            ibusCitizenshipApplicationFees = abusCitizenshipApplicationFees;
            iDLBase = new dlBase(abusCitizenshipApplicationFees.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationFees ibusCitizenshipApplicationFees { get; private set; }


        public override busBase BeforeSave()
        {
            ibusCitizenshipApplicationFees.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveCitizenshipApplicationFees()
        {
            try
            {
                if (ibusCitizenshipApplicationFees != null && ibusCitizenshipApplicationFees.idoBase != null)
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

        internal void DeleteApplicationFees()
        {
            try
            {
                Open();
                HardDelete();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
