//using ApplicationEntity;
//using ApplicationObjects;
//using Galaxy.BaseObjectLogics;
//using Galaxy.BaseObjects;
//using Galaxy.Common;
//using Galaxy.DBUtility;
//using Galaxy.SecurityServices;
//using Google.Protobuf.WellKnownTypes;
//using Grpc.Core;
//using ITGCommonServiceContract;
//using Microsoft.VisualBasic;
//using System;
//using Google.Protobuf;
//using ITGAdminServiceContract;
//using ExternalBusinessLogics;
//using Master.Entity;
//using Microsoft.AspNetCore.Authorization;
//using ApplicationUtility;
//using AdminUtility;
//using ApplicationConstants;
//using CommonEntity;
//using System.Text.Json;
//using Newtonsoft.Json;

//namespace ImmigrationSearchExternalService
//{
//    [Authorize]
//    public class ImmigrationSearchExternalService : ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceBase
//    {
//        public ImmigrationSearchExternalService(IHttpContextAccessor context)
//        {
//            context.HttpContext.GetJWT();
//        }

//        [AllowAnonymous]
//        public override Task<entDDLData> GetImmigrationSearchInitialData(Empty request, ServerCallContext context)
//        {
//            entDDLData lentDDLData = new entDDLData();
//            try
//            {
//                string config_ids = PermitApplicationConstants.PermitApplication.applied_by_id
//                   + "," + MasterConstants.preferred_title_id
//                   + "," + MasterConstants.marital_status_id
//                   + "," + MasterConstants.employment_status_id
//                   + "," + MasterConstants.relationship_id
//                   + "," + MasterConstants.nationality_id
//                   + "," + MasterConstants.gender_id
//                   + "," + PermitApplicationConstants.PermitApplication.application_type_id
//                   + "," + PermitApplicationConstants.PermitApplication.permit_type_id
//                   + "," + PermitApplicationConstants.PermitApplication.permit_category_id
//                   + "," + PermitApplicationConstants.PermitApplication.permit_application_stage_id
//                   + "," + PermitApplicationConstants.PermitApplication.permit_application_status_id
//                   + "," + PermitApplicationConstants.PermitApplication.permit_application_current_action_id
//                   + "," + PermitApplicationConstants.PermitApplication.permit_application_recommondation_id
//                   + "," + PermitApplicationConstants.PermitApplication.permit_application_next_action_id
//                   + "," + PermitApplicationConstants.PermitApplication.type_of_permit_id
//                   + "," + PermitApplicationConstants.PermitApplication.duration_id
//                   + "," + PermitApplicationConstants.PermitApplication.remuneration_id
//                   + "," + PermitApplicationConstants.PermitApplication.allowance_id
//                   + "," + EmployerConstants.Employer.industry_type_id
//                   + "," + MasterConstants.Address.Province_Id
//                   + "," + MasterConstants.Address.Island_Id
//                   + "," + MasterConstants.Address.Tikina_Id
//                   + "," + MasterConstants.Address.City_or_Village_Id
//                   + "," + PermitApplicationConstants.PermitApplication.Applicant_Employed_with_Organization_id
//                   + "," + PermitApplicationConstants.PermitApplication.Applying_for_period_id
//                   + "," + PermitApplicationConstants.PermitApplication.Type_of_Industry_Organization_id
//                   + "," + PermitApplicationConstants.PermitApplication.Applicant_type_id
//                   + "," + PermitApplicationConstants.PermitApplication.Purpose_of_application_id
//                   + "," + PermitApplicationConstants.PermitApplication.Duration_id
//                   + "," + PermitApplicationConstants.PermitApplication.Currency_id
//                   + "," + PermitApplicationConstants.PermitApplication.Benifit_id
//                   + "," + PermitApplicationConstants.PermitApplication.document_for_id
//                    + "," + PermitApplicationConstants.PermitApplication.Type_Of_Business_id
//                    + "," + PermitApplicationConstants.PermitApplication.Nature_Of_Business_id
//                     + "," + PermitApplicationConstants.ResidentPermit.LegalstatusType
//                      + "," + PermitApplicationConstants.Citizenship.TypeofAssistancetocompleteapplication
//                        + "," + PermitApplicationConstants.Citizenship.Proofofpreviouscitizenship
//                            + "," + PermitApplicationConstants.Citizenship.Typeofcitizemshiploose
//                              + "," + PermitApplicationConstants.Citizenship.citizemshipAuthorizedPerson
//                              + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status
//                                + "," + PermitApplicationConstants.PI_Uplift.ReasonforapplyingPIUplift
//                                + "," + PermitApplicationConstants.PI_Uplift.PIUpliftcurrentlocation
//                                + "," + PermitApplicationConstants.PI_Uplift.PIUpliftPurpose
//                                + "," + PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory
//                                + "," + PermitApplicationConstants.ImmigrationSearch.ImmigrationSearchType
//                     + "," + PermitApplicationConstants.ResidentPermit.Special_purpose;

