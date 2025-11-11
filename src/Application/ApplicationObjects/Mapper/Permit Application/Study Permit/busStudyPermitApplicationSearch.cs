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
    public partial class busStudyPermitApplicationSearch
    {
        public void GetBus(entStudyPermitApplicationSearch aentStudyPermitApplicationSearch)
        {
            Mapper.GetBus(aentStudyPermitApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentStudyPermitApplicationSearch.Isortorder;
            this.Ascending = aentStudyPermitApplicationSearch.Isortorder;
            this.isortcolumn = aentStudyPermitApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busStudyPermitApplicationSearch abusStudyPermitApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusStudyPermitApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusStudyPermitApplicationSearch.isortcolumn))
                {
                    switch (abusStudyPermitApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusStudyPermitApplicationSearch.OrderByColumnName = "CONCAT(VRAP.SURNAME, VRAP.GIVEN_NAMES)";
                            abusStudyPermitApplicationSearch.Ascending = abusStudyPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusStudyPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusStudyPermitApplicationSearch.Ascending = abusStudyPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusStudyPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusStudyPermitApplicationSearch.Ascending = abusStudyPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusStudyPermitApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusStudyPermitApplicationSearch.Ascending = abusStudyPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusStudyPermitApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusStudyPermitApplicationSearch.Ascending = abusStudyPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusStudyPermitApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusStudyPermitApplicationSearch.Ascending = abusStudyPermitApplicationSearch.isortorder;
                            break;

                        default:
                            abusStudyPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusStudyPermitApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entStudyPermitApplicationSearch GetProto()
        {
            entStudyPermitApplicationSearch lentStudyPermitApplicationSearch = new entStudyPermitApplicationSearch();
            Mapper.GetProto(this, lentStudyPermitApplicationSearch);
            return lentStudyPermitApplicationSearch;
        }
    }

    public partial class busStudyPermitApplicationSearchSet
    {
        public entStudyPermitApplicationSearchResultset GetProto()
        {
            entStudyPermitApplicationSearchResultset lentStudyPermitApplicationSearchResultset = new entStudyPermitApplicationSearchResultset();
            Mapper.GetProto(this, lentStudyPermitApplicationSearchResultset);
            return lentStudyPermitApplicationSearchResultset;
        }
    }
}
