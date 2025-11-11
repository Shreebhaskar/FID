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

namespace EmployerAgentProfileService
{
    [Authorize]
    public class AgentProfileService : AgentEntityService.AgentProfileService.AgentProfileServiceBase
    {
        public AgentProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region GetAgentInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetAgentInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = AgentConstants.Agent.industry_type_id + ","
                + AgentConstants.Agent.organization_type_id + "," + AgentConstants.Agent.active_inactive_status_id + "," + MasterConstants.Address.Province_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentIndustryType", AgentConstants.Agent.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentOrganizationType", AgentConstants.Agent.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentStatus", AgentConstants.Agent.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

     //   [AllowAnonymous]
        public override Task<entLongData> SendOTPToAgentConatctNo(entAgentContact aentAgentContact, ServerCallContext aServerCallContext)
        {
            entLongData aentLongData = new entLongData();
            busAgentContact lbusAgentContact = new busAgentContact();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusAgentContact.GetBus(aentAgentContact);
                lbusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                lblAgentContact.SendOTPToAgentConatctNo();
                aentLongData.Data = lbusAgentContact.idoBase.agent_contact_id;

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(aentLongData);
        }
     //   [AllowAnonymous]
        public override Task<entAgentContact> VerifyOTPforAgentContactNO(entLongStringData aentLongStringData, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (aentLongStringData.Data > 0 && !string.IsNullOrWhiteSpace(aentLongStringData.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    lbusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusAgentContact.idoBase.agent_contact_id = aentLongStringData.Data;
                    lbusAgentContact.idoBase.temp_otp = Convert.ToInt32(aentLongStringData.Data1);
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.VerifyOTPforAgentContactNO();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }

     //   [AllowAnonymous]
        public override Task<entAgentContact> ChangePasswordForAgentContact(entAgentContact aentAgentContact, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (aentAgentContact != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgentContact.GetBus(aentAgentContact);
                    lbusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.ChangePasswordForAgentContact(aentAgentContact.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }
     //   [AllowAnonymous]
        public override Task<entAgentContact> ResetPasswordForAgentContact(entAgentContact aentAgentContact, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (aentAgentContact != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgentContact.GetBus(aentAgentContact);
                    lbusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.ResetPasswordForAgentcontacts();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentContact.GetProto());
        }


        #region SaveAgentLogo

     //   [AllowAnonymous]
        public override Task<entAgent> UploadAgentLogo(entAgent aentAgent, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.GetBus(aentAgent);
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAgent lblAgent = new blAgent(lbusAgent);
                lblAgent.SavePhotoFileForAgent();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region SaveAgentAddress

     //   [AllowAnonymous]
        public override Task<entAgent> SaveAgentAddress(entAgent aentAgent, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.GetBus(aentAgent);
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAgent lblAgent = new blAgent(lbusAgent);
                lblAgent.SaveAddressForAgent();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region OpenAgentWithChilds

     //   [AllowAnonymous]
        public override Task<entAgent> OpenAgentWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgent.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusAgent.idoBase.agent_id = lentlongData.Data;
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lblAgent.OpenAgentWithChilds();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region ViewAgentDocument

     //   [AllowAnonymous]
        public override Task<entByteData> ViewAgentDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
                lbusAgentDocuments.idoBase.agent_document_id = aDocumentId.Data;
                blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);
                byte[] ViewResult = lblAgentDocuments.ViewAgentDocument();
                lentByteData.ContentType = lbusAgentDocuments.ientDocumentFile.DocumentType;
                lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion
    }
}
