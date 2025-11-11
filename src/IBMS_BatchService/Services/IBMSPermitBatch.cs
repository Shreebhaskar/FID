using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Google.Protobuf.Collections;
using IBMSIntegrationEntity;
using IBMSPermitEntity;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IBMS_BatchService
{
    internal class IBMSPermitBatch
    {
        private bool CheckIfBatchTriggerOrNot()
        {
            try
            {
                string isIBMSPermitBatchNeedToRun = IBMSBatchUtility.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant
                    (IBMSBatchConstants.IBMSBatchConfig.IBMS_BATCH_CONFIG_ID, IBMSBatchConstants.IBMSBatchConfig.IBMS_BATCH_CONST,
                    IBMSBatchConstants.IBMSBatchConfig.IS_IBMS_BATCH_RUN_META);

                if (isIBMSPermitBatchNeedToRun == IBMSBatchConstants.Common.Y)
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                IBMSBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e);
            }

            return false;
        }

        internal void ExecuteIBMSPermitBatch()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    busPermitRequestList lbusPermitRequestList = IBMSPermitData.GetPermitAndApplicationDetails();

                    InsertIntoIBMS(lbusPermitRequestList);
                }
            }
            catch (Exception e)
            {
                IBMSBatchUtility.LogException("Error at ExecuteIBMSPermitBatch() : " + e);
            }
        }

        internal void ExecuteIBMSPermitBatchForExemption()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    busPermitRequestList lbusPermitRequestList = IBMSPermitData.GetPermitAndApplicationDetailsForExemption();

                    InsertIntoIBMS(lbusPermitRequestList);
                }
            }
            catch (Exception e)
            {
                IBMSBatchUtility.LogException("Error at ExecuteIBMSPermitBatch() : " + e);
            }
        }

        #region Exemption 
        internal void ExecuteIBMSBatchProcessExemptionAppication()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    busPermitRequestList lbusPermitRequestList = IBMSPermitData.GetExemptionAndApplicationDetails();

                    InsertIntoIBMSForExemption(lbusPermitRequestList);
                }
            }
            catch (Exception e)
            {
                IBMSBatchUtility.LogException("Error at ExecuteIBMSPermitBatch() : " + e);
            }
        }
        private void InsertIntoIBMSForExemption(busPermitRequestList abusPermitRequestList)
        {
            if (abusPermitRequestList == null)
                return;

            if (abusPermitRequestList.ilstPermitData != null && abusPermitRequestList.ilstPermitData.Count > 0)
            {
                Console.WriteLine("Create Permit : " + abusPermitRequestList.ilstPermitData.Count());

                InsertOrUpdateExemption(abusPermitRequestList.ilstPermitData);
            }
        }

        private void InsertOrUpdateExemption(List<busPermitRequestData> ilstPermitApplicationData)
        {
            if (ilstPermitApplicationData != null && ilstPermitApplicationData.Count > 0)
            {
                foreach (busPermitRequestData lbusPermitRequestData in ilstPermitApplicationData)
                {
                    try
                    {
                        entPermitInfoInput lentPermitInfoInput = GetPermitDetails(lbusPermitRequestData);
                        string requestExemptionData = IBMSBatchUtility.Serialize(lentPermitInfoInput) ?? string.Empty;
                        if (lentPermitInfoInput != null)
                        {
                            entPermitInfo lentPermitInfo = new IBMSServiceEndPoint().GetPermitDetails(lentPermitInfoInput);
                            if(lentPermitInfo != null && lentPermitInfo.PermitList.Count > 0)
                            {
                                entPermitInfoDetails lentPermitInfoDetails=lentPermitInfo.PermitList.Where(x => x.Permitstatus == IBMSBatchConstants.Common.Activestatus).LastOrDefault();

                                if(lentPermitInfoDetails != null)
                                {
                                    DateTime.TryParse(lentPermitInfoDetails.Enddate, out DateTime enddate);
                                    if (enddate < DateTime.Now)
                                    {
                                        lbusPermitRequestData.status = IBMSBatchConstants.Common.Activestatus;

                                        entCreateOrUpdatePermitRequest lentCreateOrUpdatePermitRequest = GetPermit(lbusPermitRequestData);
                                        string requestData = IBMSBatchUtility.Serialize(lentCreateOrUpdatePermitRequest) ?? string.Empty;
                                        if (lentCreateOrUpdatePermitRequest != null)
                                        {
                                            entCreateOrUpdatePermitResponse lentCreateOrUpdatePermitResponse = new IBMSServiceEndPoint().CreateOrUpdatePermit(lentCreateOrUpdatePermitRequest);
                                            if (lentCreateOrUpdatePermitResponse != null && !string.IsNullOrWhiteSpace(lentCreateOrUpdatePermitResponse.Ibmspermitrefno))
                                            {
                                                string data = IBMSBatchUtility.Serialize<entCreateOrUpdatePermitResponse>(lentCreateOrUpdatePermitResponse);
                                                UpdateIbmsResponse.UpdateIbmsResponseDataExemptionStatusChange(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                                                    lbusPermitRequestData.end_point, lentCreateOrUpdatePermitResponse.Ibmspermitrefno, data, ibmsRequestData: requestData, IBMSBatchConstants.Common.N, lbusPermitRequestData.permit_type,lbusPermitRequestData.status);

                                                continue;
                                            }

                                            if (lentCreateOrUpdatePermitResponse != null && lentCreateOrUpdatePermitResponse.Msg != null && lentCreateOrUpdatePermitResponse.Msg.HasError)
                                            {
                                                UpdateIbmsResponse.UpdateIbmsResponseDataExemptionStatusChange(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                                                   lbusPermitRequestData.end_point, "", lentCreateOrUpdatePermitResponse.Msg.ErrorMessage.FirstOrDefault().MsgDescription, ibmsRequestData: requestData, IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type,lbusPermitRequestData.status);
                                            }
                                        }
                                        UpdateIbmsResponse.UpdateIbmsResponseDataExemptionStatusChange(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                                            lbusPermitRequestData.end_point, "", "Mandatory field missing.", ibmsRequestData: requestData, IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type, lbusPermitRequestData.status);
                                    }
                                }
                            }
                        }     
                    }
                    catch (Exception e)
                    {
                        UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                            lbusPermitRequestData.end_point, "", $"Error at CheckAndUpdatePermitData() ==>" + e, ibmsRequestData: "", IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type);
                    }
                }
            }
        }


        private entPermitInfoInput GetPermitDetails(busPermitRequestData lbusPermitRequestData)
        {
            if (CheckMandatoryForPermitDetailRequestData(lbusPermitRequestData))
                return null;

            // need to add DMSApplicationRefNo,MainAppDependant
            return new entPermitInfoInput()
            {
                PassportNo = lbusPermitRequestData.passport_no,
                Nationality = lbusPermitRequestData.nationality,
                FirstName = lbusPermitRequestData.first_name,
                LastName = lbusPermitRequestData.last_name,
                DateOfBirth = lbusPermitRequestData.date_of_birth,
            };
        }

        private bool CheckMandatoryForPermitDetailRequestData(busPermitRequestData abusPermitRequestData)
        {
            if (abusPermitRequestData == null || string.IsNullOrWhiteSpace(abusPermitRequestData.date_of_birth) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.passport_no) || string.IsNullOrWhiteSpace(abusPermitRequestData.nationality) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.first_name) || string.IsNullOrWhiteSpace(abusPermitRequestData.last_name))
            {
                return true;
            }
            return false;
        }

        #endregion




        private void InsertIntoIBMS(busPermitRequestList abusPermitRequestList)
        {
            if (abusPermitRequestList == null)
                return;

            if (abusPermitRequestList.ilstPermitApplicationData != null && abusPermitRequestList.ilstPermitApplicationData.Count > 0)
            {
                Console.WriteLine("Create Permit Application : "+abusPermitRequestList.ilstPermitApplicationData.Count());
                InsertPermitApplication(abusPermitRequestList.ilstPermitApplicationData);
            }

            if (abusPermitRequestList.ilstPermitData != null && abusPermitRequestList.ilstPermitData.Count > 0)
            {
                Console.WriteLine("Create Permit : " + abusPermitRequestList.ilstPermitData.Count());

                InsertOrUpdatePermit(abusPermitRequestList.ilstPermitData);
            }
        }

        #region Permit Application

        private void InsertPermitApplication(List<busPermitRequestData> ilstPermitApplicationData)
        {
            if (ilstPermitApplicationData != null && ilstPermitApplicationData.Count > 0)
            {
                foreach (busPermitRequestData lbusPermitRequestData in ilstPermitApplicationData)
                {
                    try
                    {
                        entCreatePermitApplicationRequest lentCreatePermitInput = GetPermitApplication(lbusPermitRequestData);
                        string requestData = IBMSBatchUtility.Serialize(lentCreatePermitInput)?? string.Empty;
                        if (lentCreatePermitInput != null)
                        {
                            entCreatePermitApplicationResponse lentCreatePermitApplicationResponse = new IBMSServiceEndPoint().CreatePermitApplication(lentCreatePermitInput);
                            if (lentCreatePermitApplicationResponse != null && !string.IsNullOrWhiteSpace(lentCreatePermitApplicationResponse.IbmsPermitRefNo))
                            {
                                string data = IBMSBatchUtility.Serialize<entCreatePermitApplicationResponse>(lentCreatePermitApplicationResponse);
                                string ibmsRefNo = string.Empty;
                                if(lbusPermitRequestData.applicant_type == IBMSBatchConstants.IBMSBatchConfig.Primary_Applicant)
                                {
                                    ibmsRefNo = lentCreatePermitApplicationResponse.IbmsPermitRefNo;
                                }
                                else if (lbusPermitRequestData.applicant_type == IBMSBatchConstants.IBMSBatchConfig.Dependent_Applicant)
                                {
                                    ibmsRefNo = lentCreatePermitApplicationResponse.IbmsdependantPermitRefNo;
                                }

                                UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                                    lbusPermitRequestData.end_point, ibmsRefNo, data,ibmsRequestData: requestData, IBMSBatchConstants.Common.N,lbusPermitRequestData.permit_type);
                                continue;
                            }
                            UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                            lbusPermitRequestData.end_point, "", lentCreatePermitApplicationResponse.Msg.ErrorMessage.FirstOrDefault().MsgDescription,
                           ibmsRequestData: requestData,hasError: IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type);
                        }
                        UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                            lbusPermitRequestData.end_point, "", "Mandatory field missing.", ibmsRequestData: requestData,hasError: IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type);
                    }
                    catch (Exception e)
                    {
                        UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                            lbusPermitRequestData.end_point, "", $"Error at CheckAndUpdatePermitApplicationData() ==>" + e,ibmsRequestData : "",
                           hasError: IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type);
                    }
                }
            }
        }
        private entCreatePermitApplicationRequest GetPermitApplication(busPermitRequestData lbusPermitRequestData)
        {
            if (CheckMandatoryForPermitApplicationRequestData(lbusPermitRequestData))
                return null;

            return new entCreatePermitApplicationRequest()
            {
                DmsapplicationRefNo = lbusPermitRequestData.permit_application_no,
                MainAppDependant = lbusPermitRequestData.applicant_type,
                PassportNo = lbusPermitRequestData.passport_no,
                Nationality = lbusPermitRequestData.nationality,
                PassportExpiryDate = lbusPermitRequestData.passport_expiry_date,
                FirstName = lbusPermitRequestData.first_name,
                LastName = lbusPermitRequestData.last_name,
                DateOfBirth = lbusPermitRequestData.date_of_birth,
                Gender = lbusPermitRequestData.gender,
                TransactionType = lbusPermitRequestData.transaction_type,
                PermitType = lbusPermitRequestData.permit_type,
                PermitCategory = lbusPermitRequestData.permit_category,
                LocationCode = lbusPermitRequestData.location_code,
                StartDate = lbusPermitRequestData.start_date,
                EndDate = lbusPermitRequestData.end_date,
                Status = lbusPermitRequestData.status,
            };
        }
        private bool CheckMandatoryForPermitApplicationRequestData(busPermitRequestData abusPermitRequestData)
        {
            if (abusPermitRequestData == null || string.IsNullOrWhiteSpace(abusPermitRequestData.date_of_birth) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.permit_application_no) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.end_date) || string.IsNullOrWhiteSpace(abusPermitRequestData.first_name) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.gender) || string.IsNullOrWhiteSpace(abusPermitRequestData.last_name) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.location_code) || string.IsNullOrWhiteSpace(abusPermitRequestData.applicant_type) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.nationality) || string.IsNullOrWhiteSpace(abusPermitRequestData.passport_expiry_date) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.passport_no) || string.IsNullOrWhiteSpace(abusPermitRequestData.permit_type) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.start_date) || string.IsNullOrWhiteSpace(abusPermitRequestData.status) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.transaction_type)
                )
            {
                return true;
            }
            return false;
        }

        #endregion

        #region Update Permit

        private void InsertOrUpdatePermit(List<busPermitRequestData> ilstPermitApplicationData)
        {
            if (ilstPermitApplicationData != null && ilstPermitApplicationData.Count > 0)
            {
                foreach (busPermitRequestData lbusPermitRequestData in ilstPermitApplicationData)
                {
                    try
                    {
                        entCreateOrUpdatePermitRequest lentCreateOrUpdatePermitRequest = GetPermit(lbusPermitRequestData);
                        string requestData = IBMSBatchUtility.Serialize(lentCreateOrUpdatePermitRequest)?? string.Empty;
                        if (lentCreateOrUpdatePermitRequest != null)
                        {
                            entCreateOrUpdatePermitResponse lentCreateOrUpdatePermitResponse = new IBMSServiceEndPoint().CreateOrUpdatePermit(lentCreateOrUpdatePermitRequest);
                            if (lentCreateOrUpdatePermitResponse != null && !string.IsNullOrWhiteSpace(lentCreateOrUpdatePermitResponse.Ibmspermitrefno))
                            {
                                string data = IBMSBatchUtility.Serialize<entCreateOrUpdatePermitResponse>(lentCreateOrUpdatePermitResponse);
                                UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                                    lbusPermitRequestData.end_point, lentCreateOrUpdatePermitResponse.Ibmspermitrefno, data,ibmsRequestData: requestData, IBMSBatchConstants.Common.N,lbusPermitRequestData.permit_type);

                                continue;
                            }

                            if (lentCreateOrUpdatePermitResponse != null && lentCreateOrUpdatePermitResponse.Msg != null && lentCreateOrUpdatePermitResponse.Msg.HasError)
                            {
                                UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                                   lbusPermitRequestData.end_point, "", lentCreateOrUpdatePermitResponse.Msg.ErrorMessage.FirstOrDefault().MsgDescription,ibmsRequestData: requestData, IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type);
                            }
                        }
                        UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                            lbusPermitRequestData.end_point, "", "Mandatory field missing.",ibmsRequestData: requestData, IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type);
                    }
                    catch (Exception e)
                    {
                        UpdateIbmsResponse.UpdateIbmsResponseData(lbusPermitRequestData.permit_id, lbusPermitRequestData.permit_application_id,
                            lbusPermitRequestData.end_point, "", $"Error at CheckAndUpdatePermitData() ==>" + e,ibmsRequestData: "", IBMSBatchConstants.Common.Y, lbusPermitRequestData.permit_type);
                    }
                }
            }
        }
        private entCreateOrUpdatePermitRequest GetPermit(busPermitRequestData lbusPermitRequestData)
        {
            if (CheckMandatoryForPermitRequestData(lbusPermitRequestData))
                return null;

            // need to add DMSApplicationRefNo,MainAppDependant
            return new entCreateOrUpdatePermitRequest()
            {
                PermitNo = lbusPermitRequestData.ibms_permit_ref_no,
                PassportNo = lbusPermitRequestData.passport_no,
                Nationality = lbusPermitRequestData.nationality,
                PassportExpiryDate = lbusPermitRequestData.passport_expiry_date,
                FirstName = lbusPermitRequestData.first_name,
                LastName = lbusPermitRequestData.last_name,
                DateOfBirth = lbusPermitRequestData.date_of_birth,
                PermitType = lbusPermitRequestData.permit_type,
                StartDate = lbusPermitRequestData.start_date,
                EndDate = lbusPermitRequestData.end_date,
                Gender = lbusPermitRequestData.gender,
                Status = lbusPermitRequestData.status,
            };
        }
        private bool CheckMandatoryForPermitRequestData(busPermitRequestData abusPermitRequestData)
        {
            if (abusPermitRequestData == null || string.IsNullOrWhiteSpace(abusPermitRequestData.date_of_birth) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.end_date) || string.IsNullOrWhiteSpace(abusPermitRequestData.first_name) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.gender) || string.IsNullOrWhiteSpace(abusPermitRequestData.last_name) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.nationality) || string.IsNullOrWhiteSpace(abusPermitRequestData.passport_expiry_date) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.passport_no) || string.IsNullOrWhiteSpace(abusPermitRequestData.ibms_permit_ref_no) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.start_date) || string.IsNullOrWhiteSpace(abusPermitRequestData.status) ||
                string.IsNullOrWhiteSpace(abusPermitRequestData.permit_type)
                )
            {
                return true;
            }
            return false;
        }

        #endregion

    }
    internal static class UpdateIbmsResponse
    {
        internal static void UpdateIbmsResponseData(long permit_id, long permit_application_id, string endPointName, string ibmsPermitRefNo, string IbmsResponse, string ibmsRequestData, string hasError,string permit_type)
        {
            if (hasError == IBMSBatchConstants.Common.N && string.IsNullOrWhiteSpace(ibmsPermitRefNo))
                return;

            if (permit_id > 0 && !string.IsNullOrWhiteSpace(endPointName) && !string.IsNullOrWhiteSpace(IbmsResponse))
            {
                if(permit_type == "EX")
                {
                    IBMSPermitData.UpdateIBMSDataIntoPermitAndPermitApplicationForExemption(permit_id, permit_application_id, endPointName, ibmsPermitRefNo, IbmsResponse, hasError, ibmsRequestData);
                }
                else
                {
                    IBMSPermitData.UpdateIBMSDataIntoPermitAndPermitApplication(permit_id, permit_application_id, endPointName, ibmsPermitRefNo, IbmsResponse, hasError, ibmsRequestData);
                }

                    
            }
        }

        internal static void UpdateIbmsResponseDataExemptionStatusChange(long permit_id, long permit_application_id, string endPointName, string ibmsPermitRefNo, string IbmsResponse, string ibmsRequestData, string hasError, string permit_type,string status_value)
        {
            if (hasError == IBMSBatchConstants.Common.N && string.IsNullOrWhiteSpace(ibmsPermitRefNo))
                return;

            if (permit_id > 0 && !string.IsNullOrWhiteSpace(endPointName) && !string.IsNullOrWhiteSpace(IbmsResponse))
            {
                IBMSPermitData.UpdateIBMSDataIntoPermitAndPermitApplicationForExemptionstatusChange(permit_id, permit_application_id, endPointName, ibmsPermitRefNo, IbmsResponse, hasError, ibmsRequestData, status_value);
            }
        }

    }

}
