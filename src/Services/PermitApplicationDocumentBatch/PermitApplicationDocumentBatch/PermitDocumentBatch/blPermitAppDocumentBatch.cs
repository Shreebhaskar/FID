
using ApplicationConstants;
using ApplicationObjects;
using BatchService;
using DMSRestAPIIntegration;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalBusinessLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using ITGAdminServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PermitApplicationDocumentBatch.PermitDocumentBatch;
using System.Data;

namespace PermitApplicationDocumentBatch
{
    public class blPermitAppDocumentBatch
    {
        internal void ExecutePermitAppDocUploadToContentVerseBatch()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    Console.WriteLine(PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName + "execution started at " + DateTime.Now);
                    PermitAppDocumentBatchUtility.InsertProcessLog(PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName, PermitAppDocumentBatchConstants.LogType.DETAIL_TYPE_CONST, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName + "execution started at " + DateTime.Now);
                    string query = @"select DISTINCT APA.* from APP_PERMIT_APPLICATION APA with(nolock)
                    where (APA.IS_DOCUMENT_UPLOADED !='Y') and apa.STATUS_VALUE in ('APPRV', 'REJEC') ORDER BY 1 ASC";

                    List<busPermitApplication> lstbusPermitApplication = dlBase.Select<busPermitApplication>(query,
                         new string[] { }, new object[] { }).ToList();

                    if (lstbusPermitApplication == null || lstbusPermitApplication.Count == 0)
                        return;
                    else
                    {
                        foreach(busPermitApplication lbusPermitApplication in lstbusPermitApplication)
                        {
                            blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                            lblPermitApplication.Open();
                            UploadPermitApplicationDocumentsintoContentVerse(lbusPermitApplication);
                        }
                    }
                    PermitAppDocumentBatchUtility.InsertProcessLog(PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName, PermitAppDocumentBatchConstants.LogType.DETAIL_TYPE_CONST, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName + "execution ended at " + DateTime.Now);
                    Console.WriteLine(PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName + "execution ended at " + DateTime.Now);

                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at ExecutePermitAppDocUploadToContentVerseBatch() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
        }

