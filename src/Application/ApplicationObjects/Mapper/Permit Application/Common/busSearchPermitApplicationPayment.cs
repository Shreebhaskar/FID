using ApplicationConstants;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using PaymentEntityService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationPaymentReceiptSearch
    {
        public void GetBus(entSearchPermitApplicationPaymentReceipt aentSearchPermitApplicationPayment)
        {
            Mapper.GetBus(aentSearchPermitApplicationPayment, this);
            SetSortByColumn(this);
            this.isortorder = aentSearchPermitApplicationPayment.Isortorder;
            this.Ascending = aentSearchPermitApplicationPayment.Isortorder;
            this.isortcolumn = aentSearchPermitApplicationPayment.Isortcolumn;
        }

        
        private void SetSortByColumn(busPermitApplicationPaymentReceiptSearch abusPermitApplicationPaymentSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusPermitApplicationPaymentSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusPermitApplicationPaymentSearch.isortcolumn))
                {
                    switch (abusPermitApplicationPaymentSearch.isortcolumn)
                    {
                        case PermitPaymentConstant.PermitPaymentReceiptConstantSearch.permit_application_no:
                            abusPermitApplicationPaymentSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            break;
                        case PermitPaymentConstant.PermitPaymentReceiptConstantSearch.permit_type_description:
                            abusPermitApplicationPaymentSearch.OrderByColumnName = "ART.PERMIT_TYPE_VALUE";
                            break;
                        case PermitPaymentConstant.PermitPaymentReceiptConstantSearch.receipt_no:
                            abusPermitApplicationPaymentSearch.OrderByColumnName = "ART.RECEIPT_NO";
                            break;
                        case PermitPaymentConstant.PermitPaymentReceiptConstantSearch.receipt_date:
                            abusPermitApplicationPaymentSearch.OrderByColumnName = "ART.RECEIPT_DATE";
                            break;
                        case PermitPaymentConstant.PermitPaymentReceiptConstantSearch.payment_description:
                            abusPermitApplicationPaymentSearch.OrderByColumnName = "ART.PAYMENT_MODE_VALUE";
                            break;
                        case PermitPaymentConstant.PermitPaymentReceiptConstantSearch.applicant_name:
                            abusPermitApplicationPaymentSearch.OrderByColumnName = "PRAP.GIVEN_NAMES,APAP.GIVEN_NAMES";
                            break;

                        default:
                            abusPermitApplicationPaymentSearch.OrderByColumnName = "ART.RECEIPT_ID";
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entSearchPermitApplicationPaymentReceipt GetProto()
        {
            entSearchPermitApplicationPaymentReceipt lentSearchPermitApplicationPayment = new entSearchPermitApplicationPaymentReceipt();
            Mapper.GetProto(this, lentSearchPermitApplicationPayment);

            return lentSearchPermitApplicationPayment;
        }
    }

    public partial class busPermitApplicationPaymentReceiptSet
    {
        public entPermitApplicationPaymentReceiptSet GetProto()
        {
            entPermitApplicationPaymentReceiptSet lentPermitApplicationPaymentSet = new entPermitApplicationPaymentReceiptSet();
            Mapper.GetProto(this, lentPermitApplicationPaymentSet);
            return lentPermitApplicationPaymentSet;
        }

        public static void SortResultByColumn(List<busPermitApplicationPaymentReceiptSet> searchResult, busPermitApplicationPaymentReceiptSearch search)
        {
            switch (search.isortcolumn)
            {
                case PermitPaymentConstant.PermitPaymentReceiptConstantSearch.applicant_name:
                    {
                        if (search.Ascending)
                        {
                            searchResult = searchResult.OrderBy(x => x.applicant_name).ToList();
                        }
                        else
                        {
                            searchResult = searchResult.OrderByDescending(x => x.applicant_name).ToList();
                        }
                    }
                    break;


                default:
                    break;
            }
        }
    }

}