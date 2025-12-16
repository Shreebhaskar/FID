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
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationEntity;
using ApplicationConstants;
using CommonEntity;
using ApplicationObjects.Permit_Application;
using Galaxy.Workflow.Runtime;
using static ApplicationConstants.PermitApplicationConstants;



namespace EmployerAgentApplicationService
{
    [Authorize]
    public class WorkPermitApplicationService : PermitApplicationEntityService.WorkPermitApplicationService.WorkPermitApplicationServiceBase
    {
        public WorkPermitApplicationService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }


        #region Permit Application

        #region Common

        #region GetPermitApplicationInitialData

        //   [AllowAnonymous]
        public override Task<entDDLData> GetPermitApplicationInitialData(entStringData3 request, ServerCallContext context)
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
                    + "," + MasterConstants.Address.City_or_Village_Id
                    + "," + PermitApplicationConstants.PermitApplication.Applicant_Employed_with_Organization_id
                    + "," + PermitApplicationConstants.PermitApplication.Applying_for_period_id
                    + "," + PermitApplicationConstants.PermitApplication.Type_of_Industry_Organization_id
                    + "," + PermitApplicationConstants.PermitApplication.Applicant_type_id
                    + "," + PermitApplicationConstants.PermitApplication.Purpose_of_application_id
                    + "," + PermitApplicationConstants.PermitApplication.Duration_id
                    + "," + PermitApplicationConstants.PermitApplication.Currency_id
                    + "," + PermitApplicationConstants.PermitApplication.Benifit_id
                    + "," + PermitApplicationConstants.PermitApplication.document_for_id
                + "," + PermitApplicationConstants.PermitApplication.Remuneration_Period_id
                 + "," + PermitApplicationConstants.PermitApplication.Qualification_id
                  + "," + PermitApplicationConstants.PermitApplication.Experience_id
                   + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id;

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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applicant_Employed_with_organization", PermitApplicationConstants.PermitApplication.Applicant_Employed_with_Organization_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applying_For_Period", PermitApplicationConstants.PermitApplication.Applying_for_period_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForIndustryType("DDL_Type_of_Industry_Organization", PermitApplicationConstants.PermitApplication.Type_of_Industry_Organization_id, lentconfigValueList, request);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applicant_Type", PermitApplicationConstants.PermitApplication.Applicant_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuewithMetadataDDL("DDL_Applicant_Type_with_Constraint", PermitApplicationConstants.PermitApplication.Applicant_type_id);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Reference_Type", PermitApplicationConstants.PermitApplication.document_for_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Purpose_Application", PermitApplicationConstants.PermitApplication.Purpose_of_application_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Duration", PermitApplicationConstants.PermitApplication.Duration_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Currency", PermitApplicationConstants.PermitApplication.Currency_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Benifit", PermitApplicationConstants.PermitApplication.allowance_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetDDLProofDocumentValue("DDLProofDocument", PermitApplicationConstants.PermitApplication.document_type_id);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLRemunerationPeriod", PermitApplicationConstants.PermitApplication.Remuneration_Period_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLQualification", PermitApplicationConstants.PermitApplication.Qualification_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExperience", PermitApplicationConstants.PermitApplication.Experience_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExternalApplicationStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);

        }

        #endregion

        #region CreateNewPermitApplicationSearch

        //   [AllowAnonymous]
        public override Task<entExternalPermitApplicationSearch> CreateNewPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busExternalPermitApplicationSearch lbusExternalPermitApplicationSearch = new busExternalPermitApplicationSearch();
                return Task.FromResult(lbusExternalPermitApplicationSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region SearchPermitApplication

        //   [AllowAnonymous]
        public override Task<entPermitApplicationSearchResult> SearchPermitApplication(entExternalPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
            try
            {
                busExternalPermitApplicationSearch lbusExternalPermitApplicationSearch = new busExternalPermitApplicationSearch();
                lbusExternalPermitApplicationSearch.GetBus(aentPermitApplicationSearch);
                busPermitApplicationSearchSet lbusPermitApplicationSearchSet = new busPermitApplicationSearchSet();
                busSearchResultSet<busExternalPermitApplicationSearchSet> result = new busSearchResultSet<busExternalPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusExternalPermitApplicationSearch.isortcolumn))
                {
                    lbusExternalPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusExternalPermitApplicationSearch.Ascending = false;
                }
                lbusExternalPermitApplicationSearch.Ascending = false;
                lbusExternalPermitApplicationSearch.SetAgentSourceId();
                JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                if (lJWTUserData != null && !string.IsNullOrWhiteSpace(lJWTUserData.Login_Type))
                {
                    if (lJWTUserData.Login_Type == PermitApplicationConstants.PermitApplication.applied_by_employer_value && lbusExternalPermitApplicationSearch.applied_for_employer_id > 0)
                    {
                        result = blBase.SearchResultSetByPage<busExternalPermitApplicationSearchSet, busExternalPermitApplicationSearch>(lbusExternalPermitApplicationSearch);
                    }
                    if (lJWTUserData.Login_Type == PermitApplicationConstants.PermitApplication.applied_by_agent_value && lbusExternalPermitApplicationSearch.applied_for_employer_id > 0 && lbusExternalPermitApplicationSearch.Agent_Source_Id > 0)
                    {
                        result = blBase.SearchResultSetByPage<busExternalPermitApplicationSearchSet, busExternalPermitApplicationSearch>(lbusExternalPermitApplicationSearch);
                    }
                }
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        //                        if (obj.external_status_value == PermitApplicationConstants.PermitApplication.pending_submission_status_value ||
                        //                          obj.external_status_value == PermitApplicationConstants.PermitApplication.application_in_progress_status_value ||
                        //                          obj.external_status_value == PermitApplicationConstants.PermitApplication.approved_status_value ||
                        //obj.external_status_value == PermitApplicationConstants.PermitApplication.rejected_status_value ||
                        //obj.external_status_value == PermitApplicationConstants.PermitApplication.on_hold_status_value ||
                        //obj.external_status_value == PermitApplicationConstants.PermitApplication.application_Cancelled_status_value ||
                        //obj.external_status_value == PermitApplicationConstants.PermitApplication.application_payment_progress_status_value)
                        //                        {
                        //                            obj.status_description = obj.status_description;
                        //                        }
                        //                        else
                        //                        {
                        //                            obj.status_description = PermitApplicationConstants.PermitApplication.application_in_progress_description;
                        //                        }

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

        #region CreateNewPermitApplication

        //   [AllowAnonymous]
        public override Task<entPermitApplication> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (!string.IsNullOrWhiteSpace(request.StrData1) && !string.IsNullOrWhiteSpace(request.StrData2) && !string.IsNullOrWhiteSpace(request.StrData4) && request.LongData1 > 0 && request.LongData2 > 0)
                {
                    blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                    lblPermitApplication.CreateNewPermitApplication();
                    lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                    lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                    lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                    lbusPermitApplication.idoBase.permit_category_value = request.StrData4;

                    if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                    {
                        lbusPermitApplication.idoBase.applied_for_employer_id = request.LongData1;
                    }
                    if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                    {
                        lbusPermitApplication.idoBase.applied_for_embassy_id = request.LongData1;
                    }
                    if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                    {
                        lbusPermitApplication.idoBase.applied_for_institution_id = request.LongData1;
                    }
                    if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                    {
                        lbusPermitApplication.idoBase.applied_for_employer_id = request.LongData1;
                    }

                    lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;

                    lbusPermitApplication.ibusWorkPermitApplication.idoBase.application_type_questioner_value = request.ApplicationTypeQuestioner;
                    lbusPermitApplication.ibusWorkPermitApplication.idoBase.applicant_employed_with_organiaztion_questioner_value = request.ApplicantEmployedWithOrganiaztionQuestioner;
                    lbusPermitApplication.ibusWorkPermitApplication.idoBase.applying_period_value = request.ApplyingPeriod;
                    lbusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value = request.IndustryTypeQuestioner;

                    lbusPermitApplication.ibusWorkPermitApplication.idoBase.applicant_type_questioner_value = request.ApplicantTypeQuestioner;
                    lbusPermitApplication.idoBase.is_appeal_submit_validation_required = "Y";

                    lblPermitApplication.CreateNewPermitApplicationBasedonQuestionaries();
                    //lblPermitApplication.LoadEmployeeContractBenefitDetail();
                    lblPermitApplication.iDLBase.UpdateConfigValueDescription();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region SavePermitApplicationBasedOnStepNumber

        //   [AllowAnonymous]
        public override Task<entPermitApplication> SavePermitApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                //blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                //lblPermitApplication.SaveWorkPermitApplicationBasedOnStepNumber();

                blWorkPermitApplication lblWorkPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lblWorkPermitApplication.SaveWorkPermitApplication();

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

        #region WorkPermitApplication

        #region WorkPermitApplicationLocalPersonAndPositionDetail

        #region CreateNewWorkPermitApplicationLocalPersonAndPositionDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationLocalPersonAndPositionDetail> CreateNewWorkPermitApplicationLocalPersonAndPositionDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationLocalPersonAndPositionDetail lbusWorkPermitApplicationLocalPersonAndPositionDetail = new busWorkPermitApplicationLocalPersonAndPositionDetail();
            return Task.FromResult(lbusWorkPermitApplicationLocalPersonAndPositionDetail.GetProto());
        }

        #endregion

        #region DeleteWorkPermitApplicationLocalPersonAndPositionDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationLocalPersonAndPositionDetailList> DeleteWorkPermitApplicationLocalPersonAndPositionDetail(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationLocalPersonAndPositionDetail lbusWorkPermitApplicationLocalPersonAndPositionDetail = new busWorkPermitApplicationLocalPersonAndPositionDetail();
            List<busWorkPermitApplicationLocalPersonAndPositionDetail> lstbusWorkPermitApplicationLocalPersonAndPositionDetail = new List<busWorkPermitApplicationLocalPersonAndPositionDetail>();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase.work_permit_application_local_person_detail_id = aentLongData.Data;
                    blWorkPermitApplicationLocalPersonAndPositionDetail lblWorkPermitApplicationLocalPersonAndPositionDetail = new blWorkPermitApplicationLocalPersonAndPositionDetail(lbusWorkPermitApplicationLocalPersonAndPositionDetail);
                    lstbusWorkPermitApplicationLocalPersonAndPositionDetail = lblWorkPermitApplicationLocalPersonAndPositionDetail.DeleteWorkPermitApplicationLocalPersonAndPositionDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationLocalPersonAndPositionDetail.GetProto(lstbusWorkPermitApplicationLocalPersonAndPositionDetail));
        }

        #endregion

        #region Delete LocalPersonAndPositionDetail Document 

        public override Task<entWorkPermitApplicationDocuments> DeleteLocalPersonAndPositionDetailDocument(entLongData aentLongData, ServerCallContext context)
        {

            busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                if (aentLongData.Data > 0)
                {
                    busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
                    lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id = aentLongData.Data;
                    blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                    lblWorkPermitApplicationDocumentsDetail.OpenWorkPermitAppDocumentDetail();
                    lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentFile();
                    lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentDetail();
                    lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id = lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id;
                    blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(lbusWorkPermitApplicationDocuments);
                    lblWorkPermitApplicationDocuments.Open();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationDocuments.GetProto());
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPositionAdvertisementDetail

        #region CreateNewWorkPermitApplicationPositionAdvertisementDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPositionAdvertisementDetail> CreateNewWorkPermitApplicationPositionAdvertisementDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPositionAdvertisementDetail lbusWorkPermitApplicationPositionAdvertisementDetail = new busWorkPermitApplicationPositionAdvertisementDetail();
            try
            {

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPositionAdvertisementDetail.GetProto());
        }

        #endregion

        #region DeleteWorkPermitApplicationPositionAdvertisementDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationPositionAdvertisementDetailList> DeleteWorkPermitApplicationPositionAdvertisementDetail(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPositionAdvertisementDetail lbusWorkPermitApplicationPositionAdvertisementDetail = new busWorkPermitApplicationPositionAdvertisementDetail();
            List<busWorkPermitApplicationPositionAdvertisementDetail> lstbusWorkPermitApplicationPositionAdvertisementDetail = new List<busWorkPermitApplicationPositionAdvertisementDetail>();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPositionAdvertisementDetail.idoBase.work_permit_application_position_advertisement_detail_id = aentLongData.Data;
                    blWorkPermitApplicationPositionAdvertisementDetail lblWorkPermitApplicationPositionAdvertisementDetail = new blWorkPermitApplicationPositionAdvertisementDetail(lbusWorkPermitApplicationPositionAdvertisementDetail);
                    lstbusWorkPermitApplicationPositionAdvertisementDetail = lblWorkPermitApplicationPositionAdvertisementDetail.DeleteWorkPermitApplicationPositionAdvertisementDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPositionAdvertisementDetail.GetProto(lstbusWorkPermitApplicationPositionAdvertisementDetail));
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPreviousEmploymentDetail

        #region CreateNewWorkPermitApplicationPreviousEmploymentDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPersonPreviousEmployment> CreateNewWorkPermitApplicationPreviousEmploymentDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPersonPreviousEmployment lbusWorkPermitApplicationPersonPreviousEmployment = new busWorkPermitApplicationPersonPreviousEmployment();
            try
            {

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPersonPreviousEmployment.GetProto());
        }

        #endregion

        #region DeleteWorkPermitApplicationPreviousEmploymentDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationPersonPreviousEmploymentList> DeleteWorkPermitApplicationPreviousEmploymentDetail(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPersonPreviousEmployment lbusWorkPermitApplicationPersonPreviousEmployment = new busWorkPermitApplicationPersonPreviousEmployment();
            List<busWorkPermitApplicationPersonPreviousEmployment> lstbusWorkPermitApplicationPersonPreviousEmployment = new List<busWorkPermitApplicationPersonPreviousEmployment>();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                if (aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPersonPreviousEmployment.idoBase.work_permit_application_person_previous_employment_id = aentLongData.Data;
                    blWorkPermitApplicationPersonPreviousEmployment lblWorkPermitApplicationPersonPreviousEmployment = new blWorkPermitApplicationPersonPreviousEmployment(lbusWorkPermitApplicationPersonPreviousEmployment);
                    lstbusWorkPermitApplicationPersonPreviousEmployment = lblWorkPermitApplicationPersonPreviousEmployment.DeleteWorkPermitApplicationPreviousEmploymentDetail();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPersonPreviousEmployment.GetProto(lstbusWorkPermitApplicationPersonPreviousEmployment));
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPersonEducationDetail

        #region CreateNewWorkPermitApplicationPersonEducationDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPersonEducationDetails> CreateNewWorkPermitApplicationPersonEducationDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPersonEducationDetails lbusWorkPermitApplicationPersonEducationDetails = new busWorkPermitApplicationPersonEducationDetails();
            try
            {

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPersonEducationDetails.GetProto());
        }

        #endregion

        #region DeleteWorkPermitApplicationPersonEducationDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationPersonEducationDetailsList> DeleteWorkPermitApplicationPersonEducationDetail(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPersonEducationDetails lbusWorkPermitApplicationPersonEducationDetails = new busWorkPermitApplicationPersonEducationDetails();
            List<busWorkPermitApplicationPersonEducationDetails> lstbusWorkPermitApplicationPersonEducationDetails = new List<busWorkPermitApplicationPersonEducationDetails>();
            try
            {

                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                if (aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPersonEducationDetails.idoBase.work_permit_application_person_education_detail_id = aentLongData.Data;
                    blWorkPermitApplicationPersonEducationDetails lblWorkPermitApplicationPersonPersonEducation = new blWorkPermitApplicationPersonEducationDetails(lbusWorkPermitApplicationPersonEducationDetails);
                    lstbusWorkPermitApplicationPersonEducationDetails = lblWorkPermitApplicationPersonPersonEducation.DeleteWorkPermitApplicationPersonEducationDetail();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPersonEducationDetails.GetProto(lstbusWorkPermitApplicationPersonEducationDetails));
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantDependentsDetail

        #region CreateNewWorkPermitApplicationPrimaryApplicantDependentsDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantDependentsDetail> CreateNewWorkPermitApplicationPrimaryApplicantDependentsDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
        }

        #endregion

        #region SaveNewWorkPermitApplicationPrimaryApplicantDependentsDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantDetail> SaveWorkPermitApplicationPrimaryApplicantDependentsDetail(entWorkPermitApplicationPrimaryApplicantDetail aentWorkPermitApplicationPrimaryApplicantDetail, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPrimaryApplicantDetail lbusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationPrimaryApplicantDetail();
            try
            {
                lbusWorkPermitApplicationPrimaryApplicantDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail);
                blWorkPermitApplicationPrimaryApplicantDetail lblWorkPermitApplicationPrimaryApplicantDetail = new blWorkPermitApplicationPrimaryApplicantDetail(lbusWorkPermitApplicationPrimaryApplicantDetail);
                lblWorkPermitApplicationPrimaryApplicantDetail.SaveWorkPermitApplicationPrimaryApplicantDependentsDetail();


            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantDetail.GetProto());
        }

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantDependentsDetail> SaveWorkPermitApplicationDependentsDetail(entWorkPermitApplicationPrimaryApplicantDependentsDetail aentWorkPermitApplicationDependentCharactorDeclarationComment, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetBus(aentWorkPermitApplicationDependentCharactorDeclarationComment);
                blWorkPermitApplicationPrimaryApplicantDependentsDetail lblWorkPermitApplicationPrimaryApplicantDependentsDetail = new blWorkPermitApplicationPrimaryApplicantDependentsDetail(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);
                lblWorkPermitApplicationPrimaryApplicantDependentsDetail.SaveWorkPermitApplicationPrimaryApplicantDependentsDetail();


            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantDependentsDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationPrimaryApplicantDependentsDetailList> DeleteWorkPermitApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
            List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new List<busWorkPermitApplicationPrimaryApplicantDependentsDetail>();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id = aentLongData.Data;
                    blWorkPermitApplicationPrimaryApplicantDependentsDetail lblWorkPermitApplicationPrimaryApplicantDependentsDetail = new blWorkPermitApplicationPrimaryApplicantDependentsDetail(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);
                    lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail = lblWorkPermitApplicationPrimaryApplicantDependentsDetail.DeleteWorkPermitApplicationPrimaryApplicantDependentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetProto(lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail));
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        #region CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail> CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();
            try
            {
                lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.CountryId = MasterConstants.nationality_id;
                lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress.CountryId = MasterConstants.nationality_id;
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.GetProto());
        }

        #endregion

        #region SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail> SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail> lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail>();
            try
            {
                if (aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail != null)
                {
                    lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail);
                    //lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.work_permit_application_primary_applicant_spouse_residential_detail_id = aentLongData.Data;
                    blWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lblWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new blWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail);
                    lblWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.GetProto());
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList> DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();
            List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail> lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail>();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.work_permit_application_primary_applicant_spouse_residential_detail_id = aentLongData.Data;
                    blWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lblWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new blWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail);
                    lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = lblWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.GetProto(lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail));
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        #region CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail> CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail();
            try
            {

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.GetProto());
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList> DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail();
            List<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail> lstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new List<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail>();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.idoBase.work_permit_application_primary_applicant_criminal_offence_detail_id = aentLongData.Data;
                    blWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail lblWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new blWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail(lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);
                    lstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = lblWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.GetProto(lstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail));
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantPreviousVisitDetail

        #region CreateNewWorkPermitApplicationPrimaryApplicantPreviousVisitDetail

        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantPreviousVisitDetail> CreateNewWorkPermitApplicationPrimaryApplicantPreviousVisitDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = new busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail();
            try
            {

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.GetProto());
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetail

        //   [AllowAnonymous]

        public override Task<entWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList> DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetail(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = new busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail();
            List<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail> lstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = new List<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail>();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.idoBase.work_permit_application_primary_applicant_previous_visit_detail_id = aentLongData.Data;
                    lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blWorkPermitApplicationPrimaryApplicantPreviousVisitDetail lblWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = new blWorkPermitApplicationPrimaryApplicantPreviousVisitDetail(lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail);
                    lstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = lblWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.GetProto(lstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail));
        }

        #endregion

        #endregion

        #region Employer Person Employed Position Detail

        #region DeleteEmployerPersonEmployedPositionDetail

        //   [AllowAnonymous]

        public override Task<entEmployerPersonEmployedPositionDetailList> DeleteEmployerPersonEmployedPositionDetail(entLongData aentLongData, ServerCallContext context)
        {
            busEmployerPersonEmployedPositionDetails lbusEmployerPersonEmployedPositionDetails = new busEmployerPersonEmployedPositionDetails();
            List<busEmployerPersonEmployedPositionDetails> lstbusEmployerPersonEmployedPositionDetails = new List<busEmployerPersonEmployedPositionDetails>();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusEmployerPersonEmployedPositionDetails.idoBase.employer_person_employed_position_detail_id = aentLongData.Data;
                    lbusEmployerPersonEmployedPositionDetails.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blEmployerPersonEmployedPositionDetail lblEmployerPersonEmployedPositionDetail = new blEmployerPersonEmployedPositionDetail(lbusEmployerPersonEmployedPositionDetails);
                    lstbusEmployerPersonEmployedPositionDetails = lblEmployerPersonEmployedPositionDetail.DeleteEmployerPersonEmployedPositionDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerPersonEmployedPositionDetails.GetProto(lstbusEmployerPersonEmployedPositionDetails));
        }

        #endregion

        #endregion



        #endregion

        #endregion

        #region Load Method
        //   [AllowAnonymous]
        public override Task<entDDLData> LoadDiclaimerDocumentsList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lentDDLData = lblPermitApplication.LoadDiclaimerDocumentsList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }



        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationDocumentsList> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = new entWorkPermitApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                //long Primary_Applicant_Id = lblPermitApplication.GetPrimaryApplicantId();
                lentWorkPermitApplicationDocumentsList = lblPermitApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentWorkPermitApplicationDocumentsList);
        }
        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationQuestionsList> LoadQuestionsBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entWorkPermitApplicationQuestionsList lentWorkPermitApplicationQuestionsList = new entWorkPermitApplicationQuestionsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lentWorkPermitApplicationQuestionsList = lblPermitApplication.LoadQuestionsBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentWorkPermitApplicationQuestionsList);
        }
        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationCharactorDeclarationList> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entWorkPermitApplicationCharactorDeclarationList lentWorkPermitApplicationCharactorDeclarationList = new entWorkPermitApplicationCharactorDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lentWorkPermitApplicationCharactorDeclarationList = lblPermitApplication.LoadCharactorDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentWorkPermitApplicationCharactorDeclarationList);
        }
        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationDeclarationList> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entWorkPermitApplicationDeclarationList lentWorkPermitApplicationDeclarationList = new entWorkPermitApplicationDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lentWorkPermitApplicationDeclarationList = lblPermitApplication.LoadApplicationDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentWorkPermitApplicationDeclarationList);
        }

        #endregion

        #region Save Method

        //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveQuestionspermitApplication(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lblPermitApplication.SaveQuestionspermitApplication();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveCharactorDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lblPermitApplication.SaveCharactorDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveApplicationDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lblPermitApplication.SaveApplicationDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }


        #endregion

        #region UploadDocumentusingReferenceType
        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationDocuments> UploadDocumentusingReferenceType(entWorkPermitApplicationDocuments request, ServerCallContext context)
        {
            busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusWorkPermitApplicationDocuments.GetBus(request);
                lbusWorkPermitApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(lbusWorkPermitApplicationDocuments);
                lblWorkPermitApplicationDocuments.UploadDocumentusingReferenceType();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationDocuments.GetProto());
        }



        #endregion

        #region DeleteApplicationDocument 

        public override Task<entWorkPermitApplicationDocumentsList> DeleteApplicationDocument(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
            entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = new entWorkPermitApplicationDocumentsList();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusWorkPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();
                lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id = aentLongData.Data;
                blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                lblWorkPermitApplicationDocumentsDetail.OpenWorkPermitAppDocumentDetail();
                lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentFile();
                lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentDetail();
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                long Primary_Applicant_Id = lblWorkPermitApplicationDocumentsDetail.GetPrimaryApplicantId();
                //lbusPermitApplication.ibusWorkPermitApplication = LoadWorkPermitApllication(Primary_Applicant_Id);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(new busPermitApplication());
                lentWorkPermitApplicationDocumentsList = lblPermitApplication.LoadDocumentBasedonReferenceType(Primary_Applicant_Id);

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentWorkPermitApplicationDocumentsList);

        }

        #endregion

        #region Delete ApplicationDocument Parameter Based

        public override Task<entWorkPermitApplicationDocumentsList> DeleteApplicationDocumentBasedOnParameter(entDocumentDelete aentDocumentDelete, ServerCallContext context)
        {
            busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
            entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = new entWorkPermitApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusWorkPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();

                if (aentDocumentDelete.DocmentDetailId > 0)
                {
                    lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id = aentDocumentDelete.DocmentDetailId;
                    blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                    lblWorkPermitApplicationDocumentsDetail.OpenWorkPermitAppDocumentDetail();
                    lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentFile();
                    lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentDetail();
                    blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                    lbusPermitApplication = lblPermitApplication.loadPermitApplicationByWorkPermitApplicationId(aentDocumentDelete.WorkPermitApplicationId);
                    blWorkPermitApplication llblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);

                    if (aentDocumentDelete.WorkPermitApplicationId > 0 && aentDocumentDelete.SourceId > 0 && aentDocumentDelete.SourceValue != null)
                    {
                        if (!string.IsNullOrWhiteSpace(aentDocumentDelete.DateOfBirth))
                        {
                            lbusPermitApplication.idoBase.ReferenceDOB = Convert.ToDateTime(aentDocumentDelete.DateOfBirth);
                        }
                        else
                        {
                            lbusPermitApplication.idoBase.ReferenceDOB = null;
                        }
                        lentWorkPermitApplicationDocumentsList = llblPermitApplication.LoadDocumentBasedonReferenceTypeAfterDelete(aentDocumentDelete.WorkPermitApplicationId, aentDocumentDelete.SourceId, aentDocumentDelete.SourceValue);
                    }
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentWorkPermitApplicationDocumentsList);
        }

        #endregion

        #region CreateNewPermitApplication

        //   [AllowAnonymous]
        public override Task<entPermitApplication> CreateNewPermitApplicationBasedonQuestionaries(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (!string.IsNullOrWhiteSpace(request.ApplicationTypeQuestioner) && !string.IsNullOrWhiteSpace(request.ApplicantEmployedWithOrganiaztionQuestioner) && !string.IsNullOrWhiteSpace(request.ApplyingPeriod) && !string.IsNullOrWhiteSpace(request.IndustryTypeQuestioner) && !string.IsNullOrWhiteSpace(request.ApplicantTypeQuestioner))
                {
                    //lbusPermitApplication.idoBase.applicant_type_questioner = request.ApplicationTypeQuestioner;
                    //lbusPermitApplication.idoBase.applicant_employed_with_organiaztion_questioner = request.ApplicantEmployedWithOrganiaztionQuestioner;
                    //lbusPermitApplication.idoBase.applying_period = request.ApplyingPeriod;
                    //lbusPermitApplication.idoBase.industry_type_questioner = request.IndustryTypeQuestioner;
                    //lbusPermitApplication.idoBase.applicant_type_questioner = request.ApplicantTypeQuestioner;
                    blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                    lblPermitApplication.CreateNewPermitApplicationBasedonQuestionaries();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region Print Permit

        //   [AllowAnonymous]
        public override Task<entByteData> PrintAppliedPermitApplication(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPermitApplication();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Print Permit

        //   [AllowAnonymous]
        public override Task<entByteData> PrintCharacterDeclaration(entPermitApplication request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                byte[] larray = lblPermitApplication.PrintCharacterDeclaration();
                lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());

                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        //   [AllowAnonymous]
        public override Task<entPermitApplication> OpenPermitApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blWorkPermitApplication lblWorkPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                    lblWorkPermitApplication.LoadPermitApplicationandChilds();
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.CalculateTATFromaWorkFlow();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        //   [AllowAnonymous]
        public override Task<entPermitApplication> SubmitPermitApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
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
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        //   [AllowAnonymous]
        public override Task<entPermitApplication> LoadPermitApplicationforPreview(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blWorkPermitApplication lblWorkPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                    lblWorkPermitApplication.LoadPermitApplicationforPreview();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #region OnHold Stage Function

        #region Load Reason for on hold
        //   [AllowAnonymous]
        public override Task<entPermitApplicationRecommendation> LoadReasonForOnHold(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lbusPermitApplicationRecommendation = lblPermitApplication.LoadReasonForOnHold();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendation.GetProto());
        }
        #endregion

        #region Save Customer Response

        //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveCustomerResponse(entPermitApplicationRecommendation request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();

            try
            {
                lbusPermitApplicationRecommendation.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                lbusPermitApplication = lblPermitApplicationRecommendation.SaveCustomerResponse();


                if (lbusPermitApplicationRecommendation.errorMsgList == null || lbusPermitApplicationRecommendation.errorMsgList.Count == 0)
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

        #region View Customer Response

        //   [AllowAnonymous]
        public override Task<entPermitApplicationRecommendation> ViewCustomerResponses(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = request.Data;
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lbusPermitApplicationRecommendation = lblPermitApplication.ViewCustomerResponses();

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendation.GetProto());
        }

        #endregion

        #endregion

        #region Print Permit & Rejection Letter

        //   [AllowAnonymous]
        public override Task<entByteData> PrintPermitLetter(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPermitLetter();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        //   [AllowAnonymous]
        public override Task<entByteData> PrintRejectionLetter(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintRejectionLetter();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        #endregion

        #region Dependent Load Method

        #region Load Dependent Based on Applicant Id
        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantDependentsDetailList> LoadDependentListByApplicantID(entLongData request, ServerCallContext context)
        {
            entWorkPermitApplicationPrimaryApplicantDependentsDetailList lentWorkPermitApplicationPrimaryApplicantDependentsDetailList = new entWorkPermitApplicationPrimaryApplicantDependentsDetailList();
            try
            {
                busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
                lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_detail_id = request.Data;

                blWorkPermitApplicationPrimaryApplicantDependentsDetail lblWorkPermitApplicationPrimaryApplicantDependentsDetail = new blWorkPermitApplicationPrimaryApplicantDependentsDetail(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);

                lentWorkPermitApplicationPrimaryApplicantDependentsDetailList = lblWorkPermitApplicationPrimaryApplicantDependentsDetail.LoadDependentListByApplicantID();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentWorkPermitApplicationPrimaryApplicantDependentsDetailList);
        }
        #endregion

        #region Load Dependent Information
        //   [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantDependentsDetail> LoadDependentInformation(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();

            lbusPermitApplication.GetBus(request);
            blWorkPermitApplicationPrimaryApplicantDependentsDetail lblWorkPermitApplicationPrimaryApplicantDependentsDetail = new blWorkPermitApplicationPrimaryApplicantDependentsDetail(lbusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail);
            try
            {
                lblWorkPermitApplicationPrimaryApplicantDependentsDetail.LoadDependentInformation(lbusPermitApplication);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lblWorkPermitApplicationPrimaryApplicantDependentsDetail.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
        }
        #endregion

        #endregion

        public override async Task<entPermitApplication> UpdatePermitApplicationAfterPayment(entLongData alngPermitApplicationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (alngPermitApplicationId != null && alngPermitApplicationId.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = alngPermitApplicationId.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();
                    lbusPermitApplication.idoBase.status_value = ApplicationConstants.PermitApplicationConstants.PermitApplication.application_in_progress_status_value;

                    //External Status
                    lbusPermitApplication.idoBase.external_status_value = ApplicationConstants.PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                    lbusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                    lbusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                    lbusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    lbusPermitApplication.idoBase.submitted_date = DateTime.Now;
                    lblPermitApplication.Save();
                    lblPermitApplication.InitiateWorkflow();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #region File Content Load

        //   [AllowAnonymous]
        public override Task<entStringData> FileContentLoad(entLongData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                if (request != null && request.Data > 0)
                {
                    busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
                    blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                    //lentStringData = lblWorkPermitApplicationDocumentsDetail.FileContentLoad(request.Data);
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        //   [AllowAnonymous]
        public override Task<entPermit> OpenPermit(entLongData request, ServerCallContext context)
        {
            busPermit lbusPermit = new busPermit();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermit.idoBase.permit_id = request.Data;
                    blPermit lblPermit = new blPermit(lbusPermit);
                    lblPermit.OpenPermit();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermit.GetProto());
        }
        #region DeletePermitApplicationWithAllChilds
        public override async Task<entPermitApplication> DeletePermitApplicationWithAllChilds(entLongData alngPermitApplicationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (alngPermitApplicationId != null && alngPermitApplicationId.Data > 0)
                {
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusPermitApplication.idoBase.permit_application_id = alngPermitApplicationId.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.DeletePermitApplicationWithAllChilds();
                    DBInfo.iDBInfo.EndTransaction();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region CancelPermitApplication

        public override async Task<entPermitApplication> CancelPermitApplication(entLongData alngPermitApplicationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (alngPermitApplicationId != null && alngPermitApplicationId.Data > 0)
                {
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusPermitApplication.idoBase.permit_application_id = alngPermitApplicationId.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.CancelPermitApplication();
                    DBInfo.iDBInfo.EndTransaction();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region Dependent Validaion

        public override Task<entWorkPermitApplicationPrimaryApplicantDetail> DependentValidation(entLongData3 request, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantDetail lbusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationPrimaryApplicantDetail();
            try
            {

                busPermitApplication lbusPermitApplication = new busPermitApplication();
                if (request.Data1 > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data1;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lbusWorkPermitApplicationPrimaryApplicantDetail = lblPermitApplication.ValidateDependantInfomation();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion

        #region Appplicant Qualification & Experience

        #region CreateWorkPermitApplicationPrimaryApplicantQualification

        [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantQualification> CreateWorkPermitApplicationPrimaryApplicantQualification(Empty request, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantQualification lbusWorkPermitApplicationPrimaryApplicantQualification = new busWorkPermitApplicationPrimaryApplicantQualification();
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantQualification.GetProto());
        }

        #endregion

        #region CreateWorkPermitApplicationPrimaryApplicantExperience

        [AllowAnonymous]
        public override Task<entWorkPermitApplicationPrimaryApplicantExperience> CreateWorkPermitApplicationPrimaryApplicantExperience(Empty request, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantExperience lbusWorkPermitApplicationPrimaryApplicantExperience = new busWorkPermitApplicationPrimaryApplicantExperience();
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantExperience.GetProto());
        }

        #endregion


        #region DeleteWorkPermitApplicationPrimaryApplicantQualification

        public override Task<entWorkPermitApplicationPrimaryApplicantQualificationList> DeleteWorkPermitApplicationPrimaryApplicantQualification(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantQualification lbusWorkPermitApplicationPrimaryApplicantQualification = new busWorkPermitApplicationPrimaryApplicantQualification();
            List<busWorkPermitApplicationPrimaryApplicantQualification> lstbusWorkPermitApplicationPrimaryApplicantQualification = new List<busWorkPermitApplicationPrimaryApplicantQualification>();
            try
            {

                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                if (aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPrimaryApplicantQualification.idoBase.work_permit_application_primary_applicant_qualification_id = aentLongData.Data;
                    blWorkPermitApplicationPrimaryApplicantQualification lblWorkPermitApplicationPrimaryApplicantQualification = new blWorkPermitApplicationPrimaryApplicantQualification(lbusWorkPermitApplicationPrimaryApplicantQualification);
                    lstbusWorkPermitApplicationPrimaryApplicantQualification = lblWorkPermitApplicationPrimaryApplicantQualification.DeleteWorkPermitApplicationPrimaryApplicantQualification();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantQualification.GetProto(lstbusWorkPermitApplicationPrimaryApplicantQualification));
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantExperience
        public override Task<entWorkPermitApplicationPrimaryApplicantExperienceList> DeleteWorkPermitApplicationPrimaryApplicantExperience(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPrimaryApplicantExperience lbusWorkPermitApplicationPrimaryApplicantExperience = new busWorkPermitApplicationPrimaryApplicantExperience();
            List<busWorkPermitApplicationPrimaryApplicantExperience> lstbusWorkPermitApplicationPrimaryApplicantExperience = new List<busWorkPermitApplicationPrimaryApplicantExperience>();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                if (aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPrimaryApplicantExperience.idoBase.work_permit_application_primary_applicant_experience_id = aentLongData.Data;
                    blWorkPermitApplicationPrimaryApplicantExperience lblWorkPermitApplicationPrimaryApplicantExperience = new blWorkPermitApplicationPrimaryApplicantExperience(lbusWorkPermitApplicationPrimaryApplicantExperience);
                    lstbusWorkPermitApplicationPrimaryApplicantExperience = lblWorkPermitApplicationPrimaryApplicantExperience.DeleteWorkPermitApplicationPrimaryApplicantExperience();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantExperience.GetProto(lstbusWorkPermitApplicationPrimaryApplicantExperience));
        }
        #endregion


        #endregion

        #region Required Qualification & Experience


        #region DeleteWorkPermitApplicationRequiredQualification

        public override Task<entWorkPermitApplicationPrimaryApplicantQualificationList> DeleteWorkPermitApplicationRequiredQualification(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationPrimaryApplicantQualification lbusWorkPermitApplicationPrimaryApplicantQualification = new busWorkPermitApplicationPrimaryApplicantQualification();
            List<busWorkPermitApplicationPrimaryApplicantQualification> lstbusWorkPermitApplicationPrimaryApplicantQualification = new List<busWorkPermitApplicationPrimaryApplicantQualification>();
            try
            {

                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                if (aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPrimaryApplicantQualification.idoBase.work_permit_application_primary_applicant_qualification_id = aentLongData.Data;
                    blWorkPermitApplicationPrimaryApplicantQualification lblWorkPermitApplicationPrimaryApplicantQualification = new blWorkPermitApplicationPrimaryApplicantQualification(lbusWorkPermitApplicationPrimaryApplicantQualification);
                    lstbusWorkPermitApplicationPrimaryApplicantQualification = lblWorkPermitApplicationPrimaryApplicantQualification.DeleteWorkPermitApplicationRequiredQualification();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantQualification.GetProto(lstbusWorkPermitApplicationPrimaryApplicantQualification));
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantExperience
        public override Task<entWorkPermitApplicationPrimaryApplicantExperienceList> DeleteWorkPermitApplicationRequiredExperience(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            busWorkPermitApplicationPrimaryApplicantExperience lbusWorkPermitApplicationPrimaryApplicantExperience = new busWorkPermitApplicationPrimaryApplicantExperience();
            List<busWorkPermitApplicationPrimaryApplicantExperience> lstbusWorkPermitApplicationPrimaryApplicantExperience = new List<busWorkPermitApplicationPrimaryApplicantExperience>();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                if (aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationPrimaryApplicantExperience.idoBase.work_permit_application_primary_applicant_experience_id = aentLongData.Data;
                    blWorkPermitApplicationPrimaryApplicantExperience lblWorkPermitApplicationPrimaryApplicantExperience = new blWorkPermitApplicationPrimaryApplicantExperience(lbusWorkPermitApplicationPrimaryApplicantExperience);
                    lstbusWorkPermitApplicationPrimaryApplicantExperience = lblWorkPermitApplicationPrimaryApplicantExperience.DeleteWorkPermitApplicationRequiredExperience();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantExperience.GetProto(lstbusWorkPermitApplicationPrimaryApplicantExperience));
        }
        #endregion

        #endregion

        #region UpdatePermitApplicationWhenClickingMakePayment

        public override Task<entPermitApplication> UpdatePermitApplicationWhenClickingMakePayment(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.UpdatePermitApplicationWhenClickingMakePayment();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion


        #region Additional Info and Document

        #region Additional Information & Document

        public override Task<entPermitApplication> SaveAdditionalInfoandDocument(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busWorkPermitApplication lbusWorkPermitApplication = new busWorkPermitApplication();

            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();

                blWorkPermitApplication lblWorkPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lblWorkPermitApplication.SaveAdditionalInfoandDocument();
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

        #region DeleteApplicationAdditonalInfoDocument 

        public override Task<entWorkPermitApplicationDocuments> DeleteApplicationAdditonalInfoDocument(entLongData aentLongData, ServerCallContext context)
        {
            busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
            busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                busWorkPermitApplication lbusWorkPermitApplication = new busWorkPermitApplication();
                lbusWorkPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();
                lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id = aentLongData.Data;
                blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                lblWorkPermitApplicationDocumentsDetail.OpenWorkPermitAppDocumentDetail();
                lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id = lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id;
                lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentFile();
                lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentDetail();
                blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(lbusWorkPermitApplicationDocuments);
                if (lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id > 0)
                {
                    lblWorkPermitApplicationDocuments.OpenWorkPermitAppDocuments();
                    lblWorkPermitApplicationDocuments.LoadDocumentDetailBasedobDocumentId();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationDocuments.GetProto());

        }

        #endregion

        public override Task<entWorkPermitApplicationEmployeeContractDetail> LoadContratcBenifitDetail(entWorkPermitApplicationEmployeeContractDetail aentWorkPermitApplicationEmployeeContractDetail, ServerCallContext context)
        {
            busWorkPermitApplicationEmployeeContractDetail lbusWorkPermitApplicationEmployeeContractDetail = new busWorkPermitApplicationEmployeeContractDetail();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusWorkPermitApplicationEmployeeContractDetail.GetBus(aentWorkPermitApplicationEmployeeContractDetail);
                blWorkPermitApplicationEmployeeContractDetail lblWorkPermitApplicationEmployeeContractDetail = new blWorkPermitApplicationEmployeeContractDetail(lbusWorkPermitApplicationEmployeeContractDetail);
                lblWorkPermitApplicationEmployeeContractDetail.LoadContractBenifitDetail();

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationEmployeeContractDetail.GetProto());

        }

        #endregion

        #region WorkPermitApplicationGroup

        #region CreateWorkPermitApplicationGroup

        public override Task<entWorkPermitApplicationGroup> CreateWorkPermitApplicationGroup(Empty request, ServerCallContext context)
        {
            busWorkPermitApplicationGroup lbusWorkPermitApplicationGroup = new busWorkPermitApplicationGroup();
            try
            {
                lbusWorkPermitApplicationGroup = new busWorkPermitApplicationGroup();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationGroup.GetProto());
        }

        #endregion

        #region OpenWorkPermitApplicationGroup

        public override Task<entWorkPermitApplicationGroup> OpenWorkPermitApplicationGroup(entStringData request, ServerCallContext context)
        {
            busWorkPermitApplicationGroup lbusWorkPermitApplicationGroup = new busWorkPermitApplicationGroup();
            try
            {
                if (request.Data != null)
                {
                    lbusWorkPermitApplicationGroup.idoBase.group_ref_no = request.Data;
                    blWorkPermitApplicationGroup lblWorkPermitApplicationGroup = new blWorkPermitApplicationGroup(lbusWorkPermitApplicationGroup);
                    lblWorkPermitApplicationGroup.LoadWorkPermitApplicationGroup();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationGroup.GetProto());
        }

        #endregion

        #region SaveWorkPermitApplicationGroup

        public override Task<entWorkPermitApplicationGroup> SaveWorkPermitApplicationGroup(entWorkPermitApplicationGroup request, ServerCallContext context)
        {
            busWorkPermitApplicationGroup lbusWorkPermitApplicationGroup = new busWorkPermitApplicationGroup();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusWorkPermitApplicationGroup.GetBus(request);
                blWorkPermitApplicationGroup lblWorkPermitApplicationGroup = new blWorkPermitApplicationGroup(lbusWorkPermitApplicationGroup);
                lblWorkPermitApplicationGroup.SaveWorkPermitApplicationGroup();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationGroup.GetProto());
        }

        #endregion

        #endregion

        #region Approved on Condition Stage Function

        #region Load Reason for Conditional Approval
        //   [AllowAnonymous]
        public override Task<entPermitApplicationRecommendation> LoadReasonForConditionalApproval(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lbusPermitApplicationRecommendation = lblPermitApplication.LoadReasonForConditionalApproval();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendation.GetProto());
        }
        #endregion

        #region Save Customer Response

        //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveCustomerResponseForConditionalApproval(entPermitApplicationRecommendation request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();

            try
            {
                lbusPermitApplicationRecommendation.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                lbusPermitApplication = lblPermitApplicationRecommendation.SaveCustomerResponseForConditionalApproval();


                if (lbusPermitApplicationRecommendation.errorMsgList == null || lbusPermitApplicationRecommendation.errorMsgList.Count == 0)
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

        #region View Customer Response

        //   [AllowAnonymous]
        public override Task<entPermitApplicationRecommendation> ViewCustomerResponsesForConditionalApproval(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = request.Data;
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lbusPermitApplicationRecommendation = lblPermitApplication.ViewCustomerResponsesForConditionalApproval();

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendation.GetProto());
        }

        #endregion

        #endregion

    }
}
