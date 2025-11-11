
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
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.ExtendedProperties;
using ApplicationUtility;
using AdminUtility;
using ITGAdminServiceContract;

namespace BatchService
{
    public class busContentVerseDocumentUpload
    {

        public int ErrorCount { get; private set; } = 0;
        public void ExecuteContentVerseDocumentUploadBatchProcess()
        {
            try
            {

                Console.WriteLine("DMS Upload Batch Started");

                UploadDocumenttoContentverseforEmployer();

                UploadDocumenttoContentverseforAgent();

                Console.WriteLine("DMS Upload Batch Completed");
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

       

        //private void UploadDocumenttoContentverse()
        //{
        //    try
        //    {
        //        DataSet ldtset = dlBase.SelectSP("APP_SP_LoadDocumentforContentverseUpload", new string[] { }, new object[] { });

        //        if(ldtset != null && ldtset.Tables.Count>0)
        //        {
        //            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count>0)
        //            {
        //                List<busEmployerRegistrationDocument> lstempdocument = new List<busEmployerRegistrationDocument>();
        //                if (ldtset != null && ldtset.Tables.Count > 0 && ldtset.Tables[1].Rows.Count > 0)
        //                {
        //                    lstempdocument = blBase.GetList<busEmployerRegistrationDocument>(ldtset.Tables[1]).ToList();
        //                }

        //                List<busEmployerRegistration> lstempReg = new List<busEmployerRegistration>();
        //                if (ldtset != null && ldtset.Tables.Count > 0 && ldtset.Tables[2].Rows.Count > 0)
        //                {
        //                    lstempReg = blBase.GetList<busEmployerRegistration>(ldtset.Tables[2]).ToList();
        //                }

        //                List<busAgentRegistrationDocument> lstagentdocument = new List<busAgentRegistrationDocument>();
        //                if (ldtset != null && ldtset.Tables.Count > 0 && ldtset.Tables[1].Rows.Count > 0)
        //                {
        //                    lstagentdocument = blBase.GetList<busAgentRegistrationDocument>(ldtset.Tables[3]).ToList();
        //                }

        //                List<busAgentRegistration> lstagenReg = new List<busAgentRegistration>();
        //                if (ldtset != null && ldtset.Tables.Count > 0 && ldtset.Tables[4].Rows.Count > 0)
        //                {
        //                    lstagenReg = blBase.GetList<busAgentRegistration>(ldtset.Tables[4]).ToList();
        //                }

        //                string login_sesion_id= blDMS.GetLoginSessionID();
        //                if(string.IsNullOrWhiteSpace(login_sesion_id))
        //                {
        //                    if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
        //                    {
        //                        foreach (DataRow dr in ldtset.Tables[0].Rows)
        //                        {
        //                            try
        //                            {
        //                                if (dr["REFERENCE_TYPE_VALUE"] != DBNull.Value)
        //                                {
        //                                    switch (dr["REFERENCE_TYPE_VALUE"].ToString())
        //                                    {
        //                                        case MasterConstants.ReferenceType.Employer_Registration:
        //                                            UploadEmployerRegistrationDocument(dr, lstempdocument, lstempReg, login_sesion_id);
        //                                            break;

        //                                        case MasterConstants.ReferenceType.Agent_Registration:
        //                                            UploadAgentRegistrationDocument(dr, ldtset);
        //                                            break;
        //                                    }
        //                                }
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                ErrorLog.Instance.WriteErrorLog(ex);
        //                                throw ex;
        //                            }
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    blDMS.LogOutTheLoggedInUserBySessionId(login_sesion_id);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw ex;
        //    }
        //}

        #region Employer Registration

        private void UploadDocumenttoContentverseforEmployer()
        {
            try
            {
                //List<cdoEmployerRegistration> registrations = dlBase.Select<cdoEmployerRegistration>(
                //    new string[] { "IS_DOCUMENT_UPLOADED", "STATUS_VALUE" }, new string[] { "=","!=" }, new object[] { "N",EmployerRegistrationConstants.ApplicationStatus.Pending_Submission }).ToList();

                string query = @"select * from APP_EMPLOYER_REGISTRATION with(nolock) where (IS_DOCUMENT_UPLOADED ='N' or IS_DOCUMENT_UPLOADED = '' or IS_DOCUMENT_UPLOADED is null)
                                and STATUS_VALUE != @STATUS_VALUE";

                List<busEmployerRegistration> registrations = dlBase.Select<busEmployerRegistration>(query,
                    new string[] {  "@STATUS_VALUE" }, new object[] { EmployerRegistrationConstants.ApplicationStatus.Pending_Submission }).ToList();

                if (registrations == null || registrations.Count == 0)
                    return;

                foreach (busEmployerRegistration cdoemployer in registrations)
                {
                    ErrorCount = 0;
                    string Login_session_Id = blDMS.GetLoginSessionID();
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(Login_session_Id) && Convert.ToInt64(Login_session_Id) > 0)
                        {
                            LoadandUploadEmployerDocumenttoDMS(cdoemployer, Login_session_Id);
                        }
                    }
                    catch(Exception ex)
                    {
                        ErrorCount++;
                        ErrorLog.Instance.WriteErrorLog(ex);
                        Console.WriteLine("Error has been occured while running the batch. Please check this Employer application documents. " + cdoemployer.idoBase.registration_ref_no);
                        ErrorLog.Instance.WriteErrorLog("Error has been occured while running the batch. Please check this Employer application documents. " + cdoemployer.idoBase.registration_ref_no);
                    }
                    finally
                    {
                        UpdateEmployerRegistrationafterUpload(cdoemployer);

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

        private void LoadandUploadEmployerDocumenttoDMS(busEmployerRegistration busEmployerRegistration, string Login_session_Id)
        {
            try
            {
                if (busEmployerRegistration != null && busEmployerRegistration.idoBase.employer_registration_id > 0)
                {

                    DataSet ldtset = LoadApplicationDocumentFiles(MasterConstants.DMS.ReferenceType.Employer_Registration, busEmployerRegistration.idoBase.employer_registration_id);

                    if (ldtset != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            List<busEmployerRegistrationDocument> Regsitrstiondoc = new List<busEmployerRegistrationDocument>();

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                Regsitrstiondoc = blBase.GetList<busEmployerRegistrationDocument>(ldtset.Tables[0]).ToList();
                            }

                            if (Regsitrstiondoc == null || Regsitrstiondoc.Count == 0)
                                return;

                            long DMSFOlderId = 0;

                            long node_id = new blEmployerRegistrationDocument(new busEmployerRegistrationDocument()).Loadinfo_forDMSFolder();

                            string contructFoldername = busEmployerRegistration.idoBase.registration_ref_no + "_" +busEmployerRegistration.idoBase.organization_name;

                            contructFoldername = GenerateFolderNameWithLocation(contructFoldername, MasterConstants.DMS.ReferenceType.Employer_Registration);

                            DMSFOlderId = CreateDMSFolder(contructFoldername, Login_session_Id, DMSFOlderId);

                            if (DMSFOlderId <= 0)
                                return;

                            foreach (DataRow item in ldtset.Tables[1].Rows)
                            {
                                try
                                {
                                    long documentFIle_id = Convert.ToInt64(item["DOCUMENT_FILE_ID"].ToString());

                                    busEmployerRegistrationDocument lbusEmployerRegistrationDocument = Regsitrstiondoc.Where(x => x.idoBase.document_file_id == documentFIle_id).FirstOrDefault();

                                    if (lbusEmployerRegistrationDocument == null || lbusEmployerRegistrationDocument.idoBase == null || lbusEmployerRegistrationDocument.idoBase.employer_registration_document_id == 0)
                                        return;

                                    UploadEmployerRegistrationDocument(item, documentFIle_id, lbusEmployerRegistrationDocument, busEmployerRegistration, Login_session_Id, DMSFOlderId);
                                }
                                catch (Exception ex)
                                {
                                    ErrorCount++;
                                    ErrorLog.Instance.WriteErrorLog(ex);
                                    Console.WriteLine("Error has been occured while running the batch. Please check this Employer application documents. " + busEmployerRegistration.idoBase.registration_ref_no);
                                    ErrorLog.Instance.WriteErrorLog("Error has been occured while running the batch. Please check this Employer application documents. " + busEmployerRegistration.idoBase.registration_ref_no);
                                }

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        private static string GenerateFolderNameWithLocation(string contructFoldername, string config_const)
        {
            try
            {
                entConfigMetaDataList lentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigIdConfigValue(MasterConstants.DMS.ReferenceType.ReferenceType_id, config_const);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    string cabinet_name = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == MasterConstants.DMS.ReferenceType.DMS_Cabinet_Name_Meta_data).FirstOrDefault()?.MetaDataValue;
                    string drawer_name = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == MasterConstants.DMS.ReferenceType.DMS_Drawer_Name__Meta_data).FirstOrDefault()?.MetaDataValue;
                    if (!string.IsNullOrWhiteSpace(cabinet_name) &&  !string.IsNullOrWhiteSpace(drawer_name))
                    {
                        contructFoldername = cabinet_name + "/" + drawer_name + "/" + contructFoldername;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return contructFoldername;
        }

        private static long CreateDMSFolder(string FolderName, string Login_session_Id, long DMSFOlderId)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Login_session_Id) && !string.IsNullOrWhiteSpace(FolderName))
                {
                    //long Prev_folder_id = 0;
                    //var folder_details = JsonConvert.DeserializeObject<JToken>(blDMS.GetTheFolderDetailsByFolderName(Login_session_Id, FolderName));
                    //if (folder_details != null&& folder_details.Count()>0)
                    //{
                    //    Prev_folder_id = Convert.ToInt64(folder_details[0]["id"]);
                    //}

                    //if (Prev_folder_id > 0)
                    //{
                    //    ErrorLog.Instance.WriteErrorLog("DMS Folder Id " + Prev_folder_id);
                    //    return Prev_folder_id;
                    //}


                    string folder_id = blDMS.CreateNewFolderForBatch(Login_session_Id, FolderName);
                    long.TryParse(folder_id, out DMSFOlderId);
                    ErrorLog.Instance.WriteErrorLog("DMS Folder Id " + DMSFOlderId);
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return DMSFOlderId;
        }

        private void UploadEmployerRegistrationDocument(DataRow dr, long documentFIle_id, busEmployerRegistrationDocument lbusEmployerRegistrationDocument, busEmployerRegistration lbusEmployerRegistration, string login_sesion_id, long dMSFOlderId)
        {
            try
            {
                long lngFOlderId;
                string DMS_REF_NO;

                ContentUploaderforEMployerRegistration(dr, lbusEmployerRegistrationDocument, lbusEmployerRegistration, out lngFOlderId, out DMS_REF_NO, login_sesion_id, dMSFOlderId);

                if (string.IsNullOrWhiteSpace(DMS_REF_NO) || Convert.ToInt64(DMS_REF_NO) <= 0)
                {
                    ErrorCount++;
                    return;
                }
               
                UpdateRecordsAfterDMSUpload(documentFIle_id, lbusEmployerRegistrationDocument.idoBase.employer_registration_document_id, dMSFOlderId, DMS_REF_NO,MasterConstants.DMS.ReferenceType.Employer_Registration);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                Console.WriteLine("Problem with uploading the following Employer document :  " + lbusEmployerRegistrationDocument.idoBase.document_type_description);
                ErrorLog.Instance.WriteErrorLog("Problem with uploading the following Employer document :  " + lbusEmployerRegistrationDocument.idoBase.document_type_description);
                throw ex;
            }
        }

        private void ContentUploaderforEMployerRegistration(DataRow dr, busEmployerRegistrationDocument lbusEmployerRegistrationDocument, busEmployerRegistration lbusEmployerRegistration, out long lngFOlderId, out string DMS_REF_NO, string login_sesion_id, long dMSFOlderId)
        {
            try
            {
                string Doc_Type = string.Empty; List<string> lstDOC = new List<string>(); List<object> objs = new List<object>(); long nodeid = 0;
                string FOlderName = lbusEmployerRegistration.idoBase.registration_ref_no;
                string filname = dr["DOCUMENT_FILE_NAME"].ToString();
                lngFOlderId = 0;
                blEmployerRegistrationDocument lblEmployerRegistrationDocument = new blEmployerRegistrationDocument(lbusEmployerRegistrationDocument);
                lblEmployerRegistrationDocument.FileContent = dr["FILE_CONTENT"].ToString();
                lblEmployerRegistrationDocument.LoadInfoforContentverseUpload(ref Doc_Type, ref lstDOC, ref objs, ref nodeid);

                string DMS_REF_NO1 = blDMS.ContentVerseUploader(nodeid, FOlderName, Doc_Type, filname, lstDOC, objs, login_sesion_id, dMSFOlderId);
                var josn = JsonConvert.DeserializeObject<JToken>(DMS_REF_NO1);

                DMS_REF_NO = josn["docStatusCode"].ToString();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

       

        void UpdateEmployerRegistrationafterUpload(busEmployerRegistration lbusEmployerRegistration)
        {
            try
            {
                lbusEmployerRegistration.idoBase.is_document_uploaded = "N";
                if(ErrorCount==0)
                {
                    lbusEmployerRegistration.idoBase.is_document_uploaded = "Y";
                    ApplicationWrapper.SetDefalutContentVerseBatchUserInfo();

                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                    lblEmployerRegistration.Save();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        #endregion

        #region Agent Registration
        private void UploadDocumenttoContentverseforAgent()
        {
            try
            {
                string query = @"select * from APP_AGENT_REGISTRATION with(nolock) where (IS_DOCUMENT_UPLOADED ='N' or IS_DOCUMENT_UPLOADED = '' or IS_DOCUMENT_UPLOADED is null)
                                and STATUS_VALUE != @STATUS_VALUE";

                List<busAgentRegistration> registrations = dlBase.Select<busAgentRegistration>(query,
                    new string[] { "@STATUS_VALUE" }, new object[] { AgentRegistrationConstants.ApplicationStatus.Pending_Submission }).ToList();

                if (registrations == null || registrations.Count == 0)
                    return;

                foreach (busAgentRegistration cdoAgent in registrations)
                {
                    ErrorCount = 0;
                    string Login_session_Id = blDMS.GetLoginSessionID();
                    try
                    {
                        if (!string.IsNullOrEmpty(Login_session_Id) && Convert.ToInt64(Login_session_Id) > 0)
                        {
                            LoadandUploadAgentDocumenttoDMS(cdoAgent, Login_session_Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorCount++;
                        ErrorLog.Instance.WriteErrorLog(ex);
                        Console.WriteLine("Error has been occured while running the batch. Please check this Agent application documents. " + cdoAgent.idoBase.agent_registration_ref_no);
                        ErrorLog.Instance.WriteErrorLog("Error has been occured while running the batch. Please check this Agent application documents. " + cdoAgent.idoBase.agent_registration_ref_no);
                    }
                    finally
                    {
                        UpdateAgentRegistrationafterUpload(cdoAgent);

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

        private void LoadandUploadAgentDocumenttoDMS(busAgentRegistration lbusAgentRegistration, string Login_session_Id)
        {
            try
            {
                if (lbusAgentRegistration != null && lbusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    DataSet ldtset = LoadApplicationDocumentFiles(MasterConstants.DMS.ReferenceType.Agent_Registration, lbusAgentRegistration.idoBase.agent_registration_id);

                    if (ldtset != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            List<busAgentRegistrationDocument> Regsitrstiondoc = new List<busAgentRegistrationDocument>();

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                Regsitrstiondoc = blBase.GetList<busAgentRegistrationDocument>(ldtset.Tables[0]).ToList();
                            }

                            if (Regsitrstiondoc == null || Regsitrstiondoc.Count == 0)
                                return;

                            long DMSFOlderId = 0;

                            long node_id = new blAgentRegistrationDocument(new busAgentRegistrationDocument()).Loadinfo_forDMSFolder();

                            string contructFoldername = lbusAgentRegistration.idoBase.agent_registration_ref_no + "_" + lbusAgentRegistration.idoBase.organization_name;

                            contructFoldername = GenerateFolderNameWithLocation(contructFoldername, MasterConstants.DMS.ReferenceType.Agent_Registration);

                            DMSFOlderId = CreateDMSFolder(contructFoldername, Login_session_Id, DMSFOlderId);

                            if (DMSFOlderId <= 0)
                                return;

                            foreach (DataRow item in ldtset.Tables[1].Rows)
                            {
                                try
                                {
                                    long documentFIle_id = Convert.ToInt64(item["DOCUMENT_FILE_ID"].ToString());

                                    busAgentRegistrationDocument lbusAgentRegistrationDocument = Regsitrstiondoc.Where(x => x.idoBase.document_file_id == documentFIle_id).FirstOrDefault();

                                    if (lbusAgentRegistrationDocument == null || lbusAgentRegistrationDocument.idoBase == null || lbusAgentRegistrationDocument.idoBase.agent_registration_document_id == 0)
                                        return;



                                    UploadAgentRegistrationDocument(item, documentFIle_id, lbusAgentRegistrationDocument, lbusAgentRegistration, Login_session_Id, DMSFOlderId);
                                }
                                catch (Exception ex)
                                {
                                    ErrorCount++;
                                    ErrorLog.Instance.WriteErrorLog(ex);
                                    Console.WriteLine("Error has been occured while running the batch. Please check this Agent application documents. " + lbusAgentRegistration.idoBase.agent_registration_ref_no);
                                    ErrorLog.Instance.WriteErrorLog("Error has been occured while running the batch. Please check this Agent application documents. " + lbusAgentRegistration.idoBase.agent_registration_ref_no);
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

        private void UploadAgentRegistrationDocument(DataRow dr, long documentFIle_id, busAgentRegistrationDocument lbusAgentRegistrationDocument, busAgentRegistration lbusAgentRegistration, string login_sesion_id, long dMSFOlderId)
        {
            try
            {
                long lngFOlderId;
                string DMS_REF_NO;

                ContentUploaderforAgentRegistration(dr, lbusAgentRegistrationDocument, lbusAgentRegistration, out DMS_REF_NO, login_sesion_id, dMSFOlderId);

                if (string.IsNullOrWhiteSpace(DMS_REF_NO) || Convert.ToInt64(DMS_REF_NO) <= 0)
                {
                    ErrorCount++;
                    return;
                }

                UpdateRecordsAfterDMSUpload(documentFIle_id, lbusAgentRegistrationDocument.idoBase.agent_registration_document_id, dMSFOlderId, DMS_REF_NO,MasterConstants.DMS.ReferenceType.Agent_Registration);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                Console.WriteLine("Problem with uploading the following Agent document :  " + lbusAgentRegistrationDocument.idoBase.document_type_description);
                ErrorLog.Instance.WriteErrorLog("Problem with uploading the following Agent document :  " + lbusAgentRegistrationDocument.idoBase.document_type_description);
                throw ex;
            }
        }

        private void ContentUploaderforAgentRegistration(DataRow dr, busAgentRegistrationDocument lbusAgentRegistrationDocument, busAgentRegistration lbusAgentRegistration, out string DMS_REF_NO, string login_sesion_id, long dMSFOlderId)
        {
            try
            {
                string Doc_Type = string.Empty; List<string> lstDOC = new List<string>(); List<object> objs = new List<object>(); long nodeid = 0;
                string FOlderName = lbusAgentRegistration.idoBase.agent_registration_ref_no;
                string filname = dr["DOCUMENT_FILE_NAME"].ToString();
                blAgentRegistrationDocument lblAgentRegistrationDocument = new blAgentRegistrationDocument(lbusAgentRegistrationDocument);
                lblAgentRegistrationDocument.FileContent = dr["FILE_CONTENT"].ToString();
                lblAgentRegistrationDocument.LoadInfoforContentverseUpload(ref Doc_Type, ref lstDOC, ref objs, ref nodeid);

                string DMS_REF_NO1 = blDMS.ContentVerseUploader(nodeid, FOlderName, Doc_Type, filname, lstDOC, objs, login_sesion_id, dMSFOlderId);
                var josn = JsonConvert.DeserializeObject<JToken>(DMS_REF_NO1);

                DMS_REF_NO = josn["docStatusCode"].ToString();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        void UpdateAgentRegistrationafterUpload(busAgentRegistration lbusAgentRegistration)
        {
            try
            {
                lbusAgentRegistration.idoBase.is_document_uploaded = "N";
                if (ErrorCount == 0)
                {
                    lbusAgentRegistration.idoBase.is_document_uploaded = "Y";
                    ApplicationWrapper.SetDefalutContentVerseBatchUserInfo();

                    blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                    lblAgentRegistration.Save();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #endregion

        private DataSet LoadApplicationDocumentFiles(string referencec, long Reference_Id)
        {
            try
            {
                return dlBase.SelectSP("APP_SP_LoadDocumentforContentverseUpload", new string[] { "@REFERENCETYPE", "@REFERENCE_ID" },
              new object[] { referencec, Reference_Id });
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
    }
}
