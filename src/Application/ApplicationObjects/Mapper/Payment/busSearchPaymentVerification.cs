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
    public partial class busPaymentVerificationSearch
    {
        public void GetBus(entSearchPaymentVerification aentSearchPaymentVerification)
        {
            Mapper.GetBus(aentSearchPaymentVerification, this);
            SetSortByColumn(this);
            if(string.IsNullOrWhiteSpace(aentSearchPaymentVerification.Isortcolumn))
            {
                aentSearchPaymentVerification.Isortorder = true;
            }
            this.isortorder = aentSearchPaymentVerification.Isortorder;
            this.Ascending = aentSearchPaymentVerification.Isortorder;
            this.isortcolumn = aentSearchPaymentVerification.Isortcolumn;

        }   

        private void SetSortByColumn(busPaymentVerificationSearch abusPaymentVerificationSearch)
        {
            try
            {
                if (abusPaymentVerificationSearch != null)
                {
                    switch (abusPaymentVerificationSearch.isortcolumn)
                    {
                        case PermitPaymentConstant.PermitOfflinePaymentConstantSearch.permit_application_no:
                            abusPaymentVerificationSearch.OrderByColumnName = "AWD.PERMIT_APPLICATION_NO";
                            break;
                        case PermitPaymentConstant.PermitOfflinePaymentConstantSearch.applicant_name:
                            abusPaymentVerificationSearch.OrderByColumnName = "AWD.APPLICANT_NAME";
                            break;
                        case PermitPaymentConstant.PermitOfflinePaymentConstantSearch.permit_type_description:
                            abusPaymentVerificationSearch.OrderByColumnName = "awd.PERMIT_TYPE_DESCRIPTION";
                            break;
                        case PermitPaymentConstant.PermitOfflinePaymentConstantSearch.status_description:
                            abusPaymentVerificationSearch.OrderByColumnName = "awd.STATUS_DESCRIPTION";
                            break;
                        case PermitPaymentConstant.PermitOfflinePaymentConstantSearch.receipt_no:
                            abusPaymentVerificationSearch.OrderByColumnName = "AWD.RECEIPT_NO";
                            break;
                        //case PermitPaymentConstant.PermitOfflinePaymentConstantSearch.is_payment_verified:
                        //    abusPaymentVerificationSearch.OrderByColumnName = "AWD.IS_PAYMENT_VERIFIED";
                        //    break;

                        default:
                            abusPaymentVerificationSearch.OrderByColumnName = "AWD.IS_PAYMENT_VERIFIED";
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entSearchPaymentVerification GetProto()
        {
            entSearchPaymentVerification lentSearchPaymentVerification = new entSearchPaymentVerification();
            Mapper.GetProto(this, lentSearchPaymentVerification);

            return lentSearchPaymentVerification;
        }
    }

    public partial class busPaymentVerificationSet
    {
        public entPaymentVerificationSet GetProto()
        {
            entPaymentVerificationSet lentPaymentVerificationSet = new entPaymentVerificationSet();
            Mapper.GetProto(this, lentPaymentVerificationSet);
            return lentPaymentVerificationSet;
        }
    }
}
