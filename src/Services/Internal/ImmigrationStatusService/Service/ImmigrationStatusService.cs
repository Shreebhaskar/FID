//using ApplicationConstants;
//using ApplicationEntity;
//using ApplicationObjects;
//using ApplicationUtility;
//using CommonEntity;
//using InternalBusinessLogics;
//using Galaxy.DBUtility;
//using Galaxy.SecurityServices;
//using Google.Protobuf;
//using Google.Protobuf.WellKnownTypes;
//using Grpc.Core;
//using ITGCommonServiceContract;
//using Microsoft.AspNetCore.Authorization;
//using Galaxy.Common;
//using ITGAdminServiceContract;
//using AdminUtility;
//using Galaxy.BaseObjectLogics;
//using Galaxy.BaseObjects;

//namespace ImmigrationStatusService
//{
//    [Authorize]
//    public class ImmigrationStatusService : ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceBase
//    {
//        public ImmigrationStatusService(IHttpContextAccessor context)
//        {
//            context.HttpContext.GetJWT();
//        }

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
//                                 + "," + PermitApplicationConstants.ImmigrationSearch.ImmigrationSearchExemption
//                                  + "," + 7008
//                                  + "," + PermitApplicationConstants.ImmigrationSearch.Sourceofacqurianceoffijicitizenship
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

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitCat", PermitApplicationConstants.PermitApplication.permit_category_id, lentconfigValueList);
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

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExemptionByDescentQualify", PermitApplicationConstants.ImmigrationSearch.ImmigrationSearchExemption, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIBMSPermitType", 7008, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);

//                lentDDL = new entDDL().GetConfigValuesfromlist("DDLSourceofacqurianceoffijicitizenship", PermitApplicationConstants.ImmigrationSearch.Sourceofacqurianceoffijicitizenship, lentconfigValueList);
//                lentDDLData.Data.Add(lentDDL);
//            }
//            catch (Exception ex)
//            {
//                ErrorLog.Instance.WriteErrorLog(ex);
//                throw;
//            }
//            return Task.FromResult(lentDDLData);
//        }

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
//                //blImmigrationSearch lblImmigrationSearch = new blImmigrationSearch(lbusPermitApplication);
//                //lblImmigrationSearch.CreateNewImmigrationApplication();
//                //lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
//                //lbusPermitApplication.idoBase.application_type_value = request.StrData2;
//                //lbusPermitApplication.idoBase.application_category_value = request.StrData3;
//                //lbusPermitApplication.idoBase.permit_category_id = 4086;
//                //lbusPermitApplication.idoBase.permit_category_value = "IMMSC";
//                //if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
//                //{
//                //    lbusPermitApplication.idoBase.applied_by_source_id = request.LongData1;
//                //}
//                //lbusPermitApplication.idoBase.permit_type_value = request.StrData4;
//                //lbusPermitApplication.idoBase.external_status_value = "PENSU";
//                //lbusPermitApplication.idoBase.status_value = "PENSU";
//                //lbusPermitApplication.idoBase.permit_type_id = 4090;
//                //lbusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value = request.StrData5;
//                //lbusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_other_type_value = request.StrData6;

//                //lblImmigrationSearch.iDLBase.UpdateConfigValueDescription();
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

//                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
//                    lblPermitApplication.OpenStudyPermitWithAllChilds(true);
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
//                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
//                lblPIUpliftApplication.SavePermitApplicationBasedOnStepNumber();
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
//            return base.PrintImmigrationSearchApplication(request, context);
//        }

//        [AllowAnonymous]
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

//        [AllowAnonymous]
//        public override Task<entByteData> PrintImmigrationSearchRejectionLetter(entLongData request, ServerCallContext context)
//        {
//            entByteData lentByteData = new entByteData();
//            try
//            {
//                if (request != null && request.Data > 0)
//                {
//                    busPermitApplication lbusPermitApplication = new busPermitApplication();
//                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
//                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
//                    byte[] lbytes = lblPermitApplication.PrintPIUpliftRejectionLetter();
//                    lentByteData.ByteData = ByteString.CopyFrom(lbytes.ToArray());
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lentByteData);
//        }


