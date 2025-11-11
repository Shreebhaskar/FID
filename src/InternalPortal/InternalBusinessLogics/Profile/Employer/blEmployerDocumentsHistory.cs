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

namespace InternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blEmployerDocumentsHistory : blBase
    {
        public blEmployerDocumentsHistory(busEmployerDocumentsHistory abusEmployerDocumentsHistory) : base(abusEmployerDocumentsHistory)
        {
            ibusEmployerDocumentsHistory = abusEmployerDocumentsHistory;
            iDLBase = new dlBase(abusEmployerDocumentsHistory.idoBase);
        }

        [DataMember]
        public busEmployerDocumentsHistory ibusEmployerDocumentsHistory { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveEmployerDocumentHistory()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
