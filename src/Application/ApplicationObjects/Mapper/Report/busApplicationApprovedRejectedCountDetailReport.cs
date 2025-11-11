using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busApplicationApprovedRejectedCountDetailReport
    {
        public void GetBus(entApplicationApprovedRejectedCountDetailReport aentApplicationApprovedRejectedCountDetailReport)
        {
            Mapper.GetBus(aentApplicationApprovedRejectedCountDetailReport, this);            
        }
        public entApplicationApprovedRejectedCountDetailReport GetProto()
        {
            entApplicationApprovedRejectedCountDetailReport lentApplicationApprovedRejectedCountDetailReport = new entApplicationApprovedRejectedCountDetailReport();
            Mapper.GetProto(this, lentApplicationApprovedRejectedCountDetailReport);           

            return lentApplicationApprovedRejectedCountDetailReport;
        }
    }   
}