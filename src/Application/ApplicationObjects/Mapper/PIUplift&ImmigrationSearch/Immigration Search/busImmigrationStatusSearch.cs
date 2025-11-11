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
    public partial class busImmigrationStatusSearchApplication
    {
        public void GetBus(entImmigrationStatusApplicationSearch aentImmigrationStatusApplicationSearch)
        {
            Mapper.GetBus(aentImmigrationStatusApplicationSearch, this);

           SetSortByColumn(this);

            this.isortorder = aentImmigrationStatusApplicationSearch.Isortorder;
            this.Ascending = aentImmigrationStatusApplicationSearch.Isortorder;
            this.isortcolumn = aentImmigrationStatusApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busImmigrationStatusSearchApplication abusImmigrationStatusSearchApplication)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusImmigrationStatusSearchApplication.isortcolumn) && !string.IsNullOrWhiteSpace(abusImmigrationStatusSearchApplication.isortcolumn))
                {
                    switch (abusImmigrationStatusSearchApplication.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusImmigrationStatusSearchApplication.OrderByColumnName = "CONCAT(VRAP.SURNAME, VRAP.GIVEN_NAMES)";
                            abusImmigrationStatusSearchApplication.Ascending = abusImmigrationStatusSearchApplication.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusImmigrationStatusSearchApplication.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusImmigrationStatusSearchApplication.Ascending = abusImmigrationStatusSearchApplication.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusImmigrationStatusSearchApplication.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusImmigrationStatusSearchApplication.Ascending = abusImmigrationStatusSearchApplication.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusImmigrationStatusSearchApplication.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusImmigrationStatusSearchApplication.Ascending = abusImmigrationStatusSearchApplication.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusImmigrationStatusSearchApplication.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusImmigrationStatusSearchApplication.Ascending = abusImmigrationStatusSearchApplication.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusImmigrationStatusSearchApplication.OrderByColumnName = "PA.STATUS_VALUE";
                            abusImmigrationStatusSearchApplication.Ascending = abusImmigrationStatusSearchApplication.isortorder;
                            break;

                        default:
                            abusImmigrationStatusSearchApplication.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusImmigrationStatusSearchApplication.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public entImmigrationStatusApplicationSearch GetProto()
        {
            entImmigrationStatusApplicationSearch lentImmigrationStatusApplicationSearch = new entImmigrationStatusApplicationSearch();
            Mapper.GetProto(this, lentImmigrationStatusApplicationSearch);
            

            return lentImmigrationStatusApplicationSearch;
        }
    }

    public partial class busImmigrationApplicationSearchSet
    {
        public entImmigrationStatusApplicationSearchResultset GetProto()
        {
            entImmigrationStatusApplicationSearchResultset lentImmigrationStatusApplicationSearchResultset = new entImmigrationStatusApplicationSearchResultset();
            Mapper.GetProto(this, lentImmigrationStatusApplicationSearchResultset);
            return lentImmigrationStatusApplicationSearchResultset;
        }
    }
}

