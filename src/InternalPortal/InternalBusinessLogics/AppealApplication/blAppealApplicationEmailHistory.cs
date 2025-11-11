using AdminUtility;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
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
    public class blAppealApplicationEmailHistory : blBase
    {
        public blAppealApplicationEmailHistory(busAppealApplicationEmailHistory abusAppealApplicationEmailHistory) : base(abusAppealApplicationEmailHistory)
        {
            ibusAppealApplicationEmailHistory = abusAppealApplicationEmailHistory;
            iDLBase = new dlBase(abusAppealApplicationEmailHistory.idoBase);
        }

        [DataMember]
        public busAppealApplicationEmailHistory ibusAppealApplicationEmailHistory { get; private set; }

        public void OpenAppealApplicationEmailHistory()
        {
            try
            {
                Open();

                if (ibusAppealApplicationEmailHistory.idoBase.email_tracking_id > 0)
                {
                    ibusAppealApplicationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(ibusAppealApplicationEmailHistory.idoBase.email_tracking_id);
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
    }
}