//                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

//                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLAppliedBy", PermitApplicationConstants.PermitApplication.applied_by_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPreferredTitle", MasterConstants.preferred_title_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMartialStatus", MasterConstants.marital_status_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmploymentStatus", MasterConstants.employment_status_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLRelationship", MasterConstants.relationship_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesorNationalityfromlist("DDLNationality", MasterConstants.nationality_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLGender", MasterConstants.gender_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitType", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlistForPermitCategoryPI("DDLPermitCat", PermitApplicationConstants.PermitApplication.permit_category_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStage", PermitApplicationConstants.PermitApplication.permit_application_stage_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStatus", PermitApplicationConstants.PermitApplication.permit_application_status_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationCurrentAction", PermitApplicationConstants.PermitApplication.permit_application_current_action_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationRecommondation", PermitApplicationConstants.PermitApplication.permit_application_recommondation_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationNextAction", PermitApplicationConstants.PermitApplication.permit_application_next_action_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLDuration", PermitApplicationConstants.PermitApplication.duration_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLRemuneration", PermitApplicationConstants.PermitApplication.remuneration_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAllowance", PermitApplicationConstants.PermitApplication.allowance_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerIndustry", EmployerConstants.Employer.industry_type_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applicant_Employed_with_organization", PermitApplicationConstants.PermitApplication.Applicant_Employed_with_Organization_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applying_For_Period", PermitApplicationConstants.PermitApplication.Applying_for_period_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Type_of_Industry_Organization", PermitApplicationConstants.PermitApplication.Type_of_Industry_Organization_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applicant_Type", PermitApplicationConstants.PermitApplication.Applicant_type_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuewithMetadataDDL("DDL_Applicant_Type_with_Constraint", PermitApplicationConstants.PermitApplication.Applicant_type_id);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Reference_Type", PermitApplicationConstants.PermitApplication.document_for_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Purpose_Application", PermitApplicationConstants.PermitApplication.Purpose_of_application_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Duration", PermitApplicationConstants.PermitApplication.Duration_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Currency", PermitApplicationConstants.PermitApplication.Currency_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Benifit", PermitApplicationConstants.PermitApplication.Benifit_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Business_Type", PermitApplicationConstants.PermitApplication.Type_Of_Business_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Nature_Business", PermitApplicationConstants.PermitApplication.Nature_Of_Business_id, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_TypeofAssistancetocompleteapplication", PermitApplicationConstants.Citizenship.TypeofAssistancetocompleteapplication, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Proofofpreviouscitizenship", PermitApplicationConstants.Citizenship.Proofofpreviouscitizenship, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_citizemshipAuthorizedPerson", PermitApplicationConstants.Citizenship.citizemshipAuthorizedPerson, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCitizenshipStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLReasonforapplyingPIUplift", PermitApplicationConstants.PI_Uplift.ReasonforapplyingPIUplift, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitType", PermitApplicationConstants.ImmigrationSearch.ImmigrationSearchType, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Special_Purpose_Types", PermitApplicationConstants.ResidentPermit.Special_purpose, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_current_location", PermitApplicationConstants.PI_Uplift.PIUpliftcurrentlocation, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlistForImmigrationSearchType("DDLImmigrationSearchType", PermitApplicationConstants.ImmigrationSearch.ImmigrationSearchType, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlistForImmigrationSearchOtherTypes("DDLImmigrationSearchOtherType", PermitApplicationConstants.ImmigrationSearch.ImmigrationSearchType, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlistForImmigrationSearchOtherSubTypes("DDLImmigrationSearchOtherSubType", PermitApplicationConstants.ImmigrationSearch.ImmigrationSearchType, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);


