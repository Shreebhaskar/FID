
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
namespace EmbassyRegistraionLoginService
{

    [Authorize]
    public class EmbassyRegistrastionLoginService :EmbassyEntityService.EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceBase
    {
        public EmbassyRegistrastionLoginService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        [AllowAnonymous]
        public override Task<entDDLData> GetInitialDataEmbassyRegistration(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmbassyRegistrationConstants.EmbassyRegistration.industry_type_id + ","
     + EmbassyRegistrationConstants.EmbassyRegistration.organization_type_id + "," + EmbassyRegistrationConstants.EmbassyRegistration.status_id + "," +
     EmbassyRegistrationConstants.EmbassyRegistration.search_status_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id+ "," + MasterConstants.nationality_id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyIndustryType", EmbassyRegistrationConstants.EmbassyRegistration.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyOrganizationType", EmbassyRegistrationConstants.EmbassyRegistration.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyStatus", EmbassyRegistrationConstants.EmbassyRegistration.status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassySearchStatus", EmbassyRegistrationConstants.EmbassyRegistration.search_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Nationality", MasterConstants.nationality_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistforMessage("DDL_Message", EmbassyRegistrationConstants.MessageConstants.FromMessage_no, EmbassyRegistrationConstants.MessageConstants.ToMessage_no);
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
        public override Task<entEmbassyRegistration> CreateNewEmbassyRegistrationApplication(Empty request, ServerCallContext context)
        {
            entEmbassyRegistration lentEmbassyRegistration = new entEmbassyRegistration();
            try
            {
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
                blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                lblEmbassyRegistration.CreateNewEmbassyRegistration();

                return Task.FromResult(lbusEmbassyRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]

        public override Task<entEmbassyRegistration> SaveEmbassyRegistrationBasicInformation(entEmbassyRegistration request, ServerCallContext context)
        {
            try
            {
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();

                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyRegistration.GetBus(request);
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                    lblEmbassyRegistration.SaveEmbassyRegistrationBasicInfo();
                    if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusEmbassyRegistration.GetProto());

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entEmbassyRegistration> SaveEmbassyRegistrationPrimaryContact(entEmbassyRegistrationContacts request, ServerCallContext context)
        {
            try
            {
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();

                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts = new busEmbassyRegistrationContacts();
                    lbusEmbassyRegistrationContacts.GetBus(request);
                    DBInfo.iDBInfo.BeginTransaction();
                    if (lbusEmbassyRegistrationContacts.idoBase.embassy_registration_id > 0)
                    {
                        lbusEmbassyRegistration.idoBase.embassy_registration_id = lbusEmbassyRegistrationContacts.idoBase.embassy_registration_id;
                        blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                        lblEmbassyRegistration.SaveEmbassyRegistrationPrimaryContact(lbusEmbassyRegistrationContacts);
                        if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
                        {
                            DBInfo.iDBInfo.EndTransaction();
                        }
                        else
                        {
                            DBInfo.iDBInfo.RollbackTransaction();
                        }
                    }
                }
                return Task.FromResult(lbusEmbassyRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entEmbassyRegistration> LoadEmbassyRegistrationApplicationforPreview(entLongData request, ServerCallContext context)
        {
            try
            {
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
                if (request != null && request.Data > 0)
                {
                    lbusEmbassyRegistration.idoBase.embassy_registration_id = request.Data;
                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                    lblEmbassyRegistration.LoadEmbassyRegistrationWithAllChilds();
                }
                return Task.FromResult(lbusEmbassyRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfEmbassyEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmbassyRegistration.idoBase.email_id = request.Data;
                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                    lblEmbassyRegistration.CheckIfEmbassyEmailAlreadyExists();

                    if (lbusEmbassyRegistration.errorMsgList != null && lbusEmbassyRegistration.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmbassyRegistration.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfEmbassyMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmbassyRegistration.idoBase.contact_number = request.Data;
                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                    lblEmbassyRegistration.CheckIfEmbassyMobileAlreadyExists();

                    if (lbusEmbassyRegistration.errorMsgList != null && lbusEmbassyRegistration.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmbassyRegistration.errorMsgList[0].errorMsg;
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
        public override Task<entDDL> LoadAllDocumentsForEmbassyRegistration(Empty request, ServerCallContext context)
        {
            try
            {
                entDDL lentDDL = new entDDL();

                PortalRegistrationLogic lEmbassyRegistrationLogic = new PortalRegistrationLogic();
                entLongData lentLongData = new entLongData();
                lentLongData.Data = (long)EmbassyRegistrationConstants.EmbassyRegistration.document_type_id;

                lentDDL = lEmbassyRegistrationLogic.LoadAllEnaledDocumentfromConfig(lentLongData);
                return Task.FromResult(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfEmbassyPrimaryContactEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts = new busEmbassyRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmbassyRegistrationContacts.idoBase.contact_mail_id = request.Data;
                    blEmbassyRegistrationContact lblEmbassyRegistrationContacts = new blEmbassyRegistrationContact(lbusEmbassyRegistrationContacts);
                    lblEmbassyRegistrationContacts.CheckPrimaryContactEmailifAlreadyExists();

                    if (lbusEmbassyRegistrationContacts.errorMsgList != null && lbusEmbassyRegistrationContacts.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmbassyRegistrationContacts.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfEmbassyPrimaryContactMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts = new busEmbassyRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmbassyRegistrationContacts.idoBase.contact_phone_number = request.Data;
                    blEmbassyRegistrationContact lblEmbassyRegistrationContacts = new blEmbassyRegistrationContact(lbusEmbassyRegistrationContacts);
                    lblEmbassyRegistrationContacts.CheckPrimaryContactContactNumberifAlreadyExists();

                    if (lbusEmbassyRegistrationContacts.errorMsgList != null && lbusEmbassyRegistrationContacts.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmbassyRegistrationContacts.errorMsgList[0].errorMsg;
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
        public override Task<entEmbassyRegistration> SubmitEmbassyRegistrationApplication(entEmbassyRegistration request, ServerCallContext context)
        {
            try
            {
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();

                if (request != null)
                {
                    lbusEmbassyRegistration.GetBus(request);

                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);

                    lblEmbassyRegistration.SumbitandEmbassyRegistration();
                    if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
                    {
                        //if (lbusEmbassyRegistration.idoBase.Folder_Id > 0)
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
                return Task.FromResult(lbusEmbassyRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entEmbassyRegistration> ApplyForEmbassyRegistrationVerification(entEmbassyRegistration request, ServerCallContext context)
        {
            try
            {
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();

                if (request != null)
                {
                    lbusEmbassyRegistration.GetBus(request);

                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);

                    lblEmbassyRegistration.UpdateRegistrationtoVerificationAndWorkflow();
                    if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
                    {

                        DBInfo.iDBInfo.EndTransaction();

                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusEmbassyRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entEmbassyRegistrationDocument> UploadSingleDocument(entEmbassyRegistrationDocument request, ServerCallContext context)
        {
            entEmbassyRegistrationDocument lentEmbassyRegistrationDocument = new entEmbassyRegistrationDocument();
            try
            {
                busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument = new busEmbassyRegistrationDocument();
                lbusEmbassyRegistrationDocument.GetBus(request);
                blEmbassyRegistrationDocument lblEmbassyRegistrationDocument = new blEmbassyRegistrationDocument(lbusEmbassyRegistrationDocument);

                if (request != null && request.EmbassyRegistrationId > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    lblEmbassyRegistrationDocument.SaveEmbassyRegistrationDocument();
                    busEmbassyRegistrationDocument libusEmbassyRegistrationDocument = lblEmbassyRegistrationDocument.ibusEmbassyRegistrationDocument;
                    if (lbusEmbassyRegistrationDocument.errorMsgList == null || lbusEmbassyRegistrationDocument.errorMsgList.Count == 0)
                    {
                        if (lbusEmbassyRegistrationDocument.idoBase.comment == "Y")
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
                return Task.FromResult(lblEmbassyRegistrationDocument.ibusEmbassyRegistrationDocument.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData3> CheckEmbassyRegistrationStatusCheck(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData3 lentStringData = new entStringData3();
                busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts = new busEmbassyRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(new busEmbassyRegistration());
                    lentStringData = lblEmbassyRegistration.CheckEmbassyRegistrationStatusCheck(request.Data);

                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entByteData> PrintAppliedEmbassyRegistrationApplication(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
                    lbusEmbassyRegistration.idoBase.embassy_registration_id = request.Data;
                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                    byte[] larray = lblEmbassyRegistration.PrintSumbittedEmbassyRegistrationApplication();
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
        public override Task<entStringData> ValidateEmbassyRegistrationpasswordLinkExpiredorNot(entLongData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                    lbusEmbassyContacts.idoBase.embassy_contact_id = request.Data;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lentStringData.Data = lblEmbassyContacts.ValidateEmbassyRegistrationpasswordLinkExpiredorNot();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        [AllowAnonymous]
        public override Task<entEmbassyContacts> ValidateEmbassyRegistrationOTP(entLongStringData request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if (request != null && request.Data > 0 && !string.IsNullOrWhiteSpace(request.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyContacts.idoBase.embassy_contact_id = request.Data;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.ValidateEmbassyRegistrationOTP(request.Data1);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyContacts.GetProto());
        }
        [AllowAnonymous]
        public override Task<entEmbassyContacts> VerifyOTPForEmbassyLogin(entStringData3 request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if(request != null && request.Data1 != null && request.Data2!= null && request.Data3 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyContacts.idoBase.contact_mail_id = request.Data2;
                    lbusEmbassyContacts.idoBase.temp_otp = Convert.ToInt32(request.Data3);
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.VerifyOTPForEmbassyLogin(request.Data1);
                }
                
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entEmbassyContacts> EmbassyPasswordCreation(entEmbassyContacts request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyContacts.GetBus(request);
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.EmbassyPasswordCreation(request.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyContacts.GetProto());
        }

        #region Login

        [AllowAnonymous]
        public override Task<entStringData> ValidateEmbassyNoforLogin(entStringData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null)
                {
                    busEmbassy lbusEmbassy = new busEmbassy();
                    lbusEmbassy.idoBase.embassy_no = request.Data;
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    lentStringData.Data = lblEmbassy.ValidateEmbassyNoforLogin();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        [AllowAnonymous]
        public override Task<entStringData> ValidateEmbassyNoandMailforLogin(entStringData3 request, ServerCallContext context)
        {
            ApplicationWrapper.SetStaticUserInfo();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null)
                {
                    busEmbassy lbusEmbassy = new busEmbassy();
                    busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassy.idoBase.embassy_no = request.Data1;
                    lbusEmbassyContacts.idoBase.verified_email_id = request.Data2;
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    lentStringData.Data = lblEmbassy.ValidateEmbassyNoandMailforLogin(lbusEmbassyContacts);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        //[AllowAnonymous]
        //public override Task<entStringData> ValidateEmbassyNoandMailPasswordforLogin(entPortalLogin request, ServerCallContext context)
        //{
        //    entStringData lentStringData = new entStringData();
        //    try
        //    {
        //        if (request != null)
        //        {
        //            busEmbassy lbusEmbassy = new busEmbassy();
        //            blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
        //            lentStringData.Data = lblEmbassy.ValidateEmbassyNoandMailPasswordforLogin(request);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lentStringData);
        //}

        //[AllowAnonymous]
        //public override Task<entEmbassyContacts> AuthenticateEmbassy(entStringData request, ServerCallContext context)
        //{
        //    busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
        //    try
        //    {
        //        if (request != null)
        //        {
        //            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
        //            lbusEmbassyContacts.idoBase.verified_email_id = request.Data;
        //            blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
        //            lblEmbassyContacts.AuthenticateEmbassy();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lbusEmbassyContacts.GetProto());
        //}


        [AllowAnonymous]
        public override Task<entEmbassyContacts> AuthenticateEmbassywithCaptcha(entPortalLogin request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    busEmbassy lbusEmbassy = new busEmbassy();
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    lbusEmbassyContacts = lblEmbassy.ValidateEmbassyNoandMailPasswordforLogin(request);
                    if (lbusEmbassyContacts != null && (lbusEmbassyContacts.errorMsgList == null || lbusEmbassyContacts.errorMsgList.Count == 0))
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.EmbassyPortalUserLoginID),
                            user_serial_id = lbusEmbassyContacts.idoBase.embassy_contact_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_embassy_value,
                        };
                    string jsonuser = JsonUtility.SerializeObject(userdata);
                    lbusEmbassyContacts.idoBase.token = StorageService.GenerateJWT(jsonuser,MasterConstants.EmbassyPortalUserLoginID);

                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase.retry_password_count > 0)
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
            return Task.FromResult(lbusEmbassyContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entEmbassy> ValidateEmbassy2FAOTP(entLongStringData request, ServerCallContext context)
        {
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    busEmbassyContacts lbusEmbassyContacts = lblEmbassy.Validate2FAOTP(request.Data1, request.Data);
                    if (lbusEmbassy.errorMsgList == null || lbusEmbassy.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.EmbassyPortalUserLoginID),
                            user_serial_id = lbusEmbassyContacts.idoBase.embassy_contact_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_embassy_value,
                        };
                        string jsonuser = JsonUtility.SerializeObject(userdata);
                        lbusEmbassy.idoBase.token = StorageService.GenerateJWT(jsonuser, MasterConstants.EmbassyPortalUserLoginID);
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
            return Task.FromResult(lbusEmbassy.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> SentOTPforEmbassyForgetPassword(entStringData3 request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data1) && !string.IsNullOrWhiteSpace(request.Data2))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.SentOTPforFogetPassword(request.Data1, request.Data2);
                    lentLongData.Data = lbusEmbassyContacts.idoBase.embassy_contact_id;
                    if (lbusEmbassyContacts.errorMsgList == null || lbusEmbassyContacts.errorMsgList.Count == 0)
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
        public override Task<entEmbassyContacts> ValidateOTPforEmbassyForgetPassword(entLongStringData request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusEmbassyContacts.idoBase.embassy_contact_id = request.Data;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.ValidateForgetPasswordOTP(request.Data1);
                    if (lbusEmbassyContacts.errorMsgList == null || lbusEmbassyContacts.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusEmbassyContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> ResentOTPforEmbassyLogin(entLongData request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.ResentOTPforEmbassy(request.Data);
                    lentLongData.Data = lbusEmbassyContacts.idoBase.embassy_contact_id;
                    if (lbusEmbassyContacts.errorMsgList == null || lbusEmbassyContacts.errorMsgList.Count == 0)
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
        public override Task<entLongData> ResentOTPforEmbassyContactLogin(entStringData3 request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data1 != null && request.Data2 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyContacts.idoBase.contact_mail_id = request.Data2;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.ResentOTPforEmbassyContactLogin(request.Data1);
                    lentLongData.Data = lbusEmbassyContacts.idoBase.embassy_contact_id;
                    if (lbusEmbassyContacts.errorMsgList == null || lbusEmbassyContacts.errorMsgList.Count == 0)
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
        public override Task<entLongData> Resent2FACodeforEmbassyLogin(entLongData request, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.ResentCodeforEmbassy2FA(request.Data);
                    lentLongData.Data = lbusEmbassyContacts.idoBase.embassy_contact_id;
                    if (lbusEmbassyContacts.errorMsgList == null || lbusEmbassyContacts.errorMsgList.Count == 0)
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
        public override Task<entStringData> CheckIfEmbassyTinNumberAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmbassyDocuments.idoBase.document_ref_no = request.Data;
                    blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(lbusEmbassyDocuments);
                    lblEmbassyDocuments.CheckIfEmbassyTinNumberAlreadyExists();

                    if (lbusEmbassyDocuments.errorMsgList != null && lbusEmbassyDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmbassyDocuments.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfEmbassyBRNNumberAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusEmbassyDocuments.idoBase.document_ref_no = request.Data;
                    blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(lbusEmbassyDocuments);
                    lblEmbassyDocuments.CheckIfEmbassyBRNNumberAlreadyExists();

                    if (lbusEmbassyDocuments.errorMsgList != null && lbusEmbassyDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmbassyDocuments.errorMsgList[0].errorMsg;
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



        #region ResendLinkForEmbassyRegistrationPassword
        [AllowAnonymous]
        public override async Task<entEmbassyContacts> ResendLinkForEmbassyRegistrationPassword(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if (aentLongData != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyContacts.idoBase.embassy_contact_id = aentLongData.Data;

                    lbusEmbassyContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.ResendLinkForembassyContact();

                }
                return lbusEmbassyContacts.GetProto();

            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }
        #endregion

        #region SendMailForEmbassyForgetReferenceNUmber

        [AllowAnonymous]
        public override Task<entStringData> SendMailForEmbassyForgetReferenceNUmber(entStringData3 request, ServerCallContext context)
        {
            busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data1) && !string.IsNullOrWhiteSpace(request.Data2)  && !string.IsNullOrWhiteSpace(request.Data3))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(lbusEmbassyDocuments);
                    lblEmbassyDocuments.SendMailForEmbassyForgetReferenceNUmber(request.Data1, request.Data2,request.Data3);

                    if (lbusEmbassyDocuments.errorMsgList != null && lbusEmbassyDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusEmbassyDocuments.errorMsgList[0].errorMsg;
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

    }
}
