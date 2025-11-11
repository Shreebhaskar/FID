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
   
    public partial class busResidentPermitApplicationSearch
    {

        public void GetBus(entResidentPermitApplicationSearch aentResidentPermitApplicationSearch)
        {
            Mapper.GetBus(aentResidentPermitApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentResidentPermitApplicationSearch.Isortorder;
            this.Ascending = aentResidentPermitApplicationSearch.Isortorder;
            this.isortcolumn = aentResidentPermitApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busResidentPermitApplicationSearch abusResidentPermitApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusResidentPermitApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusResidentPermitApplicationSearch.isortcolumn))
                {
                    switch (abusResidentPermitApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusResidentPermitApplicationSearch.OrderByColumnName = "CONCAT(VRAP.SURNAME, VRAP.GIVEN_NAMES)";
                            abusResidentPermitApplicationSearch.Ascending = abusResidentPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusResidentPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusResidentPermitApplicationSearch.Ascending = abusResidentPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusResidentPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusResidentPermitApplicationSearch.Ascending = abusResidentPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusResidentPermitApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusResidentPermitApplicationSearch.Ascending = abusResidentPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusResidentPermitApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusResidentPermitApplicationSearch.Ascending = abusResidentPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusResidentPermitApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusResidentPermitApplicationSearch.Ascending = abusResidentPermitApplicationSearch.isortorder;
                            break;

                        default:
                            abusResidentPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusResidentPermitApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entResidentPermitApplicationSearch GetProto()
        {
            entResidentPermitApplicationSearch lentResidentPermitApplicationSearch = new entResidentPermitApplicationSearch();
            Mapper.GetProto(this, lentResidentPermitApplicationSearch);
            return lentResidentPermitApplicationSearch;
        }
    }

    public partial class busResidentPermitApplicationSearchSet
    {
        public entResidentPermitApplicationSearchResultset GetProto()
        {
            entResidentPermitApplicationSearchResultset lentResidentPermitApplicationSearchResultset = new entResidentPermitApplicationSearchResultset();
            Mapper.GetProto(this, lentResidentPermitApplicationSearchResultset);
            return lentResidentPermitApplicationSearchResultset;
        }
    }
}
