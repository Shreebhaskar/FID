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
using System.Runtime.InteropServices;
using CommonEntity;

namespace IndividualRegistraionLoginService
{
    public class IndividualRegistrastionLoginService : IndividualEntityService.IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceBase
    {
        public IndividualRegistrastionLoginService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }
        [AllowAnonymous]
        public override Task<entDDLData> GetInitialDataIndividualUserRegistration(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = IndividualUserConstants.IndividualRegistration.Natinality_Id + "," + IndividualUserConstants.IndividualRegistration.Gender_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLUserNatinality", IndividualUserConstants.IndividualRegistration.Natinality_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLUserGender", IndividualUserConstants.IndividualRegistration.Gender_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        [AllowAnonymous]
        public override Task<entIndividualUser> CreateNewIndividualUserRegistration(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new busIndividualUser().GetProto());

        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfUserEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busIndividualUser lbusIndividualUser = new busIndividualUser();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusIndividualUser.idoBase.new_email_id = request.Data;
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.CheckIfUserEmailAlreadyExists();

                    if (lbusIndividualUser.errorMsgList != null && lbusIndividualUser.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusIndividualUser.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfUserMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busIndividualUser lbusIndividualUser = new busIndividualUser();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusIndividualUser.idoBase.new_mobile_no = request.Data;
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.CheckIfUserContactNumberAlreadyExists();

                    if (lbusIndividualUser.errorMsgList != null && lbusIndividualUser.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusIndividualUser.errorMsgList[0].errorMsg;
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
        public override Task<entIndividualUser> SubmitIndividualUserRegistration(entIndividualUser request, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();

            try
            {
                if (request != null)
                {
                    lbusIndividualUser.GetBus(request);
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.SubmitIndividualUser();
                    if (lbusIndividualUser.errorMsgList != null && lbusIndividualUser.errorMsgList.Count > 0)
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                }
                return Task.FromResult(lbusIndividualUser.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        [AllowAnonymous]
        public override Task<entIndividualUser> ValidateIndividualUserRegistrationOTP(entLongStringData request, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (request != null && request.Data > 0 && !string.IsNullOrWhiteSpace(request.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusIndividualUser.idoBase.individual_user_id = request.Data;
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.ValidateIndividualUserRegistrationOTP(request.Data1);
                    if (lbusIndividualUser.errorMsgList != null && lbusIndividualUser.errorMsgList.Count > 0)
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusIndividualUser.GetProto());
        }
        [AllowAnonymous]
        public override Task<entIndividualUser> VerifyIndividualUserOTPForLogin(entStringData3 request, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (request != null && request.Data1 != null && request.Data2 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusIndividualUser.idoBase.new_email_id = request.Data1;
                    lbusIndividualUser.idoBase.temp_otp = Convert.ToInt32(request.Data2);
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.VerifyIndividualUserOTPForLogin();
                }

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusIndividualUser.GetProto());
        }
        
        [AllowAnonymous]
        public override Task<entStringData> IndividualUserPasswordCreation(entPasswordCreation request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                busIndividualUser lbusIndividualUser = new busIndividualUser();
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.IndividualUserPasswordCreation(request);

                    if (lbusIndividualUser.errorMsgList != null && lbusIndividualUser.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusIndividualUser.errorMsgList[0].errorMsg;
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        [AllowAnonymous]
        public override Task<entStringData> ValidateIndividualUserNameforLogin(entStringData request, ServerCallContext context)
        {
            ApplicationWrapper.SetStaticUserInfo();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null)
                {
                    busIndividualUser lbusIndividualUser = new busIndividualUser();
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusIndividualUser.idoBase.verified_email_id = request.Data;
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lentStringData.Data = lblIndividualUser.ValidateIndividualUserNameandMailforLogin();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        [AllowAnonymous]
        public override Task<entIndividualUser> AuthenticateIndividualUserwithCaptcha(entPortalLogin request, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lbusIndividualUser = lblIndividualUser.ValidateIndividualUserNamePasswordforLogin(request);
                    if (lbusIndividualUser.errorMsgList == null || lbusIndividualUser.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.IndividualPortalUserLoginID),
                            user_serial_id = lbusIndividualUser.idoBase.individual_user_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_individual_value,
                        };
                        string jsonuser = JsonUtility.SerializeObject(userdata);
                        lbusIndividualUser.idoBase.token = StorageService.GenerateJWT(jsonuser,MasterConstants.IndividualPortalUserLoginID);

                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        if (lbusIndividualUser != null && lbusIndividualUser.idoBase.retry_password_count > 0)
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
            return Task.FromResult(lbusIndividualUser.GetProto());
        }

        [AllowAnonymous]
        public override Task<entIndividualUser> ValidateIndividual2FAOTP(entLongStringData request, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.Validate2FAOTP(request.Data1, request.Data);
                    if (lbusIndividualUser.errorMsgList == null || lbusIndividualUser.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.IndividualPortalUserLoginID),
                            user_serial_id = lbusIndividualUser.idoBase.individual_user_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_individual_value,
                        };
                        string jsonuser = JsonUtility.SerializeObject(userdata);
                        lbusIndividualUser.idoBase.token = StorageService.GenerateJWT(jsonuser,MasterConstants.IndividualPortalUserLoginID);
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
            return Task.FromResult(lbusIndividualUser.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> SentForgetOTpforgetPassword(entStringData request, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.SentForgetOTpforgetPassword(request.Data);
                    lentLongData.Data = lblIndividualUser.ibusIndividualUser.idoBase.individual_user_id;
                    if (lbusIndividualUser.errorMsgList == null || lbusIndividualUser.errorMsgList.Count == 0)
                    {
                        lbusIndividualUser.idoBase.otp = 0;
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
        public override Task<entLongData> ResentOTPforIndividualUser(entStringData request, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.ResentOTPforIndividualUser(request.Data);
                    lentLongData.Data = lbusIndividualUser.idoBase.individual_user_id;
                    if (lbusIndividualUser.errorMsgList == null || lbusIndividualUser.errorMsgList.Count == 0)
                    {
                        lbusIndividualUser.idoBase.otp = 0;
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
        public override Task<entLongData> Resent2FACodeforIndividualUser(entLongData request, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.ResentCodeforIndividualUser2FA(request.Data);
                    lentLongData.Data = lbusIndividualUser.idoBase.individual_user_id;
                    if (lbusIndividualUser.errorMsgList == null || lbusIndividualUser.errorMsgList.Count == 0)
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

    }
}
