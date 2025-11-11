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
    public partial class busInvestorPermitApplicationSearch
    {
        public void GetBus(entInvestorPermitApplicationSearch aentInvestorPermitApplicationSearch)
        {
            Mapper.GetBus(aentInvestorPermitApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentInvestorPermitApplicationSearch.Isortorder;
            this.Ascending = aentInvestorPermitApplicationSearch.Isortorder;
            this.isortcolumn = aentInvestorPermitApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busInvestorPermitApplicationSearch abusInvestorPermitApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusInvestorPermitApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusInvestorPermitApplicationSearch.isortcolumn))
                {
                    switch (abusInvestorPermitApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "CONCAT(PRAP.SURNAME, PRAP.GIVEN_NAMES)";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        default:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                            abusInvestorPermitApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entInvestorPermitApplicationSearch GetProto()
        {
            entInvestorPermitApplicationSearch lentInvestorPermitApplicationSearch = new entInvestorPermitApplicationSearch();
            Mapper.GetProto(this, lentInvestorPermitApplicationSearch);
            return lentInvestorPermitApplicationSearch;
        }
    }

    public partial class busExternalInvestorPermitApplicationSearch
    {
        public void GetBus(entExternalInvestorPermitApplicationSearch aentExternalInvestorPermitApplicationSearch)
        {
            Mapper.GetBus(aentExternalInvestorPermitApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentExternalInvestorPermitApplicationSearch.Isortorder;
            this.Ascending = aentExternalInvestorPermitApplicationSearch.Isortorder;
            this.isortcolumn = aentExternalInvestorPermitApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busExternalInvestorPermitApplicationSearch abusInvestorPermitApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusInvestorPermitApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusInvestorPermitApplicationSearch.isortcolumn))
                {
                    switch (abusInvestorPermitApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "CONCAT(PRAP.SURNAME, PRAP.GIVEN_NAMES)";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "PA.EXTERNAL_STATUS_VALUE";
                            abusInvestorPermitApplicationSearch.Ascending = abusInvestorPermitApplicationSearch.isortorder;
                            break;

                        default:
                            abusInvestorPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                            abusInvestorPermitApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entExternalInvestorPermitApplicationSearch GetProto()
        {
            entExternalInvestorPermitApplicationSearch lentExternalInvestorPermitApplicationSearch = new entExternalInvestorPermitApplicationSearch();
            Mapper.GetProto(this, lentExternalInvestorPermitApplicationSearch);
            return lentExternalInvestorPermitApplicationSearch;
        }
    }

    public partial class busInvestorPermitApplicationSearchSet
    {
        public entInvestorPermitApplicationSearchResultset GetProto()
        {
            entInvestorPermitApplicationSearchResultset lentInvestorPermitApplicationSearchResultset = new entInvestorPermitApplicationSearchResultset();
            Mapper.GetProto(this, lentInvestorPermitApplicationSearchResultset);
            return lentInvestorPermitApplicationSearchResultset;
        }
    }

    public partial class busExternalInvestorPermitApplicationSearchSet
    {
        public entInvestorPermitApplicationSearchResultset GetProto()
        {
            entInvestorPermitApplicationSearchResultset lentInvestorPermitApplicationSearchResultset = new entInvestorPermitApplicationSearchResultset();
            Mapper.GetProto(this, lentInvestorPermitApplicationSearchResultset);
            return lentInvestorPermitApplicationSearchResultset;
        }
    }

}
