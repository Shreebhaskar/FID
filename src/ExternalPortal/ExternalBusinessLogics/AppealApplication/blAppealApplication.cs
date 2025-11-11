using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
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

namespace ExternalBusinessLogics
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


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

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
            try
            {
                
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
