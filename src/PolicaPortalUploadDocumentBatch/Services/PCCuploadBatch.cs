using ApplicationConstants;
using Grpc.Core;
using ITGAdminServiceContract;
using PolicaPortalUploadDocumentBatch;
using Galaxy.Common;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using PolicePortal.BusinessObject;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using ApplicationEntity;
using System.Runtime.Serialization;
using ExternalBusinessLogics;
using PolicePortalServiceLogics;
using ApplicationUtility;
using Galaxy.DBUtility;
using PolicePortal.BusinessLogic;
using System.Collections.Immutable;
using Grpc.Net.Client;
using ITGCommonServiceContract;
using Galaxy.APIUtility;

namespace PolicaPortalUploadDocumentBatch
{
    public class PCCuploadBatch
    {
        private gRPCMetadata gRPCMetadata;
        private AdminService.AdminServiceClient? _admin_service_client = null;
        private bool CheckIfBatchTriggerOrNot()
        {
            UpdateMetadataofOnHoldApplicationBatch(true);
            InitializeDataForOnHoldApplicationBatch();
            bool isBatchNeedstoRun = false;
            try
            {

                DateTime today = DateTime.Now;
                if (today >= Convert.ToDateTime("5"))
                {
                    isBatchNeedstoRun = true;
                    UpdateMetadataofOnHoldApplicationBatch();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }

            return isBatchNeedstoRun;
        }

        #region Police Portal Batch

        internal void ExecutePCCBatchProcess()
        {
            try
            {
                //bool triggerBatch = CheckIfBatchTriggerOrNot();
                //if (triggerBatch)
                //{
                    GetPCCBatchProcessDetails();
               // }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        internal void  GetPCCBatchProcessDetails()
        {
            List<busPolicePortalUploadDocument> lstbusPolicePortalUploadDocument = new List<busPolicePortalUploadDocument>();
            try
            {

                lstbusPolicePortalUploadDocument = dlBase.Select<busPolicePortalUploadDocument>(new string[] { "UPLOADED_DOCUMENT_STATUS_VALUE" , "IS_DOCUMENT_UPLOADED" },
                    new string[] { "=","="}, new object[] { "UPLOD","N"}).ToList();

                if(lstbusPolicePortalUploadDocument != null && lstbusPolicePortalUploadDocument.Count > 0)
                {
                    foreach(busPolicePortalUploadDocument lbusPolicePortalUploadDocument in lstbusPolicePortalUploadDocument)
                    {
                        DataSet ldataset = dlBase.SelectSP("APP_SP_POLICE_PORTAL_BATCH", new string[] { "@PASSPORT_NUMBER", "@DATE_OF_BIRTH", "@NATIONALITY_VALUE", "@FULL_NAME", "@IS_APPLICANT" }, 
                            new object[] { lbusPolicePortalUploadDocument.idoBase.applicant_passport_no, lbusPolicePortalUploadDocument.idoBase.applicant_date_of_birth, lbusPolicePortalUploadDocument.idoBase.nationality_value, lbusPolicePortalUploadDocument.idoBase.applicant_name,"Y" });

                        if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0)
                        {
                            if (ldataset.Tables[0] is not null && ldataset.Tables[0].Rows is not null && ldataset.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow row in ldataset.Tables[0].Rows)
                                {
                                    try
                                    {
                                        busPCCRequestData lbusPCCRequestData = GetPCCRequestData(row, lbusPolicePortalUploadDocument);
                                        if (lbusPCCRequestData != null)
                                        {
                                            InsertIntoDocument(lbusPCCRequestData, lbusPolicePortalUploadDocument);

                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        ErrorLog.Instance.WriteErrorLog(e);
                                    }
                                }
                            }
                            else
                            {
                                DataSet lldataset = dlBase.SelectSP("APP_SP_POLICE_PORTAL_BATCH", new string[] { "@PASSPORT_NUMBER", "@DATE_OF_BIRTH", "@NATIONALITY_VALUE", "@FULL_NAME", "@IS_APPLICANT" },
                                new object[] { lbusPolicePortalUploadDocument.idoBase.applicant_passport_no, lbusPolicePortalUploadDocument.idoBase.applicant_date_of_birth, lbusPolicePortalUploadDocument.idoBase.nationality_value, lbusPolicePortalUploadDocument.idoBase.applicant_name, "N" });

                                if (lldataset.Tables[0] is not null && lldataset.Tables[0].Rows is not null && lldataset.Tables[0].Rows.Count > 0)
                                {
                                    foreach (DataRow row in lldataset.Tables[0].Rows)
                                    {
                                        try
                                        {
                                            busPCCRequestData lbusPCCRequestData = GetPCCRequestData(row, lbusPolicePortalUploadDocument);
                                            if (lbusPCCRequestData != null)
                                            {
                                                InsertIntoDocument(lbusPCCRequestData, lbusPolicePortalUploadDocument);
                                            }
                                        }
                                        catch (Exception e)
                                        {
                                            ErrorLog.Instance.WriteErrorLog(e);
                                        }
                                    }
                                }
                            }
                        }
                        
                    }
                } 
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        private void InsertIntoDocument(busPCCRequestData abusPCCRequestData,busPolicePortalUploadDocument abusPolicePortalUploadDocument)
        
        {
            if (abusPCCRequestData == null)
                return;

            if (abusPCCRequestData != null )
            {
                if(abusPCCRequestData.permit_category == "WRKPR")
                {
                    InsertWorkPermitApplicationDcoument(abusPCCRequestData, abusPolicePortalUploadDocument);
                }
                else if (abusPCCRequestData.permit_category == "INVPR")
                {
                    InsertInvestorPermitApplicationDcoument(abusPCCRequestData, abusPolicePortalUploadDocument);
                }
                else if (abusPCCRequestData.permit_category == "STUPR")
                {
                    InsertStudyPermitApplicationDcoument(abusPCCRequestData, abusPolicePortalUploadDocument);
                }
                else if (abusPCCRequestData.permit_category == "RESPR")
                {

                    InsertResidentPermitApplicationDcoument(abusPCCRequestData, abusPolicePortalUploadDocument);
                }
                else if (abusPCCRequestData.permit_category == "VISPR")
                {
                    InsertVisitorsPermitApplicationDcoument(abusPCCRequestData, abusPolicePortalUploadDocument);
                }
                else if (abusPCCRequestData.permit_category == "EXPTY")
                {
                    InsertExemptionApplicationDcoument(abusPCCRequestData, abusPolicePortalUploadDocument);
                }
                else if (abusPCCRequestData.permit_category == "CITZN")
                {
                    InsertCitizenshipApplicationDcoument(abusPCCRequestData, abusPolicePortalUploadDocument);
                }

                blPolicePortalUploadDocument lblPolicePortalUploadDocument = new blPolicePortalUploadDocument(abusPolicePortalUploadDocument);
                lblPolicePortalUploadDocument.SavePolicePortalDocument();
            }

        }

        private void InsertResidentPermitApplicationDcoument(busPCCRequestData abusPCCRequestData, busPolicePortalUploadDocument abusPolicePortalUploadDocument)
        {
            busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
            lbusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail = new List<busResidentPermitApplicationDocumentDetail>();
            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
            string document_for_value = string.Empty;
            try
            {
                if (abusPCCRequestData.is_applicant == "Y")
                {
                    document_for_value = "PRIAP";
                }
                else
                {
                    document_for_value = "DEPEN";
                }
                busResidentPermitApplicationDocuments llbusResidentPermitApplicationDocuments = dlBase.Select<busResidentPermitApplicationDocuments>(new string[] { "RESIDENT_PERMIT_APPLICATION_ID", "DOCUMENT_FOR_SOURCE_ID", "DOCUMENT_FOR_VALUE", "DOCUMENT_TYPE_VALUE" },
                new string[] { "=", "=", "=","=" }, new object[] { abusPCCRequestData.application_id, abusPCCRequestData.application_primary_applicant_detail_id,document_for_value, "REPOL" }).LastOrDefault();

                if(llbusResidentPermitApplicationDocuments != null && llbusResidentPermitApplicationDocuments.idoBase != null)
                {
                    List<busResidentPermitApplicationDocumentDetail> llstbusResidentPermitApplicationDocumentDetail = dlBase.Select<busResidentPermitApplicationDocumentDetail>(new string[] { "RESIDENT_PERMIT_APPLICATION_DOCUMENT_ID" },
                      new string[] { "="}, new object[] { llbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id }).ToList();

                    if (llstbusResidentPermitApplicationDocumentDetail != null && llstbusResidentPermitApplicationDocumentDetail.Count > 0)
                    {
                        busResidentPermitApplicationDocumentDetail lllstbusResidentPermitApplicationDocumentDetail = llstbusResidentPermitApplicationDocumentDetail.Where(x => x.idoBase.document_status_value == null).LastOrDefault();

                        if (lllstbusResidentPermitApplicationDocumentDetail != null)
                        {
                            lllstbusResidentPermitApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            lllstbusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                            lllstbusResidentPermitApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                            blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentDetail = new blResidentPermitApplicationDocumentDetail(lllstbusResidentPermitApplicationDocumentDetail);
                            lblResidentPermitApplicationDocumentDetail.SaveResidentPermitApplicationDocumentDetail();
                        }
                        else
                        {
                            busResidentPermitApplicationDocumentDetail llbusResidentPermitApplicationDocumentDetail = new busResidentPermitApplicationDocumentDetail();
                            llbusResidentPermitApplicationDocumentDetail.idoBase.document_status_id = 4025;
                            llbusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_id = llbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id;
                            llbusResidentPermitApplicationDocumentDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                            llbusResidentPermitApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            if (llbusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                            {
                                llbusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                                llbusResidentPermitApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                            }
                            blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentDetail = new blResidentPermitApplicationDocumentDetail(llbusResidentPermitApplicationDocumentDetail);
                            lblResidentPermitApplicationDocumentDetail.SaveResidentPermitApplicationDocumentDetail();
                        }
                    }
                }
                else
                {
                    lbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_id = abusPCCRequestData.application_id;
                    lbusResidentPermitApplicationDocuments.idoBase.document_for_id = 4010;
                    lbusResidentPermitApplicationDocuments.idoBase.document_for_value = document_for_value;
                    lbusResidentPermitApplicationDocuments.idoBase.document_for_source_id = abusPCCRequestData.application_primary_applicant_detail_id;
                    lbusResidentPermitApplicationDocuments.idoBase.document_type_id = 4011;
                    lbusResidentPermitApplicationDocuments.idoBase.document_type_value = "REPOL";
                    lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                    lbusResidentPermitApplicationDocuments.idoBase.police_portal_document_id = abusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;
                    lbusResidentPermitApplicationDocuments.idoBase.is_uploaded_from_pcc = "Y";

                    busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentDetail = new busResidentPermitApplicationDocumentDetail();
                    lbusResidentPermitApplicationDocumentDetail.idoBase.document_status_id = 4025;
                    lbusResidentPermitApplicationDocumentDetail.ientDocumentFile = new Master.Entity.entDocumentFile();

                    lbusResidentPermitApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                    if (lbusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        lbusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                        lbusResidentPermitApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                        lbusResidentPermitApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.SaveDocumentFilePolicePortal(lbusResidentPermitApplicationDocumentDetail.ientDocumentFile);
                    }
                    lbusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail.Add(lbusResidentPermitApplicationDocumentDetail);

                    lbusResidentPermitApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(lbusResidentPermitApplicationDocuments);
                    lblResidentPermitApplicationDocuments.UploadDocumentusingReferenceType();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }


        private void InsertCitizenshipApplicationDcoument(busPCCRequestData abusPCCRequestData, busPolicePortalUploadDocument abusPolicePortalUploadDocument)
        {
            busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
            lbusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail = new List<busCitizenshipApplicationDocumentDetail>();
            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
            string document_for_value = string.Empty;
            try
            {
                if (abusPCCRequestData.is_applicant == "Y")
                {
                    document_for_value = "PRIAP";
                }
                else
                {
                    document_for_value = "DEPEN";
                }
                busCitizenshipApplicationDocuments llbusCitizenshipApplicationDocuments = dlBase.Select<busCitizenshipApplicationDocuments>(new string[] { "CITIZENSHIP_APPLICATION_ID", "DOCUMENT_FOR_SOURCE_ID", "DOCUMENT_FOR_VALUE", "DOCUMENT_TYPE_VALUE" },
                new string[] { "=", "=", "=", "=" }, new object[] { abusPCCRequestData.application_id, abusPCCRequestData.application_primary_applicant_detail_id, document_for_value, "REPOL" }).LastOrDefault();

                if (llbusCitizenshipApplicationDocuments != null && llbusCitizenshipApplicationDocuments.idoBase != null)
                {
                    List<busCitizenshipApplicationDocumentDetail> llstbusCitizenshipApplicationDocumentDetail = dlBase.Select<busCitizenshipApplicationDocumentDetail>(new string[] { "CITIZENSHIP_APPLICATION_DOCUMENT_ID" },
                      new string[] { "=" }, new object[] { llbusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id }).ToList();


                    if (llstbusCitizenshipApplicationDocumentDetail != null && llstbusCitizenshipApplicationDocumentDetail.Count > 0)
                    {
                        busCitizenshipApplicationDocumentDetail lllstbusCitizenshipApplicationDocumentDetail = llstbusCitizenshipApplicationDocumentDetail.Where(x => x.idoBase.document_status_value == null).LastOrDefault();
                      
                        if (lllstbusCitizenshipApplicationDocumentDetail != null)
                        {
                            lllstbusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            lllstbusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                            lllstbusCitizenshipApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                            blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(lllstbusCitizenshipApplicationDocumentDetail);
                            lblCitizenshipApplicationDocumentDetail.SaveCitizenshipApplicationDocumentDetail();
                        }
                        else
                        {
                            busCitizenshipApplicationDocumentDetail llbusCitizenshipApplicationDocumentDetail = new busCitizenshipApplicationDocumentDetail();
                            llbusCitizenshipApplicationDocumentDetail.idoBase.document_status_id = 4025;
                            llbusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_id = llbusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id;
                            llbusCitizenshipApplicationDocumentDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                            llbusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            if (llbusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                            {
                                llbusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                                llbusCitizenshipApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                            }
                            blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(llbusCitizenshipApplicationDocumentDetail);
                            lblCitizenshipApplicationDocumentDetail.SaveCitizenshipApplicationDocumentDetail();
                        }

                    }
                }
                else
                {
                    lbusCitizenshipApplicationDocuments.idoBase.citizenship_application_id = abusPCCRequestData.application_id;
                    lbusCitizenshipApplicationDocuments.idoBase.document_for_id = 4010;
                    lbusCitizenshipApplicationDocuments.idoBase.document_for_value = document_for_value;
                    lbusCitizenshipApplicationDocuments.idoBase.document_for_source_id = abusPCCRequestData.application_primary_applicant_detail_id;
                    lbusCitizenshipApplicationDocuments.idoBase.document_type_id = 4011;
                    lbusCitizenshipApplicationDocuments.idoBase.document_type_value = "REPOL";
                    lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                    lbusCitizenshipApplicationDocuments.idoBase.police_portal_document_id = abusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;
                    lbusCitizenshipApplicationDocuments.idoBase.is_uploaded_from_pcc = "Y";

                    busCitizenshipApplicationDocumentDetail lbusCitizenshipApplicationDocumentDetail = new busCitizenshipApplicationDocumentDetail();
                    lbusCitizenshipApplicationDocumentDetail.idoBase.document_status_id = 4025;
                    lbusCitizenshipApplicationDocumentDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                    lbusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                    if (lbusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        lbusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                        lbusCitizenshipApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                        lbusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.SaveDocumentFilePolicePortal(lbusCitizenshipApplicationDocumentDetail.ientDocumentFile);
                    }
                    lbusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail.Add(lbusCitizenshipApplicationDocumentDetail);

                    lbusCitizenshipApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new blCitizenshipApplicationDocuments(lbusCitizenshipApplicationDocuments);
                    lblCitizenshipApplicationDocuments.UploadDocumentusingReferenceType();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        private void InsertStudyPermitApplicationDcoument(busPCCRequestData abusPCCRequestData, busPolicePortalUploadDocument abusPolicePortalUploadDocument)
        {
            busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
            lbusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail = new List<busStudyPermitApplicationDocumentsDetail>();
            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
            string document_for_value = string.Empty;
            try
            {
                if (abusPCCRequestData.is_applicant == "Y")
                {
                    document_for_value = "PRIAP";
                }
                else
                {
                    document_for_value = "DEPEN";
                }
                busStudyPermitApplicationDocuments llbusStudyPermitApplicationDocuments = dlBase.Select<busStudyPermitApplicationDocuments>(new string[] { "STUDY_PERMIT_APPLICATION_ID", "DOCUMENT_FOR_SOURCE_ID", "DOCUMENT_FOR_VALUE", "DOCUMENT_TYPE_VALUE" },
                new string[] { "=", "=", "=", "=" }, new object[] { abusPCCRequestData.application_id, abusPCCRequestData.application_primary_applicant_detail_id, document_for_value, "REPOL" }).LastOrDefault();

                if (llbusStudyPermitApplicationDocuments != null && llbusStudyPermitApplicationDocuments.idoBase != null)
                {
                    List<busStudyPermitApplicationDocumentsDetail> llstbusStudyPermitApplicationDocumentsDetail = dlBase.Select<busStudyPermitApplicationDocumentsDetail>(new string[] { "STUDY_PERMIT_APPLICATION_DOCUMENT_ID" },
                      new string[] { "=" }, new object[] { llbusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id }).ToList();

                    if (llstbusStudyPermitApplicationDocumentsDetail != null && llstbusStudyPermitApplicationDocumentsDetail.Count > 0)
                    {
                        busStudyPermitApplicationDocumentsDetail lllstbusStudyPermitApplicationDocumentsDetail=llstbusStudyPermitApplicationDocumentsDetail.Where(x => x.idoBase.document_status_value == null).LastOrDefault();

                        if(lllstbusStudyPermitApplicationDocumentsDetail != null)
                        {
                            lllstbusStudyPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            lllstbusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                            lllstbusStudyPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                            lllstbusStudyPermitApplicationDocumentsDetail.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                            blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(lllstbusStudyPermitApplicationDocumentsDetail);
                            lblStudyPermitApplicationDocumentsDetail.SaveStudyPermitApplicationDocumentDetail();
                        }
                        else
                        {
                            busStudyPermitApplicationDocumentsDetail llbusStudyPermitApplicationDocumentsDetail = new busStudyPermitApplicationDocumentsDetail();
                            llbusStudyPermitApplicationDocumentsDetail.idoBase.document_status_id = 4025;
                            llbusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_id = llbusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id;
                            llbusStudyPermitApplicationDocumentsDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                            llbusStudyPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            if (llbusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                            {
                                llbusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                                llbusStudyPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                            }
                            llbusStudyPermitApplicationDocumentsDetail.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                            blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(llbusStudyPermitApplicationDocumentsDetail);
                            lblStudyPermitApplicationDocumentsDetail.SaveStudyPermitApplicationDocumentDetail();
                        }               
                    }
                }
                else
                {
                    lbusStudyPermitApplicationDocuments.idoBase.study_permit_application_id = abusPCCRequestData.application_id;
                    lbusStudyPermitApplicationDocuments.idoBase.document_for_id = 4010;
                    lbusStudyPermitApplicationDocuments.idoBase.document_for_value = document_for_value;
                    lbusStudyPermitApplicationDocuments.idoBase.document_for_source_id = abusPCCRequestData.application_primary_applicant_detail_id;
                    lbusStudyPermitApplicationDocuments.idoBase.document_type_id = 4011;
                    lbusStudyPermitApplicationDocuments.idoBase.document_type_value = "REPOL";
                    lbusStudyPermitApplicationDocuments.idoBase.is_mandatory = "N";
                    lbusStudyPermitApplicationDocuments.idoBase.is_uploaded_from_pcc = "Y";
                    lbusStudyPermitApplicationDocuments.idoBase.police_portal_document_id = abusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;
                    busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentsDetail = new busStudyPermitApplicationDocumentsDetail();
                    lbusStudyPermitApplicationDocumentsDetail.idoBase.document_status_id = 4025;
                    lbusStudyPermitApplicationDocumentsDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                    
                    lbusStudyPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                    if (lbusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        lbusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                        lbusStudyPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                        lbusStudyPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.SaveDocumentFilePolicePortal(lbusStudyPermitApplicationDocumentsDetail.ientDocumentFile);
                    }
                    lbusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail.Add(lbusStudyPermitApplicationDocumentsDetail);

                    lbusStudyPermitApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(lbusStudyPermitApplicationDocuments);
                    lblStudyPermitApplicationDocuments.UploadDocumentusingReferenceType();
                }       
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        private void InsertExemptionApplicationDcoument(busPCCRequestData abusPCCRequestData, busPolicePortalUploadDocument abusPolicePortalUploadDocument)
        {
            busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
            lbusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail = new List<busExemptionApplicationDocumentDetail>();
            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
            string document_for_value = string.Empty;
            try
            {
                if (abusPCCRequestData.is_applicant == "Y")
                {
                    document_for_value = "PRIAP";
                }
                else
                {
                    document_for_value = "DEPEN";
                }
                busExemptionApplicationDocuments llbusExemptionApplicationDocuments = dlBase.Select<busExemptionApplicationDocuments>(new string[] { "EXEMPTION_APPLICATION_ID", "DOCUMENT_FOR_SOURCE_ID", "DOCUMENT_FOR_VALUE", "DOCUMENT_TYPE_VALUE" },
                new string[] { "=", "=", "=", "=" }, new object[] { abusPCCRequestData.application_id, abusPCCRequestData.application_primary_applicant_detail_id, document_for_value, "REPOL" }).LastOrDefault();

                if (llbusExemptionApplicationDocuments != null && llbusExemptionApplicationDocuments.idoBase != null)
                {
                    List<busExemptionApplicationDocumentDetail> llstbusExemptionApplicationDocumentDetail = dlBase.Select<busExemptionApplicationDocumentDetail>(new string[] { "EXEMPTION_APPLICATION_DOCUMENT_ID" },
                      new string[] { "=" }, new object[] { llbusExemptionApplicationDocuments.idoBase.exemption_application_document_id }).ToList();

                    if (llstbusExemptionApplicationDocumentDetail != null && llstbusExemptionApplicationDocumentDetail.Count > 0)
                    {
                        busExemptionApplicationDocumentDetail lllstbusExemptionApplicationDocumentDetail = llstbusExemptionApplicationDocumentDetail.Where(x => x.idoBase.document_status_value == null).LastOrDefault();

                        if (lllstbusExemptionApplicationDocumentDetail != null)
                        {
                            lllstbusExemptionApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            lllstbusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                            lllstbusExemptionApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                            blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentDetail = new blExemptionApplicationDocumentDetail(lllstbusExemptionApplicationDocumentDetail);
                            lblExemptionApplicationDocumentDetail.SaveExemptionApplicationDocumentDetail();
                        }
                        else
                        {
                            busExemptionApplicationDocumentDetail llbusExemptionApplicationDocumentDetail = new busExemptionApplicationDocumentDetail();
                            llbusExemptionApplicationDocumentDetail.idoBase.document_status_id = 4025;
                            llbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_id = llbusExemptionApplicationDocuments.idoBase.exemption_application_document_id;
                            llbusExemptionApplicationDocumentDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                            llbusExemptionApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            if (llbusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                            {
                                llbusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                                llbusExemptionApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                            }
                            blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentDetail = new blExemptionApplicationDocumentDetail(llbusExemptionApplicationDocumentDetail);
                            lblExemptionApplicationDocumentDetail.SaveExemptionApplicationDocumentDetail();
                        }
                    }
                }
                else
                {
                    lbusExemptionApplicationDocuments.idoBase.exemption_application_id = abusPCCRequestData.application_id;
                    lbusExemptionApplicationDocuments.idoBase.document_for_id = 4010;
                    lbusExemptionApplicationDocuments.idoBase.document_for_value = document_for_value;
                    lbusExemptionApplicationDocuments.idoBase.document_for_source_id = abusPCCRequestData.application_primary_applicant_detail_id;
                    lbusExemptionApplicationDocuments.idoBase.document_type_id = 4011;
                    lbusExemptionApplicationDocuments.idoBase.document_type_value = "REPOL";
                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                    lbusExemptionApplicationDocuments.idoBase.is_uploaded_from_pcc = "Y";
                    lbusExemptionApplicationDocuments.idoBase.police_portal_document_id = abusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;

                    busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail = new busExemptionApplicationDocumentDetail();
                    lbusExemptionApplicationDocumentDetail.idoBase.document_status_id = 4025;
                    lbusExemptionApplicationDocumentDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                    
                    lbusExemptionApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                    if (lbusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        lbusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                        lbusExemptionApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                        lbusExemptionApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.SaveDocumentFilePolicePortal(lbusExemptionApplicationDocumentDetail.ientDocumentFile);
                    }
                    lbusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail.Add(lbusExemptionApplicationDocumentDetail);

                    lbusExemptionApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blExemptionApplicationDocuments lblExemptionApplicationDocuments = new blExemptionApplicationDocuments(lbusExemptionApplicationDocuments);
                    lblExemptionApplicationDocuments.UploadDocumentusingReferenceType();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        private void InsertVisitorsPermitApplicationDcoument(busPCCRequestData abusPCCRequestData, busPolicePortalUploadDocument abusPolicePortalUploadDocument)
        {
            busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
            lbusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails = new List<busVisitorsVisaApplicationDocumentDetail>();
            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
            string document_for_value = string.Empty;
            try
            {
                if (abusPCCRequestData.is_applicant == "Y")
                {
                    document_for_value = "PRIAP";
                }
                else
                {
                    document_for_value = "DEPEN";
                }
                busVisitorsVisaApplicationDocuments llbusVisitorsVisaApplicationDocuments = dlBase.Select<busVisitorsVisaApplicationDocuments>(new string[] { "VISITORS_VISA_APPLICATION_ID", "DOCUMENT_FOR_SOURCE_ID", "DOCUMENT_FOR_VALUE", "DOCUMENT_TYPE_VALUE" },
                new string[] { "=", "=", "=", "=" }, new object[] { abusPCCRequestData.application_id, abusPCCRequestData.application_primary_applicant_detail_id, document_for_value, "REPOL" }).LastOrDefault();

                if (llbusVisitorsVisaApplicationDocuments != null && llbusVisitorsVisaApplicationDocuments.idoBase != null)
                {
                    List<busVisitorsVisaApplicationDocumentDetail> llstbusExemptionApplicationDocumentDetail = dlBase.Select<busVisitorsVisaApplicationDocumentDetail>(new string[] { "VISITORS_VISA_APPLICATION_DOCUMENTS_ID" },
                      new string[] { "=" }, new object[] { llbusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id }).ToList();

                    if (llstbusExemptionApplicationDocumentDetail != null && llstbusExemptionApplicationDocumentDetail.Count > 0)
                    {
                        busVisitorsVisaApplicationDocumentDetail lllstbusVisitorsVisaApplicationDocumentDetail = llstbusExemptionApplicationDocumentDetail.Where(x => x.idoBase.document_status_value == null).LastOrDefault();

                        if (lllstbusVisitorsVisaApplicationDocumentDetail != null)
                        {
                            lllstbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            lllstbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                            lllstbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                            blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(lllstbusVisitorsVisaApplicationDocumentDetail);
                            lblVisitorsVisaApplicationDocumentDetail.SaveVisitorsVisaApplicationDocumentDetail();
                        }
                        else
                        {
                            busVisitorsVisaApplicationDocumentDetail llbusVisitorsVisaApplicationDocumentDetail = new busVisitorsVisaApplicationDocumentDetail();
                            llbusVisitorsVisaApplicationDocumentDetail.idoBase.document_status_id = 4025;
                            llbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_documents_id = llbusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id;
                            llbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                            llbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            if (llbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                            {
                                llbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                                llbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                            }
                            blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(llbusVisitorsVisaApplicationDocumentDetail);
                            lblVisitorsVisaApplicationDocumentDetail.SaveVisitorsVisaApplicationDocumentDetail();
                        }
                    }
                }
                else
                {
                    lbusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_id = abusPCCRequestData.application_id;
                    lbusVisitorsVisaApplicationDocuments.idoBase.document_for_id = 4010;
                    lbusVisitorsVisaApplicationDocuments.idoBase.document_for_value = document_for_value;
                    lbusVisitorsVisaApplicationDocuments.idoBase.document_for_source_id = abusPCCRequestData.application_primary_applicant_detail_id;
                    lbusVisitorsVisaApplicationDocuments.idoBase.document_type_id = 4011;
                    lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = "REPOL";
                    lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = "N";
                    lbusVisitorsVisaApplicationDocuments.idoBase.is_uploaded_from_pcc = "Y";
                    lbusVisitorsVisaApplicationDocuments.idoBase.police_portal_document_id = abusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;

                    busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail = new busVisitorsVisaApplicationDocumentDetail();
                    lbusVisitorsVisaApplicationDocumentDetail.idoBase.document_status_id = 4025;
                    lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                    
                    lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                    if (lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId = 0;
                        lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.IdoObjState = "None";
                        lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = lPolicePortalServiceLogic.SaveDocumentFilePolicePortal(lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile);
                    }
                    lbusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails.Add(lbusVisitorsVisaApplicationDocumentDetail);

                    lbusVisitorsVisaApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(lbusVisitorsVisaApplicationDocuments);
                    lblVisitorsVisaApplicationDocuments.UploadDocumentusingReferenceType();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }


        private void InsertWorkPermitApplicationDcoument(busPCCRequestData abusPCCRequestData, busPolicePortalUploadDocument abusPolicePortalUploadDocument)
        {
            busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            lbusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail = new List<busWorkPermitApplicationDocumentsDetail>();
            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
            string document_for_value = string.Empty;
            try
            {
                if (abusPCCRequestData.is_applicant == "Y")
                {
                    document_for_value = "PRIAP";
                }
                else
                {
                    document_for_value = "DEPEN";
                }
                busWorkPermitApplicationDocuments llbusWorkPermitApplicationDocuments = dlBase.Select<busWorkPermitApplicationDocuments>(new string[] { "WORK_PERMIT_APPLICATION_ID", "DOCUMENT_FOR_SOURCE_ID", "DOCUMENT_FOR_VALUE", "DOCUMENT_TYPE_VALUE" },
               new string[] { "=", "=", "=", "=" }, new object[] { abusPCCRequestData.application_id, abusPCCRequestData.application_primary_applicant_detail_id, document_for_value, "REPOL" }).LastOrDefault();

                if (llbusWorkPermitApplicationDocuments != null && llbusWorkPermitApplicationDocuments.idoBase != null)
                {
                    List<busWorkPermitApplicationDocumentsDetail> llstbusWorkPermitApplicationDocumentsDetail = dlBase.Select<busWorkPermitApplicationDocumentsDetail>(new string[] { "WORK_PERMIT_APPLICATION_DOCUMENT_ID" },
                      new string[] { "=" }, new object[] { llbusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id }).ToList();

                    if (llstbusWorkPermitApplicationDocumentsDetail != null && llstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                    {
                        busWorkPermitApplicationDocumentsDetail lllstbusWorkPermitApplicationDocumentsDetail = llstbusWorkPermitApplicationDocumentsDetail.Where(x => x.idoBase.document_status_value == null).LastOrDefault();

                        if (lllstbusWorkPermitApplicationDocumentsDetail != null)
                        {
                            lllstbusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            lllstbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                            lllstbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                            blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lllstbusWorkPermitApplicationDocumentsDetail);
                            lblWorkPermitApplicationDocumentsDetail.SaveWorkPermitApplicationDocumentsDetail();
                        }
                        else
                        {
                            busWorkPermitApplicationDocumentsDetail llbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
                            llbusWorkPermitApplicationDocumentsDetail.idoBase.document_status_id = 4025;
                            llbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id = llbusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id;
                            llbusWorkPermitApplicationDocumentsDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                            llbusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            if (llbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                            {
                                llbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                                llbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                            }
                            blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(llbusWorkPermitApplicationDocumentsDetail);
                            lblWorkPermitApplicationDocumentsDetail.SaveWorkPermitApplicationDocumentsDetail();
                        }
                    }
                }
                else
                {
                    lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_id = abusPCCRequestData.application_id;
                    lbusWorkPermitApplicationDocuments.idoBase.document_for_id = 4010;
                    lbusWorkPermitApplicationDocuments.idoBase.document_for_value = document_for_value;
                    lbusWorkPermitApplicationDocuments.idoBase.document_for_source_id = abusPCCRequestData.application_primary_applicant_detail_id;
                    lbusWorkPermitApplicationDocuments.idoBase.document_type_id = 4011;
                    lbusWorkPermitApplicationDocuments.idoBase.document_type_value = "REPOL";
                    lbusWorkPermitApplicationDocuments.idoBase.is_mandatory = "N";
                    lbusWorkPermitApplicationDocuments.idoBase.is_uploaded_from_pcc = "Y";
                    lbusWorkPermitApplicationDocuments.idoBase.police_portal_document_id = abusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;

                    busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
                    lbusWorkPermitApplicationDocumentsDetail.idoBase.document_status_id = 4025;
                    lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile = new Master.Entity.entDocumentFile();

                    lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                    if (lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                        lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                        lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.SaveDocumentFilePolicePortal(lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile);
                    }
                    lbusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail.Add(lbusWorkPermitApplicationDocumentsDetail);

                    lbusWorkPermitApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(lbusWorkPermitApplicationDocuments);
                    lblWorkPermitApplicationDocuments.UploadDocumentusingReferenceType();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }


        private void InsertInvestorPermitApplicationDcoument(busPCCRequestData abusPCCRequestData, busPolicePortalUploadDocument abusPolicePortalUploadDocument)
        {
            busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
            lbusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail = new List<busInvestorPermitApplicationDocumentsDetail>();
            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
            string document_for_value = string.Empty;
            try
            {
                if (abusPCCRequestData.is_applicant == "Y")
                {
                    document_for_value = "PRIAP";
                }
                else
                {
                    document_for_value = "DEPEN";
                }
                busInvestorPermitApplicationDocuments llbusInvestorPermitApplicationDocuments = dlBase.Select<busInvestorPermitApplicationDocuments>(new string[] { "INVESTOR_PERMIT_application_id", "DOCUMENT_FOR_SOURCE_ID", "DOCUMENT_FOR_VALUE", "DOCUMENT_TYPE_VALUE" },
               new string[] { "=", "=", "=", "=" }, new object[] { abusPCCRequestData.application_id, abusPCCRequestData.application_primary_applicant_detail_id, document_for_value, "REPOL" }).LastOrDefault();

                if (llbusInvestorPermitApplicationDocuments != null && llbusInvestorPermitApplicationDocuments.idoBase != null)
                {
                    List<busInvestorPermitApplicationDocumentsDetail> llstbusInvestorPermitApplicationDocumentsDetail = dlBase.Select<busInvestorPermitApplicationDocumentsDetail>(new string[] { "INVESTOR_PERMIT_APPLICATION_DOCUMENT_ID" },
                      new string[] { "=" }, new object[] { llbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id }).ToList();

                    if (llstbusInvestorPermitApplicationDocumentsDetail != null && llstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
                    {
                        busInvestorPermitApplicationDocumentsDetail lllstbusInvestorPermitApplicationDocumentsDetail = llstbusInvestorPermitApplicationDocumentsDetail.Where(x => x.idoBase.document_status_value == null).LastOrDefault();

                        if (lllstbusInvestorPermitApplicationDocumentsDetail != null)
                        {
                            lllstbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            lllstbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                            lllstbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                            blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lllstbusInvestorPermitApplicationDocumentsDetail);
                            lblInvestorPermitApplicationDocumentsDetail.SaveInvestorPermitApplicationDocumentsDetail();
                        }
                        else
                        {
                            busInvestorPermitApplicationDocumentsDetail llbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
                            llbusInvestorPermitApplicationDocumentsDetail.idoBase.document_status_id = 4025;
                            llbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_id = llbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id;
                            llbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                            llbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                            if (llbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                            {
                                llbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                                llbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                            }
                            blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(llbusInvestorPermitApplicationDocumentsDetail);
                            lblInvestorPermitApplicationDocumentsDetail.SaveInvestorPermitApplicationDocumentsDetail();
                        }
                    }
                }
                else
                {
                    lbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_id = abusPCCRequestData.application_id;
                    lbusInvestorPermitApplicationDocuments.idoBase.document_for_id = 4010;
                    lbusInvestorPermitApplicationDocuments.idoBase.document_for_value = document_for_value;
                    lbusInvestorPermitApplicationDocuments.idoBase.document_for_source_id = abusPCCRequestData.application_primary_applicant_detail_id;
                    lbusInvestorPermitApplicationDocuments.idoBase.document_type_id = 4011;
                    lbusInvestorPermitApplicationDocuments.idoBase.document_type_value = "REPOL";
                    lbusInvestorPermitApplicationDocuments.idoBase.is_mandatory = "N";
                    lbusInvestorPermitApplicationDocuments.idoBase.is_uploaded_from_pcc = "Y";
                    lbusInvestorPermitApplicationDocuments.idoBase.police_portal_document_id = abusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;

                    busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
                    lbusInvestorPermitApplicationDocumentsDetail.idoBase.document_status_id = 4025;
                    lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = new Master.Entity.entDocumentFile();
                    
                    lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFileWithContent(abusPolicePortalUploadDocument.idoBase.document_file_id);
                    if (lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = 0;
                        lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.IdoObjState = "None";
                        lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lPolicePortalServiceLogic.SaveDocumentFilePolicePortal(lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile);
                    }
                    lbusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail.Add(lbusInvestorPermitApplicationDocumentsDetail);

                    lbusInvestorPermitApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(lbusInvestorPermitApplicationDocuments);
                    lblInvestorPermitApplicationDocuments.SaveInvestorPermitApplicationDocuments();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        private static busPCCRequestData GetPCCRequestData(DataRow dr, busPolicePortalUploadDocument lbusPolicePortalUploadDocument)
        {
            busPCCRequestData lbusPCCRequestData = new busPCCRequestData();
            if (dr != null)
            {      
                if (dr["PERMIT_APPLICATION_ID"] != DBNull.Value)
                {
                    lbusPCCRequestData.permit_application_id = Convert.ToInt64(dr["PERMIT_APPLICATION_ID"]);
                }
                if (dr["PERMIT_APPLICATION_NO"] != DBNull.Value)
                {
                    lbusPCCRequestData.permit_application_no = Convert.ToString(dr["PERMIT_APPLICATION_NO"]);
                }
                if (dr["PERMIT_CATEGORY_VALUE"] != DBNull.Value)
                {
                    lbusPCCRequestData.permit_category = Convert.ToString(dr["PERMIT_CATEGORY_VALUE"]);
                }
                if (dr["PERMIT_TYPE_VALUE"] != DBNull.Value)
                {
                    lbusPCCRequestData.permit_type = Convert.ToString(dr["PERMIT_TYPE_VALUE"]);
                }
                if (dr["APPLICATION_TYPE_VALUE"] != DBNull.Value)
                {
                    lbusPCCRequestData.application_type = Convert.ToString(dr["APPLICATION_TYPE_VALUE"]);
                }
                if (dr["APPLICATION_CATEGORY_VALUE"] != DBNull.Value)
                {
                    lbusPCCRequestData.application_category = Convert.ToString(dr["APPLICATION_CATEGORY_VALUE"]);
                }
                if (dr["PASSPORT_NUMBER"] != DBNull.Value)
                {
                    lbusPCCRequestData.passport_no = Convert.ToString(dr["PASSPORT_NUMBER"]);
                }
                if (dr["APPLICANT_NAME"] != DBNull.Value)
                {
                    lbusPCCRequestData.applicant_name = Convert.ToString(dr["APPLICANT_NAME"]);
                }
                if (dr["DATE_OF_BIRTH"] != DBNull.Value)
                {
                    lbusPCCRequestData.date_of_birth = Convert.ToDateTime(dr["DATE_OF_BIRTH"]);
                }
                if (dr["NATIONALITY_VALUE"] != DBNull.Value)
                {
                    lbusPCCRequestData.nationality = Convert.ToString(dr["NATIONALITY_VALUE"]);
                }
                if(lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id >0)
                {

                    lbusPCCRequestData.pcc_upload_document_id = lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;
                }
                if (lbusPolicePortalUploadDocument.idoBase.document_file_id > 0)
                {

                    lbusPCCRequestData.document_file_id = lbusPolicePortalUploadDocument.idoBase.document_file_id;
                }

                if (dr["IS_APPLICANT"] != DBNull.Value)
                {
                    lbusPCCRequestData.is_applicant = Convert.ToString(dr["IS_APPLICANT"]);
                }
                if (dr["APPLICATION_ID"] != DBNull.Value)
                {
                    lbusPCCRequestData.application_id = Convert.ToInt64(dr["APPLICATION_ID"]);
                }
                if (dr["APPLICATION_PRIMARY_APPLICANT_DETAIL_ID"] != DBNull.Value)
                {
                    lbusPCCRequestData.application_primary_applicant_detail_id = Convert.ToInt64(dr["APPLICATION_PRIMARY_APPLICANT_DETAIL_ID"]);
                }
                return lbusPCCRequestData;
            }

            return null;
        }


        #endregion

        #region Admin
        public entconfigValueList GetAllConfigValuesByConfigId(int aintConfigId)
        {
            entconfigValueList lentConfigValueList = new entconfigValueList();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entIntData lentIntData = new entIntData();
                    lentIntData.Data = aintConfigId;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentConfigValueList = _admin_service_client.GetConfigValuesonConfigID(lentIntData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentConfigValueList;
        }
        public entConfigMetaDataList GetConfigMetaDataByConfigIdConfigValue(int configid, string configconst)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            entIntStringData lentIntStringData = new entIntStringData();
            lentIntStringData.Data1 = configid;
            lentIntStringData.Data2 = configconst;

            try
            {
                if (lentIntStringData.Data1 > 0)
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentConfigMetaDataList = _admin_service_client.GetMetadatasUsingConfigIdAndConfigConst(lentIntStringData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentConfigMetaDataList;
        }

        public entConfigMetaDataList SaveConfigMetaData(entConfigMetaData lentConfigMetaData)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();

            try
            {
                if (lentConfigMetaData != null)
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentConfigMetaDataList = _admin_service_client.SaveConfigMetaData(lentConfigMetaData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentConfigMetaDataList;
        }

        #endregion
        private void UpdateMetadataofOnHoldApplicationBatch(bool is_before_condition = false)
        {
            try
            {
                entConfigMetaDataList lentConfigMetaDataList = GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    if (!is_before_condition)
                    {
                        entConfigMetaData lentlastrunningtimeConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault();
                        if (lentlastrunningtimeConfigMetaData != null)
                        {
                            lentlastrunningtimeConfigMetaData.MetaDataValue = DateTime.Now.ToString();
                            SaveConfigMetaData(lentlastrunningtimeConfigMetaData);
                        }
                        entConfigMetaData lentbatchtorunConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault();
                        if (lentbatchtorunConfigMetaData != null)
                        {
                            lentbatchtorunConfigMetaData.MetaDataValue = MasterConstants.NoConst;
                            SaveConfigMetaData(lentbatchtorunConfigMetaData);
                        }
                    }
                    else
                    {
                        entConfigMetaData lentbatchtorunConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault();
                        if (lentbatchtorunConfigMetaData != null)
                        {
                            entConfigMetaData lentlastrunningtimeConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault();
                            DateTime date = Convert.ToDateTime(lentlastrunningtimeConfigMetaData.MetaDataValue).Date.AddDays(1).AddMinutes(-1);
                            if (date <= Convert.ToDateTime(("00:00")))
                            {
                                lentbatchtorunConfigMetaData.MetaDataValue = MasterConstants.YesConst;
                                SaveConfigMetaData(lentbatchtorunConfigMetaData);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        private void InitializeDataForOnHoldApplicationBatch()
        {
            try
            {
                entConfigMetaDataList lentConfigMetaDataList = GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
                //SetValuesForOnHoldApplicationBatch(lentConfigMetaDataList);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<busPolicePortalUploadDocument> LoadUploadedPCCDocument()
        {
            List<busPolicePortalUploadDocument> lstbusPolicePortalUploadDocument = new List<busPolicePortalUploadDocument> ();
            try
            {
               lstbusPolicePortalUploadDocument = dlBase.Select<busPolicePortalUploadDocument>(new string[] { "UPLOADED_DOCUMENT_STATUS_VALUE" }, new string[] { "=" }, new object[] { PolicePortalConstants.PolicePortal.UploadDocumentStatus.UPLOADED }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusPolicePortalUploadDocument;
        }

        private void LoadPrimaryApplicantandDependentBasedonPassNoDOBNation()
        {
            try
            {
                List<busPolicePortalUploadDocument> lstWorkPermitApplicationDocuments = dlBase.Select<busPolicePortalUploadDocument>(new string[] { "UPLOADED_DOCUMENT_STATUS_VALUE" }, new string[] { "=" }, new object[] { PolicePortalConstants.PolicePortal.UploadDocumentStatus.UPLOADED }).ToList();


                entConfigMetaDataList lentConfigMetaDataList = GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        #region WorkPermit

        //private void WorkPermitPrimaryApplicant(string PassportNo,DateTime? DOB,string Nationality)
        //{
        //    try
        //    {
        //     DataSet ldataset=   dlBase.SelectSP("APP_SP_LoadInvestorApplicationDocumentforContentverseUpload", new string[] { "@Passportno", "@DOB", "@Natinality" },
        //      new object[] { PassportNo, DOB , Nationality });
        //        List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail = new List<busWorkPermitApplicationDocumentsDetail>();







        //        if (ldataset.Tables[0] != null && ldataset.Tables[0].Rows.Count > 0)
        //        {
        //            lstbusWorkPermitApplicationDocumentsDetail = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldataset.Tables[0]).ToList();
        //        }
        //        if(lstbusWorkPermitApplicationDocumentsDetail!=null&& lstbusWorkPermitApplicationDocumentsDetail.Count>0)
        //        {
        //            foreach(var obj in lstbusWorkPermitApplicationDocumentsDetail)
        //            {

        //            }
        //        }



        //        busPermitApplication lbusPermitApplication = new busPermitApplication();
        //        if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.work_permit_category)
        //        {

        //        }

        //        BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic("PCCuploadBatch");
        //        entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //    }
        //}

        //private void WorkPermitDependent(string PassportNo, DateTime? DOB, string Nationality)
        //{
        //    try
        //    {
        //        List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantDependentsDetail>(new string[] { "PASSPORT_NUMBER", "DATE_OF_BIRTH", "COUNTRY_OF_PASSPORT_VALUE" }, new string[] { "=", "=", "=" }, new object[] { PassportNo, DOB, Nationality }).ToList();

        //        BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic("PCCuploadBatch");
        //        entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //    }
        //}

        #endregion

        #region Investor Permit

        //private void InvestorPermitPrimaryApplicant(string PassportNo, DateTime? DOB, string Nationality)
        //{
        //    try
        //    {
        //        List<busInvestorPermitApplicationPrimaryApplicantDetail> lbusInvestorPermitApplicationPrimaryApplicantDetail = dlBase.Select<busInvestorPermitApplicationPrimaryApplicantDetail>(new string[] { "PASSPORT_NUMBER", "DATE_OF_BIRTH", "NATIONALITY_VALUE" }, new string[] { "=", "=", "=" }, new object[] { PassportNo, DOB, Nationality }).ToList();

        //        BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic("PCCuploadBatch");
        //        entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //    }
        //}

        //private void InvestorPermitDependent(string PassportNo, DateTime? DOB, string Nationality)
        //{
        //    try
        //    {
        //        List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>(new string[] { "PASSPORT_NUMBER", "DATE_OF_BIRTH", "COUNTRY_OF_PASSPORT_VALUE" }, new string[] { "=", "=", "=" }, new object[] { PassportNo, DOB, Nationality }).ToList();

        //        BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic("PCCuploadBatch");
        //        entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //    }
        //}

        #endregion
    }
    internal class busPCCRequestData
    {
        [DataMember]
        public long permit_application_id { get; set; }
        [DataMember]
        public string permit_application_no { get; set; }
        [DataMember]
        public string passport_no { get; set; }
        [DataMember]
        public string nationality { get; set; }
        [DataMember]
        public string permit_category { get; set; }
        [DataMember]
        public string permit_type { get; set; }
        [DataMember]
        public string application_type { get; set; }
        [DataMember]
        public string status_value { get; set; }
        [DataMember]
        public DateTime date_of_birth { get; set; }
        [DataMember]
        public string gender { get; set; }
        [DataMember]
        public string application_category { get; set; }
        [DataMember]
        public string applicant_name { get; set; }
        [DataMember]
        public long document_file_id { get; set; }
        [DataMember]
        public long pcc_upload_document_id { get; set; }
        [DataMember]
        public string is_applicant { get; set; }
        [DataMember]
        public long application_primary_applicant_detail_id { get; set; }
        [DataMember]
        public long application_id { get; set; }
    }

}
