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
    public class blInstitutionDocumentsHistory : blBase
    {
        public blInstitutionDocumentsHistory(busInstitutionDocumentsHistory abusInstitutionDocumentsHistory) : base(abusInstitutionDocumentsHistory)
        {
            ibusInstitutionDocumentsHistory = abusInstitutionDocumentsHistory;
            iDLBase = new dlBase(abusInstitutionDocumentsHistory.idoBase);
        }

        [DataMember]
        public busInstitutionDocumentsHistory ibusInstitutionDocumentsHistory { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveInstitutionDocumentHistory()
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
