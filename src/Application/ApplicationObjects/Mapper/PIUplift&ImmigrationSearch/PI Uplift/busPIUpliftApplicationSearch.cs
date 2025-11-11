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
    public partial class busPIUpliftApplicationSearch
    {
        public void GetBus(entPIUpliftApplicationSearch aentPIUpliftApplicationSearch)
        {
            Mapper.GetBus(aentPIUpliftApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentPIUpliftApplicationSearch.Isortorder;
            this.Ascending = aentPIUpliftApplicationSearch.Isortorder;
            this.isortcolumn = aentPIUpliftApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busPIUpliftApplicationSearch abusPIUpliftApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusPIUpliftApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusPIUpliftApplicationSearch.isortcolumn))
                {
                    switch (abusPIUpliftApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusPIUpliftApplicationSearch.OrderByColumnName = "CONCAT(VRAP.SURNAME, VRAP.GIVEN_NAMES)";
                            abusPIUpliftApplicationSearch.Ascending = abusPIUpliftApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusPIUpliftApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusPIUpliftApplicationSearch.Ascending = abusPIUpliftApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusPIUpliftApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusPIUpliftApplicationSearch.Ascending = abusPIUpliftApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusPIUpliftApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusPIUpliftApplicationSearch.Ascending = abusPIUpliftApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusPIUpliftApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusPIUpliftApplicationSearch.Ascending = abusPIUpliftApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusPIUpliftApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusPIUpliftApplicationSearch.Ascending = abusPIUpliftApplicationSearch.isortorder;
                            break;

                        default:
                            abusPIUpliftApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusPIUpliftApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entPIUpliftApplicationSearch GetProto()
        {
            entPIUpliftApplicationSearch lentPIUpliftApplicationSearch = new entPIUpliftApplicationSearch();
            Mapper.GetProto(this, lentPIUpliftApplicationSearch);
            return lentPIUpliftApplicationSearch;
        }
    }

    public partial class busPIUpliftApplicationSearchSet
    {
        public entPIUpliftApplicationSearchResultset GetProto()
        {
            entPIUpliftApplicationSearchResultset lentPIUpliftApplicationSearchResultset = new entPIUpliftApplicationSearchResultset();
            Mapper.GetProto(this, lentPIUpliftApplicationSearchResultset);
            return lentPIUpliftApplicationSearchResultset;
        }
    }
}
