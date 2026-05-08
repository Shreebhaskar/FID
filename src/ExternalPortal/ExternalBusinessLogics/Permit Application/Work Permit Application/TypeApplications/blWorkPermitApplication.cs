using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalBusinessLogics.Permit_Application.Work_Permit_Application;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using IBMSIntegrationEntity;
using IBMSPermitEntity;
using IBMSServiceUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserInfo = Galaxy.Common.UserInfo;

namespace ExternalBusinessLogics
{
    public class blWorkPermitApplication : blPermitApplication
    {
        public blWorkPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {

        }

        public virtual void ValidateWorkPermitApplication()
        {

        }

        #region CreateNewPermitinstance

        public blWorkPermitApplication GetWorkPermitbasedondType()
        {
            try
            {
                blWorkPermitApplication lblWorkPermitApplication = null;
                //ibusPermitApplication.idoBase.permit_type_value = PermitApplicationConstants.PermitApplicationType.One_year_Less;

                switch (ibusPermitApplication.idoBase.permit_type_value)
                {
                    case PermitApplicationConstants.PermitApplicationType.One_year_Less:
                        {
                            lblWorkPermitApplication = new blOneYearOrLessWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Three_Years:
                        {
                            lblWorkPermitApplication = new blThreeYearWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Non_Government:
                        {
                            lblWorkPermitApplication = new blNGOWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Maritine_Fishing:
                        {
                            lblWorkPermitApplication = new blFishingAndMaritimeWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Secondments:
                        {
                            lblWorkPermitApplication = new blSecondmentWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Overseas_Employer_or_Employee:
                        {
                            lblWorkPermitApplication = new blOverseasWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                }
                return lblWorkPermitApplication;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #endregion


        public override void SaveApplication()
        {

            base.SaveApplication();
        }

        public void CreateNewPermitApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPersonCurrentEmployment.ientAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void SaveWorkPermitApplication()
        {
            try
            {
                blWorkPermitApplication lblWorkPermitApplication = GetWorkPermitbasedondType();

                if (lblWorkPermitApplication != null)
                {
                    lblWorkPermitApplication.SavePermitApplication();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public virtual void SavePermitApplication()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public virtual void SaveWorkPermitPrimaryApplicantDetail()
        {
            try
            {


                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SavePrimaryApplicantDetail();

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal virtual void SaveWorkPermitPrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                //ValidateDatawithIBMS();
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase != null)
                        ValidatePassportnumberhavependingApplication();

                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                        base.SavePrimaryApplicantpassportDetail();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateDatawithIBMS()
        {
            try
            {
                if (string.Equals(ibusPermitApplication.idoBase.application_type_value, PermitApplicationConstants.PermitApplication.Application_Extention)
                                && ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                                PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                                PermitApplicationConstants.PermitApplication.ISExistingPermitValidation))
                {
                    ValidateGivenPermitPassportDetails(ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                        ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
                if (string.Equals(ibusPermitApplication.idoBase.application_type_value, PermitApplicationConstants.PermitApplication.Application_New)
                   && ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                   PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                   PermitApplicationConstants.PermitApplication.ISExistingPermitValidation))
                {
                    ValidateWorkPermitNationality(ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                        ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }

        }

        public void ValidateWorkPermitNationality(string passportNo, string nationality)
        {
            entTravelhistory lentTravelhistory = new entTravelhistory();
            try
            {
                entTravelhistoryInput lentTravelhistoryInput = new entTravelhistoryInput();
                lentTravelhistoryInput.Passportno = passportNo;
                lentTravelhistoryInput.Nationality = nationality;
                IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                lentTravelhistory = liBMSServiceUtility.GetTravelHistory(lentTravelhistoryInput);
                if (lentTravelhistory.TravelHistory != null && lentTravelhistory.TravelHistory.Count > 0)
                {
                    entTravelhistoryDetails lentTravelhistoryDetails = lentTravelhistory.TravelHistory.FirstOrDefault();

                    if (string.IsNullOrEmpty(lentTravelhistoryDetails.ExitDate))
                    {
                        uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2522), errorMsgType = messageType.Error };
                        ibusPermitApplication.errorMsgList.Add(umsg);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }
        }


        public void ValidateGivenPermitPassportDetails(string passportNo, string nationality)
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                // AdminWrapper.GetMetadataValueBasedonMetadataName()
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
                //else
                //{
                //    uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2521), errorMsgType = messageType.Error };
                //    ibusPermitApplication.errorMsgList.Add(umsg);
                //}

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }



        public entWorkPermitApplicationDocumentsList LoadDocumentBasedonReferenceType(long primary_Applicant_Id)
        {
            entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = new entWorkPermitApplicationDocumentsList();
            lentWorkPermitApplicationDocumentsList.PlstentWorkPermitApplicationDocuments.Clear();
            try
            {
                List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();

                if (primary_Applicant_Id > 0)
                {
                    lstbusWorkPermitApplicationDocuments = LoadbusDocumentBasedonReferenceType(primary_Applicant_Id);
                    if (lstbusWorkPermitApplicationDocuments != null && lstbusWorkPermitApplicationDocuments.Count > 0)
                    {
                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusWorkPermitApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentWorkPermitApplicationDocumentsList.PlstentWorkPermitApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentWorkPermitApplicationDocumentsList;
        }


        public entWorkPermitApplicationDocumentsList LoadLocalPersonDetailDocumentAfterDelete(long Work_Permit_Application_Id, long sourceid = 0, string sourcetype = null)
        {
            entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = new entWorkPermitApplicationDocumentsList();
            List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();


            try
            {
                if (Work_Permit_Application_Id > 0)
                {
                    lstbusWorkPermitApplicationDocuments = LoadPermitApplicationDocument(Work_Permit_Application_Id, sourceid, sourcetype);
                }
                //ibusPermitApplication.idoBase.permit_application_id= 
                ibusPermitApplication.idoBase.Reference_Type = sourcetype;
                LoadDocumentfromMasterConfig(lstbusWorkPermitApplicationDocuments);

                if (lstbusWorkPermitApplicationDocuments != null && lstbusWorkPermitApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusWorkPermitApplicationDocuments)
                    {
                        lentWorkPermitApplicationDocumentsList.PlstentWorkPermitApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentWorkPermitApplicationDocumentsList;
        }


        public entWorkPermitApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long Work_Permit_Application_Id, long sourceid = 0, string sourcetype = null)
        {
            entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = new entWorkPermitApplicationDocumentsList();
            List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();


            try
            {
                if (Work_Permit_Application_Id > 0)
                {
                    lstbusWorkPermitApplicationDocuments = LoadPermitApplicationDocument(Work_Permit_Application_Id, sourceid, sourcetype);
                }
                //ibusPermitApplication.idoBase.permit_application_id= 
                ibusPermitApplication.idoBase.Reference_Type = sourcetype;
                LoadDocumentfromMasterConfig(lstbusWorkPermitApplicationDocuments);

                if (lstbusWorkPermitApplicationDocuments != null && lstbusWorkPermitApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusWorkPermitApplicationDocuments)
                    {
                        lentWorkPermitApplicationDocumentsList.PlstentWorkPermitApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentWorkPermitApplicationDocumentsList;
        }

        public busPermitApplication loadPermitApplicationByWorkPermitApplicationId(long WorkPermitApplicaitonId)
        {
            try
            {
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock)\r\njoin APP_WORK_PERMIT_APPLICATION wrk with(nolock) on \r\nwrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID\r\nwhere WORK_PERMIT_APPLICATION_ID=@WORK_PERMIT_APPLICATION_ID";

                busPermitApplication lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@WORK_PERMIT_APPLICATION_ID" }, new object[] { WorkPermitApplicaitonId }).FirstOrDefault();
                return lbusPermitApplication;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public List<busWorkPermitApplicationDocuments> LoadbusDocumentBasedonReferenceType(long primary_Applicant_Id)
        {
            List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();

            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (primary_Applicant_Id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployerDetail.idoBase.work_permit_application_employer_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.
                            idoBase.work_permit_application_primary_applicant_dependents_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    lstbusWorkPermitApplicationDocuments = LoadPermitApplicationDocument(primary_Applicant_Id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusWorkPermitApplicationDocuments);


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusWorkPermitApplicationDocuments;
        }


        private entDDL GetDocumentTooltipFromMetaData(int confiid)
        {
            entDDL lentDDL = new entDDL();
            try
            {
                lentDDL = new entDDL().GetDDLTooltipDocument("tooltip", confiid);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentDDL;
        }



        public List<busWorkPermitApplicationDocuments> LoadPermitApplicationDocument(long alngWorkPermitApplicationID, long alngEmployeerSourceId, string astrSourceType)
        {
            List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();
            //if (alngWorkPermitApplicationID > 0)
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadDocumentsAndChild_New", new string[] { "@WORK_PERMIT_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { alngWorkPermitApplicationID, alngEmployeerSourceId, astrSourceType });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusWorkPermitApplicationDocuments = blBase.GetList<busWorkPermitApplicationDocuments>(ldtset.Tables[0]).ToList();
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusWorkPermitApplicationDocuments != null && lstbusWorkPermitApplicationDocuments.Count > 0)
                        {
                            if (lstbusWorkPermitApplicationDocumentsDetail != null && lstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (busWorkPermitApplicationDocuments LbusWorkPermitApplicationDocuments in lstbusWorkPermitApplicationDocuments)
                                {
                                    List<busWorkPermitApplicationDocumentsDetail> alstbusWorkPermitApplicationDocumentsDetail =
                                        lstbusWorkPermitApplicationDocumentsDetail.Where(documnetid => documnetid.idoBase.work_permit_application_document_id == LbusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id).ToList();
                                    if (alstbusWorkPermitApplicationDocumentsDetail != null && alstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                                    {
                                        LbusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail = alstbusWorkPermitApplicationDocumentsDetail;
                                        foreach (busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail in LbusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail)
                                        {
                                            lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusWorkPermitApplicationDocumentsDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }


                        }
                    }

                }
            }
            return lstbusWorkPermitApplicationDocuments;
        }


        public void LoadDocumentfromMasterConfig(List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments)
        {
            try
            {
                //string strDOB = ibusPermitApplication.idoBase.ReferenceDOB.Value == null ? null : Convert.ToString(ibusPermitApplication.idoBase.ReferenceDOB.Value);

                string Is_qualified = "N";
                CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { ibusPermitApplication.idoBase.Reference_Type, ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified,
                     ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,ibusPermitApplication.idoBase.ReferenceDOB});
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
                            if (!CheckTheDocumentAlreadyExists(lstbusWorkPermitApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
                                lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_id = ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id;
                                lbusWorkPermitApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;


                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusWorkPermitApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusWorkPermitApplicationDocuments.Add(lbusWorkPermitApplicationDocuments);
                            }
                        }
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {

                        lstbusWorkPermitApplicationDocuments.RemoveAll(x => x.idoBase.document_type_value == "CMPPF" || x.idoBase.document_type_value == "CMPRG" ||
                        x.idoBase.document_type_value == "CCTCC" || x.idoBase.document_type_value == "CCFCP" || x.idoBase.document_type_value == "LFRBF"
                        || x.idoBase.document_type_value == "CCOBG");

                        MoveEmployerDocumentstoPermitApplicationDocumentsThread(ibusPermitApplication.idoBase.permit_application_id);

                    }
                    ////Added newly...s to remove Documents if TRIPT and D0002
                    //if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    //{
                    //    if (ibusPermitApplication.ibusWorkPermitApplication.idoBase.applying_period_value == PermitApplicationConstants.PermitApplicationQuestionaries.One_year_of_less || (ibusPermitApplication.ibusWorkPermitApplication.idoBase.applying_period_value == PermitApplicationConstants.PermitApplicationQuestionaries.Three_years && ibusPermitApplication.ibusWorkPermitApplication.idoBase.applicant_employed_with_organiaztion_questioner_value == "BROFJ"))
                    //    {
                    //        lstbusWorkPermitApplicationDocuments.RemoveAll(x => x.idoBase.document_type_value == "TRIPT" || x.idoBase.document_type_value == "D0002");
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void MoveEmployerDocumentstoPermitApplicationDocumentsThread(long permit_application_id)
        {
            Thread exceutionThread = null;
            try
            {
                exceutionThread = new Thread(
                    new ThreadStart(() => MoveEmployerDocumentstoPermitApplicationDocuments(permit_application_id)));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void MoveEmployerDocumentstoPermitApplicationDocuments(long permit_application_id)
        {
            try
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_MoveEmployerDocumentstoPermitApplicationDocuments", new string[] { "@permit_application_id" }, new object[] { permit_application_id });
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                // throw ex;
            }
        }

        private bool CheckTheDocumentAlreadyExists(List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments, string strDocumentTypeValue, string mandatory)
        {
            bool Result = false;
            if (lstbusWorkPermitApplicationDocuments != null && lstbusWorkPermitApplicationDocuments.Count > 0)
            {
                busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = lstbusWorkPermitApplicationDocuments.Where(x => x.
                idoBase.document_type_value == strDocumentTypeValue).FirstOrDefault();
                if (lbusWorkPermitApplicationDocuments != null)
                {
                    lbusWorkPermitApplicationDocuments.idoBase.is_mandatory = mandatory;
                    Result = true;
                }

            }
            return Result;
        }

        public entWorkPermitApplicationQuestionsList LoadQuestionsBasedonReferenceType()
        {
            entWorkPermitApplicationQuestionsList lentWorkPermitApplicationQuestionsList = new entWorkPermitApplicationQuestionsList();
            try
            {

                List<busWorkPermitApplicationQuestions> lstbusWorkPermitApplicationQuestions = new List<busWorkPermitApplicationQuestions>();


                if (ibusPermitApplication.ibusWorkPermitApplication != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id > 0)
                {
                    lstbusWorkPermitApplicationQuestions = dlBase.Select<busWorkPermitApplicationQuestions>(
                                new string[] { "WORK_PERMIT_application_id" }, new string[] { "=" },
                                new object[] { ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id }).ToList();
                }

                if (lstbusWorkPermitApplicationQuestions == null || lstbusWorkPermitApplicationQuestions.Count == 0)
                {

                    string Is_qualified = "N";
                    CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllQuestionBasedOnReferenceTypefromMaster", new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value });


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busWorkPermitApplicationQuestions lbusWorkPermitApplicationQuestions = new busWorkPermitApplicationQuestions();

                                lbusWorkPermitApplicationQuestions.idoBase.work_permit_application_id = ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id;
                                if (lDataRow["QUESTIONS"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationQuestions.idoBase.questions = lDataRow["QUESTIONS"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationQuestions.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["PERMIT_MASTER_QUESTIONS_ID"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationQuestions.idoBase.permit_master_questions_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_QUESTIONS_ID"].ToString());
                                }
                                lstbusWorkPermitApplicationQuestions.Add(lbusWorkPermitApplicationQuestions);
                            }
                        }
                    }
                }
                if (lstbusWorkPermitApplicationQuestions != null && lstbusWorkPermitApplicationQuestions.Count > 0)
                {
                    foreach (var obj in lstbusWorkPermitApplicationQuestions)
                    {
                        lentWorkPermitApplicationQuestionsList.PlstentWorkPermitApplicationQuestions.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentWorkPermitApplicationQuestionsList;
        }

        public entWorkPermitApplicationCharactorDeclarationList LoadCharactorDeclarationBasedonReferenceType()
        {
            long sourceid = 0;
            string sourcetype = string.Empty;
            entWorkPermitApplicationCharactorDeclarationList lentWorkPermitApplicationCharactorDeclarationList = new entWorkPermitApplicationCharactorDeclarationList();
            try
            {
                List<busWorkPermitApplicationCharactorDeclaration> lstbusWorkPermitApplicationCharactorDeclaration = new List<busWorkPermitApplicationCharactorDeclaration>();

                if (ibusPermitApplication.ibusWorkPermitApplication != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployerDetail.idoBase.work_permit_application_employer_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.
                            idoBase.work_permit_application_primary_applicant_dependents_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }



                    lstbusWorkPermitApplicationCharactorDeclaration = dlBase.Select<busWorkPermitApplicationCharactorDeclaration>(
                                new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { sourceid, sourcetype }).ToList();
                }

                if (lstbusWorkPermitApplicationCharactorDeclaration == null || lstbusWorkPermitApplicationCharactorDeclaration.Count == 0)
                {

                    string Is_qualified = "N";
                    CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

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
                                    busWorkPermitApplicationCharactorDeclaration lbusWorkPermitApplicationCharactorDeclaration = new busWorkPermitApplicationCharactorDeclaration();

                                    if (lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"] != DBNull.Value)
                                    {
                                        lbusWorkPermitApplicationCharactorDeclaration.idoBase.permit_master_character_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"].ToString());
                                    }
                                    if (lDataRow["DECLARATION"] != DBNull.Value)
                                    {
                                        lbusWorkPermitApplicationCharactorDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    }
                                    if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                    {
                                        lbusWorkPermitApplicationCharactorDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                    }
                                    lstbusWorkPermitApplicationCharactorDeclaration.Add(lbusWorkPermitApplicationCharactorDeclaration);
                                }
                            }
                        }
                    }
                }


                if (lstbusWorkPermitApplicationCharactorDeclaration != null && lstbusWorkPermitApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusWorkPermitApplicationCharactorDeclaration)
                    {
                        lentWorkPermitApplicationCharactorDeclarationList.PlstentWorkPermitApplicationCharactorDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentWorkPermitApplicationCharactorDeclarationList;
        }

        public entWorkPermitApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entWorkPermitApplicationDeclarationList lentWorkPermitApplicationDeclarationList = new entWorkPermitApplicationDeclarationList();
            try
            {
                List<busWorkPermitApplicationDeclaration> lstbusWorkPermitApplicationDeclaration = new List<busWorkPermitApplicationDeclaration>();


                DataSet ldtset = dlBase.SelectSP("APP_SP_GetPermitApplicationBasicInformation", new string[] { "@PERMIT_APPLICATION_ID" },
                       new object[] { ibusPermitApplication.idoBase.permit_application_id });
                // Document and DocumentDetail
                List<busWorkPermitApplicationDocuments> lstApplicantionDOc = new List<busWorkPermitApplicationDocuments>();
                List<busWorkPermitApplicationDocumentsDetail> lstApplicationDocDetail = new List<busWorkPermitApplicationDocumentsDetail>();

                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset.Tables[34] != null && ldtset.Tables[34].Rows.Count > 0)
                    {
                        lstApplicantionDOc = blBase.GetList<busWorkPermitApplicationDocuments>(ldtset.Tables[34]).ToList();
                    }

                    if (ldtset.Tables[35] != null && ldtset.Tables[35].Rows.Count > 0)
                    {
                        lstApplicationDocDetail = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[35]).ToList();
                    }

                }

                if (ibusPermitApplication.ibusWorkPermitApplication != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id > 0)
                {
                    lstbusWorkPermitApplicationDeclaration = dlBase.Select<busWorkPermitApplicationDeclaration>(
                                new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" },
                                new object[] { ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();
                }

                if (lstbusWorkPermitApplicationDeclaration == null || lstbusWorkPermitApplicationDeclaration.Count == 0)
                {
                    string Is_qualified = "N";
                    CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);
                    DataSet applicationdeclaration = dlBase.SelectSP("APP_SP_LoadAllApplicationDeclarationBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                       new object[] { ibusPermitApplication.idoBase.Reference_Type,ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified,
                           ibusPermitApplication.idoBase.permit_type_value });

                    if (applicationdeclaration != null && applicationdeclaration.Tables != null && applicationdeclaration.Tables.Count > 0)
                    {

                        if (applicationdeclaration.Tables[0] != null && applicationdeclaration.Tables[0].Rows.Count > 0)
                        {
                            List<busMasterApplicationDeclaration> lstbusMasterApplicationDeclaration = blBase.GetList<busMasterApplicationDeclaration>(applicationdeclaration.Tables[0]).ToList();


                            foreach (DataRow lDataRow in applicationdeclaration.Tables[0].Rows)
                            {
                                busWorkPermitApplicationDeclaration lbusWorkPermitApplicationDeclaration = new busWorkPermitApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    if (lbusWorkPermitApplicationDeclaration.idoBase.declaration != null && lbusWorkPermitApplicationDeclaration.idoBase.declaration.Contains("{0}") && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail != null &&
                                   ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                                   ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null &&
                                   ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                                    {
                                        string FUllName = "<b>" + ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                            ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname + "</b>";
                                        lbusWorkPermitApplicationDeclaration.idoBase.declaration = string.Format(lbusWorkPermitApplicationDeclaration.idoBase.declaration, FUllName);
                                    }
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lbusWorkPermitApplicationDeclaration.idoBase.is_application_declaration = lDataRow["IS_APPLICATION_DECLARATION"].ToString();
                                lbusWorkPermitApplicationDeclaration.idoBase.is_document_required = lDataRow["IS_DOCUMENT_REQUIRED"].ToString();
                                lbusWorkPermitApplicationDeclaration.idoBase.declaration_code = lDataRow["DECLARATION_CODE"].ToString();
                                lstbusWorkPermitApplicationDeclaration.Add(lbusWorkPermitApplicationDeclaration);
                            }

                        }
                    }
                }

                if (lstbusWorkPermitApplicationDeclaration != null && lstbusWorkPermitApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusWorkPermitApplicationDeclaration)
                    {

                        if (obj.idoBase.declaration != null && obj.idoBase.declaration.Contains("<b>") && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                        {
                            string pattern = @"<b>(.*?)</b>";

                            string FUllName = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname;

                            obj.idoBase.declaration = Regex.Replace(obj.idoBase.declaration, pattern, $"<b>{FUllName}</b>");
                        }


                        if (obj != null)
                        {
                            obj.ibusWorkPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_declaration && x.idoBase.work_permit_application_id == ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id && x.idoBase.document_for_source_id == obj.idoBase.work_permit_application_declaration_id).FirstOrDefault();
                        }
                        if (obj.ibusWorkPermitApplicationDocuments != null)
                        {

                            obj.ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                .Where(x => x.idoBase.work_permit_application_document_id == obj.ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id).ToList();

                            foreach (var docDetail in obj.ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail)
                            {
                                if (docDetail.ientDocumentFile == null)
                                    docDetail.ientDocumentFile = new entDocumentFile();

                                docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                            }
                        }

                        lentWorkPermitApplicationDeclarationList.PlstentWorkPermitApplicationDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentWorkPermitApplicationDeclarationList;
        }

        private void CheckEmployerIsqualifiedOrNot(long applied_for_employer_id, ref string is_qualified)
        {
            try
            {
                if (applied_for_employer_id > 0)
                {

                    DataSet lldtset = dlBase.SelectSP("APP_SP_CHECK_IF_QUALIFIED_EMPLOYER_OR_NOT", new string[] { "@employer_id" },
                    new object[] { applied_for_employer_id });

                    if (lldtset != null && lldtset.Tables.Count > 0 && lldtset.Tables[0].Rows.Count > 0 && lldtset.Tables[0].Rows[0][0] != DBNull.Value &&
                        !string.IsNullOrWhiteSpace(lldtset.Tables[0].Rows[0][0].ToString()))
                    {
                        is_qualified = lldtset.Tables[0].Rows[0][0].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveQuestionspermitApplication()
        {
            try
            {
                if (ibusPermitApplication.ibusWorkPermitApplication.ilstbusWorkPermitApplicationQuestions != null && ibusPermitApplication.ibusWorkPermitApplication.ilstbusWorkPermitApplicationQuestions.Count > 0)
                {
                    foreach (busWorkPermitApplicationQuestions lbusWorkPermitApplicationQuestions in ibusPermitApplication.ibusWorkPermitApplication.ilstbusWorkPermitApplicationQuestions)
                    {
                        blWorkPermitApplicationQuestions lblWorkPermitApplicationQuestions = new blWorkPermitApplicationQuestions(lbusWorkPermitApplicationQuestions);

                        lblWorkPermitApplicationQuestions.SaveApplicationQuestions();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveCharactorDeclarationWithComments()
        {
            try
            {
                if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (busWorkPermitApplicationCharactorDeclaration lbusWorkPermitApplicationCharactorDeclaration in ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration)
                    {
                        lbusWorkPermitApplicationCharactorDeclaration.idoBase.declaration_source_id = (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id);
                        lbusWorkPermitApplicationCharactorDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                        blWorkPermitApplicationCharactorDeclaration lblWorkPermitApplicationCharactorDeclaration = new blWorkPermitApplicationCharactorDeclaration(lbusWorkPermitApplicationCharactorDeclaration);

                        lblWorkPermitApplicationCharactorDeclaration.SaveCharacterDeclaration();
                    }
                }


                //Character Declaration Comments
                if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment != null)
                {
                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment.idoBase.work_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                    blWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment lblWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment = new blWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment(ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment);
                    lblWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment.SaveDeclarationComment();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveApplicationDeclarationWithComments()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();
                if(!ValidateCheckGrevienceProcess())
                {
                    //Application Declaration Comments
                    if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationDeclarationComment != null)
                    {
                        ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationDeclarationComment.idoBase.work_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                        blWorkPermitApplicationDeclarationComment lblWorkPermitApplicationDeclarationComment = new blWorkPermitApplicationDeclarationComment(ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationDeclarationComment);
                        lblWorkPermitApplicationDeclarationComment.SaveDeclarationComment();
                    }

                    //Application Declaration
                    if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDeclaration != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDeclaration.Count > 0)
                    {

                        foreach (busWorkPermitApplicationDeclaration lbusWorkPermitApplicationDeclaration in ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDeclaration)
                        {
                            lbusWorkPermitApplicationDeclaration.idoBase.work_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                            blWorkPermitApplicationDeclaration lblWorkPermitApplicationDeclaration = new blWorkPermitApplicationDeclaration(lbusWorkPermitApplicationDeclaration);

                            lblWorkPermitApplicationDeclaration.SaveApplicationDeclaration();

                            if (lbusWorkPermitApplicationDeclaration.ibusWorkPermitApplicationDocuments != null &&
                                lbusWorkPermitApplicationDeclaration.ibusWorkPermitApplicationDocuments.idoBase != null)
                            {
                                if (!string.IsNullOrWhiteSpace(lbusWorkPermitApplicationDeclaration.ibusWorkPermitApplicationDocuments.idoBase.document_type_value))
                                {
                                    lbusWorkPermitApplicationDeclaration.ibusWorkPermitApplicationDocuments.idoBase.document_for_source_id = lbusWorkPermitApplicationDeclaration.idoBase.work_permit_application_declaration_id;
                                    lbusWorkPermitApplicationDeclaration.ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_id = ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id;
                                    SaveDeclarationDocument(lbusWorkPermitApplicationDeclaration.ibusWorkPermitApplicationDocuments);
                                }

                            }
                        }
                    }

                }
                else
                {
                    uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3557), errorMsgType = messageType.Error };
                    ibusPermitApplication.errorMsgList.Add(umsg);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private bool ValidateCheckGrevienceProcess()
        {
            bool hasMultipleUnverifiedDeclarations = false;
            try
            {
                if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDeclaration != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationDeclaration.Count > 0)
                {                 

                     hasMultipleUnverifiedDeclarations = ibusPermitApplication
    .ibusWorkPermitApplication
    .ibusWorkPermitApplicationPrimaryApplicantDetail
    .ilstbusWorkPermitApplicationDeclaration
    .Where(x =>
        (x.idoBase.declaration_code == PermitApplicationConstants.ApplicationDeclaration.Grevience_Process ||
         x.idoBase.declaration_code == PermitApplicationConstants.ApplicationDeclaration.Grevience_Process_Document)
        &&
        string.IsNullOrWhiteSpace(x.idoBase.is_checked))
    .Skip(1).Any();                   

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return hasMultipleUnverifiedDeclarations;
        }

        public long GetPrimaryApplicantId()
        {
            long primaryApplicantId = 0;
            try
            {
                busWorkPermitApplication lbusWorkPermitApplication = dlBase.Select<busWorkPermitApplication>(
                                new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                                new object[] { ibusPermitApplication.idoBase.permit_application_id }).FirstOrDefault();

                if (lbusWorkPermitApplication != null && lbusWorkPermitApplication.idoBase.work_permit_application_id > 0)
                {
                    //busWorkPermitApplicationPrimaryApplicantDetail lbusWorkPermitApplicationPrimaryApplicantDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantDetail>(
                    //            new string[] { "WORK_PERMIT_application_id" }, new string[] { "=" },
                    //            new object[] { lbusWorkPermitApplication.idoBase.work_permit_application_id }).FirstOrDefault();
                    //if(lbusWorkPermitApplicationPrimaryApplicantDetail!=null&& lbusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id>0)
                    //{
                    primaryApplicantId = lbusWorkPermitApplication.idoBase.work_permit_application_id;
                    //}
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return primaryApplicantId;
        }

        public entDDLData LoadDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();

            try
            {
                string Is_qualified = "N";
                CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDisclaimerDocumentsBasedOnReferenceTypefromMaster",
               new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                    new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("primaryApplicant", ldtset.Tables[0]);
                    lentDDLData.Data.Add(lentDDL);

                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("dependentDocument", ldtset.Tables[1]);
                    lentDDLData.Data.Add(lentDDL);

                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("employerDocument", ldtset.Tables[2]);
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

        public void SubmitPermitApplication()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();

                if (ibusPermitApplication.userInfo == null)
                    ibusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ValidationAppealApplicationSubmit();
                    if(ibusPermitApplication.errorMsgList==null|| ibusPermitApplication.errorMsgList.Count==0)
                    {
                        DeletePIUpliftDocumentIfApplicantsDidnotoverstay();
                        ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;

                        //External Status
                        ibusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_payment_progress_status_value;

                        ibusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                        ibusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                        ibusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                        ibusPermitApplication.idoBase.submitted_date = DateTime.Now;
                        JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                        ibusPermitApplication.idoBase.submitted_by_source_value = lJWTUserData.Login_Type;
                        ibusPermitApplication.idoBase.submitted_by_source_primary_key = lJWTUserData.user_serial_id;
                        Save();

                        LoadandSaveApplicationFees();
                        //InitiateWorkflow();

                        SendEmailForSucessfullSubmission();
                        if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.work_permit_ngo)
                        {
                            MoveEmployerDocumentstoPermitApplicationDocumentsThread(ibusPermitApplication.idoBase.permit_application_id);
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

        public void DeletePIUpliftDocumentIfApplicantsDidnotoverstay()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.did_you_overstay_with_existing_permit == "N" || string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.did_you_overstay_with_existing_permit))
                    {
                        if (ibusPermitApplication.ibusWorkPermitApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusWorkPermitApplication.ibusPIUpliftDocuments.idoBase != null)
                        {
                            if (ibusPermitApplication.ibusWorkPermitApplication.ibusPIUpliftDocuments.ilstbusWorkPermitApplicationDocumentsDetail != null && ibusPermitApplication.ibusWorkPermitApplication.ibusPIUpliftDocuments.ilstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (var obj in ibusPermitApplication.ibusWorkPermitApplication.ibusPIUpliftDocuments.ilstbusWorkPermitApplicationDocumentsDetail)
                                {
                                    blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(obj);
                                    lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentFile();
                                    lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentDetail();
                                }
                                blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(ibusPermitApplication.ibusWorkPermitApplication.ibusPIUpliftDocuments);
                                lblWorkPermitApplicationDocuments.DeleteWorkPermitApplicationDocuments();
                            }
                        }
                    }

                    if (ibusPermitApplication.ibusWorkPermitApplication.idoBase.is_additional_info_include == "N" || string.IsNullOrWhiteSpace(ibusPermitApplication.ibusWorkPermitApplication.idoBase.is_additional_info_include))
                    {
                        if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase != null)
                        {
                            if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (var obj in ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail)
                                {
                                    blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(obj);
                                    lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentFile();
                                    lblWorkPermitApplicationDocumentsDetail.DeleteWorkPermitAppDocumentDetail();
                                }
                                blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments);
                                lblWorkPermitApplicationDocuments.DeleteWorkPermitApplicationDocuments();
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
            catch(Exception ex)
            {
                throw ex;
            }
        }

        private void LoadandSaveApplicationFees()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    string Is_qualified = "N";
                    CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllFeesBasedOnReferenceTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        ibusPermitApplication.ibusWorkPermitApplication.ilstbusWorkPermitApplicationFees = new List<busWorkPermitApplicationFees>();

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busWorkPermitApplicationFees lbusWorkPermitApplicationFees = new busWorkPermitApplicationFees();

                                lbusWorkPermitApplicationFees.idoBase.work_permit_application_id = ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.fees_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }

                                CalculateFeeAmount(ldtset, lbusWorkPermitApplicationFees, feeType);


                                lbusWorkPermitApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                blWorkPermitApplicationFees lblWorkPermitApplicationFees = new blWorkPermitApplicationFees(lbusWorkPermitApplicationFees);
                                lblWorkPermitApplicationFees.Save();

                                ibusPermitApplication.ibusWorkPermitApplication.ilstbusWorkPermitApplicationFees.Add(lbusWorkPermitApplicationFees);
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

        public void LoadandRecalculateApplicationFees()
        {
            List<busWorkPermitApplicationFees> lstbusWorkPermitApplicationFees = new List<busWorkPermitApplicationFees>();
            List<busWorkPermitApplicationFees> llstbusWorkPermitApplicationFees = new List<busWorkPermitApplicationFees>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ibusPermitApplication.ibusWorkPermitApplication = dlBase.Select<busWorkPermitApplication>(
                    new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                    new object[] { ibusPermitApplication.idoBase.permit_application_id }).LastOrDefault();

                    string Is_qualified = "N";
                    CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllFeesBasedOnReferenceTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        llstbusWorkPermitApplicationFees = dlBase.Select<busWorkPermitApplicationFees>(
                                                      new string[] { "WORK_PERMIT_APPLICATION_ID" }, new string[] { "=" },
                                                       new object[] { ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id }).ToList();

                        if (llstbusWorkPermitApplicationFees != null && llstbusWorkPermitApplicationFees.Count > 0)
                        {
                            foreach (busWorkPermitApplicationFees lbusWorkPermitApplicationFee in llstbusWorkPermitApplicationFees)
                            {
                                blWorkPermitApplicationFees lblWorkPermitApplicationFees = new blWorkPermitApplicationFees(lbusWorkPermitApplicationFee);
                                lbusWorkPermitApplicationFee.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                lblWorkPermitApplicationFees.Open();
                                lblWorkPermitApplicationFees.HardDelete();
                            }
                        }
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busWorkPermitApplicationFees lbusWorkPermitApplicationFees = new busWorkPermitApplicationFees();

                                lbusWorkPermitApplicationFees.idoBase.work_permit_application_id = ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.fees_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusWorkPermitApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }

                                CalculateFeeAmount(ldtset, lbusWorkPermitApplicationFees, feeType);

                                lbusWorkPermitApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                blWorkPermitApplicationFees lblWorkPermitApplicationFees = new blWorkPermitApplicationFees(lbusWorkPermitApplicationFees);
                                lblWorkPermitApplicationFees.Save();
                                lstbusWorkPermitApplicationFees.Add(lbusWorkPermitApplicationFees);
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

        private static void CalculateFeeAmount(DataSet ldtset, busWorkPermitApplicationFees lbusWorkPermitApplicationFees, string feeType)
        {
            try
            {
                decimal Fee_Amount = lbusWorkPermitApplicationFees.idoBase.fees_amount;

                if (!string.IsNullOrWhiteSpace(feeType) && string.Equals(feeType, "ISSFE"))
                {
                    int Total_Dependents = 0;

                    if (ldtset.Tables[0] != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        Total_Dependents = Convert.ToInt32(ldtset.Tables[1].Rows[0][0]);
                    }
                    int Issuance_fee_for_count = Total_Dependents;

                    Fee_Amount = Fee_Amount * Issuance_fee_for_count;
                }

                if (lbusWorkPermitApplicationFees.idoBase.tax_percentage > 0)
                {
                    lbusWorkPermitApplicationFees.idoBase.tax_amount = (Fee_Amount) * (lbusWorkPermitApplicationFees.idoBase.tax_percentage / 100);
                }
                else
                {
                    lbusWorkPermitApplicationFees.idoBase.tax_amount = 0;
                }

                lbusWorkPermitApplicationFees.idoBase.fees_amount = Math.Round(Fee_Amount, 2);
                lbusWorkPermitApplicationFees.idoBase.tax_amount = Math.Round(lbusWorkPermitApplicationFees.idoBase.tax_amount, 2);
                lbusWorkPermitApplicationFees.idoBase.total_fee = lbusWorkPermitApplicationFees.idoBase.fees_amount + lbusWorkPermitApplicationFees.idoBase.tax_amount;

                lbusWorkPermitApplicationFees.idoBase.total_fee = Math.Round(lbusWorkPermitApplicationFees.idoBase.total_fee, 2);


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public busPermitApplicationRecommendation LoadReasonForOnHold()
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    List<busPermitApplicationRecommendation> lstbusPermitApplicationRecommendation = LoadRecomandationBYPermitApplicationID(ibusPermitApplication.idoBase.permit_application_id).OrderByDescending(x => x.idoBase.permit_application_recommendation_id).ToList();

                    if (lstbusPermitApplicationRecommendation != null && lstbusPermitApplicationRecommendation.Count > 0)
                    {
                        //Onhold
                        lbusPermitApplicationRecommendation = lstbusPermitApplicationRecommendation.Where(x => x.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_action_value).FirstOrDefault();

                        ////Conditional Approval
                        //lbusPermitApplicationRecommendation = lstbusPermitApplicationRecommendation.Where(x => x.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value).FirstOrDefault();
                    }
                    if (lbusPermitApplicationRecommendation != null && lbusPermitApplicationRecommendation.idoBase != null && lbusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id > 0)
                    {
                        lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold = dlBase.Select<busPermitApplicationRecommendationOnhold>(
                                new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID", "IS_RESPONDED" }, new string[] { "=", "=" },
                                new object[] { lbusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id, MasterConstants.NoConst }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplicationRecommendation;
        }

        //private List<busPermitApplicationRecommendationOnhold> LoadRecomandationOnHoldbyRecommendationID()
        //{
        //    List<busPermitApplicationRecommendationOnhold> lstbusPermitApplicationRecommendationOnhold = new List<busPermitApplicationRecommendationOnhold>();
        //    List<cdoPermitApplicationRecommendation> lstcdoPermitApplicationRecommendation = new List<cdoPermitApplicationRecommendation>();
        //    try
        //    {
        //        lstcdoPermitApplicationRecommendation = dlBase.Select<cdoPermitApplicationRecommendation>(
        //                        new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
        //                        new object[] { ibusPermitApplication.idoBase.permit_application_id }).ToList();

        //        if (lstcdoPermitApplicationRecommendation != null && lstcdoPermitApplicationRecommendation.Count > 0)
        //        {
        //            foreach (var obj in lstcdoPermitApplicationRecommendation)
        //            {
        //                busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
        //                lbusPermitApplicationRecommendation.idoBase = obj;

        //                lstbusPermitApplicationRecommendation.Add(lbusPermitApplicationRecommendation);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return lstbusPermitApplicationRecommendation;
        //}

        private List<busPermitApplicationRecommendation> LoadRecomandationBYPermitApplicationID(long Permit_Application_ID)
        {
            List<busPermitApplicationRecommendation> lstbusPermitApplicationRecommendation = new List<busPermitApplicationRecommendation>();
            List<cdoPermitApplicationRecommendation> lstcdoPermitApplicationRecommendation = new List<cdoPermitApplicationRecommendation>();
            try
            {
                if (Permit_Application_ID > 0)
                {
                    lstcdoPermitApplicationRecommendation = dlBase.Select<cdoPermitApplicationRecommendation>(
                             new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                             new object[] { Permit_Application_ID }).ToList();

                    if (lstcdoPermitApplicationRecommendation != null && lstcdoPermitApplicationRecommendation.Count > 0)
                    {
                        foreach (var obj in lstcdoPermitApplicationRecommendation)
                        {
                            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                            lbusPermitApplicationRecommendation.idoBase = obj;

                            lstbusPermitApplicationRecommendation.Add(lbusPermitApplicationRecommendation);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusPermitApplicationRecommendation;
        }
        internal virtual void SaveWorkPermitApplicationEmployeeContractDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployeeContractDetail != null &&
                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployeeContractDetail.idoBase != null)
                {
                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployeeContractDetail.idoBase.work_permit_application_primary_applicant_detail_id =
                        ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                    blWorkPermitApplicationEmployeeContractDetail lblWorkPermitApplicationEmployeeContractDetail = new blWorkPermitApplicationEmployeeContractDetail(ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployeeContractDetail);
                    lblWorkPermitApplicationEmployeeContractDetail.SavePermitApplicationEmployeeContractDetail();

                    if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail.Count > 0)
                    {
                        SaveEmployeeCOntractBenefitDetail();
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveEmployeeCOntractBenefitDetail()
        {
            try
            {

                foreach (busWorkPermitApplicationEmployeeContractBenefitDetail lbusWorkPermitApplicationEmployeeContractBenefitDetail in ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail)
                {
                    // ValidateCommonWorkPermitApplicationPreviousEmploymentDetailSave(lbusWorkPermitApplicationPrimaryApplicantQualification, previousEmploymentcount);
                    //ValidateMandatoryFieldsOfWorkPermitApplicationPreviousEmploymentDetailSave(lbusWorkPermitApplicationPrimaryApplicantQualification, previousEmploymentcount);

                    lbusWorkPermitApplicationEmployeeContractBenefitDetail.idoBase.work_permit_application_employee_contract_detail_id = ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationEmployeeContractDetail.idoBase.work_permit_application_employee_contract_detail_id;
                    blWorkPermitApplicationEmployeeContractBenefitDetail lblWorkPermitApplicationEmployeeContractBenefitDetail = new blWorkPermitApplicationEmployeeContractBenefitDetail(lbusWorkPermitApplicationEmployeeContractBenefitDetail);
                    lblWorkPermitApplicationEmployeeContractBenefitDetail.SavePermitApplicationEmployeeContractBenefitDetail();


                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal virtual void SaveWorkPermitPreviousPassportDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.is_any_previous_passports == MasterConstants.YesConst)
                {
                    if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantPreviousPassports != null &&
                        ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantPreviousPassports.idoBase != null &&
                       ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id > 0)
                    {
                        ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantPreviousPassports.idoBase.work_permit_application_primary_applicant_detail_id =
                            ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                        blWorkPermitApplicationPrimaryApplicantPreviousPassports lblWorkPermitApplicationPrimaryApplicantPreviousPassports = new blWorkPermitApplicationPrimaryApplicantPreviousPassports(ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantPreviousPassports);
                        lblWorkPermitApplicationPrimaryApplicantPreviousPassports.SavePermitApplicationPreviouspassportdetail();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailForSucessfullSubmission()
        {
            try
            {
                if (ibusPermitApplication.ibusWorkPermitApplication != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail != null)
                {
                    // Thread SecondThread = null;
                    // SecondThread = new Thread(
                    //new ThreadStart(() => SentEmailtoPrimaryContactforSubmission(ibusPermitApplication.userInfo, ibusPermitApplication)));
                    // SecondThread.IsBackground = true;
                    // SecondThread.Start();
                    SentEmailtoPrimaryContactforSubmission(ibusPermitApplication.userInfo, ibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        //private void SavePermitApplication(busPermitApplication aibusPermitApplication)
        //{
        //    try
        //    {
        //        busPermit lbusPermit = new busPermit();
        //        lbusPermit.idoBase.permit_application_id = aibusPermitApplication.idoBase.permit_application_id;
        //        lbusPermit.idoBase.passport_no = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.passport_number;
        //        lbusPermit.idoBase.permit_category_value = aibusPermitApplication.idoBase.permit_category_value;
        //        lbusPermit.idoBase.nationality_value = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value;
        //        lbusPermit.idoBase.permit_type_value = aibusPermitApplication.idoBase.permit_type_value;
        //        lbusPermit.idoBase.permit_status_value = PermitApplicationConstants.PermitApplication.permit_status_value;

        //        //For IBMS
        //        lbusPermit.idoBase.passport_expiry_date = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.date_of_expiry;
        //        lbusPermit.idoBase.first_name = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names;
        //        lbusPermit.idoBase.last_name = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname;
        //        lbusPermit.idoBase.date_of_birth = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.date_of_birth;
        //        lbusPermit.idoBase.GENDER_VALUE = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.gender_value;
        //        lbusPermit.idoBase.application_type_value = aibusPermitApplication.idoBase.application_type_value;
        //        lbusPermit.idoBase.applicant_type_value = PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value;
        //        lbusPermit.idoBase.source_primary_id = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;

        //        int Period = 0;
        //        string Applying_Period = ApplicationUtility.ApplicationWrapper.GetConfigMetadatavaluebyConfigidandConstantandMetaname(ibusPermitApplication.ibusWorkPermitApplication.idoBase.applying_period_value);

        //        if (!string.IsNullOrWhiteSpace(Applying_Period))
        //        {
        //            Period = Convert.ToInt32(Applying_Period);
        //        }
        //        if (Period <= 0)
        //        {
        //            Period = 1;
        //        }
        //        lbusPermit.idoBase.is_status_updated = MasterConstants.YesConst;
        //        lbusPermit.idoBase.issued_date = DateTime.Now;
        //        lbusPermit.idoBase.valid_from_date = DateTime.Now;
        //        lbusPermit.idoBase.valid_to_date = lbusPermit.idoBase.valid_from_date.Value.AddYears(Period).AddMilliseconds(-1);
        //        new blPermit(lbusPermit).SavePermit();

        //        DependentDetailInserttoPermit(aibusPermitApplication);


        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw ex;
        //    }
        //}

        ////private void DependentDetailInserttoPermit(busPermitApplication aibusPermitApplication)
        ////{
        ////    try
        ////    {
        ////        if (aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
        ////        {
        ////            foreach (var obj in aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
        ////            {
        ////                busPermit lbusPermit = new busPermit();
        ////                lbusPermit.idoBase.permit_application_id = aibusPermitApplication.idoBase.permit_application_id;
        ////                lbusPermit.idoBase.passport_no = obj.idoBase.passport_number;
        ////                lbusPermit.idoBase.permit_category_value = aibusPermitApplication.idoBase.permit_category_value;
        ////                lbusPermit.idoBase.nationality_value = obj.idoBase.country_of_passport_value;
        ////                lbusPermit.idoBase.permit_type_value = aibusPermitApplication.idoBase.permit_type_value;
        ////                lbusPermit.idoBase.permit_status_value = PermitApplicationConstants.PermitApplication.permit_status_value;


        ////                //For IBMS
        ////                lbusPermit.idoBase.passport_expiry_date = obj.idoBase.date_of_expiry;
        ////                lbusPermit.idoBase.first_name = obj.idoBase.given_names;
        ////                lbusPermit.idoBase.last_name = obj.idoBase.surname;
        ////                lbusPermit.idoBase.date_of_birth = obj.idoBase.date_of_birth;
        ////                lbusPermit.idoBase.GENDER_VALUE = obj.idoBase.gender_value;

        ////                lbusPermit.idoBase.application_type_value = aibusPermitApplication.idoBase.application_type_value;
        ////                lbusPermit.idoBase.applicant_type_value = PermitApplicationConstants.PermitApplication.document_for_dependent_value;
        ////                lbusPermit.idoBase.source_primary_id = obj.idoBase.work_permit_application_primary_applicant_dependents_detail_id;

        ////                int Period = 0;
        ////                string Applying_Period = ApplicationUtility.ApplicationWrapper.GetConfigMetadatavaluebyConfigidandConstantandMetaname(ibusPermitApplication.ibusWorkPermitApplication.idoBase.applying_period_value);

        ////                if (!string.IsNullOrWhiteSpace(Applying_Period))
        ////                {
        ////                    Period = Convert.ToInt32(Applying_Period);
        ////                }
        ////                if (Period <= 0)
        ////                {
        ////                    Period = 1;
        ////                }
        ////                lbusPermit.idoBase.is_status_updated = MasterConstants.YesConst;
        ////                lbusPermit.idoBase.issued_date = DateTime.Now;
        ////                lbusPermit.idoBase.valid_from_date = DateTime.Now;
        ////                lbusPermit.idoBase.valid_to_date = lbusPermit.idoBase.valid_from_date.Value.AddYears(Period).AddMilliseconds(-1);

        ////                new blPermit(lbusPermit).SavePermit();
        ////            }
        ////        }
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        throw ex;
        ////    }
        ////}

        private void SentEmailtoPrimaryContactforSubmission(UserInfo userInfo, busPermitApplication aibusPermitApplication)
        {
            try
            {
                //SavePermitApplication(aibusPermitApplication);
                string PrimaryContactMail = "";
                string ContactName = "";
                string ccmailids = string.Empty;

                busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                busEmployer lbusEmployer = new busEmployer();
                busAgent lbusAgent = new busAgent();

                if (aibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    lbusEmployerContacts = new busEmployerContacts()
                    {
                        idoBase = new cdoEmployerContacts()
                        {
                            employer_contact_id = aibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blEmployerContacts(lbusEmployerContacts).Refresh();

                    lbusEmployer = new busEmployer()
                    {
                        idoBase = new cdoEmployer()
                        {
                            employer_id = lbusEmployerContacts.idoBase.employer_id
                        }
                    };

                    new blEmployer(lbusEmployer).Refresh();

                   ccmailids = string.Concat(lbusEmployer.idoBase.email_id,
                               string.IsNullOrEmpty(aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.email_id) ? "" : "," + aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.email_id);

                    PrimaryContactMail = lbusEmployerContacts.idoBase.verified_email_id;
                    ContactName= lbusEmployerContacts.idoBase.contact_first_name + " " + lbusEmployerContacts.idoBase.contact_sur_name;
                }
                else if (aibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                {
                    busAgentContact lbusAgentContact = new busAgentContact()
                    {
                        idoBase = new cdoAgentContact()
                        {
                            agent_contact_id = aibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    if (lbusAgentContact != null)
                    {
                        new blAgentContact(lbusAgentContact).Refresh();
                    }

                    lbusEmployer = new busEmployer()
                    {
                        idoBase = new cdoEmployer()
                        {
                            employer_id = aibusPermitApplication.idoBase.applied_for_employer_id
                        }
                    };

                    new blEmployer(lbusEmployer).Refresh();

                    ccmailids = string.Concat(lbusEmployer.idoBase.email_id,
                                 string.IsNullOrEmpty(aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.email_id) ? "" : "," + aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.email_id);


                    PrimaryContactMail = lbusAgentContact.idoBase.verified_email_id;
                    ContactName = lbusAgentContact.idoBase.contact_first_name+" "+ lbusAgentContact.idoBase.contact_sur_name;

                }


                if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null && !string.IsNullOrWhiteSpace(PrimaryContactMail))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail(aibusPermitApplication, lbusEmployerContacts, ContactName);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.Employer_PermitApplicationsumbited, userInfo, null, ccmailids);
                    InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, aibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }


        private List<string> GetParametersForApplicationSumbissionEmail(busPermitApplication aibusPermitApplication, busEmployerContacts lbusEmployerContacts, string contactName)
        {
            List<string> lststring = new List<string>();
            try
            {
                DataTable lttdtTable = LoadEmployerDetails(ibusPermitApplication.idoBase.applied_for_employer_id);

                string employername = "";
                string employerRefno = "";
                if (lttdtTable != null && lttdtTable.Rows != null && lttdtTable.Rows.Count > 0)
                {
                    if (lttdtTable.Rows[0]["ORGANIZATION_NAME"] != DBNull.Value)
                    {
                        employername = lttdtTable.Rows[0]["ORGANIZATION_NAME"].ToString();
                    }

                    if (lttdtTable.Rows[0]["EMPLOYER_NO"] != DBNull.Value)
                    {
                        employerRefno = lttdtTable.Rows[0]["EMPLOYER_NO"].ToString();
                    }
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
                string dependentCount = "0";

                if (aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null &&
                    aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    dependentCount = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count().ToString();
                }

                string dependentnames = string.Empty;

                if (aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null &&
                   aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    foreach (var obj in aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
                    {
                        // Concatenate each dependent's name, with a space between the first and last name
                        string fullName = string.Concat(obj.idoBase.given_names, " ", obj.idoBase.surname);

                        // Append the full name to the dependentnames string with a separator (e.g., comma and space)
                        if (!string.IsNullOrEmpty(dependentnames))
                        {
                            dependentnames += ", "; // Add a comma and space if there are already names in the string
                        }

                        dependentnames += fullName;
                    }

                }

                lststring.Add(permitType);
                string fullname = aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                    aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(contactName);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                lststring.Add(employername);
                lststring.Add(employerRefno);
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(aibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);
                lststring.Add(dependentCount);
                lststring.Add(dependentnames);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return lststring;
        }

        private DataTable LoadEmployerDetails(long applied_for_employer_id)
        {
            DataTable ltable = new DataTable();

            try
            {
                if (applied_for_employer_id > 0)
                {
                    string query = @"select em.ORGANIZATION_NAME,em.EMPLOYER_NO,ca.VERIFIED_EMAIL_ID from APP_EMPLOYER_CONTACTS ca with(nolock)
                    join APP_EMPLOYER em with(nolock) on em.EMPLOYER_ID = ca.EMPLOYER_ID
                    where em.EMPLOYER_ID = @EMPLOYER_ID and ca.CONTACT_TYPE_VALUE = 'ADMIN' and ca.VERIFIED_EMAIL_ID is not null";

                    ltable = dlBase.Select(query, new string[] { "@EMPLOYER_ID" }, new object[] { applied_for_employer_id });
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return ltable;

        }

        public void InsertPermitApplicationEmailHistory(cdoCommunicationTracking abusWorkflowElementStepEmailHistory, busPermitApplication aibusPermitApplication)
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

        public entListString LoadRejectionReason(long Permit_Application_ID)
        {
            entListString lentListString = new entListString();
            List<busPermitApplicationRecommendation> lstbusPermitApplicationRecommendation = new List<busPermitApplicationRecommendation>();
            try
            {
                if (Permit_Application_ID > 0)
                {
                    lstbusPermitApplicationRecommendation = LoadRecomandationBYPermitApplicationID(Permit_Application_ID);

                    if (lstbusPermitApplicationRecommendation != null && lstbusPermitApplicationRecommendation.Count > 0)
                    {
                        //busPermitApplicationRecommendation lbusPermitApplicationRecommendation = lstbusPermitApplicationRecommendation[0];

                        busPermitApplicationRecommendation lbusPermitApplicationRecommendation = dlBase.Select<busPermitApplicationRecommendation>(
                                  new string[] { "PERMIT_APPLICATION_ID", "RECOMMENDATION_VALUE", "RECOMMENDED_FOR_VALUE" }, new string[] { "=", "=", "=" },
                                  new object[] { Permit_Application_ID, PermitApplicationConstants.PermitApplication.rejected_recommendation_value, PermitApplicationConstants.PermitApplication.rejected_recommended_for_value }).FirstOrDefault();


                        if (lbusPermitApplicationRecommendation != null && lbusPermitApplicationRecommendation.idoBase != null)
                        {
                            List<busPermitApplicationRecommendationRejectReason> lstbusPermitApplicationRecommendationRejectReason = new List<busPermitApplicationRecommendationRejectReason>();

                            List<cdoPermitApplicationRecommendationRejectReason> lstcdoPermitApplicationRecommendationRejectReason = new List<cdoPermitApplicationRecommendationRejectReason>();

                            lstcdoPermitApplicationRecommendationRejectReason = dlBase.Select<cdoPermitApplicationRecommendationRejectReason>(new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID" }, new string[] { "=" }, new object[] { lbusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id }).ToList();

                            if (lstcdoPermitApplicationRecommendationRejectReason != null && lstcdoPermitApplicationRecommendationRejectReason.Count > 0)
                            {
                                //entListString lstentListString=new entListString();
                                foreach (cdoPermitApplicationRecommendationRejectReason lcdoPermitApplicationRecommendationRejectReason in lstcdoPermitApplicationRecommendationRejectReason)
                                {
                                    string reject_reason_single = string.Empty;
                                    if (lcdoPermitApplicationRecommendationRejectReason.is_checked == MasterConstants.YesConst)
                                    {
                                        if (lcdoPermitApplicationRecommendationRejectReason.reason_value != PermitApplicationConstants.PermitApplication.other_reject_reason_value && lcdoPermitApplicationRecommendationRejectReason.reason_value != PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                                        {
                                            reject_reason_single = lcdoPermitApplicationRecommendationRejectReason.reason_description;
                                        }
                                        else if (lcdoPermitApplicationRecommendationRejectReason.reason_value == PermitApplicationConstants.PermitApplication.other_reject_reason_value)
                                        {
                                            reject_reason_single = lcdoPermitApplicationRecommendationRejectReason.other_reason ?? string.Empty;
                                        }
                                        else if (lcdoPermitApplicationRecommendationRejectReason.reason_value == PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                                        {
                                            if (!string.IsNullOrWhiteSpace(lcdoPermitApplicationRecommendationRejectReason.reason_description))
                                            {
                                                // Replace first <span></span> with section_suffix_1
                                                string firstReplacement = ReplaceFirstOccurrence(lcdoPermitApplicationRecommendationRejectReason.reason_description, "<span></span>", lcdoPermitApplicationRecommendationRejectReason.section_suffix_1);

                                                // Replace second <span></span> with section_suffix_2
                                                reject_reason_single = ReplaceFirstOccurrence(firstReplacement, "<span></span>", lcdoPermitApplicationRecommendationRejectReason.section_suffix_2);


                                                //reject_reason_single = lcdoPermitApplicationRecommendationRejectReason.reason_description.Replace("<span></span>", lcdoPermitApplicationRecommendationRejectReason.section_suffix_1);
                                                //reject_reason_single = reject_reason_single.Replace("<span></span>", lcdoPermitApplicationRecommendationRejectReason.section_suffix_2);
                                            }
                                        }
                                        lentListString.Data.Add(reject_reason_single);
                                    }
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
            return lentListString;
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

        internal virtual void ValidatePassportnumberhavependingApplication()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();


                DataSet ldt = dlBase.SelectSP("APP_SP_VALIDATE_PENDING_APPLICATION_for_PASSPORTNUMBER",
                new string[] { "@PASSPORT_NUMBER", "@NATIONALITY_VALUE", "@WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                new object[] {ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value,
                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id});

                if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[0] != null)
                {
                    busPermitApplication lbusPermitApplication = GetList<busPermitApplication>(ldt.Tables[0]).FirstOrDefault();

                    if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3524), errorMsgType = messageType.Error };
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






        public busPermitApplicationRecommendation ViewCustomerResponses()
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                List<busPermitApplicationRecommendationCustomerResponse> lstbusPermitApplicationRecommendationCustomerResponse = new List<busPermitApplicationRecommendationCustomerResponse>();

                List<busPermitApplicationRecommendationCustomerResponseDocument> lstbusPermitApplicationRecommendationCustomerResponseDocument = new List<busPermitApplicationRecommendationCustomerResponseDocument>();

                List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();

                DataSet ldt = dlBase.SelectSP("APP_SP_LOAD_CUSTOMER_RESPONSE_FOR_WORK_PERMT_APPLICATION",
                    new string[] { "@PERMIT_APPLICATION_ID" },
                    new object[] { ibusPermitApplication.idoBase.permit_application_id });

                if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[0] != null && ldt.Tables[0].Rows.Count > 0)
                {
                    lbusPermitApplicationRecommendation = GetList<busPermitApplicationRecommendation>(ldt.Tables[0]).FirstOrDefault();

                    if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[1] != null && ldt.Tables[1].Rows.Count > 0)
                    {
                        lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold = GetList<busPermitApplicationRecommendationOnhold>(ldt.Tables[1]).ToList();

                        if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[2] != null && ldt.Tables[2].Rows.Count > 0)
                        {
                            lstbusPermitApplicationRecommendationCustomerResponse = GetList<busPermitApplicationRecommendationCustomerResponse>(ldt.Tables[2]).ToList();

                            if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[3] != null && ldt.Tables[3].Rows.Count > 0)
                            {
                                lstbusPermitApplicationRecommendationCustomerResponseDocument = GetList<busPermitApplicationRecommendationCustomerResponseDocument>(ldt.Tables[3]).ToList();
                            }
                            if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[4] != null && ldt.Tables[4].Rows.Count > 0)
                            {
                                lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = GetList<busPermitApplicationRecommendationCustomerResponseDocumentDetail>(ldt.Tables[4]).ToList();
                            }

                            if (lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold != null && lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Count > 0)
                            {
                                foreach (var onhold in lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold)
                                {

                                    if (lstbusPermitApplicationRecommendationCustomerResponse == null)
                                        continue;

                                    if (onhold.ibusPermitApplicationRecommendationCustomerResponse == null)
                                        onhold.ibusPermitApplicationRecommendationCustomerResponse = new busPermitApplicationRecommendationCustomerResponse();

                                    onhold.ibusPermitApplicationRecommendationCustomerResponse = lstbusPermitApplicationRecommendationCustomerResponse
                                                     .Where(x => x.idoBase.permit_application_recommendation_onhold_id == onhold.idoBase.permit_application_recommendation_onhold_id).FirstOrDefault();


                                    if (onhold.ibusPermitApplicationRecommendationCustomerResponse != null && onhold.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id > 0)
                                    {
                                        if (lstbusPermitApplicationRecommendationCustomerResponseDocument == null)
                                            continue;

                                        if (onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument == null)
                                            onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument = new busPermitApplicationRecommendationCustomerResponseDocument();

                                        onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument = lstbusPermitApplicationRecommendationCustomerResponseDocument
                                                                                             .Where(x => x.idoBase.permit_application_recommendation_customer_response_id == onhold.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id).FirstOrDefault();

                                        if (onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument != null && onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id > 0)
                                        {

                                            if (lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail == null)
                                                continue;

                                            if (onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail == null)
                                                onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();

                                            onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail
                                                                                                     .Where(x => x.idoBase.permit_application_recommendation_customer_response_document_id == onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id).ToList();

                                            if (onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0)
                                            {
                                                foreach (var docdetail in onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
                                                {
                                                    if (docdetail.idoBase.document_file_id > 0)
                                                    {
                                                        if (docdetail.ientDocumentFile == null)
                                                            docdetail.ientDocumentFile = new Master.Entity.entDocumentFile();

                                                        docdetail.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(docdetail.idoBase.document_file_id);
                                                        docdetail.ientDocumentFile.FileContent = string.Empty;
                                                    }

                                                }

                                            }
                                        }
                                    }

                                }
                            }
                        }
                    }
                    if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[5] != null && ldt.Tables[5].Rows.Count > 0)
                    {
                        lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove = GetList<busPermitApplicationRecommendationConditionalApprove>(ldt.Tables[5]).ToList();

                        if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[6] != null && ldt.Tables[6].Rows.Count > 0)
                        {
                            lstbusPermitApplicationRecommendationCustomerResponse = GetList<busPermitApplicationRecommendationCustomerResponse>(ldt.Tables[6]).ToList();

                            if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[7] != null && ldt.Tables[7].Rows.Count > 0)
                            {
                                lstbusPermitApplicationRecommendationCustomerResponseDocument = GetList<busPermitApplicationRecommendationCustomerResponseDocument>(ldt.Tables[7]).ToList();
                            }
                            if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[8] != null && ldt.Tables[8].Rows.Count > 0)
                            {
                                lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = GetList<busPermitApplicationRecommendationCustomerResponseDocumentDetail>(ldt.Tables[8]).ToList();
                            }

                            if (lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove != null && lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Count > 0)
                            {
                                foreach (var conditionalapproval in lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove)
                                {

                                    if (lstbusPermitApplicationRecommendationCustomerResponse == null)
                                        continue;

                                    if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse == null)
                                        conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse = new busPermitApplicationRecommendationCustomerResponse();

                                    conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse = lstbusPermitApplicationRecommendationCustomerResponse
                                                     .Where(x => x.idoBase.permit_application_recommendation_conditional_approve_id == conditionalapproval.idoBase.permit_application_recommendation_conditional_approve_id).FirstOrDefault();


                                    if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse != null && conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id > 0)
                                    {
                                        if (lstbusPermitApplicationRecommendationCustomerResponseDocument == null)
                                            continue;

                                        if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument == null)
                                            conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument = new busPermitApplicationRecommendationCustomerResponseDocument();

                                        conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument = lstbusPermitApplicationRecommendationCustomerResponseDocument
                                                                                             .Where(x => x.idoBase.permit_application_recommendation_customer_response_id == conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id).FirstOrDefault();

                                        if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument != null && conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id > 0)
                                        {

                                            if (lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail == null)
                                                continue;

                                            if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail == null)
                                                conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();

                                            conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail
                                                                                                     .Where(x => x.idoBase.permit_application_recommendation_customer_response_document_id == conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id).ToList();

                                            if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0)
                                            {
                                                foreach (var docdetail in conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
                                                {
                                                    if (docdetail.idoBase.document_file_id > 0)
                                                    {
                                                        if (docdetail.ientDocumentFile == null)
                                                            docdetail.ientDocumentFile = new Master.Entity.entDocumentFile();

                                                        docdetail.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(docdetail.idoBase.document_file_id);
                                                        docdetail.ientDocumentFile.FileContent = string.Empty;
                                                    }

                                                }

                                            }
                                        }
                                    }

                                }
                            }


                        }
                    }

                    if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[9] != null && ldt.Tables[9].Rows.Count > 0)
                    {
                        lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule = GetList<busPermitApplicationRecommendationInterviewSchedule>(ldt.Tables[9]).ToList();
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplicationRecommendation;
        }



        public List<busWorkPermitApplicationEmployeeContractBenefitDetail> LoadEmployeeContractBenefitDetail()
        {
            List<busWorkPermitApplicationEmployeeContractBenefitDetail> lstbusWorkPermitApplicationEmployeeContractBenefitDetail = new List<busWorkPermitApplicationEmployeeContractBenefitDetail>();
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.allowance_id);

                if (lentconfigValueList != null)
                {
                    foreach (var configvalue in lentconfigValueList.IlistConfigValue)
                    {
                        busWorkPermitApplicationEmployeeContractBenefitDetail lbusWorkPermitApplicationEmployeeContractBenefitDetail = new busWorkPermitApplicationEmployeeContractBenefitDetail();

                        lbusWorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_id = configvalue.ConfigId;
                        lbusWorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_value = configvalue.ConfigConstant;
                        lbusWorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_description = configvalue.ConfigConstDescription;

                        lstbusWorkPermitApplicationEmployeeContractBenefitDetail.Add(lbusWorkPermitApplicationEmployeeContractBenefitDetail);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusWorkPermitApplicationEmployeeContractBenefitDetail;
        }

        #region AdditinalInfo Document
        public void SaveAdditionalInfoandDocument()
        {
            try
            {
                blWorkPermitApplicationInformation lblWorkPermitApplicationInformation = new blWorkPermitApplicationInformation(ibusPermitApplication.ibusWorkPermitApplication);
                lblWorkPermitApplicationInformation.SaveWorkPermitApplication();

                if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments != null && ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase != null)
                {
                    SetDocumentForValue();
                    SetDocumentTypeValue();
                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id;
                    ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_id = ibusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id;
                    blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments);
                    lblWorkPermitApplicationDocuments.SaveWorkPermitApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SetDocumentTypeValue()
        {
            try
            {
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SetDocumentForValue()
        {
            try
            {
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_work_value;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Declaration Document

        public void SaveDeclarationDocument(busWorkPermitApplicationDocuments abusWorkPermitApplicationDocuments)
        {
            try
            {
                if (abusWorkPermitApplicationDocuments != null && abusWorkPermitApplicationDocuments != null)
                {
                    SetDeclarationDocumentTypeValue(abusWorkPermitApplicationDocuments);
                    SetDeclarationDocumentForValue(abusWorkPermitApplicationDocuments);
                    abusWorkPermitApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;

                    blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(abusWorkPermitApplicationDocuments);
                    lblWorkPermitApplicationDocuments.SaveWorkPermitApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SetDeclarationDocumentTypeValue(busWorkPermitApplicationDocuments abusWorkPermitApplicationDocuments)
        {
            try
            {
                abusWorkPermitApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                abusWorkPermitApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_declaration_document;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SetDeclarationDocumentForValue(busWorkPermitApplicationDocuments abusWorkPermitApplicationDocuments)
        {
            try
            {
                abusWorkPermitApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                abusWorkPermitApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_declaration;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Conditional Approval

        public busPermitApplicationRecommendation LoadReasonForConditionalApproval()
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    List<busPermitApplicationRecommendation> lstbusPermitApplicationRecommendation = LoadRecomandationBYPermitApplicationID(ibusPermitApplication.idoBase.permit_application_id).OrderByDescending(x => x.idoBase.permit_application_recommendation_id).ToList();

                    if (lstbusPermitApplicationRecommendation != null && lstbusPermitApplicationRecommendation.Count > 0)
                    {
                        //Conditional Approval
                        lbusPermitApplicationRecommendation = lstbusPermitApplicationRecommendation.Where(x => x.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value).FirstOrDefault();
                    }
                    if (lbusPermitApplicationRecommendation != null && lbusPermitApplicationRecommendation.idoBase != null && lbusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id > 0)
                    {
                        lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove = dlBase.Select<busPermitApplicationRecommendationConditionalApprove>(
                                new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID", "IS_RESPONDED" }, new string[] { "=", "=" },
                                new object[] { lbusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id, MasterConstants.NoConst }).ToList();
                    }
                    else
                    {
                        lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplicationRecommendation;
        }

        public busPermitApplicationRecommendation ViewCustomerResponsesForConditionalApproval()
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            
            try
            {
                //Conditional Approval
                List<busPermitApplicationRecommendationCustomerResponse> lstbusPermitApplicationRecommendationCustomerResponse = new List<busPermitApplicationRecommendationCustomerResponse>();
                List<busPermitApplicationRecommendationCustomerResponseDocument> lstbusPermitApplicationRecommendationCustomerResponseDocument = new List<busPermitApplicationRecommendationCustomerResponseDocument>();
                List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();


                //Onhold
                List<busPermitApplicationRecommendationCustomerResponse> lstbusPermitApplicationRecommendationCustomerResponseOnhold = new List<busPermitApplicationRecommendationCustomerResponse>();
                List<busPermitApplicationRecommendationCustomerResponseDocument> lstbusPermitApplicationRecommendationCustomerResponseDocumentOnhold = new List<busPermitApplicationRecommendationCustomerResponseDocument>();
                List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailOnhld = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();

                DataSet ldt = dlBase.SelectSP("APP_SP_LOAD_CUSTOMER_RESPONSE_FOR_CONDITIONAL_APPROVAL",
                    new string[] { "@PERMIT_APPLICATION_ID" },
                    new object[] { ibusPermitApplication.idoBase.permit_application_id });

                if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[0] != null && ldt.Tables[0].Rows.Count > 0)
                {
                    lbusPermitApplicationRecommendation = GetList<busPermitApplicationRecommendation>(ldt.Tables[0]).FirstOrDefault();

                    if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[1] != null && ldt.Tables[1].Rows.Count > 0)
                    {
                        lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove = GetList<busPermitApplicationRecommendationConditionalApprove>(ldt.Tables[1]).ToList();

                        if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[2] != null && ldt.Tables[2].Rows.Count > 0)
                        {
                            lstbusPermitApplicationRecommendationCustomerResponse = GetList<busPermitApplicationRecommendationCustomerResponse>(ldt.Tables[2]).ToList();

                            if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[3] != null && ldt.Tables[3].Rows.Count > 0)
                            {
                                lstbusPermitApplicationRecommendationCustomerResponseDocument = GetList<busPermitApplicationRecommendationCustomerResponseDocument>(ldt.Tables[3]).ToList();
                            }
                            if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[4] != null && ldt.Tables[4].Rows.Count > 0)
                            {
                                lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = GetList<busPermitApplicationRecommendationCustomerResponseDocumentDetail>(ldt.Tables[4]).ToList();
                            }

                            if (lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove != null && lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Count > 0)
                            {
                                foreach (var conditionalapproval in lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove)
                                {

                                    if (lstbusPermitApplicationRecommendationCustomerResponse == null)
                                        continue;

                                    if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse == null)
                                        conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse = new busPermitApplicationRecommendationCustomerResponse();

                                    conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse = lstbusPermitApplicationRecommendationCustomerResponse
                                                     .Where(x => x.idoBase.permit_application_recommendation_conditional_approve_id == conditionalapproval.idoBase.permit_application_recommendation_conditional_approve_id).FirstOrDefault();


                                    if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse != null && conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id > 0)
                                    {
                                        if (lstbusPermitApplicationRecommendationCustomerResponseDocument == null)
                                            continue;

                                        if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument == null)
                                            conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument = new busPermitApplicationRecommendationCustomerResponseDocument();

                                        conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument = lstbusPermitApplicationRecommendationCustomerResponseDocument
                                                                                             .Where(x => x.idoBase.permit_application_recommendation_customer_response_id == conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id).FirstOrDefault();

                                        if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument != null && conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id > 0)
                                        {

                                            if (lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail == null)
                                                continue;

                                            if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail == null)
                                                conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();

                                            conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail
                                                                                                     .Where(x => x.idoBase.permit_application_recommendation_customer_response_document_id == conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id).ToList();

                                            if (conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0)
                                            {
                                                foreach (var docdetail in conditionalapproval.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
                                                {
                                                    if (docdetail.idoBase.document_file_id > 0)
                                                    {
                                                        if (docdetail.ientDocumentFile == null)
                                                            docdetail.ientDocumentFile = new Master.Entity.entDocumentFile();

                                                        docdetail.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(docdetail.idoBase.document_file_id);
                                                        docdetail.ientDocumentFile.FileContent = string.Empty;
                                                    }

                                                }

                                            }
                                        }
                                    }

                                }
                            }

                            
                        }
                    }

                }


                if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[0] != null && ldt.Tables[0].Rows.Count > 0)
                {
                    if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[5] != null && ldt.Tables[5].Rows.Count > 0)
                    {
                        lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold = GetList<busPermitApplicationRecommendationOnhold>(ldt.Tables[5]).ToList();

                        if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[6] != null && ldt.Tables[6].Rows.Count > 0)
                        {
                            lstbusPermitApplicationRecommendationCustomerResponseOnhold = GetList<busPermitApplicationRecommendationCustomerResponse>(ldt.Tables[6]).ToList();

                            if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[7] != null && ldt.Tables[7].Rows.Count > 0)
                            {
                                lstbusPermitApplicationRecommendationCustomerResponseDocumentOnhold = GetList<busPermitApplicationRecommendationCustomerResponseDocument>(ldt.Tables[7]).ToList();
                            }
                            if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[8] != null && ldt.Tables[8].Rows.Count > 0)
                            {
                                lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailOnhld = GetList<busPermitApplicationRecommendationCustomerResponseDocumentDetail>(ldt.Tables[8]).ToList();
                            }
                            
                            if (lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold != null && lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Count > 0)
                            {
                                foreach (var onhold in lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold)
                                {

                                    if (lstbusPermitApplicationRecommendationCustomerResponseOnhold == null)
                                        continue;

                                    if (onhold.ibusPermitApplicationRecommendationCustomerResponse == null)
                                        onhold.ibusPermitApplicationRecommendationCustomerResponse = new busPermitApplicationRecommendationCustomerResponse();

                                    onhold.ibusPermitApplicationRecommendationCustomerResponse = lstbusPermitApplicationRecommendationCustomerResponseOnhold
                                                     .Where(x => x.idoBase.permit_application_recommendation_onhold_id == onhold.idoBase.permit_application_recommendation_onhold_id).FirstOrDefault();


                                    if (onhold.ibusPermitApplicationRecommendationCustomerResponse != null && onhold.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id > 0)
                                    {
                                        if (lstbusPermitApplicationRecommendationCustomerResponseDocumentOnhold == null)
                                            continue;

                                        if (onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument == null)
                                            onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument = new busPermitApplicationRecommendationCustomerResponseDocument();

                                        onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument = lstbusPermitApplicationRecommendationCustomerResponseDocumentOnhold
                                                                                             .Where(x => x.idoBase.permit_application_recommendation_customer_response_id == onhold.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id).FirstOrDefault();

                                        if (onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument != null && onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id > 0)
                                        {

                                            if (lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailOnhld == null)
                                                continue;

                                            if (onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail == null)
                                                onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();

                                            onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailOnhld
                                                                                                     .Where(x => x.idoBase.permit_application_recommendation_customer_response_document_id == onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id).ToList();

                                            if (onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0)
                                            {
                                                foreach (var docdetail in onhold.ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
                                                {
                                                    if (docdetail.idoBase.document_file_id > 0)
                                                    {
                                                        if (docdetail.ientDocumentFile == null)
                                                            docdetail.ientDocumentFile = new Master.Entity.entDocumentFile();

                                                        docdetail.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(docdetail.idoBase.document_file_id);
                                                        docdetail.ientDocumentFile.FileContent = string.Empty;
                                                    }

                                                }

                                            }
                                        }
                                    }

                                }
                            }
                        }
                    }

                }

                if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[9] != null && ldt.Tables[9].Rows.Count > 0)
                {
                    lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule = GetList<busPermitApplicationRecommendationInterviewSchedule>(ldt.Tables[9]).ToList();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplicationRecommendation;
        }

        #endregion


        public busPermitApplicationRecommendation LoadInterviewScheduleDetails()
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    List<busPermitApplicationRecommendation> lstbusPermitApplicationRecommendation = LoadRecomandationBYPermitApplicationID(ibusPermitApplication.idoBase.permit_application_id).OrderByDescending(x => x.idoBase.permit_application_recommendation_id).ToList();

                    if (lstbusPermitApplicationRecommendation != null && lstbusPermitApplicationRecommendation.Count > 0)
                    {
                        //Onhold
                        lbusPermitApplicationRecommendation = lstbusPermitApplicationRecommendation.Where(x => x.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.Schedule_Interview).FirstOrDefault();

                        ////Conditional Approval
                        //lbusPermitApplicationRecommendation = lstbusPermitApplicationRecommendation.Where(x => x.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value).FirstOrDefault();
                    }
                    if (lbusPermitApplicationRecommendation != null && lbusPermitApplicationRecommendation.idoBase != null && lbusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id > 0)
                    {
                        lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule = dlBase.Select<busPermitApplicationRecommendationInterviewSchedule>(
        new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID", "IS_RESPONDED" }, new string[] { "=", "=" },
        new object[] { lbusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id, MasterConstants.NoConst }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplicationRecommendation;
        }

       
    }
}
