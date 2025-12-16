using Galaxy.SecurityServices;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using ITGCommonServiceContract;
using Google.Protobuf.WellKnownTypes;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;
using ITGAdminServiceContract;
using ApplicationEntity;
using CommonEntity;
using ApplicationObjects;
using ExternalBusinessLogics;
using Galaxy.DBUtility;
using Galaxy.Common;
using Google.Protobuf;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using IBMSIntegrationEntity;

namespace VisitorsVisaService
{
    [Authorize]
    public class VisitorsVisaService : VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceBase
    {
        public VisitorsVisaService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        public override Task<entDDLData> GetVisitorVisaApplicationInitialData(Empty request, ServerCallContext context)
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
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaTransitDuration
                   + "," + PermitApplicationConstants.PermitApplication.Applicant_type_id
                   + "," + PermitApplicationConstants.PermitApplication.remuneration_id
                   + "," + PermitApplicationConstants.PermitApplication.allowance_id
                   + "," + EmployerConstants.Employer.industry_type_id
                   + "," + MasterConstants.Address.Province_Id
                   + "," + MasterConstants.Address.Island_Id
                   + "," + MasterConstants.Address.Tikina_Id
                   + "," + MasterConstants.Address.City_or_Village_Id
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaEntryType
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsHolidayVisaSubType
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaType
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.ReasonsforVisitorVisaPermitExtension
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorVisaPermitExtensionFinancialSupport
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorVisaExtensionFinancialSupporttype
                    + "," + PermitApplicationConstants.VisitorsVisaApplication.natureofvisitorsvisagroup
                    + "," + PermitApplicationConstants.VisitorsVisaApplication.ResultofPreviousAppliedVisitorVisa
                    + "," + PermitApplicationConstants.VisitorsVisaApplication.EmployerType
                     + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaContactRelationship
                     + "," + PermitApplicationConstants.VisitorsVisaApplication.Staytypeinfiji
                        + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaBussinessDaysConfiguration
                   + "," + PermitApplicationConstants.PermitApplication.Payment_Status;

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

                lentDDL = new entDDL().GetConfigValuesfromlistForVisitorsVisa("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.type_of_permit_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesForVisitorsVisaExtensionPermitType("DDLVisitorsVisaExtensionPermitType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLDuration", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaTransitDuration, lentconfigValueList);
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

                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLVisitorsVisaEntryType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaEntryType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForVisitorsVisaHoliday("DDLVisitorsHolidayVisaType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLHolidayVisaSubType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsHolidayVisaSubType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForVisitorsVisaBussiness("DDLVisitorsBusinessVisaType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicantType", PermitApplicationConstants.PermitApplication.Applicant_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLResultofPreviousAppliedVisitorVisaType", PermitApplicationConstants.VisitorsVisaApplication.ResultofPreviousAppliedVisitorVisa, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLReasonsforVisitorVisaPermitExtension", PermitApplicationConstants.VisitorsVisaApplication.ReasonsforVisitorVisaPermitExtension, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLVisitorVisaPermitExtensionFinancialSupport", PermitApplicationConstants.VisitorsVisaApplication.VisitorVisaPermitExtensionFinancialSupport, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLVisitorVisaExtensionFinancialSupporttype", PermitApplicationConstants.VisitorsVisaApplication.VisitorVisaExtensionFinancialSupporttype, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLnatureofvisitorsvisagroup", PermitApplicationConstants.VisitorsVisaApplication.natureofvisitorsvisagroup, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerType", PermitApplicationConstants.VisitorsVisaApplication.EmployerType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLVisitorsVisaContactRelationship", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaContactRelationship, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLStaytypeinfiji", PermitApplicationConstants.VisitorsVisaApplication.Staytypeinfiji, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLVisitorsVisaBussinessDaysConfiguration", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaBussinessDaysConfiguration, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();              
            }
            return Task.FromResult(lentDDLData);
        }


      

