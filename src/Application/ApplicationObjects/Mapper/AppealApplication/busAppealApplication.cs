using ApplicationConstants;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;


namespace ApplicationObjects
{
    public partial class busAppealApplication
    {
        public void GetBus(entAppealApplication aentAppealApplication)
        {
            Mapper.GetBus(aentAppealApplication, this.idoBase);

            if (aentAppealApplication.PlstentAppealApplicationRecommendation != null && aentAppealApplication.PlstentAppealApplicationRecommendation.Count > 0)
            {
                foreach (var lAppealApplicationRecommendation in aentAppealApplication.PlstentAppealApplicationRecommendation)
                {
                    busAppealApplicationRecommendation lbusAppealApplicationRecommendation = new busAppealApplicationRecommendation();
                    lbusAppealApplicationRecommendation.GetBus(lAppealApplicationRecommendation);
                    this.ilstbusAppealApplicationRecommendation.Add(lbusAppealApplicationRecommendation);
                }
            }

            if (aentAppealApplication.PlstentAppealApplicationAssignedOfficerHistory != null && aentAppealApplication.PlstentAppealApplicationAssignedOfficerHistory.Count > 0)
            {
                foreach (var lentAppealApplicationAssignedOfficerHistory in aentAppealApplication.PlstentAppealApplicationAssignedOfficerHistory)
                {
                    busAppealApplicationAssignedOfficerHistory lbusAppealApplicationAssignedOfficerHistory = new busAppealApplicationAssignedOfficerHistory();
                    lbusAppealApplicationAssignedOfficerHistory.GetBus(lentAppealApplicationAssignedOfficerHistory);
                    this.ilstbusAppealApplicationAssignedOfficerHistory.Add(lbusAppealApplicationAssignedOfficerHistory);
                }
            }

            if (aentAppealApplication.PlstentAppealApplicationEmailHistory != null && aentAppealApplication.PlstentAppealApplicationEmailHistory.Count > 0)
            {
                foreach (var lentAppealApplicationEmailHistory in aentAppealApplication.PlstentAppealApplicationEmailHistory)
                {
                    busAppealApplicationEmailHistory lbusAppealApplicationEmailHistory = new busAppealApplicationEmailHistory();
                    lbusAppealApplicationEmailHistory.GetBus(lentAppealApplicationEmailHistory);
                    this.ilstbusAppealApplicationEmailHistory.Add(lbusAppealApplicationEmailHistory);
                }
            }

            if (aentAppealApplication.PlstentAppealApplicationStatusHistory != null && aentAppealApplication.PlstentAppealApplicationStatusHistory.Count > 0)
            {
                foreach (var lentAppealApplicationStatusHistory in aentAppealApplication.PlstentAppealApplicationStatusHistory)
                {
                    busAppealApplicationStatusHistory lbusAppealApplicationStatusHistory = new busAppealApplicationStatusHistory();
                    lbusAppealApplicationStatusHistory.GetBus(lentAppealApplicationStatusHistory);
                    this.ilstbusAppealApplicationStatusHistory.Add(lbusAppealApplicationStatusHistory);
                }
            }

            if (aentAppealApplication.PlstentAppealApplicationCheckList != null && aentAppealApplication.PlstentAppealApplicationCheckList.Count > 0)
            {
                foreach (var lentAppealApplicationCheckList in aentAppealApplication.PlstentAppealApplicationCheckList)
                {
                    busAppealApplicationCheckList lbusAppealApplicationCheckList = new busAppealApplicationCheckList();
                    lbusAppealApplicationCheckList.GetBus(lentAppealApplicationCheckList);
                    this.ilstbusAppealApplicationCheckList.Add(lbusAppealApplicationCheckList);
                }
            }
        }

