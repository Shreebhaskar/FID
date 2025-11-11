using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAppealApplication : blBase
    {
        public blAppealApplication(busAppealApplication abusAppealApplication) : base(abusAppealApplication)
        {
            ibusAppealApplication = abusAppealApplication;
            iDLBase = new dlBase(abusAppealApplication.idoBase);
        }

        [DataMember]
        public busAppealApplication ibusAppealApplication { get; private set; }

        public void CreateNewAppealApplication()
        {
            try
            {
                if (ibusAppealApplication != null && ibusAppealApplication.ibusPermitApplication != null)
                {

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void LoadAllRejectedDocumentsFromRejectLetter()
        {
            try
            {
                if (ibusAppealApplication.ibusPermitApplication != null)
                {
                    if (ibusAppealApplication.ibusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        busWorkPermitApplication lbusWorkPermitApplication = new busWorkPermitApplication();
                        blWorkPermitApplicationInformation lblWorkPermitApplication = new blWorkPermitApplicationInformation(lbusWorkPermitApplication);

                        lblWorkPermitApplication.Open();

                        List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();
                        lstbusWorkPermitApplicationDocuments = LoadAllRejectedDocuments(lbusWorkPermitApplication);

                        if (lstbusWorkPermitApplicationDocuments == null ||
               lstbusWorkPermitApplicationDocuments.Count > 0)
                        {
                            foreach (var obj in lstbusWorkPermitApplicationDocuments)
                            {
                                string istrValue = MasterConstants.NoConst;
                                busAppealApplicationDocuments lbusAppealApplicationDocuments = new busAppealApplicationDocuments();
                                lbusAppealApplicationDocuments.userInfo = ibusAppealApplication.userInfo;
                                lbusAppealApplicationDocuments.idoBase.appeal_application_id = ibusAppealApplication.idoBase.appeal_application_id;
                                lbusAppealApplicationDocuments.idoBase.document_type_id = obj.idoBase.document_type_id;
                                lbusAppealApplicationDocuments.idoBase.document_type_value = obj.idoBase.document_type_value;
                                lbusAppealApplicationDocuments.idoBase.document_for_value = obj.idoBase.document_for_value;
                                lbusAppealApplicationDocuments.idoBase.document_type_description = obj.idoBase.document_type_description;
                                lbusAppealApplicationDocuments.idoBase.is_mandatory = istrValue;

                                blAppealApplicationDocuments lblAppealApplicationDocuments = new blAppealApplicationDocuments(lbusAppealApplicationDocuments);
                                //lblMemberApplicationDocuments.iDLBase.UpdateConfigValueDescription();

                                if (ibusAppealApplication.ilstbusAppealApplicationDocuments == null)
                                    ibusAppealApplication.ilstbusAppealApplicationDocuments = new List<busAppealApplicationDocuments>();
                                ibusAppealApplication.ilstbusAppealApplicationDocuments.Add(lbusAppealApplicationDocuments);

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

        private List<busWorkPermitApplicationDocuments> LoadAllRejectedDocuments(busWorkPermitApplication abusWorkPermitApplication)
        {
            List<busWorkPermitApplicationDocuments> lstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();
            try
            {
                if (abusWorkPermitApplication != null && abusWorkPermitApplication.idoBase != null && abusWorkPermitApplication.idoBase.work_permit_application_id > 0)
                {
                    lstbusWorkPermitApplicationDocuments = dlBase.Select<busWorkPermitApplicationDocuments>(new string[] { "WORK_PERMIT_APPLICATION_ID" }, new string[] { "=" },
                    new object[] { abusWorkPermitApplication.idoBase.work_permit_application_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusWorkPermitApplicationDocuments;
        }

        public void SetDefaultValuesForAppealApplication()
        {
            try
            {
                if (ibusAppealApplication != null)
                {
                    ibusAppealApplication.idoBase.created_date = DateTime.Now;
                    Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void LoadAppealApplication()
        {
            try
            {
                Open();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void SumbitandAppealApplication()
        {
            try
            {
                string DMSFOlderId = "";

                ibusAppealApplication.idoBase.application_status_value = AppealApplicationConstants.AppealApplicationStatus.Pending_Verification;
                ibusAppealApplication.idoBase.applied_date = DateTime.Now;
                Save();

                if (ibusAppealApplication.idoBase.appeal_application_id > 0)
                {
                    if (ibusAppealApplication.ilstbusAppealApplicationDocuments != null && ibusAppealApplication.ilstbusAppealApplicationDocuments.Count>0)
                    {
                        foreach(var obj in ibusAppealApplication.ilstbusAppealApplicationDocuments)
                        {
                            busAppealApplicationDocuments lbusAppealApplicationDocuments=new busAppealApplicationDocuments();
                            lbusAppealApplicationDocuments = obj;
                            blAppealApplicationDocuments lblAppealApplicationDocuments = new blAppealApplicationDocuments(lbusAppealApplicationDocuments);
                            lblAppealApplicationDocuments.UploadDocument();
                        }
                    }
                    InitiateWorkflow();
                    //SendEmailToEmployerInThread();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void InitiateWorkflow()
        {
            try
            {
                if (ibusAppealApplication.idoBase.work_flow_id == 0)
                {
                    busWorkflow lbusWorkflow = new busWorkflow();
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                    lbusWorkflowParams.workflow_template_guid = AdminWrapper.GetMetadataValueBasedOnMetadataName(EmployerRegistrationConstants.Workflow_Configuration.Config_Id, EmployerRegistrationConstants.Workflow_Configuration.Constant, EmployerRegistrationConstants.Workflow_Configuration.Workflow_Template_MetadataName);
                    //lbusWorkflowParams.workflow_template_guid = "1dbaf218-deef-49a9-a018-246814d54a51";
                    lbusWorkflowParams.source_ref_value = EmployerRegistrationConstants.Workflow_Configuration.Constant;
                    lbusWorkflowParams.source_ref_id = EmployerRegistrationConstants.Workflow_Configuration.Config_Id;
                    lbusWorkflowParams.source_primary_key = ibusAppealApplication.idoBase.appeal_application_id;
                    lbusWorkflowParams.source_ref_no = ibusAppealApplication.idoBase.appeal_application_ref_no;
                    lbusWorkflowParams.assignToInitiator = false;
                    lbusWorkflowParams.assignByWorkLoad = true;
                    ibusAppealApplication.ibusWorkflow = lblWorkflow.InitiateWorkflow(lbusWorkflowParams);
                    ibusAppealApplication.idoBase.work_flow_id = lbusWorkflow.idoBase.workflow_id;
                    new blBase(ibusAppealApplication).Save();

                    InsertAppealApplicationAssignOfficer(ibusAppealApplication.ibusWorkflow.ibusCurrentWorkflowElementStep);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void InsertAppealApplicationAssignOfficer(busWorkflowElementStep abusWorkflowElementStep)
        {
            try
            {
                if (ibusAppealApplication.ibusWorkflow != null && ibusAppealApplication.ibusWorkflow.ibusCurrentWorkflowElementStep != null)
                {
                    if (abusWorkflowElementStep.idoBase.element_type_value == "STEP")
                    {
                        busAppealApplicationAssignedOfficerHistory lbusAppealApplicationAssignedOfficerHistory = new busAppealApplicationAssignedOfficerHistory();
                        lbusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to = abusWorkflowElementStep.idoBase.assigned_to;
                        lbusAppealApplicationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                        lbusAppealApplicationAssignedOfficerHistory.idoBase.appeal_application_id = ibusAppealApplication.idoBase.appeal_application_id;
                        lbusAppealApplicationAssignedOfficerHistory.idoBase.status_value = ibusAppealApplication.idoBase.application_status_value;
                        lbusAppealApplicationAssignedOfficerHistory.idoBase.assigned_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusAppealApplicationAssignedOfficerHistory.idoBase.assigned_date = abusWorkflowElementStep.idoBase.assigned_date_time;

                        blAppealApplicationAssignedOfficerHistory lblAppealApplicationAssignedOfficerHistory = new blAppealApplicationAssignedOfficerHistory(lbusAppealApplicationAssignedOfficerHistory);
                        lblAppealApplicationAssignedOfficerHistory.SaveAssignedOfficerHistory();

                        UpdateAssignOfficerInList(lbusAppealApplicationAssignedOfficerHistory);
                        // AssignAndSendMailNotification();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void UpdateAssignOfficerInList(busAppealApplicationAssignedOfficerHistory abusAppealApplicationAssignedOfficerHistory)
        {
            try
            {
                abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_by);

                abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to);

                if (ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory == null)
                    ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory = new List<busAppealApplicationAssignedOfficerHistory>();

                ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.Add(abusAppealApplicationAssignedOfficerHistory);
                ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory = ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.appeal_application_assigned_officer_history_id).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ApplyAppealApplication()
        {
            throw new NotImplementedException();
        }

        public void LoadAppealApplicationWithAllChilds()
        {
            try
            {
                Open();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void SaveAppealApplication()
        {
            throw new NotImplementedException();
        }

        public void SaveAppealApplicationRecommendation(busAppealApplicationRecommendation lbusAppealApplicationRecommendation)
        {
            throw new NotImplementedException();
        }

        public void SaveAppealApplicationAssignedOfficerManualAssign(busAppealApplicationAssignedOfficerHistory abusAppealApplicationAssignedOfficerHistory)
        {
            try
            {
                if (ibusAppealApplication != null && ibusAppealApplication.idoBase != null &&
              abusAppealApplicationAssignedOfficerHistory != null &&
              abusAppealApplicationAssignedOfficerHistory.idoBase != null &&
              !string.IsNullOrEmpty(abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to))
                {
                    ibusAppealApplication.errorMsgList = new List<uMessage>();
                    ibusAppealApplication.infoMessge = new uMessage();
                    try
                    {
                        bool iblnIsSameAssignedOfficer = IsCurrentlyAssignedUser(abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to);
                        if (!iblnIsSameAssignedOfficer)
                        {
                            busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                            busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                            blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);
                            lbusWorkflowParams.assign_to_user_login_id = abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to;
                            lbusWorkflowParams.workflow_id = ibusAppealApplication.idoBase.work_flow_id;
                            lbusWorkflowParams.workflow_step_id = ibusAppealApplication.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                            lbusWorkflowElementStep = lblWorkflowElementStep.AssignWorkflowstepToUser(lbusWorkflowParams);
                            InsertAgentRegistrationAssignOfficer(lbusWorkflowElementStep);
                           // IsAssigedToCurrentOfficer();
                        }
                        else
                        {
                            // "The Agent Registration was Already assigned to the selected user."
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                            luMessage.errorMsgType = messageType.Error;
                            luMessage.errorMsg = "The Agent Registration was Already assigned to the selected user.";
                            ibusAppealApplication.errorMsgList.Add(luMessage);
                            // Error
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void InsertAgentRegistrationAssignOfficer(busWorkflowElementStep abusWorkflowElementStep)
        {
            try
            {
                if (ibusAppealApplication.ibusWorkflow != null && ibusAppealApplication.ibusWorkflow.ibusCurrentWorkflowElementStep != null)
                {
                    if (abusWorkflowElementStep.idoBase.element_type_value == "STEP")
                    {
                        busAppealApplicationAssignedOfficerHistory lbusAppealApplicationAssignedOfficerHistory = new busAppealApplicationAssignedOfficerHistory();
                        lbusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to = abusWorkflowElementStep.idoBase.assigned_to;
                        lbusAppealApplicationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                        lbusAppealApplicationAssignedOfficerHistory.idoBase.appeal_application_id = ibusAppealApplication.idoBase.appeal_application_id;
                        lbusAppealApplicationAssignedOfficerHistory.idoBase.status_value = ibusAppealApplication.idoBase.application_status_value;
                        lbusAppealApplicationAssignedOfficerHistory.idoBase.assigned_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusAppealApplicationAssignedOfficerHistory.idoBase.assigned_date = abusWorkflowElementStep.idoBase.assigned_date_time;

                        blAppealApplicationAssignedOfficerHistory lblAppealApplicationAssignedOfficerHistory = new blAppealApplicationAssignedOfficerHistory(lbusAppealApplicationAssignedOfficerHistory);
                        lblAppealApplicationAssignedOfficerHistory.SaveAssignedOfficerHistory();

                        UpdateAssignOfficerInList(lbusAppealApplicationAssignedOfficerHistory, abusWorkflowElementStep);
                        //AssignAndSendMailNotification();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void UpdateAssignOfficerInList(busAppealApplicationAssignedOfficerHistory abusAppealApplicationAssignedOfficerHistory, busWorkflowElementStep abusWorkflowElementStep)
        {
            try
            {
                if (ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory != null && ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.Count > 0)
                {
                    busAppealApplicationAssignedOfficerHistory lbusAppealApplicationAssignedOfficerHistory = ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.appeal_application_assigned_officer_history_id).FirstOrDefault();
                    int index = ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.IndexOf(lbusAppealApplicationAssignedOfficerHistory);

                    lbusAppealApplicationAssignedOfficerHistory.idoBase.tat_in_hours =abusWorkflowElementStep.idoBase.actual_tat_in_minutes;

                    blAppealApplicationAssignedOfficerHistory lblAppealApplicationAssignedOfficerHistory = new blAppealApplicationAssignedOfficerHistory(lbusAppealApplicationAssignedOfficerHistory);
                    lblAppealApplicationAssignedOfficerHistory.Save();

                    ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory[index] = lbusAppealApplicationAssignedOfficerHistory;
                }

                abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_by);

                abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to);

                if (ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory == null)
                    ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory = new List<busAppealApplicationAssignedOfficerHistory>();

                ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.Add(abusAppealApplicationAssignedOfficerHistory);
                ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory = ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.appeal_application_assigned_officer_history_id).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private busWorkflowElementStepInformation CompleteWorkflowElementStep()
        {
            busWorkflowElementStepInformation lbusWorkflowElementStepInformation = new busWorkflowElementStepInformation();
            try
            {
                busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                blWorkflow lblWorkflow = new blWorkflow(new busWorkflow());
                lbusWorkflowParams.workflow_id = ibusAppealApplication.idoBase.work_flow_id;
                lbusWorkflowParams.workflow_step_id = ibusAppealApplication.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                lbusWorkflowParams.ibusBaseApplication = ibusAppealApplication;
                lbusWorkflowElementStepInformation = lblWorkflow.CompleteWorkflowElementStep(lbusWorkflowParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusWorkflowElementStepInformation;
        }

        public void SaveAppealApplicationAssignedOfficerSelfAssign(busAppealApplicationAssignedOfficerHistory lbusAppealApplicationAssignedOfficerHistory)
        {
            ibusAppealApplication.errorMsgList = new List<uMessage>();
            ibusAppealApplication.infoMessge = new uMessage();
            try
            {
                entUser lentUser = AdminWrapper.GetUserByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);
                if (lentUser != null && lentUser.UserSerialId > 0)
                {
                    bool IsSameUser = IsCurrentlyAssignedUser(DBInfo.iDBInfo.iUserInfo.userLoginID);
                    if (!IsSameUser)
                    {
                        busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                        busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                        blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);
                        lbusWorkflowParams.workflow_id = ibusAppealApplication.idoBase.work_flow_id;
                        lbusWorkflowParams.workflow_step_id = ibusAppealApplication.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                        lbusWorkflowElementStep = lblWorkflowElementStep.SelfAssignWorkflowStep(lbusWorkflowParams);
                        InsertAgentRegistrationAssignOfficer(lbusWorkflowElementStep);
                        //IsAssigedToCurrentOfficer();
                        //if (IsValidAssignedUser(lentUser.UserSerialId))
                        //{
                        //    validationplanstatusflowwithloggeduserforselfassign(ibusAgentRegistration.idoBase.status_value);

                        //    if (ibusAgentRegistration.errorMsgList == null || ibusAgentRegistration.errorMsgList.Count == 0)
                        //    {
                        //        InsertAgentRegistrationAssignOfficer(lentUser.UserLoginId);
                        //        entUser lbusUser = AdminWrapper.GetUserByUserLoginId(lentUser.UserLoginId);
                        //        SendMailNotification(lbusUser);

                        //    }
                        //}
                    }
                    else
                    {
                        // "The Agent Registration was Already assigned to the selected user."
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "The Agent Registration was Already assigned to the selected user.";
                        ibusAppealApplication.errorMsgList.Add(luMessage);

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private bool IsCurrentlyAssignedUser(string aCurrentUser)
        {
            bool IsSameUser = false;
            try
            {
                if (ibusAppealApplication != null && ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory != null &&
                                     ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.Count > 0)
                {
                    busAppealApplicationAssignedOfficerHistory lbusAppealApplicationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                    if (lbusAppealApplicationAssignedOfficerHistory != null &&
                        lbusAppealApplicationAssignedOfficerHistory.idoBase != null && lbusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to != null)
                    {
                        entUser lcdoLastAsgndUser = AdminWrapper.GetUserByUserLoginId(lbusAppealApplicationAssignedOfficerHistory.idoBase.assigned_to);
                        if (lcdoLastAsgndUser != null && !string.IsNullOrEmpty(lcdoLastAsgndUser.UserLoginId))
                        {
                            if (string.Equals(lcdoLastAsgndUser.UserLoginId, aCurrentUser))
                            {
                                IsSameUser = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                IsSameUser = false;
            }
            return IsSameUser;
        }

        private busAppealApplicationAssignedOfficerHistory GetCurrentAssignedOfficer()
        {
            try
            {
                if (ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory != null && ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.Count > 0)
                {
                    return ibusAppealApplication.ilstbusAppealApplicationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.created_date).FirstOrDefault();
                }
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
