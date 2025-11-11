using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busApplicationApprovedRejectedCountReportSearch
    {
        public void GetBus(entApplicationApprovedRejectedCountReportSearch aentApplicationApprovedRejectedCountReportSearch)
        {
            Mapper.GetBus(aentApplicationApprovedRejectedCountReportSearch, this);
        }
        public entApplicationApprovedRejectedCountReportSearch GetProto()
        {
            entApplicationApprovedRejectedCountReportSearch lentApplicationApprovedRejectedCountReportSearch = new entApplicationApprovedRejectedCountReportSearch();
            Mapper.GetProto(this, lentApplicationApprovedRejectedCountReportSearch);
            return lentApplicationApprovedRejectedCountReportSearch;
        }
    }   
}