        private void UploadPermitApplicationDocumentsintoContentVerse(busPermitApplication abusPermitApplication)
        {
            string dms_login_session_Id = string.Empty;
            string permit_application_no = string.Empty;
            try
            {
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && !string.IsNullOrWhiteSpace(abusPermitApplication.idoBase.permit_type_value)&& !string.IsNullOrWhiteSpace(abusPermitApplication.idoBase.permit_category_value) && !string.IsNullOrWhiteSpace(abusPermitApplication.idoBase.permit_type_description))
                {
                    dms_login_session_Id = blDMS.GetLoginSessionID(abusPermitApplication.idoBase.permit_category_value);
                    if (!string.IsNullOrWhiteSpace(dms_login_session_Id) && Convert.ToInt64(dms_login_session_Id) > 0)
                    {
                        List<busPermitApplicationDocumentDetailsToContentverse> llstbusPermitApplicationDocumentDetailsToContentverse = GetAllDocumentsTobeUploadedInContentVerse(abusPermitApplication);
                        if (llstbusPermitApplicationDocumentDetailsToContentverse != null && llstbusPermitApplicationDocumentDetailsToContentverse.Count > 0)
                        {
                            string application_folder_id = CheckAndCreateFolderForTheApplication(abusPermitApplication, dms_login_session_Id);
                            if (!string.IsNullOrWhiteSpace(application_folder_id) && application_folder_id != DMSContants.CommonParameters.string_zero_value && Convert.ToInt64(application_folder_id) > 0)
                            {
                                UploadPermitDocumenttoContentVerse(abusPermitApplication, dms_login_session_Id, llstbusPermitApplicationDocumentDetailsToContentverse, application_folder_id);
                                if (!string.IsNullOrWhiteSpace(dms_login_session_Id))
                                {
                                    blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                                }
                            }
                            else
                            {
                                blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                                ErrorLog.Instance.WriteErrorLog("Application Folder cannot be created for Application - " + abusPermitApplication.idoBase.permit_application_no);
                            }
                        }
                        else
                        {
                            blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                if (!string.IsNullOrWhiteSpace(dms_login_session_Id))
                {
                    blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                }
                ErrorLog.Instance.WriteErrorLog(e);
                ErrorLog.Instance.WriteErrorLog("Exception occured while uploading documents of Application - " + abusPermitApplication.idoBase.permit_application_no);
                PermitAppDocumentBatchUtility.LogException("Error at UploadPermitApplicationDocumentsintoContentVerse() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
        }

        private void UploadPermitDocumenttoContentVerse(busPermitApplication abusPermitApplication, string dms_login_session_Id, List<busPermitApplicationDocumentDetailsToContentverse> alstbusPermitApplicationDocumentDetailsToContentverse, string application_folder_id)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(dms_login_session_Id) && !string.IsNullOrWhiteSpace(application_folder_id) && alstbusPermitApplicationDocumentDetailsToContentverse != null && alstbusPermitApplicationDocumentDetailsToContentverse.Count > 0)
                {
                    ErrorLog.Instance.WriteErrorLog("Started Uploading Documents of Application - " + abusPermitApplication.idoBase.permit_application_no);
                    ErrorLog.Instance.WriteErrorLog("Started Uploading Documents in the ContentverseFolder - " + application_folder_id);
                    foreach(busPermitApplicationDocumentDetailsToContentverse lbusPermitApplicationDocumentDetailsToContentverse in alstbusPermitApplicationDocumentDetailsToContentverse)
                    {
                        try
                        {
                            if (lbusPermitApplicationDocumentDetailsToContentverse != null && lbusPermitApplicationDocumentDetailsToContentverse.idoBase != null && lbusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_application_id > 0)
                            {
                                lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_folder_id = application_folder_id;
                                //lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_document_type_id = 1053;
                                JToken lJToken = blDMS.GetListOfIndicesOfDocumentType(dms_login_session_Id, lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_document_type_id, lbusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_category_value);
                                int index_count = 0;
                                List<string> files = new List<string>();
                                string file_content = lbusPermitApplicationDocumentDetailsToContentverse.idoBase.file_content.Split(",")[1];
                                if (!string.IsNullOrWhiteSpace(file_content))
                                {
                                    files.Add(file_content);
                                    string index_list_generate = GenerateIndicesList(lJToken, lbusPermitApplicationDocumentDetailsToContentverse, out index_count);
                                    if (!string.IsNullOrWhiteSpace(index_list_generate))
                                    {
                                        ErrorLog.Instance.WriteErrorLog(
                                            "Started Uploading Document(Document File Name - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_name
                                            + ", Document Name - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_type_description
                                            + ", Document File Id - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_id
                                            + ", Permit Application No - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_application_no + ") at " + DateTime.Now);
                                        using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic(lbusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_category_value);
                                        string saveddocument = srvDMS.SaveDocumentInContentVerse(dms_login_session_Id,
                                            Convert.ToInt64(lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_folder_id),
                                            lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_document_type_id,
                                            index_count,
                                            index_list_generate,
                                            lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_name,
                                            files);
                                        var josn = JsonConvert.DeserializeObject<JToken>(saveddocument);

                                        lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_document_ref_no = josn["docStatusCode"].ToString();
                                        if (string.IsNullOrWhiteSpace(lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_document_ref_no) || Convert.ToInt64(lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_document_ref_no) <= 0)
                                        {
                                            ErrorLog.Instance.WriteErrorLog(
                                                "Failed Uploading Document(Document File Name - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_name
                                                + ", Document Name - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_type_description
                                                + ", Document File Id - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_id
                                                + ", Permit Application No - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_application_no + ") at " + DateTime.Now);
                                            continue;
                                        }
                                        UpdateDocumentDetailsAfterUploadToContentverse(lbusPermitApplicationDocumentDetailsToContentverse);
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            ErrorLog.Instance.WriteErrorLog("Error ocuured while uploading document(Document File ID :- " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_id + ")");
                            PermitAppDocumentBatchUtility.LogException("Error at UploadPermitDocumenttoContentVerse() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
                            return;
                        }
                    }
                    UpdatePermitApplicationAfterDocumentUploadedToContentverse(abusPermitApplication);
                }
            }
            catch (Exception e)
            {
                if (!string.IsNullOrWhiteSpace(dms_login_session_Id))
                {
                    blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                }
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at UploadPermitDocumenttoContentVerse() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
        }

        private void UpdatePermitApplicationAfterDocumentUploadedToContentverse(busPermitApplication abusPermitApplication)
        {
            try
            {
                ErrorLog.Instance.WriteErrorLog("Started Updating Permit Application - " + abusPermitApplication.idoBase.permit_application_no);
                DataSet lDataSet = dlBase.SelectSP(PermitAppDocumentBatchConstants.SP_NAME.APP_SP_UpdatePermitApplicationAfterUploadToContentverse,
                    new string[] { "@PERMIT_APPLICATION_ID", "@PERMIT_CATEGORY_VALUE" },
                    new object[] { abusPermitApplication.idoBase.permit_application_id, abusPermitApplication.idoBase.permit_category_value });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    if (lDataSet.Tables[0].Rows[0][0] != DBNull.Value && Convert.ToString(lDataSet.Tables[0].Rows[0][0]) == MasterConstants.YesConst)
                    {
                        ErrorLog.Instance.WriteErrorLog("Succeed Updating Permit Application - " + abusPermitApplication.idoBase.permit_application_no);
                    }
                    else
                    {
                        ErrorLog.Instance.WriteErrorLog("Failed Updating Permit Application - " + abusPermitApplication.idoBase.permit_application_no);
                    }
                }
                else
                {
                    ErrorLog.Instance.WriteErrorLog("Failed Updating Permit Application - " + abusPermitApplication.idoBase.permit_application_no);
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                ErrorLog.Instance.WriteErrorLog("Failed Updating Permit Application - " + abusPermitApplication.idoBase.permit_application_no);
                PermitAppDocumentBatchUtility.LogException("Error at UpdatePermitApplicationAfterDocumentUploadedToContentverse() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
        }

        private void UpdateDocumentDetailsAfterUploadToContentverse(busPermitApplicationDocumentDetailsToContentverse lbusPermitApplicationDocumentDetailsToContentverse)
        {
            try
            {
                dlBase.SelectSP(PermitAppDocumentBatchConstants.SP_NAME.APP_SP_UpdateDocumentDetailsAfterUploadToContentverse,
                    new string[] { "@DOCUMENT_FILE_ID", "@APPLICATION_DOCUMENT_ID", "@APPLICATION_DOCUMENT_DETAIL_ID", "@PERMIT_APPLICATION_ID", "@PERMIT_CATEGORY_VALUE", "@CONTENTVERSE_FOLDER_ID", "@CONTENTVERSE_DOCUMENT_REF_NO" },
                    new object[] { lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_id,
                        lbusPermitApplicationDocumentDetailsToContentverse.idoBase.application_document_id,
                        lbusPermitApplicationDocumentDetailsToContentverse.idoBase.application_document_detail_id,
                        lbusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_application_id,
                        lbusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_category_value,
                        lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_folder_id,
                        lbusPermitApplicationDocumentDetailsToContentverse.idoBase.contentverse_document_ref_no
                    });
                ErrorLog.Instance.WriteErrorLog(
                    "Succeed Uploading Document(Document File Name - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_name
                    + ", Document Name - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_type_description
                    + ", Document File Id - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.document_file_id
                    + ", Permit Application No - " + lbusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_application_no + ") at " + DateTime.Now);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at UpdateDocumentDetailsAfterUploadToContentverse() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
        }

        private string GenerateIndicesList(JToken lJToken, busPermitApplicationDocumentDetailsToContentverse abusPermitApplicationDocumentDetailsToContentverse, out int index_count)
        {
            string index_list_generate = string.Empty;
            index_count = 0;
            try
            {
                if (lJToken != null)
                {
                    index_count = Convert.ToInt32(lJToken["indicesCount"]);
                    if (lJToken["indicesList"] != null)
                    {
                        foreach (var item in lJToken["indicesList"])
                        {
                            if (item != null)
                            {
                                string val = string.Empty;
                                if (Convert.ToString(item["name"]) == PermitAppDocumentBatchConstants.IndicesNames.Application_Number)
                                {
                                    val = abusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_application_no;
                                }
                                else if (Convert.ToString(item["name"]) == PermitAppDocumentBatchConstants.IndicesNames.Passport_Number)
                                {
                                    val = abusPermitApplicationDocumentDetailsToContentverse.idoBase.primary_applicant_passport_no;
                                }
                                else if (Convert.ToString(item["name"]) == PermitAppDocumentBatchConstants.IndicesNames.Document_Name)
                                {
                                    val = abusPermitApplicationDocumentDetailsToContentverse.idoBase.document_type_description;
                                }
                                else if (Convert.ToString(item["name"]) == PermitAppDocumentBatchConstants.IndicesNames.Document_Number)
                                {
                                    val = string.Empty;
                                }
                                else if (Convert.ToString(item["name"]) == PermitAppDocumentBatchConstants.IndicesNames.Issue_Date)
                                {
                                    val = string.Empty;
                                }
                                else if (Convert.ToString(item["name"]) == PermitAppDocumentBatchConstants.IndicesNames.Expiry_Date)
                                {
                                    val = string.Empty;
                                }
                                else
                                {
                                    val = abusPermitApplicationDocumentDetailsToContentverse.idoBase.permit_application_no;
                                }
                                index_list_generate = index_list_generate + item["id"] + "\t" + val + "~";
                            }
                        }
                    }
                }

            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at GenerateIndicesList() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return index_list_generate;
        }

        private List<busPermitApplicationDocumentDetailsToContentverse> GetAllDocumentsTobeUploadedInContentVerse(busPermitApplication abusPermitApplication)
        {
            List<busPermitApplicationDocumentDetailsToContentverse> llstbusPermitApplicationDocumentDetailsToContentverse = new List<busPermitApplicationDocumentDetailsToContentverse>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitAppDocumentBatchConstants.SP_NAME.APP_SP_GetAllDocumentsForPermitAppUploadToContentVerse,
                    new string[] { "@PERMIT_APPLICATION_ID" },
                    new object[] { abusPermitApplication.idoBase.permit_application_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    llstbusPermitApplicationDocumentDetailsToContentverse = blBase.GetList<busPermitApplicationDocumentDetailsToContentverse>(lDataSet.Tables[0]);
                    //if(abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.work_permit_category)
                    //{
                    //    if (lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                    //    {
                    //        List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments = blBase.GetList<busWorkPermitApplicationDocuments>(lDataSet.Tables[0]).ToList();
                    //        if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    //        {
                    //            List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(lDataSet.Tables[1]).ToList();
                    //            if (lDataSet.Tables.Count > 2 && lDataSet.Tables[2] != null && lDataSet.Tables[2].Rows != null && lDataSet.Tables[2].Rows.Count > 0)
                    //            {
                    //                List<entDocumentFile> lstdocfile = GetDocumentfilefromDataTable(lDataSet.Tables[2]);
                    //                if(abusPermitApplication.ibusWorkPermitApplication == null)
                    //                {
                    //                    abusPermitApplication.ibusWorkPermitApplication = new busWorkPermitApplication();
                    //                }
                    //                if (abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail == null)
                    //                {
                    //                    abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationPrimaryApplicantDetail();
                    //                }
                    //                if (abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDocuments == null)
                    //                {
                    //                    abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();
                    //                }
                    //                abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDocuments.AddRange(lstbusWorkPermitApplicationDocuments.Where(x => x.idoBase.document_type_value != PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).ToList());

                    //                if (abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDocuments != null &&
                    //                    abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDocuments.Count > 0)
                    //                {
                    //                    foreach (var document in abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDocuments)
                    //                    {
                    //                        document.ilstbusWorkPermitApplicationDocumentsDetail = lstbusWorkPermitApplicationDocumentsDetail
                    //                            .Where(x => x.idoBase.work_permit_application_document_id == document.idoBase.work_permit_application_document_id).ToList();

                    //                        foreach (var docDetail in document.ilstbusWorkPermitApplicationDocumentsDetail)
                    //                        {
                    //                            if (lstdocfile != null && lstdocfile.Count > 0)
                    //                            {
                    //                                if (docDetail.ientDocumentFile == null)
                    //                                    docDetail.ientDocumentFile = new entDocumentFile();

                    //                                docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    //else if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category)
                    //{
                    //    if (lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                    //    {
                    //        List<busInvestorPermitApplicationDocuments> lstbusInvestorPermitApplicationDocuments = blBase.GetList<busInvestorPermitApplicationDocuments>(lDataSet.Tables[0]).ToList();
                    //        if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    //        {
                    //            List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(lDataSet.Tables[1]).ToList();
                    //            if (lDataSet.Tables.Count > 2 && lDataSet.Tables[2] != null && lDataSet.Tables[2].Rows != null && lDataSet.Tables[2].Rows.Count > 0)
                    //            {
                    //                List<entDocumentFile> lstdocfile = GetDocumentfilefromDataTable(lDataSet.Tables[2]);
                    //                if (abusPermitApplication.ibusInvestorPermitApplication == null)
                    //                {
                    //                    abusPermitApplication.ibusInvestorPermitApplication = new busInvestorPermitApplication();
                    //                }
                    //                if (abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail == null)
                    //                {
                    //                    abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationPrimaryApplicantDetail();
                    //                }
                    //                if (abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments == null)
                    //                {
                    //                    abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();
                    //                }
                    //                abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments.AddRange(lstbusInvestorPermitApplicationDocuments.Where(x => x.idoBase.document_type_value != PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).ToList());

                    //                if (abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments != null &&
                    //                    abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments.Count > 0)
                    //                {
                    //                    foreach (var document in abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments)
                    //                    {
                    //                        document.ilstbusInvestorPermitApplicationDocumentsDetail = lstbusInvestorPermitApplicationDocumentsDetail
                    //                            .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id).ToList();

                    //                        foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
                    //                        {
                    //                            if (lstdocfile != null && lstdocfile.Count > 0)
                    //                            {
                    //                                if (docDetail.ientDocumentFile == null)
                    //                                    docDetail.ientDocumentFile = new entDocumentFile();

                    //                                docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    //else if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                    //{
                    //    if (lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                    //    {
                    //        List<busStudyPermitApplicationDocuments> lstbusStudyPermitApplicationDocuments = blBase.GetList<busStudyPermitApplicationDocuments>(lDataSet.Tables[0]).ToList();
                    //        if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    //        {
                    //            List<busStudyPermitApplicationDocumentsDetail> lstbusStudyPermitApplicationDocumentsDetail = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(lDataSet.Tables[1]).ToList();
                    //            if (lDataSet.Tables.Count > 2 && lDataSet.Tables[2] != null && lDataSet.Tables[2].Rows != null && lDataSet.Tables[2].Rows.Count > 0)
                    //            {
                    //                List<entDocumentFile> lstdocfile = GetDocumentfilefromDataTable(lDataSet.Tables[2]);
                    //                if (abusPermitApplication.ibusStudyPermitApplication == null)
                    //                {
                    //                    abusPermitApplication.ibusStudyPermitApplication = new busStudyPermitApplication();
                    //                }
                    //                if (abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail == null)
                    //                {
                    //                    abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail = new busStudyPermitApplicationPrimaryApplicantDetail();
                    //                }
                    //                if (abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDocuments == null)
                    //                {
                    //                    abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDocuments = new List<busStudyPermitApplicationDocuments>();
                    //                }
                    //                abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDocuments.AddRange(lstbusStudyPermitApplicationDocuments.Where(x => x.idoBase.document_type_value != PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).ToList());

                    //                if (abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDocuments != null &&
                    //                    abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDocuments.Count > 0)
                    //                {
                    //                    foreach (var document in abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDocuments)
                    //                    {
                    //                        document.ilstbusStudyPermitApplicationDocumentsDetail = lstbusStudyPermitApplicationDocumentsDetail
                    //                            .Where(x => x.idoBase.study_permit_application_document_id == document.idoBase.study_permit_application_document_id).ToList();

                    //                        foreach (var docDetail in document.ilstbusStudyPermitApplicationDocumentsDetail)
                    //                        {
                    //                            if (lstdocfile != null && lstdocfile.Count > 0)
                    //                            {
                    //                                if (docDetail.ientDocumentFile == null)
                    //                                    docDetail.ientDocumentFile = new entDocumentFile();

                    //                                docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    //else if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.resident_permit_category)
                    //{
                    //    if (lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                    //    {
                    //        List<busResidentPermitApplicationDocuments> lstbusResidentPermitApplicationDocuments = blBase.GetList<busResidentPermitApplicationDocuments>(lDataSet.Tables[0]).ToList();
                    //        if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    //        {
                    //            List<busResidentPermitApplicationDocumentDetail> lstbusResidentPermitApplicationDocumentDetail = blBase.GetList<busResidentPermitApplicationDocumentDetail>(lDataSet.Tables[1]).ToList();
                    //            if (lDataSet.Tables.Count > 2 && lDataSet.Tables[2] != null && lDataSet.Tables[2].Rows != null && lDataSet.Tables[2].Rows.Count > 0)
                    //            {
                    //                List<entDocumentFile> lstdocfile = GetDocumentfilefromDataTable(lDataSet.Tables[2]);
                    //                if (abusPermitApplication.ibusResidentPermitApplication == null)
                    //                {
                    //                    abusPermitApplication.ibusResidentPermitApplication = new busResidentPermitApplication();
                    //                }
                    //                if (abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail == null)
                    //                {
                    //                    abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail = new busResidentPermitApplicationPrimaryApplicantDetail();
                    //                }
                    //                if (abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDocuments == null)
                    //                {
                    //                    abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
                    //                }
                    //                abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDocuments.AddRange(lstbusResidentPermitApplicationDocuments.Where(x => x.idoBase.document_type_value != PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).ToList());

                    //                if (abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDocuments != null &&
                    //                    abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDocuments.Count > 0)
                    //                {
                    //                    foreach (var document in abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDocuments)
                    //                    {
                    //                        document.ilstbusResidentPermitApplicationDocumentDetail = lstbusResidentPermitApplicationDocumentDetail
                    //                            .Where(x => x.idoBase.resident_permit_application_document_id == document.idoBase.resident_permit_application_document_id).ToList();

                    //                        foreach (var docDetail in document.ilstbusResidentPermitApplicationDocumentDetail)
                    //                        {
                    //                            if (lstdocfile != null && lstdocfile.Count > 0)
                    //                            {
                    //                                if (docDetail.ientDocumentFile == null)
                    //                                    docDetail.ientDocumentFile = new entDocumentFile();

                    //                                docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    //else if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                    //{
                    //    if (lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                    //    {
                    //        List<busInvestorPermitApplicationDocuments> lstbusInvestorPermitApplicationDocuments = blBase.GetList<busInvestorPermitApplicationDocuments>(lDataSet.Tables[0]).ToList();
                    //        if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    //        {
                    //            List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(lDataSet.Tables[1]).ToList();
                    //            if (lDataSet.Tables.Count > 2 && lDataSet.Tables[2] != null && lDataSet.Tables[2].Rows != null && lDataSet.Tables[2].Rows.Count > 0)
                    //            {
                    //                List<entDocumentFile> lstdocfile = GetDocumentfilefromDataTable(lDataSet.Tables[2]);
                    //                if (abusPermitApplication.ibusInvestorPermitApplication == null)
                    //                {
                    //                    abusPermitApplication.ibusInvestorPermitApplication = new busInvestorPermitApplication();
                    //                }
                    //                if (abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail == null)
                    //                {
                    //                    abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationPrimaryApplicantDetail();
                    //                }
                    //                if (abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments == null)
                    //                {
                    //                    abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();
                    //                }
                    //                abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments.AddRange(lstbusInvestorPermitApplicationDocuments.Where(x => x.idoBase.document_type_value != PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).ToList());

                    //                if (abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments != null &&
                    //                    abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments.Count > 0)
                    //                {
                    //                    foreach (var document in abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments)
                    //                    {
                    //                        document.ilstbusInvestorPermitApplicationDocumentsDetail = lstbusInvestorPermitApplicationDocumentsDetail
                    //                            .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id).ToList();

                    //                        foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
                    //                        {
                    //                            if (lstdocfile != null && lstdocfile.Count > 0)
                    //                            {
                    //                                if (docDetail.ientDocumentFile == null)
                    //                                    docDetail.ientDocumentFile = new entDocumentFile();

                    //                                docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at GetAllDocumentsTobeUploadedInContentVerse() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return llstbusPermitApplicationDocumentDetailsToContentverse;
        }

        public List<entDocumentFile> GetDocumentfilefromDataTable(DataTable ldatattable)
        {
            List<entDocumentFile> lstDoc = new List<entDocumentFile>();
            try
            {
                if (ldatattable != null && ldatattable.Rows.Count > 0)
                {
                    foreach (DataRow rw in ldatattable.Rows)
                    {
                        entDocumentFile ientDOc = new entDocumentFile();

                        if (rw["DOCUMENT_FILE_ID"] != DBNull.Value)
                        {
                            ientDOc.DocumentFileId = Convert.ToInt64(rw["DOCUMENT_FILE_ID"]);
                        }

                        if (rw["DOCUMENT_FILE_NAME"] != DBNull.Value)
                        {
                            ientDOc.DocumentFileName = Convert.ToString(rw["DOCUMENT_FILE_NAME"]);
                        }

                        if (rw["DOCUMENT_TYPE"] != DBNull.Value)
                        {
                            ientDOc.DocumentType = Convert.ToString(rw["DOCUMENT_TYPE"]);
                        }

                        if (rw["DOCUMENT_SIZE"] != DBNull.Value)
                        {
                            ientDOc.DocumentSize = Convert.ToString(rw["DOCUMENT_SIZE"]);
                        }

                        if (rw["FILE_CONTENT"] != DBNull.Value)
                        {
                            ientDOc.FileContent = Convert.ToString(rw["FILE_CONTENT"]);
                        }
                        lstDoc.Add(ientDOc);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                PermitAppDocumentBatchUtility.LogException("Error at GetDocumentfilefromDataTable() : " + ex, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return lstDoc;
        }
        private string CheckAndCreateFolderForTheApplication(busPermitApplication abusPermitApplication, string dms_login_session_Id)
        {
            string application_folder_id = string.Empty;
            try
            {
                // Check and Create Cabinet based on the Permit Type
                string cabinet_name = string.Empty;
                string cabinet_id = CheckAndCreateCabinetbasedonthePermitType(abusPermitApplication, dms_login_session_Id, out cabinet_name, abusPermitApplication.idoBase.permit_category_value);
                if (!string.IsNullOrWhiteSpace(cabinet_id) && cabinet_id != DMSContants.CommonParameters.string_zero_value && Convert.ToInt64(cabinet_id) > 0 && !string.IsNullOrWhiteSpace(cabinet_name))
                {
                    // Check and Create Drawer based on Paid Year
                    string drawer_name = string.Empty;
                    string drawer_id = CheckAndCreateDrawerbasedonPaidYear(abusPermitApplication, dms_login_session_Id, cabinet_id, out drawer_name, abusPermitApplication.idoBase.permit_category_value);
                    if (!string.IsNullOrWhiteSpace(drawer_id) && drawer_id != DMSContants.CommonParameters.string_zero_value && Convert.ToInt64(drawer_id) > 0 && !string.IsNullOrWhiteSpace(drawer_name))
                    {
                        string folder_path = cabinet_name + "/" + drawer_name;
                        // Check and Create Folder based on Applied By Value
                        string folder_name = string.Empty;
                        string folder_id = CheckAndCreateFolderbasedonAppliedByValue(abusPermitApplication, dms_login_session_Id, folder_path, out folder_name, abusPermitApplication.idoBase.permit_category_value);
                        if (!string.IsNullOrWhiteSpace(folder_id) && folder_id != DMSContants.CommonParameters.string_zero_value && Convert.ToInt64(folder_id) > 0 && !string.IsNullOrWhiteSpace(folder_name))
                        {
                            folder_path = folder_path + "/" + folder_name + "/" + abusPermitApplication.idoBase.permit_application_no;
                            // Check and Create Folder based on Application No
                            application_folder_id = blDMS.CreateNewFolderForBatch(dms_login_session_Id, folder_path, abusPermitApplication.idoBase.permit_category_value);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                if (!string.IsNullOrWhiteSpace(dms_login_session_Id))
                {
                    blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                }
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at CheckAndCreateFolderForTheApplication() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return application_folder_id;
        }

        private string CheckAndCreateFolderbasedonAppliedByValue(busPermitApplication abusPermitApplication, string dms_login_session_Id, string folder_path, out string folder_name, string application_type = "")
        {
            string folder_id = string.Empty;
            folder_name = string.Empty;
            try
            {
                folder_name = ConstructFolderNamebasedonAppliedByValue(abusPermitApplication);
                folder_path = folder_path + "/" + folder_name;
                folder_id = blDMS.CreateNewFolderForBatch(dms_login_session_Id, folder_path, application_type);
            }
            catch (Exception e)
            {
                if (!string.IsNullOrWhiteSpace(dms_login_session_Id))
                {
                    blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                }
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at CheckAndCreateFolderbasedonAppliedByValue() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return folder_id;
        }

        private string ConstructFolderNamebasedonAppliedByValue(busPermitApplication abusPermitApplication)
        {
            string folder_name = string.Empty;
            try
            {
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && !string.IsNullOrWhiteSpace(abusPermitApplication.idoBase.applied_by_value))
                {
                    if(abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value || abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                    {
                        if (abusPermitApplication.idoBase.applied_for_employer_id > 0)
                        {
                            busEmployer lbusEmployer = dlBase.Select<busEmployer>(new string[] { "EMPLOYER_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_for_employer_id }).FirstOrDefault();
                            if (lbusEmployer != null && lbusEmployer.idoBase != null)
                            {
                                folder_name = lbusEmployer.idoBase.employer_no + "(" + lbusEmployer.idoBase.organization_name + ")";
                            }
                        }
                    }
                    else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                    {
                        if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                        {
                            busIndividualUser lbusIndividualUser = dlBase.Select<busIndividualUser>(new string[] { "INDIVIDUAL_USER_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                            if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null)
                            {
                                folder_name = lbusIndividualUser.idoBase.verified_email_id + "(" + lbusIndividualUser.idoBase.first_name + " " + (lbusIndividualUser.idoBase.middle_name ?? "") + " " + lbusIndividualUser.idoBase.last_name + ")";
                            }
                        }
                    }
                    else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                    {
                        if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                        {
                            busEmbassyContacts lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>(new string[] { "EMBASSY_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                            if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase != null && lbusEmbassyContacts.idoBase.embassy_id > 0)
                            {
                                busEmbassy lbusEmbassy = dlBase.Select<busEmbassy>(new string[] { "EMBASSY_ID" }, new string[] { "=" }, new object[] { lbusEmbassyContacts.idoBase.embassy_id }).FirstOrDefault();
                                if (lbusEmbassy != null && lbusEmbassy.idoBase != null)
                                {
                                    folder_name = lbusEmbassy.idoBase.embassy_no + "(" + lbusEmbassy.idoBase.organization_name + ")";
                                }
                            }
                        }
                    }
                    else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                    {
                        if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                        {
                            busInstitutionContacts lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>(new string[] { "INSTITUTION_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                            if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase != null && lbusInstitutionContacts.idoBase.institution_id > 0)
                            {
                                busInstitution lbusInstitution = dlBase.Select<busInstitution>(new string[] { "INSTITUTION_ID" }, new string[] { "=" }, new object[] { lbusInstitutionContacts.idoBase.institution_id }).FirstOrDefault();
                                if (lbusInstitution != null && lbusInstitution.idoBase != null)
                                {
                                    folder_name = lbusInstitution.idoBase.institution_no + "(" + lbusInstitution.idoBase.organization_name + ")";
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at ConstructFolderNamebasedonAppliedByValue() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return folder_name;
        }

        private string CheckAndCreateDrawerbasedonPaidYear(busPermitApplication abusPermitApplication, string dms_login_session_Id, string cabinet_id, out string drawer_name, string application_type = "")
        {
            string drawer_id = string.Empty;
            drawer_name = string.Empty;
            try
            {
                drawer_name = ConstructDrawerNamebasedonPaidYear(abusPermitApplication);
                drawer_id = blDMS.CheckAndCreateDrawerInContentVerse(dms_login_session_Id, drawer_name, cabinet_id, application_type);
            }
            catch (Exception e)
            {
                if (!string.IsNullOrWhiteSpace(dms_login_session_Id))
                {
                    blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                }
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at CheckAndCreateCabinetbasedonthePermitType() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return drawer_id;
        }

        private string ConstructDrawerNamebasedonPaidYear(busPermitApplication abusPermitApplication)
        {
            string drawer_name = string.Empty;
            try
            {
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0)
                {
                    busReceipt lbusReceipt = dlBase.Select<busReceipt>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.permit_application_id }).OrderByDescending(x => x.idoBase.receipt_id).FirstOrDefault();
                    if (lbusReceipt != null && lbusReceipt.idoBase != null && lbusReceipt.idoBase.created_date != null && lbusReceipt.idoBase.created_date != DateTime.MinValue)
                    {
                        drawer_name = Convert.ToString(lbusReceipt.idoBase.created_date.Year);
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at ConstructDrawerNamebasedonPaidYear() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return drawer_name;
        }

        private string CheckAndCreateCabinetbasedonthePermitType(busPermitApplication abusPermitApplication, string dms_login_session_Id, out string cabinet_name, string application_type = "")
        {
            string cabinet_id = string.Empty;
            cabinet_name = string.Empty;
            try
            {
                cabinet_name = ConstructCabinetNameBasedOnPermitTypeandCategory(abusPermitApplication);
                cabinet_id = blDMS.CheckAndCreateCabinetInContentVerse(dms_login_session_Id, cabinet_name, application_type);
            }
            catch (Exception e)
            {
                if (!string.IsNullOrWhiteSpace(dms_login_session_Id))
                {
                    blDMS.LogOutTheLoggedInUserBySessionId(dms_login_session_Id);
                }
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at CheckAndCreateCabinetbasedonthePermitType() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return cabinet_id;
        }

        private string ConstructCabinetNameBasedOnPermitTypeandCategory(busPermitApplication abusPermitApplication)
        {
            string cabinet_name = string.Empty;
            try
            {
                cabinet_name = abusPermitApplication.idoBase.permit_category_description + " - " + abusPermitApplication.idoBase.permit_type_description;
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at ConstructCabinetNameBasedOnPermitTypeandCategory() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
            return cabinet_name;
        }

        private bool CheckIfBatchTriggerOrNot()
        {
            UpdateMetadataofPermitAppDocumentBatch(true);
            InitializeDataForPermitAppDocumentBatch();
            bool isBatchNeedstoRun = false;
            try
            {
                if (PermitAppDocumentBatchConstants.PermitAppDocumentBatchConfiguration.BatchNeedsToRun == BatchConstants.Common.BatchNeedsToRun.yes_config_const)
                {
                    DateTime today = DateTime.Now;
                    if (today >= Convert.ToDateTime((PermitAppDocumentBatchConstants.PermitAppDocumentBatchConfiguration.BatchRunningTime)))
                    {
                        isBatchNeedstoRun = true;
                        UpdateMetadataofPermitAppDocumentBatch();
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }

            return isBatchNeedstoRun;
        }

        private void UpdateMetadataofPermitAppDocumentBatch(bool is_before_condition = false)
        {
            try
            {
                PermitAppDocumentBatchServiceLogic lPermitAppDocumentBatchServiceLogic = new PermitAppDocumentBatchServiceLogic(PermitAppDocumentBatchConstants.Common.BatchUserName.PermitAppDocumentBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lPermitAppDocumentBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.permit_app_document_batch_config_const);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    if (!is_before_condition)
                    {
                        entConfigMetaData lentlastrunningtimeConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault();
                        if (lentlastrunningtimeConfigMetaData != null)
                        {
                            lentlastrunningtimeConfigMetaData.MetaDataValue = DateTime.Now.ToString();
                            lPermitAppDocumentBatchServiceLogic.SaveConfigMetaData(lentlastrunningtimeConfigMetaData);
                        }
                        entConfigMetaData lentbatchtorunConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault();
                        if (lentbatchtorunConfigMetaData != null)
                        {
                            lentbatchtorunConfigMetaData.MetaDataValue = MasterConstants.NoConst;
                            lPermitAppDocumentBatchServiceLogic.SaveConfigMetaData(lentbatchtorunConfigMetaData);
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
                                lPermitAppDocumentBatchServiceLogic.SaveConfigMetaData(lentbatchtorunConfigMetaData);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                PermitAppDocumentBatchUtility.LogException("Error at UpdateMetadataofPermitAppDocumentBatch() : " + e, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
        }
        private void InitializeDataForPermitAppDocumentBatch()
        {
            try
            {
                PermitAppDocumentBatchServiceLogic lPermitAppDocumentBatchServiceLogic = new PermitAppDocumentBatchServiceLogic(PermitAppDocumentBatchConstants.Common.BatchUserName.PermitAppDocumentBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lPermitAppDocumentBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.permit_app_document_batch_config_const);
                SetValuesForPermitAppDocumentBatch(lentConfigMetaDataList);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                PermitAppDocumentBatchUtility.LogException("Error at InitializeDataForPermitAppDocumentBatch() : " + ex, PermitAppDocumentBatchConstants.Common.BatchName.PermitAppDocumentBatchName);
            }
        }

        private void SetValuesForPermitAppDocumentBatch(entConfigMetaDataList lentConfigMetaDataList)
        {
            try
            {
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    PermitAppDocumentBatchConstants.PermitAppDocumentBatchConfiguration.BatchLastRunningDateTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    PermitAppDocumentBatchConstants.PermitAppDocumentBatchConfiguration.BatchNeedsToRun = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    PermitAppDocumentBatchConstants.PermitAppDocumentBatchConfiguration.BatchRunningPeriod = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_period_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    PermitAppDocumentBatchConstants.PermitAppDocumentBatchConfiguration.BatchRunningTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    PermitAppDocumentBatchConstants.PermitAppDocumentBatchConfiguration.BatchRunningTimeInterval = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    PermitAppDocumentBatchConstants.PermitAppDocumentBatchConfiguration.BatchRunningTimeIntervalType = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_type_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
    }
}
