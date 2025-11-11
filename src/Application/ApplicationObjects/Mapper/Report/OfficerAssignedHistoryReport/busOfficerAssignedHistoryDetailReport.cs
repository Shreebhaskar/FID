using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busOfficerAssignedHistoryDetailReport : busBase
    {
        public void GetBus(entOfficerAssignedHistoryDetailReport aentOfficerAssignedHistoryDetailReport)
        {
            Mapper.GetBus(aentOfficerAssignedHistoryDetailReport, this);
        }
        public entOfficerAssignedHistoryDetailReport GetProto()
        {
            entOfficerAssignedHistoryDetailReport lentOfficerAssignedHistoryDetailReport = new entOfficerAssignedHistoryDetailReport();
            Mapper.GetProto(this, lentOfficerAssignedHistoryDetailReport);

            return lentOfficerAssignedHistoryDetailReport;
        }
    }
}
