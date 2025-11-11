using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busOfficerTaskReportDocumentSearch
    {
        public void GetBus(entOfficerTaskReportDocumentSearch aentOfficerTaskReportDocumentSearch)
        {
            Mapper.GetBus(aentOfficerTaskReportDocumentSearch, this);
        }
        public entOfficerTaskReportDocumentSearch GetProto()
        {
            entOfficerTaskReportDocumentSearch lentOfficerTaskReportDocumentSearch = new entOfficerTaskReportDocumentSearch();
            Mapper.GetProto(this, lentOfficerTaskReportDocumentSearch);
            return lentOfficerTaskReportDocumentSearch;
        }
    }
    public partial class busOfficerTaskReportDocumentSearchResultSet
    {
        public void GetBus(entOfficerTaskReportDocumentSearchResultSet alentOfficerTaskReportDocumentSearchResultSet)
        {
            Mapper.GetBus(alentOfficerTaskReportDocumentSearchResultSet, this);
        }
        public entOfficerTaskReportDocumentSearchResultSet GetProto()
        {
            entOfficerTaskReportDocumentSearchResultSet lentOfficerTaskReportDocumentSearchResultSet = new entOfficerTaskReportDocumentSearchResultSet();
            Mapper.GetProto(this, lentOfficerTaskReportDocumentSearchResultSet);
            return lentOfficerTaskReportDocumentSearchResultSet;
        }
    }
    public partial class busOfficerTaskReportDocumentSearchResult
    {
        public entOfficerTaskReportDocumentSearchResult GetProto(busSearchResultSet<busOfficerTaskReportDocumentSearchResultSet> searchResult)
        {
            entOfficerTaskReportDocumentSearchResult lentOfficerTaskReportDocumentSearchResult = new entOfficerTaskReportDocumentSearchResult();
            Mapper.GetProto(searchResult, lentOfficerTaskReportDocumentSearchResult);
            if (searchResult != null && searchResult.TotalCount > 0)
            {
                foreach (var obj in searchResult.SearchResult)
                {
                    lentOfficerTaskReportDocumentSearchResult.SearchResult.Add(obj.GetProto());
                }
            }
            return lentOfficerTaskReportDocumentSearchResult;
        }
    }
}