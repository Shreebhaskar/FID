using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busAdminMessages
    {
        public void GetBus(entAdminMessage aentAdminMessage)
        {
            Mapper.GetBus(aentAdminMessage, this.idoBase);

        }

        public entAdminMessage GetProto()
        {
            entAdminMessage lentAdminMessage = new entAdminMessage();
            Mapper.GetProto(this.idoBase, lentAdminMessage);

            CommonMapper.SetMessages(this, lentAdminMessage);
            return lentAdminMessage;
        }

    }


    public partial class busAdminMessageSearch
    {
        public void GetBus(entAdminMessageSearch abusAdminMessageSearch)
        {
            Mapper.GetBus(abusAdminMessageSearch, this);
        }

        public entAdminMessageSearch GetProto()
        {
            entAdminMessageSearch lentAdminMessageSearch = new entAdminMessageSearch();
            Mapper.GetProto(this, lentAdminMessageSearch);
            return lentAdminMessageSearch;
        }
    }

    public partial class busAdminMessageResult
    {
        public void GetBus(entAdminMessageResult aentAdminMessageResult)
        {
            Mapper.GetBus(aentAdminMessageResult, this);
        }
        public entAdminMessageResult GetProto(busSearchResultSet<busAdminMessageSearchSet> SearchResult)
        {
            entAdminMessageResult lentAdminMessageResult = new entAdminMessageResult();
            entAdminMessageResultset lentAdminMessageResultset = new entAdminMessageResultset();    

            Mapper.GetProto(SearchResult, lentAdminMessageResult);
            if (SearchResult.SearchResult != null && SearchResult.SearchResult.Count > 0)
            {
                foreach (var obj in SearchResult.SearchResult)
                {
                    lentAdminMessageResult.IlstentAdminMessageResultset.Add(new busAdminMessageSearchResultSet().GetProto(obj)); 
                }
            }
            return lentAdminMessageResult;
        }
    }

    public partial class busAdminMessageSearchResultSet
    {
        public void GetBus(entAdminMessageResultset abusAdminMessageSearchSet)
        {
            Mapper.GetBus(this, abusAdminMessageSearchSet);

        }
        public entAdminMessageResultset GetProto(busAdminMessageSearchSet abusAdminMessageSearchSet)
        {
            entAdminMessageResultset lentAdminMessageResultset = new entAdminMessageResultset();
            Mapper.GetProto(lentAdminMessageResultset, this);
            return lentAdminMessageResultset;
        }
    }
}