//                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//            }
//            catch (Exception ex)
//            {
//                ErrorLog.Instance.WriteErrorLog(ex);
//                throw;
//            }
//            return Task.FromResult(lentDDLData);
//        }

//        [AllowAnonymous]
//        public override Task<entImmigrationStatusApplicationSearch> CreateImmigrationSearch(Empty request, ServerCallContext context)
//        {
//            busImmigrationStatusSearchApplication lbusImmigrationStatusSearchApplication = new busImmigrationStatusSearchApplication();
//            try
//            {
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationStatusSearchApplication.GetProto());
//        }

//        [AllowAnonymous]
//        public override Task<entImmigrationStatusApplicationSearchResult> SearchImmigrationSearchApplication(entImmigrationStatusApplicationSearch request, ServerCallContext context)
//        {
//            entImmigrationStatusApplicationSearchResult lentImmigrationStatusApplicationSearchResult = new entImmigrationStatusApplicationSearchResult();
//            try
//            {
//                busImmigrationStatusSearchApplication lbusImmigrationStatusSearchApplication = new busImmigrationStatusSearchApplication();
//                lbusImmigrationStatusSearchApplication.GetBus(request);

//                busImmigrationApplicationSearchSet lbusImmigrationApplicationSearchSet = new busImmigrationApplicationSearchSet();
//                busSearchResultSet<busImmigrationApplicationSearchSet> result = new busSearchResultSet<busImmigrationApplicationSearchSet>();

//                if (string.IsNullOrEmpty(lbusImmigrationStatusSearchApplication.isortcolumn))
//                {
//                    lbusImmigrationStatusSearchApplication.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
//                    lbusImmigrationStatusSearchApplication.Ascending = false;
//                }
//                lbusImmigrationStatusSearchApplication.permit_type_value = "";
//                lbusImmigrationStatusSearchApplication.permit_category_value = "IMMSC";

//                lbusImmigrationStatusSearchApplication.assigned_date_from = ApplicationWrapper.setFromDate(lbusImmigrationStatusSearchApplication.assigned_date_from);
//                lbusImmigrationStatusSearchApplication.assigned_date_to = ApplicationWrapper.SetToDate(lbusImmigrationStatusSearchApplication.assigned_date_to);
//                lbusImmigrationStatusSearchApplication.payment_date_from = ApplicationWrapper.setFromDate(lbusImmigrationStatusSearchApplication.payment_date_from);
//                lbusImmigrationStatusSearchApplication.payment_date_to = ApplicationWrapper.SetToDate(lbusImmigrationStatusSearchApplication.payment_date_to);
//                lbusImmigrationStatusSearchApplication.start_date_from = ApplicationWrapper.setFromDate(lbusImmigrationStatusSearchApplication.start_date_from);
//                lbusImmigrationStatusSearchApplication.start_date_to = ApplicationWrapper.SetToDate(lbusImmigrationStatusSearchApplication.start_date_to);

//                result = blBase.SearchResultSetByPage<busImmigrationApplicationSearchSet, busImmigrationStatusSearchApplication>(lbusImmigrationStatusSearchApplication);