//        public override Task<entImmigrationSearchApplicationPrimaryApplicantDetail> SaveImmigrationSearchApplicationPrimaryApplicantDetail(entImmigrationSearchApplicationPrimaryApplicantDetail request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            busImmigrationSearchApplicationPrimaryApplicantDetail lbusImmigrationSearchApplicationPrimaryApplicantDetail = new busImmigrationSearchApplicationPrimaryApplicantDetail();
//            try
//            {
//                if (request != null)
//                {
//                    lbusImmigrationSearchApplicationPrimaryApplicantDetail.GetBus(request);
//                    lbusImmigrationSearchApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
//                    lbusImmigrationSearchApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
//                    blImmigrationSearchApplicationPrimaryApplicantDetail lblImmigrationSearchApplicationPrimaryApplicantDetail = new blImmigrationSearchApplicationPrimaryApplicantDetail(lbusImmigrationSearchApplicationPrimaryApplicantDetail);
//                    lblImmigrationSearchApplicationPrimaryApplicantDetail.SavePrimaryApplicantDetail();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationPrimaryApplicantDetail.GetProto());
//        }

//        public override Task<entImmigrationSearchApplicationDocumentDetail> OpenImmigrationSearchApplicationDocumentsDetail(entLongData request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            busImmigrationSearchApplicationDocumentDetail lbusImmigrationSearchApplicationDocumentDetail = new busImmigrationSearchApplicationDocumentDetail();
//            try
//            {
//                if (request != null && request.Data > 0)
//                {
//                    lbusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id = request.Data;
//                    blImmigrationSearchApplicationDocumentDetail lblImmigrationSearchApplicationDocumentDetail = new blImmigrationSearchApplicationDocumentDetail(lbusImmigrationSearchApplicationDocumentDetail);
//                    lblImmigrationSearchApplicationDocumentDetail.OpenImmigrationSearchApplicationDocumentsDetail();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationDocumentDetail.GetProto());
//        }


//        public override Task<entImmigrationSearchApplicationDocumentDetaillist> SaveImmigrationSearchApplicationDocumentsDetail(entImmigrationSearchApplicationDocumentDetail request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            List<busImmigrationSearchApplicationDocumentDetail> lstbusImmigrationSearchApplicationDocumentDetail = new List<busImmigrationSearchApplicationDocumentDetail>();
//            busImmigrationSearchApplicationDocumentDetail lbusImmigrationSearchApplicationDocumentDetail = new busImmigrationSearchApplicationDocumentDetail();
//            busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
//            try
//            {
//                if (request != null)
//                {
//                    lbusImmigrationSearchApplicationDocumentDetail.GetBus(request);
//                    lbusImmigrationSearchApplicationDocumentDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
//                    DBInfo.iDBInfo.BeginTransaction();
//                    lbusImmigrationSearchApplicationDocuments.idoBase.immigration_search_application_documents_id = lbusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_documents_id;
//                    blImmigrationSearchApplicationDocuments lblImmigrationSearchApplicationDocuments = new blImmigrationSearchApplicationDocuments(lbusImmigrationSearchApplicationDocuments);
//                    lblImmigrationSearchApplicationDocuments.OpenImmigrationSearchApplicationDocuments();
//                    if (lbusImmigrationSearchApplicationDocumentDetail.idoBase.document_status_value == "REJEC")
//                    {
//                        //lbusImmigrationSearchApplicationDocumentDetail.MailSentToPloicePortalIfDocumentIsRejected();
//                    }
//                    blImmigrationSearchApplicationDocumentDetail lblImmigrationSearchApplicationDocumentDetail = new blImmigrationSearchApplicationDocumentDetail(lbusImmigrationSearchApplicationDocumentDetail);
//                    lstbusImmigrationSearchApplicationDocumentDetail = lblImmigrationSearchApplicationDocumentDetail.SaveImmigrationSearchDocumentDetails();
//                    if (lbusImmigrationSearchApplicationDocumentDetail.errorMsgList == null || lbusImmigrationSearchApplicationDocumentDetail.errorMsgList.Count == 0)
//                    {
//                        DBInfo.iDBInfo.EndTransaction();
//                    }
//                    else
//                    {
//                        DBInfo.iDBInfo.RollbackTransaction();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusImmigrationSearchApplicationDocumentDetail.GetProto(lstbusImmigrationSearchApplicationDocumentDetail));
//        }

