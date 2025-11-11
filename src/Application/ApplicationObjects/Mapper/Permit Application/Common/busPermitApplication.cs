using ApplicationConstants;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using PaymentEntityService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;


namespace ApplicationObjects
{
    public partial class busPermitApplication
    {
        public void GetBus(entPermitApplication aentPermitApplication)
        {
            Mapper.GetBus(aentPermitApplication, this.idoBase);

            if (aentPermitApplication.BlnShowReAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_re_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_re_assign_btn = false;
            }

            if (aentPermitApplication.BlnShowSelfAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_self_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_self_assign_btn = false;
            }

            if (aentPermitApplication.BlnIsAssignedOfficer == MasterConstants.YesConst)
            {
                this.idoBase.bln_is_assigned_officer = true;
            }
            else
            {
                this.idoBase.bln_is_assigned_officer = false;
            }

            if (aentPermitApplication.BlnEnableEdit == MasterConstants.YesConst)
            {
                this.idoBase.bln_enable_edit = true;
            }
            else
            {
                this.idoBase.bln_enable_edit = false;
            }

            if (aentPermitApplication.PlstentPermitApplicationRecommendation != null && aentPermitApplication.PlstentPermitApplicationRecommendation.Count > 0)
            {
                foreach (var lPermitApplicationRecommendation in aentPermitApplication.PlstentPermitApplicationRecommendation)
                {
                    busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                    lbusPermitApplicationRecommendation.GetBus(lPermitApplicationRecommendation);
                    this.ilstbusPermitApplicationRecommendation.Add(lbusPermitApplicationRecommendation);
                }
            }

            if (aentPermitApplication.PlstentPermitApplicationAssignedOfficerHistory != null && aentPermitApplication.PlstentPermitApplicationAssignedOfficerHistory.Count > 0)
            {
                foreach (var lentPermitApplicationAssignedOfficerHistory in aentPermitApplication.PlstentPermitApplicationAssignedOfficerHistory)
                {
                    busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                    lbusPermitApplicationAssignedOfficerHistory.GetBus(lentPermitApplicationAssignedOfficerHistory);
                    this.ilstbusPermitApplicationAssignedOfficerHistory.Add(lbusPermitApplicationAssignedOfficerHistory);
                }
            }

            if (aentPermitApplication.PlstentPermitApplicationEmailHistory != null && aentPermitApplication.PlstentPermitApplicationEmailHistory.Count > 0)
            {
                foreach (var lentPermitApplicationEmailHistory in aentPermitApplication.PlstentPermitApplicationEmailHistory)
                {
                    busPermitApplicationEmailHistory lbusPermitApplicationEmailHistory = new busPermitApplicationEmailHistory();
                    lbusPermitApplicationEmailHistory.GetBus(lentPermitApplicationEmailHistory);
                    this.ilstbusPermitApplicationEmailHistory.Add(lbusPermitApplicationEmailHistory);
                }
            }

            if (aentPermitApplication.PlstentPermitApplicationStatusHistory != null && aentPermitApplication.PlstentPermitApplicationStatusHistory.Count > 0)
            {
                foreach (var lentPermitApplicationStatusHistory in aentPermitApplication.PlstentPermitApplicationStatusHistory)
                {
                    busPermitApplicationStatusHistory lbusPermitApplicationStatusHistory = new busPermitApplicationStatusHistory();
                    lbusPermitApplicationStatusHistory.GetBus(lentPermitApplicationStatusHistory);
                    this.ilstbusPermitApplicationStatusHistory.Add(lbusPermitApplicationStatusHistory);
                }
            }

            if (aentPermitApplication.PlstentPermitApplicationChecklist != null && aentPermitApplication.PlstentPermitApplicationChecklist.Count > 0)
            {
                foreach (var lentPermitApplicationChecklist in aentPermitApplication.PlstentPermitApplicationChecklist)
                {
                    busPermitApplicationChecklist lbusPermitApplicationChecklist = new busPermitApplicationChecklist();
                    lbusPermitApplicationChecklist.GetBus(lentPermitApplicationChecklist);
                    this.ilstbusPermitApplicationChecklist.Add(lbusPermitApplicationChecklist);
                }
            }

            this.ibusWorkPermitApplication = new busWorkPermitApplication();
            if (aentPermitApplication.PentWorkPermitApplication != null)
            {
                this.ibusWorkPermitApplication.GetBus(aentPermitApplication.PentWorkPermitApplication);
            }

            this.ibusInvestorPermitApplication = new busInvestorPermitApplication();
            if (aentPermitApplication.PentInvestorPermitApplication != null)
            {
                this.ibusInvestorPermitApplication.GetBus(aentPermitApplication.PentInvestorPermitApplication);
            }


            this.ibusAppealApplicationRequiredInformation = new busAppealApplicationRequiredInformation();
            if (aentPermitApplication.PentAppealApplicationRequiredInformation != null)
            {
                this.ibusAppealApplicationRequiredInformation.GetBus(aentPermitApplication.PentAppealApplicationRequiredInformation);
            }

            this.ibusVisitorsVisaApplication = new busVisitorsVisaApplication();
            if (aentPermitApplication.PentVisitorsVisaApplication != null)
            {
                this.ibusVisitorsVisaApplication.GetBus(aentPermitApplication.PentVisitorsVisaApplication);
            }

            this.ibusStudyPermitApplication = new busStudyPermitApplication();
            if (aentPermitApplication.PentStudyPermitApplication != null)
            {
                this.ibusStudyPermitApplication.GetBus(aentPermitApplication.PentStudyPermitApplication);
            }

            this.ibusResidentPermitApplication = new busResidentPermitApplication();
            if (aentPermitApplication.PentResidentPermitApplication != null)
            {
                this.ibusResidentPermitApplication.GetBus(aentPermitApplication.PentResidentPermitApplication);
            }
            this.ibusOfflinePaymentTransaction = new busOfflinePaymentTransaction();
            if (aentPermitApplication.PentOfflinePaymentTransaction != null)
            {
                this.ibusOfflinePaymentTransaction.GetBus(aentPermitApplication.PentOfflinePaymentTransaction);
            }
            this.ibusExemptionApplication = new busExemptionApplication();
            if (aentPermitApplication.PentExemptionApplication != null)
            {
                this.ibusExemptionApplication.GetBus(aentPermitApplication.PentExemptionApplication);
            }

            this.ibusCitizenshipApplication = new busCitizenshipApplication();
            if (aentPermitApplication.PentCitizenshipApplication != null)
            {
                this.ibusCitizenshipApplication.GetBus(aentPermitApplication.PentCitizenshipApplication);
            }

            this.ibusPiUpliftApplication = new busPiUpliftApplication();
            if (aentPermitApplication.PentPiUpliftApplication != null)
            {
                this.ibusPiUpliftApplication.GetBus(aentPermitApplication.PentPiUpliftApplication);
            }

            this.ibusImmigrationSearchApplication = new busImmigrationSearchApplication();
            if (aentPermitApplication.PentImmigrationSearchApplication != null)
            {
                this.ibusImmigrationSearchApplication.GetBus(aentPermitApplication.PentImmigrationSearchApplication);
            }

            this.ibusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            if (aentPermitApplication.PentPermitApplicationRecommendation != null)
            {
                this.ibusPermitApplicationRecommendation.GetBus(aentPermitApplication.PentPermitApplicationRecommendation);
            }


        }


