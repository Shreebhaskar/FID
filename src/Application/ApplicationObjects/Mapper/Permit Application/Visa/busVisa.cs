using ApplicationConstants;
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

    public partial class busVisa
    {
        public void GetBus(entVisa aentVisa)
        {
            Mapper.GetBus(aentVisa, this.idoBase);
            if (aentVisa.IlstentVisaChangeRequest != null && aentVisa.IlstentVisaChangeRequest.Count > 0)
            {
                foreach (var obj in aentVisa.IlstentVisaChangeRequest)
                {
                    busVisaChangeRequest lbusVisaChangeRequest = new busVisaChangeRequest();
                    lbusVisaChangeRequest.GetBus(obj);

                    this.ilstbusVisaChangeRequest.Add(lbusVisaChangeRequest);
                }
            }
        }

        public entVisa GetProto()
        {
            entVisa lentVisa = new entVisa();
            Mapper.GetProto(this.idoBase, lentVisa);
            if (this.ilstbusVisaChangeRequest != null && this.ilstbusVisaChangeRequest.Count > 0)
            {
                foreach (var obj in this.ilstbusVisaChangeRequest.OrderByDescending(x => x.idoBase.visa_change_request_id).ToList())
                {
                    lentVisa.IlstentVisaChangeRequest.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentVisa);
            return lentVisa;
        }
    }
    public partial class busVisaSearch
    {
        public void GetBus(entVisaSearch aentVisaSearch)
        {
            Mapper.GetBus(aentVisaSearch, this);
            SetSortByColumn(aentVisaSearch);
            if (aentVisaSearch.Ascending) { this.Ascending = aentVisaSearch.Ascending; }
        }

        public entVisaSearch GetProto()
        {
            entVisaSearch lentVisaSearch = new entVisaSearch();
            Mapper.GetProto(this, lentVisaSearch);
            return lentVisaSearch;
        }

        private void SetSortByColumn(entVisaSearch aentVisaSearch)
        {
            try
            {
                if (aentVisaSearch != null)
                {
                    switch (aentVisaSearch.Isortcolumn)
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
                            this.OrderByColumnName = "AP.VISA_ID";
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
    public partial class busVisaSearchResultSet
    {
        public void GetBus(entVisaSearchResultSet aentVisaSearchResultSet)
        {
            Mapper.GetBus(aentVisaSearchResultSet, this);
        }

        public entVisaSearchResultSet GetProto()
        {
            entVisaSearchResultSet lentVisaSearchResultSet = new entVisaSearchResultSet();
            Mapper.GetProto(this, lentVisaSearchResultSet);
            return lentVisaSearchResultSet;
        }
    }

    public partial class busVisaSearchResult
    {
        public entVisaSearchResult GetProto(busSearchResultSet<busVisaSearchResultSet> SearchResult)
        {
            entVisaSearchResult lentVisaSearchResult = new entVisaSearchResult();
            Mapper.GetProto(SearchResult, lentVisaSearchResult);
            if (SearchResult != null)
            {
                foreach (var obj in SearchResult.SearchResult)
                {
                    lentVisaSearchResult.SearchResult.Add(obj.GetProto());
                }
            }
            return lentVisaSearchResult;
        }
    }
    public partial class busVisaChangeRequest
    {
        public void GetBus(entVisaChangeRequest aentVisaChangeRequest)
        {
            Mapper.GetBus(aentVisaChangeRequest, this.idoBase);
        }

        public entVisaChangeRequest GetProto()
        {
            entVisaChangeRequest lentVisaChangeRequest = new entVisaChangeRequest();
            Mapper.GetProto(this.idoBase, lentVisaChangeRequest);

            if (this.ilstbusPermitApplicationRecommendationRemark != null && this.ilstbusPermitApplicationRecommendationRemark.Count > 0)
            {
                foreach (var obj in this.ilstbusPermitApplicationRecommendationRemark)
                {
                    //lentVisaChangeRequest.Pl.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentVisaChangeRequest);
            return lentVisaChangeRequest;
        }
    }
}
