using ApplicationConstants;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;


namespace ApplicationObjects
{

    public partial class busPermit
    {
        public void GetBus(entPermit aentPermit)
        {
            Mapper.GetBus(aentPermit, this.idoBase);
            if (aentPermit.IlstentPermitChangeRequest != null && aentPermit.IlstentPermitChangeRequest.Count > 0)
            {
                foreach (var obj in aentPermit.IlstentPermitChangeRequest)
                {
                    busPermitChangeRequest lbusPermitChangeRequest = new busPermitChangeRequest();
                    lbusPermitChangeRequest.GetBus(obj);
                    this.ilstbusPermitChangeRequests.Add(lbusPermitChangeRequest);
                }
            }
        }

        public entPermit GetProto()
        {
            entPermit lentPermit = new entPermit();
            Mapper.GetProto(this.idoBase, lentPermit);
            if (this.ilstbusPermitChangeRequests != null && this.ilstbusPermitChangeRequests.Count > 0)
            {
                foreach (var obj in this.ilstbusPermitChangeRequests.OrderByDescending(x=>x.idoBase.permit_change_request_id).ToList())
                {
                    lentPermit.IlstentPermitChangeRequest.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentPermit);
            return lentPermit;
        }
    }
    public partial class busPermitSearch
    {
        public void GetBus(entPermitSearch aentPermitSearch)
        {
            Mapper.GetBus(aentPermitSearch, this);
            SetSortByColumn(aentPermitSearch);
            if (aentPermitSearch.Ascending) { this.Ascending = aentPermitSearch.Ascending; }
        }

        public entPermitSearch GetProto()
        {
            entPermitSearch lentPermitSearch = new entPermitSearch();
            Mapper.GetProto(this, lentPermitSearch);
            return lentPermitSearch;
        }

        private void SetSortByColumn(entPermitSearch aentPermitSearch)
        {
            try
            {
                if (aentPermitSearch != null)
                {
                    switch (aentPermitSearch.Isortcolumn)
                    {
                        case PermitApplicationConstants.Permit.PermitSearch.PERMIT_NO:
                            this.OrderByColumnName = "AP.IBMS_PERMIT_REF_NO";
                            break;
                        case PermitApplicationConstants.Permit.PermitSearch.PERMIT_APP_NO:
                            this.OrderByColumnName = "APA.PERMIT_APPLICATION_NO";
                            break;
                        case PermitApplicationConstants.Permit.PermitSearch.APPLICANT_NAME:
                            this.OrderByColumnName = "AP.FIRST_NAME";
                            break;
                        case PermitApplicationConstants.Permit.PermitSearch.PERMIT_TYPE:
                            this.OrderByColumnName = "AP.PERMIT_TYPE_VALUE";
                            break;
                        case PermitApplicationConstants.Permit.PermitSearch.START_DATE:
                            this.OrderByColumnName = "AP.VALID_FROM_DATE";
                            break;
                        case PermitApplicationConstants.Permit.PermitSearch.PAYMENT_DATE:
                            this.OrderByColumnName = "REC.RECEIPT_DATE";
                            break;
                        case PermitApplicationConstants.Permit.PermitSearch.PERMIT_STATUS:
                            this.OrderByColumnName = "AP.PERMIT_STATUS_VALUE";
                            break;

                        default:
                            this.OrderByColumnName = "AP.PERMIT_ID";
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
    public partial class busPermitSearchResultSet
    {
        public void GetBus(entPermitSearchResultSet aentPermitSearchResultSet)
        {
            Mapper.GetBus(aentPermitSearchResultSet, this);
        }

        public entPermitSearchResultSet GetProto()
        {
            entPermitSearchResultSet lentPermitSearchResultSet = new entPermitSearchResultSet();
            Mapper.GetProto(this, lentPermitSearchResultSet);
            return lentPermitSearchResultSet;
        }
    }

    public partial class busPermitSearchResult
    {
        public entPermitSearchResult GetProto(busSearchResultSet<busPermitSearchResultSet> SearchResult)
        {
            entPermitSearchResult lentPermitSearchResult = new entPermitSearchResult();
            Mapper.GetProto(SearchResult, lentPermitSearchResult);
            if (SearchResult != null)
            {
                foreach (var obj in SearchResult.SearchResult)
                {
                    lentPermitSearchResult.SearchResult.Add(obj.GetProto());
                }
            }
            return lentPermitSearchResult;
        }
    }
    public partial class busPermitChangeRequest
    {
        public void GetBus(entPermitChangeRequest aentPermitChangeRequest)
        {
            Mapper.GetBus(aentPermitChangeRequest, this.idoBase);
            if (aentPermitChangeRequest.PlstentPermitApplicationRecommendationRemark != null && aentPermitChangeRequest.PlstentPermitApplicationRecommendationRemark.Count > 0)
            {
                foreach (var obj in aentPermitChangeRequest.PlstentPermitApplicationRecommendationRemark)
                {
                    busPermitApplicationRecommendationRemark lbusPermitApplicationRecommendationRemark = new busPermitApplicationRecommendationRemark();
                    lbusPermitApplicationRecommendationRemark.GetBus(obj);
                    this.ilstbusPermitApplicationRecommendationRemark.Add(lbusPermitApplicationRecommendationRemark);
                }
            }
        }

        public entPermitChangeRequest GetProto()
        {
            entPermitChangeRequest lentPermitChangeRequest = new entPermitChangeRequest();
            Mapper.GetProto(this.idoBase, lentPermitChangeRequest);

            if (this.ilstbusPermitApplicationRecommendationRemark != null && this.ilstbusPermitApplicationRecommendationRemark.Count > 0)
            {
                foreach (var obj in this.ilstbusPermitApplicationRecommendationRemark)
                {
                    lentPermitChangeRequest.PlstentPermitApplicationRecommendationRemark.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentPermitChangeRequest);
            return lentPermitChangeRequest;
        }
    }
}
