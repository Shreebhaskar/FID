using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using PolicePortal.BusinessObject;
using PolicePortalServiceLogics;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using DMSRestAPIIntegration;
using Galaxy.Common;
using Galaxy.DBUtility;
using ApplicationServiceUtility;
using Master.Entity;

using ApplicationUtility;
using InternalBusinessLogics;


namespace PolicePortal.BusinessLogic
{
    public class blPolicePortalUploadDocument : blBase
    {

        public busPolicePortalUploadDocument ibusPolicePortalUploadDocument { get; private set; }

        public blPolicePortalUploadDocument(busPolicePortalUploadDocument abusPolicePortalUploadDocument)
            : base(abusPolicePortalUploadDocument)
        {
            ibusPolicePortalUploadDocument = abusPolicePortalUploadDocument;
            iDLBase = new dlBase(abusPolicePortalUploadDocument.idoBase);
        }
        public string FileContent { get; set; }
        public long FolderId { get; set; }
        public override busBase AfterSave()
        {
            try
            {
                //UpdatePolicePortalUploadHistory();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return base.AfterSave();
        }

        internal static cdoPolicePortalUploadDocument GetCdoPolicePortalUploadDocumentById(long police_portal_upload_document_id)
        {
            return dlBase.Select<cdoPolicePortalUploadDocument>(new string[] { "POLICE_PORTAL_UPLOAD_DOCUMENT_ID" }, new string[] { "=" }, new object[] { police_portal_upload_document_id }).FirstOrDefault();
        }

        private bool CheckPolicePortalUploadDocumentChanged()
        {
            cdoPolicePortalUploadDocument lcdoPolicePortalUploadDocument = blPolicePortalUploadDocument.GetCdoPolicePortalUploadDocumentById(ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id);

            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
            entDocumentFile documentFile = lPolicePortalServiceLogic.OpenDocumentFile(ibusPolicePortalUploadDocument.idoBase.document_file_id);

            if (lcdoPolicePortalUploadDocument == null)
                return true;

            if (string.Equals(ibusPolicePortalUploadDocument.idoBase.applicant_name, lcdoPolicePortalUploadDocument.applicant_name) &&
                string.Equals(ibusPolicePortalUploadDocument.idoBase.applicant_passport_no, lcdoPolicePortalUploadDocument.applicant_passport_no) &&
                string.Equals(ibusPolicePortalUploadDocument.idoBase.applicant_date_of_birth, lcdoPolicePortalUploadDocument.applicant_date_of_birth) &&
                string.Equals(ibusPolicePortalUploadDocument.idoBase.nationality_value, lcdoPolicePortalUploadDocument.nationality_value) &&
                string.Equals(ibusPolicePortalUploadDocument.idoBase.uploaded_document_status_value, lcdoPolicePortalUploadDocument.uploaded_document_status_value) &&
                string.Equals(ibusPolicePortalUploadDocument.ientDocumentFile.DocumentFileName, documentFile.DocumentFileName))
            {
                return false;
            }
            return true;
        }

        private void 
            UpdatePolicePortalUploadHistory()
        {
            try
            {
                busPolicePortalUploadHistory lbusPolicePortalUploadHistory = new busPolicePortalUploadHistory();
                lbusPolicePortalUploadHistory.userInfo = ibusPolicePortalUploadDocument.userInfo;
                lbusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id = ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id;
                lbusPolicePortalUploadHistory.idoBase.applicant_name = ibusPolicePortalUploadDocument.idoBase.applicant_name;
                lbusPolicePortalUploadHistory.idoBase.applicant_passport_no = ibusPolicePortalUploadDocument.idoBase.applicant_passport_no;
                lbusPolicePortalUploadHistory.idoBase.applicant_date_of_birth = ibusPolicePortalUploadDocument.idoBase.applicant_date_of_birth;
                lbusPolicePortalUploadHistory.idoBase.receipt_number = ibusPolicePortalUploadDocument.idoBase.receipt_number;
                lbusPolicePortalUploadHistory.idoBase.date_of_police_report = ibusPolicePortalUploadDocument.idoBase.date_of_police_report;
                lbusPolicePortalUploadHistory.idoBase.document_file_id = ibusPolicePortalUploadDocument.idoBase.document_file_id;
                lbusPolicePortalUploadHistory.idoBase.dms_ref_no = ibusPolicePortalUploadDocument.idoBase.dms_ref_no;
                lbusPolicePortalUploadHistory.idoBase.certificate_ref_no = ibusPolicePortalUploadDocument.idoBase.certificate_ref_no;
                //lbusPolicePortalUploadHistory.idoBase.uploaded_by = ibusPolicePortalUploadDocument.idoBase.uploaded_by;
                //lbusPolicePortalUploadHistory.idoBase.uploaded_date = ibusPolicePortalUploadDocument.idoBase.uploaded_date;
                lbusPolicePortalUploadHistory.idoBase.report_type_value = ibusPolicePortalUploadDocument.idoBase.report_type_value;
                lbusPolicePortalUploadHistory.idoBase.uploaded_document_status_value = ibusPolicePortalUploadDocument.idoBase.uploaded_document_status_value;
                lbusPolicePortalUploadHistory.idoBase.permit_category = ibusPolicePortalUploadDocument.idoBase.permit_category;
                lbusPolicePortalUploadHistory.idoBase.requested_by = ibusPolicePortalUploadDocument.idoBase.requested_by;
                lbusPolicePortalUploadHistory.idoBase.requested_date = ibusPolicePortalUploadDocument.idoBase.requested_date;
                lbusPolicePortalUploadHistory.idoBase.nationality_value = ibusPolicePortalUploadDocument.idoBase.nationality_value;
                lbusPolicePortalUploadHistory.idoBase.is_document_uploaded = ibusPolicePortalUploadDocument.idoBase.is_document_uploaded;

                lbusPolicePortalUploadHistory.idoBase.uploaded_by_fullname = AdminWrapper.GetUserFullNameByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);
                lbusPolicePortalUploadHistory.idoBase.uploaded_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                lbusPolicePortalUploadHistory.idoBase.uploaded_date = DateTime.Now;

                blPolicePortalUploadHistory lblPolicePortalUploadHistory = new blPolicePortalUploadHistory(lbusPolicePortalUploadHistory);
                lblPolicePortalUploadHistory.SaveUploadHistory();

                lbusPolicePortalUploadHistory.idoBase.editted_date = lbusPolicePortalUploadHistory.idoBase.created_date;
                if (ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory == null)
                    ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory = new List<busPolicePortalUploadHistory>();

                ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory.Add(lbusPolicePortalUploadHistory);
                ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory = ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory.OrderByDescending(x => x.idoBase.police_portal_upload_history_id).ToList();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CreatePoliceReport()
        {
            try
            {
                ibusPolicePortalUploadDocument.idoBase.uploaded_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusPolicePortalUploadDocument.idoBase.uploaded_date = DateTime.Now;
                ibusPolicePortalUploadDocument.idoBase.report_type_value = PolicePortalConstants.PolicePortal.RequestType.report_type_normal;
                ibusPolicePortalUploadDocument.idoBase.uploaded_document_status_value = PolicePortalConstants.PolicePortal.UploadDocumentStatus.PENDING;
                ibusPolicePortalUploadDocument.idoBase.is_document_uploaded = "N";


                ibusPolicePortalUploadDocument.idoBase.uploaded_by_fullname = AdminWrapper.GetUserFullNameByUserLoginId(ibusPolicePortalUploadDocument.idoBase.uploaded_by);
                iDLBase.UpdateConfigValueDescription();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void UploadPoliceReport()
        {
            try
            {
                if (ibusPolicePortalUploadDocument?.idoBase != null)
                {
                    if (CheckPolicePortalUploadDocumentChanged())
                    {
                        if (ibusPolicePortalUploadDocument.ientDocumentFile != null)
                        {
                            ibusPolicePortalUploadDocument.idoBase.is_document_uploaded = "N";
                            ibusPolicePortalUploadDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                            ibusPolicePortalUploadDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Police_Portal;
                            FileContent = ibusPolicePortalUploadDocument.ientDocumentFile.FileContent;
                            PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
                            ibusPolicePortalUploadDocument.ientDocumentFile = lPolicePortalServiceLogic.SaveDocumentFile(ibusPolicePortalUploadDocument.ientDocumentFile);

                            if (ibusPolicePortalUploadDocument.ientDocumentFile != null && ibusPolicePortalUploadDocument.ientDocumentFile.DocumentFileId > 0)
                            {
                                ibusPolicePortalUploadDocument.idoBase.document_file_id = ibusPolicePortalUploadDocument.ientDocumentFile.DocumentFileId;
                                ibusPolicePortalUploadDocument.idoBase.uploaded_document_status_value = PolicePortalConstants.PolicePortal.UploadDocumentStatus.UPLOADED;
                                if (ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id == 0)
                                    ibusPolicePortalUploadDocument.idoBase.uploaded_date = DateTime.Now;
                                Save();
                                UpdatePolicePortalUploadHistory();
                                iDLBase.UpdateConfigValueDescription();
                                return;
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


        public void SavePolicePortalDocument()
        {
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                if (ibusPolicePortalUploadDocument != null && ibusPolicePortalUploadDocument.idoBase != null)
                {
                    ibusPolicePortalUploadDocument.idoBase.is_document_uploaded = "Y";
                    Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string UploadDocumenttoContentVerse()
        {
            try
            {
                string DMS_REF_NO = string.Empty;
                List<string> lstDOC = new List<string>();
                if (!string.IsNullOrWhiteSpace(FileContent))
                {
                    if (FileContent.Split(",").Count() > 1)
                    {
                        FileContent = FileContent.Split(",")[1];
                    }

                    string Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Employer_Registration,
                        MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    List<object> objs = new List<object>();
                    objs.Add(string.IsNullOrWhiteSpace(ibusPolicePortalUploadDocument.idoBase.certificate_ref_no) ? "" : ibusPolicePortalUploadDocument.idoBase.certificate_ref_no);
                    //objs.Add(ibusPolicePortalUploadDocument.idoBase.document_type_description);
                    objs.Add(ibusPolicePortalUploadDocument.idoBase.date_of_police_report == null ? "" : ibusPolicePortalUploadDocument.idoBase.date_of_police_report);
                    objs.Add(DateTime.Today);

                    if (!string.IsNullOrWhiteSpace(ibusPolicePortalUploadDocument.ientDocumentFile.DocumentFileName))
                    {
                        // ibusEmployerRegistrationDocument.ientDocumentFile.DocumentFileName = ibusEmployerRegistrationDocument.ientDocumentFile.DocumentFileName +"."+ ibusEmployerRegistrationDocument.ientDocumentFile.DocumentType;
                        string DMS_REF_NO1 = blDMS.UploadDocumenttoContentVerse(ibusPolicePortalUploadDocument.ientDocumentFile.DocumentFileName, lstDOC, FolderId, Doc_Type, objs);
                        var josn = JsonConvert.DeserializeObject<JToken>(DMS_REF_NO1);
                        DMS_REF_NO = josn["docStatusCode"].ToString();
                    }


                }
                return DMS_REF_NO;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenPoliceReport()
        {
            try
            {
                if (ibusPolicePortalUploadDocument?.idoBase?.police_portal_upload_document_id > 0)
                {
                    Open();
                    if (ibusPolicePortalUploadDocument?.idoBase?.document_file_id > 0)
                    {
                        PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
                        ibusPolicePortalUploadDocument.ientDocumentFile = lPolicePortalServiceLogic.OpenDocumentFile(ibusPolicePortalUploadDocument.idoBase.document_file_id);
                    }

                    if (ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory == null)
                        ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory = new List<busPolicePortalUploadHistory>();

                    //ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory =
                    //     dlBase.Select<busPolicePortalUploadHistory>(new string[] { "POLICE_PORTAL_UPLOAD_DOCUMENT_ID", "IS_DOCUMENT_UPLOADED" },
                    //     new string[] { "=", "=" },
                    //     new object[] { ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id, "N" }).ToList();

                    ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory =
     dlBase.Select<busPolicePortalUploadHistory>(new string[] { "POLICE_PORTAL_UPLOAD_DOCUMENT_ID" },
     new string[] { "=" },
     new object[] { ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id }).ToList();

                    if (ibusPolicePortalUploadDocument?.idoBase?.requested_by != null)
                        ibusPolicePortalUploadDocument.idoBase.request_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPolicePortalUploadDocument.idoBase.requested_by);

                    if (ibusPolicePortalUploadDocument != null && ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory.Count > 0 &&
                        ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory != null)
                    {
                        foreach (busPolicePortalUploadHistory item in ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory)
                        {
                            item.idoBase.editted_date = item.idoBase.created_date;
                            item.idoBase.uploaded_by_fullname = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.created_by);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public byte[] ViewPoliceReport()
        {
            byte[] lbyte = null;
            try
            {
                if (ibusPolicePortalUploadDocument != null && ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id > 0)
                {
                    Open();

                    if (ibusPolicePortalUploadDocument.ientDocumentFile == null)
                        ibusPolicePortalUploadDocument.ientDocumentFile = new entDocumentFile();
                    if (ibusPolicePortalUploadDocument.idoBase.document_file_id > 0)
                    {
                        ibusPolicePortalUploadDocument.ientDocumentFile = new ApplicationServiceUtility.srvMasterServiceUtility().OpenDocumentFile(ibusPolicePortalUploadDocument.idoBase.document_file_id);
                        string Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusPolicePortalUploadDocument.idoBase.dms_ref_no));
                        lbyte = Convert.FromBase64String(Base64String);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbyte;
        }

        public void DeletePoliceReport()
        {
            try
            {
                Open();

                if (ibusPolicePortalUploadDocument.errorMsgList == null)
                    ibusPolicePortalUploadDocument.errorMsgList = new List<uMessage>();

                if (ibusPolicePortalUploadDocument != null && ibusPolicePortalUploadDocument.idoBase != null && ibusPolicePortalUploadDocument.idoBase.document_file_id > 0)
                {
                    LoadDocumentFile(ibusPolicePortalUploadDocument.idoBase.document_file_id);

                    blWorkPermitApplicationDocumentFile lblWorkPermitApplicationDocumentFile = new blWorkPermitApplicationDocumentFile(ibusPolicePortalUploadDocument.ientDocumentFile);
                    ibusPolicePortalUploadDocument.ientDocumentFile = lblWorkPermitApplicationDocumentFile.DeleteDocumentFile();
                    if (ibusPolicePortalUploadDocument.ientDocumentFile.IdoObjState == doState.Deleted.ToString())
                    {
                        ibusPolicePortalUploadDocument.ientDocumentFile = new entDocumentFile();
                    }
                    ibusPolicePortalUploadDocument.idoBase.document_file_id = 0;
                    ibusPolicePortalUploadDocument.idoBase.uploaded_document_status_value = PolicePortalConstants.PolicePortal.UploadDocumentStatus.PENDING;
                    Save();
                    UpdatePolicePortalUploadHistory();
                    LoadPolicePortalHistoryDetails(ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadPolicePortalHistoryDetails(long police_portal_upload_doument_id)
        {
            try
            {
                busPolicePortalUploadHistory lbusPolicePortalUploadHistory = new busPolicePortalUploadHistory();
                lbusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id = police_portal_upload_doument_id;
                blPolicePortalUploadHistory lblPolicePortalUploadHistory = new blPolicePortalUploadHistory(lbusPolicePortalUploadHistory);
                List<busPolicePortalUploadHistory> historyList = lblPolicePortalUploadHistory.LoadPolicePortalUploadHistoryForDeleted();
                if (ibusPolicePortalUploadDocument != null && ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory.Count > 0 &&
        ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory != null)
                {
                    foreach (busPolicePortalUploadHistory item in historyList)
                    {
                        item.idoBase.editted_date = item.idoBase.created_date;
                        item.idoBase.uploaded_by_fullname = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.created_by);
                    }

                    ibusPolicePortalUploadDocument.ilstbusPolicePortalUploadHistory = historyList;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }


        private void LoadDocumentFile(long document_file_id)
        {
            try
            {
                if (ibusPolicePortalUploadDocument.ientDocumentFile == null)
                    ibusPolicePortalUploadDocument.ientDocumentFile = new entDocumentFile();
                ibusPolicePortalUploadDocument.ientDocumentFile.DocumentFileId = document_file_id;
                if (document_file_id > 0)
                {
                    blWorkPermitApplicationDocumentFile lblWorkPermitApplicationDocumentFile = new blWorkPermitApplicationDocumentFile(ibusPolicePortalUploadDocument.ientDocumentFile);
                    ibusPolicePortalUploadDocument.ientDocumentFile = lblWorkPermitApplicationDocumentFile.OpenDocumentFile();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #region GeneratePolicePortalSearchResultsAsExcel

        public void GeneratePolicePortalSearchResultsAsExcel(busPolicePortalSearch abusPolicePortalSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "APPLICANT_NAME", "Applicant Name"},
                      { "APPLICANT_PASSPORT_NO", "Passport No"},
                      { "APPLICANT_DATE_OF_BIRTH", "Date of Birth"},
                      { "UPLOADED_DATE", "Upload Date"},
                      { "NATIONALITY_DESCRIPTION", "Nationality"},
                      { "DOCUMENT_STATUS_DESCRIPTION", "Document Status"},
                      { "UPLOADE_BY_FULL_NAME", "Uploaded By"}

    };
                abusPolicePortalSearch.PageSize = 0;
                abusPolicePortalSearch.PageNumber = 0;
                busSearchResultSet<busPolicePortalSearchSet> result = new busSearchResultSet<busPolicePortalSearchSet>();
                result = blBase.SearchResultSetByPage<busPolicePortalSearchSet, busPolicePortalSearch>(abusPolicePortalSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    // Convert list to DataTable
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);

                    // Check and process DATE_OF_BIRTH
                    if (dataTable.Columns.Contains("APPLICANT_DATE_OF_BIRTH"))
                    {
                        // Rename original column
                        dataTable.Columns["APPLICANT_DATE_OF_BIRTH"].ColumnName = "DATE_OF_BIRTH_ORIG";

                        // Add new string column for formatted DOB
                        DataColumn dobColumn = new DataColumn("APPLICANT_DATE_OF_BIRTH", typeof(string));
                        dataTable.Columns.Add(dobColumn);

                        // Move new column to 3rd position (index 2)
                        dobColumn.SetOrdinal(2);

                        // Populate new column with formatted DOB
                        foreach (DataRow row in dataTable.Rows)
                        {
                            if (row["DATE_OF_BIRTH_ORIG"] != DBNull.Value)
                            {
                                DateTime dob;
                                if (DateTime.TryParse(row["DATE_OF_BIRTH_ORIG"].ToString(), out dob))
                                {
                                    row["APPLICANT_DATE_OF_BIRTH"] = dob.ToString("dd-MM-yyyy");
                                }
                                else
                                {
                                    row["APPLICANT_DATE_OF_BIRTH"] = "";
                                }
                            }
                            else
                            {
                                row["APPLICANT_DATE_OF_BIRTH"] = "";
                            }
                        }
                    }

                    // Generate Excel file
                    FileWrapper.Excel.GenerateExcelFileForSearchResults(
                        "Police Portal",
                        "Police Portal Search Results",
                        lstColumnNames,
                        dataTable,
                        out file_name,
                        out lbyte
                    );
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion


        public void OpenPolicePortalUploadDocument()
        {
            try
            {
                Open();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void ReuploadedPloicePortalIfDocumentIsRejected()
        {
            try
            {
                if (ibusPolicePortalUploadDocument != null && ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id != null)
                {
                    busPolicePortalUploadDocument lbusPolicePortalUploadDocument = dlBase.Select<busPolicePortalUploadDocument>(new string[] { "POLICE_PORTAL_UPLOAD_DOCUMENT_ID" }, new string[] { "=" },
                        new object[] { ibusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id }).LastOrDefault();
                    if (lbusPolicePortalUploadDocument != null)
                    {
                        lbusPolicePortalUploadDocument.idoBase.uploaded_document_status_value = "REUPL";
                        blPolicePortalUploadDocument lblPolicePortalUploadDocument = new blPolicePortalUploadDocument(lbusPolicePortalUploadDocument);
                        lblPolicePortalUploadDocument.Save();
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
