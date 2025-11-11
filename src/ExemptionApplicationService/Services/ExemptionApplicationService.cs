using ApplicationObjects;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.VisualBasic;
using System;
using Google.Protobuf;
using ExternalBusinessLogics;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationEntity;
using ApplicationConstants;
using CommonEntity;
using ApplicationObjects.Permit_Application;
using Galaxy.SecurityServices;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Galaxy.SecurityServices;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Galaxy.DBUtility;
using Galaxy.Common;
using Azure.Core;



namespace ExemptionApplicationService
{
    [Authorize]
    public class ExemptionApplicationService : PermitApplicationEntityService.ExemptionApplicationService.ExemptionApplicationServiceBase
    {
        public ExemptionApplicationService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Common

        #region GetExemptionApplicationInitialData
        public override Task<entDDLData> GetExemptionApplicationInitialData(Empty request, ServerCallContext context)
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
                    + "," + PermitApplicationConstants.PermitApplication.permit_type_id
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
                     + "," + PermitApplicationConstants.PermitApplication.Type_Of_Business_id
                     + "," + PermitApplicationConstants.PermitApplication.Nature_Of_Business_id
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Maritl_Status_Spouse
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Relationship_To_Applicant
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.third_party_assistance
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.current_valid_permit_types
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Gazette_types
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_iTaukei_types;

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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Type_of_Industry_Organization", PermitApplicationConstants.PermitApplication.Type_of_Industry_Organization_id, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Benifit", PermitApplicationConstants.PermitApplication.Benifit_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Business_Type", PermitApplicationConstants.PermitApplication.Type_Of_Business_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Nature_Business", PermitApplicationConstants.PermitApplication.Nature_Of_Business_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExternalApplicationStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMaritalStatusExemptionSpouse", PermitApplicationConstants.PermitApplication.ExternalApplication.Maritl_Status_Spouse, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForExemption("DDLTypeOfExemption", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExemptionCitizenshipStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExemptionRelationToApplicant", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Relationship_To_Applicant, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAssistanceToCompleteThisForm", PermitApplicationConstants.PermitApplication.ExternalApplication.third_party_assistance, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCurrentvalidPermitTypes", PermitApplicationConstants.PermitApplication.ExternalApplication.current_valid_permit_types, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExemptionGaztteTypes", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Gazette_types, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExemptioniTaukeiTypes", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_iTaukei_types, lentconfigValueList);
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

