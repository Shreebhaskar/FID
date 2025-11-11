using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ApplicationObjects;
using ApplicationConstants;
using System.Diagnostics.Eventing.Reader;
using ExternalBusinessLogics;
using DMSRestAPIIntegration;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using ITGCommonServiceContract;
using ITGAdminServiceContract;
using AdminUtility;
using System.Globalization;
using ApplicationUtility;


namespace BatchService
{
    public class UploadPermitDocumenttoContentVerse
    {
        public int ErrorCount { get; private set; } = 0;
        public void ExecuteContentVerseDocumentUploadBatchProcess()
        {
            try
            {

                Console.WriteLine("DMS Upload Batch Started");

                UploadDocumenttoContentVerseforPermitApplication();

                UploadDocumenttoContentVerseforInvestorPermitApplication();

                Console.WriteLine("DMS Upload Batch Completed");
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #region UploadDocumenttoContentVerseforInvestorPermitApplication

        private void UploadDocumenttoContentVerseforInvestorPermitApplication()
        {
            try
            {
                string query = @"select DISTINCT APA.* from APP_PERMIT_APPLICATION APA with(nolock)
        where (APA.IS_DOCUMENT_UPLOADED ='N' or APA.IS_DOCUMENT_UPLOADED = '' or APA.IS_DOCUMENT_UPLOADED is null) and apa.STATUS_VALUE!='PENSU' 
        and apa.PERMIT_CATEGORY_VALUE='INVPR'";

                List<busPermitApplication> registrations = dlBase.Select<busPermitApplication>(query,
                     new string[] { }, new object[] { }).ToList();

                if (registrations == null || registrations.Count == 0)
                    return;

                foreach (busPermitApplication lbusPermitApplication in registrations)
                {
                    ErrorCount = 0;
                    string Login_session_Id = blDMS.GetLoginSessionID();
                    try
                    {
                        LoadandUploadInvestorApplicationDocumenttoDMS(lbusPermitApplication, Login_session_Id);
                    }
                    catch (Exception ex)
                    {
                        ErrorCount++;
                        ErrorLog.Instance.WriteErrorLog(ex);
                       // Console.WriteLine("Error has been occured while running the batch. Please check this application documents. " + lbusWorkPermitApplication.idoBase.NO);
                       // ErrorLog.Instance.WriteErrorLog("Error has been occured while running the batch. Please check this application documents. " + cdoemployer.idoBase.registration_ref_no);
                    }
                    finally
                    {
                        UpdatePermitApplicationafterUpload(lbusPermitApplication);

                        ErrorCount = 0;
                        blDMS.LogOutTheLoggedInUserBySessionId(Login_session_Id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void LoadandUploadInvestorApplicationDocumenttoDMS(busPermitApplication lbusPermitApplication, string Login_session_Id)
        {
            try
            {
                if (lbusPermitApplication != null && lbusPermitApplication.idoBase.permit_application_id > 0)
                {

                    DataSet ldtset = LoadInvestorPermitApplicationDocumentFiles(lbusPermitApplication.idoBase.permit_application_id);

                    if (ldtset != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            List<busInvestorPermitApplicationDocumentsDetail> Applicationdoc = new List<busInvestorPermitApplicationDocumentsDetail>();

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                Applicationdoc = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(ldtset.Tables[0]).ToList();
                            }

                            if (Applicationdoc == null || Applicationdoc.Count == 0)
                                return;

                            long DMSFOlderId = 0;

                            long Parent_Cabinet_node_id = Loadinfo_forDMSFolder();

                            //string contructFoldername = lbusPermitApplication.idoBase.permit_application_no + "_" + lbusPermitApplication.idoBase.permit_application_no;

                            DMSFOlderId = CreateDMSFolderandStructure(lbusPermitApplication, Login_session_Id, DMSFOlderId, Parent_Cabinet_node_id, ldtset);

                            if (DMSFOlderId == 0)
                                return;

                            foreach (DataRow item in ldtset.Tables[1].Rows)
                            {
                                try
                                {
                                    long documentFIle_id = Convert.ToInt64(item["DOCUMENT_FILE_ID"].ToString());

                                    busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = Applicationdoc.Where(x => x.idoBase.document_file_id == documentFIle_id).FirstOrDefault();

                                    if (lbusInvestorPermitApplicationDocumentsDetail == null || lbusInvestorPermitApplicationDocumentsDetail.idoBase == null
                                        || lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id == 0)
                                        return;

                                    UploadPermitApplicationDocument(item, documentFIle_id, lbusInvestorPermitApplicationDocumentsDetail, lbusPermitApplication, Login_session_Id, DMSFOlderId, ldtset);
                                }
                                catch (Exception ex)
                                {
                                    ErrorCount++;
                                    ErrorLog.Instance.WriteErrorLog(ex);
                                    Console.WriteLine("Error has been occured while running the batch. Please check this Investor Application documents. " + lbusPermitApplication.idoBase.permit_application_no);
                                    ErrorLog.Instance.WriteErrorLog("Error has been occured while running the batch. Please check this Investor Application documents. " + lbusPermitApplication.idoBase.permit_application_no);
                                }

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
        private void UploadPermitApplicationDocument(DataRow dr, long documentFIle_id, busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail, busPermitApplication lbusPermitApplication, string login_session_Id, long dMSFOlderId, DataSet ldtset)
        {
            busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
            try
            {
                long lngFOlderId;
                string DMS_REF_NO;
                lbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id = lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_id;
                blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(lbusInvestorPermitApplicationDocuments);
                lblInvestorPermitApplicationDocuments.Open();

                string FileName = ConstructFileNamebasedontype(lbusInvestorPermitApplicationDocuments, lbusPermitApplication, ldtset, dr);

                lbusPermitApplication.ibusInvestorPermitApplication = new busInvestorPermitApplication();
                lbusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationPrimaryApplicantDetail();
                lbusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail =
                    blBase.GetList<busInvestorPermitApplicationPrimaryApplicantDetail>(ldtset.Tables[2]).FirstOrDefault();

                ContentUploaderforApplicationDocument(dr, lbusInvestorPermitApplicationDocuments, lbusInvestorPermitApplicationDocumentsDetail, lbusPermitApplication, out lngFOlderId, out DMS_REF_NO, login_session_Id, dMSFOlderId, FileName);

                if (string.IsNullOrWhiteSpace(DMS_REF_NO))
                {
                    ErrorCount++;
                    return;
                }

                UpdateRecordsAfterDMSUploadForInvestor(documentFIle_id, lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id, dMSFOlderId, DMS_REF_NO,lbusPermitApplication.idoBase.permit_category_value);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                Console.WriteLine("Problem with uploading the following Investor Application document :  " + lbusInvestorPermitApplicationDocuments.idoBase.document_type_description);
                ErrorLog.Instance.WriteErrorLog("Problem with uploading the following Investor Application document :  " + lbusInvestorPermitApplicationDocuments.idoBase.document_type_description);
                throw ex;
            }
        }
        private static string ConstructFileNamebasedontype(busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments, busPermitApplication lbusPermitApplication, DataSet ldtset, DataRow dr)
        {
            try
            {

                string ConstructedFileName = string.Empty;
                string NamePart1 = string.Empty;
                string NamePart2 = string.Empty;
                string NamePart3 = string.Empty;

                if (lbusInvestorPermitApplicationDocuments != null && lbusInvestorPermitApplicationDocuments.idoBase != null &&
                    !string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationDocuments.idoBase.document_for_value))
                {
                    NamePart1 = lbusPermitApplication.idoBase.permit_application_no;
                    NamePart2 = lbusInvestorPermitApplicationDocuments.idoBase.document_type_description;

                    if (lbusInvestorPermitApplicationDocuments.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0 && ldtset.Tables[4].Rows.Count > 0)
                        {
                            List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> lstDependent =
                                blBase.GetList<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[4]).ToList();

                            if (lstDependent != null && lstDependent.Count > 0)
                            {
                                busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusdependent = lstDependent.Where(x => x.idoBase.investor_permit_application_primary_applicant_dependents_detail_id ==
                                lbusInvestorPermitApplicationDocuments.idoBase.document_for_source_id).FirstOrDefault();

                                if (lbusdependent != null && lbusdependent.idoBase != null)
                                {
                                    NamePart3 = lbusdependent.idoBase.given_names + " " + lbusdependent.idoBase.surname;
                                }
                            }
                        }
                    }
                    else if (lbusInvestorPermitApplicationDocuments.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0 && ldtset.Tables[3].Rows.Count > 0)
                        {
                            NamePart3 = Convert.ToString(ldtset.Tables[3].Rows[0]["ORGANIZATION_NAME"]);
                        }
                    }
                    else
                    {

                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0 && ldtset.Tables[2].Rows.Count > 0)
                        {
                            NamePart3 = Convert.ToString(ldtset.Tables[2].Rows[0]["GIVEN_NAMES"]) + " " + Convert.ToString(ldtset.Tables[2].Rows[0]["SURNAME"]);
                        }
                    }

                    ConstructedFileName = NamePart1 + "_" + NamePart2 + " ( " + NamePart3 + " )";

                    string filname = dr["DOCUMENT_FILE_NAME"].ToString();

                    int index = filname.LastIndexOf('.');
                    string fileExtn = filname.Substring(index, filname.Length - index);
                    string fileName = filname.Substring(0, index);
                    ConstructedFileName = ConstructedFileName + fileExtn;

                }
                return ConstructedFileName;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void ContentUploaderforApplicationDocument(DataRow dr, busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments,
           busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail, busPermitApplication lbusPermitApplication, out long lngFOlderId,
           out string DMS_REF_NO, string login_session_Id, long dMSFOlderId, string fileName)
        {
            try
            {
                string Doc_Type = string.Empty; List<string> lstDOC = new List<string>(); List<object> objs = new List<object>(); long nodeid = 0;
                string FOlderName = fileName;
                string DocumentName = fileName.Split(".")[0];
                lngFOlderId = 0;
                blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
                lblInvestorPermitApplicationDocumentsDetail.FileContent = dr["FILE_CONTENT"].ToString();
                lblInvestorPermitApplicationDocumentsDetail.LoadInfoforContentverseUpload(ref Doc_Type, ref lstDOC, ref objs, ref nodeid, lbusInvestorPermitApplicationDocuments, lbusPermitApplication, DocumentName);

                string DMS_REF_NO1 = blDMS.ContentVerseUploader(nodeid, FOlderName, Doc_Type, fileName, lstDOC, objs, login_session_Id, dMSFOlderId);
                var josn = JsonConvert.DeserializeObject<JToken>(DMS_REF_NO1);

                DMS_REF_NO = josn["docStatusCode"].ToString();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private DataSet LoadInvestorPermitApplicationDocumentFiles(long PermitApplicationId)
        {
            try
            {
                return dlBase.SelectSP("APP_SP_LoadInvestorApplicationDocumentforContentverseUpload", new string[] { "@APPLICATIONID" },
              new object[] { PermitApplicationId });
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void UpdateRecordsAfterDMSUploadForInvestor(long documentFIle_id, long parentDocId, long lngFOlderId, string DMS_REF_NO, string ReferenceType)
        {
            try
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_UpdateDocumentRecordsafterUploadtoContentVerse",
               new string[] { "@REFERENCE_TYPE_VALUE", "@DMS_REF_NO", "@PARENT_DOC_ID", "@DMS_FOLDER_ID", "@DOCUMENT_FILE_ID" },
               new object[] { ReferenceType, DMS_REF_NO , parentDocId,
                   lngFOlderId, documentFIle_id});
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }




        #endregion


        #region UploadDocumenttoContentVerseforPermitApplication
        private void UploadDocumenttoContentVerseforPermitApplication()
        {
            try
            {
                        string query = @"select DISTINCT APA.* from APP_PERMIT_APPLICATION APA with(nolock)
        where (APA.IS_DOCUMENT_UPLOADED ='N' or APA.IS_DOCUMENT_UPLOADED = '' or APA.IS_DOCUMENT_UPLOADED is null) and apa.STATUS_VALUE!='PENSU' 
        and apa.PERMIT_CATEGORY_VALUE='WRKPR'";
                              
               List<busPermitApplication> registrations = dlBase.Select<busPermitApplication>(query,
                    new string[] {  }, new object[] { }).ToList();

                if (registrations == null || registrations.Count == 0)
                    return;

                foreach (busPermitApplication lbusPermitApplication in registrations)
                {
                    ErrorCount = 0;
                    string Login_session_Id = blDMS.GetLoginSessionID();
                    try
                    {
                        LoadandUploadApplicationDocumenttoDMS(lbusPermitApplication, Login_session_Id);
                    }
                    catch (Exception ex)
                    {
                        ErrorCount++;
                        ErrorLog.Instance.WriteErrorLog(ex);
                        //Console.WriteLine("Error has been occured while running the batch. Please check this Employer application documents. " + lbusWorkPermitApplication.idoBase.NO);
                        //ErrorLog.Instance.WriteErrorLog("Error has been occured while running the batch. Please check this Employer application documents. " + cdoemployer.idoBase.registration_ref_no);
                    }
                    finally
                    {
                         UpdatePermitApplicationafterUpload(lbusPermitApplication);

                        ErrorCount = 0;
                        blDMS.LogOutTheLoggedInUserBySessionId(Login_session_Id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void LoadandUploadApplicationDocumenttoDMS(busPermitApplication lbusPermitApplication, string Login_session_Id)
        {
            try
            {
                if (lbusPermitApplication != null && lbusPermitApplication.idoBase.permit_application_id > 0)
                {

                    DataSet ldtset = LoadPermitApplicationDocumentFiles(lbusPermitApplication.idoBase.permit_application_id);

                    if (ldtset != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            List<busWorkPermitApplicationDocumentsDetail> Applicationdoc = new List<busWorkPermitApplicationDocumentsDetail>();

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                Applicationdoc = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[0]).ToList();
                            }

                            if (Applicationdoc == null || Applicationdoc.Count == 0)
                                return;

                            long DMSFOlderId = 0;

                            long Parent_Cabinet_node_id = Loadinfo_forDMSFolder();

                            //string contructFoldername = lbusPermitApplication.idoBase.permit_application_no + "_" + lbusPermitApplication.idoBase.permit_application_no;

                            DMSFOlderId = CreateDMSFolderandStructure(lbusPermitApplication, Login_session_Id, DMSFOlderId, Parent_Cabinet_node_id, ldtset);

                            if (DMSFOlderId == 0)
                                return;

                            foreach (DataRow item in ldtset.Tables[1].Rows)
                            {
                                try
                                {
                                    long documentFIle_id = Convert.ToInt64(item["DOCUMENT_FILE_ID"].ToString());

                                    busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = Applicationdoc.Where(x => x.idoBase.document_file_id == documentFIle_id).FirstOrDefault();

                                    if (lbusWorkPermitApplicationDocumentsDetail == null || lbusWorkPermitApplicationDocumentsDetail.idoBase == null
                                        || lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id == 0)
                                        return;

                                    UploadPermitApplicationDocument(item, documentFIle_id, lbusWorkPermitApplicationDocumentsDetail, lbusPermitApplication, Login_session_Id, DMSFOlderId, ldtset);
                                }
                                catch (Exception ex)
                                {
                                    ErrorCount++;
                                    ErrorLog.Instance.WriteErrorLog(ex);
                                    Console.WriteLine("Error has been occured while running the batch. Please check this Work Permit Applicationn documents. " + lbusPermitApplication.idoBase.permit_application_no);
                                    ErrorLog.Instance.WriteErrorLog("Error has been occured while running the batch. Please check this Work Permit application documents. " + lbusPermitApplication.idoBase.permit_application_no);
                                }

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

        private void UploadPermitApplicationDocument(DataRow dr, long documentFIle_id, busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail, busPermitApplication lbusPermitApplication, string login_session_Id, long dMSFOlderId, DataSet ldtset)
        {
            busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            try
            {
                long lngFOlderId;
                string DMS_REF_NO;
                lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id = lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id;
                blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(lbusWorkPermitApplicationDocuments);
                lblWorkPermitApplicationDocuments.Open();

                string FileName = ConstructFileNamebasedontype(lbusWorkPermitApplicationDocuments, lbusPermitApplication,ldtset,dr);

                lbusPermitApplication.ibusWorkPermitApplication = new busWorkPermitApplication();
                lbusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationPrimaryApplicantDetail();
                lbusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail =
                    blBase.GetList<busWorkPermitApplicationPrimaryApplicantDetail>(ldtset.Tables[2]).FirstOrDefault();

                ContentUploaderforApplicationDocument(dr, lbusWorkPermitApplicationDocuments,lbusWorkPermitApplicationDocumentsDetail, lbusPermitApplication, out lngFOlderId, out DMS_REF_NO, login_session_Id, dMSFOlderId, FileName);

                if (string.IsNullOrWhiteSpace(DMS_REF_NO))
                {
                    ErrorCount++;
                    return;
                }

                UpdateRecordsAfterDMSUpload(documentFIle_id, lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id, dMSFOlderId, DMS_REF_NO, lbusPermitApplication.idoBase.permit_category_value);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                Console.WriteLine("Problem with uploading the following Work Permit application document :  " + lbusWorkPermitApplicationDocuments.idoBase.document_type_description);
                ErrorLog.Instance.WriteErrorLog("Problem with uploading the following Work Permit application document :  " + lbusWorkPermitApplicationDocuments.idoBase.document_type_description);
                throw ex;
            }
        }

        private static string ConstructFileNamebasedontype(busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments, busPermitApplication lbusPermitApplication, DataSet ldtset, DataRow dr)
        {
            try
            {

                string ConstructedFileName = string.Empty;
                string NamePart1 = string.Empty;
                string NamePart2 = string.Empty;
                string NamePart3 = string.Empty;

                if(lbusWorkPermitApplicationDocuments!= null && lbusWorkPermitApplicationDocuments.idoBase!= null && 
                    !string.IsNullOrWhiteSpace( lbusWorkPermitApplicationDocuments.idoBase.document_for_value))
                {
                    NamePart1 = lbusPermitApplication.idoBase.permit_application_no;
                    NamePart2 = lbusWorkPermitApplicationDocuments.idoBase.document_type_description;

                    if (lbusWorkPermitApplicationDocuments.idoBase.document_for_value==PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0 && ldtset.Tables[4].Rows.Count > 0)
                        {
                            List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> lstDependent =
                                blBase.GetList<busWorkPermitApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[4]).ToList();

                            if (lstDependent != null && lstDependent.Count>0)
                            {
                                busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusdependent = lstDependent.Where(x => x.idoBase.work_permit_application_primary_applicant_dependents_detail_id ==
                                lbusWorkPermitApplicationDocuments.idoBase.document_for_source_id).FirstOrDefault();

                                if(lbusdependent!= null && lbusdependent.idoBase!= null )
                                {
                                    NamePart3 = lbusdependent.idoBase.given_names + " " +lbusdependent.idoBase.surname;
                                }
                            }
                        }
                    }
                    else if(lbusWorkPermitApplicationDocuments.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0 && ldtset.Tables[3].Rows.Count > 0)
                        {
                            NamePart3 = Convert.ToString(ldtset.Tables[3].Rows[0]["ORGANIZATION_NAME"]) ;
                        }
                    }
                    else 
                    {
                        
                        if (ldtset!= null && ldtset.Tables!= null && ldtset.Tables.Count>0 && ldtset.Tables[2].Rows.Count>0)
                        {
                            NamePart3 =Convert.ToString(ldtset.Tables[2].Rows[0]["GIVEN_NAMES"]) + " " + Convert.ToString(ldtset.Tables[2].Rows[0]["SURNAME"]);
                        }
                    }

                    ConstructedFileName = NamePart1+"_"+NamePart2+" ( "+NamePart3+" )";

                    string filname = dr["DOCUMENT_FILE_NAME"].ToString();

                    int index = filname.LastIndexOf('.');
                    string fileExtn = filname.Substring(index, filname.Length - index);
                    string fileName = filname.Substring(0, index);
                    ConstructedFileName = ConstructedFileName + fileExtn;

                }
                return ConstructedFileName;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ContentUploaderforApplicationDocument(DataRow dr, busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments,
            busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail, busPermitApplication lbusPermitApplication, out long lngFOlderId,
            out string DMS_REF_NO, string login_session_Id, long dMSFOlderId, string fileName)
        {
            try
            {
                string Doc_Type = string.Empty; List<string> lstDOC = new List<string>(); List<object> objs = new List<object>(); long nodeid = 0;
                string FOlderName = fileName;
                string DocumentName = fileName.Split(".")[0];
                lngFOlderId = 0;
                blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                lblWorkPermitApplicationDocumentsDetail.FileContent = dr["FILE_CONTENT"].ToString();
                lblWorkPermitApplicationDocumentsDetail.LoadInfoforContentverseUpload(ref Doc_Type, ref lstDOC, ref objs, ref nodeid, lbusWorkPermitApplicationDocuments, lbusPermitApplication, DocumentName);

                string DMS_REF_NO1 = blDMS.ContentVerseUploader(nodeid, FOlderName, Doc_Type, fileName, lstDOC, objs, login_session_Id, dMSFOlderId);
                var josn = JsonConvert.DeserializeObject<JToken>(DMS_REF_NO1);

                DMS_REF_NO = josn["docStatusCode"].ToString();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private static long CreateDMSFolderandStructure(busPermitApplication abusPermitApplication, string Login_session_Id, long DMSFOlderId, long node_id, DataSet ldtset)
        {
            try
            {
                //// Drawer 
                string drawer_name =Convert.ToString( DateTime.Today.Year);
                long Drawer_id = 0;

                //blDMS.CreateNewNode(node_id, MasterConstants.DMS.NOde_Type_Drawer, drawer_name);

                //else
                if (Galaxy.Common.ConfigurationManager.AppSettings.ContainsKey("Drawer_id"))
                {
                   long.TryParse(Galaxy.Common.ConfigurationManager.AppSettings["Drawer_id"].ToString(),out Drawer_id);
                }

                string MonthFolder = DateTimeFormatInfo.CurrentInfo.GetMonthName(DateTime.Today.Month);
                string MonthFolderDoc = DateTimeFormatInfo.CurrentInfo.GetAbbreviatedMonthName(DateTime.Today.Month);
                
                string  ComapnyFolder = string.Empty;
                if (ldtset != null && ldtset.Tables.Count > 0 && ldtset.Tables[2].Rows.Count > 0 && ldtset.Tables[3].Rows.Count > 0)
                {
                    
                    //// Month Folder
                    MonthFolder = drawer_name + "_" + MonthFolder;
                    var folder_details = JsonConvert.DeserializeObject<JToken>(blDMS.GetTheFolderDetailsByFolderName(Login_session_Id, MonthFolder));
                    long MonthFolderId = 0;
                    if (folder_details != null && folder_details.Count() > 0)
                    {
                        MonthFolderId = Convert.ToInt64(folder_details[0]["id"]);
                    }
                    
                    if (MonthFolderId == 0)
                    {
                        MonthFolderId = CreateDMSFolder(Login_session_Id, MonthFolder, Drawer_id);
                    }
                    if (MonthFolderId == 0)
                    {
                        return 0;
                    }

                    ///// CompanyDMS folder

                    if (ldtset.Tables[3].Rows.Count > 0)
                    {
                        if (ldtset.Tables[3].Rows[0]["ORGANIZATION_NAME"] != DBNull.Value)
                        {
                            ComapnyFolder = Convert.ToString(ldtset.Tables[3].Rows[0]["ORGANIZATION_NAME"]);
                        }
                    }
                    ComapnyFolder = drawer_name + "_" + MonthFolderDoc + "_" + ComapnyFolder;

                    var folder_details1 = JsonConvert.DeserializeObject<JToken>(blDMS.GetTheFolderDetailsByFolderName(Login_session_Id, ComapnyFolder));
                    if (folder_details1 != null && folder_details1.Count() > 0)
                    {
                        DMSFOlderId = Convert.ToInt64(folder_details1[0]["id"]);
                    }

                    if(DMSFOlderId==0)
                        DMSFOlderId = CreateDMSFolder(Login_session_Id, ComapnyFolder, MonthFolderId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return DMSFOlderId;
        }

        private static long CreateDMSFolder(string Login_session_Id,string FolderName,long node_id)
        {
            try
            {
                long Prev_folder_id = 0;
                long lngfolder_id = 0;

                if (!string.IsNullOrWhiteSpace(Login_session_Id) && !string.IsNullOrWhiteSpace(FolderName) && node_id > 0)
                {
                    var folder_details = JsonConvert.DeserializeObject<JToken>(blDMS.GetTheFolderDetailsByFolderName(Login_session_Id, FolderName));
                    if (folder_details != null && folder_details.Count() > 0)
                    {
                        Prev_folder_id = Convert.ToInt64(folder_details[0]["id"]);
                    }

                    if (Prev_folder_id > 0)
                    {
                        ErrorLog.Instance.WriteErrorLog("DMS Folder Id " + Prev_folder_id);
                        return Prev_folder_id;
                    }


                    string folder_id = blDMS.CreateNewNodefromBatch(node_id, MasterConstants.DMS.NOde_Type_Folder, FolderName, Login_session_Id);
                    long.TryParse(folder_id, out lngfolder_id);
                    ErrorLog.Instance.WriteErrorLog("DMS Folder Id " + lngfolder_id);
                }
                return lngfolder_id;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private DataSet LoadPermitApplicationDocumentFiles(long PermitApplicationId)
        {
            try
            {
                return dlBase.SelectSP("APP_SP_LoadApplicationDocumentforContentverseUpload", new string[] { "@APPLICATIONID" },
              new object[] { PermitApplicationId });
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public long Loadinfo_forDMSFolder()
        {
            try
            {
                long NodeId = 0;

                entIntStringData lentIntStringData = new entIntStringData();
                lentIntStringData.Data1 = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                lentIntStringData.Data2 = MasterConstants.DMS.ReferenceType.Permit_Application;
                entConfigMetaDataList lentConfigMetaDataList = AdminWrapper.GetMetadatasUsingConfigIdAndConfigConst(lentIntStringData);
                // Console.WriteLine(1);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    // Console.WriteLine(2);
                    entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == MasterConstants.DMS.ReferenceType.DMS_CabinetID_Meta_data).FirstOrDefault();

                    if (lentConfigMetaData != null && lentConfigMetaData.ConfigMetaDataId > 0 && !string.IsNullOrWhiteSpace(lentConfigMetaData.MetaDataValue))
                    {
                        //  Console.WriteLine(3);
                        long.TryParse(lentConfigMetaData.MetaDataValue, out NodeId);

                    }
                    // Console.WriteLine(7);
                }
                return NodeId;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void UpdateRecordsAfterDMSUpload(long documentFIle_id, long parentDocId, long lngFOlderId, string DMS_REF_NO, string ReferenceType)
        {
            try
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_UpdateDocumentRecordsafterUploadtoContentVerse",
               new string[] { "@REFERENCE_TYPE_VALUE", "@DMS_REF_NO", "@PARENT_DOC_ID", "@DMS_FOLDER_ID", "@DOCUMENT_FILE_ID" },
               new object[] { ReferenceType, DMS_REF_NO , parentDocId,
                   lngFOlderId, documentFIle_id});
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void UpdatePermitApplicationafterUpload(busPermitApplication lbusPermitApplication)
        {
            try
            {
                lbusPermitApplication.idoBase.is_document_uploaded = "N";
                if (ErrorCount == 0)
                {
                    lbusPermitApplication.idoBase.is_document_uploaded = "Y";
                    ApplicationWrapper.SetDefalutContentVerseBatchUserInfo();

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Save();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #endregion
    }
}

