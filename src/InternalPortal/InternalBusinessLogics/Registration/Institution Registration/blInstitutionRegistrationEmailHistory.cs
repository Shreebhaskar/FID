using AdminUtility;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitutionRegistrationEmailHistory : blBase
    {
        public blInstitutionRegistrationEmailHistory(busInstitutionRegistrationEmailHistory abusInstitutionRegistrationEmailHistory) : base(abusInstitutionRegistrationEmailHistory)
        {
            ibusInstitutionRegistrationEmailHistory = abusInstitutionRegistrationEmailHistory;

        }

        [DataMember]
        public busInstitutionRegistrationEmailHistory ibusInstitutionRegistrationEmailHistory { get; private set; }

        public void OpenInstitutionRegistrationEmailHistory()
        {
            try
            {
                Open();
                if (ibusInstitutionRegistrationEmailHistory.idoBase.email_tracking_id>0)
                {
                    ibusInstitutionRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(ibusInstitutionRegistrationEmailHistory.idoBase.email_tracking_id);
                }  
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveInstitutionRegistrationEmailHistory()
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
