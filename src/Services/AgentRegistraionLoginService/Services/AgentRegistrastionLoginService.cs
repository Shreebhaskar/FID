using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.VisualBasic;
using System;
using Google.Protobuf;
using ITGAdminServiceContract;
using ExternalBusinessLogics;
using Master.Entity;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;
using CommonEntity;
using ExternalServiceLogics;

namespace AgentRegistraionLoginService
{
  
    public class AgentRegistrastionLoginService :AgentEntityService.AgentRegistrastionLoginService.AgentRegistrastionLoginServiceBase
    {
        public AgentRegistrastionLoginService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        [AllowAnonymous]
        public override Task<entDDLData> GetInitialDataAgentRegistration(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = AgentRegistrationConstants.AgentRegistration.industry_type_id + ","
     + AgentRegistrationConstants.AgentRegistration.organization_type_id + "," + AgentRegistrationConstants.AgentRegistration.status_id + "," +
      AgentRegistrationConstants.AgentRegistration.search_status_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentIndustryType", AgentRegistrationConstants.AgentRegistration.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentOrganizationType", AgentRegistrationConstants.AgentRegistration.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentStatus", AgentRegistrationConstants.AgentRegistration.status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentSearchStatus", AgentRegistrationConstants.AgentRegistration.search_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistforMessage("DDL_Message", AgentRegistrationConstants.MessageConstants.FromMessage_no, AgentRegistrationConstants.MessageConstants.ToMessage_no);
                entDDL llentDDL = new entDDL().GetConfigValuesfromlistforMessage("DDL_Message", MasterConstants.MessageApplicationCommonConstants.FromMessage_no, MasterConstants.MessageApplicationCommonConstants.ToMessage_no);
                lentDDL.Value.AddRange(llentDDL.Value);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);

        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfAgentEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusAgentRegistration.idoBase.email_id = request.Data;
                    blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                    lblAgentRegistration.CheckIfAgentEmailAlreadyExists();

                    if (lbusAgentRegistration.errorMsgList != null && lbusAgentRegistration.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusAgentRegistration.errorMsgList[0].errorMsg;
                    }
                    else
                    {
                        lentStringData.Data = "";
                    }
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfAgentMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusAgentRegistration.idoBase.contact_number = request.Data;
                    blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                    lblAgentRegistration.CheckIfAgentMobileAlreadyExists();

                    if (lbusAgentRegistration.errorMsgList != null && lbusAgentRegistration.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusAgentRegistration.errorMsgList[0].errorMsg;
                    }
                    else
                    {
                        lentStringData.Data = "";
                    }
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfAgentPrimaryContactEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busAgentRegistrationContact lbusAgentRegistrationContact = new busAgentRegistrationContact();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusAgentRegistrationContact.idoBase.contact_mail_id = request.Data;
                    blAgentRegistrationContact lblAgentRegistrationContact = new blAgentRegistrationContact(lbusAgentRegistrationContact);
                    lblAgentRegistrationContact.CheckPrimaryContactEmailifAlreadyExists();

                    if (lbusAgentRegistrationContact.errorMsgList != null && lbusAgentRegistrationContact.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusAgentRegistrationContact.errorMsgList[0].errorMsg;
                    }
                    else
                    {
                        lentStringData.Data = "";
                    }
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfAgentPrimaryContactMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busAgentRegistrationContact lbusAgentRegistrationContact = new busAgentRegistrationContact();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusAgentRegistrationContact.idoBase.contact_phone_number = request.Data;
                    blAgentRegistrationContact lblAgentRegistrationContact = new blAgentRegistrationContact(lbusAgentRegistrationContact);
                    lblAgentRegistrationContact.CheckPrimaryContactContactNumberifAlreadyExists();

