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

namespace IndividualProfileService 
{
    public class IndividualProfileService : IndividualEntityService.IndividualProfileService.IndividualProfileServiceBase
    {
        public IndividualProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region MyProfile

        #region GetIndividualUserInitialData

        [AllowAnonymous]
        public override Task<entDDLData> GetIndividualUserInitialData(Empty empty, ServerCallContext context)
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
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region OpenIndividualUser

        [AllowAnonymous]
        public override Task<entIndividualUser> OpenIndividualUser(entLongData aentLongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                lbusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusIndividualUser.errorMsgList = new List<uMessage>();
                if (aentLongData?.Data > 0)
                {
                    lbusIndividualUser.idoBase.individual_user_id = aentLongData.Data;
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.OpenIndividualUser();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusIndividualUser.GetProto());
        }
        #endregion

        #region SaveIndividualUser

        [AllowAnonymous]
        public override Task<entIndividualUser> SaveIndividualUser(entIndividualUser aentIndividualUser, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (aentIndividualUser != null)
                {
                    lbusIndividualUser.GetBus(aentIndividualUser);
                    lbusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblIndividualUser.SaveIndividualUser();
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


            return Task.FromResult(lbusIndividualUser.GetProto());
        }
        #endregion

        #region SaveIndividualUserProfile

        [AllowAnonymous]
        public override Task<entIndividualUser> SaveIndividualUserProfile(entIndividualUser aentIndividualUser, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                lbusIndividualUser.GetBus(aentIndividualUser);
                lbusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                lblIndividualUser.UploadContactPhoto();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusIndividualUser.GetProto());
        }
        #endregion

        #region SendOTPToIndividualUserContactNo

        [AllowAnonymous]
        public override Task<entLongData> SendOTPToIndividualUserContactNo(entIndividualUser aentIndividualUser, ServerCallContext aServerCallContext)
        {
            entLongData aentLongData = new entLongData();
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusIndividualUser.GetBus(aentIndividualUser);
                lbusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                lblIndividualUser.SendOTPToIndividualUserContactNo();
                aentLongData.Data = lbusIndividualUser.idoBase.individual_user_id;

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(aentLongData);
        }

        #endregion

        #region VerifyOTPforIndividualUserContactNO

        [AllowAnonymous]
        public override Task<entIndividualUser> VerifyOTPforIndividualUserContactNO(entLongStringData aentLongStringData, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (aentLongStringData.Data > 0 && !string.IsNullOrWhiteSpace(aentLongStringData.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    lbusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusIndividualUser.idoBase.individual_user_id = aentLongStringData.Data;
                    lbusIndividualUser.idoBase.temp_otp = Convert.ToInt32(aentLongStringData.Data1);
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.VerifyOTPforIndividualUserNO();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusIndividualUser.GetProto());
        }

        #endregion

        #region ChangePasswordForIndividualUser

        [AllowAnonymous]
        public override Task<entIndividualUser> ChangePasswordForIndividualUser(entIndividualUser aentIndividualUser, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (aentIndividualUser != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusIndividualUser.GetBus(aentIndividualUser);
                    lbusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.ChangePasswordForIndividualUser(aentIndividualUser.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusIndividualUser.GetProto());
        }

        #endregion

        #region ResetPasswordForIndividualUser

        [AllowAnonymous]
        public override Task<entIndividualUser> ResetPasswordForIndividualUser(entIndividualUser aentIndividualUser, ServerCallContext context)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (aentIndividualUser != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusIndividualUser.GetBus(aentIndividualUser);
                    lbusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                    lblIndividualUser.ResetPasswordForIndividualUser();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusIndividualUser.GetProto());
        }

        #endregion

        #endregion
    }
}
