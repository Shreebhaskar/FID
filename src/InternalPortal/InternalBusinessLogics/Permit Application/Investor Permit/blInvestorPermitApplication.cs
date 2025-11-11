using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Bibliography;
using InternalBusinessLogics;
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public class blInvestorPermitApplication : blPermitApplication
    {
        public busPermitApplication ibusPermitApplication { get; set; }
        public blInvestorPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(ibusPermitApplication.idoBase);
        }

        public void LoadInvestorPermitApplicationandChilds()
        {
            try
            {

                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();

                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null &&
                    ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();
                    LoadInvestorPermitApplicationBasicInformation();

                    SetRejectedApplicationNUmber();
                }
                else
                {
                    uMessage luMessage = new uMessage();
                    //luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5701);
                    luMessage.errorMsgType = messageType.Error;
                    luMessage.errorMsg = "Permit Application Id can not be empty";
                    ibusPermitApplication.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SetRejectedApplicationNUmber()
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

        private void LoadInvestorPermitApplicationBasicInformation()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Investor_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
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


                        // Document and DocumentDetail
                        List<busInvestorPermitApplicationDocuments> lstApplicantionDOc = new List<busInvestorPermitApplicationDocuments>();
                        List<busInvestorPermitApplicationDocumentsDetail> lstApplicationDocDetail = new List<busInvestorPermitApplicationDocumentsDetail>();

                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            lstApplicantionDOc = blBase.GetList<busInvestorPermitApplicationDocuments>(ldtset.Tables[3]).ToList();

                        }

                        if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        {
                            lstApplicationDocDetail = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(ldtset.Tables[4]).ToList();
                        }

                        List<entDocumentFile> lstdocfile = new List<entDocumentFile>();

                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            lstdocfile = GetDocumentfilefromDataTable(ldtset.Tables[5]);
                        }

                        // InvestorPermit Application Information
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication = blBase.GetList<busInvestorPermitApplication>(ldtset.Tables[7]).FirstOrDefault();

                            if (ibusPermitApplication.ibusInvestorPermitApplication != null)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.Investor_permit_category && x.idoBase.investor_permit_application_id == ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id).FirstOrDefault();
                            }

                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments != null)
                            {

                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                    .Where(x => x.idoBase.investor_permit_application_document_id == ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id).ToList();

                                foreach (var docDetail in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail)
                                {
                                    if (docDetail.ientDocumentFile == null)
                                        docDetail.ientDocumentFile = new entDocumentFile();

                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                }
                            }
                        }

                        // InvestorPermit Application Primary Applicant Detail
                        if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantDetail>(ldtset.Tables[8]).FirstOrDefault();


                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null)
                            {
                                //Document
                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id > 0)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                        if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var document in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments)
                                            {
                                                document.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id
                                                    && document.idoBase.document_for_source_id == ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id).ToList();

                                                //var DocFile = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                                foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
                                                {
                                                    if (docDetail.ientDocumentFile == null)
                                                        docDetail.ientDocumentFile = new entDocumentFile();

                                                    //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                                    //var docDetailLoader = new blWorkPermitApplicationDocumentsDetail(docDetail);
                                                    //docDetailLoader.LoadWorkPermitApplicationDocumentFile();
                                                    //docDetail.ientDocumentFile.FileContent = "";
                                                }
                                            }

                                        }
                                    }
                                }



                                //Primary Applicant Declration 
                                if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDeclaration = blBase.GetList<busInvestorPermitApplicationDeclaration>(ldtset.Tables[25]).ToList();
                                }

                                //Primary Applicant Character Declration Comment
                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment>(ldtset.Tables[18]).FirstOrDefault();
                                }

                                //Primary Applicant Character Declration 
                                if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationCharacterDeclaration = blBase.GetList<busInvestorPermitApplicationCharacterDeclaration>(ldtset.Tables[19]).ToList();
                                }



                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }

                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id);
                                }

                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id);
                                }

                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id);
                                }
                            }
                        }

                        // InvestorPermit Application Primary Applicant Previous Passport Detail
                        if (ldtset.Tables[9] != null && ldtset.Tables[9].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantPreviousPassports>(ldtset.Tables[9]).FirstOrDefault();
                        }

                        // InvestorPermit Application Primary Applicant Other Passport Detail
                        if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantOtherPassports>(ldtset.Tables[10]).FirstOrDefault();
                        }

                        // InvestorPermit Application Primary Applicant Share Holding Detail
                        if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationShareHoldingStructureDetail = blBase.GetList<busInvestorPermitApplicationShareHoldingStructureDetail>(ldtset.Tables[11]).ToList();
                        }

                        // InvestorPermit Application Primary Applicant Dependents Detail

                        List<busInvestorPermitApplicationCharacterDeclaration> lstdeclaration = new List<busInvestorPermitApplicationCharacterDeclaration>();
                        List<busInvestorPermitApplicationDependentCharactorDeclarationComment> lstdeclarationcmt = new List<busInvestorPermitApplicationDependentCharactorDeclarationComment>();

                        if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                        {

                            lstdeclaration = blBase.GetList<busInvestorPermitApplicationCharacterDeclaration>(ldtset.Tables[20]).ToList();
                        }

                        if (ldtset.Tables[16] != null && ldtset.Tables[16].Rows.Count > 0)
                        {

                            lstdeclarationcmt = blBase.GetList<busInvestorPermitApplicationDependentCharactorDeclarationComment>(ldtset.Tables[16]).ToList();
                        }
                        if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[12]).ToList();
                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null &&
                                 ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                            {
                                foreach (var Dependent in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                                {
                                    if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                    {
                                        if (Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration == null)
                                            Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration = new List<busInvestorPermitApplicationCharacterDeclaration>();

                                        if (lstdeclaration != null && lstdeclaration.Count > 0)
                                        {
                                            Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration = lstdeclaration.Where(x => x.idoBase.declaration_source_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id).ToList();
                                        }
                                    }

                                    if (lstdeclarationcmt != null && lstdeclarationcmt.Count > 0)
                                    {
                                        Dependent.ibusInvestorPermitApplicationDependentCharactorDeclarationComment = lstdeclarationcmt.Where(x => x.idoBase.investor_permit_application_primary_applicant_dependents_detail_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id).FirstOrDefault();
                                    }

                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        Dependent.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value &&
                                        x.idoBase.document_for_source_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id
                                        &&
                                        x.idoBase.investor_permit_application_id == ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id
                                        ).ToList();

                                        if (Dependent.ilstbusInvestorPermitApplicationDocuments != null && Dependent.ilstbusInvestorPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var document in Dependent.ilstbusInvestorPermitApplicationDocuments)
                                            {
                                                document.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id).ToList();

                                                //var DocFile = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                                foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
                                                {
                                                    if (docDetail.ientDocumentFile == null)
                                                        docDetail.ientDocumentFile = new entDocumentFile();

                                                    //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                                    //var docDetailLoader = new blWorkPermitApplicationDocumentsDetail(docDetail);
                                                    //docDetailLoader.LoadWorkPermitApplicationDocumentFile();
                                                    //docDetail.ientDocumentFile.FileContent = "";
                                                }
                                            }

                                        }
                                    }

                                }

                            }
                        }

                        // InvestorPermit Application Primary Applicant Assisting Person Detail
                        if (ldtset.Tables[13] != null && ldtset.Tables[13].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail = blBase.GetList<busInvestorPermitApplicationAssistingPersonDetail>(ldtset.Tables[13]).FirstOrDefault();

                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.idoBase.is_filled_by == MasterConstants.Filled_By_Assist)
                            {
                                //Assisting Person Declration 
                                if (ldtset.Tables[26] != null && ldtset.Tables[26].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.ilstbusInvestorPermitApplicationAssistingPersonDeclaration = blBase.GetList<busInvestorPermitApplicationDeclaration>(ldtset.Tables[26]).ToList();
                                }
                            }
                            else if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.idoBase.is_filled_by == MasterConstants.Filled_By_Self)
                            {
                                //Self Person Declration 
                                if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.ilstbusInvestorPermitApplicationAssistingPersonDeclaration = blBase.GetList<busInvestorPermitApplicationDeclaration>(ldtset.Tables[27]).ToList();
                                }
                            }
                        }

                        // InvestorPermit Application Company Detail
                        if (ldtset.Tables[14] != null && ldtset.Tables[14].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail = blBase.GetList<busInvestorPermitApplicationCompanyDetail>(ldtset.Tables[14]).FirstOrDefault();


                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.organization_address_id > 0)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ientcompanyAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.organization_address_id);
                            }

                            //Local Employer Person Employed Position Detail
                            if (ldtset.Tables[22] != null && ldtset.Tables[22].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationEmployedPersonDetail = blBase.GetList<busInvestorPermitApplicationEmployedPersonDetail>(ldtset.Tables[22]).ToList();
                            }

                            //Local Employer ThreshHold Detail
                            if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationInvestmentThreshold = blBase.GetList<busInvestorPermitApplicationInvestmentThreshold>(ldtset.Tables[24]).ToList();
                            }


                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.investor_permit_application_company_detail_id > 0)
                            {
                                if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_employer_value).ToList();

                                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationDocuments != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                    {
                                        foreach (var document in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationDocuments)
                                        {
                                            document.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                                .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id
                                                && document.idoBase.document_for_source_id == ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.investor_permit_application_company_detail_id).ToList();

                                            //var DocFile = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                            foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
                                            {
                                                if (docDetail.ientDocumentFile == null)
                                                    docDetail.ientDocumentFile = new entDocumentFile();

                                                //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                                //var docDetailLoader = new blWorkPermitApplicationDocumentsDetail(docDetail);
                                                //docDetailLoader.LoadWorkPermitApplicationDocumentFile();
                                                //docDetail.ientDocumentFile.FileContent = "";
                                            }
                                        }

                                    }
                                }
                            }
                        }

                        //Required Info
                        if (ldtset.Tables[21] != null && ldtset.Tables[21].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusAppealApplicationRequiredInformation = blBase.GetList<busAppealApplicationRequiredInformation>(ldtset.Tables[21]).FirstOrDefault();

                            if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                            {
                                ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_required_value).ToList();

                                if (ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments != null && ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                {
                                    foreach (var document in ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments)
                                    {
                                        document.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                            .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id
                                            && document.idoBase.document_for_source_id == ibusPermitApplication.idoBase.permit_application_id).ToList();

                                        //var DocFile = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                        foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();

                                            //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                            //var docDetailLoader = new blWorkPermitApplicationDocumentsDetail(docDetail);
                                            //docDetailLoader.LoadWorkPermitApplicationDocumentFile();
                                            //docDetail.ientDocumentFile.FileContent = "";
                                        }
                                    }

                                }
                            }
                        }

                        //Receipt
                        if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusReceipt = blBase.GetList<busReceipt>(ldtset.Tables[23]).FirstOrDefault();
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

    }
}



