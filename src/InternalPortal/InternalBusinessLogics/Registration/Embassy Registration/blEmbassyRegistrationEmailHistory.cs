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
    public class blEmbassyRegistrationEmailHistory : blBase
    {
        public blEmbassyRegistrationEmailHistory(busEmbassyRegistrationEmailHistory abusEmbassyRegistrationEmailHistory) : base(abusEmbassyRegistrationEmailHistory)
        {
            ibusEmbassyRegistrationEmailHistory = abusEmbassyRegistrationEmailHistory;

        }

        [DataMember]
        public busEmbassyRegistrationEmailHistory ibusEmbassyRegistrationEmailHistory { get; private set; }

        public void OpenEmbassyRegistrationEmailHistory()
        {
            try
            {
                Open();
                if (ibusEmbassyRegistrationEmailHistory.idoBase.email_tracking_id>0)
                {
                    ibusEmbassyRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(ibusEmbassyRegistrationEmailHistory.idoBase.email_tracking_id);
                }  
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveEmbassyRegistrationEmailHistory()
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