//        public override async Task<entPermitApplication> LoadImmigrationSearchApplicantDocuments(entPermitApplication request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                if (request != null)
//                {
//                    lbusPermitApplication.GetBus(request);
//                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
//                    lblPermitApplication.LoadStudyPermitApplicantDocuments();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return await Task.FromResult(lbusPermitApplication.GetProto());
//        }

//        public override Task<entByteData> DownloadImmigrationSearchApplicationSearch(entImmigrationStatusApplicationSearch request, ServerCallContext context)
//        {
//            try
//            {
//                entByteData lentByteData = new entByteData();
//                busImmigrationStatusSearchApplication lbusImmigrationStatusSearchApplication = new busImmigrationStatusSearchApplication();
//                lbusImmigrationStatusSearchApplication.GetBus(request);
//                lbusImmigrationStatusSearchApplication.PageNumber = 0;
//                lbusImmigrationStatusSearchApplication.PageSize = 0;

//                ApplicationWrapper.GenerateImmigrationSearchApplicationSearchResultsAsExcel(lbusImmigrationStatusSearchApplication, out string lFileName, out byte[] lbyte);
//                if (lbyte?.Length > 0)
//                {
//                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
//                    lentByteData.ContentType = FileWrapper.file_type_excel;
//                    lentByteData.FileName = lFileName;
//                }
//                else
//                {
//                    lentByteData.Msg = ApplicationWrapper.Messages.SetentErrorMessages(2461);
//                }
//                return Task.FromResult(lentByteData);
//            }
//            catch (Exception ex)
//            {
//                throw ex.ReThrowException();
//            }
//        }


//        public override Task<entPermitApplication> LoadImmigrationSearchApplicationRecommendationDetails(entPermitApplication request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                if (request != null)
//                {
//                    lbusPermitApplication.GetBus(request);
//                    blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                    lblImmigrationSearchApplication.OpenImmigrationSearchApplication();
//                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
//                    lblPermitApplication.OpenStudyPermitWithAllChilds(true);
//                    lblPermitApplication.LoadImmigrationSearchApplicationRecommendationDetails();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplication.GetProto());
//        }

//        public override Task<entPermitApplication> SaveImmigrationSearchApplicationRecommendation(entPermitApplication request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                lbusPermitApplication.GetBus(request);
//                lbusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
//                DBInfo.iDBInfo.BeginTransaction();
//                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplication.ibusPermitApplicationRecommendation.idoBase.permit_application_id;
//                InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);

//                lblPermitApplication.SaveImmigrationSearchApplicationRecommendation(lbusPermitApplication.ibusPermitApplicationRecommendation);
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

//        public override async Task<entPassingParam> LoadImmigrationSearchNextActionAndOfficerByRecommendationValue(entStringData request, ServerCallContext context)
//        {
//            entPassingParam lentPassingParam = new entPassingParam();
//            try
//            {
//                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
//                {
//                    busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
//                    lbusPermitApplicationRecommendation.idoBase.recommendation_value = request.Data;
//                    blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
//                    lentPassingParam = lblPermitApplicationRecommendation.LoadImmigrationSearchNextActionAndOfficerByRecommendationValue();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return await Task.FromResult(lentPassingParam);
//        }

//        public override async Task<entPermitApplicationRecommendationOnhold> CreateImmigrationSearchPermitApplicationRecommendationOnhold(Empty request, ServerCallContext context)
//        {
//            busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = new busPermitApplicationRecommendationOnhold();
//            try
//            {
//                blPermitApplicationRecommendationOnhold lblPermitApplicationRecommendationOnhold = new blPermitApplicationRecommendationOnhold(lbusPermitApplicationRecommendationOnhold);
//                lblPermitApplicationRecommendationOnhold.CreateNewPermitApplicationRecommendationOnhold();
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return await Task.FromResult(lbusPermitApplicationRecommendationOnhold.GetProto());
//        }