        [AllowAnonymous]
        public override Task<entExemptionApplicationSearch> CreateNewExemptionApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            busExemptionApplicationSearch lbusPermitApplicationSearch = new busExemptionApplicationSearch();
            try
            {

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationSearch.GetProto());
        }

        #endregion

        #region SearchPermitApplication

        [AllowAnonymous]
        public override Task<entExemptionApplicationSearchResult> SearchExemptionApplication(entExemptionApplicationSearch aentExemptionApplicationSearch, ServerCallContext aServerCallContext)
        {
            entExemptionApplicationSearchResult lentExemptionApplicationSearchResult = new entExemptionApplicationSearchResult();
            try
            {
                busExemptionApplicationSearch lbusExemptionApplicationSearch = new busExemptionApplicationSearch();
                lbusExemptionApplicationSearch.GetBus(aentExemptionApplicationSearch);

                busExemptionApplicationSearchSet lbusExemptionApplicationSearchSet = new busExemptionApplicationSearchSet();
                busSearchResultSet<busExemptionApplicationSearchSet> result = new busSearchResultSet<busExemptionApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusExemptionApplicationSearch.isortcolumn))
                {
                    lbusExemptionApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusExemptionApplicationSearch.Ascending = false;
                }
                lbusExemptionApplicationSearch.Ascending = false;
                result = blBase.SearchResultSetByPage<busExemptionApplicationSearchSet, busExemptionApplicationSearch>(lbusExemptionApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentExemptionApplicationSearchResult.PlstentExemptionApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentExemptionApplicationSearchResult.TotalCount = result.TotalCount;
                    lentExemptionApplicationSearchResult.PageNumber = result.PageNumber;
                    lentExemptionApplicationSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentExemptionApplicationSearchResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #region CreateNewPermitApplication

        public override Task<entPermitApplication> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lblExemptionApplication.CreateNewExemptionApplication();
                lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                lbusPermitApplication.idoBase.permit_category_value = "EXPTY";
                lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;
                lbusPermitApplication.idoBase.applied_for_employer_id = request.LongData1;
                lbusPermitApplication.idoBase.permit_type_value = request.StrData4;
                lbusPermitApplication.idoBase.exisiting_permit_number = request.StrData5;
                lbusPermitApplication.idoBase.external_status_value = "PENSU";
                lbusPermitApplication.idoBase.status_value = "PENSU";
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_under_18 = request.StrData6;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_child_or_stepchild_of_fiji_citizen = request.StrData7;
                lbusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value = request.StrData8;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_dual_citizenship = request.StrData9;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_direct_descendant = request.StrData10;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_itaukei_person = request.StrData11;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_registered_in_vkb = request.StrData12;
                lbusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.types_of_gazette_value = request.StrData13;
                blExemptionApplicationPrimaryApplicantDetail lblExemptionApplicationPrimaryApplicantDetail = new blExemptionApplicationPrimaryApplicantDetail(lbusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail);
                lblExemptionApplicationPrimaryApplicantDetail.iDLBase.UpdateConfigValueDescription();
                lblExemptionApplication.iDLBase.UpdateConfigValueDescription();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region SaveExemptionApplicationBasedOnStepNumber


        public override Task<entPermitApplication> SaveExemptionApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
        {
            
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();             
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lblExemptionApplication.SaveExemptionApplication();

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

        #region ExemptionApplicationPrimaryApplicantParentDetails
        public override Task<entExemptionApplicationParentsDetailsInFiji> CreateExemptionApplicationParentsDetailsInFiji(Empty request, ServerCallContext context)
        {
            busExemptionApplicationParentsDetailsInFiji lbusExemptionApplicationParentsDetailsInFiji = new busExemptionApplicationParentsDetailsInFiji();
            try
            {
                lbusExemptionApplicationParentsDetailsInFiji = new busExemptionApplicationParentsDetailsInFiji();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationParentsDetailsInFiji.GetProto());
        }

        public override Task<entExemptionApplicationParentsDetailsInFijiList> SaveExemptionApplicationParentsDetailsInFiji(entExemptionApplicationParentsDetailsInFiji request, ServerCallContext context)
        {
            List<busExemptionApplicationParentsDetailsInFiji> lstbusExemptionApplicationParentsDetailsInFiji = new List<busExemptionApplicationParentsDetailsInFiji>();
            busExemptionApplicationParentsDetailsInFiji lbusExemptionApplicationParentsDetailsInFiji = new busExemptionApplicationParentsDetailsInFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusExemptionApplicationParentsDetailsInFiji.GetBus(request);
                blExemptionApplicationParentsDetailsInFiji lblExemptionApplicationParentsDetailsInFiji = new blExemptionApplicationParentsDetailsInFiji(lbusExemptionApplicationParentsDetailsInFiji);
                lstbusExemptionApplicationParentsDetailsInFiji = lblExemptionApplicationParentsDetailsInFiji.SaveExemptionApplicationParentsDetailsInFiji();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationParentsDetailsInFiji.GetProto(lstbusExemptionApplicationParentsDetailsInFiji, lbusExemptionApplicationParentsDetailsInFiji));
        }

        public override Task<entExemptionApplicationParentsDetailsInFiji> OpenExemptionApplicationParentsDetailsInFiji(entLongData request, ServerCallContext context)
        {
            busExemptionApplicationParentsDetailsInFiji lbusExemptionApplicationParentsDetailsInFiji = new busExemptionApplicationParentsDetailsInFiji();
            try
            {
                if (request.Data > 0)
                {
                    lbusExemptionApplicationParentsDetailsInFiji.idoBase.exemption_application_parents_details_in_fiji_id = request.Data;
                    blExemptionApplicationParentsDetailsInFiji lblExemptionApplicationParentsDetailsInFiji = new blExemptionApplicationParentsDetailsInFiji(lbusExemptionApplicationParentsDetailsInFiji);
                    lblExemptionApplicationParentsDetailsInFiji.OpenExemptionApplicationParentsDetailsInFiji();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationParentsDetailsInFiji.GetProto());
        }

        public override Task<entExemptionApplicationParentsDetailsInFijiList> DeleteExemptionApplicationParentsDetailsInFiji(entLongData request, ServerCallContext context)
        {
            List<busExemptionApplicationParentsDetailsInFiji> lstbusExemptionApplicationParentsDetailsInFiji = new List<busExemptionApplicationParentsDetailsInFiji>();
            busExemptionApplicationParentsDetailsInFiji lbusExemptionApplicationParentsDetailsInFiji = new busExemptionApplicationParentsDetailsInFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusExemptionApplicationParentsDetailsInFiji.idoBase.exemption_application_parents_details_in_fiji_id = request.Data;
                    blExemptionApplicationParentsDetailsInFiji lblExemptionApplicationParentsDetailsInFiji = new blExemptionApplicationParentsDetailsInFiji(lbusExemptionApplicationParentsDetailsInFiji);
                    lstbusExemptionApplicationParentsDetailsInFiji = lblExemptionApplicationParentsDetailsInFiji.DeleteExemptionApplicationParentsDetailsInFiji();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationParentsDetailsInFiji.GetProto(lstbusExemptionApplicationParentsDetailsInFiji, lbusExemptionApplicationParentsDetailsInFiji));
        }

        #endregion

        #region ExemptionApplicationPrimaryApplicantGuardianDetails
        public override Task<entExemptionApplicationGuardianDetailsInFiji> CreateExemptionApplicationGuardianDetailsInFiji(Empty request, ServerCallContext context)
        {
            busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            try
            {
                lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationGuardianDetailsInFiji.GetProto());
        }

        public override Task<entExemptionApplicationGuardianDetailsInFiji> SaveExemptionApplicationGuardianDetailsInFiji(entExemptionApplicationGuardianDetailsInFiji request, ServerCallContext context)
        {
            busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusExemptionApplicationGuardianDetailsInFiji.GetBus(request);
                blExemptionApplicationGuardianDetailsInFiji lblExemptionApplicationGuardianDetailsInFiji = new blExemptionApplicationGuardianDetailsInFiji(lbusExemptionApplicationGuardianDetailsInFiji);
                lblExemptionApplicationGuardianDetailsInFiji.SaveExemptionApplicationGuardianDetailsInFiji();


            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationGuardianDetailsInFiji.GetProto());
        }

        public override Task<entExemptionApplicationGuardianDetailsInFiji> OpenExemptionApplicationGuardianDetailsInFiji(entLongData request, ServerCallContext context)
        {
            busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            try
            {
                if (request.Data > 0)
                {
                    lbusExemptionApplicationGuardianDetailsInFiji.idoBase.exemption_application_guardian_details_in_fiji_id = request.Data;
                    blExemptionApplicationGuardianDetailsInFiji lblExemptionApplicationGuardianDetailsInFiji = new blExemptionApplicationGuardianDetailsInFiji(lbusExemptionApplicationGuardianDetailsInFiji);
                    lblExemptionApplicationGuardianDetailsInFiji.OpenExemptionApplicationGuardianDetailsInFiji();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationGuardianDetailsInFiji.GetProto());
        }

        public override Task<entExemptionApplicationGuardianDetailsInFijiList> DeleteExemptionApplicationGuardianDetailsInFiji(entLongData request, ServerCallContext context)
        {
            List<busExemptionApplicationGuardianDetailsInFiji> lstbusExemptionApplicationGuardianDetailsInFiji = new List<busExemptionApplicationGuardianDetailsInFiji>();
            busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusExemptionApplicationGuardianDetailsInFiji.idoBase.exemption_application_guardian_details_in_fiji_id = request.Data;
                    blExemptionApplicationGuardianDetailsInFiji lblExemptionApplicationGuardianDetailsInFiji = new blExemptionApplicationGuardianDetailsInFiji(lbusExemptionApplicationGuardianDetailsInFiji);
                    lstbusExemptionApplicationGuardianDetailsInFiji = lblExemptionApplicationGuardianDetailsInFiji.DeleteExemptionApplicationGuardianDetailsInFiji();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationGuardianDetailsInFiji.GetProto(lstbusExemptionApplicationGuardianDetailsInFiji, lbusExemptionApplicationGuardianDetailsInFiji));
        }

       
        #endregion

        public override Task<entPermitApplication> SaveCharactorDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lblExemptionApplication.SaveCharactorDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        public override Task<entPermitApplication> SaveApplicationDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blExemptionApplication lblPermitApplication = new blExemptionApplication(lbusPermitApplication);
                lblPermitApplication.SaveApplicationDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        public override Task<entExemptionApplicationDocuments> UploadDocumentusingReferenceType(entExemptionApplicationDocuments request, ServerCallContext context)
        {
            busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusExemptionApplicationDocuments.GetBus(request);
                lbusExemptionApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                blExemptionApplicationDocuments lblExemptionApplicationDocuments = new blExemptionApplicationDocuments(lbusExemptionApplicationDocuments);
                lblExemptionApplicationDocuments.UploadDocumentusingReferenceType();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationDocuments.GetProto());
        }

        #region Additional Info and Document

        #region Additional Information & Document

        public override Task<entPermitApplication> SaveAdditionalInfoandDocument(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busExemptionApplication lbusExemptionApplication = new busExemptionApplication();

            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();

                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lblExemptionApplication.SaveAdditionalInfoandDocument();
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

        public override Task<entExemptionApplicationDocuments> DeleteExemptionApplicationAdditonalInfoDocument(entLongData aentLongData, ServerCallContext context)
        {
            busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail = new busExemptionApplicationDocumentDetail();
            busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                busExemptionApplication lbusExemptionApplication = new busExemptionApplication();
                lbusExemptionApplicationDocumentDetail.errorMsgList = new List<uMessage>();
                lbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id = aentLongData.Data;
                blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentDetail = new blExemptionApplicationDocumentDetail(lbusExemptionApplicationDocumentDetail);
                lblExemptionApplicationDocumentDetail.OpenExemptionAppDocumentDetail();
                lblExemptionApplicationDocumentDetail.DeleteExemptionAppDocumentFile();
                lblExemptionApplicationDocumentDetail.DeleteExemptionAppDocumentDetail();

                lbusExemptionApplicationDocuments.idoBase.exemption_application_document_id = lbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_id;

                blExemptionApplicationDocuments lblExemptionApplicationDocuments = new blExemptionApplicationDocuments(lbusExemptionApplicationDocuments);
                lblExemptionApplicationDocuments.OpenExemptionAppDocuments();
                lblExemptionApplicationDocuments.LoadDocumentDetailBasedobDocumentId();

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationDocuments.GetProto());

        }

        #endregion

        #region OpenPermitApplications
        public override Task<entPermitApplication> OpenExemptionApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                    lblExemptionApplication.OpenExemptionApplication();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region Submit Exemption Application
        public override Task<entPermitApplication> SubmitPermitApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                 lblExemptionApplication.SubmitExemptionApplication();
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

        #endregion

        #endregion

        public override Task<entPermitApplication> LoadCharactorDeclarationComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lblExemptionApplication.LoadCharactorDeclarationComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #region ExemptionApplicationDepndentDetails

        #region CreatePrimaryApplicantDependentDetails
        public override Task<entExemptionApplicationPrimaryApplicantDependentsDetail> CreatePrimaryApplicantDependentDetails(Empty request, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            try
            {
                lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto());
        }
        #endregion

        #region SavePrimaryApplicantDependentDetails
        public override Task<entExemptionApplicationPrimaryApplicantDependentsDetail> SavePrimaryApplicantDependentDetails(entExemptionApplicationPrimaryApplicantDependentsDetail request, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetBus(request);
                blExemptionApplicationPrimaryApplicantDependentsDetail lblExemptionApplicationPrimaryApplicantDependentsDetail = new blExemptionApplicationPrimaryApplicantDependentsDetail(lbusExemptionApplicationPrimaryApplicantDependentsDetail);
                lblExemptionApplicationPrimaryApplicantDependentsDetail.SaveExemptionApplicationPrimaryApplicantDependentDetail();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto());
        }
        #endregion

        #region OpenPrimaryApplicantDependentDetails
        public override Task<entExemptionApplicationPrimaryApplicantDependentsDetail> OpenPrimaryApplicantDependentDetails(entLongData request, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if (request.Data > 0)
                {
                    lbusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id = request.Data;
                    blExemptionApplicationPrimaryApplicantDependentsDetail lblExemptionApplicationPrimaryApplicantDependentsDetail = new blExemptionApplicationPrimaryApplicantDependentsDetail(lbusExemptionApplicationPrimaryApplicantDependentsDetail);
                    lblExemptionApplicationPrimaryApplicantDependentsDetail.OpenExemptionApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto());
        }
        #endregion

        #region DeletePrimaryApplicantDependentDetails
        public override Task<entExemptionApplicationPrimaryApplicantDependentsDetailList> DeletePrimaryApplicantDependentDetails(entLongData request, ServerCallContext context)
        {
            List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
            busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id = request.Data;
                    blExemptionApplicationPrimaryApplicantDependentsDetail lblExemptionApplicationPrimaryApplicantDependentsDetail = new blExemptionApplicationPrimaryApplicantDependentsDetail(lbusExemptionApplicationPrimaryApplicantDependentsDetail);
                    lstbusExemptionApplicationPrimaryApplicantDependentsDetail = lblExemptionApplicationPrimaryApplicantDependentsDetail.DeleteExemptionApplicationPrimaryApplicantDependentsDetail();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto(lstbusExemptionApplicationPrimaryApplicantDependentsDetail));
        }
        #endregion

        #region LoadPrimaryApplicantDependentDetails
        public override Task<entExemptionApplicationPrimaryApplicantDependentsDetailList> LoadPrimaryApplicantDependentDetails(entPermitApplication aentPermitApplication, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                lbusPermitApplication.GetBus(aentPermitApplication);
                blExemptionApplicationPrimaryApplicantDependentsDetail lblExemptionApplicationPrimaryApplicantDependentsDetail = new
                    blExemptionApplicationPrimaryApplicantDependentsDetail(lbusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantDependentsDetail);
                lstbusExemptionApplicationPrimaryApplicantDependentsDetail = lblExemptionApplicationPrimaryApplicantDependentsDetail.LoadExemptionApplicationPrimaryApplicantDependentDetails(lbusPermitApplication);

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto(lstbusExemptionApplicationPrimaryApplicantDependentsDetail, lbusExemptionApplicationPrimaryApplicantDependentsDetail));
        }
        #endregion

        #endregion

        public override Task<entExemptionApplicationDocumentsList> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entExemptionApplicationDocumentsList lentExemptionApplicationDocumentsList = new entExemptionApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lentExemptionApplicationDocumentsList = lblExemptionApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentExemptionApplicationDocumentsList);
        }
        public override Task<entDDLData> LoadExemptionDiclaimerDocumentList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lentDDLData = lblExemptionApplication.LoadDiclaimerDocumentsList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        #region ExemptionApplicationPrimaryApplicantSpouseResidentialDetail

        #region CreateNewExemptionApplicationPrimaryApplicantSpouseResidentialDetail

      
        public override Task<entExemptionApplicationPrimaryApplicantSpouseResidentialDetail> CreateNewExemptionApplicationPrimaryApplicantSpouseResidentialDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busExemptionApplicationPrimaryApplicantSpouseResidentialDetail lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new busExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
            try
            {
                lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.CountryId = MasterConstants.nationality_id;
                lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress.CountryId = MasterConstants.nationality_id;
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.GetProto());
        }

        #endregion

        #region SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetail

      

        public override Task<entExemptionApplicationPrimaryApplicantSpouseResidentialDetail> SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetail(entExemptionApplicationPrimaryApplicantSpouseResidentialDetail aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantSpouseResidentialDetail lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new busExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail> lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail>();
            try
            {
                if (aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail != null)
                {
                    lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.GetBus(aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail);
                    //lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.work_permit_application_primary_applicant_spouse_residential_detail_id = aentLongData.Data;
                    blExemptionApplicationPrimaryApplicantSpouseResidentialDetail lblExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new blExemptionApplicationPrimaryApplicantSpouseResidentialDetail(lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail);
                    lblExemptionApplicationPrimaryApplicantSpouseResidentialDetail.SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetail();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.GetProto());
        }

        #endregion

        #region DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetail

      
        public override Task<entExemptionApplicationPrimaryApplicantSpouseResidentialDetailList> DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetail(entLongData aentLongData, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantSpouseResidentialDetail lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new busExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
            List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail> lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail>();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.exemption_application_primary_applicant_spouse_residential_detail_id = aentLongData.Data;
                    blExemptionApplicationPrimaryApplicantSpouseResidentialDetail lblExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new blExemptionApplicationPrimaryApplicantSpouseResidentialDetail(lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail);
                    lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = lblExemptionApplicationPrimaryApplicantSpouseResidentialDetail.DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.GetProto(lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail));
        }

        #endregion

        #endregion

        #region Delete ApplicationDocument Parameter Based

        public override Task<entExemptionApplicationDocumentsList> DeleteApplicationDocumentBasedOnParameter(entExemptionDocumentDelete aentDocumentDelete, ServerCallContext context)
        {
            busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail = new busExemptionApplicationDocumentDetail();
            entExemptionApplicationDocumentsList lentExemptionApplicationDocumentsList = new entExemptionApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusExemptionApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (aentDocumentDelete.DocmentDetailId > 0)
                {
                    lbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id = aentDocumentDelete.DocmentDetailId;
                    blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentDetail = new blExemptionApplicationDocumentDetail(lbusExemptionApplicationDocumentDetail);
                    lblExemptionApplicationDocumentDetail.OpenExemptionAppDocumentDetail();
                    lblExemptionApplicationDocumentDetail.DeleteExemptionAppDocumentFile();
                    lblExemptionApplicationDocumentDetail.DeleteExemptionAppDocumentDetail();
                    blExemptionApplication lblPermitApplication = new blExemptionApplication(lbusPermitApplication);
                    lbusPermitApplication=lblPermitApplication.LoadPermitApplicationByExemptionApplicationId(aentDocumentDelete.ExemptionApplicationId);
                    blExemptionApplication lparentblPermitApplication = new blExemptionApplication(lbusPermitApplication);
                    lparentblPermitApplication.OpenExemptionApplication();


                    if (lbusPermitApplication != null)
                    {
                        blExemptionApplication llblPermitApplication = new blExemptionApplication(lbusPermitApplication);

                        if (aentDocumentDelete.ExemptionApplicationId > 0 && aentDocumentDelete.SourceId > 0 && aentDocumentDelete.SourceValue != null)
                        {
                            if (!string.IsNullOrWhiteSpace(aentDocumentDelete.DateOfBirth))
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = Convert.ToDateTime(aentDocumentDelete.DateOfBirth);

                            }
                            else
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = null;
                            }
                            lentExemptionApplicationDocumentsList = llblPermitApplication.LoadDocumentBasedonReferenceTypeAfterDelete(aentDocumentDelete.ExemptionApplicationId, aentDocumentDelete.SourceId, aentDocumentDelete.SourceValue);
                        }
                    }

                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentExemptionApplicationDocumentsList);
        }

        #endregion

        public override Task<entExemptionApplicationCharactorDeclarationList> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entExemptionApplicationCharactorDeclarationList lentExemptionApplicationCharactorDeclarationList = new entExemptionApplicationCharactorDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lentExemptionApplicationCharactorDeclarationList = lblExemptionApplication.LoadCharactorDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentExemptionApplicationCharactorDeclarationList);
        }

        public override Task<entExemptionApplicationDeclarationList> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entExemptionApplicationDeclarationList lentExemptionApplicationDeclarationList = new entExemptionApplicationDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lentExemptionApplicationDeclarationList = lblExemptionApplication.LoadApplicationDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
             return Task.FromResult(lentExemptionApplicationDeclarationList);
        }

        #region LoadPrimaryApplicantGuardianDetails
        public override Task<entExemptionApplicationGuardianDetailsInFijiList> LoadPrimaryApplicantGuardianDetails(entPermitApplication aentPermitApplication, ServerCallContext context)
        {
            busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            List<busExemptionApplicationGuardianDetailsInFiji> lstbusExemptionApplicationGuardianDetailsInFiji = new List<busExemptionApplicationGuardianDetailsInFiji>();
            try
            {
                lbusPermitApplication.GetBus(aentPermitApplication);
                blExemptionApplicationGuardianDetailsInFiji lblExemptionApplicationGuardianDetailsInFiji = new
                    blExemptionApplicationGuardianDetailsInFiji(lbusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationGuardianDetailsInFiji);
                lstbusExemptionApplicationGuardianDetailsInFiji = lblExemptionApplicationGuardianDetailsInFiji.LoadExemptionApplicationPrimaryApplicantGuardianDetailsInFiji(lbusPermitApplication);

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationGuardianDetailsInFiji.GetProto(lstbusExemptionApplicationGuardianDetailsInFiji, lbusExemptionApplicationGuardianDetailsInFiji));
        }
        #endregion


        #region Dependent Validaion

        public override Task<entExemptionApplicationPrimaryApplicantDetail> DependentValidationForGuardian(entLongData3 request, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantDetail lbusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationPrimaryApplicantDetail();
            try
            {

                busPermitApplication lbusPermitApplication = new busPermitApplication();
                if (request.Data1 > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data1;
                    blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                    lbusExemptionApplicationPrimaryApplicantDetail = lblExemptionApplication.ValidateGuardianInfomation();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion
        #region Dependent Validaion

        public override Task<entExemptionApplicationPrimaryApplicantDetail> DependentValidationForEmployerlogin(entLongData3 request, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantDetail lbusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationPrimaryApplicantDetail();
            try
            {

                busPermitApplication lbusPermitApplication = new busPermitApplication();
                if (request.Data1 > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data1;
                    blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                    lbusExemptionApplicationPrimaryApplicantDetail = lblExemptionApplication.ValidateDependentEmployerloginInfomation();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion
        public override Task<entByteData> PrintExemptionApplication(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintExemptionApplication();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #region CreateExemptionFamilyLineageForPrincipalCitizenFamilyMember
        public override Task<entExemptionFamilyLineageForPrincipalCitizenFamilyMember> CreateExemptionFamilyLineageForPrincipalCitizenFamilyMember(Empty request, ServerCallContext context)
        {
            busExemptionFamilyLineageForPrincipalCitizenFamilyMember lbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = new busExemptionFamilyLineageForPrincipalCitizenFamilyMember();
            try
            {
                lbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = new busExemptionFamilyLineageForPrincipalCitizenFamilyMember();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionFamilyLineageForPrincipalCitizenFamilyMember.GetProto());
        }
        #endregion
        #region createExemptionApplicationPrimaryApplicantOtherPassports
        public override Task<entExemptionApplicationPrimaryApplicantOtherPassports> createExemptionApplicationPrimaryApplicantOtherPassports(Empty request, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantOtherPassports lbusExemptionApplicationPrimaryApplicantOtherPassports = new busExemptionApplicationPrimaryApplicantOtherPassports();
            try
            {
                lbusExemptionApplicationPrimaryApplicantOtherPassports = new busExemptionApplicationPrimaryApplicantOtherPassports();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantOtherPassports.GetProto());
        }
        #endregion


        public override Task<entExemptionFamilyLineageForPrincipalCitizenFamilyMemberList> DeleteExemptionFamilyLineageForPrincipalCitizenFamilyMember(entLongData request, ServerCallContext context)
        {
            List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember> lstentExemptionFamilyLineageForPrincipalCitizenFamilyMember = new List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember>();
            busExemptionFamilyLineageForPrincipalCitizenFamilyMember lentExemptionFamilyLineageForPrincipalCitizenFamilyMember = new busExemptionFamilyLineageForPrincipalCitizenFamilyMember();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lentExemptionFamilyLineageForPrincipalCitizenFamilyMember.idoBase.exemption_family_lineage_for_principal_citizen_family_member_id = request.Data;
                    blExemptionFamilyLineageForPrincipalCitizenFamilyMember lblExemptionFamilyLineageForPrincipalCitizenFamilyMember = new blExemptionFamilyLineageForPrincipalCitizenFamilyMember(lentExemptionFamilyLineageForPrincipalCitizenFamilyMember);
                    lstentExemptionFamilyLineageForPrincipalCitizenFamilyMember = lblExemptionFamilyLineageForPrincipalCitizenFamilyMember.DeleteExemptionFamilyLineageForPrincipalCitizenFamilyMember();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentExemptionFamilyLineageForPrincipalCitizenFamilyMember.GetProto(lstentExemptionFamilyLineageForPrincipalCitizenFamilyMember, lentExemptionFamilyLineageForPrincipalCitizenFamilyMember));
        }

        public override Task<entExemptionApplicationPrimaryApplicantOtherPassportsList> DeleteExemptionApplicationPrimaryApplicantOtherPassports(entLongData request, ServerCallContext context)
        {
            List<busExemptionApplicationPrimaryApplicantOtherPassports> lstbusExemptionApplicationPrimaryApplicantOtherPassports = new List<busExemptionApplicationPrimaryApplicantOtherPassports>();
            busExemptionApplicationPrimaryApplicantOtherPassports lbusExemptionApplicationPrimaryApplicantOtherPassports = new busExemptionApplicationPrimaryApplicantOtherPassports();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusExemptionApplicationPrimaryApplicantOtherPassports.idoBase.exemption_application_primary_applicant_other_passports_id = request.Data;
                    blExemptionApplicationPrimaryApplicantOtherPassports lblExemptionApplicationPrimaryApplicantOtherPassports = new blExemptionApplicationPrimaryApplicantOtherPassports(lbusExemptionApplicationPrimaryApplicantOtherPassports);
                    lstbusExemptionApplicationPrimaryApplicantOtherPassports = lblExemptionApplicationPrimaryApplicantOtherPassports.DeleteExemptionApplicationPrimaryApplicantOtherPassports();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantOtherPassports.GetProto(lstbusExemptionApplicationPrimaryApplicantOtherPassports, lbusExemptionApplicationPrimaryApplicantOtherPassports));
        }

        #region Exemption

        public override Task<entDDLData> LoadExemptionInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = MasterConstants.nationality_id
                    + "," + MasterConstants.gender_id
                    + "," + PermitApplicationConstants.PermitApplication.application_type_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_type_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_category_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_status_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_status_id
                    + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_ID;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesorNationalityfromlist("DDLNationality", MasterConstants.nationality_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLGender", MasterConstants.gender_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitType", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitCat", PermitApplicationConstants.PermitApplication.permit_category_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStatus", PermitApplicationConstants.PermitApplication.permit_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitStatus", PermitApplicationConstants.PermitApplication.permit_status_id, lentconfigValueList);
                lentDDL = lentDDL.RemovePermitStatus("DDLPermitStatus");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitChangeRequestStatus", PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_ID, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        public override Task<entExemptionSearch> CreateNewExemptionSearch(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entExemptionSearch());
        }
        public override Task<entExemptionSearchResult> SearchExemption(entExemptionSearch request, ServerCallContext context)
        {
            busExemptionSearch lbusExemptionSearch = new busExemptionSearch();
            busSearchResultSet<busExemptionSearchResultSet> SearchResult = new busSearchResultSet<busExemptionSearchResultSet>();
            try
            {
                lbusExemptionSearch.GetBus(request);
                SearchResult = blBase.SearchResultSetByPage<busExemptionSearchResultSet, busExemptionSearch>(lbusExemptionSearch);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new busExemptionSearchResult().GetProto(SearchResult));
        }

        #endregion



        public override Task<entExemptionApplicationDocuments> DeleteApplicationAdditonalInfoDocument(entLongData request, ServerCallContext context)
        {
            busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail = new busExemptionApplicationDocumentDetail();
            busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                busWorkPermitApplication lbusWorkPermitApplication = new busWorkPermitApplication();
                lbusExemptionApplicationDocumentDetail.errorMsgList = new List<uMessage>();
                lbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id = request.Data;

                blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentDetail = new blExemptionApplicationDocumentDetail(lbusExemptionApplicationDocumentDetail);
                lblExemptionApplicationDocumentDetail.OpenExemptionApplicationDocumentsDetail();
                lbusExemptionApplicationDocuments.idoBase.exemption_application_document_id = lbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_id;
                lblExemptionApplicationDocumentDetail.DeleteExemptionAppDocumentFile();
                lblExemptionApplicationDocumentDetail.DeleteExemptionAppDocumentDetail();

               

                blExemptionApplicationDocuments lblExemptionApplicationDocuments = new blExemptionApplicationDocuments(lbusExemptionApplicationDocuments);
                if(lbusExemptionApplicationDocuments.idoBase.exemption_application_document_id > 0)
                {
                    lblExemptionApplicationDocuments.Open();
                    lblExemptionApplicationDocuments.LoadExemptionApplicationAdditionalDetails();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationDocuments.GetProto());
        }

        public override Task<entByteData> PrintExemptionLetterForExemption(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPermitLetterForExemption();
                    if (larray != null)
                    {
                        lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        public override Task<entByteData> PrintRejectionExemption(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintRejectionExemption();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }


            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

    }
}
