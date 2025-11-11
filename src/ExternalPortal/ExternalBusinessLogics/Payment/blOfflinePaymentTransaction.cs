using AdminUtility;
using ApplicationObjects;
using ApplicationConstants;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Office2013.Drawing;
using DocumentFormat.OpenXml.Wordprocessing;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.BusinessLogic;
using Microsoft.VisualBasic;
using PaymentInterface.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blOfflinePaymentTransaction : blBase
    {
        public blOfflinePaymentTransaction(busOfflinePaymentTransaction abusOfflinePaymentTransaction) : base(abusOfflinePaymentTransaction)
        {
            ibusOfflinePaymentTransaction = abusOfflinePaymentTransaction;
            iDLBase = new dlBase(abusOfflinePaymentTransaction.idoBase);
        }

        public busOfflinePaymentTransaction ibusOfflinePaymentTransaction { get; set; }


        private void AddOfflinePaymentTransactionSetErrorMsg(int aMessageNo, string ParameterValue = null)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                luMessage.errorMsgType = messageType.Error;
                if (ibusOfflinePaymentTransaction.errorMsgList == null)
                    ibusOfflinePaymentTransaction.errorMsgList = new List<uMessage>();
                if (!string.IsNullOrEmpty(ParameterValue))
                {
                    if (luMessage.errorMsg.Contains("{0}"))
                    {
                        luMessage.errorMsg = string.Format(luMessage.errorMsg, ParameterValue);
                    }
                }
                ibusOfflinePaymentTransaction.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
        }

        public void SaveOfflinePaymentTransaction()
        {
            ibusOfflinePaymentTransaction.errorMsgList = new List<uMessage>();
            try
            {
                if (ibusOfflinePaymentTransaction != null && ibusOfflinePaymentTransaction.idoBase != null)
                {
                    ValidateMandatoryField();

                    if (ibusOfflinePaymentTransaction.errorMsgList == null || ibusOfflinePaymentTransaction.errorMsgList.Count == 0  )
                    {

                        if (ibusOfflinePaymentTransaction.pentDocumentFile.DocumentFileId == 0)
                        {
                            srvMasterServiceUtility lsrvMasterServiceUtility = new srvMasterServiceUtility();
                            ibusOfflinePaymentTransaction.pentDocumentFile = lsrvMasterServiceUtility.SaveDocumentFile(ibusOfflinePaymentTransaction.pentDocumentFile);
                        }

                        if (ibusOfflinePaymentTransaction.pentDocumentFile.DocumentFileId > 0)
                        {
                            ibusOfflinePaymentTransaction.idoBase.document_id = ibusOfflinePaymentTransaction.pentDocumentFile.DocumentFileId;


                            blBase lblBase = new blBase(ibusOfflinePaymentTransaction);
                            lblBase.Save();

                            if (ibusOfflinePaymentTransaction.idoBase.is_payment_verified == "Y")
                            {
                                if (!IsValidUserForVerification())
                                {
                                    uMessage luMessage = new uMessage();
                                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5001);
                                    luMessage.errorMsgType = messageType.Error;
                                    ibusOfflinePaymentTransaction.errorMsgList.Add(luMessage);
                                    ibusOfflinePaymentTransaction.infoMessge = new uMessage();
                                    DBInfo.iDBInfo.RollbackTransaction();
                                }
                                else
                                {
                                    GenerateReceiptForPayment();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public bool IsValidUserForVerification()
        {
            try
            {
                string UserLoginid = DBInfo.iDBInfo.iUserInfo.userLoginID;

                entUserList lentUserList = new entUserList();
                lentUserList = AdminWrapper.GetUsersByConfiguredGroup(ApplicationConstants.PaymentConstants.PaymentVerification.Config.RefNo_Config_ID,
                    PaymentConstants.PaymentVerification.Config.RefNo_Config_Constatnt, PaymentConstants.PaymentVerification.Config.RefNo_Config_MetaData);
                if (lentUserList.IlstUser.Count > 0)
                {

                    entUser LentUse = lentUserList.IlstUser.Where(X => X.UserLoginId == UserLoginid).FirstOrDefault();
                    if (LentUse != null)
                    {
                        return true;

                    }
                    else
                    {
                        return false;
                    }

                }


            }
            catch (Exception)
            {

                throw;
            }
            return false;

        }
        public bool IsValidUserForOfflinePaymentVerification()
        {
            try
            {
                string UserLoginid = DBInfo.iDBInfo.iUserInfo.userLoginID;

                entUserList lentUserList = new entUserList();
                lentUserList = AdminWrapper.GetUsersByConfiguredGroup(ApplicationConstants.PaymentConstants.PaymentVerification.Config.OffPy_Config_ID,
                    PaymentConstants.PaymentVerification.Config.OffPy_Config_Constatnt, PaymentConstants.PaymentVerification.Config.OffPy_Config_MetaData);
                if (lentUserList.IlstUser.Count > 0)
                {

                    entUser LentUse = lentUserList.IlstUser.Where(X => X.UserLoginId == UserLoginid).FirstOrDefault();
                    if (LentUse != null)
                    {
                        return true;

                    }
                    else
                    {
                        return false;
                    }

                }


            }
            catch (Exception)
            {

                throw;
            }
            return false;

        }



        //public bool IsValidUserForVerification()
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    try
        //    {
        //        string UserLoginid = DBInfo.iDBInfo.iUserInfo.userLoginID;

        //        entUserList lentUserList = new entUserList();
        //        lentUserList = AdminWrapper.GetUsersByConfiguredGroup(PaymentConstants.PaymentVerification.Config.RefNo_Config_ID,
        //            PaymentConstants.PaymentVerification.Config.RefNo_Config_Constatnt, PaymentConstants.PaymentVerification.Config.RefNo_Config_MetaData);
        //        if (lentUserList.IlstUser.Count > 0)
        //        {
        //            foreach (entUser user in lentUserList.IlstUser)
        //            {
        //                if(user.UserLoginId == UserLoginid)
        //                {
        //                    return true;
        //                }
        //                else
        //                {
        //                    return false;

        //                }
        //            }
        //        }
        //        return false;

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }

        //}


        public void OpenOfflinePaymentTransaction()
        {
            try
            {
                if (ibusOfflinePaymentTransaction.idoBase != null && ibusOfflinePaymentTransaction.idoBase.offline_payment_transaction_id > 0)
                {
                    Open();

                    if (ibusOfflinePaymentTransaction.idoBase.document_id > 0)
                    {
                        srvMasterServiceUtility lsrvMasterServiceUtility = new srvMasterServiceUtility();
                        long DocumentfileId = ibusOfflinePaymentTransaction.idoBase.document_id;
                        ibusOfflinePaymentTransaction.pentDocumentFile = lsrvMasterServiceUtility.OpenDocumentFileWithContent(DocumentfileId);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ValidateMandatoryField()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ibusOfflinePaymentTransaction.idoBase.source_ref_value))
                {
                    AddOfflinePaymentTransactionSetErrorMsg(PaymentConstants.OfflinePaymentTransaction.Message.is_Mandatory, PaymentConstants.OfflinePaymentTransaction.Label.SOURCE_REF_VALUE);
                }
                if (ibusOfflinePaymentTransaction.idoBase.source_primary_key == 0)
                {
                    AddOfflinePaymentTransactionSetErrorMsg(PaymentConstants.OfflinePaymentTransaction.Message.is_Mandatory, PaymentConstants.OfflinePaymentTransaction.Label.source_primary_key);
                }
                if (ibusOfflinePaymentTransaction.idoBase.transaction_amount == 0)
                {
                    AddOfflinePaymentTransactionSetErrorMsg(PaymentConstants.OfflinePaymentTransaction.Message.is_Mandatory, PaymentConstants.OfflinePaymentTransaction.Label.transaction_amount);
                }
                if (string.IsNullOrWhiteSpace(ibusOfflinePaymentTransaction.idoBase.account_name))
                {
                    AddOfflinePaymentTransactionSetErrorMsg(PaymentConstants.OfflinePaymentTransaction.Message.is_Mandatory, PaymentConstants.OfflinePaymentTransaction.Label.account_name);
                }
                if (string.IsNullOrWhiteSpace(ibusOfflinePaymentTransaction.idoBase.bank_name))
                {
                    AddOfflinePaymentTransactionSetErrorMsg(PaymentConstants.OfflinePaymentTransaction.Message.is_Mandatory, PaymentConstants.OfflinePaymentTransaction.Label.BANK_NAME);
                }
                if (string.IsNullOrWhiteSpace(ibusOfflinePaymentTransaction.idoBase.account_number))
                {
                    AddOfflinePaymentTransactionSetErrorMsg(PaymentConstants.OfflinePaymentTransaction.Message.is_Mandatory, PaymentConstants.OfflinePaymentTransaction.Label.ACCOUNT_NUMBER);
                }
                if (string.IsNullOrWhiteSpace(ibusOfflinePaymentTransaction.idoBase.narration))
                {
                    AddOfflinePaymentTransactionSetErrorMsg(PaymentConstants.OfflinePaymentTransaction.Message.is_Mandatory, PaymentConstants.OfflinePaymentTransaction.Label.NARRATION);

                }
                if (ibusOfflinePaymentTransaction.idoBase.flag_is_internal == "true")
                {
                    if (!IsValidUserForOfflinePaymentVerification())
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5002);
                        luMessage.errorMsgType = messageType.Error;
                        ibusOfflinePaymentTransaction.errorMsgList.Add(luMessage);
                        ibusOfflinePaymentTransaction.infoMessge = new uMessage();
                    }

                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void GenerateReceiptForPayment()
        {
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails = new busPermitApplicationPaymentDetails();
            try
            {
                lbusPermitApplicationPaymentDetails = GetAppicationFeesAmountDetails();

                ApplicationWrapper.SetUserInfo();
                busReceipt lbusReceipt = new busReceipt();
                bool isExists = new blReceipt(lbusReceipt).CheckAndSetIfReceiptExistsByPermitApplication(ibusOfflinePaymentTransaction.idoBase.source_primary_key);
                if (!isExists)
                {
                    lbusReceipt.idoBase.receipt_no = GeneratePaymentReceiptReferenceNO();
                }
                lbusReceipt.idoBase.permit_application_id = ibusOfflinePaymentTransaction.idoBase.source_primary_key;
                lbusReceipt.idoBase.receipt_date = DateTime.Now;
                lbusReceipt.idoBase.payment_mode_id = PaymentConstants.Receipt.Config.Payent_mode_ID;
                lbusReceipt.idoBase.payment_mode_value = PaymentConstants.Receipt.Config.Payent_mode_Config_Constatnt;
                lbusReceipt.idoBase.transaction_no = "";
                lbusReceipt.idoBase.bank_name = ibusOfflinePaymentTransaction.idoBase.bank_name;
                lbusReceipt.idoBase.permit_type_id = lbusPermitApplicationPaymentDetails.permit_type_id;
                lbusReceipt.idoBase.permit_type_value = lbusPermitApplicationPaymentDetails.permit_type_value;
                lbusReceipt.idoBase.permit_processing_fee = lbusPermitApplicationPaymentDetails.appication_fees;
                lbusReceipt.idoBase.permit_issuing_fee = lbusPermitApplicationPaymentDetails.issuance_fees;
                lbusReceipt.idoBase.permit_issuing_tax_fee = lbusPermitApplicationPaymentDetails.issuance_fees_tax;
                lbusReceipt.idoBase.permit_processing_tax_fee = lbusPermitApplicationPaymentDetails.application_fees_tax;
                lbusReceipt.idoBase.total_paid_amount = lbusPermitApplicationPaymentDetails.total_amount;
                lbusReceipt.idoBase.cashier_name = AdminWrapper.GetUserFullNameByUserLoginId(DBInfo.iDBInfo.iUserInfo.UserName);
                lbusReceipt.idoBase.tin_no = AdminWrapper.GetMetadataValueBasedonMetadataName(PaymentConstants.Receipt.Config.receipt_tin_ID, PaymentConstants.Receipt.Config.receipt_tin_value, PaymentConstants.Receipt.Config.receipt_tin_meta_data);
                lbusReceipt.idoBase.receipt_type = PaymentConstants.Receipt.Config.Customer_Copy;
                lbusReceipt.idoBase.cheque_no = ibusOfflinePaymentTransaction.idoBase.narration;


                blReceipt lblReceipt = new blReceipt(lbusReceipt);
                lblReceipt.SaveReceipt();

                if (lbusReceipt.idoBase.receipt_id > 0)
                {
                    if (ibusOfflinePaymentTransaction.ibusReceipt == null)
                    {
                        ibusOfflinePaymentTransaction.ibusReceipt = new busReceipt();
                    }
                    ibusOfflinePaymentTransaction.ibusReceipt = lbusReceipt;

                    new blWorkPermitApplication(new busPermitApplication()).UpdatePermitApplicationAfterPayment(lbusReceipt.idoBase.permit_application_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }


        public busPermitApplicationPaymentDetails GetAppicationFeesAmountDetails()
        {
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails = new busPermitApplicationPaymentDetails();
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_LoadPermitApplicationPaymentDetails",
                   new string[] { "@PERMIT_APPLICATION_ID" }, new object[] { ibusOfflinePaymentTransaction.idoBase.source_primary_key });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0 && ldataset.Tables[0] != null && ldataset.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow ldatarow in ldataset.Tables[0].Rows)
                    {
                        if (ldatarow["PERMIT_APPLICATION_ID"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_application_id = Convert.ToInt64(ldatarow["PERMIT_APPLICATION_ID"]);
                        if (ldatarow["PERMIT_APPLICATION_NO"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_application_no = Convert.ToString(ldatarow["PERMIT_APPLICATION_NO"]);
                        if (ldatarow["PERMIT_NUMBER"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_number = Convert.ToString(ldatarow["PERMIT_NUMBER"]);
                        if (ldatarow["DATE_OF_BIRTH"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.date_of_birth = Convert.ToString(ldatarow["DATE_OF_BIRTH"]);
                        if (ldatarow["PASSPORT_NUMBER"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.passport_number = Convert.ToString(ldatarow["PASSPORT_NUMBER"]);
                        if (ldatarow["APPLICANT_NAME"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.applicant_name = Convert.ToString(ldatarow["APPLICANT_NAME"]);
                        if (ldatarow["APPLICATION_TYPE_DESCRIPTION"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.application_type_description = Convert.ToString(ldatarow["APPLICATION_TYPE_DESCRIPTION"]);
                        if (ldatarow["PERMIT_TYPE_DESCRIPTION"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_type_description = Convert.ToString(ldatarow["PERMIT_TYPE_DESCRIPTION"]);
                        if (ldatarow["PERMIT_CATEGORY_DESCRIPTION"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_category_description = Convert.ToString(ldatarow["PERMIT_CATEGORY_DESCRIPTION"]);
                        if (ldatarow["APPLIED_DATE"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.applied_date = Convert.ToDateTime(ldatarow["APPLIED_DATE"]);
                        if (ldatarow["STATUS_DESCRIPTION"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.status_description = Convert.ToString(ldatarow["STATUS_DESCRIPTION"]);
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

                        if (ldatarow["PERMIT_TYPE_VALUE"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_type_value = Convert.ToString(ldatarow["PERMIT_TYPE_VALUE"]);

                        if (ldatarow["PERMIT_TYPE_ID"] != DBNull.Value)
                            lbusPermitApplicationPaymentDetails.permit_type_id = Convert.ToInt32(ldatarow["PERMIT_TYPE_ID"]);

                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplicationPaymentDetails;
        }

        static object _RefNoNoLock = new object();
        public string GeneratePaymentReceiptReferenceNO()
        {
            _RefNoNoLock = new object();
            string ref_no = string.Empty;
            try
            {
                lock (_RefNoNoLock)
                {
                    DataSet dt = dlBase.SelectSP(PaymentConstants.Receipt.SP_Name.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { PaymentConstants.Receipt.Config.RefNo_Config_ID, PaymentConstants.Receipt.Config.RefNo_Config_Constatnt, PaymentConstants.Receipt.Config.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ref_no = dt.Tables[0].Rows[0][0].ToString();
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ref_no;
        }


        public busOnlinePaymentResponse MovedToApplicationInProgressAfterPaymentSuccess(long permit_application_no)
        {
            busOnlinePaymentResponse lbusOnlinePaymentResponse = new busOnlinePaymentResponse();
            try
            {
                string quesry = @"select * from  APP_IMMIGRATION_PAYMENT_TRANSACTION with(nolock) where PAYMENT_RESPONSE_CODE_VALUE ='SUCSS' and SOURCE_PRIMARY_KEY = @SOURCE_PRIMARY_KEY order by 1 desc";

                DataTable ldttable = dlBase.Select(quesry, new string[] { "@SOURCE_PRIMARY_KEY" }, new object[] { permit_application_no });


                if (ldttable != null && ldttable.Rows.Count > 0)
                {
                    DataRow ldatarow = ldttable.Rows[0]; // get first row

                    if (ldatarow["SOURCE_PRIMARY_KEY"] != DBNull.Value)
                    {
                        lbusOnlinePaymentResponse.source_primary_key = Convert.ToInt64(ldatarow["SOURCE_PRIMARY_KEY"]);
                    }
                    if (ldatarow["TRANSACTION_INITIATION_TIME"] != DBNull.Value)
                    {
                        lbusOnlinePaymentResponse.transaction_date = Convert.ToString(ldatarow["TRANSACTION_INITIATION_TIME"]);
                    }
                    if (ldatarow["PAYMENT_TRANSACTION_NO"] != DBNull.Value)
                    {
                        lbusOnlinePaymentResponse.transactionno = Convert.ToString(ldatarow["PAYMENT_TRANSACTION_NO"]);
                    }
                    if (ldatarow["PROVIDER_TYPE_VALUE"] != DBNull.Value)
                    {
                        lbusOnlinePaymentResponse.bank_name = Convert.ToString(ldatarow["PROVIDER_TYPE_VALUE"]);
                    }
                    if (ldatarow["NARRATION"] != DBNull.Value)
                    {
                        lbusOnlinePaymentResponse.narration = Convert.ToString(ldatarow["NARRATION"]);
                    }
                }
 
                
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusOnlinePaymentResponse;
        }
    }
}

