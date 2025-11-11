using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using PaymentEntityService;

namespace ApplicationObjects
{
    public partial class busOnlinePaymentVerificationSearch
    {
        public void GetBus(entOnlinePaymentVerificationSearch search)
        {
            Mapper.GetBus(search, this);
            SetSortByColumn();
            this.not_in_provider_type_value = PaymentConstants.OnlinePayment.ProviderType.PRO_TYP_MPISA;
            this.isortorder = this.Ascending = search.Isortorder;

            void SetSortByColumn()
            {
                if (this == null)
                    return;

                switch (this.isortcolumn)
                {
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.permitApplicationNo:
                        this.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                        break;
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.applicantName:
                        this.OrderByColumnName = ""; // check
                        break;
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.employerIndividualName:
                        this.OrderByColumnName = ""; // check
                        break;
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.paymentTransactionNo:
                        this.OrderByColumnName = "PT.PAYMENT_TRANSACTION_NO";
                        break;
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.walletBank:
                        this.OrderByColumnName = "PM.PROVIDER_CATEGORY_VALUE";
                        break;
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.provider:
                        this.OrderByColumnName = "pt.PROVIDER_TYPE_VALUE";
                        break;
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.transactionAmount:
                        this.OrderByColumnName = "PT.TRANSACTION_AMOUNT";
                        break;
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.transactionFees:
                        this.OrderByColumnName = "PT.TRANSACTION_FEES";
                        break;
                    case PaymentConstants.OnlinePayment.OnlinePaymentVerificationSearch.transactionInitiationTime:
                        this.OrderByColumnName = "PT.TRANSACTION_INITIATION_TIME";
                        break;
                        
                    default:
                        this.OrderByColumnName = "PT.PAYMENT_IMMIGRATION_TRANSACTION_ID";
                        break;
                }
            }
        }
        public entOnlinePaymentVerificationSearch GetProto()
        {
            entOnlinePaymentVerificationSearch lentOnlinePaymentVerificationSearch = new entOnlinePaymentVerificationSearch();
            Mapper.GetProto(this, lentOnlinePaymentVerificationSearch);
            return lentOnlinePaymentVerificationSearch;
        }
    }
    public partial class busOnlinePaymentVerificationSearchResultSet
    {
        public void GetBus(entOnlinePaymentVerificationSearchResultSet searchResultSet)
        {
            Mapper.GetBus(searchResultSet, this);
        }
        public entOnlinePaymentVerificationSearchResultSet GetProto()
        {
            entOnlinePaymentVerificationSearchResultSet lentOnlinePaymentVerificationSearchResultSet = new entOnlinePaymentVerificationSearchResultSet();
            Mapper.GetProto(this, lentOnlinePaymentVerificationSearchResultSet);
            return lentOnlinePaymentVerificationSearchResultSet;
        }
    }
    public partial class busOnlinePaymentVerificationSearchResult
    {
        public void GetBus(entOnlinePaymentVerificationSearchResult searchResult)
        {
            Mapper.GetBus(searchResult, this);
        }
        public entOnlinePaymentVerificationSearchResult GetProto(busSearchResultSet<busOnlinePaymentVerificationSearchResultSet> SearchResult)
        {
            entOnlinePaymentVerificationSearchResult lentOnlinePaymentVerificationSearchResult = new entOnlinePaymentVerificationSearchResult();
            Mapper.GetProto(SearchResult, lentOnlinePaymentVerificationSearchResult);
            if (SearchResult != null && SearchResult.SearchResult != null)
            {
                foreach (var item in SearchResult.SearchResult)
                {
                    lentOnlinePaymentVerificationSearchResult.SearchResult.Add(item.GetProto());
                }
            }

            return lentOnlinePaymentVerificationSearchResult;
        }
    }
}
