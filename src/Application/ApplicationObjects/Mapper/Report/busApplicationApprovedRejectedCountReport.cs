using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busApplicationApprovedRejectedCountReport
    {
        public void GetBus(entApplicationApprovedRejectedCountReport aentApplicationApprovedRejectedCountReport)
        {
            Mapper.GetBus(aentApplicationApprovedRejectedCountReport, this);

            if (aentApplicationApprovedRejectedCountReport.PlstentApplicationApprovedRejectedCountDetailReport != null && aentApplicationApprovedRejectedCountReport.PlstentApplicationApprovedRejectedCountDetailReport.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationEmployeeDeclaration in aentApplicationApprovedRejectedCountReport.PlstentApplicationApprovedRejectedCountDetailReport)
                {
                    busApplicationApprovedRejectedCountDetailReport lbusApplicationApprovedRejectedCountDetailReport = new busApplicationApprovedRejectedCountDetailReport();
                    lbusApplicationApprovedRejectedCountDetailReport.GetBus(lPentWorkPermitApplicationEmployeeDeclaration);
                    this.ilstbusApplicationApprovedRejectedCountDetailReport.Add(lbusApplicationApprovedRejectedCountDetailReport);
                }
            }
        }
        public entApplicationApprovedRejectedCountReport GetProto()
        {
            entApplicationApprovedRejectedCountReport lentApplicationApprovedRejectedCountReport = new entApplicationApprovedRejectedCountReport();
            Mapper.GetProto(this, lentApplicationApprovedRejectedCountReport);

            if (this.ilstbusApplicationApprovedRejectedCountDetailReport != null && this.ilstbusApplicationApprovedRejectedCountDetailReport.Count > 0)
            {
                foreach (busApplicationApprovedRejectedCountDetailReport obj in this.ilstbusApplicationApprovedRejectedCountDetailReport)
                {
                    lentApplicationApprovedRejectedCountReport.PlstentApplicationApprovedRejectedCountDetailReport.Add(obj.GetProto());
                }
            }

            return lentApplicationApprovedRejectedCountReport;
        }
    }   
}