//                if (result.SearchResult != null && result.SearchResult.Count > 0)
//                {
//                    foreach (var obj in result.SearchResult)
//                    {
//                        lentImmigrationStatusApplicationSearchResult.PlstentImmigrationStatusApplicationSearchResultset.Add(obj.GetProto());
//                    }
//                    lentImmigrationStatusApplicationSearchResult.TotalCount = result.TotalCount;
//                    lentImmigrationStatusApplicationSearchResult.PageNumber = result.PageNumber;
//                    lentImmigrationStatusApplicationSearchResult.PageSize = result.PageSize;
//                }

//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lentImmigrationStatusApplicationSearchResult);
//        }

//        [AllowAnonymous]
//        public override Task<entPermitApplication> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
//        {
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                blImmigrationSearchApplication lblImmigrationSearch = new blImmigrationSearchApplication(lbusPermitApplication);
//                lblImmigrationSearch.CreateNewImmigrationApplication();
//                lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
//                lbusPermitApplication.idoBase.application_type_value = request.StrData2;
//                lbusPermitApplication.idoBase.application_category_value = request.StrData3;
//                lbusPermitApplication.idoBase.permit_category_id = 4086;
//                lbusPermitApplication.idoBase.permit_category_value = "IMMSC";
//                if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
//                {
//                    lbusPermitApplication.idoBase.applied_by_source_id = request.LongData1;
//                }
//                lbusPermitApplication.idoBase.permit_type_value = request.StrData4;
//                lbusPermitApplication.idoBase.external_status_value = "PENSU";
//                lbusPermitApplication.idoBase.status_value = "PENSU";
//                lbusPermitApplication.idoBase.permit_type_id = 4090;
//                lbusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value = request.StrData5;
//                lbusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_other_type_value = request.StrData6;

//                lblImmigrationSearch.iDLBase.UpdateConfigValueDescription();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplication.GetProto());
//        }

//        [AllowAnonymous]
//        public override Task<entPermitApplication> OpenPermitApplication(entLongData request, ServerCallContext context)
//        {
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                if (request.Data > 0)
//                {
//                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
//                    blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                    lblImmigrationSearchApplication.OpenImmigrationSearchApplication();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplication.GetProto());
//        }

//        [AllowAnonymous]
//        public override Task<entPermitApplication> SavePermitApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                lbusPermitApplication.GetBus(request);
//                DBInfo.iDBInfo.BeginTransaction();
//                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                lblImmigrationSearchApplication.SaveImmigrationApplicationBasedOnStepNumber();
//                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
//                {
//                    DBInfo.iDBInfo.EndTransaction();
//                }
//                else
//                {
//                    DBInfo.iDBInfo.RollbackTransaction();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplication.GetProto());
//        }

//        [AllowAnonymous]
//        public override Task<entPermitApplication> SubmitImmigrationSearchApplication(entPermitApplication request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                DBInfo.iDBInfo.BeginTransaction();
//                lbusPermitApplication.GetBus(request);
//                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                lblImmigrationSearchApplication.SubmitImmigrationSearchApplication();
//                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
//                {
//                    DBInfo.iDBInfo.EndTransaction();
//                }
//                else
//                {
//                    DBInfo.iDBInfo.RollbackTransaction();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplication.GetProto());
//        }

//        [AllowAnonymous]
//        public override Task<entByteData> PrintImmigrationSearchApplication(entLongData request, ServerCallContext context)
//        {
//            entByteData lentByteData = new entByteData();
//            try
//            {
//                if (request != null && request.Data > 0)
//                {
//                    busPermitApplication lbusPermitApplication = new busPermitApplication();
//                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
//                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
//                    byte[] larray = lblPermitApplication.PrintImmigrationSearchApplication();
//                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lentByteData);
//        }

