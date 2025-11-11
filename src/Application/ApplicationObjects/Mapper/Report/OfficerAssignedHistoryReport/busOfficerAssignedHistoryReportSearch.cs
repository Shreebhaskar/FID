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
    public partial class busOfficerAssignedHistoryReportSearch : busBase
    {
        public void GetBus(entOfficerAssignedHistoryReportSearch aentOfficerAssignedHistoryReportSearch)
        {
            Mapper.GetBus(aentOfficerAssignedHistoryReportSearch, this);
        }
        public entOfficerAssignedHistoryReportSearch GetProto()
        {
            entOfficerAssignedHistoryReportSearch lentOfficerAssignedHistoryReportSearch = new entOfficerAssignedHistoryReportSearch();
            Mapper.GetProto(this, lentOfficerAssignedHistoryReportSearch);

            return lentOfficerAssignedHistoryReportSearch;
        }
    }
}
