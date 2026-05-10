using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Google.Protobuf;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using PaymentInterface.BusinessLogics;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata;

namespace ExternalBusinessLogics
{
    public class blReceipt : blBase
    {
        public blReceipt(busReceipt abusReceipt) : base(abusReceipt)
        {
            ibusReceipt = abusReceipt;
        }
        public busReceipt ibusReceipt { get; set; }
        public void SaveReceipt()
        {
            try
            {
                if (ibusReceipt != null && ibusReceipt.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }
        public override busBase AfterSave()
        {
            GeneratePaymentTransactionReceipt();
            return base.AfterSave();
        }
        public busPermitApplicationPaymentDetails GeneratePaymentTransactionReceipt(bool sendMail = true)
        {
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails = new busPermitApplicationPaymentDetails();
            byte[] Byte = { };
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_GenerateReciptForPayment", new string[] { "@RECIPT_ID", "@RECEIPT_TYPE" }, new object[]
                          { ibusReceipt.idoBase.receipt_id,ibusReceipt.idoBase.receipt_type });

                if (ldataset.Tables != null && ldataset.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow ldatarow in ldataset.Tables[0].Rows)
                    {
                        if (ldatarow["PERMIT_APPLICATION_NO"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_application_no = Convert.ToString(ldatarow["PERMIT_APPLICATION_NO"]);
                        if (ldatarow["APPLIED_DATE"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.applied_date = Convert.ToDateTime(ldatarow["APPLIED_DATE"]);
                        if (ldatarow["RECEIPT_NO"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.receipt_no = Convert.ToString(ldatarow["RECEIPT_NO"]);
                        if (ldatarow["RECEIPT_DATE"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.receipt_date = Convert.ToDateTime(ldatarow["RECEIPT_DATE"]);
                        if (ldatarow["PAYMENT_MODE"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.payment_mode = Convert.ToString(ldatarow["PAYMENT_MODE"]);

                        if (ldatarow["APPLICANT_NAME"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.applicant_name = Convert.ToString(ldatarow["APPLICANT_NAME"]);
                        if (ldatarow["PERMIT_TYPE_DESCRIPTION"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_type_description = Convert.ToString(ldatarow["PERMIT_TYPE_DESCRIPTION"]);
                        if (ldatarow["APPLICATION_FEES_DESCRIPTION"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.application_fees_description = Convert.ToString(ldatarow["APPLICATION_FEES_DESCRIPTION"]);
                        if (ldatarow["APPICATION_FEES"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.appication_fees = Convert.ToDecimal(ldatarow["APPICATION_FEES"]);
                        if (ldatarow["APPICATION_FEES_TAX"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.application_fees_tax = Convert.ToDecimal(ldatarow["APPICATION_FEES_TAX"]);
                        if (ldatarow["ISSUANCE_FEES_DESCRIPTION"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.issuance_fees_description = Convert.ToString(ldatarow["ISSUANCE_FEES_DESCRIPTION"]);
                        if (ldatarow["ISSUANCE_FEES"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.issuance_fees = Convert.ToDecimal(ldatarow["ISSUANCE_FEES"]);
                        if (ldatarow["TOTAL_AMOUNT"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.total_amount = Convert.ToDecimal(ldatarow["TOTAL_AMOUNT"]);

                        if (ldatarow["ISSUANCE_FEES_TAX"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.issuance_fees_tax = Convert.ToDecimal(ldatarow["ISSUANCE_FEES_TAX"]);

                        if (ldatarow["CASHIER_NAME"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.cashier_name = Convert.ToString(ldatarow["CASHIER_NAME"]);

                        if (ldatarow["TIN_NO"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.tin_no = Convert.ToString(ldatarow["TIN_NO"]);

                        if (ldatarow["EMAIL_ID"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.email_id = Convert.ToString(ldatarow["EMAIL_ID"]);

                        if (ldatarow["PERMIT_APPLICATION_ID"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_application_id = Convert.ToInt64(ldatarow["PERMIT_APPLICATION_ID"]);


                        if (ldatarow["PERMIT_CATEGORY_VALUE"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_catagory_value = Convert.ToString(ldatarow["PERMIT_CATEGORY_VALUE"]);

                        if (ldatarow["TRANSACTION_FEES"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.transaction_fees = Convert.ToDecimal(ldatarow["TRANSACTION_FEES"]);

                        if (ldatarow["TOTAL_PAYMENT"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.total_payment = Convert.ToDecimal(ldatarow["TOTAL_PAYMENT"]);
                    }

                    if (ldataset.Tables != null && ldataset.Tables[1].Rows.Count > 0)
                    {
                        foreach (DataRow ldatarow in ldataset.Tables[1].Rows)
                        {
                            if (ldatarow["PAYMENT_AMOUNT_IN_WORDS"] != DBNull.Value)
                                lbusPermitApplicationPaymentDetails.payment_amount_in_words = Convert.ToString(ldatarow["PAYMENT_AMOUNT_IN_WORDS"]);
                        }
                    }

                    using (ExternalTemplateService lExternalTemplateService = new ExternalTemplateService())
                    {
                        Byte = lExternalTemplateService.GeneratePaymentTransactionReceipt(ldataset);
                        if (Byte != null && sendMail)
                        {
                            entStringData1 lentStringData1 = GetEmailIdtoSendPaymentReceipt(lbusPermitApplicationPaymentDetails.permit_application_id);

                            SendMailPaymentTransactionReceipt(lbusPermitApplicationPaymentDetails.applicant_name, lbusPermitApplicationPaymentDetails.permit_application_no, Byte, lentStringData1, lbusPermitApplicationPaymentDetails.permit_catagory_value);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return lbusPermitApplicationPaymentDetails;
        }
        public entStringData1 GetEmailIdtoSendPaymentReceipt(long PermitapplicationId)
        {
            entStringData1 lentStringData1 = new entStringData1();
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_GetEmailIdtoSendPaymentReceipt", new string[] { "@PERMIT_APPLICATION_ID" }, new object[]
                          { PermitapplicationId });
                if (ldataset != null && ldataset.Tables[0].Rows.Count > 0)
                {
                    lentStringData1.Data = ldataset.Tables[0].Rows[0][0].ToString();
                }
                if (ldataset != null && ldataset.Tables[1].Rows.Count > 0)
                {
                    lentStringData1.Data1 = ldataset.Tables[1].Rows[0][0].ToString();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

            return lentStringData1;
        }
        public void SendMailPaymentTransactionReceipt(string applicant_name, string permit_application_no, byte[] viewResult, entStringData1 aentStringData1,string permit_catagory_value)
        {
            cdoPermitApplication lcdoPermitApplication = new cdoPermitApplication();
            string CC_Email_id = string.Empty;
            string basePath = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(aentStringData1.Data))
                {
                    string istrFolderName = string.Empty;
                    istrFolderName = "PermitApplicationPaymentReceipt";
                    basePath = AdminWrapper.GetAttachmentFolderPath();
                    //basePath = "D:\\GitHub\\FID\\FID_Application\\SourceCode\\Work\\Files";
                    basePath = basePath + istrFolderName;


                    basePath = Galaxy.Common.CommonUtil.GetPlatformFilePath(basePath);

                    if (!Directory.Exists(basePath))
                    {
                        Directory.CreateDirectory(basePath);
                    }
                    string file_name = permit_application_no + ".pdf";
                    using (FileStream fileStr = new FileStream(Path.Join(basePath, file_name), FileMode.OpenOrCreate, FileAccess.ReadWrite))
                    {
                        fileStr.Write(viewResult, 0, viewResult.Length);
                    }
                    if (!string.IsNullOrWhiteSpace(basePath))
                    {
                        basePath = Galaxy.Common.CommonUtil.GetPlatformFilePath(Path.Join(basePath, file_name));
                    }
                    DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = new List<string>();
                    paramerters.Add(applicant_name);
                    paramerters.Add(permit_application_no);
                    List<string> attachmentFolderPath = new List<string>();
                    attachmentFolderPath.Add(basePath);

                    lcdoPermitApplication = dlBase.Select<cdoPermitApplication>(new string[] { "PERMIT_APPLICATION_NO" }, new string[] { "=" }, new object[] { permit_application_no }).FirstOrDefault();

                    if (!string.IsNullOrWhiteSpace(aentStringData1.Data1))
                    {
                        CC_Email_id = aentStringData1.Data1;
                    }
                    if(permit_catagory_value == "CITZN")
                    {
                        EmailWrapper.SendEmail(aentStringData1.Data, paramerters, EmailTemplatesConstants.CitizenshipPaymentReceiptMail, DBInfo.iDBInfo.iUserInfo, attachmentFolderPath, CC_Email_id);
                    }
                    else if (permit_catagory_value == "PIUPL")
                    {
                        EmailWrapper.SendEmail(aentStringData1.Data, paramerters, EmailTemplatesConstants.PIUpliftPayment, DBInfo.iDBInfo.iUserInfo, attachmentFolderPath, CC_Email_id);
                    }
                    else if (permit_catagory_value == "VISPR" && lcdoPermitApplication.application_type_value == "NEW")
                    {
                        EmailWrapper.SendEmail(aentStringData1.Data, paramerters, EmailTemplatesConstants.PaymentPayment, DBInfo.iDBInfo.iUserInfo, attachmentFolderPath, CC_Email_id);
                    }
                    else
                    {
                        EmailWrapper.SendEmail(aentStringData1.Data, paramerters, EmailTemplatesConstants.PermitPaymentReceiptMail, DBInfo.iDBInfo.iUserInfo, attachmentFolderPath, CC_Email_id);
                    }

                        
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public entByteData ViewPaymentTransactionReceipt(entLongStringData aentLongStringData)
        {
            entByteData lentByteData = new entByteData();
            string Applicant_name = string.Empty;
            string Receipt_no = string.Empty;

            byte[] Byte = { };
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_GenerateReciptForPayment",
                          new string[] { "@RECIPT_ID", "@RECEIPT_TYPE" }, new object[]
                          { aentLongStringData.Data,aentLongStringData.Data1 });

                if (ldataset.Tables != null && ldataset.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow lDataRow in ldataset.Tables[0].Rows)
                    {
                        if (lDataRow["RECEIPT_NO"] != DBNull.Value)
                        {
                            Receipt_no = lDataRow["RECEIPT_NO"].ToString();
                        }
                    }
                    if (aentLongStringData.Data > 0 && string.IsNullOrWhiteSpace(aentLongStringData.Data1))
                    {
                        using (ExternalTemplateService lExternalTemplateService = new ExternalTemplateService())
                        {
                            Byte = lExternalTemplateService.GenerateAllTransactionReceipt(ldataset);
                            if (Byte != null)
                            {
                                lentByteData.ByteData = ByteString.CopyFrom(Byte.ToArray());
                                lentByteData.FileName = Receipt_no;
                            }
                        }
                    }
                    else
                    {
                        using (ExternalTemplateService lExternalTemplateService = new ExternalTemplateService())
                        {
                            Byte = lExternalTemplateService.GeneratePaymentTransactionReceipt(ldataset);
                            if (Byte != null)
                            {
                                lentByteData.ByteData = ByteString.CopyFrom(Byte.ToArray());
                                lentByteData.FileName = Receipt_no;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return lentByteData;
        }


        #region Online payment response

        public busPermitApplicationPaymentDetails LoadOnlinePaymentResponseFromURL(string data)
        {
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails = new busPermitApplicationPaymentDetails();
            busOnlinePaymentResponse lbusOnlinePaymentResponse = new busOnlinePaymentResponse();
            try
            {
                string Key = ConfigurationManager.AppSettings["ImmiPaymentGatewayKey"] ?? string.Empty;
                lbusOnlinePaymentResponse = PaymentDecryptor.DecryptOnlinPaymentResponse<busOnlinePaymentResponse>(data, Key);
                if (lbusOnlinePaymentResponse.responsecode == "SUCSS")
                {
                    lbusPermitApplicationPaymentDetails = SaveReceiptForOnlinePayment(lbusOnlinePaymentResponse);
                }
                else
                {
                    lbusPermitApplicationPaymentDetails.permit_application_id = lbusOnlinePaymentResponse.source_primary_key;
                }
                lbusPermitApplicationPaymentDetails.payment_Response = lbusOnlinePaymentResponse.responsecode;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusPermitApplicationPaymentDetails;

        }
        public busPermitApplicationPaymentDetails SaveReceiptForOnlinePayment(busOnlinePaymentResponse abusOnlinePaymentResponse)
        {
            PaymentInterfaceUtility.SetInfoForOnlinePayment();
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails = new busPermitApplicationPaymentDetails();
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails1 = new busPermitApplicationPaymentDetails();
            try
            {
                busOfflinePaymentTransaction lbusOfflinePaymentTransaction = new busOfflinePaymentTransaction();
                lbusOfflinePaymentTransaction.idoBase.source_primary_key = abusOnlinePaymentResponse.source_primary_key;
                blOfflinePaymentTransaction lblOfflinePaymentTransaction = new blOfflinePaymentTransaction(lbusOfflinePaymentTransaction);
                lbusPermitApplicationPaymentDetails = lblOfflinePaymentTransaction.GetAppicationFeesAmountDetails();

                bool exists = CheckAndSetIfReceiptExistsByPermitApplication(abusOnlinePaymentResponse.source_primary_key);
                if (!exists)
                {
                    ibusReceipt.idoBase.receipt_no = lblOfflinePaymentTransaction.GeneratePaymentReceiptReferenceNO();
                }
                ibusReceipt.idoBase.permit_application_id = abusOnlinePaymentResponse.source_primary_key;
                ibusReceipt.idoBase.receipt_date = Convert.ToDateTime(abusOnlinePaymentResponse.transaction_date);
                ibusReceipt.idoBase.payment_mode_id = PaymentConstants.Receipt.Config.Payent_mode_ID;
                ibusReceipt.idoBase.payment_mode_value = PaymentConstants.Receipt.Config.Payent_ONLINE_mode_Config_Constatnt;
                ibusReceipt.idoBase.transaction_no = abusOnlinePaymentResponse.transactionno;
                ibusReceipt.idoBase.bank_name = abusOnlinePaymentResponse.bank_name;
                ibusReceipt.idoBase.permit_type_id = lbusPermitApplicationPaymentDetails.permit_type_id;
                ibusReceipt.idoBase.permit_type_value = lbusPermitApplicationPaymentDetails.permit_type_value;
                ibusReceipt.idoBase.permit_processing_fee = lbusPermitApplicationPaymentDetails.appication_fees;
                ibusReceipt.idoBase.permit_issuing_fee = lbusPermitApplicationPaymentDetails.issuance_fees;
                ibusReceipt.idoBase.permit_issuing_tax_fee = lbusPermitApplicationPaymentDetails.issuance_fees_tax;
                ibusReceipt.idoBase.permit_processing_tax_fee = lbusPermitApplicationPaymentDetails.application_fees_tax;
                ibusReceipt.idoBase.total_paid_amount = lbusPermitApplicationPaymentDetails.total_amount;
                ibusReceipt.idoBase.cashier_name = "System Generated";
                ibusReceipt.idoBase.receipt_type = PaymentConstants.Receipt.Config.Customer_Copy;
                ibusReceipt.idoBase.cheque_no = abusOnlinePaymentResponse.narration;
                ibusReceipt.idoBase.tin_no = AdminWrapper.GetMetadataValueBasedonMetadataName(PaymentConstants.Receipt.Config.receipt_tin_ID, PaymentConstants.Receipt.Config.receipt_tin_value, PaymentConstants.Receipt.Config.receipt_tin_meta_data);

                PaymentInterfaceUtility.SetInfoForOnlinePayment();
                ibusReceipt.userInfo = DBInfo.iDBInfo.iUserInfo;
                new blBase(ibusReceipt).Save();
                if (ibusReceipt.idoBase.receipt_id > 0)
                {
                    if (!exists)
                    {
                        new blWorkPermitApplication(new busPermitApplication()).UpdatePermitApplicationAfterPayment(abusOnlinePaymentResponse.source_primary_key);

                        // new srvWorkPermitApproval().UpdateWorkPermitApplicationStatus(abusOnlinePaymentResponse.source_primary_key);
                    }
                    lbusPermitApplicationPaymentDetails1 = GeneratePaymentTransactionReceipt(exists);
                    lbusPermitApplicationPaymentDetails1.receipt_id = ibusReceipt.idoBase.receipt_id;
                    lbusPermitApplicationPaymentDetails1.cheque_no = ibusReceipt.idoBase.cheque_no;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lbusPermitApplicationPaymentDetails1;
        }
        internal bool CheckAndSetIfReceiptExistsByPermitApplication(long source_primary_key)
        {
            cdoReceipt lcdoReceipt = GetReceiptByPermitApplicationId(source_primary_key);
            if (lcdoReceipt != null && lcdoReceipt.receipt_id > 0)
            {
                ibusReceipt.idoBase.receipt_id = lcdoReceipt.receipt_id;
                Open();
                return true;
            }
            return false;
        }

        internal cdoReceipt GetReceiptByPermitApplicationId(long permit_application_id)
        {
            if (permit_application_id == 0)
                return null;

            return dlBase.Select<cdoReceipt>(new string[] { "permit_application_id" }, new string[] { "=" }, new object[] { permit_application_id }).OrderByDescending(x => x.receipt_id).FirstOrDefault();
        }


        #endregion

        #region Modify Permit Application Permit

        public void OpenReceipt()
        {
            if (ibusReceipt != null && ibusReceipt.idoBase != null && ibusReceipt.idoBase.receipt_id > 0)
            {
                Open();
            }
        }
        public override busBase AfterOpen()
        {
            SetPermitApplicationNo();
            return base.AfterOpen();
        }
        private void SetPermitApplicationNo()
        {
            cdoPermitApplication lcdoPermitApplication = GetPermitApplication(new string[] { "permit_application_id" },
                     new string[] { "=" }, new object[] { ibusReceipt.idoBase.permit_application_id }).OrderByDescending(x => x.permit_application_id).FirstOrDefault();
            if (lcdoPermitApplication != null && lcdoPermitApplication.permit_application_id > 0)
            {
                ibusReceipt.idoBase.permit_application_no = lcdoPermitApplication.permit_application_no;
            }
        }

        public void LoadPaymentReceiptForAlter()
        {
            OpenReceipt();

            if (!string.IsNullOrWhiteSpace(ibusReceipt.idoBase.receipt_no))
            {
                if (ibusReceipt.ientDDL == null)
                    ibusReceipt.ientDDL = new entDDL();

                ibusReceipt.ientDDL = GetValidPermitApplicationForReceiptChange(ibusReceipt.idoBase.permit_application_id);
                ibusReceipt.ientDDL.Key = "DDLPermitApplication";
            }
        }


        private entDDL GetValidPermitApplicationForReceiptChange(long permit_application_id)
        {
            if (permit_application_id <= 0)
                return new entDDL();

            entDDL lentDDL = new entDDL();

            busPermitApplicationReceiptChangeData currentPermitData = GetPermitApplicationByIdOrStatus(ibusReceipt.idoBase.permit_application_id, "").FirstOrDefault();
            if (currentPermitData != null)
            {
                List<busPermitApplicationReceiptChangeData> lstbusPermitApplicationReceiptChangeData = GetPermitApplicationByIdOrStatus(0, PermitApplicationConstants.PermitApplication.application_payment_progress_status_value);

                if (lstbusPermitApplicationReceiptChangeData != null && lstbusPermitApplicationReceiptChangeData.Count > 0)
                {
                    lstbusPermitApplicationReceiptChangeData = lstbusPermitApplicationReceiptChangeData.Where(data => data.nationality_value == currentPermitData.nationality_value &&
                    data.passport_number == currentPermitData.passport_number).ToList();

                    foreach (var obj in lstbusPermitApplicationReceiptChangeData)
                    {
                        entDDLClass lentDDLClass = new entDDLClass();
                        lentDDLClass.Constant = obj.permit_application_no;
                        lentDDLClass.Id = obj.permit_application_id;
                        lentDDL.Value.Add(lentDDLClass);
                    }
                }
            }
            return lentDDL;
        }

        //public static entDDL GetListOfPermitApplicationNo()
        //{
        //    entDDL lentDDL = new entDDL();
        //    try
        //    {
        //        List<cdoPermitApplication> lstcdoPermitApplication = GetPermitApplication(new string[] { "status_value" },
        //            new string[] { "=" }, new object[] { PermitApplicationConstants.PermitApplication.application_payment_progress_status_value }).ToList();

        //        if (lstcdoPermitApplication != null && lstcdoPermitApplication.Count > 0)
        //        {
        //            foreach (var obj in lstcdoPermitApplication)
        //            {
        //                entDDLClass lentDDLClass = new entDDLClass();
        //                lentDDLClass.Constant = obj.permit_application_no;
        //                lentDDLClass.Id = obj.permit_application_id;
        //                lentDDL.Value.Add(lentDDLClass);
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        throw e;
        //    }
        //    return lentDDL;
        //}

        public void AlterPermitApplicationPaymentReceipt()
        {
            if (ibusReceipt.errorMsgList == null)
                ibusReceipt.errorMsgList = new List<uMessage>();

            if (ibusReceipt == null || ibusReceipt.idoBase == null || ibusReceipt.idoBase.receipt_id <= 0)
            {
                AddErrorMsg(0, "Receipt id should be mandatory.");
                return;
            }

            try
            {
                string user_name = GetUserName(ibusReceipt.userInfo);

                if (ValidateReceiptDetails() && ibusReceipt.errorMsgList != null && ibusReceipt.errorMsgList.Count == 0)
                {
                    dlBase.SelectSP("App_Sp_AlterPermitApplicationAndPaymentReceipt", new string[] { "@wrong_app_id", "@correct_app_id", "@mod_by" },
                        new object[] { ibusReceipt.idoBase.permit_application_id, ibusReceipt.idoBase.new_permit_application_id, user_name });

                    new srvWorkPermitApproval().UpdateWorkPermitApplicationStatus(ibusReceipt.idoBase.new_permit_application_id);

                    AddInfoMsg(0, "Application changed successfully");
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                AddErrorMsg(0, e.Message);
            }
        }

        private bool ValidateReceiptDetails()
        {
            if (ibusReceipt.errorMsgList == null)
                ibusReceipt.errorMsgList = new List<uMessage>();

            if (ibusReceipt.idoBase.new_permit_application_id <= 0)
                AddErrorMsg(0, "New permit application no is mandatory.");

            if (!IsValidUserForModifyReceipt())
            {
                AddErrorMsg(0, "The logged-in user is not authorized to modify the receipt.");
            }

            if (ibusReceipt.errorMsgList != null && ibusReceipt.errorMsgList.Count == 0)
                return true;

            return false;
        }

        private static List<cdoPermitApplication> GetPermitApplication(string[] columns, string[] operators, object[] values)
        {
            return dlBase.Select<cdoPermitApplication>(columns, operators, values).ToList();
        }
        #endregion

        internal void AddErrorMsg(int aMessageNo, string msg, params string[] ParameterValue)
        {
            if (ibusReceipt.errorMsgList == null)
                ibusReceipt.errorMsgList = new List<uMessage>();

            try
            {
                uMessage luMessage = new uMessage();
                if (aMessageNo > 0)
                {
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                }
                else
                {
                    luMessage.errorMsg = msg;
                }
                luMessage.errorMsgType = messageType.Error;
                luMessage.errorMsg = string.Format(luMessage.errorMsg, ParameterValue);
                ibusReceipt.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void AddInfoMsg(int aMessageNo, string msg, params string[] ParameterValue)
        {
            if (ibusReceipt.infoMessge == null)
                ibusReceipt.infoMessge = new uMessage();

            try
            {
                uMessage luMessage = new uMessage();
                if (aMessageNo > 0)
                {
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                }
                else
                {
                    luMessage.errorMsg = msg;
                }
                luMessage.errorMsgType = messageType.Information;
                luMessage.errorMsg = string.Format(luMessage.errorMsg, ParameterValue);
                ibusReceipt.infoMessge = luMessage;
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
        }
        internal static string GetUserName(UserInfo userInfo)
        {
            if (userInfo != null)
            {
                return userInfo.userLoginID;
            }

            userInfo = DBInfo.iDBInfo.iUserInfo ?? new UserInfo();
            return userInfo.userLoginID;
        }

        private List<busPermitApplicationReceiptChangeData> GetPermitApplicationByIdOrStatus(long permit_application_id, string status)
        {
            if (permit_application_id <= 0 && string.IsNullOrWhiteSpace(status))
                return null;

            string text = PermitPaymentConstQuery.GetPermitApplicationByIdOrStatus(permit_application_id, status);

            DataTable dataTable = dlBase.Select(text, new string[] { }, new object[] { });
            return GetListOfPermitApplicationReceiptDataFromDataTable(dataTable);
        }
        private List<busPermitApplicationReceiptChangeData> GetListOfPermitApplicationReceiptDataFromDataTable(DataTable dt)
        {
            if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
            {
                List<busPermitApplicationReceiptChangeData> lstbusPermitApplicationReceiptChangeData = new List<busPermitApplicationReceiptChangeData>();
                foreach (DataRow row in dt.Rows)
                {
                    busPermitApplicationReceiptChangeData lbusPermitApplicationReceiptChangeData = new busPermitApplicationReceiptChangeData();
                    if (row["PERMIT_APPLICATION_ID"] != DBNull.Value)
                    {
                        lbusPermitApplicationReceiptChangeData.permit_application_id = Convert.ToInt64(row["PERMIT_APPLICATION_ID"]);
                    }
                    if (row["PERMIT_APPLICATION_NO"] != DBNull.Value)
                    {
                        lbusPermitApplicationReceiptChangeData.permit_application_no = Convert.ToString(row["PERMIT_APPLICATION_NO"]);
                    }
                    if (row["STATUS_VALUE"] != DBNull.Value)
                    {
                        lbusPermitApplicationReceiptChangeData.status_value = Convert.ToString(row["STATUS_VALUE"]);
                    }
                    if (row["NATIONALITY_VALUE"] != DBNull.Value)
                    {
                        lbusPermitApplicationReceiptChangeData.nationality_value = Convert.ToString(row["NATIONALITY_VALUE"]);
                    }
                    if (row["PASSPORT_NUMBER"] != DBNull.Value)
                    {
                        lbusPermitApplicationReceiptChangeData.passport_number = Convert.ToString(row["PASSPORT_NUMBER"]);
                    }
                    lstbusPermitApplicationReceiptChangeData.Add(lbusPermitApplicationReceiptChangeData);
                }
                return lstbusPermitApplicationReceiptChangeData;
            }
            return null;
        }

        private bool IsValidUserForModifyReceipt()
        {
            try
            {
                string UserLoginid = DBInfo.iDBInfo.iUserInfo.userLoginID;
                entUserList lentUserList = AdminWrapper.GetUsersByConfiguredGroup(ApplicationConstants.PaymentConstants.PaymentVerification.Config.RefNo_Config_ID,
                    PaymentConstants.PaymentVerification.Config.RefNo_Config_Constatnt, PaymentConstants.PaymentVerification.Config.RefNo_Config_MetaData);
                if (lentUserList != null && lentUserList.IlstUser.Count > 0)
                {
                    entUser LentUse = lentUserList.IlstUser.Where(X => X.UserLoginId == UserLoginid).FirstOrDefault();
                    if (LentUse != null && LentUse.UserSerialId > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return false;
        }

        #region Online Payment Transaction Verification 

        public entStringData VerifyOnlinePaymentTransaction(entLongStringData request)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (ValidateOnlinePaymentTransactionVerification(ref lentStringData, request))
                {
                    entStringData paymentInterfaceResponse = new srvPaymentInterface().UpdateOnlinePaymentStatusForManualVerification(request.Data, request.Data1);
                    if (!paymentInterfaceResponse.Msg.HasError)
                    {
                        if(request.Data1 == PaymentConstants.OnlinePayment.PaymentResponseStatus.SUCCESS)
                        {
                            LoadOnlinePaymentResponseFromURL(paymentInterfaceResponse.Data);
                        }
                        lentStringData.Msg.InfoMessage = AddEntInfoMsg("Payment status updated successfully.");
                        return lentStringData;
                    }
                    lentStringData.Msg = paymentInterfaceResponse.Msg;
                }
            }
            catch (Exception e)
            {
                throw;
            }
            return lentStringData;
        }

        private bool ValidateOnlinePaymentTransactionVerification(ref entStringData lentStringData, entLongStringData request)
        {
            lentStringData.Msg = new entIEMessage();

            if (request.Data <= 0)
            {
                lentStringData.Msg.ErrorMessage.Add(AddEntErrorMsg("Online Payment Id should be mandatory."));
            }
            if (string.IsNullOrWhiteSpace(request.Data1))
            {
                lentStringData.Msg.ErrorMessage.Add(AddEntErrorMsg("Status value should be mandatory."));
            }

            if (lentStringData.Msg.ErrorMessage != null && lentStringData.Msg.ErrorMessage.Count <= 0)
                return true;

            return false;
        }

        private entMsgDetail AddEntErrorMsg(string msg)
        {
            entMsgDetail lentMsgDetail = new entMsgDetail();
            lentMsgDetail.MsgDescription = msg;
            lentMsgDetail.MsgType = entMessageType.Error;
            lentMsgDetail.MsgID = (int)entMessageType.Error;
            return lentMsgDetail;
        }
        private entMsgDetail AddEntInfoMsg(string msg)
        {
            entMsgDetail lentMsgDetail = new entMsgDetail();
            lentMsgDetail.MsgDescription = msg;
            lentMsgDetail.MsgType = entMessageType.Information;
            lentMsgDetail.MsgID = (int)entMessageType.Information;
            return lentMsgDetail;
        }
        #endregion

        public busPermitApplicationPaymentDetails MovedToApplicationInProgressAfterPaymentSuccess(long permit_application_no)
        {
            PaymentInterfaceUtility.SetInfoForOnlinePayment();     
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails = new busPermitApplicationPaymentDetails();
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails1 = new busPermitApplicationPaymentDetails();
            busOnlinePaymentResponse lbusOnlinePaymentResponse = new busOnlinePaymentResponse();
            try
            {
                busOfflinePaymentTransaction lbusOfflinePaymentTransaction = new busOfflinePaymentTransaction();
                lbusOfflinePaymentTransaction.idoBase.source_primary_key = permit_application_no;
                blOfflinePaymentTransaction lblOfflinePaymentTransaction = new blOfflinePaymentTransaction(lbusOfflinePaymentTransaction);
                lbusPermitApplicationPaymentDetails = lblOfflinePaymentTransaction.GetAppicationFeesAmountDetails();
                lbusOnlinePaymentResponse = lblOfflinePaymentTransaction.MovedToApplicationInProgressAfterPaymentSuccess(permit_application_no);

                bool exists = CheckAndSetIfReceiptExistsByPermitApplication(lbusOfflinePaymentTransaction.idoBase.source_primary_key);
                if (!exists)
                {
                    ibusReceipt.idoBase.receipt_no = lblOfflinePaymentTransaction.GeneratePaymentReceiptReferenceNO();
                }
                ibusReceipt.idoBase.permit_application_id = lbusOnlinePaymentResponse.source_primary_key;
                ibusReceipt.idoBase.receipt_date = Convert.ToDateTime(lbusOnlinePaymentResponse.transaction_date);
                ibusReceipt.idoBase.payment_mode_id = PaymentConstants.Receipt.Config.Payent_mode_ID;
                ibusReceipt.idoBase.payment_mode_value = PaymentConstants.Receipt.Config.Payent_ONLINE_mode_Config_Constatnt;
                ibusReceipt.idoBase.transaction_no = lbusOnlinePaymentResponse.transactionno;
                ibusReceipt.idoBase.bank_name = AdminWrapper.GetConfigConstDescriptionByConfigIdandConfigConst(5002,lbusOnlinePaymentResponse.bank_name);
                ibusReceipt.idoBase.permit_type_id = lbusPermitApplicationPaymentDetails.permit_type_id;
                ibusReceipt.idoBase.permit_type_value = lbusPermitApplicationPaymentDetails.permit_type_value;
                ibusReceipt.idoBase.permit_processing_fee = lbusPermitApplicationPaymentDetails.appication_fees;
                ibusReceipt.idoBase.permit_issuing_fee = lbusPermitApplicationPaymentDetails.issuance_fees;
                ibusReceipt.idoBase.permit_issuing_tax_fee = lbusPermitApplicationPaymentDetails.issuance_fees_tax;
                ibusReceipt.idoBase.permit_processing_tax_fee = lbusPermitApplicationPaymentDetails.application_fees_tax;
                ibusReceipt.idoBase.total_paid_amount = lbusPermitApplicationPaymentDetails.total_amount;
                ibusReceipt.idoBase.cashier_name = "System Generated";
                ibusReceipt.idoBase.receipt_type = PaymentConstants.Receipt.Config.Customer_Copy;
                ibusReceipt.idoBase.cheque_no = lbusOnlinePaymentResponse.narration;
                ibusReceipt.idoBase.tin_no = AdminWrapper.GetMetadataValueBasedonMetadataName(PaymentConstants.Receipt.Config.receipt_tin_ID, PaymentConstants.Receipt.Config.receipt_tin_value, PaymentConstants.Receipt.Config.receipt_tin_meta_data);

                PaymentInterfaceUtility.SetInfoForOnlinePayment();
                ibusReceipt.userInfo = DBInfo.iDBInfo.iUserInfo;
                new blBase(ibusReceipt).Save();
                if (ibusReceipt.idoBase.receipt_id > 0)
                {
                     new blWorkPermitApplication(new busPermitApplication()).UpdatePermitApplicationAfterPayment(lbusOnlinePaymentResponse.source_primary_key);
                    lbusPermitApplicationPaymentDetails1 = GeneratePaymentTransactionReceipt(exists);
                    lbusPermitApplicationPaymentDetails1.receipt_id = ibusReceipt.idoBase.receipt_id;
                    lbusPermitApplicationPaymentDetails1.cheque_no = ibusReceipt.idoBase.cheque_no;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lbusPermitApplicationPaymentDetails1;
        }
    }
}