        public entAppealApplication GetProto()
        {
            entAppealApplication lentAppealApplication = new entAppealApplication();
            Mapper.GetProto(this.idoBase, lentAppealApplication);
            if (this.ilstbusAppealApplicationRecommendation != null && this.ilstbusAppealApplicationRecommendation.Count > 0)
            {
                foreach (busAppealApplicationRecommendation obj in this.ilstbusAppealApplicationRecommendation)
                {
                    lentAppealApplication.PlstentAppealApplicationRecommendation.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAppealApplicationAssignedOfficerHistory != null && this.ilstbusAppealApplicationAssignedOfficerHistory.Count > 0)
            {
                foreach (busAppealApplicationAssignedOfficerHistory obj in this.ilstbusAppealApplicationAssignedOfficerHistory)
                {
                    lentAppealApplication.PlstentAppealApplicationAssignedOfficerHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAppealApplicationEmailHistory != null && this.ilstbusAppealApplicationEmailHistory.Count > 0)
            {
                foreach (busAppealApplicationEmailHistory obj in this.ilstbusAppealApplicationEmailHistory)
                {
                    lentAppealApplication.PlstentAppealApplicationEmailHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAppealApplicationStatusHistory != null && this.ilstbusAppealApplicationStatusHistory.Count > 0)
            {
                foreach (busAppealApplicationStatusHistory obj in this.ilstbusAppealApplicationStatusHistory)
                {
                    lentAppealApplication.PlstentAppealApplicationStatusHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAppealApplicationCheckList != null && this.ilstbusAppealApplicationCheckList.Count > 0)
            {
                foreach (busAppealApplicationCheckList obj in this.ilstbusAppealApplicationCheckList)
                {
                    lentAppealApplication.PlstentAppealApplicationCheckList.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentAppealApplication);
            return lentAppealApplication;
        }
    }

    public partial class busAppealApplicationSearch
    {
        public void GetBus(entAppealApplicationSearch aentAppealApplicationSearch)
        {
            Mapper.GetBus(aentAppealApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentAppealApplicationSearch.Isortorder;
            this.Ascending = aentAppealApplicationSearch.Isortorder;
            this.isortcolumn = aentAppealApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busAppealApplicationSearch abusAppealApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusAppealApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusAppealApplicationSearch.isortcolumn))
                {
                    switch (abusAppealApplicationSearch.isortcolumn)
                    {
                        //case AppealApplicationConstants.AppealApplicationsearch.REGISTRATION_REF_NO:
                        //    abusAppealApplicationSearch.OrderByColumnName = "AR.AGENT_REGISTRATION_REF_NO";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.ORGANIZATION_NAME:
                        //    abusAppealApplicationSearch.OrderByColumnName = "AR.ORGANIZATION_NAME";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.ORGANIZATION_TYPE_VALUE:
                        //    abusAppealApplicationSearch.OrderByColumnName = "AR.ORGANIZATION_TYPE_VALUE";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.INDUSTRY_TYPE_VALUE:
                        //    abusAppealApplicationSearch.OrderByColumnName = "AR.INDUSTRY_TYPE_VALUE";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.EMAIL_ID:
                        //    abusAppealApplicationSearch.OrderByColumnName = "AR.EMAIL_ID";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.CONTACT_NUMBER:
                        //    abusAppealApplicationSearch.OrderByColumnName = "AR.CONTACT_NUMBER";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.STATUS_VALUE:
                        //    abusAppealApplicationSearch.OrderByColumnName = "AR.STATUS_VALUE";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.APPROVED_DATE:
                        //    abusAppealApplicationSearch.OrderByColumnName = "AR.APPROVED_DATE";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.CONTACT_FIRST_NAME:
                        //    abusAppealApplicationSearch.OrderByColumnName = "ARC.CONTACT_FIRST_NAME";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.CONTACT_SUR_NAME:
                        //    abusAppealApplicationSearch.OrderByColumnName = "ARC.CONTACT_SUR_NAME";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        //case AppealApplicationConstants.AppealApplicationsearch.CONTACT_MAIL_ID:
                        //    abusAppealApplicationSearch.OrderByColumnName = "ARC.CONTACT_MAIL_ID";
                        //    abusAppealApplicationSearch.Ascending = abusAppealApplicationSearch.isortorder;
                        //    break;

                        default:
                            abusAppealApplicationSearch.OrderByColumnName = "AR.APPEAL_APPLICATION_ID";
                            abusAppealApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entAppealApplicationSearch GetProto()
        {
            entAppealApplicationSearch lentAppealApplicationSearch = new entAppealApplicationSearch();
            Mapper.GetProto(this, lentAppealApplicationSearch);
            return lentAppealApplicationSearch;
        }
    }

    public partial class busAppealApplicationSearchSet
    {
        public entAppealApplicationSearchResultset GetProto()
        {
            entAppealApplicationSearchResultset lentAppealApplicationSearchResultset = new entAppealApplicationSearchResultset();
            Mapper.GetProto(this, lentAppealApplicationSearchResultset);
            return lentAppealApplicationSearchResultset;
        }
    }
}
