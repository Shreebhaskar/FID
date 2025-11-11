using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busExemptionApplicationSearch
    {
        public void GetBus(entExemptionApplicationSearch aentExemptionApplicationSearch)
        {
            Mapper.GetBus(aentExemptionApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentExemptionApplicationSearch.Isortorder;
            this.Ascending = aentExemptionApplicationSearch.Isortorder;
            this.isortcolumn = aentExemptionApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busExemptionApplicationSearch abusExemptionApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusExemptionApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusExemptionApplicationSearch.isortcolumn))
                {
                    switch (abusExemptionApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusExemptionApplicationSearch.OrderByColumnName = "CONCAT(VRAP.GIVEN_NAMES,VRAP.SURNAME)";
                            abusExemptionApplicationSearch.Ascending = abusExemptionApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusExemptionApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusExemptionApplicationSearch.Ascending = abusExemptionApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusExemptionApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusExemptionApplicationSearch.Ascending = abusExemptionApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusExemptionApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusExemptionApplicationSearch.Ascending = abusExemptionApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusExemptionApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusExemptionApplicationSearch.Ascending = abusExemptionApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusExemptionApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusExemptionApplicationSearch.Ascending = abusExemptionApplicationSearch.isortorder;
                            break;

                        default:
                            abusExemptionApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                            abusExemptionApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entExemptionApplicationSearch GetProto()
        {
            entExemptionApplicationSearch lentExemptionApplicationSearch = new entExemptionApplicationSearch();
            Mapper.GetProto(this, lentExemptionApplicationSearch);
            return lentExemptionApplicationSearch;
        }
    }


    public partial class busExemptionApplicationSearchSet
    {
        public entExemptionApplicationSearchResultset GetProto()
        {
            entExemptionApplicationSearchResultset lentExemptionApplicationSearchResultset = new entExemptionApplicationSearchResultset();
            Mapper.GetProto(this, lentExemptionApplicationSearchResultset);
            return lentExemptionApplicationSearchResultset;
        }
    }


}