        public entPermitApplication GetProto()
        {
            entPermitApplication lentPermitApplication = new entPermitApplication();
            Mapper.GetProto(this.idoBase, lentPermitApplication);


            if (this.idoBase.bln_show_re_assign_btn == true)
            {
                lentPermitApplication.BlnShowReAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentPermitApplication.BlnShowReAssignBtn = MasterConstants.NoConst;
            }

            if (this.idoBase.bln_show_self_assign_btn == true)
            {
                lentPermitApplication.BlnShowSelfAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentPermitApplication.BlnShowSelfAssignBtn = MasterConstants.NoConst;
            }
            if (this.idoBase.bln_is_assigned_officer == true)
            {
                lentPermitApplication.BlnIsAssignedOfficer = MasterConstants.YesConst;
            }
            else
            {
                lentPermitApplication.BlnIsAssignedOfficer = MasterConstants.NoConst;
            }
            if (this.idoBase.bln_enable_edit == true)
            {
                lentPermitApplication.BlnEnableEdit = MasterConstants.YesConst;
            }
            else
            {
                lentPermitApplication.BlnEnableEdit = MasterConstants.NoConst;
            }
            if (this.ilstbusPermitApplicationRecommendation != null && this.ilstbusPermitApplicationRecommendation.Count > 0)
            {
                busPermitApplicationRecommendation ldefaultbusPermitApplicationRecommendation = null;
                foreach (busPermitApplicationRecommendation obj in this.ilstbusPermitApplicationRecommendation.OrderByDescending(x => x.idoBase.permit_application_recommendation_id))
                {
                    if (obj.idoBase.permit_application_recommendation_id != 0)
                    {
                        lentPermitApplication.PlstentPermitApplicationRecommendation.Add(obj.GetProto());
                    }
                    else
                    {
                        ldefaultbusPermitApplicationRecommendation = obj;
                    }
                }
                if (ldefaultbusPermitApplicationRecommendation != null)
                {
                    lentPermitApplication.PlstentPermitApplicationRecommendation.Insert(0, ldefaultbusPermitApplicationRecommendation.GetProto());
                }
            }

            if (this.ilstbusPermitApplicationAssignedOfficerHistory != null && this.ilstbusPermitApplicationAssignedOfficerHistory.Count > 0)
            {
                foreach (busPermitApplicationAssignedOfficerHistory obj in this.ilstbusPermitApplicationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.permit_application_assigned_officer_history_id))
                {
                    lentPermitApplication.PlstentPermitApplicationAssignedOfficerHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusPermitApplicationEmailHistory != null && this.ilstbusPermitApplicationEmailHistory.Count > 0)
            {
                foreach (busPermitApplicationEmailHistory obj in this.ilstbusPermitApplicationEmailHistory.OrderByDescending(x => x.idoBase.permit_application_email_history_id))
                {
                    lentPermitApplication.PlstentPermitApplicationEmailHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusPermitApplicationStatusHistory != null && this.ilstbusPermitApplicationStatusHistory.Count > 0)
            {
                foreach (busPermitApplicationStatusHistory obj in this.ilstbusPermitApplicationStatusHistory.OrderByDescending(x => x.idoBase.permit_application_status_history_id))
                {
                    lentPermitApplication.PlstentPermitApplicationStatusHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusPermitApplicationChecklist != null && this.ilstbusPermitApplicationChecklist.Count > 0)
            {
                foreach (busPermitApplicationChecklist obj in this.ilstbusPermitApplicationChecklist)
                {
                    lentPermitApplication.PlstentPermitApplicationChecklist.Add(obj.GetProto());
                }
            }

            lentPermitApplication.PentWorkPermitApplication = new entWorkPermitApplication();
            if (this.ibusWorkPermitApplication != null)
            {
                lentPermitApplication.PentWorkPermitApplication = this.ibusWorkPermitApplication.GetProto();
            }

            lentPermitApplication.PentInvestorPermitApplication = new entInvestorPermitApplication();
            if (this.ibusInvestorPermitApplication != null)
            {
                lentPermitApplication.PentInvestorPermitApplication = this.ibusInvestorPermitApplication.GetProto();
            }


            lentPermitApplication.PentVisitorsVisaApplication = new entVisitorsVisaApplication();
            if (this.ibusVisitorsVisaApplication != null)
            {
                lentPermitApplication.PentVisitorsVisaApplication = this.ibusVisitorsVisaApplication.GetProto();
            }



            lentPermitApplication.PentAppealApplicationRequiredInformation = new entAppealApplicationRequiredInformation();
            if (this.ibusAppealApplicationRequiredInformation != null)
            {
                lentPermitApplication.PentAppealApplicationRequiredInformation = this.ibusAppealApplicationRequiredInformation.GetProto();
            }

            lentPermitApplication.PentReceipt = new entReceipt();
            if (this.ibusReceipt != null)
            {
                lentPermitApplication.PentReceipt = this.ibusReceipt.GetProto();
            }


            lentPermitApplication.PentStudyPermitApplication = new entStudyPermitApplication();
            if (this.ibusStudyPermitApplication != null)
            {
                lentPermitApplication.PentStudyPermitApplication = this.ibusStudyPermitApplication.GetProto();
            }

            lentPermitApplication.PentResidentPermitApplication = new entResidentPermitApplication();
            if (this.ibusResidentPermitApplication != null)
            {
                lentPermitApplication.PentResidentPermitApplication = this.ibusResidentPermitApplication.GetProto();
            }
            lentPermitApplication.PentOfflinePaymentTransaction = new entOfflinePaymentTransaction();
            if (this.ibusOfflinePaymentTransaction != null)
            {
                lentPermitApplication.PentOfflinePaymentTransaction = this.ibusOfflinePaymentTransaction.GetProto();
            }
            lentPermitApplication.PentExemptionApplication = new entExemptionApplication();
            if (this.ibusExemptionApplication != null)
            {
                lentPermitApplication.PentExemptionApplication = this.ibusExemptionApplication.GetProto();
            }

            lentPermitApplication.PentCitizenshipApplication = new entCitizenshipApplication();
            if (this.ibusCitizenshipApplication != null)
            {
                lentPermitApplication.PentCitizenshipApplication = this.ibusCitizenshipApplication.GetProto();
            }

            lentPermitApplication.PentPiUpliftApplication = new entPiUpliftApplication();
            if (this.ibusPiUpliftApplication != null)
            {
                lentPermitApplication.PentPiUpliftApplication = this.ibusPiUpliftApplication.GetProto();
            }

            lentPermitApplication.PentImmigrationSearchApplication = new entImmigrationSearchApplication();
            if (this.ibusImmigrationSearchApplication != null)
            {
                lentPermitApplication.PentImmigrationSearchApplication = this.ibusImmigrationSearchApplication.GetProto();
            }

            lentPermitApplication.PentPermitApplicationRecommendation = new entPermitApplicationRecommendation();
            if (this.ibusPermitApplicationRecommendation != null)
            {
                lentPermitApplication.PentPermitApplicationRecommendation = this.ibusPermitApplicationRecommendation.GetProto();
            }



            CommonMapper.SetMessages(this, lentPermitApplication);
            return lentPermitApplication;
        }
    }
    public partial class busPermitApplicationSearch
    {
        public void GetBus(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            Mapper.GetBus(aentPermitApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentPermitApplicationSearch.Isortorder;
            this.Ascending = aentPermitApplicationSearch.Isortorder;
            this.isortcolumn = aentPermitApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busPermitApplicationSearch abusPermitApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusPermitApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusPermitApplicationSearch.isortcolumn))
                {
                    switch (abusPermitApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusPermitApplicationSearch.OrderByColumnName = "CONCAT(PRAP.SURNAME, PRAP.GIVEN_NAMES)";
                            abusPermitApplicationSearch.Ascending = abusPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusPermitApplicationSearch.Ascending = abusPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusPermitApplicationSearch.Ascending = abusPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusPermitApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusPermitApplicationSearch.Ascending = abusPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusPermitApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusPermitApplicationSearch.Ascending = abusPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusPermitApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusPermitApplicationSearch.Ascending = abusPermitApplicationSearch.isortorder;
                            break;

                        default:
                            abusPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                            abusPermitApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entPermitApplicationSearch GetProto()
        {
            entPermitApplicationSearch lentPermitApplicationSearch = new entPermitApplicationSearch();
            Mapper.GetProto(this, lentPermitApplicationSearch);
            return lentPermitApplicationSearch;
        }
    }

    public partial class busExternalPermitApplicationSearch
    {
        public void GetBus(entExternalPermitApplicationSearch aentExternalPermitApplicationSearch)
        {
            Mapper.GetBus(aentExternalPermitApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentExternalPermitApplicationSearch.Isortorder;
            this.Ascending = aentExternalPermitApplicationSearch.Isortorder;
            this.isortcolumn = aentExternalPermitApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busExternalPermitApplicationSearch abusExternalPermitApplicationSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusExternalPermitApplicationSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusExternalPermitApplicationSearch.isortcolumn))
                {
                    switch (abusExternalPermitApplicationSearch.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusExternalPermitApplicationSearch.OrderByColumnName = "CONCAT(PRAP.SURNAME, PRAP.GIVEN_NAMES)";
                            abusExternalPermitApplicationSearch.Ascending = abusExternalPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusExternalPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusExternalPermitApplicationSearch.Ascending = abusExternalPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusExternalPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusExternalPermitApplicationSearch.Ascending = abusExternalPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusExternalPermitApplicationSearch.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusExternalPermitApplicationSearch.Ascending = abusExternalPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusExternalPermitApplicationSearch.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusExternalPermitApplicationSearch.Ascending = abusExternalPermitApplicationSearch.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusExternalPermitApplicationSearch.OrderByColumnName = "PA.STATUS_VALUE";
                            abusExternalPermitApplicationSearch.Ascending = abusExternalPermitApplicationSearch.isortorder;
                            break;

                        default:
                            abusExternalPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                            abusExternalPermitApplicationSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entExternalPermitApplicationSearch GetProto()
        {
            entExternalPermitApplicationSearch lentExternalPermitApplicationSearch = new entExternalPermitApplicationSearch();
            Mapper.GetProto(this, lentExternalPermitApplicationSearch);
            return lentExternalPermitApplicationSearch;
        }
    }

    public partial class busPermitApplicationSearchSet
    {
        public entPermitApplicationSearchResultset GetProto()
        {
            entPermitApplicationSearchResultset lentPermitApplicationSearchResultset = new entPermitApplicationSearchResultset();
            Mapper.GetProto(this, lentPermitApplicationSearchResultset);
            return lentPermitApplicationSearchResultset;
        }
    }



    public partial class busExternalPermitApplicationSearchSet
    {
        public entPermitApplicationSearchResultset GetProto()
        {
            entPermitApplicationSearchResultset lentPermitApplicationSearchResultset = new entPermitApplicationSearchResultset();
            Mapper.GetProto(this, lentPermitApplicationSearchResultset);
            return lentPermitApplicationSearchResultset;
        }
    }


    public partial class busPermitApplicationSearchScreen
    {
        public void GetBus(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            Mapper.GetBus(aentPermitApplicationSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentPermitApplicationSearch.Isortorder;
            this.Ascending = aentPermitApplicationSearch.Isortorder;
            this.isortcolumn = aentPermitApplicationSearch.Isortcolumn;
        }

        private void SetSortByColumn(busPermitApplicationSearchScreen abusPermitApplicationSearchScreen)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusPermitApplicationSearchScreen.isortcolumn) && !string.IsNullOrWhiteSpace(abusPermitApplicationSearchScreen.isortcolumn))
                {
                    switch (abusPermitApplicationSearchScreen.isortcolumn)
                    {
                        case PermitApplicationConstants.PermitApplicationsearch.Applicant_Name:
                            abusPermitApplicationSearchScreen.OrderByColumnName = "CONCAT(PRAP.SURNAME, PRAP.GIVEN_NAMES)";
                            abusPermitApplicationSearchScreen.Ascending = abusPermitApplicationSearchScreen.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Application_No:
                            abusPermitApplicationSearchScreen.OrderByColumnName = "PA.PERMIT_APPLICATION_NO";
                            abusPermitApplicationSearchScreen.Ascending = abusPermitApplicationSearchScreen.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Permit_Type:
                            abusPermitApplicationSearchScreen.OrderByColumnName = "PA.PERMIT_TYPE_VALUE";
                            abusPermitApplicationSearchScreen.Ascending = abusPermitApplicationSearchScreen.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Assigned_To_FullName:
                            abusPermitApplicationSearchScreen.OrderByColumnName = "ASSOFF.ASSIGNED_TO";
                            abusPermitApplicationSearchScreen.Ascending = abusPermitApplicationSearchScreen.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Payment_Date:
                            abusPermitApplicationSearchScreen.OrderByColumnName = "Rec.RECEIPT_DATE";
                            abusPermitApplicationSearchScreen.Ascending = abusPermitApplicationSearchScreen.isortorder;
                            break;

                        case PermitApplicationConstants.PermitApplicationsearch.Status:
                            abusPermitApplicationSearchScreen.OrderByColumnName = "PA.STATUS_VALUE";
                            abusPermitApplicationSearchScreen.Ascending = abusPermitApplicationSearchScreen.isortorder;
                            break;

                        default:
                            abusPermitApplicationSearchScreen.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                            abusPermitApplicationSearchScreen.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entPermitApplicationSearch GetProto()
        {
            entPermitApplicationSearch lentPermitApplicationSearch = new entPermitApplicationSearch();
            Mapper.GetProto(this, lentPermitApplicationSearch);
            return lentPermitApplicationSearch;
        }
    }
    public partial class busPermitApplicationSearchScreenSet
    {
        public entPermitApplicationSearchResultset GetProto()
        {
            entPermitApplicationSearchResultset lentPermitApplicationSearchResultset = new entPermitApplicationSearchResultset();
            Mapper.GetProto(this, lentPermitApplicationSearchResultset);
            return lentPermitApplicationSearchResultset;
        }
    }

    public partial class busPermitApplication
    {
        public entListOfOfficerTaskReportDataByWeekly GetReportProto(List<busPermitApplication> ilstbusPermitApplication)
        {
            entListOfOfficerTaskReportDataByWeekly lentListOfOfficerTaskReportDataByWeekly = new entListOfOfficerTaskReportDataByWeekly();
            if (ilstbusPermitApplication != null && ilstbusPermitApplication.Count > 0)
            {
                ilstbusPermitApplication = ilstbusPermitApplication.OrderByDescending(data => data.idoBase.assigned_to_full_name).ThenByDescending(x => x.idoBase.no_of_days_from_assigned_date).ToList();
                foreach (var obj in ilstbusPermitApplication)
                {
                    lentListOfOfficerTaskReportDataByWeekly.IlstentOfficerTaskReportDataByWeekly.Add(new busOfficerTaskReportDataByWeekly().GetProto(obj));
                }
            }
            return lentListOfOfficerTaskReportDataByWeekly;
        }

    }
    public partial class busOfficerTaskReportDataByWeekly
    {
        public entOfficerTaskReportDataByWeekly GetProto(busPermitApplication abusPermitApplication)
        {
            entOfficerTaskReportDataByWeekly lentOfficerTaskReportDataByWeekly = new entOfficerTaskReportDataByWeekly();
            Mapper.GetProto(abusPermitApplication.idoBase, lentOfficerTaskReportDataByWeekly);
            return lentOfficerTaskReportDataByWeekly;
        }
    }



    //Mytask Search
    public partial class busWorkflowSearchForApplication
    {
        public void GetBus(entWorkflowSearchForApplication aentWorkflowSearchForApplication)
        {
            Mapper.GetBus(aentWorkflowSearchForApplication, this);

            SetSortByColumn(this);

            this.istrSortOrder = aentWorkflowSearchForApplication.IstrSortOrder;
            this.Ascending = aentWorkflowSearchForApplication.IstrSortOrder;
            this.istrSortColumn = aentWorkflowSearchForApplication.IstrSortColumn;
        }

        private void SetSortByColumn(busWorkflowSearchForApplication abusWorkflowSearchForApplication)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusWorkflowSearchForApplication.istrSortColumn))
                {
                    switch (abusWorkflowSearchForApplication.istrSortColumn)
                    {
                        case PermitApplicationConstants.MytaskApplicationsearch.Work_FLow_Name:
                            abusWorkflowSearchForApplication.OrderByColumnName = "WORKFLOW_NAME";
                            abusWorkflowSearchForApplication.Ascending = abusWorkflowSearchForApplication.istrSortOrder;
                            break;

                        case PermitApplicationConstants.MytaskApplicationsearch.Source_Name:
                            abusWorkflowSearchForApplication.OrderByColumnName = "SOURCE_NAME";
                            abusWorkflowSearchForApplication.Ascending = abusWorkflowSearchForApplication.istrSortOrder;
                            break;

                        case PermitApplicationConstants.MytaskApplicationsearch.Step_Name:
                            abusWorkflowSearchForApplication.OrderByColumnName = "STEP_NAME";
                            abusWorkflowSearchForApplication.Ascending = abusWorkflowSearchForApplication.istrSortOrder;
                            break;

                        case PermitApplicationConstants.MytaskApplicationsearch.Assigned_Date_Time:
                            abusWorkflowSearchForApplication.OrderByColumnName = "ASSIGNED_DATE_TIME";
                            abusWorkflowSearchForApplication.Ascending = abusWorkflowSearchForApplication.istrSortOrder;
                            break;

                        default:
                            abusWorkflowSearchForApplication.OrderByColumnName = "IW.WORKFLOW_ID";
                            abusWorkflowSearchForApplication.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entWorkflowSearchForApplication GetProto()
        {
            entWorkflowSearchForApplication lentWorkflowSearchForApplication = new entWorkflowSearchForApplication();
            Mapper.GetProto(this, lentWorkflowSearchForApplication);
            return lentWorkflowSearchForApplication;
        }
    }

    public partial class busWorkflowSearchSetForApplication
    {
        public entWorkflowSearchResultSetForApplication GetProto()
        {
            entWorkflowSearchResultSetForApplication lentWorkflowSearchResultSetForApplication = new entWorkflowSearchResultSetForApplication();
            Mapper.GetProto(this, lentWorkflowSearchResultSetForApplication);
            return lentWorkflowSearchResultSetForApplication;
        }
    }
}
