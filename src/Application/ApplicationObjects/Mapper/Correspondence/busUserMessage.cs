using ApplicationConstants;
using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class  busUserMessage
    {
        public void GetBus(entUserMessage aentUserMessage)
        {
            Mapper.GetBus(aentUserMessage, this.idoBase);

        }

        public entUserMessage GetProto()
        {
            entUserMessage lentUserMessage = new entUserMessage();
            Mapper.GetProto(this.idoBase, lentUserMessage);

            CommonMapper.SetMessages(this, lentUserMessage);
            return lentUserMessage;
        }
    }

    public partial class busUserMessageSearch
    {
        public void GetBus(entUserMessageSearch aentUserMessageSearch)
        {
            Mapper.GetBus(aentUserMessageSearch, this);

            this.iblSortOrder = aentUserMessageSearch.IblSortOrder;
            this.Ascending = aentUserMessageSearch.IblSortOrder;
            this.istrSortColumn = aentUserMessageSearch.IstrSortColumn;
        }       

        public entUserMessageSearch GetProto()
        {
            entUserMessageSearch lentUserMessageSearch = new entUserMessageSearch();
            Mapper.GetProto(this, lentUserMessageSearch);
            return lentUserMessageSearch;
        }
    }

    public partial class busUserMessageSearchSet
    {
        public entUserMessageResultset GetProto()
        {
            entUserMessageResultset lentUserMessageResultset = new entUserMessageResultset();
            Mapper.GetProto(this, lentUserMessageResultset);
            return lentUserMessageResultset;
        }
    }
}
