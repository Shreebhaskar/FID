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
using ApplicationUtility;
using Google.Protobuf;
using AdminUtility;
using ApplicationConstants;
using ITGAdminServiceContract;
using Microsoft.AspNetCore.Authorization;
using ExternalBusinessLogics;

namespace ExternalPortalService
{
    public class AgentService : ApplicationEntity.AgentService.AgentServiceBase
    {
        public AgentService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }


        #region Agent       

      

       

        #endregion

        [AllowAnonymous]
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
        [AllowAnonymous]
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

        [AllowAnonymous]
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
        [AllowAnonymous]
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



    }
}
