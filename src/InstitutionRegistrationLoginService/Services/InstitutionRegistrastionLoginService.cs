
using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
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
namespace InstitutionRegistraionLoginService
{

    [Authorize]
    public class InstitutionRegistrastionLoginService :InstitutionEntityService.InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceBase
    {
        public InstitutionRegistrastionLoginService(IHttpContextAccessor context)
        {
            //context.HttpContext.GetJWT();
        }

        [AllowAnonymous]
        public override Task<entDDLData> GetInitialDataInstitutionRegistration(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = InstitutionRegistrationConstants.InstitutionRegistration.industry_type_id + ","
     + InstitutionRegistrationConstants.InstitutionRegistration.organization_type_id + "," + InstitutionRegistrationConstants.InstitutionRegistration.status_id + "," +
     InstitutionRegistrationConstants.InstitutionRegistration.search_status_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionIndustryType", InstitutionRegistrationConstants.InstitutionRegistration.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionOrganizationType", InstitutionRegistrationConstants.InstitutionRegistration.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionStatus", InstitutionRegistrationConstants.InstitutionRegistration.status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionSearchStatus", InstitutionRegistrationConstants.InstitutionRegistration.search_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistforMessage("DDL_Message", InstitutionRegistrationConstants.MessageConstants.FromMessage_no, InstitutionRegistrationConstants.MessageConstants.ToMessage_no);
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
        public override Task<entInstitutionRegistration> CreateNewInstitutionRegistrationApplication(Empty request, ServerCallContext context)
        {
            entInstitutionRegistration lentInstitutionRegistration = new entInstitutionRegistration();
            try
            {
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
                blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                lblInstitutionRegistration.CreateNewInstitutionRegistration();

                return Task.FromResult(lbusInstitutionRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]

        public override Task<entInstitutionRegistration> SaveInstitutionRegistrationBasicInformation(entInstitutionRegistration request, ServerCallContext context)
        {
            try
            {
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();

                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionRegistration.GetBus(request);
                    DBInfo.iDBInfo.BeginTransaction();
                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                    lblInstitutionRegistration.SaveInstitutionRegistrationBasicInfo();
                    if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusInstitutionRegistration.GetProto());

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entInstitutionRegistration> SaveInstitutionRegistrationPrimaryContact(entInstitutionRegistrationContacts request, ServerCallContext context)
        {
            try
            {
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();

                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts = new busInstitutionRegistrationContacts();
                    lbusInstitutionRegistrationContacts.GetBus(request);
                    DBInfo.iDBInfo.BeginTransaction();
                    if (lbusInstitutionRegistrationContacts.idoBase.institution_registration_id > 0)
                    {
                        lbusInstitutionRegistration.idoBase.institution_registration_id = lbusInstitutionRegistrationContacts.idoBase.institution_registration_id;
                        blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                        lblInstitutionRegistration.SaveInstitutionRegistrationPrimaryContact(lbusInstitutionRegistrationContacts);
                        if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
                        {
                            DBInfo.iDBInfo.EndTransaction();
                        }
                        else
                        {
                            DBInfo.iDBInfo.RollbackTransaction();
                        }
                    }
                }
                return Task.FromResult(lbusInstitutionRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entInstitutionRegistration> LoadInstitutionRegistrationApplicationforPreview(entLongData request, ServerCallContext context)
        {
            try
            {
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
                if (request != null && request.Data > 0)
                {
                    lbusInstitutionRegistration.idoBase.institution_registration_id = request.Data;
                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                    lblInstitutionRegistration.LoadInstitutionRegistrationWithAllChilds();
                }
                return Task.FromResult(lbusInstitutionRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfInstitutionEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusInstitutionRegistration.idoBase.email_id = request.Data;
                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                    lblInstitutionRegistration.CheckIfInstitutionEmailAlreadyExists();

                    if (lbusInstitutionRegistration.errorMsgList != null && lbusInstitutionRegistration.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusInstitutionRegistration.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfInstitutionMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusInstitutionRegistration.idoBase.contact_number = request.Data;
                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                    lblInstitutionRegistration.CheckIfInstitutionMobileAlreadyExists();

                    if (lbusInstitutionRegistration.errorMsgList != null && lbusInstitutionRegistration.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusInstitutionRegistration.errorMsgList[0].errorMsg;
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
        public override Task<entDDL> LoadAllDocumentsForInstitutionRegistration(Empty request, ServerCallContext context)
        {
            try
            {
                entDDL lentDDL = new entDDL();

                PortalRegistrationLogic lInstitutionRegistrationLogic = new PortalRegistrationLogic();
                entLongData lentLongData = new entLongData();
                lentLongData.Data = (long)InstitutionRegistrationConstants.InstitutionRegistration.document_type_id;

                lentDDL = lInstitutionRegistrationLogic.LoadAllEnaledDocumentfromConfig(lentLongData);
                return Task.FromResult(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckIfInstitutionPrimaryContactEmailAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts = new busInstitutionRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusInstitutionRegistrationContacts.idoBase.contact_mail_id = request.Data;
                    blInstitutionRegistrationContact lblInstitutionRegistrationContacts = new blInstitutionRegistrationContact(lbusInstitutionRegistrationContacts);
                    lblInstitutionRegistrationContacts.CheckPrimaryContactEmailifAlreadyExists();

                    if (lbusInstitutionRegistrationContacts.errorMsgList != null && lbusInstitutionRegistrationContacts.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusInstitutionRegistrationContacts.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfInstitutionPrimaryContactMobileAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts = new busInstitutionRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusInstitutionRegistrationContacts.idoBase.contact_phone_number = request.Data;
                    blInstitutionRegistrationContact lblInstitutionRegistrationContacts = new blInstitutionRegistrationContact(lbusInstitutionRegistrationContacts);
                    lblInstitutionRegistrationContacts.CheckPrimaryContactContactNumberifAlreadyExists();

                    if (lbusInstitutionRegistrationContacts.errorMsgList != null && lbusInstitutionRegistrationContacts.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusInstitutionRegistrationContacts.errorMsgList[0].errorMsg;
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
        public override Task<entInstitutionRegistration> SubmitInstitutionRegistrationApplication(entInstitutionRegistration request, ServerCallContext context)
        {
            try
            {
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();

                if (request != null)
                {
                    lbusInstitutionRegistration.GetBus(request);

                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);

                    lblInstitutionRegistration.SumbitandInstitutionRegistration();
                    if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
                    {
                        //if (lbusInstitutionRegistration.idoBase.Folder_Id > 0)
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
                return Task.FromResult(lbusInstitutionRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entInstitutionRegistration> ApplyForInstitutionRegistrationVerification(entInstitutionRegistration request, ServerCallContext context)
        {
            try
            {
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();

                if (request != null)
                {
                    lbusInstitutionRegistration.GetBus(request);

                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);

                    lblInstitutionRegistration.UpdateRegistrationtoVerificationAndWorkflow();
                    if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
                    {

                        DBInfo.iDBInfo.EndTransaction();

                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusInstitutionRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        [AllowAnonymous]
        public override Task<entInstitutionRegistrationDocument> UploadSingleDocument(entInstitutionRegistrationDocument request, ServerCallContext context)
        {
            entInstitutionRegistrationDocument lentInstitutionRegistrationDocument = new entInstitutionRegistrationDocument();
            try
            {
                busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument = new busInstitutionRegistrationDocument();
                lbusInstitutionRegistrationDocument.GetBus(request);
                blInstitutionRegistrationDocument lblInstitutionRegistrationDocument = new blInstitutionRegistrationDocument(lbusInstitutionRegistrationDocument);

                if (request != null && request.InstitutionRegistrationId > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();

                    lblInstitutionRegistrationDocument.SaveInstitutionRegistrationDocument();
                    busInstitutionRegistrationDocument libusInstitutionRegistrationDocument = lblInstitutionRegistrationDocument.ibusInstitutionRegistrationDocument;
                    if (lbusInstitutionRegistrationDocument.errorMsgList == null || lbusInstitutionRegistrationDocument.errorMsgList.Count == 0)
                    {
                        if (lbusInstitutionRegistrationDocument.idoBase.comment == "Y")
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
                return Task.FromResult(lblInstitutionRegistrationDocument.ibusInstitutionRegistrationDocument.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entStringData3> CheckInstitutionRegistrationStatusCheck(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData3 lentStringData = new entStringData3();
                busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts = new busInstitutionRegistrationContacts();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(new busInstitutionRegistration());
                    lentStringData = lblInstitutionRegistration.CheckInstitutionRegistrationStatusCheck(request.Data);

                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        [AllowAnonymous]
        public override Task<entByteData> PrintAppliedInstitutionRegistrationApplication(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
                    lbusInstitutionRegistration.idoBase.institution_registration_id = request.Data;
                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                    byte[] larray = lblInstitutionRegistration.PrintSumbittedInstitutionRegistrationApplication();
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
        public override Task<entStringData> ValidateInstitutionRegistrationpasswordLinkExpiredorNot(entLongData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                    lbusInstitutionContacts.idoBase.institution_contact_id = request.Data;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lentStringData.Data = lblInstitutionContacts.ValidateInstitutionRegistrationpasswordLinkExpiredorNot();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        [AllowAnonymous]
        public override Task<entInstitutionContacts> ValidateInstitutionRegistrationOTP(entLongStringData request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if (request != null && request.Data > 0 && !string.IsNullOrWhiteSpace(request.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionContacts.idoBase.institution_contact_id = request.Data;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.ValidateInstitutionRegistrationOTP(request.Data1);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionContacts.GetProto());
        }
        [AllowAnonymous]
        public override Task<entInstitutionContacts> VerifyOTPForInstitutionLogin(entStringData3 request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if(request != null && request.Data1 != null && request.Data2!= null && request.Data3 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionContacts.idoBase.contact_mail_id = request.Data2;
                    lbusInstitutionContacts.idoBase.temp_otp = Convert.ToInt32(request.Data3);
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.VerifyOTPForInstitutionLogin(request.Data1);
                }
                
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entInstitutionContacts> InstitutionPasswordCreation(entInstitutionContacts request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionContacts.GetBus(request);
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.InstitutionPasswordCreation(request.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionContacts.GetProto());
        }

        #region Login

        [AllowAnonymous]
        public override Task<entStringData> ValidateInstitutionNoforLogin(entStringData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null)
                {
                    busInstitution lbusInstitution = new busInstitution();
                    lbusInstitution.idoBase.institution_no = request.Data;
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    lentStringData.Data = lblInstitution.ValidateInstitutionNoforLogin();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        [AllowAnonymous]
        public override Task<entStringData> ValidateInstitutionNoandMailforLogin(entStringData3 request, ServerCallContext context)
        {
            ApplicationWrapper.SetStaticUserInfo();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null)
                {
                    busInstitution lbusInstitution = new busInstitution();
                    busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitution.idoBase.institution_no = request.Data1;
                    lbusInstitutionContacts.idoBase.verified_email_id = request.Data2;
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    lentStringData.Data = lblInstitution.ValidateInstitutionNoandMailforLogin(lbusInstitutionContacts);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        //[AllowAnonymous]
        //public override Task<entStringData> ValidateInstitutionNoandMailPasswordforLogin(entPortalLogin request, ServerCallContext context)
        //{
        //    entStringData lentStringData = new entStringData();
        //    try
        //    {
        //        if (request != null)
        //        {
        //            busInstitution lbusInstitution = new busInstitution();
        //            blInstitution lblInstitution = new blInstitution(lbusInstitution);
        //            lentStringData.Data = lblInstitution.ValidateInstitutionNoandMailPasswordforLogin(request);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lentStringData);
        //}

        //[AllowAnonymous]
        //public override Task<entInstitutionContacts> AuthenticateInstitution(entStringData request, ServerCallContext context)
        //{
        //    busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
        //    try
        //    {
        //        if (request != null)
        //        {
        //            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
        //            lbusInstitutionContacts.idoBase.verified_email_id = request.Data;
        //            blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
        //            lblInstitutionContacts.AuthenticateInstitution();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lbusInstitutionContacts.GetProto());
        //}


        [AllowAnonymous]
        public override Task<entInstitutionContacts> AuthenticateInstitutionwithCaptcha(entPortalLogin request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    busInstitution lbusInstitution = new busInstitution();
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    lbusInstitutionContacts = lblInstitution.ValidateInstitutionNoandMailPasswordforLogin(request);
                    if (lbusInstitutionContacts.errorMsgList == null || lbusInstitutionContacts.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.InstitutionPortalUserLoginID),
                            user_serial_id = lbusInstitutionContacts.idoBase.institution_contact_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_institution_value,
                        };
                    string jsonuser = JsonUtility.SerializeObject(userdata);
                    lbusInstitutionContacts.idoBase.token = StorageService.GenerateJWT(jsonuser,MasterConstants.InstitutionPortalUserLoginID);

                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase.retry_password_count > 0)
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
            return Task.FromResult(lbusInstitutionContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entInstitution> ValidateInstitution2FAOTP(entLongStringData request, ServerCallContext context)
        {
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    busInstitutionContacts lbusInstitutionContacts = lblInstitution.Validate2FAOTP(request.Data1, request.Data);
                    if (lbusInstitution.errorMsgList == null || lbusInstitution.errorMsgList.Count == 0)
                    {
                        JWTUserData userdata = new JWTUserData
                        {
                            user_login_id = (MasterConstants.InstitutionPortalUserLoginID),
                            user_serial_id = lbusInstitutionContacts.idoBase.institution_contact_id,
                            Login_Type = PermitApplicationConstants.PermitApplication.applied_by_institution_value,
                        };
                        string jsonuser = JsonUtility.SerializeObject(userdata);
                        lbusInstitution.idoBase.token = StorageService.GenerateJWT(jsonuser, MasterConstants.InstitutionPortalUserLoginID);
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
            return Task.FromResult(lbusInstitution.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> SentOTPforInstitutionForgetPassword(entStringData3 request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data1) && !string.IsNullOrWhiteSpace(request.Data2))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.SentOTPforFogetPassword(request.Data1, request.Data2);
                    lentLongData.Data = lbusInstitutionContacts.idoBase.institution_contact_id;
                    if (lbusInstitutionContacts.errorMsgList == null || lbusInstitutionContacts.errorMsgList.Count == 0)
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
        public override Task<entInstitutionContacts> ValidateOTPforInstitutionForgetPassword(entLongStringData request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusInstitutionContacts.idoBase.institution_contact_id = request.Data;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.ValidateForgetPasswordOTP(request.Data1);
                    if (lbusInstitutionContacts.errorMsgList == null || lbusInstitutionContacts.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusInstitutionContacts.GetProto());
        }

        [AllowAnonymous]
        public override Task<entLongData> ResentOTPforInstitutionLogin(entLongData request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.ResentOTPforInstitution(request.Data);
                    lentLongData.Data = lbusInstitutionContacts.idoBase.institution_contact_id;
                    if (lbusInstitutionContacts.errorMsgList == null || lbusInstitutionContacts.errorMsgList.Count == 0)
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
        public override Task<entLongData> ResentOTPforInstitutionContactLogin(entStringData3 request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data1 != null && request.Data2 != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionContacts.idoBase.contact_mail_id = request.Data2;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.ResentOTPforInstitutionContactLogin(request.Data1);
                    lentLongData.Data = lbusInstitutionContacts.idoBase.institution_contact_id;
                    if (lbusInstitutionContacts.errorMsgList == null || lbusInstitutionContacts.errorMsgList.Count == 0)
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
        public override Task<entLongData> Resent2FACodeforInstitutionLogin(entLongData request, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            entLongData lentLongData = new entLongData();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.ResentCodeforInstitution2FA(request.Data);
                    lentLongData.Data = lbusInstitutionContacts.idoBase.institution_contact_id;
                    if (lbusInstitutionContacts.errorMsgList == null || lbusInstitutionContacts.errorMsgList.Count == 0)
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
        public override Task<entStringData> CheckIfInstitutionTinNumberAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusInstitutionDocuments.idoBase.document_ref_no = request.Data;
                    blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(lbusInstitutionDocuments);
                    lblInstitutionDocuments.CheckIfInstitutionTinNumberAlreadyExists();

                    if (lbusInstitutionDocuments.errorMsgList != null && lbusInstitutionDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusInstitutionDocuments.errorMsgList[0].errorMsg;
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
        public override Task<entStringData> CheckIfInstitutionBRNNumberAlreadyExists(entStringData request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lbusInstitutionDocuments.idoBase.document_ref_no = request.Data;
                    blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(lbusInstitutionDocuments);
                    lblInstitutionDocuments.CheckIfInstitutionBRNNumberAlreadyExists();

                    if (lbusInstitutionDocuments.errorMsgList != null && lbusInstitutionDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusInstitutionDocuments.errorMsgList[0].errorMsg;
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



        #region ResendLinkForInstitutionRegistrationPassword
        [AllowAnonymous]
        public override async Task<entInstitutionContacts> ResendLinkForInstitutionRegistrationPassword(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if (aentLongData != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionContacts.idoBase.institution_contact_id = aentLongData.Data;

                    lbusInstitutionContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.ResendLinkForinstitutionContact();

                }
                return lbusInstitutionContacts.GetProto();

            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }
        #endregion

        #region SendMailForInstitutionForgetReferenceNUmber

        [AllowAnonymous]
        public override Task<entStringData> SendMailForInstitutionForgetReferenceNUmber(entStringData3 request, ServerCallContext context)
        {
            busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data1) && !string.IsNullOrWhiteSpace(request.Data2)  && !string.IsNullOrWhiteSpace(request.Data3))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(lbusInstitutionDocuments);
                    lblInstitutionDocuments.SendMailForInstitutionForgetReferenceNUmber(request.Data1, request.Data2,request.Data3);

                    if (lbusInstitutionDocuments.errorMsgList != null && lbusInstitutionDocuments.errorMsgList.Count > 0)
                    {
                        lentStringData.Data = lbusInstitutionDocuments.errorMsgList[0].errorMsg;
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
