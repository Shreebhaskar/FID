using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busQualifiedEmployerSearch
    {
        public void GetBus(entQualifiedEmployerSearch lentQualifiedEmployerSearch)
        {
            Mapper.GetBus(lentQualifiedEmployerSearch, this);

        }
        public entQualifiedEmployerSearch GetProto()
        {
            entQualifiedEmployerSearch lentQualifiedEmployerSearch = new entQualifiedEmployerSearch();
            Mapper.GetProto(this, lentQualifiedEmployerSearch);
            return lentQualifiedEmployerSearch;
        }
    }

    public partial class busQualifiedEmployerSearchResultSet
    {

        public entQualifiedEmployerSearchResultSet GetProto()
        {
            entQualifiedEmployerSearchResultSet lentQualifiedEmployerSearchResultSet = new entQualifiedEmployerSearchResultSet();
            Mapper.GetProto(this, lentQualifiedEmployerSearchResultSet);
            return lentQualifiedEmployerSearchResultSet;
        }

    }

    public partial class busQualifiedEmployerSearchResult
    {
        public entQualifiedEmployerSearchResult GetProto(busSearchResultSet<busQualifiedEmployerSearchResultSet> result)

        {
            entQualifiedEmployerSearchResult lentQualifiedEmployerSearchResult = new entQualifiedEmployerSearchResult();
            Mapper.GetProto(result, lentQualifiedEmployerSearchResult);

            if (result != null && result.SearchResult.Count > 0)
            {
                foreach (var obj in result.SearchResult)
                {
                    lentQualifiedEmployerSearchResult.Result.Add(obj.GetProto());
                }

            }
            return lentQualifiedEmployerSearchResult;
        }
    }

}
