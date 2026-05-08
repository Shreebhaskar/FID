using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using CommonEntity;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalBusinessLogics;
using ExternalBusinessLogics.Permit_Application.Work_Permit_Application;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using IBMSIntegrationEntity;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using static ApplicationConstants.PermitApplicationConstants;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blVisitorsVisaApplication : blPermitApplication
    {
        public busPermitApplication ibusPermitApplication { get; set; }
        public blVisitorsVisaApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(ibusPermitApplication.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            iDLBase.UpdateConfigValueDescription();
            ibusPermitApplication.idoBase.old_value = string.Empty;
            ibusPermitApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusPermitApplication.idoBase);
            return base.BeforeSave();
        }


        public void CreateNewVisitorsVisaPermitApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;

                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientHomeAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientPostalHomeAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientOccupaionAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientIntendedEntensionResidentialFijiAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress = new srvMasterServiceUtility().CreateNewAddress();


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveVisitorVisaApplication()
        {
            try
            {
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(ibusPermitApplication);

                if (lblVisitorsVisaApplication != null)
                {
                    lblVisitorsVisaApplication.SavePermitApplication();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SavePermitApplication()
        {
            try
            {
                if(ibusPermitApplication.idoBase.application_type_value == "NEW")
                {
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.step_no))
                    {

                        switch (ibusPermitApplication.idoBase.step_no)
                        {
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimryApplicant:
                                {
                                    SavePrimaryApplicantDetail();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PassportrDetail:
                                {
                                    SavePrimaryApplicantpassportDetail();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.ApplicantOccupationDetails:
                                {
                                    SaveVisitorVisaPrimaryApplicantOccupationDetails();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.ApplicantDependentsDetails:
                                {
                                    SaveApplicantDependentsDetails();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.StayDetailsInfiji:
                                {
                                    SaveVisitorsVisaApplicantStayDetailsInFiji();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimaryApplicantTravelDetails:
                                {
                                    SaveVisitorsVisaApplicantTravelDetails();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimaryApplicantContactMemberinFiji:
                                {
                                    SaveVisitorsVisaApplicantContactDetailsInFijiFlag();
                                    break;
                                }

                            case PermitApplicationConstants.VisitorsVisaPermitSteps.AdditionalInfo:
                                {
                                    SaveVisitorsVisaApplicantAdditionalInfo();
                                    break;
                                }
                            case PermitApplicationConstants.StudyPermitSteps.PIDocumentDetails:
                                {
                                    SaveVisitorsVisaPiUpliftDocumentInfo();
                                    break;
                                }
                        }
                    }
                }
                else if (ibusPermitApplication.idoBase.application_type_value == "EXTEN")
                {
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.step_no))
                    {

                        switch (ibusPermitApplication.idoBase.step_no)
                        {
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimryApplicant:
                                {
                                    SavePrimaryApplicantDetail();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PassportrDetail:
                                {
                                    SaveVisitorsVisaExtensionPrimaryApplicantpassportDetail();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimaryApplicantAddressinFiji:
                                {
                                    SavePrimaryApplicantAddressInFiji();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.ExtensionPermitDetails:
                                {
                                    SaveVisitorsVisaExtensionPermitDetails();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.ExtensionFinancialDetails:
                                {
                                    SaveVisitorsVisaExtensionFinancialDetails();
                                    break;
                                }

                            case PermitApplicationConstants.VisitorsVisaPermitSteps.AdditionalInfo:
                                {
                                    SaveVisitorsVisaApplicantAdditionalInfo();
                                    break;
                                }

                            case PermitApplicationConstants.VisitorsVisaPermitSteps.requiredInfo:
                                {
                                    SaveVisitorsVisaRequiredInfoComments();
                                    break;
                                }

                            case PermitApplicationConstants.VisitorsVisaPermitSteps.MedicalDetails:
                                {
                                    SaveVisitorsVisaExtensionMedicalDetails();
                                    break;
                                }
                            case PermitApplicationConstants.StudyPermitSteps.PIDocumentDetails:
                                {
                                    SaveVisitorsVisaPiUpliftDocumentInfo();
                                    break;
                                }
                        }
                    }
                }

                
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveVisitorsVisaPiUpliftDocumentInfo()
        {
            try
            {
                Save();
                if (ibusPermitApplication.idoBase.is_pi_uplift_applied == "Y")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase != null)
                    {

                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value;
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_PI_uplift;

                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.visitors_visa_application_id = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id;

                        blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments);
                        lblVisitorsVisaApplicationDocuments.SaveVisitorsVisaApplicationDocuments();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SaveVisitorsVisaApplicantAdditionalInfo()
        {
            try
            {
                blVisitorsVisaApplicationInformation lblVisitorsVisaApplicationInformation = new blVisitorsVisaApplicationInformation(ibusPermitApplication.ibusVisitorsVisaApplication);
                lblVisitorsVisaApplicationInformation.SaveVisitorsVisaApplication();


                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase != null)
                {

                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value;
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;

                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_id = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id;

                    blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments);
                    lblVisitorsVisaApplicationDocuments.SaveVisitorsVisaApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveVisitorsVisaRequiredInfoComments()
        {
            try
            {
                if (ibusPermitApplication.ibusAppealApplicationRequiredInformation != null && ibusPermitApplication.ibusAppealApplicationRequiredInformation.idoBase != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blAppealApplicationRequiredInformation lblAppealApplicationRequiredInformation = new blAppealApplicationRequiredInformation(ibusPermitApplication.ibusAppealApplicationRequiredInformation);
                    lblAppealApplicationRequiredInformation.Save();

                    if (ibusPermitApplication.ibusAppealApplicationRequiredInformation != null && ibusPermitApplication.ibusAppealApplicationRequiredInformation.idoBase.APPEAL_APPLICATION_REQUIRED_INFORMATION_ID > 0)
                    {
                        if (ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusVisitorsVisaApplicationDocuments.Count >0 && ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusVisitorsVisaApplicationDocuments != null)
                        {
                            foreach (var obj in ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusVisitorsVisaApplicationDocuments)
                            {
                                blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(obj);
                                lblVisitorsVisaApplicationDocuments.SaveVisitorsVisaApplicationDocuments();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveVisitorsVisaExtensionMedicalDetails()
        {
            ibusPermitApplication.errorMsgList = new List<uMessage>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.ibusVisitorsVisaApplication != null &&
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail != null)
                {

                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                    {
                        if (ibusPermitApplication.errorMsgList != null || ibusPermitApplication.errorMsgList.Count > 0)
                        {
                            ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.
                                ibusVisitorsPermitEntensionMedicalDetail.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.
                                ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                            ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress);


                            if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress.AddressId > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.idoBase.hospital_address_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress.AddressId;
                            }

                            blVisitorsPermitEntensionMedicalDetail lblVisitorsPermitEntensionMedicalDetail = new blVisitorsPermitEntensionMedicalDetail(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail);
                            lblVisitorsPermitEntensionMedicalDetail.SaveVisitorsPermitEntensionMedicalDetail();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        public virtual void SavePrimaryApplicantDetail()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveVisitorsVisaPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SavePrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                //ValidateDatawithIBMS(); Emplimented later by kathir
                ValidatePassportnumberforVisitorsVisapendingApplication();

                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null)


                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        base.SaveVisitorsVisaPrimaryApplicantpassportDetail();
                        //base.SaveVisitorsVisaPreviousPassportDetail();
                    }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal virtual void ValidatePassportnumberforVisitorsVisapendingApplication()
        {
            if (ibusPermitApplication.errorMsgList == null)
                ibusPermitApplication.errorMsgList = new List<uMessage>();
            try
            {  
                DataSet ldt = dlBase.SelectSP("APP_SP_VALIDATE_VISA_PENDING_APPLICATION_for_PASSPORTNUMBER",
                new string[] { "@PASSPORT_NUMBER", "@NATIONALITY_VALUE", "@VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                new object[] {ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.nationality_value,
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id});

                if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[0] != null)
                {
                    busPermitApplication lbusPermitApplication = GetList<busPermitApplication>(ldt.Tables[0]).FirstOrDefault();

                    if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        if(ibusPermitApplication.idoBase.application_type_value == "NEW")
                        {
                            uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3556), errorMsgType = messageType.Error };
                            ibusPermitApplication.errorMsgList.Add(umsg);
                        }
                        else
                        {
                            uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3524), errorMsgType = messageType.Error };
                            ibusPermitApplication.errorMsgList.Add(umsg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveVisitorsVisaExtensionPrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                ValidatePassportnumberforVisitorsVisapendingApplication();

                // load and validate with IDMS
                LoadPermitDetailsForVisitorsVisaExtension();


                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null)


                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        base.SaveVisitorsVisaPrimaryApplicantpassportDetail();
                    }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public entDDLData LoadVisitorVisaDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string Is_qualified = "N";
                string Permit_type_value = string.Empty;
                if(ibusPermitApplication.idoBase.permit_type_value == "HOLVV")
                {
                    if(ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CREWM" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "MEDCL")
                    {
                        Permit_type_value = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value;
                    }
                    else
                    {
                        Permit_type_value = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value;
                    }
                }
                else if (ibusPermitApplication.idoBase.permit_type_value == "BUSVV")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CREFI" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CREWM")
                    {
                        Permit_type_value = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value;
                    }
                    else
                    {
                        Permit_type_value = ibusPermitApplication.idoBase.permit_type_value;
                    }
                }
                else
                {
                    Permit_type_value =ibusPermitApplication.idoBase.permit_type_value;
                }
   
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisitorsVisaDocumentsBasedOnReferTypefromMaster",
               new string[] { "@PERMIT_TYPE", "@PERMIT_SUBTYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED"},
                    new object[] { Permit_type_value, ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value ,ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified});
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("primaryApplicant", ldtset.Tables[0]);
      
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value != "CONEV" && ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value != "SPREC")
                    {
                        entDDL llentDDL = new entDDL();
                        llentDDL.Key = "primaryApplicant";
                        // Filter out items with the specific constant text
                        llentDDL.Value.AddRange(lentDDL.Value.Where(x => x.Constant != "IVLCM").ToList());
                        lentDDLData.Data.Add(llentDDL);
                    }
                    else
                    {
                        lentDDLData.Data.Add(lentDDL);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentDDLData;
        }

        public entStringData checktheNationalityIsExemptedforVisitorsVisa(entStringData request)
        {
            entStringData lentStringData = new entStringData();
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            try
            {
                lentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigIdConfigValue(IndividualUserConstants.IndividualRegistration.Natinality_Id, request.Data);
                if(lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    entConfigMetaData lentConfigMetaData= lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == "IsExemptedForVisitorsVisa").FirstOrDefault();

                    if(lentConfigMetaData != null)
                    {
                        if (lentConfigMetaData.MetaDataValue == "Y")
                        {
                            string Msg = AdminWrapper.GetMessageBasedOnMessageNo(3541);
                            lentStringData.Msg = new entIEMessage();

                            entMsgDetail lentMsgDetail = new entMsgDetail();
                            lentMsgDetail.MsgDescription = Msg;
                            lentMsgDetail.MsgID = 2;
                            lentMsgDetail.MsgType = entMessageType.Information;
                            lentStringData.Msg.ErrorMessage.Add(lentMsgDetail);

                            if (lentStringData.Msg.ErrorMessage != null && lentStringData.Msg.ErrorMessage.Count > 0)
                            {
                                lentStringData.Msg.HasError = true;
                            }

                            lentStringData.Data = lentConfigMetaData.MetaDataValue;

                        }
                        else
                        {
                            lentStringData.Data = lentConfigMetaData.MetaDataValue;
                        }
                    }

                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentStringData;
        }


        public entVisitorsVisaApplicationCharactorDeclarationList LoadCharactorDeclarationBasedonReferenceType()
        {
            long sourceid = 0;
            string sourcetype = string.Empty;
            entVisitorsVisaApplicationCharactorDeclarationList lentVisitorsVisaApplicationCharactorDeclarationList = new entVisitorsVisaApplicationCharactorDeclarationList();
            try
            {
                List<busVisitorsVisaApplicationCharactorDeclaration> lstbusVisitorsVisaApplicationCharactorDeclaration = new List<busVisitorsVisaApplicationCharactorDeclaration>();

                if (ibusPermitApplication.ibusVisitorsVisaApplication != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }



                    lstbusVisitorsVisaApplicationCharactorDeclaration = dlBase.Select<busVisitorsVisaApplicationCharactorDeclaration>(
                                new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { sourceid, sourcetype }).ToList();
                }

                if (lstbusVisitorsVisaApplicationCharactorDeclaration == null || lstbusVisitorsVisaApplicationCharactorDeclaration.Count == 0)
                {
                    string Is_qualified = "N";

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllCharactorDeclarationBasedOnReferenceTypefromMaster", new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                                {
                                    busVisitorsVisaApplicationCharactorDeclaration lbusVisitorsVisaApplicationCharactorDeclaration = new busVisitorsVisaApplicationCharactorDeclaration();

                                    if (lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"] != DBNull.Value)
                                    {
                                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.permit_master_character_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"].ToString());
                                    }
                                    if (lDataRow["DECLARATION"] != DBNull.Value)
                                    {
                                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    }
                                    if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                    {
                                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                    }
                                    lstbusVisitorsVisaApplicationCharactorDeclaration.Add(lbusVisitorsVisaApplicationCharactorDeclaration);
                                }
                            }
                        }
                    }
                }


                if (lstbusVisitorsVisaApplicationCharactorDeclaration != null && lstbusVisitorsVisaApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusVisitorsVisaApplicationCharactorDeclaration)
                    {
                        lentVisitorsVisaApplicationCharactorDeclarationList.PlstentVisitorsVisaApplicationCharactorDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentVisitorsVisaApplicationCharactorDeclarationList;
        }

        public void SaveCharactorDeclarationWithComments()
        {
            try
            {
                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationCharactorDeclaration != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (busVisitorsVisaApplicationCharactorDeclaration lbusVisitorsVisaApplicationCharactorDeclaration  in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationCharactorDeclaration)
                    {
                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                        blVisitorsVisaApplicationCharactorDeclaration lblVisitorsVisaApplicationCharactorDeclaration = new blVisitorsVisaApplicationCharactorDeclaration(lbusVisitorsVisaApplicationCharactorDeclaration);
                        lblVisitorsVisaApplicationCharactorDeclaration.SaveCharacterDeclaration();
                    }
                }


                //Character Declaration Comments
                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments != null && !string.IsNullOrWhiteSpace(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.comments))
                {
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                    blVisitorsVisaApplicationCharactorDeclarationComments lblVisitorsVisaApplicationCharactorDeclarationComments = new blVisitorsVisaApplicationCharactorDeclarationComments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments);
                    lblVisitorsVisaApplicationCharactorDeclarationComments.SaveDeclarationComment();

                }
                else
                {
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                    blVisitorsVisaApplicationCharactorDeclarationComments lblVisitorsVisaApplicationCharactorDeclarationComments = new blVisitorsVisaApplicationCharactorDeclarationComments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments);
                    lblVisitorsVisaApplicationCharactorDeclarationComments.DeleteVisitorsVisaApplicationCharactorDeclarationComments();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entVisitorsVisaApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entVisitorsVisaApplicationDeclarationList lstentVisitorsVisaApplicationDeclarationList = new entVisitorsVisaApplicationDeclarationList();
            List<busVisitorsVisaApplicationDeclaration> lstbusVisitorsVisaApplicationDeclaration = new List<busVisitorsVisaApplicationDeclaration>();
            try
            {
                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication != null &&
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null
                        && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null &&
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                    {
                        lstbusVisitorsVisaApplicationDeclaration = dlBase.Select<busVisitorsVisaApplicationDeclaration>(
                                    new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();

                    }
                }
                if (lstbusVisitorsVisaApplicationDeclaration == null || lstbusVisitorsVisaApplicationDeclaration.Count == 0)
                {
                    string Is_qualified = "N";
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllApplicationDeclarationBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                       new object[] { ibusPermitApplication.idoBase.Reference_Type,ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified,
                           ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            List<busMasterApplicationDeclaration> lstbusMasterApplicationDeclaration = blBase.GetList<busMasterApplicationDeclaration>(ldtset.Tables[0]).ToList();


                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busVisitorsVisaApplicationDeclaration lbusVisitorsVisaApplicationDeclaration = new busVisitorsVisaApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();


                                    // if (lbusInvestorPermitApplicationDeclaration.idoBase.declaration != null && lbusInvestorPermitApplicationDeclaration.idoBase.declaration.Contains("{0}") && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null &&
                                    //ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                                    //ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null &&
                                    //ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                                    // {
                                    //     string FUllName = "<b>" + ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                    //         ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname + "</b>";
                                    //     lbusInvestorPermitApplicationDeclaration.idoBase.declaration = string.Format(lbusInvestorPermitApplicationDeclaration.idoBase.declaration, FUllName);
                                    // }
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusVisitorsVisaApplicationDeclaration.Add(lbusVisitorsVisaApplicationDeclaration);
                            }

                        }
                    }
                }

                if (lstbusVisitorsVisaApplicationDeclaration != null && lstbusVisitorsVisaApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusVisitorsVisaApplicationDeclaration)
                    {
                        lstentVisitorsVisaApplicationDeclarationList.PentVisitorsVisaApplicationDeclaration.Add(obj.GetProto());
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentVisitorsVisaApplicationDeclarationList;
        }

        public void OpenVisitorVisaApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();

                    if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Visitors_Visa_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
                            new object[] { ibusPermitApplication.idoBase.permit_application_id });
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                        {
                            // Assigned Officer History
                            if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                            {
                                ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory = blBase.GetList<busPermitApplicationAssignedOfficerHistory>(ldtset.Tables[1]).ToList();
                                foreach (var officerHistory in ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory)
                                {
                                    officerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_by);
                                    officerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_to);
                                }
                            }

                            // Status History
                            if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                            {
                                ibusPermitApplication.ilstbusPermitApplicationStatusHistory = blBase.GetList<busPermitApplicationStatusHistory>(ldtset.Tables[2]).ToList();
                                if (ibusPermitApplication.ilstbusPermitApplicationStatusHistory != null && ibusPermitApplication.ilstbusPermitApplicationStatusHistory.Count > 0)
                                {
                                    foreach (var statusHistory in ibusPermitApplication.ilstbusPermitApplicationStatusHistory)
                                    {
                                        statusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(statusHistory.idoBase.changed_by);
                                    }
                                }
                            }
                            //visiitor visa application
                            if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication = blBase.GetList<busVisitorsVisaApplication>(ldtset.Tables[4]).FirstOrDefault();
                            }


                            List<busVisitorsVisaApplicationDocuments> lstApplicantionDOc = new List<busVisitorsVisaApplicationDocuments>();
                            List<busVisitorsVisaApplicationDocumentDetail> lstApplicationDocDetail = new List<busVisitorsVisaApplicationDocumentDetail>();

                            if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                            {
                                lstApplicantionDOc = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[5]).ToList();

                            }

                            if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                            {
                                lstApplicationDocDetail = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[6]).ToList();
                            }

                            // Primary Applicant details
                            if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantDetail>(ldtset.Tables[7]).FirstOrDefault();

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientHomeAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientHomeAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.current_residential_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientPostalHomeAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.current_residential_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientPostalHomeAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.occupation_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientOccupaionAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.occupation_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientOccupaionAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.extension_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientIntendedEntensionResidentialFijiAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.extension_fiji_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientIntendedEntensionResidentialFijiAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.residing_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientResidingResidentialAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.residing_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientResidingResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.residing_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientResidingPostalAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.residing_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientResidingPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null)
                                {
                                    //Document
                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                                    {
                                        if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                        {
                                            ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationDocument = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                            if (ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationDocument != null && ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationDocument.Count > 0 && lstApplicationDocDetail != null)
                                            {
                                                foreach (var documents in ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationDocument)
                                                {
                                                    documents.ilstbusVisitorsVisaApplicationDocumentDetails = lstApplicationDocDetail
                                                        .Where(x => x.idoBase.visitors_visa_application_documents_id == documents.idoBase.visitors_visa_application_documents_id).ToList();

                                                    foreach (var docDetail in documents.ilstbusVisitorsVisaApplicationDocumentDetails)
                                                    {
                                                        if (docDetail.ientDocumentFile == null)
                                                            docDetail.ientDocumentFile = new entDocumentFile();
                                                       docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                                    }
                                                }

                                            }
                                        }
                                    }

                                }
                                // Primary Applicant details dependent
                                if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[8]).ToList();
                                }

                                if (ldtset.Tables[9] != null && ldtset.Tables[9].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationGroup = blBase.GetList<busVisitorsVisaApplicationGroup>(ldtset.Tables[9]).FirstOrDefault();
                                }

                                if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantStayDetail>(ldtset.Tables[10]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.stay_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.ientStayAddressInFiji = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.stay_address_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.ientStayAddressInFiji = new entAddress();
                                    }
                                }

                                if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>(ldtset.Tables[11]).ToList();
                                }

                                if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionApplicationDetail = blBase.GetList<busVisitorsPermitEntensionApplicationDetail>(ldtset.Tables[12]).FirstOrDefault();
                                }

                                if (ldtset.Tables[13] != null && ldtset.Tables[13].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionFinancialDetail = blBase.GetList<busVisitorsPermitEntensionFinancialDetail>(ldtset.Tables[13]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionFinancialDetail.idoBase.financial_datails_value != null)
                                    {
                                        string[] values = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionFinancialDetail.idoBase.financial_datails_value.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

                                        entConfigValue lentConfigValue = new entConfigValue();
                                        List<string> strings = new List<string>();

                                        // Iterate over each value
                                        foreach (string value in values)
                                        {
                                            lentConfigValue = new entConfigValue();
                                            lentConfigValue = AdminWrapper.GetConfigValueByConfigIdandConfigConst(4057, value);
                                            
                                            if (lentConfigValue != null)
                                            {
                                                string description = lentConfigValue.ConfigConstDescription;
                                                strings.Add(description);

                                                
                                            }
                                        }
                                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionFinancialDetail.idoBase.financial_datails_description = string.Join(", ", strings);
                                    }

                                }

                                if (ldtset.Tables[14] != null && ldtset.Tables[14].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>(ldtset.Tables[14]).ToList();


                                    if(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
                                    {
                                        foreach(var obj in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
                                        {
                                            if(obj.idoBase.contact_person_residential_address_id > 0)
                                            {

                                                obj.icontact_person_residential_address = OpenAddress(obj.idoBase.contact_person_residential_address_id);            
                                            }
                                        }
                                    }                        
                                }

                                if (ldtset.Tables[15] != null && ldtset.Tables[15].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationDeclaration = blBase.GetList<busVisitorsVisaApplicationDeclaration>(ldtset.Tables[15]).ToList();
                                }

                                if (ldtset.Tables[16] != null && ldtset.Tables[16].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationCharactorDeclaration = blBase.GetList<busVisitorsVisaApplicationCharactorDeclaration>(ldtset.Tables[16]).ToList();
                                }

                                if (ldtset.Tables[17] != null && ldtset.Tables[17].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments = blBase.GetList<busVisitorsVisaApplicationCharactorDeclarationComments>(ldtset.Tables[17]).FirstOrDefault();
                                }

                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusReceipt = blBase.GetList<busReceipt>(ldtset.Tables[18]).FirstOrDefault();
                                }

                                if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[20]).FirstOrDefault();

                                }

                                if (ldtset.Tables[21] != null && ldtset.Tables[21].Rows.Count > 0)
                                {
                                    List<busVisitorsVisaApplicationDocumentDetail> lstApplicationDocDetaill = new List<busVisitorsVisaApplicationDocumentDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[21]).ToList();

                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments != null && lstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails = lstApplicationDocDetaill
                                            .Where(x => x.idoBase.visitors_visa_application_documents_id == ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }


                                if (ldtset.Tables[22] != null && ldtset.Tables[22].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation = blBase.GetList<busAppealApplicationRequiredInformation>(ldtset.Tables[22]).FirstOrDefault();
                                }

                                if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[23]).FirstOrDefault();

                                }

                                if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                                {
                                    List<busVisitorsVisaApplicationDocumentDetail> lstApplicationDocDetaillReq = new List<busVisitorsVisaApplicationDocumentDetail>();
                                    lstApplicationDocDetaillReq = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[24]).ToList();

                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments != null && lstApplicationDocDetaillReq != null)
                                    {
                                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments.ilstbusVisitorsVisaApplicationDocumentDetails = lstApplicationDocDetaillReq
                                            .Where(x => x.idoBase.visitors_visa_application_documents_id == ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments.idoBase.visitors_visa_application_documents_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }


                                if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail = blBase.GetList<busVisitorsPermitEntensionMedicalDetail>(ldtset.Tables[25]).FirstOrDefault();


                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.idoBase.hospital_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.idoBase.hospital_address_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress = new entAddress();
                                    }
                                }



                                if (ldtset.Tables[26] != null && ldtset.Tables[26].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason = blBase.GetList<busPermitApplicationRecommendationRejectReason>(ldtset.Tables[26]).ToList();

                                    entListString lentListString = new entListString();

                                    if (ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason != null && ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason)
                                        {
                                            string reject_reason_single = string.Empty;
                                            if (obj.idoBase.is_checked == MasterConstants.YesConst)
                                            {
                                                if (obj.idoBase.reason_value != PermitApplicationConstants.PermitApplication.other_reject_reason_value && obj.idoBase.reason_value != PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                                                {
                                                    reject_reason_single = obj.idoBase.reason_description;
                                                }
                                                else if (obj.idoBase.reason_value == PermitApplicationConstants.PermitApplication.other_reject_reason_value)
                                                {
                                                    reject_reason_single = obj.idoBase.other_reason;
                                                }
                                                else if (obj.idoBase.reason_value == PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                                                {
                                                    if (!string.IsNullOrWhiteSpace(obj.idoBase.reason_description))
                                                    {
                                                        // Replace first <span></span> with section_suffix_1
                                                        string firstReplacement = ReplaceFirstOccurrence(obj.idoBase.reason_description, "<span></span>", obj.idoBase.section_suffix_1);

                                                        // Replace second <span></span> with section_suffix_2
                                                        reject_reason_single = ReplaceFirstOccurrence(firstReplacement, "<span></span>", obj.idoBase.section_suffix_2);
                                                    }
                                                }
                                                lentListString.Data.Add(reject_reason_single);
                                            }
                                        }
                                        ibusPermitApplication.lstrejectionreason = lentListString;
                                    }
                                }

                                if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusOfflinePaymentTransaction = blBase.GetList<busOfflinePaymentTransaction>(ldtset.Tables[27]).FirstOrDefault();

                                }

                                if (ldtset.Tables[28] != null && ldtset.Tables[28].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[28]).FirstOrDefault();

                                }

                                if (ldtset.Tables[29] != null && ldtset.Tables[29].Rows.Count > 0)
                                {
                                    List<busVisitorsVisaApplicationDocumentDetail> lstApplicationDocDetaillReq = new List<busVisitorsVisaApplicationDocumentDetail>();
                                    lstApplicationDocDetaillReq = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[29]).ToList();

                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments != null && lstApplicationDocDetaillReq != null)
                                    {
                                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.ilstbusVisitorsVisaApplicationDocumentDetails = lstApplicationDocDetaillReq
                                            .Where(x => x.idoBase.visitors_visa_application_documents_id == ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.visitors_visa_application_documents_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }

                        }
                        CheckPermitStatusValue();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        static string ReplaceFirstOccurrence(string text, string oldValue, string newValue)
        {
            int index = text.IndexOf(oldValue);
            if (index < 0)
            {
                return text; // Return the original text if the oldValue is not found
            }
            return text.Substring(0, index) + newValue + text.Substring(index + oldValue.Length);
        }

        public void SetRejectedApplicationNUmber()
        {
            try
            {
                if (ibusPermitApplication.idoBase.original_permit_application_id > 0)
                {
                    cdoPermitApplication lcdoPermitApplication = dlBase.Select<cdoPermitApplication>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { ibusPermitApplication.idoBase.original_permit_application_id }).FirstOrDefault();
                    if (lcdoPermitApplication != null)
                    {
                        ibusPermitApplication.idoBase.rejected_application_number = lcdoPermitApplication.permit_application_no;

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entAddress OpenAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentAddress = lPortalRegistrationLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadCharactorDeclarationComments()
        {
            try
            {
                if(ibusPermitApplication != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments != null &&
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments.
                        idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                    blVisitorsVisaApplicationCharactorDeclarationComments lblVisitorsVisaApplicationCharactorDeclarationComments = new blVisitorsVisaApplicationCharactorDeclarationComments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments);
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments=lblVisitorsVisaApplicationCharactorDeclarationComments.LoadCharactorDeclarationComments();
                }
                

                
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entVisitorsVisaApplicationDocumentsList LoadDocumentBasedonReferenceType(long primary_Applicant_Id)
        {
            entVisitorsVisaApplicationDocumentsList lentVisitorsVisaApplicationDocumentsList = new entVisitorsVisaApplicationDocumentsList();
            lentVisitorsVisaApplicationDocumentsList.PlstentVisitorsVisaApplicationDocuments.Clear();
            try
            {
                List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();

                if (primary_Applicant_Id > 0)
                {
                    lstbusVisitorsVisaApplicationDocuments = LoadbusDocumentBasedonReferenceType(primary_Applicant_Id);
                    if (lstbusVisitorsVisaApplicationDocuments != null && lstbusVisitorsVisaApplicationDocuments.Count > 0)
                    {
                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusVisitorsVisaApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentVisitorsVisaApplicationDocumentsList.PlstentVisitorsVisaApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentVisitorsVisaApplicationDocumentsList;
        }

        public List<busVisitorsVisaApplicationDocuments> LoadbusDocumentBasedonReferenceType(long primary_Applicant_Id )
        {
            List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();
            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (primary_Applicant_Id > 0)
                {
                    //if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    //{
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    //}

                    lstbusVisitorsVisaApplicationDocuments = LoadPermitApplicationDocument(primary_Applicant_Id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusVisitorsVisaApplicationDocuments);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusVisitorsVisaApplicationDocuments;
        }

        private List<busVisitorsVisaApplicationDocuments> LoadPermitApplicationDocument(long alngInvestorPermitApplicationID, long alngEmployeerSourceId, string astrSourceType)
        {
            List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_VISITORS_VISA_LoadDocumentsAndChild_New", new string[] { "@VISITORS_PERMIT_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { alngInvestorPermitApplicationID, alngEmployeerSourceId, astrSourceType });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusVisitorsVisaApplicationDocuments = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[0]).ToList();


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busVisitorsVisaApplicationDocumentDetail> lstbusVisitorsVisaApplicationDocumentDetail = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusVisitorsVisaApplicationDocuments != null && lstbusVisitorsVisaApplicationDocuments.Count > 0)
                        {
                            if (lstbusVisitorsVisaApplicationDocumentDetail != null && lstbusVisitorsVisaApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments in lstbusVisitorsVisaApplicationDocuments)
                                {
                                    List<busVisitorsVisaApplicationDocumentDetail> lsstbusVisitorsVisaApplicationDocumentDetail = lstbusVisitorsVisaApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.visitors_visa_application_documents_id == lbusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id).ToList();
                                    
                                    
                                    if (lsstbusVisitorsVisaApplicationDocumentDetail != null && lsstbusVisitorsVisaApplicationDocumentDetail.Count > 0)
                                    {
                                        lbusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails = lsstbusVisitorsVisaApplicationDocumentDetail;


                                        foreach (busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail in lbusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                        {
                                            lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusVisitorsVisaApplicationDocumentDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }
            return lstbusVisitorsVisaApplicationDocuments;
        }



        private void LoadDocumentfromMasterConfig(List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments)
        {
            try
            {
                string Is_qualified = "N";
                string Permit_type_value = string.Empty;
                if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.HolidayVisitorsVisa)
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CREWM" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "MEDCL")
                    {
                        Permit_type_value = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value;
                    }
                    else
                    {
                        Permit_type_value = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value;
                    }
                }
                else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.BusinessVisitorsVisa)
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CREFI" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CREWM")
                    {
                        Permit_type_value = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value;
                    }
                    else
                    {
                        Permit_type_value = ibusPermitApplication.idoBase.permit_type_value;
                    }
                }
                else
                {
                    Permit_type_value = ibusPermitApplication.idoBase.permit_type_value;
                }

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { ibusPermitApplication.idoBase.Reference_Type, Permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {

                    if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                        {
                            string DocumentTypeValue = string.Empty;
                            string Mandatory = string.Empty;
                            if (lDataRow["DOCUMENT_TYPE_VALUE"] != DBNull.Value)
                            {
                                DocumentTypeValue = lDataRow["DOCUMENT_TYPE_VALUE"].ToString();
                            }
                            if (lDataRow["DOCUMENT_TYPE_VALUE"] != DBNull.Value)
                            {
                                DocumentTypeValue = lDataRow["DOCUMENT_TYPE_VALUE"].ToString();
                            }
                            if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                            {
                                Mandatory = lDataRow["IS_MANDATORY"].ToString();
                            }
                            if (!CheckTheDocumentAlreadyExists(lstbusVisitorsVisaApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
                                lbusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_id = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id;
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();

                                    lbusVisitorsVisaApplicationDocuments = ValidateVisitorsVisaDocument(lbusVisitorsVisaApplicationDocuments);
                                }
                                lstbusVisitorsVisaApplicationDocuments.Add(lbusVisitorsVisaApplicationDocuments);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public busVisitorsVisaApplicationDocuments ValidateVisitorsVisaDocument(busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments)
        {
            try
            {
                if (ibusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_Extention)
                {

                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionApplicationDetail.idoBase.is_next_destination_country_is_exempted == "N")
                    {
                        if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PAPRD")
                        {
                            lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                            lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                            lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                        }
                    }

                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.nationality_value == ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionApplicationDetail.idoBase.destination_country_after_leaving_fiji_value)
                    {
                        if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PAPRD")
                        {
                            lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                            lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                            lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                        }
                    }
                }
                if (ibusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_New)
                {
                    if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.TransitVisitorsVisa)
                    {
                        if((ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.is_next_destination_is_exempted == "N" && !string.IsNullOrWhiteSpace( ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.is_next_destination_is_exempted)) || 
                            (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.are_planned_to_stay_in_fiji == "N" && !string.IsNullOrWhiteSpace(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.are_planned_to_stay_in_fiji)))
                        {
                            if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PAPRD")
                            {
                                lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                            }
                        }
                        if ((ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.nationality_value == ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.next_country_to_visit_value || 
                            (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.are_planned_to_stay_in_fiji == "N") && !string.IsNullOrWhiteSpace(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.are_planned_to_stay_in_fiji)))
                        {
                            if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PAPRD")
                            {
                                lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                            }
                        }
                    }
                    else
                    {
                        if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.is_next_destination_is_exempted == "N")
                        {
                            if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PAPRD")
                            {
                                lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;

                            }
                        }
                        if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.nationality_value == ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.next_country_to_visit_value)
                        {
                            if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PAPRD")
                            {
                                lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                            }
                        }
                    }
                }

                if (ibusPermitApplication.idoBase.application_type_value == "NEW" && lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "CONPH")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.stay_type_in_fiji_value == "HOTEL")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "LOSPL" || lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PFCIT")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.stay_type_in_fiji_value != "HOTEL" && !string.IsNullOrWhiteSpace(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.stay_type_in_fiji_value))
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "BNKST" || lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "LOSPL")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value == "SPONF")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y"; 
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "CONLT")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.marital_status_value == "ENGGE" || ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.marital_status_value == "MARED")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "COTLP")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.is_major_applicant == "Y")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "GUDTE")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value == "SPAGN" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value == "SPONF" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value == "SPAUV" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value == "OTHER")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PFCIF")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.is_any_contact_family_in_fiji == "Y")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "INVCO" || lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "LOFOR")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "ACCFM")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                //if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PFUND")
                //{
                //    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value == "SELFS" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value == "SPOAC")
                //    {
                //        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                //    }
                //    else
                //    {
                //        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                //        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                //        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                //    }
                //}

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "LEATY")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.employer_type_value == "EMYER")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "PFAIF")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.is_residing_in_other_country == "N")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "POREL")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.are_u_travel_with_spouse == "Y" || ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.are_u_travel_with_parents == "Y")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "CONLT")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.are_u_travel_with_spouse == "N")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "COTLP")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.are_u_travel_with_parents == "N")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value == "IVLCM")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CONEV" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "SPREC")
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusVisitorsVisaApplicationDocuments;
        }

        private bool CheckTheDocumentAlreadyExists(List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments, string strDocumentTypeValue, string mandatory)
        {
            bool Result = false;
            if (lstbusVisitorsVisaApplicationDocuments != null && lstbusVisitorsVisaApplicationDocuments.Count > 0)
            {
                busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = lstbusVisitorsVisaApplicationDocuments.Where(x => x.
                idoBase.document_type_value == strDocumentTypeValue).FirstOrDefault();

                if (lbusVisitorsVisaApplicationDocuments != null)
                {
                    lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = mandatory;
                    lbusVisitorsVisaApplicationDocuments = ValidateVisitorsVisaDocument(lbusVisitorsVisaApplicationDocuments);
                    Result = true;
                }

            }
            return Result;
        }

        public void SaveApplicationDeclaration()
        {
            try
            {
                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationDeclaration != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationDeclaration.Count > 0)
                {
                    foreach (busVisitorsVisaApplicationDeclaration lbusVisitorsVisaApplicationDeclaration in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationDeclaration)
                    {
                        lbusVisitorsVisaApplicationDeclaration.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        lbusVisitorsVisaApplicationDeclaration.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;

                        blVisitorsVisaApplicationDeclaration LblVisitorsVisaApplicationDeclaration = new blVisitorsVisaApplicationDeclaration(lbusVisitorsVisaApplicationDeclaration);
                        LblVisitorsVisaApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SubmitVisitorsVisaPermitApplication()
        {
            if (ibusPermitApplication.userInfo == null)
                ibusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
            try
            {   
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ValidationAppealApplicationSubmit();
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        DeletePIUpliftDocumentIfApplicantsDidnotoverstay();
                        ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;
                        ibusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                        ibusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                        ibusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                        ibusPermitApplication.idoBase.submitted_date = DateTime.Now;
                        JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                        ibusPermitApplication.idoBase.submitted_by_source_value = lJWTUserData.Login_Type;
                        ibusPermitApplication.idoBase.submitted_by_source_primary_key = lJWTUserData.user_serial_id;
                        ibusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;
                        Save();

                        LoadandSaveApplicationFees();

                        SendEmailForSucessfullSubmission();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        public void DeletePIUpliftDocumentIfApplicantsDidnotoverstay()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.did_you_overstay_with_existing_permit == "N")
                    {
                        if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase != null)
                        {
                            if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.ilstbusVisitorsVisaApplicationDocumentDetails != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.ilstbusVisitorsVisaApplicationDocumentDetails.Count > 0)
                            {
                                foreach (var obj in ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                {
                                    blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(obj);
                                    lblVisitorsVisaApplicationDocumentDetail.DeleteVisitorsVisaAppDocumentFile();
                                    lblVisitorsVisaApplicationDocumentDetail.DeleteVisitorsVisaAppDocumentDetail();
                                }
                                blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments);
                                lblVisitorsVisaApplicationDocuments.DeleteVisitorsVisaApplicationDocuments();
                            }
                        }
                    }
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.is_additional_info_include == "N")
                    {
                        if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase != null)
                        {
                            if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails.Count > 0)
                            {
                                foreach (var obj in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                {
                                    blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(obj);
                                    lblVisitorsVisaApplicationDocumentDetail.DeleteVisitorsVisaAppDocumentFile();
                                    lblVisitorsVisaApplicationDocumentDetail.DeleteVisitorsVisaAppDocumentDetail();
                                }
                                blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments);
                                lblVisitorsVisaApplicationDocuments.DeleteVisitorsVisaApplicationDocuments();
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void ValidationAppealApplicationSubmit()
        {
            try
            {
                if (ibusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.appeal_application_category)
                {
                    if (ibusPermitApplication.idoBase.is_appeal_submit_validation_required != "N")
                    {
                        var srvAdminUtility = new srvAdminServiceUtility();
                        var lentStringData = srvAdminUtility.GetMetadataValueBasedOnMetadataName(
                            PermitApplicationConstants.PermitApplication.Applicant_Category_id,
                            PermitApplicationConstants.PermitApplication.appeal_application_category,
                            PermitApplicationConstants.PermitApplication.appeal_application_category_Period);
                        if (int.TryParse(lentStringData.Data, out int allowedDays))
                        {
                            int appealDateDifference = (DateTime.Now - ibusPermitApplication.idoBase.applied_date.Value).Days;

                            if (appealDateDifference >= allowedDays)
                            {
                                var errorMessage = AdminWrapper.GetMessageBasedOnMessageNo(3558);
                                var umsg = new uMessage
                                {
                                    errorMsg = errorMessage,
                                    errorMsgType = messageType.Error
                                };
                                ibusPermitApplication.errorMsgList.Add(umsg);
                            }
                        }
                        else
                        {
                            var errorMessage = "Invalid metadata value for allowed days.";
                            var umsg = new uMessage
                            {
                                errorMsg = errorMessage,
                                errorMsgType = messageType.Error
                            };
                            ibusPermitApplication.errorMsgList.Add(umsg);
                        }
                    }
                    else
                    {
                        if (DateTime.Now > ibusPermitApplication.idoBase.appeal_submit_till_date)
                        {
                            var errorMessage = AdminWrapper.GetMessageBasedOnMessageNo(3558);
                            var umsg = new uMessage
                            {
                                errorMsg = errorMessage,
                                errorMsgType = messageType.Error
                            };
                            ibusPermitApplication.errorMsgList.Add(umsg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void SendEmailForSucessfullSubmission()
        {
            try
            {
                string PrimaryContactMail = "";

                busIndividualUser lbusIndividualUser = new busIndividualUser();


                string ccmailids = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.email_id;

                if (ibusPermitApplication.idoBase.applied_by_value == "INDIL")
                {
                    lbusIndividualUser = new busIndividualUser()
                    {
                        idoBase = new cdoIndividualUser()
                        {
                            individual_user_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blIndividualUser(lbusIndividualUser).Refresh();

                    PrimaryContactMail = lbusIndividualUser.idoBase.verified_email_id;
                }

                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null && !string.IsNullOrWhiteSpace(PrimaryContactMail))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail(ibusPermitApplication, lbusIndividualUser);

                    
                    cdoCommunicationTracking lcdoCommunicationTracking =   EmailWrapper.SendEmail(PrimaryContactMail, paramerters,EmailTemplatesConstants.visitorsVisaApplicationSubmmitted, ibusPermitApplication.userInfo, null, ccmailids);
                    InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, ibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void InsertPermitApplicationEmailHistory(cdoCommunicationTracking abusWorkflowElementStepEmailHistory, busPermitApplication aibusPermitApplication)
        {
            try
            {
                if (abusWorkflowElementStepEmailHistory != null)
                {
                    if (abusWorkflowElementStepEmailHistory != null)
                    {
                        busPermitApplicationEmailHistory lbusPermitApplicationEmailHistory = new busPermitApplicationEmailHistory();
                        lbusPermitApplicationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusPermitApplicationEmailHistory.idoBase.permit_application_id = aibusPermitApplication.idoBase.permit_application_id;
                        lbusPermitApplicationEmailHistory.idoBase.email_tracking_id = abusWorkflowElementStepEmailHistory.communication_tracking_id;
                        lbusPermitApplicationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusPermitApplicationEmailHistory.idoBase.sent_date = DateTime.Now;
                        lbusPermitApplicationEmailHistory.idoBase.status_value = abusWorkflowElementStepEmailHistory.sent_status_value;
                        blPermitApplicationEmailHistory lblPermitApplicationEmailHistory = new blPermitApplicationEmailHistory(lbusPermitApplicationEmailHistory);
                        lblPermitApplicationEmailHistory.SavePermitApplicationEmailHistory();

                        if (aibusPermitApplication.ilstbusPermitApplicationEmailHistory == null)
                            aibusPermitApplication.ilstbusPermitApplicationEmailHistory = new List<busPermitApplicationEmailHistory>();

                        aibusPermitApplication.ilstbusPermitApplicationEmailHistory.Add(lbusPermitApplicationEmailHistory);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForApplicationSumbissionEmail(busPermitApplication aibusPermitApplication, busIndividualUser abusIndividualUser)
        {
            List<string> lststring = new List<string>();
            try
            {

                string individual_User_Name = "";
                if (abusIndividualUser != null)
                {

                    individual_User_Name = string.Concat(abusIndividualUser.idoBase.first_name,' ', abusIndividualUser.idoBase.last_name);
                }

                string permitType = "";
                if (!string.IsNullOrWhiteSpace(aibusPermitApplication.idoBase.permit_type_description))
                {
                    permitType = aibusPermitApplication.idoBase.permit_type_description;
                }
                else
                {
                    blPermitApplication lblPermitApplication = new blPermitApplication(aibusPermitApplication);
                    lblPermitApplication.iDLBase.UpdateConfigValueDescription();
                    permitType = aibusPermitApplication.idoBase.permit_type_description;
                }

                if(ibusPermitApplication.idoBase.application_type_value == "EXTEN")
                {
                    permitType = "Visitors Permit Extension";
                }

                string dependentCount = "0";

                if (aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail != null &&
                    aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    dependentCount = aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Count().ToString();
                }

                lststring.Add(permitType);
                string fullname = aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.given_names +' '+aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(fullname);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                lststring.Add(individual_User_Name);
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.passport_number);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return lststring;
        }


        private void LoadandSaveApplicationFees()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    string Is_qualified = "N";
                    //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisistorVisaFeesBasedOnRefTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID", "@ENTRY_TYPE_VALUE" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.entry_type_value});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationFees = new List<busVisitorsVisaApplicationFees>();

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busVisitorsVisaApplicationFees lbusVisitorsVisaApplicationFees = new busVisitorsVisaApplicationFees();

                                lbusVisitorsVisaApplicationFees.idoBase.visitors_visa_application_id = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }

                                CalculateFeeAmount(ldtset, lbusVisitorsVisaApplicationFees, feeType);

                                blVisitorsVisaApplicationFees lblVisitorsVisaApplicationFees = new blVisitorsVisaApplicationFees(lbusVisitorsVisaApplicationFees);
                                lblVisitorsVisaApplicationFees.SaveVisitorsVisaApplicationFees();

                                ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationFees.Add(lbusVisitorsVisaApplicationFees);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private static void CalculateFeeAmount(DataSet ldtset,busVisitorsVisaApplicationFees abusVisitorsVisaApplicationFees, string feeType)
        {
            try
            {
                decimal Fee_Amount = abusVisitorsVisaApplicationFees.idoBase.fee_amount;

                if (abusVisitorsVisaApplicationFees.idoBase.tax_percentage > 0)
                {
                    abusVisitorsVisaApplicationFees.idoBase.tax_amount = (Fee_Amount) * (abusVisitorsVisaApplicationFees.idoBase.tax_percentage / 100);
                }
                else
                {
                    abusVisitorsVisaApplicationFees.idoBase.tax_amount = 0;
                }

                abusVisitorsVisaApplicationFees.idoBase.fee_amount = Math.Round(Fee_Amount, 2);
                abusVisitorsVisaApplicationFees.idoBase.tax_amount = Math.Round(abusVisitorsVisaApplicationFees.idoBase.tax_amount, 2);
                abusVisitorsVisaApplicationFees.idoBase.total_fee = abusVisitorsVisaApplicationFees.idoBase.fee_amount + abusVisitorsVisaApplicationFees.idoBase.tax_amount;

                abusVisitorsVisaApplicationFees.idoBase.total_fee = Math.Round(abusVisitorsVisaApplicationFees.idoBase.total_fee, 2);


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public busPermitApplication LoadPermitApplicationByVisitorsVisaApplicationId(long visitorsVisaApplicationId)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock)\r\njoin APP_VISITORS_VISA_APPLICATION wrk with(nolock) on wrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID where VISITORS_VISA_APPLICATION_ID=@VISITORS_VISA_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@VISITORS_VISA_APPLICATION_ID" }, new object[] { visitorsVisaApplicationId }).FirstOrDefault();
            }

            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;         
            }
            return lbusPermitApplication;
        }


        public entVisitorsVisaApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long Visitors_visa_Application_Id, long sourceid = 0, string sourcetype = null)
        {
            entVisitorsVisaApplicationDocumentsList lstentVisitorsVisaApplicationDocumentsList = new entVisitorsVisaApplicationDocumentsList();
            List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (Visitors_visa_Application_Id > 0)
                {
                    lstbusVisitorsVisaApplicationDocuments = LoadPermitApplicationDocument(Visitors_visa_Application_Id, sourceid, sourcetype);
                }
                //ibusPermitApplication.idoBase.permit_application_id= 
                ibusPermitApplication.idoBase.Reference_Type = sourcetype;
                LoadDocumentfromMasterConfig(lstbusVisitorsVisaApplicationDocuments);

                if (lstbusVisitorsVisaApplicationDocuments != null && lstbusVisitorsVisaApplicationDocuments.Count > 0)
                {
                    entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                    foreach (var obj in lstbusVisitorsVisaApplicationDocuments)
                    {
                        obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                        lstentVisitorsVisaApplicationDocumentsList.PlstentVisitorsVisaApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentVisitorsVisaApplicationDocumentsList;
        }

        public void LoadPermitDetailsForVisitorsVisaExtension()
        {
            busPermitApplication llbusPermitApplication = new busPermitApplication();
            if(ibusPermitApplication.errorMsgList == null)
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
            }
            try
            {
                //ValidateGivenPermitPassportDetails(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    //    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);

                if(ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.exisiting_permit_number))
                    {
                        llbusPermitApplication = dlBase.Select<busPermitApplication>(
                     new string[] { "PERMIT_NUMBER" }, new string[] { "=" },
                     new object[] { ibusPermitApplication.idoBase.exisiting_permit_number }).LastOrDefault();

                        if (llbusPermitApplication != null && llbusPermitApplication.idoBase != null)
                        {
                            //ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionApplicationDetail.idoBase.date_of_arrived_in_fiji = llbusPermitApplication.idoBase.start_date;
                            //ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionApplicationDetail.idoBase.expiry_date_of_exisiting_visitors_visa = llbusPermitApplication.idoBase.end_date;
                        }
                    }          
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ValidateGivenPermitPassportDetails(string passportNo, string nationality)
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                entPermitInfoInput lentPermitInfoInput = new entPermitInfoInput();
                lentPermitInfoInput.PassportNo = passportNo;
                lentPermitInfoInput.Nationality = nationality;
                IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                lentPermitInfo = liBMSServiceUtility.GetPermitDetails(lentPermitInfoInput);
                if (lentPermitInfo.PermitList != null && lentPermitInfo.PermitList.Count > 0)
                {
                    entPermitInfoDetails lentPermitInfoDetails = lentPermitInfo.PermitList.Where(x => x.Permitno == ibusPermitApplication.idoBase.exisiting_permit_number).FirstOrDefault();

                    if (lentPermitInfoDetails == null)
                    {
                        uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2521), errorMsgType = messageType.Error };
                        ibusPermitApplication.errorMsgList.Add(umsg);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateExistingPermitNumberForVisitorsVisaNewApplication()
        {
            try
            {
                if (ibusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category && ibusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_New)
                {
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.exisiting_permit_number))
                    {
                        // Please enter the Existing Permit Number for Investor Balanced Application.
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3533) });
                    }
                    else
                    {
                        cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "PASSPORT_NO", "NATIONALITY_VALUE" }, new string[] { "=" }, new object[] { ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.passport_number, ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.nationality_value }).LastOrDefault();
                        if (lcdoPermit != null)
                        {
                            DateTime? laftertwomonthdate = DateTime.Now.AddMonths(2);
                            if (lcdoPermit.valid_to_date != null && lcdoPermit.valid_to_date != DateTime.MinValue)
                            {
                                if (lcdoPermit.valid_to_date > laftertwomonthdate)
                                {
                                    // You can apply for Investor Balanced Application before two months by the Investor New Application End Date.
                                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3534) });
                                }
                            }
                        }
                        //else
                        //{
                        //    // Please enter the valid Existing Permit Number for Investor Balanced Application.
                        //    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3535) });
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entDDLData LoadVisitorVisaDiclaimerEligibilityList()
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string Is_qualified = "N";
               
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisitorsVisaEligibilityBasedOnReferTypefromMaster",
               new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED" },
                    new object[] { ibusPermitApplication.idoBase.permit_type_value,  ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForVisitorsVisaEligibility("primaryApplicant", ldtset.Tables[0]);
                    lentDDLData.Data.Add(lentDDL);

                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentDDLData;
        }

        public entStringData CheckPermitNoForVisitorsVisaExtension(entStringData aentStringData)
        {
            entStringData lentStringData = new entStringData();
            busPermit lbusPermit = new busPermit();
            busVisitorsVisaApplicationPrimaryApplicantDetail lbusVisitorsVisaApplicationPrimaryApplicantDetail = new busVisitorsVisaApplicationPrimaryApplicantDetail();
            try
            {
                string query = "select PER.* from APP_PERMIT PER WITH(NOLOCK) LEFT JOIN APP_PERMIT_APPLICATION APA ON APA.PERMIT_APPLICATION_ID = PER.PERMIT_APPLICATION_ID WHERE APA.PERMIT_NUMBER =@PERMIT_NO AND APA.PERMIT_TYPE_VALUE IN ('BUSVV','HOLVV') AND APA.APPLICATION_TYPE_VALUE ='NEW'";

                lbusPermit = dlBase.Select<busPermit>(query, new string[] { "@PERMIT_NO" }, new object[] { aentStringData.Data }).FirstOrDefault();

                if(lbusPermit != null && lbusPermit.idoBase != null)
                {
                    string query1 = "select PER.* from APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL PER WITH(NOLOCK) \r\nLEFT JOIN APP_VISITORS_VISA_APPLICATION APA ON APA.VISITORS_VISA_APPLICATION_ID = PER.VISITORS_VISA_APPLICATION_ID\r\nWHERE APA.PERMIT_APPLICATION_ID =@PERMIT_APPLICATION_ID";

                    lbusVisitorsVisaApplicationPrimaryApplicantDetail = dlBase.Select<busVisitorsVisaApplicationPrimaryApplicantDetail>(query1, new string[] { "@PERMIT_APPLICATION_ID" }, new object[] { lbusPermit.idoBase.permit_application_id }).FirstOrDefault();

                    lentStringData=ValidatePermitDetailsForVisitorsVisaExtension(lbusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.passport_number,lbusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.nationality_value, aentStringData.Data);
                }
                else
                {
                    string Msg = AdminWrapper.GetMessageBasedOnMessageNo(3542);
                    lentStringData.Msg = new entIEMessage();

                    entMsgDetail lentMsgDetail = new entMsgDetail();
                    lentMsgDetail.MsgDescription = Msg;
                    lentMsgDetail.MsgID = 2;
                    lentMsgDetail.MsgType = entMessageType.Information;
                    lentStringData.Msg.ErrorMessage.Add(lentMsgDetail);

                    if (lentStringData.Msg.ErrorMessage != null && lentStringData.Msg.ErrorMessage.Count > 0)
                    {
                        lentStringData.Msg.HasError = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentStringData;
        }

        public entStringData ValidatePermitDetailsForVisitorsVisaExtension(string passportNo, string nationality,string permit_no)
        {
            entStringData lentStringData = new entStringData();
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                entPermitInfoInput lentPermitInfoInput = new entPermitInfoInput();
                lentPermitInfoInput.PassportNo = passportNo;
                lentPermitInfoInput.Nationality = nationality;
                IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                lentPermitInfo = liBMSServiceUtility.GetPermitDetails(lentPermitInfoInput);
                if (lentPermitInfo.PermitList != null && lentPermitInfo.PermitList.Count > 0)
                {
                    entPermitInfoDetails lentPermitInfoDetails = lentPermitInfo.PermitList.Where(x => x.Permitno == permit_no).FirstOrDefault();

                    if (lentPermitInfoDetails == null)
                    {
                        string Msg = AdminWrapper.GetMessageBasedOnMessageNo(3542);
                        lentStringData.Msg = new entIEMessage();

                        entMsgDetail lentMsgDetail = new entMsgDetail();
                        lentMsgDetail.MsgDescription = Msg;
                        lentMsgDetail.MsgID = 2;
                        lentMsgDetail.MsgType = entMessageType.Information;
                        lentStringData.Msg.ErrorMessage.Add(lentMsgDetail);

                        if (lentStringData.Msg.ErrorMessage != null && lentStringData.Msg.ErrorMessage.Count > 0)
                        {
                            lentStringData.Msg.HasError = true;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string eMsg = string.Empty;
                eMsg = "Internal error at IBMS system.";
                ErrorLog.Instance.WriteErrorLog(ex);
                ErrorLog.Instance.WriteErrorLog(eMsg);

                entMsgDetail lentMsgDetail = new entMsgDetail();
                lentMsgDetail.MsgDescription = eMsg;
                lentMsgDetail.MsgID = 2;
                lentMsgDetail.MsgType = entMessageType.Information;
                lentStringData.Msg.ErrorMessage.Add(lentMsgDetail);

                if (lentStringData.Msg.ErrorMessage != null && lentStringData.Msg.ErrorMessage.Count > 0)
                {
                    lentStringData.Msg.HasError = true;
                }
            }
            return lentStringData;
        }

        internal void LoadandRecalculateApplicationFees()
        {
            List<busVisitorsVisaApplicationFees> lstbusVisitorsVisaApplicationFees = new List<busVisitorsVisaApplicationFees>();
            List<busVisitorsVisaApplicationFees> llstbusVisitorsVisaApplicationFees = new List<busVisitorsVisaApplicationFees>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {

                    ibusPermitApplication.ibusVisitorsVisaApplication = dlBase.Select<busVisitorsVisaApplication>(
                    new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                   new object[] { ibusPermitApplication.idoBase.permit_application_id }).LastOrDefault();

                    string Is_qualified = "N";
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisistorVisaFeesBasedOnRefTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID", "@ENTRY_TYPE_VALUE" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.entry_type_value});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        llstbusVisitorsVisaApplicationFees = dlBase.Select<busVisitorsVisaApplicationFees>(
                          new string[] { "VISITORS_VISA_APPLICATION_ID" }, new string[] { "=" },
                         new object[] { ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id }).ToList();

                        if (llstbusVisitorsVisaApplicationFees != null && llstbusVisitorsVisaApplicationFees.Count > 0)
                        {
                            foreach (busVisitorsVisaApplicationFees lbusWorkPermitApplicationFee in llstbusVisitorsVisaApplicationFees)
                            {

                                blVisitorsVisaApplicationFees lblVisitorsVisaApplicationFees = new blVisitorsVisaApplicationFees(lbusWorkPermitApplicationFee);
                                lbusWorkPermitApplicationFee.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                                lblVisitorsVisaApplicationFees.Open();
                                lblVisitorsVisaApplicationFees.HardDelete();

                            }
                        }

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busVisitorsVisaApplicationFees lbusVisitorsVisaApplicationFees = new busVisitorsVisaApplicationFees();

                                lbusVisitorsVisaApplicationFees.idoBase.visitors_visa_application_id = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }

                                CalculateFeeAmount(ldtset, lbusVisitorsVisaApplicationFees, feeType);


                                blVisitorsVisaApplicationFees lblVisitorsVisaApplicationFees = new blVisitorsVisaApplicationFees(lbusVisitorsVisaApplicationFees);
                                lbusVisitorsVisaApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                lblVisitorsVisaApplicationFees.SaveVisitorsVisaApplicationFees();
                                lstbusVisitorsVisaApplicationFees.Add(lbusVisitorsVisaApplicationFees);
                            }
                        }

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void CheckPermitStatusValue()
        {
            var category = ibusPermitApplication.idoBase.permit_category_value;
            var permitApplicationId = ibusPermitApplication.idoBase.permit_application_id;

            if (category == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
            {
                var visa = dlBase.Select<busVisa>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.visa_id).FirstOrDefault();

                if (visa?.idoBase?.visa_id > 0) SetPermitStatus(visa.idoBase.permit_status_value, visa.idoBase.ibms_permit_ref_no, visa.idoBase.permit_number);
            }
            else if (category == PermitApplicationConstants.PermitApplication.exemption_category)
            {
                var exemption = dlBase.Select<busExemption>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.exemption_id).FirstOrDefault();

                if (exemption?.idoBase?.exemption_id > 0) SetPermitStatus(exemption.idoBase.exemption_status_value, exemption.idoBase.ibms_exemption_ref_no, exemption.idoBase.exemption_number);
            }
            else if (category == PermitApplicationConstants.PermitApplication.citizenship_category)
            {
                var citizenship = dlBase.Select<busCitizenship>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.citizenship_id).FirstOrDefault();

                if (citizenship?.idoBase?.citizenship_id > 0) SetPermitStatus(citizenship.idoBase.permit_status_value, citizenship.idoBase.ibms_permit_ref_no, citizenship.idoBase.permit_number);
            }
            else
            {
                var permit = dlBase.Select<busPermit>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.permit_id).FirstOrDefault();

                if (permit?.idoBase?.permit_id > 0) SetPermitStatus(permit.idoBase.permit_status_value, permit.idoBase.ibms_permit_ref_no, permit.idoBase.permit_number);
            }
        }

        private void SetPermitStatus(string status, string refNo, string permitNumber)
        {
            ibusPermitApplication.idoBase.permit_status_value = status;

            ibusPermitApplication.idoBase.is_permit_active = (status == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit && !string.IsNullOrEmpty(refNo) && !string.IsNullOrEmpty(permitNumber)) ? "Y" : "N";
        }
    }
}
