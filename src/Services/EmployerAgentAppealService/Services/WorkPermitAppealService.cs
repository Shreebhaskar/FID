using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.VisualBasic;
using System;
using Google.Protobuf;
using ITGAdminServiceContract;
using ExternalBusinessLogics;
using Master.Entity;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;
using Azure.Core;

namespace EmployerAgentAppealService
{
    [Authorize]
    public class WorkPermitAppealService : EmployerEntityService.WorkPermitAppealService.WorkPermitAppealServiceBase
    {
        public WorkPermitAppealService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Appeal Application Search

        #region Get Initial Detail For Agent Registration Search

     //   [AllowAnonymous]
        public override Task<entDDLData> GetInitialDataAppealApplication(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = PermitApplicationConstants.PermitApplication.applied_by_id
                    + "," + MasterConstants.preferred_title_id
                    + "," + MasterConstants.marital_status_id
                    + "," + MasterConstants.employment_status_id
                    + "," + MasterConstants.relationship_id
                    + "," + MasterConstants.nationality_id
                    + "," + MasterConstants.gender_id
                    + "," + PermitApplicationConstants.PermitApplication.application_type_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_type_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_category_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_stage_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_status_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_current_action_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_recommondation_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_next_action_id
                    + "," + PermitApplicationConstants.PermitApplication.type_of_permit_id
                    + "," + PermitApplicationConstants.PermitApplication.duration_id
                    + "," + PermitApplicationConstants.PermitApplication.remuneration_id
                    + "," + PermitApplicationConstants.PermitApplication.allowance_id
                    + "," + EmployerConstants.Employer.industry_type_id
                    + "," + MasterConstants.Address.Province_Id
                    + "," + MasterConstants.Address.Island_Id
                    + "," + MasterConstants.Address.Tikina_Id
                    + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLAppliedBy", PermitApplicationConstants.PermitApplication.applied_by_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPreferredTitle", MasterConstants.preferred_title_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMartialStatus", MasterConstants.marital_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmploymentStatus", MasterConstants.employment_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLRelationship", MasterConstants.relationship_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesorNationalityfromlist("DDLNationality", MasterConstants.nationality_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLGender", MasterConstants.gender_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitType", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitCat", PermitApplicationConstants.PermitApplication.permit_category_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStage", PermitApplicationConstants.PermitApplication.permit_application_stage_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStatus", PermitApplicationConstants.PermitApplication.permit_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationCurrentAction", PermitApplicationConstants.PermitApplication.permit_application_current_action_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationRecommondation", PermitApplicationConstants.PermitApplication.permit_application_recommondation_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationNextAction", PermitApplicationConstants.PermitApplication.permit_application_next_action_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.type_of_permit_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLDuration", PermitApplicationConstants.PermitApplication.duration_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLRemuneration", PermitApplicationConstants.PermitApplication.remuneration_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAllowance", PermitApplicationConstants.PermitApplication.allowance_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerIndustry", EmployerConstants.Employer.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region Get Appeal Application Search

     //   [AllowAnonymous]
        public override Task<entExternalPermitApplicationSearch> CreateNewAppealApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busExternalPermitApplicationSearch lbusPermitApplicationSearch = new busExternalPermitApplicationSearch();
                return Task.FromResult(lbusPermitApplicationSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Search Appeal Application

     //   [AllowAnonymous]
        public override Task<entPermitApplicationSearchResult> SearchAppealApplication(entExternalPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext aServerCallContext)
        {             
            entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
            try
            {
                busExternalPermitApplicationSearch lbusPermitApplicationSearch = new busExternalPermitApplicationSearch();
                lbusPermitApplicationSearch.GetBus(aentPermitApplicationSearch);

                busExternalPermitApplicationSearchSet lbusPermitApplicationSearchSet = new busExternalPermitApplicationSearchSet();
                busSearchResultSet<busExternalPermitApplicationSearchSet> result = new busSearchResultSet<busExternalPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusPermitApplicationSearch.isortcolumn))
                {
                    lbusPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusPermitApplicationSearch.Ascending = false;
                }
                //lbusPermitApplicationSearch.Ascending = false;
                lbusPermitApplicationSearch.SetAgentSourceId();
                JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                if (lJWTUserData != null && !string.IsNullOrWhiteSpace(lJWTUserData.Login_Type))
                {
                    if (lJWTUserData.Login_Type == PermitApplicationConstants.PermitApplication.applied_by_employer_value && lbusPermitApplicationSearch.applied_for_employer_id > 0)
                    {
                        result = blBase.SearchResultSetByPage<busExternalPermitApplicationSearchSet, busExternalPermitApplicationSearch>(lbusPermitApplicationSearch);
                    }
                    if (lJWTUserData.Login_Type == PermitApplicationConstants.PermitApplication.applied_by_agent_value && lbusPermitApplicationSearch.applied_for_employer_id > 0 && lbusPermitApplicationSearch.Agent_Source_Id > 0)
                    {
                        result = blBase.SearchResultSetByPage<busExternalPermitApplicationSearchSet, busExternalPermitApplicationSearch>(lbusPermitApplicationSearch);
                    }
                }

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    result.SearchResult = result.SearchResult.Where(item => item.application_category_description == "Appeal").ToList();
                    foreach (var obj in result.SearchResult)
                    {
                        lentPermitApplicationSearchResult.PlstentPermitApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentPermitApplicationSearchResult.TotalCount = result.TotalCount;
                    lentPermitApplicationSearchResult.PageNumber = result.PageNumber;
                    lentPermitApplicationSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentPermitApplicationSearchResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }
        #endregion

        #endregion

        #region Appeal Application

        #region Create New Appeal Application 

     //   [AllowAnonymous]
        public override Task<entPermitApplication> CreateNewAppealApplication(entLongData aPermitApplicationID, ServerCallContext aServerCallContext)
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = aPermitApplicationID.Data;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                return Task.FromResult(lbusPermitApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Apply Appeal Application 

     //   [AllowAnonymous]
        public override Task<entPermitApplication> ApplyAppealApplication(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            lbusPermitApplication.GetBus(aentPermitApplication);
            blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
            try
            {
                
                DBInfo.iDBInfo.BeginTransaction();
                //blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.ApplyAppealApplication();
                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
                {
                    DBInfo.iDBInfo.EndTransaction();
                }
                else
                {
                    DBInfo.iDBInfo.RollbackTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lblPermitApplication.ibusPermitApplication.GetProto());
        }

        #endregion

        #region Submit Appeal Application 

     //   [AllowAnonymous]
        public override Task<entPermitApplication> SubmitAppealApplication(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(aentPermitApplication);
                DBInfo.iDBInfo.BeginTransaction();
                //blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                //lblPermitApplication.SubmitAppealApplication();

                blWorkPermitApplication lblWorkPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lblWorkPermitApplication.SubmitPermitApplication();

                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
                {
                    DBInfo.iDBInfo.EndTransaction();
                }
                else
                {
                    DBInfo.iDBInfo.RollbackTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region Load Rejection Reason

     //   [AllowAnonymous]
        public override Task<entListString> LoadRejectionReason(entLongData request, ServerCallContext context)
        {
            entListString lentStringData = new entListString();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                if(request.Data>0)
                {
                    long Permit_Application_ID = request.Data;
                    blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(new busPermitApplication());
                    lentStringData = lblPermitApplication.LoadRejectionReason(Permit_Application_ID);
                }
             
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        #endregion

        #region Load Appeal Application 
     //   [AllowAnonymous]
        public override Task<entPermitApplication> LoadAppealApplication(entLongData aPermitApplicationID, ServerCallContext aServerCallContext)
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = aPermitApplicationID.Data;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.LoadPermitApplicationandChilds();
                lblPermitApplication.CalculateTATFromaWorkFlow();

                return Task.FromResult(lbusPermitApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Save Required Information 

     //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveRequiredInfoComments(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(aentPermitApplication);
                DBInfo.iDBInfo.BeginTransaction();
                blAppealApplicationRequiredInformation lblAppealApplicationRequiredInformation = new blAppealApplicationRequiredInformation(lbusPermitApplication.ibusAppealApplicationRequiredInformation);
                lblAppealApplicationRequiredInformation.SaveRequiredInfoComments();

                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
                {
                    DBInfo.iDBInfo.EndTransaction();
                }
                else
                {
                    DBInfo.iDBInfo.RollbackTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #endregion




    }
}

