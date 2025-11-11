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
    public partial class busVisitorsVisaApplicationSearch
    {
        public void GetBus(entVisitorsVisaApplicationSearch aentVisitorsVisaApplicationSearch)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationSearch, this);

            this.isortorder = aentVisitorsVisaApplicationSearch.Isortorder;
            this.Ascending = aentVisitorsVisaApplicationSearch.Isortorder;
            this.isortcolumn = aentVisitorsVisaApplicationSearch.Isortcolumn;

            SetSortByColumn(this);
        }

        private void SetSortByColumn(busVisitorsVisaApplicationSearch abusVisitorsVisaApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusVisitorsVisaApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusVisitorsVisaApplicationSearch.isortcolumn))
                {
                    switch (abusVisitorsVisaApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusVisitorsVisaApplicationSearch.OrderByColumnName = "CONCAT(VRAP.SURNAME, VRAP.GIVEN_NAMES)";
                            abusVisitorsVisaApplicationSearch.Ascending = abusVisitorsVisaApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusVisitorsVisaApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusVisitorsVisaApplicationSearch.Ascending = abusVisitorsVisaApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusVisitorsVisaApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusVisitorsVisaApplicationSearch.Ascending = abusVisitorsVisaApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusVisitorsVisaApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusVisitorsVisaApplicationSearch.Ascending = abusVisitorsVisaApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusVisitorsVisaApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusVisitorsVisaApplicationSearch.Ascending = abusVisitorsVisaApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusVisitorsVisaApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusVisitorsVisaApplicationSearch.Ascending = abusVisitorsVisaApplicationSearch.isortorder;
                            break;

                        default:
                            abusVisitorsVisaApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusVisitorsVisaApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entVisitorsVisaApplicationSearch GetProto()
        {
            entVisitorsVisaApplicationSearch lentVisitorsVisaApplicationSearch = new entVisitorsVisaApplicationSearch();
            Mapper.GetProto(this, lentVisitorsVisaApplicationSearch);
            return lentVisitorsVisaApplicationSearch;
        }
    }

    public partial class busVisitorsVisaApplicationSearchSet
    {
        public entVisitorsVisaApplicationSearchResultset GetProto()
        {
            entVisitorsVisaApplicationSearchResultset lentVisitorsVisaApplicationSearchResultset = new entVisitorsVisaApplicationSearchResultset();
            Mapper.GetProto(this, lentVisitorsVisaApplicationSearchResultset);
            return lentVisitorsVisaApplicationSearchResultset;
        }
    }
}
