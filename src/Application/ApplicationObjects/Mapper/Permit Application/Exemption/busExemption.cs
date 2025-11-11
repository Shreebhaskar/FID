using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busExemption
    {
        public void GetBus(entExemption aentExemption)
        {
            Mapper.GetBus(aentExemption, this.idoBase);
            if (aentExemption.PlstentExemptionChangeRequest != null && aentExemption.PlstentExemptionChangeRequest.Count > 0)
            {
                foreach (var obj in aentExemption.PlstentExemptionChangeRequest)
                {
                    busExemptionChangeRequest lbusExemptionChangeRequest = new busExemptionChangeRequest();
                    lbusExemptionChangeRequest.GetBus(obj);
                    this.ilstbusExemptionChangeRequests.Add(lbusExemptionChangeRequest);
                }
            }
        }

        public entExemption GetProto()
        {
            entExemption lentExemption = new entExemption();
            Mapper.GetProto(this.idoBase, lentExemption);

            if (this.ilstbusExemptionChangeRequests != null && this.ilstbusExemptionChangeRequests.Count > 0)
            {
                foreach (var obj in this.ilstbusExemptionChangeRequests.OrderByDescending(x => x.idoBase.exemption_change_request_id).ToList())
                {
                    lentExemption.PlstentExemptionChangeRequest.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentExemption);
            return lentExemption;
        }
    }

    public partial class busExemptionSearch
    {
        public void GetBus(entExemptionSearch aentExemptionSearch)
        {
            Mapper.GetBus(aentExemptionSearch, this);
            SetSortByColumn(aentExemptionSearch);
            if (aentExemptionSearch.Ascending) { this.Ascending = aentExemptionSearch.Ascending; }
        }

        public entExemptionSearch GetProto()
        {
            entExemptionSearch lentExemptionSearch = new entExemptionSearch();
            Mapper.GetProto(this, lentExemptionSearch);
            return lentExemptionSearch;
        }

        private void SetSortByColumn(entExemptionSearch aentExemptionSearch)
        {
            try
            {
                if (aentExemptionSearch != null)
                {
                    switch (aentExemptionSearch.Isortcolumn)
                    {
                        case PermitApplicationConstants.Exemption.ExemptionSearch.IBMS_EXEMPTION_NO:
                            this.OrderByColumnName = "AE.IBMS_EXEMPTION_REF_NO";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.PERMIT_APP_NO:
                            this.OrderByColumnName = "APA.PERMIT_APPLICATION_NO";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.APPLICANT_NAME:
                            this.OrderByColumnName = "AE.FIRST_NAME";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.EXEMPTION_TYPE:
                            this.OrderByColumnName = "AE.EXEMPTION_TYPE_VALUE";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.START_DATE:
                            this.OrderByColumnName = "AE.VALID_FROM_DATE";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.PAYMENT_DATE:
                            this.OrderByColumnName = "REC.RECEIPT_DATE";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.EXEMPTION_STATUS:
                            this.OrderByColumnName = "AE.EXEMPTION_STATUS_VALUE";
                            break;

                        default:
                            this.OrderByColumnName = "AE.EXEMPTION_ID";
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
    public partial class busExemptionSearchResultSet
    {
        public void GetBus(entExemptionSearchResultSet aentExemptionSearchResultSet)
        {
            Mapper.GetBus(aentExemptionSearchResultSet, this);
        }

        public entExemptionSearchResultSet GetProto()
        {
            entExemptionSearchResultSet lentExemptionSearchResultSet = new entExemptionSearchResultSet();
            Mapper.GetProto(this, lentExemptionSearchResultSet);
            return lentExemptionSearchResultSet;
        }
    }

    public partial class busExemptionSearchResult
    {
        public entExemptionSearchResult GetProto(busSearchResultSet<busExemptionSearchResultSet> SearchResult)
        {
            entExemptionSearchResult lentExemptionSearchResult = new entExemptionSearchResult();
            Mapper.GetProto(SearchResult, lentExemptionSearchResult);
            if (SearchResult != null)
            {
                foreach (var obj in SearchResult.SearchResult)
                {
                    lentExemptionSearchResult.SearchResult.Add(obj.GetProto());
                }
            }
            return lentExemptionSearchResult;
        }
    }

    public partial class busExemptionSearchInternal
    {
        public void GetBus(entExemptionSearch aentExemptionSearch)
        {
            Mapper.GetBus(aentExemptionSearch, this);
            SetSortByColumn(aentExemptionSearch);
            if (aentExemptionSearch.Ascending) { this.Ascending = aentExemptionSearch.Ascending; }
        }

        public entExemptionSearch GetProto()
        {
            entExemptionSearch lentExemptionSearch = new entExemptionSearch();
            Mapper.GetProto(this, lentExemptionSearch);
            return lentExemptionSearch;
        }

        private void SetSortByColumn(entExemptionSearch aentExemptionSearch)
        {
            try
            {
                if (aentExemptionSearch != null)
                {
                    switch (aentExemptionSearch.Isortcolumn)
                    {
                        case PermitApplicationConstants.Exemption.ExemptionSearch.IBMS_EXEMPTION_NO:
                            this.OrderByColumnName = "AE.IBMS_EXEMPTION_REF_NO";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.PERMIT_APP_NO:
                            this.OrderByColumnName = "APA.PERMIT_APPLICATION_NO";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.APPLICANT_NAME:
                            this.OrderByColumnName = "AE.FIRST_NAME";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.EXEMPTION_TYPE:
                            this.OrderByColumnName = "AE.EXEMPTION_TYPE_VALUE";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.START_DATE:
                            this.OrderByColumnName = "AE.VALID_FROM_DATE";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.PAYMENT_DATE:
                            this.OrderByColumnName = "REC.RECEIPT_DATE";
                            break;
                        case PermitApplicationConstants.Exemption.ExemptionSearch.EXEMPTION_STATUS:
                            this.OrderByColumnName = "AE.EXEMPTION_STATUS_VALUE";
                            break;

                        default:
                            this.OrderByColumnName = "AE.EXEMPTION_ID";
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
    public partial class busExemptionSearchInternalResultSet
    {
        public void GetBus(entExemptionSearchResultSet aentExemptionSearchResultSet)
        {
            Mapper.GetBus(aentExemptionSearchResultSet, this);
        }

        public entExemptionSearchResultSet GetProto()
        {
            entExemptionSearchResultSet lentExemptionSearchResultSet = new entExemptionSearchResultSet();
            Mapper.GetProto(this, lentExemptionSearchResultSet);
            return lentExemptionSearchResultSet;
        }
    }

    public partial class busExemptionSearchInternalResult
    {
        public entExemptionSearchResult GetProto(busSearchResultSet<busExemptionSearchInternalResultSet> SearchResult)
        {
            entExemptionSearchResult lentExemptionSearchResult = new entExemptionSearchResult();
            Mapper.GetProto(SearchResult, lentExemptionSearchResult);
            if (SearchResult != null)
            {
                foreach (var obj in SearchResult.SearchResult)
                {
                    lentExemptionSearchResult.SearchResult.Add(obj.GetProto());
                }
            }
            return lentExemptionSearchResult;
        }
    }

    public partial class busExemptionChangeRequest
    {
        public void GetBus(entExemptionChangeRequest aentExemptionChangeRequest)
        {
            Mapper.GetBus(aentExemptionChangeRequest, this.idoBase);
        }

        public entExemptionChangeRequest GetProto()
        {
            entExemptionChangeRequest lentExemptionChangeRequest = new entExemptionChangeRequest();
            Mapper.GetProto(this.idoBase, lentExemptionChangeRequest);
            CommonMapper.SetMessages(this, lentExemptionChangeRequest);
            return lentExemptionChangeRequest;
        }
    }

}
