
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
namespace EmployerRegistraionLoginService
{

    [Authorize]
    public class EmployerRegistrastionLoginService :EmployerEntityService.EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceBase
    {
        public EmployerRegistrastionLoginService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        [AllowAnonymous]
        public override Task<entDDLData> GetInitialDataEmployerRegistration(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmployerRegistrationConstants.EmployerRegistration.industry_type_id + ","
     + EmployerRegistrationConstants.EmployerRegistration.organization_type_id + "," + EmployerRegistrationConstants.EmployerRegistration.status_id + "," +
     EmployerRegistrationConstants.EmployerRegistration.search_status_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerIndustryType", EmployerRegistrationConstants.EmployerRegistration.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerOrganizationType", EmployerRegistrationConstants.EmployerRegistration.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerStatus", EmployerRegistrationConstants.EmployerRegistration.status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerSearchStatus", EmployerRegistrationConstants.EmployerRegistration.search_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistforMessage("DDL_Message", EmployerRegistrationConstants.MessageConstants.FromMessage_no, EmployerRegistrationConstants.MessageConstants.ToMessage_no);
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
        public override Task<entEmployerRegistration> CreateNewEmployerRegistrationApplication(Empty request, ServerCallContext context)
        {
            entEmployerRegistration lentEmployerRegistration = new entEmployerRegistration();
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                lblEmployerRegistration.CreateNewEmployerRegistration();

                return Task.FromResult(lbusEmployerRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]

        public override Task<entEmployerRegistration> SaveEmployerRegistrationBasicInformation(entEmployerRegistration request, ServerCallContext context)
        {
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();

                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerRegistration.GetBus(request);
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                    lblEmployerRegistration.SaveEmployerRegistrationBasicInfo();
                    if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusEmployerRegistration.GetProto());

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entEmployerRegistration> SaveEmployerRegistrationPrimaryContact(entEmployerRegistrationContacts request, ServerCallContext context)
        {
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();

                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    busEmployerRegistrationContacts lbusEmployerRegistrationContacts = new busEmployerRegistrationContacts();
                    lbusEmployerRegistrationContacts.GetBus(request);
                    DBInfo.iDBInfo.BeginTransaction();
                    if (lbusEmployerRegistrationContacts.idoBase.employer_registration_id > 0)
                    {
                        lbusEmployerRegistration.idoBase.employer_registration_id = lbusEmployerRegistrationContacts.idoBase.employer_registration_id;
                        blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                        lblEmployerRegistration.SaveEmployerRegistrationPrimaryContact(lbusEmployerRegistrationContacts);
                        if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                        {
                            DBInfo.iDBInfo.EndTransaction();
                        }
                        else
                        {
                            DBInfo.iDBInfo.RollbackTransaction();
                        }
                    }
                }
                return Task.FromResult(lbusEmployerRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entEmployerRegistration> LoadEmployerRegistrationApplicationforPreview(entLongData request, ServerCallContext context)
        {
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                if (request != null && request.Data > 0)
                {
                    lbusEmployerRegistration.idoBase.employer_registration_id = request.Data;
                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                    lblEmployerRegistration.LoadEmployerRegistrationWithAllChilds();
                }
                return Task.FromResult(lbusEmployerRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfEmployerEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmployerRegistration.idoBase.email_id = request.Data;
                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                    lblEmployerRegistration.CheckIfEmployerEmailAlreadyExists();

                    if (lbusEmployerRegistration.errorMsgList != null && lbusEmployerRegistration.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmployerRegistration.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfEmployerMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmployerRegistration.idoBase.contact_number = request.Data;
                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                    lblEmployerRegistration.CheckIfEmployerMobileAlreadyExists();

                    if (lbusEmployerRegistration.errorMsgList != null && lbusEmployerRegistration.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmployerRegistration.errorMsgList[0].errorMsg;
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
        public override Task<entDDL> LoadAllDocumentsForEmployerRegistration(Empty request, ServerCallContext context)
        {
            try
            {
                entDDL lentDDL = new entDDL();

                PortalRegistrationLogic lEmployerRegistrationLogic = new PortalRegistrationLogic();
                entLongData lentLongData = new entLongData();
                lentLongData.Data = (long)EmployerRegistrationConstants.EmployerRegistration.document_type_id;

                lentDDL = lEmployerRegistrationLogic.LoadAllEnaledDocumentfromConfig(lentLongData);
                return Task.FromResult(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfEmployerPrimaryContactEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmployerRegistrationContacts lbusEmployerRegistrationContacts = new busEmployerRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmployerRegistrationContacts.idoBase.contact_mail_id = request.Data;
                    blEmployerRegistrationContacts lblEmployerRegistrationContacts = new blEmployerRegistrationContacts(lbusEmployerRegistrationContacts);
                    lblEmployerRegistrationContacts.CheckPrimaryContactEmailifAlreadyExists();

                    if (lbusEmployerRegistrationContacts.errorMsgList != null && lbusEmployerRegistrationContacts.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmployerRegistrationContacts.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfEmployerPrimaryContactMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmployerRegistrationContacts lbusEmployerRegistrationContacts = new busEmployerRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmployerRegistrationContacts.idoBase.contact_phone_number = request.Data;
                    blEmployerRegistrationContacts lblEmployerRegistrationContacts = new blEmployerRegistrationContacts(lbusEmployerRegistrationContacts);
                    lblEmployerRegistrationContacts.CheckPrimaryContactContactNumberifAlreadyExists();

                    if (lbusEmployerRegistrationContacts.errorMsgList != null && lbusEmployerRegistrationContacts.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmployerRegistrationContacts.errorMsgList[0].errorMsg;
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
        public override Task<entEmployerRegistration> SubmitEmployerRegistrationApplication(entEmployerRegistration request, ServerCallContext context)
        {
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();

                if (request != null)
                {
                    lbusEmployerRegistration.GetBus(request);

                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);

                    lblEmployerRegistration.SumbitandEmployerRegistration();
                    if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                    {
                        //if (lbusEmployerRegistration.idoBase.Folder_Id > 0)
                        //{
                            DBInfo.iDBInfo.EndTransaction();

                    //    }
                    //    else
                    //    {
                    //        DBInfo.iDBInfo.RollbackTransaction();
                    //    }
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusEmployerRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entEmployerRegistration> ApplyForEmployerRegistrationVerification(entEmployerRegistration request, ServerCallContext context)
        {
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();

                if (request != null)
                {
                    lbusEmployerRegistration.GetBus(request);

                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);

                    lblEmployerRegistration.UpdateRegistrationtoVerificationAndWorkflow();
                    if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                    {

                        DBInfo.iDBInfo.EndTransaction();

                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusEmployerRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entEmployerRegistrationDocument> UploadSingleDocument(entEmployerRegistrationDocument request, ServerCallContext context)
        {
            entEmployerRegistrationDocument lentEmployerRegistrationDocument = new entEmployerRegistrationDocument();
            try
            {
                busEmployerRegistrationDocument lbusEmployerRegistrationDocument = new busEmployerRegistrationDocument();
                lbusEmployerRegistrationDocument.GetBus(request);
                blEmployerRegistrationDocument lblEmployerRegistrationDocument = new blEmployerRegistrationDocument(lbusEmployerRegistrationDocument);

                if (request != null && request.EmployerRegistrationId > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    lblEmployerRegistrationDocument.SaveEmployerRegistrationDocument();
                    busEmployerRegistrationDocument libusEmployerRegistrationDocument = lblEmployerRegistrationDocument.ibusEmployerRegistrationDocument;
                    if (lbusEmployerRegistrationDocument.errorMsgList == null || lbusEmployerRegistrationDocument.errorMsgList.Count == 0)
                    {
                        if (lbusEmployerRegistrationDocument.idoBase.comment == "Y")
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
                return Task.FromResult(lblEmployerRegistrationDocument.ibusEmployerRegistrationDocument.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData3> CheckEmployerRegistrationStatusCheck(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData3 lentStringData = new entStringData3();
                busEmployerRegistrationContacts lbusEmployerRegistrationContacts = new busEmployerRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(new busEmployerRegistration());
                    lentStringData = lblEmployerRegistration.CheckEmployerRegistrationStatusCheck(request.Data);

                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entByteData> PrintAppliedEmployerRegistrationApplication(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                    lbusEmployerRegistration.idoBase.employer_registration_id = request.Data;
                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                    byte[] larray = lblEmployerRegistration.PrintSumbittedEmployerRegistrationApplication();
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
        public override Task<entStringData> ValidateEmployerRegistrationpasswordLinkExpiredorNot(entLongData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                    lbusEmployerContacts.idoBase.employer_contact_id = request.Data;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lentStringData.Data = lblEmployerContacts.ValidateEmployerRegistrationpasswordLinkExpiredorNot();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        [AllowAnonymous]
        public override Task<entEmployerContacts> ValidateEmployerRegistrationOTP(entLongStringData request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (request != null && request.Data > 0 && !string.IsNullOrWhiteSpace(request.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.idoBase.employer_contact_id = request.Data;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ValidateEmployerRegistrationOTP(request.Data1);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }
        [AllowAnonymous]
        public override Task<entEmployerContacts> VerifyOTPForEmployerLogin(entStringData3 request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if(request != null && request.Data1 != null && request.Data2!= null && request.Data3 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.idoBase.contact_mail_id = request.Data2;
                    lbusEmployerContacts.idoBase.temp_otp = Convert.ToInt32(request.Data3);
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.VerifyOTPForEmployerLogin(request.Data1);
                }
                
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entEmployerContacts> EmployerPasswordCreation(entEmployerContacts request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.GetBus(request);
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.EmployerPasswordCreation(request.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }

        #region Login

        [AllowAnonymous]
        public override Task<entStringData> ValidateEmployerNoforLogin(entStringData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null)
                {
                    busEmployer lbusEmployer = new busEmployer();
                    lbusEmployer.idoBase.employer_no = request.Data;
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    lentStringData.Data = lblEmployer.ValidateEmployerNoforLogin();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        [AllowAnonymous]
        public override Task<entStringData> ValidateEmployerNoandMailforLogin(entStringData3 request, ServerCallContext context)
        {
            ApplicationWrapper.SetStaticUserInfo();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null)
                {
                    busEmployer lbusEmployer = new busEmployer();
                    busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployer.idoBase.employer_no = request.Data1;
                    lbusEmployerContacts.idoBase.verified_email_id = request.Data2;
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    lentStringData.Data = lblEmployer.ValidateEmployerNoandMailforLogin(lbusEmployerContacts);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        //[AllowAnonymous]
        //public override Task<entStringData> ValidateEmployerNoandMailPasswordforLogin(entPortalLogin request, ServerCallContext context)
        //{
        //    entStringData lentStringData = new entStringData();
        //    try
        //    {
        //        if (request != null)
        //        {
        //            busEmployer lbusEmployer = new busEmployer();
        //            blEmployer lblEmployer = new blEmployer(lbusEmployer);
        //            lentStringData.Data = lblEmployer.ValidateEmployerNoandMailPasswordforLogin(request);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lentStringData);
        //}

        //[AllowAnonymous]
        //public override Task<entEmployerContacts> AuthenticateEmployer(entStringData request, ServerCallContext context)
        //{
        //    busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
        //    try
        //    {
        //        if (request != null)
        //        {
        //            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
        //            lbusEmployerContacts.idoBase.verified_email_id = request.Data;
        //            blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
        //            lblEmployerContacts.AuthenticateEmployer();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lbusEmployerContacts.GetProto());
        //}


        [AllowAnonymous]
        public override Task<entEmployerContacts> AuthenticateEmployerwithCaptcha(entPortalLogin request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    busEmployer lbusEmployer = new busEmployer();
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    //lbusEmployerContacts = lblEmployer.ValidateLocationforEmployerLogin(request, IHttpContextAccessor context);
                    lbusEmployerContacts = lblEmployer.ValidateEmployerNoandMailPasswordforLogin(request);
                    if (lbusEmployerContacts.errorMsgList == null || lbusEmployerContacts.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.EmployerPortalUserLoginID),
                            user_serial_id = lbusEmployerContacts.idoBase.employer_contact_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_employer_value,
                        };
                    string jsonuser = JsonUtility.SerializeObject(userdata);
                    lbusEmployerContacts.idoBase.token = StorageService.GenerateJWT(jsonuser,MasterConstants.EmployerPortalUserLoginID);

                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase.retry_password_count > 0)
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
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entEmployer> ValidateEmployer2FAOTP(entLongStringData request, ServerCallContext context)
        {
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    busEmployerContacts lbusEmployerContacts = lblEmployer.Validate2FAOTP(request.Data1, request.Data);
                    if (lbusEmployer.errorMsgList == null || lbusEmployer.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.EmployerPortalUserLoginID),
                            user_serial_id = lbusEmployerContacts.idoBase.employer_contact_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_employer_value,
                        };
                        string jsonuser = JsonUtility.SerializeObject(userdata);
                        lbusEmployer.idoBase.token = StorageService.GenerateJWT(jsonuser, MasterConstants.EmployerPortalUserLoginID);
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
            return Task.FromResult(lbusEmployer.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> SentOTPforEmployerForgetPassword(entStringData3 request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data1) && !string.IsNullOrWhiteSpace(request.Data2))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.SentOTPforFogetPassword(request.Data1, request.Data2);
                    lentLongData.Data = lbusEmployerContacts.idoBase.employer_contact_id;
                    if (lbusEmployerContacts.errorMsgList == null || lbusEmployerContacts.errorMsgList.Count == 0)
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
        public override Task<entEmployerContacts> ValidateOTPforEmployerForgetPassword(entLongStringData request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusEmployerContacts.idoBase.employer_contact_id = request.Data;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ValidateForgetPasswordOTP(request.Data1);
                    if (lbusEmployerContacts.errorMsgList == null || lbusEmployerContacts.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> ResentOTPforEmployerLogin(entLongData request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ResentOTPforEmployer(request.Data);
                    lentLongData.Data = lbusEmployerContacts.idoBase.employer_contact_id;
                    if (lbusEmployerContacts.errorMsgList == null || lbusEmployerContacts.errorMsgList.Count == 0)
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
        public override Task<entLongData> ResentOTPforEmployerContactLogin(entStringData3 request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data1 != null && request.Data2 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.idoBase.contact_mail_id = request.Data2;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ResentOTPforEmployerContactLogin(request.Data1);
                    lentLongData.Data = lbusEmployerContacts.idoBase.employer_contact_id;
                    if (lbusEmployerContacts.errorMsgList == null || lbusEmployerContacts.errorMsgList.Count == 0)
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
        public override Task<entLongData> Resent2FACodeforEmployerLogin(entLongData request, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ResentCodeforEmployer2FA(request.Data);
                    lentLongData.Data = lbusEmployerContacts.idoBase.employer_contact_id;
                    if (lbusEmployerContacts.errorMsgList == null || lbusEmployerContacts.errorMsgList.Count == 0)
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

        #endregion

        [AllowAnonymous]
        public override Task<entStringData> CheckIfEmployerTinNumberAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmployerDocuments.idoBase.document_ref_no = request.Data;
                    blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(lbusEmployerDocuments);
                    lblEmployerDocuments.CheckIfEmployerTinNumberAlreadyExists();

                    if (lbusEmployerDocuments.errorMsgList != null && lbusEmployerDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmployerDocuments.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfEmployerBRNNumberAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmployerDocuments.idoBase.document_ref_no = request.Data;
                    blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(lbusEmployerDocuments);
                    lblEmployerDocuments.CheckIfEmployerBRNNumberAlreadyExists();

                    if (lbusEmployerDocuments.errorMsgList != null && lbusEmployerDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmployerDocuments.errorMsgList[0].errorMsg;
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



        #region ResendLinkForEmployerRegistrationPassword
        [AllowAnonymous]
        public override async Task<entEmployerContacts> ResendLinkForEmployerRegistrationPassword(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (aentLongData != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.idoBase.employer_contact_id = aentLongData.Data;

                    lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ResendLinkForemployerContact();

                }
                return lbusEmployerContacts.GetProto();

            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }
        #endregion

        #region SendMailForEmployerForgetReferenceNUmber

        [AllowAnonymous]
        public override Task<entStringData> SendMailForEmployerForgetReferenceNUmber(entStringData3 request, ServerCallContext context)
        {
            busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data1) && !string.IsNullOrWhiteSpace(request.Data2)  && !string.IsNullOrWhiteSpace(request.Data3))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(lbusEmployerDocuments);
                    lblEmployerDocuments.SendMailForEmployerForgetReferenceNUmber(request.Data1, request.Data2,request.Data3);

                    if (lbusEmployerDocuments.errorMsgList != null && lbusEmployerDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmployerDocuments.errorMsgList[0].errorMsg;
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

        [AllowAnonymous]
        public override Task<entCaptcha> GetCaptcha(Empty request, ServerCallContext context)
        {
            busCaptcha lbusCaptcha = new busCaptcha();
            try
            {
                GetCaptcha lGetCaptcha = new GetCaptcha();
                string text = "";
                byte[] arr = lGetCaptcha.GenerateCaptchaImage(out text);
                lbusCaptcha.captchaImage = "data:image/jpg;base64," + Convert.ToBase64String(arr);
                lbusCaptcha.answerText = text;
                lbusCaptcha.GenerateQuestion(ref lbusCaptcha);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusCaptcha.GetProto());
        }

    }
}
