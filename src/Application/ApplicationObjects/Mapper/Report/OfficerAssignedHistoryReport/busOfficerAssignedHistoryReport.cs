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
    public partial class busOfficerAssignedHistoryReport : busBase
    {
        public void GetBus(entOfficerAssignedHistoryReport aentOfficerAssignedHistoryReport)
        {
            Mapper.GetBus(aentOfficerAssignedHistoryReport, this);

            if (aentOfficerAssignedHistoryReport.PlstentOfficerAssignedHistoryDetailReport != null && aentOfficerAssignedHistoryReport.PlstentOfficerAssignedHistoryDetailReport.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationEmployeeDeclaration in aentOfficerAssignedHistoryReport.PlstentOfficerAssignedHistoryDetailReport)
                {
                    busOfficerAssignedHistoryDetailReport lbusOfficerAssignedHistoryDetailReport = new busOfficerAssignedHistoryDetailReport();
                    lbusOfficerAssignedHistoryDetailReport.GetBus(lPentWorkPermitApplicationEmployeeDeclaration);
                    this.ilstbusOfficerAssignedHistoryDetailReport.Add(lbusOfficerAssignedHistoryDetailReport);
                }
            }
        }
        public entOfficerAssignedHistoryReport GetProto()
        {
            entOfficerAssignedHistoryReport lentOfficerAssignedHistoryReport = new entOfficerAssignedHistoryReport();
            Mapper.GetProto(this, lentOfficerAssignedHistoryReport);

            if (this.ilstbusOfficerAssignedHistoryDetailReport != null && this.ilstbusOfficerAssignedHistoryDetailReport.Count > 0)
            {
                foreach (busOfficerAssignedHistoryDetailReport obj in this.ilstbusOfficerAssignedHistoryDetailReport)
                {
                    lentOfficerAssignedHistoryReport.PlstentOfficerAssignedHistoryDetailReport.Add(obj.GetProto());
                }
            }

            return lentOfficerAssignedHistoryReport;
        }
    }
}