//        [AllowAnonymous]
//        public override Task<entDDLData> LoadImmigrationSearchDiclaimerDocumentList(entPermitApplication request, ServerCallContext context)
//        {
//            entDDLData lentDDLData = new entDDLData();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                lbusPermitApplication.GetBus(request);
//                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                lentDDLData = lblImmigrationSearchApplication.LoadImmigrationSearchDiclaimerDocumentList();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lentDDLData);
//        }

//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationDocumentslist> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
//        {
//            entImmigrationSearchApplicationDocumentslist lentImmigrationSearchApplicationDocumentslist = new entImmigrationSearchApplicationDocumentslist();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                lbusPermitApplication.GetBus(request);
//                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                lentImmigrationSearchApplicationDocumentslist = lblImmigrationSearchApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id);
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lentImmigrationSearchApplicationDocumentslist);
//        }

//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationDeclarationlist> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
//        {
//            entImmigrationSearchApplicationDeclarationlist lentImmigrationSearchApplicationDeclarationlist = new entImmigrationSearchApplicationDeclarationlist();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                lbusPermitApplication.GetBus(request);
//                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                lentImmigrationSearchApplicationDeclarationlist = lblImmigrationSearchApplication.LoadApplicationDeclarationBasedonReferenceType();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lentImmigrationSearchApplicationDeclarationlist);
//        }

//        [AllowAnonymous]
//        public override Task<entPermitApplication> SaveApplicationDeclaration(entPermitApplication request, ServerCallContext context)
//        {
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
//                lbusPermitApplication.GetBus(request);
//                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                lblImmigrationSearchApplication.SaveApplicationDeclaration();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplication.GetProto());
//        }

//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationDocuments> UploadDocumentusingReferenceType(entImmigrationSearchApplicationDocuments request, ServerCallContext context)
//        {
//            busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
//            try
//            {
//                DBInfo.iDBInfo.BeginTransaction();
//                lbusImmigrationSearchApplicationDocuments.GetBus(request);
//                lbusImmigrationSearchApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
//                blImmigrationSearchApplicationDocuments lblImmigrationSearchApplicationDocuments = new blImmigrationSearchApplicationDocuments(lbusImmigrationSearchApplicationDocuments);
//                lblImmigrationSearchApplicationDocuments.SaveImmigrationSearchApplicationDocuments();
//                DBInfo.iDBInfo.EndTransaction();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationDocuments.GetProto());
//        }

//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationDocumentslist> DeleteApplicationDocumentBasedOnParameter(entImmigrationSearchDocumentDelete request, ServerCallContext context)
//        {
//            busImmigrationSearchApplicationDocumentDetail lbusImmigrationSearchApplicationDocumentDetail = new busImmigrationSearchApplicationDocumentDetail();
//            entImmigrationSearchApplicationDocumentslist lentImmigrationSearchApplicationDocumentslist = new entImmigrationSearchApplicationDocumentslist();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                ApplicationWrapper.SetUserInfo();
//                DBInfo.iDBInfo.BeginTransaction();

//                if (request.DocmentDetailId > 0)
//                {
//                    lbusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id = request.DocmentDetailId;
//                    blImmigrationSearchApplicationDocumentDetail lblImmigrationSearchApplicationDocumentDetail = new blImmigrationSearchApplicationDocumentDetail(lbusImmigrationSearchApplicationDocumentDetail);
//                    lblImmigrationSearchApplicationDocumentDetail.OpenImmigrationSearchAppDocumentDetail();

//                    lblImmigrationSearchApplicationDocumentDetail.DeleteImmigrationSearchAppDocumentFile();
//                    lblImmigrationSearchApplicationDocumentDetail.DeleteImmigrationSearchAppDocumentDetail();


//                    blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                    lblImmigrationSearchApplication.LoadPermitApplicationByPIUpliftApplicationId(request.DocmentDetailId);