        public override Task<entPermitApplication> CreateNewVisitorVisaApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (!string.IsNullOrWhiteSpace(request.StrData1) && !string.IsNullOrWhiteSpace(request.StrData2) && !string.IsNullOrWhiteSpace(request.StrData4) && request.LongData2 > 0)
                {
                    blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                    lblVisitorsVisaApplication.CreateNewVisitorsVisaPermitApplication();
                    lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                    lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                    lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                    lbusPermitApplication.idoBase.permit_category_value = "VISPR";
                    lbusPermitApplication.idoBase.applied_for_employer_id = 0;
                    lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;
                    lbusPermitApplication.idoBase.permit_type_value = request.StrData4;

                    lbusPermitApplication.ibusVisitorsVisaApplication.idoBase.entry_type_questioner = request.ApplicationTypeQuestioner;
                    lbusPermitApplication.ibusVisitorsVisaApplication.idoBase.entry_type_value = request.ApplyingPeriod;
                    lbusPermitApplication.ibusVisitorsVisaApplication.idoBase.visa_application_type_value = request.StrData5;
                    lbusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value = request.StrData6;
                    lbusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value = request.StrData7;
                    lbusPermitApplication.ibusVisitorsVisaApplication.idoBase.is_ship_crew_member = request.StrData9;
                    lbusPermitApplication.idoBase.exisiting_permit_number = request.StrData8;
                    lbusPermitApplication.idoBase.external_status_value = "PENSU";
                    lbusPermitApplication.idoBase.is_appeal_submit_validation_required = "Y";
                    lblVisitorsVisaApplication.iDLBase.UpdateConfigValueDescription();

                    blVisitorsVisaApplicationInformation lblVisitorsVisaApplicationInformation = new blVisitorsVisaApplicationInformation(lbusPermitApplication.ibusVisitorsVisaApplication);
                    lblVisitorsVisaApplicationInformation.iDLBase.UpdateConfigValueDescription();
                   
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entDDLData> GetConfiguredVisitorsVisaFeesAmount(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                entDDL lentDDL = new entDDL().GetConfiguredVisitorsVisaFeesAmount("DDLGetConfiguredVisitorsVisaFeesAmount", request.StrData4, request.StrData2, request.StrData3);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }


        public override Task<entDDLData> LoadSponsershipBasedOnPurpose(entStringData request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                if(request.Data != null)
                {
                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs("4052");
                    entDDL lentDDL = new entDDL().GetConfigValuesfromlistForVisitorsVisaSponsership("DDLVisitorsVisaSponsership", PermitApplicationConstants.VisitorsVisaApplication.VisitorsHolidayVisaSubType, lentconfigValueList, request);
                    lentDDLData.Data.Add(lentDDL);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        public override Task<entPermitApplication> SaveVisitorVisaApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.SaveVisitorVisaApplication();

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

        public override Task<entPermitApplication> OpenVisitorVisaApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if(request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                    lblVisitorsVisaApplication.OpenVisitorVisaApplication();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }


        public override Task<entVisitorsVisaApplicationDocumentsList> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entVisitorsVisaApplicationDocumentsList lentVisitorsVisaApplicationDocumentsList = new entVisitorsVisaApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lentVisitorsVisaApplicationDocumentsList=lblVisitorsVisaApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentVisitorsVisaApplicationDocumentsList);
        }

        public override Task<entPermitApplication> SaveApplicationDeclaration(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.SaveApplicationDeclaration();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }


        public override Task<entDDLData> LoadVisitorVisaDiclaimerDocumentsList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblInvestorPermitApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lentDDLData = lblInvestorPermitApplication.LoadVisitorVisaDiclaimerDocumentsList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        public override Task<entDDLData> LoadVisitorVisaDiclaimerEligibilityList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblInvestorPermitApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lentDDLData = lblInvestorPermitApplication.LoadVisitorVisaDiclaimerEligibilityList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }



