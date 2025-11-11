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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenship : blBase
    {
        public blCitizenship(busCitizenship abusCitizenship) : base(abusCitizenship)
        {
            ibusCitizenship = abusCitizenship;
            iDLBase = new dlBase(abusCitizenship.idoBase);
        }
        [DataMember]
        public busCitizenship ibusCitizenship { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void SaveCitizenship()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void OpenCitizenship()
        {
            try
            {
                Open();
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
