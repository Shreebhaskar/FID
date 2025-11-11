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
    public class blEmployerRegistrationEmailHistory : blBase
    {
        public blEmployerRegistrationEmailHistory(busEmployerRegistrationEmailHistory abusEmployerRegistrationEmailHistory) : base(abusEmployerRegistrationEmailHistory)
        {
            ibusEmployerRegistrationEmailHistory = abusEmployerRegistrationEmailHistory;

        }

        [DataMember]
        public busEmployerRegistrationEmailHistory ibusEmployerRegistrationEmailHistory { get; private set; }

        public void OpenEmployerRegistrationEmailHistory()
        {
            try
            {
                Open();
                if (ibusEmployerRegistrationEmailHistory.idoBase.email_tracking_id>0)
                {
                    ibusEmployerRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(ibusEmployerRegistrationEmailHistory.idoBase.email_tracking_id);
                }  
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveEmployerRegistrationEmailHistory()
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
