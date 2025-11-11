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
using ExternalBusinessLogics;
using Master.Entity;
using Microsoft.AspNetCore.Authorization;

namespace ExternalPortalService
{
    [Authorize]
    public class EmployerService : ApplicationEntity.EmployerService.EmployerServiceBase
    {
        public EmployerService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Employer

      

       

        

        #endregion

        [AllowAnonymous]
        public override Task<entLongData> SendOTPToEmployerConatctNo(entEmployerContacts aentEmployerContacts, ServerCallContext aServerCallContext)
        {
            entLongData aentLongData = new entLongData();
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusEmployerContacts.GetBus(aentEmployerContacts);
                lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmployerContacts lblEmployerDocuments = new blEmployerContacts(lbusEmployerContacts);
                lblEmployerDocuments.SendOTPToEmployerConatctNo();
                aentLongData.Data = lbusEmployerContacts.idoBase.employer_contact_id;

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(aentLongData);
        }
        [AllowAnonymous]
        public override Task<entEmployerContacts> VerifyOTPforEmployerContactNO(entLongStringData aentLongStringData, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (aentLongStringData.Data > 0 && !string.IsNullOrWhiteSpace(aentLongStringData.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    
                    lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusEmployerContacts.idoBase.employer_contact_id = aentLongStringData.Data;
                    lbusEmployerContacts.idoBase.temp_otp = Convert.ToInt32(aentLongStringData.Data1);
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.VerifyOTPforEmployerContactNO();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entEmployerContacts> ChangePasswordForempolyercontact(entEmployerContacts aentEmployerContacts, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (aentEmployerContacts != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.GetBus(aentEmployerContacts);
                    lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ChangePasswordForempolyerContact(aentEmployerContacts.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }
        [AllowAnonymous]
        public override Task<entEmployerContacts> ResetPasswordForEmployerContacts(entEmployerContacts aentEmployerContacts, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (aentEmployerContacts != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.GetBus(aentEmployerContacts);
                    lbusEmployerContacts.userInfo=DBInfo.iDBInfo.iUserInfo;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ResetPasswordForEmployercontacts();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }


    }
}