        public override Task<entVisitorsVisaApplicationCharactorDeclarationList> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entVisitorsVisaApplicationCharactorDeclarationList lentVisitorsVisaApplicationCharactorDeclarationList = new entVisitorsVisaApplicationCharactorDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lentVisitorsVisaApplicationCharactorDeclarationList = lblVisitorsVisaApplication.LoadCharactorDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentVisitorsVisaApplicationCharactorDeclarationList);
        }

        public override Task<entVisitorsVisaApplicationDeclarationList> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entVisitorsVisaApplicationDeclarationList lentVisitorsVisaApplicationDeclarationList = new entVisitorsVisaApplicationDeclarationList(); 
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lentVisitorsVisaApplicationDeclarationList = lblVisitorsVisaApplication.LoadApplicationDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentVisitorsVisaApplicationDeclarationList);
        }

        public override Task<entPermitApplication> LoadCharactorDeclarationComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.LoadCharactorDeclarationComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());

        }



        public override Task<entStringData> checktheNationalityIsExemptedforVisitorsVisa(entStringData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (!string.IsNullOrWhiteSpace(request.Data))
                {
                    blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(new busPermitApplication());
                    lentStringData=lblVisitorsVisaApplication.checktheNationalityIsExemptedforVisitorsVisa(request);
                }
                
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }


        public override Task<entPermitApplication> SaveCharactorDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.SaveCharactorDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SubmitVisitorsVisaPermitApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {

                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.SubmitVisitorsVisaPermitApplication();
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


        public override Task<entVisitorsVisaApplicationPrimaryApplicantDependentsDetail> CreateVisitorsVisaApplicationPrimaryApplicantDependentsDetail(Empty request, ServerCallContext context)
        {
            busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            try
            {
                lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetProto());
        }


        public override Task<entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList> SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entVisitorsVisaApplicationPrimaryApplicantDependentsDetail aentVisitorsVisaApplicationPrimaryApplicantDependentsDetail, ServerCallContext context)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails = new List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>();
            busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetBus(aentVisitorsVisaApplicationPrimaryApplicantDependentsDetail);
                blVisitorsVisaApplicationPrimaryApplicantDependentsDetail lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new blVisitorsVisaApplicationPrimaryApplicantDependentsDetail(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail);
                lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails=lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail.SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail();    
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails));
        }


        public override Task<entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList> LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData, ServerCallContext context)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails = new List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>();
            busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if(aentLongData.Data > 0)
                {
                    blVisitorsVisaApplicationPrimaryApplicantDependentsDetail lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new blVisitorsVisaApplicationPrimaryApplicantDependentsDetail(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail);
                    lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails = lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail.LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetail(aentLongData.Data);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails));
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList> DeleteVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData, ServerCallContext context)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails = new List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>();
            busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            try
            {

                if (aentLongData.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id = aentLongData.Data;
                    blVisitorsVisaApplicationPrimaryApplicantDependentsDetail lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new blVisitorsVisaApplicationPrimaryApplicantDependentsDetail(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail);
                    lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails = lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail.DeleteVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails));
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantDependentsDetail> OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entLongData request, ServerCallContext context)
        {
            busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if(request.Data > 0)
                {
                    lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id = request.Data;
                    blVisitorsVisaApplicationPrimaryApplicantDependentsDetail lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new blVisitorsVisaApplicationPrimaryApplicantDependentsDetail(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail);
                    lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail.OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetProto());
        }


        public override Task<entVisitorsVisaApplicationGroup> CreateVisitorsVisaGroup(Empty request, ServerCallContext context)
        {
            busVisitorsVisaApplicationGroup lbusVisitorsVisaApplicationGroup = new busVisitorsVisaApplicationGroup();
            try
            {
                lbusVisitorsVisaApplicationGroup = new busVisitorsVisaApplicationGroup();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationGroup.GetProto());
        }


        public override Task<entVisitorsVisaApplicationGroup> OpenVisitorsVisaGroup(entStringData request, ServerCallContext context)
        {
            busVisitorsVisaApplicationGroup lbusVisitorsVisaApplicationGroup = new busVisitorsVisaApplicationGroup();
            try
            {
                if(request.Data != null)
                {
                    lbusVisitorsVisaApplicationGroup.idoBase.visitors_visa_group_ref_no = request.Data;
                    blVisitorsVisaApplicationGroup lblVisitorsVisaApplicationGroup = new blVisitorsVisaApplicationGroup(lbusVisitorsVisaApplicationGroup);
                    lblVisitorsVisaApplicationGroup.LoadVisitorsVisaGroup();
                }         
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationGroup.GetProto());
        }

        public override Task<entVisitorsVisaApplicationGroup> SaveVisitorsVisaGroup(entVisitorsVisaApplicationGroup request, ServerCallContext context)
        {
            busVisitorsVisaApplicationGroup lbusVisitorsVisaApplicationGroup = new busVisitorsVisaApplicationGroup();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusVisitorsVisaApplicationGroup.GetBus(request);
                blVisitorsVisaApplicationGroup lblVisitorsVisaApplicationGroup = new blVisitorsVisaApplicationGroup(lbusVisitorsVisaApplicationGroup);
                lblVisitorsVisaApplicationGroup.SaveVisitorsVisaGroup();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationGroup.GetProto());
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> CreateVisitorsVisaApplicantContactPersonDetailsInFiji(Empty request, ServerCallContext context)
        {
            busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.GetProto());
        }


        public override Task<entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList> SaveVisitorsVisaApplicantContactPersonDetailsInFiji(entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji aentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji, ServerCallContext context)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = new List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>();
            busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.GetBus(aentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);
                blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lblVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);
                lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = lblVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.SaveVisitorsVisaApplicantContactPersonDetailsInFiji();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis));
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList> LoadVisitorsVisaApplicantContactPersonDetailsInFiji(entLongData request, ServerCallContext context)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = new List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>();
            busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                if(request.Data > 0)
                {
                    blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lblVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);
                    lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis=lblVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.LoadVisitorsVisaApplicantContactPersonDetailsInFiji(request.Data);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis));
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList> DeleteVisitorsVisaApplicantContactPersonDetailsInFiji(entLongData request, ServerCallContext context)
        {

            List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = new List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>();
            busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.visitors_visa_application_primary_applicant_contact_detail_in_fiji_id = request.Data;
                    blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lblVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);
                    lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = lblVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.DeleteVisitorsVisaApplicantContactPersonDetailsInFiji();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis));

        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> OpenVisitorsVisaApplicantContactPersonDetailsInFiji(entLongData request, ServerCallContext context)
        {
            busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                if(request.Data > 0)
                {
                    lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.visitors_visa_application_primary_applicant_contact_detail_in_fiji_id = request.Data;
                    blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lblVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);
                    lblVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.OpenVisitorsVisaApplicantContactPersonDetailsInFiji();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.GetProto());
        }

        public override Task<entVisitorsVisaApplicationDocuments> UploadDocumentusingReferenceType(entVisitorsVisaApplicationDocuments request, ServerCallContext context)
        {
            busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusVisitorsVisaApplicationDocuments.GetBus(request);
                lbusVisitorsVisaApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(lbusVisitorsVisaApplicationDocuments);
                lblVisitorsVisaApplicationDocuments.UploadDocumentusingReferenceType();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationDocuments.GetProto());
        }


        public override Task<entVisitorsVisaApplicationDocumentsList> DeleteApplicationDocumentBasedOnParameter(entVisitorsVisaDocumentDelete aentDocumentDelete, ServerCallContext context)
        {
            busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail = new busVisitorsVisaApplicationDocumentDetail();
            entVisitorsVisaApplicationDocumentsList lentVisitorsVisaApplicationDocumentsList = new entVisitorsVisaApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusVisitorsVisaApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (aentDocumentDelete.DocmentDetailId > 0)
                {
                    lbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id = aentDocumentDelete.DocmentDetailId;

                    blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(lbusVisitorsVisaApplicationDocumentDetail);
                    lblVisitorsVisaApplicationDocumentDetail.OpenVisitorsVisaAppDocumentDetail();
                    lblVisitorsVisaApplicationDocumentDetail.DeleteVisitorsVisaAppDocumentFile();
                    lblVisitorsVisaApplicationDocumentDetail.DeleteVisitorsVisaAppDocumentDetail();

                    blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                    lbusPermitApplication = lblVisitorsVisaApplication.LoadPermitApplicationByVisitorsVisaApplicationId(aentDocumentDelete.VisitorsVisaApplicationId);

                    blVisitorsVisaApplication llblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                    llblVisitorsVisaApplication.OpenVisitorVisaApplication();
                    
                    if (lbusPermitApplication != null)
                    {
                        if (aentDocumentDelete.VisitorsVisaApplicationId > 0 && aentDocumentDelete.SourceId > 0 && aentDocumentDelete.SourceValue != null)
                        {
                            if (!string.IsNullOrWhiteSpace(aentDocumentDelete.DateOfBirth))
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = Convert.ToDateTime(aentDocumentDelete.DateOfBirth);

                            }
                            else
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = null;
                            }
                             lentVisitorsVisaApplicationDocumentsList = llblVisitorsVisaApplication.LoadDocumentBasedonReferenceTypeAfterDelete(aentDocumentDelete.VisitorsVisaApplicationId, aentDocumentDelete.SourceId, aentDocumentDelete.SourceValue);
                        }
                    }

                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentVisitorsVisaApplicationDocumentsList);
        }

        public override Task<entByteData> PrintCharacterDeclarationPDF(entPermitApplication request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                byte[] larray = lblPermitApplication.PrintCharacterDeclaration();
                lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        public override Task<entPermitApplication> LoadPermitDetailsForVisitorsVisaExtension(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.LoadPermitDetailsForVisitorsVisaExtension();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> CreateVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(Empty request, ServerCallContext context)
        {
            busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
            try
            {
                lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.GetProto());
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList> SaveVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail request, ServerCallContext context)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>();
            busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.GetBus(request);
                blVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lblVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new blVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail);
                lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = lblVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.SaveVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail));
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList> LoadVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(entLongData request, ServerCallContext context)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>();
            busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
            try
            {
               
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail));
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList> DeleteVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(entLongData request, ServerCallContext context)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>();
            busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase.visitors_visa_application_primary_applicant_previous_travel_detail_id = request.Data;
                    blVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lblVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new blVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail);
                    lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = lblVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.DeleteVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.GetProto(lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail));
        }

        public override Task<entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> OpenVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(entLongData request, ServerCallContext context)
        {
            busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
            try
            {
                if(request.Data > 0)
                {
                    lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase.visitors_visa_application_primary_applicant_previous_travel_detail_id = request.Data;
                    blVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lblVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new blVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail);
                    lblVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.OpenVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
                }          
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.GetProto());
        }

        public override Task<entDDLData> LoadDDLNameOfApplicantNameAndDependentName(entLongData request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                if (request.Data > 0)
                {
                    entDDL lentDDL = new entDDL().LoadDDLNameOfApplicantNameAndDependentName("DDLApplicantAndDependentName", request.Data);
                    lentDDLData.Data.Add(lentDDL);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }


        public override Task<entStringData> CheckPermitNoForVisitorsVisaExtension(entStringData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if(!string.IsNullOrWhiteSpace(request.Data))
                {
                    blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                    lentStringData = lblVisitorsVisaApplication.CheckPermitNoForVisitorsVisaExtension(request);
                }    
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        public override Task<entByteData> PrintAppliedPermitApplication(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintVisitorsVisaPermitApplication();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }


        public override Task<entVisitorsVisaApplicationSearch> CreateNewVisitorVisaApplicationSearch(Empty request, ServerCallContext context)
        {
            busVisitorsVisaApplicationSearch lbusVisitorsVisaApplicationSearch = new busVisitorsVisaApplicationSearch();
            try
            {
                lbusVisitorsVisaApplicationSearch = new busVisitorsVisaApplicationSearch();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationSearch.GetProto());
        }

        public override Task<entVisitorsVisaApplicationSearchResult> SearchVisitorVisaApplication(entVisitorsVisaApplicationSearch aentVisitorsVisaApplicationSearch, ServerCallContext context)
        {
            entVisitorsVisaApplicationSearchResult lentVisitorsVisaApplicationSearchResult = new entVisitorsVisaApplicationSearchResult();
            try
            {
                busVisitorsVisaApplicationSearch lbusVisitorsVisaApplicationSearch = new busVisitorsVisaApplicationSearch();
                lbusVisitorsVisaApplicationSearch.GetBus(aentVisitorsVisaApplicationSearch);

                busVisitorsVisaApplicationSearchSet lbusVisitorsVisaApplicationSearchSet = new busVisitorsVisaApplicationSearchSet();
                busSearchResultSet<busVisitorsVisaApplicationSearchSet> result = new busSearchResultSet<busVisitorsVisaApplicationSearchSet>();

                if (lbusVisitorsVisaApplicationSearch.permit_type_value == PermitApplicationConstants.PermitApplicationType.VisitorsVisaPermitExtension)
                {
                    lbusVisitorsVisaApplicationSearch.permit_category_value = PermitApplicationConstants.PermitApplication.Visitors_Visa_category;
                    lbusVisitorsVisaApplicationSearch.application_type_value = PermitApplicationConstants.PermitApplication.Application_Extention;
                    lbusVisitorsVisaApplicationSearch.permit_type_value = string.Empty;
                }

                if (string.IsNullOrEmpty(lbusVisitorsVisaApplicationSearch.isortcolumn))
                {
                    lbusVisitorsVisaApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                    lbusVisitorsVisaApplicationSearch.Ascending = false;
                }
                result = blBase.SearchResultSetByPage<busVisitorsVisaApplicationSearchSet, busVisitorsVisaApplicationSearch>(lbusVisitorsVisaApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentVisitorsVisaApplicationSearchResult.PlstentVisitorsVisaApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentVisitorsVisaApplicationSearchResult.TotalCount = result.TotalCount;
                    lentVisitorsVisaApplicationSearchResult.PageNumber = result.PageNumber;
                    lentVisitorsVisaApplicationSearchResult.PageSize = result.PageSize;
                }

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentVisitorsVisaApplicationSearchResult);
        }

        public override Task<entByteData> PrintPermitLetterForVisitorsVisa(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPermitLetterForVisitorsVisa();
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

        public override Task<entByteData> PrintRejectionVisitorsVisa(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintRejectionVisitorsVisa();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        public override Task<entVisitorsVisaApplicationDocuments> DeleteApplicationAdditonalInfoDocument(entLongData aentLongData, ServerCallContext context)
        {
            busVisitorsVisaApplicationDocumentDetail LbusVisitorsVisaApplicationDocumentDetail = new busVisitorsVisaApplicationDocumentDetail();
            busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                busWorkPermitApplication lbusWorkPermitApplication = new busWorkPermitApplication();
                LbusVisitorsVisaApplicationDocumentDetail.errorMsgList = new List<uMessage>();
                LbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id = aentLongData.Data;

                blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(LbusVisitorsVisaApplicationDocumentDetail);
                lblVisitorsVisaApplicationDocumentDetail.OpenVisitorsVisaApplicationDocumentsDetail();

                if(LbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_documents_id > 0)
                {
                    lbusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id = LbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_documents_id;
                }
                lblVisitorsVisaApplicationDocumentDetail.DeleteVisitorsVisaAppDocumentFile();
                lblVisitorsVisaApplicationDocumentDetail.DeleteVisitorsVisaAppDocumentDetail();


                blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(lbusVisitorsVisaApplicationDocuments);

                if (LbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_documents_id > 0)
                {
                    lblVisitorsVisaApplicationDocuments.OpenVisitorsVisaApplicationDocuments();
                    lblVisitorsVisaApplicationDocuments.LoadDocumentDetailBasedobDocumentId();
                }

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationDocuments.GetProto());
        }



        #region Appeal

        public override Task<entPermitApplication> ApplyAppealApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            lbusPermitApplication.GetBus(request);
            blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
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

        public override Task<entPermitApplication> LoadAppealApplication(entLongData request, ServerCallContext context)
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = request.Data;
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.OpenVisitorVisaApplication();
                lblVisitorsVisaApplication.SetRejectedApplicationNUmber();
                lblVisitorsVisaApplication.CalculateTATFromaWorkFlow();
                return Task.FromResult(lbusPermitApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }

        public override Task<entListString> LoadRejectionReason(entLongData request, ServerCallContext context)
        {
            entListString lentStringData = new entListString();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                if (request.Data > 0)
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
    }
}