//                    if (lbusPermitApplication != null)
//                    {
//                        if (request.ImmigrationSearchApplicationId > 0 && request.SourceId > 0 && request.SourceValue != null)
//                        {
//                            if (!string.IsNullOrWhiteSpace(request.DateOfBirth))
//                            {
//                                lbusPermitApplication.idoBase.ReferenceDOB = Convert.ToDateTime(request.DateOfBirth);

//                            }
//                            else
//                            {
//                                lbusPermitApplication.idoBase.ReferenceDOB = null;
//                            }
//                            lentImmigrationSearchApplicationDocumentslist = lblImmigrationSearchApplication.LoadDocumentBasedonReferenceTypeAfterDelete(request.ImmigrationSearchApplicationId, request.SourceId, request.SourceValue);
//                        }
//                    }

//                }
//                DBInfo.iDBInfo.EndTransaction();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lentImmigrationSearchApplicationDocumentslist);
//        }

//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationDocuments> DeleteApplicationAdditonalInfoDocument(entLongData request, ServerCallContext context)
//        {
//            busImmigrationSearchApplicationDocumentDetail lbusImmigrationSearchApplicationDocumentDetail = new busImmigrationSearchApplicationDocumentDetail();
//            busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
//            try
//            {
//                ApplicationWrapper.SetUserInfo();
//                DBInfo.iDBInfo.BeginTransaction();

//                lbusImmigrationSearchApplicationDocumentDetail.errorMsgList = new List<uMessage>();
//                lbusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id = request.Data;

//                blImmigrationSearchApplicationDocumentDetail lblImmigrationSearchApplicationDocumentDetail = new blImmigrationSearchApplicationDocumentDetail(lbusImmigrationSearchApplicationDocumentDetail);
//                lblImmigrationSearchApplicationDocumentDetail.OpenImmigrationSearchAppDocumentDetail();
//                lblImmigrationSearchApplicationDocumentDetail.DeleteImmigrationSearchAppDocumentFile();
//                lblImmigrationSearchApplicationDocumentDetail.DeleteImmigrationSearchAppDocumentDetail();

//                blImmigrationSearchApplicationDocuments lblImmigrationSearchApplicationDocuments = new blImmigrationSearchApplicationDocuments(lbusImmigrationSearchApplicationDocuments);
//                lblImmigrationSearchApplicationDocuments.Open();
//                lblImmigrationSearchApplicationDocuments.LoadImmigrationSearchApplicationAdditionalDetails();
//                DBInfo.iDBInfo.EndTransaction();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationDocuments.GetProto());
//        }

