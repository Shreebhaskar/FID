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
    public partial class busCitizenshipApplicationSearch
    {
        public void GetBus(entCitizenshipApplicationSearch aentCitizenshipApplicationSearch)
        {
            Mapper.GetBus(aentCitizenshipApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentCitizenshipApplicationSearch.Isortorder;
            this.Ascending = aentCitizenshipApplicationSearch.Isortorder;
            this.isortcolumn = aentCitizenshipApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busCitizenshipApplicationSearch abusCitizenshipApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusCitizenshipApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusCitizenshipApplicationSearch.isortcolumn))
                {
                    switch (abusCitizenshipApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusCitizenshipApplicationSearch.OrderByColumnName = "CONCAT(VRAP.SURNAME, VRAP.GIVEN_NAMES)";
                            abusCitizenshipApplicationSearch.Ascending = abusCitizenshipApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusCitizenshipApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusCitizenshipApplicationSearch.Ascending = abusCitizenshipApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusCitizenshipApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusCitizenshipApplicationSearch.Ascending = abusCitizenshipApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusCitizenshipApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusCitizenshipApplicationSearch.Ascending = abusCitizenshipApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusCitizenshipApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusCitizenshipApplicationSearch.Ascending = abusCitizenshipApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusCitizenshipApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusCitizenshipApplicationSearch.Ascending = abusCitizenshipApplicationSearch.isortorder;
                            break;

                        default:
                            abusCitizenshipApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusCitizenshipApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entCitizenshipApplicationSearch GetProto()
        {
            entCitizenshipApplicationSearch lentCitizenshipApplicationSearch = new entCitizenshipApplicationSearch();
            Mapper.GetProto(this, lentCitizenshipApplicationSearch);
            return lentCitizenshipApplicationSearch;
        }
    }

    public partial class busCitizenshipApplicationSearchSet
    {
        public entCitizenshipApplicationSearchResultset GetProto()
        {
            entCitizenshipApplicationSearchResultset lentCitizenshipApplicationSearchResultset = new entCitizenshipApplicationSearchResultset();
            Mapper.GetProto(this, lentCitizenshipApplicationSearchResultset);
            return lentCitizenshipApplicationSearchResultset;
        }
    }
}


