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
    public class blEmbassyDocumentsHistory : blBase
    {
        public blEmbassyDocumentsHistory(busEmbassyDocumentsHistory abusEmbassyDocumentsHistory) : base(abusEmbassyDocumentsHistory)
        {
            ibusEmbassyDocumentsHistory = abusEmbassyDocumentsHistory;
            iDLBase = new dlBase(abusEmbassyDocumentsHistory.idoBase);
        }

        [DataMember]
        public busEmbassyDocumentsHistory ibusEmbassyDocumentsHistory { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveEmbassyDocumentHistory()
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