                    if (lbusAgentRegistrationContact.errorMsgList != null && lbusAgentRegistrationContact.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusAgentRegistrationContact.errorMsgList[0].errorMsg;
                    }
                    else
                    {
                        lentStringData.Data = "";
                    }
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entDDL> LoadAllDocumentsForAgentRegistration(Empty request, ServerCallContext context)
        {
            try
            {
                entDDL lentDDL = new entDDL();

                PortalRegistrationLogic lAgentRegistrationLogic = new PortalRegistrationLogic();
                entLongData lentLongData = new entLongData();
                lentLongData.Data = (long)AgentRegistrationConstants.AgentRegistration.document_type_id;

                lentDDL = lAgentRegistrationLogic.LoadAllEnaledDocumentfromConfig(lentLongData);
                return Task.FromResult(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entAgentRegistration> SubmitAgentRegistrationApplication(entAgentRegistration request, ServerCallContext context)
        {
            try
            {
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();

                if (request != null)
                {
                    lbusAgentRegistration.GetBus(request);

                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);

                    lblAgentRegistration.SumbitandAgentRegistration();
                    if (lbusAgentRegistration.errorMsgList == null || lbusAgentRegistration.errorMsgList.Count == 0)
                    {
                        //if (lbusAgentRegistration.idoBase.Folder_Id > 0)
                        //{
                          DBInfo.iDBInfo.EndTransaction();

                        //}
                        //else
                        //{
                        //    DBInfo.iDBInfo.RollbackTransaction();
                        //}
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusAgentRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entAgentRegistration> ApplyForAgentRegistrationVerification(entAgentRegistration request, ServerCallContext context)
        {
            try
            {
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();

                if (request != null)
                {
                    lbusAgentRegistration.GetBus(request);

                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);

                    lblAgentRegistration.UpdateRegistrationtoVerificationAndWorkflow();
                    if (lbusAgentRegistration.errorMsgList == null || lbusAgentRegistration.errorMsgList.Count == 0)
                    {

                        DBInfo.iDBInfo.EndTransaction();

                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusAgentRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData3> CheckAgentRegistrationStatusCheck(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData3 lentStringData = new entStringData3();
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    blAgentRegistration lblAgentRegistration = new blAgentRegistration(new busAgentRegistration());
                    lentStringData = lblAgentRegistration.CheckAgentRegistrationStatusCheck(request.Data);

                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entAgentRegistrationDocument> UploadSingleDocument(entAgentRegistrationDocument request, ServerCallContext context)
        {
            entAgentRegistrationDocument lentAgentRegistrationDocument = new entAgentRegistrationDocument();
            try
            {
                busAgentRegistrationDocument lbusAgentRegistrationDocument = new busAgentRegistrationDocument();
                lbusAgentRegistrationDocument.GetBus(request);
                blAgentRegistrationDocument lblAgentRegistrationDocument = new blAgentRegistrationDocument(lbusAgentRegistrationDocument);

                if (request != null && request.AgentRegistrationId > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    lblAgentRegistrationDocument.SaveAgentRegistrationDocument();
                    busAgentRegistrationDocument libusAgentRegistrationDocument = lblAgentRegistrationDocument.ibusAgentRegistrationDocument;
                    if (lbusAgentRegistrationDocument.errorMsgList == null || lbusAgentRegistrationDocument.errorMsgList.Count == 0)
                    {
                        if (lbusAgentRegistrationDocument.idoBase.comment == "Y")
                        {

                            DBInfo.iDBInfo.EndTransaction();
                        }
                        else
                        {
                    DBInfo.iDBInfo.RollbackTransaction();
                       }
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lblAgentRegistrationDocument.ibusAgentRegistrationDocument.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entAgentRegistration> CreateNewAgentRegistrationApplication(Empty request, ServerCallContext context)
        {
            entAgentRegistration lentAgentRegistration = new entAgentRegistration();
            try
            {
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                lblAgentRegistration.CreateNewAgentRegistration();

                return Task.FromResult(lbusAgentRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entByteData> PrintAppliedAgentRegistrationApplication(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                    lbusAgentRegistration.idoBase.agent_registration_id = request.Data;
                    blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                    byte[] larray = lblAgentRegistration.PrintSumbittedAgentRegistrationApplication();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entStringData> ValidateAgentRegistrationpasswordLinkExpiredorNot(entLongData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busAgentContact lbusAgentContact = new busAgentContact();
                    lbusAgentContact.idoBase.agent_contact_id = request.Data;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lentStringData.Data = lblAgentContact.ValidateAgentRegistrationpasswordLinkExpiredorNot();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }


        [AllowAnonymous]
        public override Task<entAgentContact> AgentPasswordCreation(entAgentContact request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgentContact.GetBus(request);
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.AgentPasswordCreation(request.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }


        [AllowAnonymous]
        public override Task<entAgentContact> ValidateAgentRegistrationOTP(entLongStringData request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (request != null && request.Data > 0 && !string.IsNullOrWhiteSpace(request.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgentContact.idoBase.agent_contact_id = request.Data;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.ValidateAgentRegistrationOTP(request.Data1);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }
        #region Login

        [AllowAnonymous]
        public override Task<entAgentContact> VerifyOTPForAgentLogin(entStringData3 request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (request != null && request.Data1 != null && request.Data2 != null && request.Data3 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgentContact.idoBase.contact_mail_id = request.Data2;
                    lbusAgentContact.idoBase.temp_otp = Convert.ToInt32(request.Data3);
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.VerifyOTPForAgentLogin(request.Data1);
                }

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }

        [AllowAnonymous]
        public override Task<entStringData> ValidateAgentNoforLogin(entStringData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {

                if (request != null)
                {
                    busAgent lbusAgent = new busAgent();
                    lbusAgent.idoBase.agent_no = request.Data;
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lentStringData.Data = lblAgent.ValidateAgentNoforLogin();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }
        [AllowAnonymous]
        public override Task<entStringData> ValidateAgentNoandMailforLogin(entStringData3 request, ServerCallContext context)
        {
            ApplicationWrapper.SetStaticUserInfo();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null)
                {

                    busAgent lbusAgent = new busAgent();
                    busAgentContact lbusAgentContacts = new busAgentContact();
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgent.idoBase.agent_no = request.Data1;
                    lbusAgentContacts.idoBase.verified_email_id = request.Data2;
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lentStringData.Data = lblAgent.ValidateAgentNoandMailforLogin(lbusAgentContacts);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }
       

        [AllowAnonymous]
        public override Task<entAgentContact> ValidateAgentNoandMailPasswordforLogin(entPortalLogin request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    busAgent lbusAgent = new busAgent();
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lbusAgentContact = lblAgent.ValidateAgentNoandMailPasswordforLogin(request);
                    if (lbusAgentContact.errorMsgList == null || lbusAgentContact.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }

        [AllowAnonymous]
        public override Task<entAgentContact> AuthenticateAgentwithCaptcha(entPortalLogin request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    busAgent lbusAgent = new busAgent();
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lbusAgentContact = lblAgent.ValidateAgentNoandMailPasswordforLogin(request);
                    if ( lbusAgentContact.errorMsgList == null || lbusAgentContact.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.AgentPortalUserLoginID),
                            user_serial_id = lbusAgentContact.idoBase.agent_contact_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_agent_value,
                        };
                        string jsonuser = JsonUtility.SerializeObject(userdata);
                        lbusAgentContact.idoBase.token = StorageService.GenerateJWT(jsonuser, MasterConstants.AgentPortalUserLoginID);
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        if (lbusAgentContact != null && lbusAgentContact.idoBase.retry_password_count > 0)
                        {
                            DBInfo.iDBInfo.EndTransaction();
                        }
                        else
                        {
                            DBInfo.iDBInfo.RollbackTransaction();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }
        [AllowAnonymous]
        public override Task<entAgent> ValidateAgent2FAOTP(entLongStringData request, ServerCallContext context)
        {
            busAgent lbusAgent = new busAgent();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blAgent lblAgent = new blAgent(lbusAgent);
                    busAgentContact lbusAgentContact = lblAgent.Validate2FAOTP(request.Data1, request.Data);
                    if (lbusAgent.errorMsgList == null || lbusAgent.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.AgentPortalUserLoginID),
                            user_serial_id = lbusAgentContact.idoBase.agent_contact_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_agent_value,
                        };
                        string jsonuser = JsonUtility.SerializeObject(userdata);
                        lbusAgent.idoBase.token = StorageService.GenerateJWT(jsonuser, MasterConstants.AgentPortalUserLoginID);

                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgent.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> SentOTPforAgentForgetPassword(entStringData3 request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data1) && !string.IsNullOrWhiteSpace(request.Data2))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.SentOTPforFogetPassword(request.Data1, request.Data2);
                    lentLongData.Data = lbusAgentContact.idoBase.agent_contact_id;
                    if (lbusAgentContact.errorMsgList == null || lbusAgentContact.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {

                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentLongData);
        }

        [AllowAnonymous]
        public override Task<entAgentContact> ValidateOTPforAgentForgetPassword(entLongStringData request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusAgentContact.idoBase.agent_contact_id = request.Data;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.ValidateForgetPasswordOTP(request.Data1);
                    if (lbusAgentContact.errorMsgList == null || lbusAgentContact.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {

                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> ResentOTPforAgentLogin(entLongData request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.ResentOTPforAgent(request.Data);
                    lentLongData.Data = lbusAgentContact.idoBase.agent_contact_id;
                    if (lbusAgentContact.errorMsgList == null || lbusAgentContact.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {

                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentLongData);
        }
        [AllowAnonymous]
        public override Task<entLongData> ResentOTPforAgentContactLogin(entStringData3 request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data1 != null && request.Data2 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgentContact.idoBase.contact_mail_id = request.Data2;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.ResentOTPforAgentContactLogin(request.Data1);
                    lentLongData.Data = lbusAgentContact.idoBase.agent_contact_id;
                    if (lbusAgentContact.errorMsgList == null || lbusAgentContact.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {

                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentLongData);
        }

        [AllowAnonymous]
        public override Task<entLongData> Resent2FACodeforAgentLogin(entLongData request, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.ResentCodeforAgent2FA(request.Data);
                    lentLongData.Data = lbusAgentContact.idoBase.agent_contact_id;
                    if (lbusAgentContact.errorMsgList == null || lbusAgentContact.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {

                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentLongData);
        }
        [AllowAnonymous]
        public override Task<entStringData> CheckIfAgentTinNumberAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusAgentDocuments.idoBase.document_ref_no = request.Data;
                    blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);
                    lblAgentDocuments.CheckIfAgentTinNumberAlreadyExists();

                    if (lbusAgentDocuments.errorMsgList != null && lbusAgentDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusAgentDocuments.errorMsgList[0].errorMsg;
                    }
                    else
                    {
                        lentStringData.Data = "";
                    }
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfAgentBRNNumberAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusAgentDocuments.idoBase.document_ref_no = request.Data;
                    blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);
                    lblAgentDocuments.CheckIfAgentBRNNumberAlreadyExists();

                    if (lbusAgentDocuments.errorMsgList != null && lbusAgentDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusAgentDocuments.errorMsgList[0].errorMsg;
                    }
                    else
                    {
                        lentStringData.Data = "";
                    }
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #region ResendLinkForAgentRegistrationPassword
        [AllowAnonymous]
        public override async Task<entAgentContact> ResendLinkForAgentRegistrationPassword(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            busAgentContact lbusAgentContacts = new busAgentContact();
            try
            {
                if (aentLongData != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgentContacts.idoBase.agent_contact_id = aentLongData.Data;

                    lbusAgentContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContacts);
                    lblAgentContact.ResendLinkForAgentContact();

                }
                return lbusAgentContacts.GetProto();

            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }

        #endregion
        #region SendMailForAgentForgotReferenceNUmber

        [AllowAnonymous]
        public override Task<entStringData> SendMailForAgentForgotReferenceNUmber(entStringData3 request, ServerCallContext context)
        {
            busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data1) && !string.IsNullOrWhiteSpace(request.Data2) && !string.IsNullOrWhiteSpace(request.Data3))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);
                    lblAgentDocuments.SendMailForAgentForgotReferenceNUmber(request.Data1, request.Data2, request.Data3);

                    if (lbusAgentDocuments.errorMsgList != null && lbusAgentDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusAgentDocuments.errorMsgList[0].errorMsg;
                    }
                    else
                    {
                        lentStringData.Data = "";
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }
        #endregion



        #endregion

         
        #region Load Employer List BAsed on Agent

        [AllowAnonymous]
        public override Task<entEmployerList> LoadEmployerBasedonAgentID(entLongData request, ServerCallContext context)
        {
            entEmployerList lentEmployerList = new entEmployerList();
            busAgent lbusAgent = new busAgent();
            try
            {
                if (request != null && request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgent.idoBase.agent_id=request.Data;
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lentEmployerList=lblAgent.LoadEmployerBasedonAgentID();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentEmployerList);
        }

        #endregion
    }
}