//        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficerforImmigrationSearch(entLongData request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
//            try
//            {
//                if (request != null && request.Data > 0)
//                {
//                    lbusPermitApplicationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
//                    lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id = request.Data;
//                    blPermitApplicationAssignedOfficerHistory lblPermitApplicationAssignedOfficerHistory = new blPermitApplicationAssignedOfficerHistory(lbusPermitApplicationAssignedOfficerHistory);
//                    lbusPermitApplicationAssignedOfficerHistory = lblPermitApplicationAssignedOfficerHistory.CheckWhetherLoggedinUserisHigherOfficerImmigrationSearch();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
//        }

//        public override async Task<entPermitApplication> SaveImmigrationSearchApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
//        {
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                ApplicationWrapper.SetUserInfo();
//                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
//                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
//                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
//                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                lblImmigrationSearchApplication.OpenImmigrationSearchApplication();
//                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
//                lblPermitApplication.LoadVisitorsVisaDetailsAfterOpen(true);
//                DBInfo.iDBInfo.BeginTransaction();
//                lblPermitApplication.SavePermitApplicationAssignedOfficerSelfAssign(lbusPermitApplicationAssignedOfficerHistory);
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
//            return await Task.FromResult(lbusPermitApplication.GetProto());
//        }

//        public override Task<entPermitApplication> SaveImmigrationSearchApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
//        {
//            busPermitApplication lbusPermitApplication = new busPermitApplication();
//            try
//            {
//                ApplicationWrapper.SetUserInfo();
//                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
//                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
//                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
//                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
//                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(lbusPermitApplication);
//                lblImmigrationSearchApplication.OpenImmigrationSearchApplication();

//                lblPermitApplication.LoadVisitorsVisaDetailsAfterOpen(true);
//                DBInfo.iDBInfo.BeginTransaction();
//                lblPermitApplication.SaveVisitorsPermitApplicationHigherOfficerManualAssign(lbusPermitApplicationAssignedOfficerHistory);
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

//        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenImmigrationSearchRecommendationCustomerResponseDocumentDetail(entLongData request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new busPermitApplicationRecommendationCustomerResponseDocumentDetail();
//            try
//            {
//                if (request != null && request.Data > 0)
//                {
//                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id = request.Data;
//                    blPermitApplicationRecommendationCustomerResponseDocumentDetail lblPermitApplicationRecommendationCustomerResponseDocumentDetail = new blPermitApplicationRecommendationCustomerResponseDocumentDetail(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail);
//                    lblPermitApplicationRecommendationCustomerResponseDocumentDetail.OpenPermitApplicationRecommendationCustomerResponseDocumentDetail();
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetProto());
//        }

//        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SaveImmigrationSearchRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail request, ServerCallContext context)
//        {
//            ApplicationWrapper.SetUserInfo();
//            List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();
//            busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new busPermitApplicationRecommendationCustomerResponseDocumentDetail();
//            try
//            {
//                if (request != null)
//                {
//                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetBus(request);
//                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
//                    DBInfo.iDBInfo.BeginTransaction();
//                    blPermitApplicationRecommendationCustomerResponseDocumentDetail lblPermitApplicationRecommendationCustomerResponseDocumentDetail = new blPermitApplicationRecommendationCustomerResponseDocumentDetail(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail);
//                    lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = lblPermitApplicationRecommendationCustomerResponseDocumentDetail.SavePermitApplicationRecommendationCustomerResponseDocumentDetail();
//                    if (lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.errorMsgList == null || lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.errorMsgList.Count == 0)
//                    {
//                        DBInfo.iDBInfo.EndTransaction();
//                    }
//                    else
//                    {
//                        DBInfo.iDBInfo.RollbackTransaction();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                ex.ReThrowException();
//            }
//            return Task.FromResult(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetProto(lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail));
//        }
//    }



//}
