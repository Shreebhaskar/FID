using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busEmployerAgentLink
    {
        public void GetBus(entEmployerAgentLink aentEmployerAgentLink)
        {
            Mapper.GetBus(aentEmployerAgentLink, this.idoBase);

            this.ibusAgent = new busAgent();
            if (aentEmployerAgentLink.PentAgent != null)
            {
                this.ibusAgent.GetBus(aentEmployerAgentLink.PentAgent);
            }

            if (aentEmployerAgentLink.PlstentEmployerAgentLinkPermitType != null && aentEmployerAgentLink.PlstentEmployerAgentLinkPermitType.Count > 0)
            {
                foreach (var lentEmployerAgentLinkPermitType in aentEmployerAgentLink.PlstentEmployerAgentLinkPermitType)
                {
                    busEmployerAgentLinkPermitType lbusEmployerAgentLinkPermitType = new busEmployerAgentLinkPermitType();
                    lbusEmployerAgentLinkPermitType.GetBus(lentEmployerAgentLinkPermitType);
                    this.ilstbusEmployerAgentLinkPermitType.Add(lbusEmployerAgentLinkPermitType);
                }
            }
        }

        public entEmployerAgentLink GetProto()
        {
            entEmployerAgentLink lentEmployerAgentLink = new entEmployerAgentLink();
            Mapper.GetProto(this.idoBase, lentEmployerAgentLink);


            lentEmployerAgentLink.PentAgent = new entAgent();
            lentEmployerAgentLink.PentAgent = this?.ibusAgent?.GetProto();

            if (this.ilstbusEmployerAgentLinkPermitType != null && this.ilstbusEmployerAgentLinkPermitType.Count > 0)
            {
                foreach (busEmployerAgentLinkPermitType obj in this.ilstbusEmployerAgentLinkPermitType)
                {
                    lentEmployerAgentLink.PlstentEmployerAgentLinkPermitType.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentEmployerAgentLink);
            return lentEmployerAgentLink;
        }
    }

    public partial class busEmployerAgentLinkSearch
    {
        public void GetBus(entEmployerAgentLinkSearch aentEmployerAgentLinkSearch)
        {
            Mapper.GetBus(aentEmployerAgentLinkSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentEmployerAgentLinkSearch.Isortorder;
            this.Ascending = aentEmployerAgentLinkSearch.Isortorder;
            this.isortcolumn = aentEmployerAgentLinkSearch.Isortcolumn;
        }

        private void SetSortByColumn(busEmployerAgentLinkSearch abusEmployerAgentLinkSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusEmployerAgentLinkSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusEmployerAgentLinkSearch.isortcolumn))
                {
                    switch (abusEmployerAgentLinkSearch.isortcolumn)
                    {
                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_CODE:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_CODE";
                        //    abusPlanDraftSearch.Ascending = abusEmployerAgentLinkSearch.isortorder;
                        //    break;

                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_NAME:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_NAME";
                        //    abusPlanDraftSearch.Ascending = abusEmployerAgentLinkSearch.isortorder;
                        //    break;

                        //default:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_DRAFT_ID";
                        //    abusPlanDraftSearch.Ascending = false;
                        //    break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entEmployerAgentLinkSearch GetProto()
        {
            entEmployerAgentLinkSearch lentEmployerAgentLinkSearch = new entEmployerAgentLinkSearch();
            Mapper.GetProto(this, lentEmployerAgentLinkSearch);
            return lentEmployerAgentLinkSearch;
        }
    }

    public partial class busEmployerAgentLinkSearchSet
    {
        public entEmployerAgentLinkSearchResultset GetProto()
        {
            entEmployerAgentLinkSearchResultset lentEmployerAgentLinkSearchResultset = new entEmployerAgentLinkSearchResultset();
            Mapper.GetProto(this, lentEmployerAgentLinkSearchResultset);
            return lentEmployerAgentLinkSearchResultset;
        }
    }

    public partial class busEmployerAgentSearch
    {
        public void getbus(entEmployerAgentSearch aentEmployerAgentSearch)
        {
            Mapper.GetBus(aentEmployerAgentSearch, this);
        }

        public entEmployerAgentSearch GetProto()
        {
            entEmployerAgentSearch aentEmployerAgentSearch = new entEmployerAgentSearch();
            Mapper.GetProto(this, aentEmployerAgentSearch);
            return aentEmployerAgentSearch;
        }

    }
    public partial class busEmployerAgentSearchResultSet
    {
        public void getbus(entEmployerAgentSearchResultset aentEmployerAgentSearchResultset)
        {
            Mapper.GetBus(aentEmployerAgentSearchResultset, this);
        }

        public entEmployerAgentSearchResultset GetProto()
        {
            entEmployerAgentSearchResultset aentEmployerAgentSearchResultset = new entEmployerAgentSearchResultset();
            Mapper.GetProto(this, aentEmployerAgentSearchResultset);
            return aentEmployerAgentSearchResultset;
        }
    }
    public partial class busEmployerAgentSearchResult
    {
        public entEmployerAgentSearchResult GetProto(busSearchResultSet<busEmployerAgentSearchResultSet> result)
        {
            entEmployerAgentSearchResult lentEmployerAgentSearchResult = new entEmployerAgentSearchResult();
            Mapper.GetProto(result, lentEmployerAgentSearchResult);

            if (result != null && result.SearchResult.Count > 0)
            {
                foreach (var obj in result.SearchResult)
                {
                    lentEmployerAgentSearchResult.Result.Add(obj.GetProto());
                }

            }
            return lentEmployerAgentSearchResult;
        }
    }
}