//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationProofOfCitizenshipDetails> CreateProofofCitizenshipDetails(Empty request, ServerCallContext context)
//        {
//            busImmigrationSearchApplicationProofOfCitizenshipDetails lbusImmigrationSearchApplicationProofOfCitizenshipDetails = new busImmigrationSearchApplicationProofOfCitizenshipDetails();
//            try
//            {
//                lbusImmigrationSearchApplicationProofOfCitizenshipDetails = new busImmigrationSearchApplicationProofOfCitizenshipDetails();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationProofOfCitizenshipDetails.GetProto());
//        }
//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationProofOfCitizenshipDetailsList> SaveProofofCitizenshipDetails(entImmigrationSearchApplicationProofOfCitizenshipDetails request, ServerCallContext context)
//        {
//            List<busImmigrationSearchApplicationProofOfCitizenshipDetails> lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = new List<busImmigrationSearchApplicationProofOfCitizenshipDetails>();
//            busImmigrationSearchApplicationProofOfCitizenshipDetails lbusImmigrationSearchApplicationProofOfCitizenshipDetails = new busImmigrationSearchApplicationProofOfCitizenshipDetails();
//            try
//            {
//                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
//                DBInfo.iDBInfo.BeginTransaction();
//                lbusImmigrationSearchApplicationProofOfCitizenshipDetails.GetBus(request);
//                blImmigrationSearchApplicationProofOfCitizenshipDetails lblImmigrationSearchApplicationProofOfCitizenshipDetails = new blImmigrationSearchApplicationProofOfCitizenshipDetails(lbusImmigrationSearchApplicationProofOfCitizenshipDetails);
//                lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = lblImmigrationSearchApplicationProofOfCitizenshipDetails.SavePrimaryApplicantProofOfCitizenshipDetails();
//                DBInfo.iDBInfo.EndTransaction();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationProofOfCitizenshipDetails.GetProto(lstbusImmigrationSearchApplicationProofOfCitizenshipDetails, lbusImmigrationSearchApplicationProofOfCitizenshipDetails));
//        }
//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationProofOfCitizenshipDetails> OpenProofofCitizenshipDetails(entLongData request, ServerCallContext context)
//        {
//            busImmigrationSearchApplicationProofOfCitizenshipDetails lbusImmigrationSearchApplicationProofOfCitizenshipDetails = new busImmigrationSearchApplicationProofOfCitizenshipDetails();
//            try
//            {
//                if (request.Data > 0)
//                {
//                    lbusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase.immigration_search_application_proof_of_citizenship_details_id = request.Data;
//                    blImmigrationSearchApplicationProofOfCitizenshipDetails lblImmigrationSearchApplicationProofOfCitizenshipDetails = new blImmigrationSearchApplicationProofOfCitizenshipDetails(lbusImmigrationSearchApplicationProofOfCitizenshipDetails);
//                    lblImmigrationSearchApplicationProofOfCitizenshipDetails.OpenImmigrationSearchApplicationProofOfCitizenshipDetails();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationProofOfCitizenshipDetails.GetProto());
//        }
//        [AllowAnonymous]
//        public override Task<entImmigrationSearchApplicationProofOfCitizenshipDetailsList> DeleteProofofCitizenshipDetails(entLongData request, ServerCallContext context)
//        {
//            List<busImmigrationSearchApplicationProofOfCitizenshipDetails> lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = new List<busImmigrationSearchApplicationProofOfCitizenshipDetails>();
//            busImmigrationSearchApplicationProofOfCitizenshipDetails lbusImmigrationSearchApplicationProofOfCitizenshipDetails = new busImmigrationSearchApplicationProofOfCitizenshipDetails();
//            try
//            {
//                if (request.Data > 0)
//                {
//                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
//                    DBInfo.iDBInfo.BeginTransaction();
//                    lbusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase.immigration_search_application_proof_of_citizenship_details_id = request.Data;
//                    blImmigrationSearchApplicationProofOfCitizenshipDetails lblImmigrationSearchApplicationProofOfCitizenshipDetails = new blImmigrationSearchApplicationProofOfCitizenshipDetails(lbusImmigrationSearchApplicationProofOfCitizenshipDetails);
//                    lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = lblImmigrationSearchApplicationProofOfCitizenshipDetails.DeleteImmigrationSearchApplicationProofOfCitizenshipDetails();
//                    DBInfo.iDBInfo.EndTransaction();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationProofOfCitizenshipDetails.GetProto(lstbusImmigrationSearchApplicationProofOfCitizenshipDetails, lbusImmigrationSearchApplicationProofOfCitizenshipDetails));
//        }

//        public override Task<entByteData> PrintImmigrationSearchApprovalLetter(entLongData request, ServerCallContext context)
//        {
//            entByteData lentByteData = new entByteData();
//            try
//            {
//                if (request != null && request.Data > 0)
//                {
//                    busPermitApplication lbusPermitApplication = new busPermitApplication();
//                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
//                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
//                    byte[] lbytes = lblPermitApplication.PrintPermitLetterForImmigrationSearch();
//                    lentByteData.ByteData = ByteString.CopyFrom(lbytes.ToArray());
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lentByteData);
//        }
//    }
//}


