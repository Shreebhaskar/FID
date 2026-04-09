using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalBusinessLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using System.Collections.Immutable;

namespace ResidentPermitBatchService
{
    public class ResidentPermitBatch
    {
        public void ExecuteResidentPermitBatchApplication()
        {
            try
            {
                MovedToApplicationInProgressAfterPaymentSuccess();
                //InsertIntoPermitTabaleForMissingRecords();
                //ChangeStatusBasedonPrincipleApplicantNo();

                //ChangeStatusBasedonPrincipleApplicantNoByapplicationNo();
                //ChangeStatusforstudyPermit();
            }
            catch (Exception ex)
            {
                //IBMSBatchUtility.LogException("Error at ExecuteIBMSPermitBatch() : " + e);
            }
        }


        public void ChangeStatusBasedonPrincipleApplicantNo()
        {
            List<busPermitApplication> lstbusPermitApplication = new List<busPermitApplication>();
            busPermitApplication llbusPermitApplication = new busPermitApplication();
            busPermit lbusPermit = new busPermit();
            try
            {
                lstbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "STATUS_VALUE" }, new string[] { "=" },
                       new object[] { "OHPRA" }).ToList();
                if(lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                {
                    foreach(busPermitApplication lbusPermitApplication in lstbusPermitApplication)
                    {
                        if(!string.IsNullOrWhiteSpace(lbusPermitApplication.idoBase.principal_applicant_application_number))
                        {
                             llbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "PERMIT_APPLICATION_NO" }, new string[] { "=" },
                                      new object[] { lbusPermitApplication.idoBase.principal_applicant_application_number }).FirstOrDefault();

                            if(llbusPermitApplication != null && llbusPermitApplication.idoBase != null)
                            {
                                if(llbusPermitApplication.idoBase.status_value == "APPRV" || llbusPermitApplication.idoBase.status_value == "REJEC" || llbusPermitApplication.idoBase.status_value == "APCAN")
                                {
                                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                                    InternalBusinessLogics.blResidentPermitApplication lblResidentPermitApplication = new InternalBusinessLogics.blResidentPermitApplication(lbusPermitApplication);
                                    lblResidentPermitApplication.OpenResidentPermitToInsertIntoPermit();


                                    lbusPermitApplication.idoBase.status_value = ApplicationConstants.PermitApplicationConstants.PermitApplication.application_in_progress_status_value;
                                    lbusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                                    lbusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                                    lbusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                                    lbusPermitApplication.idoBase.submitted_date = DateTime.Now;
                                    lblPermitApplication.Save();
                                    lblPermitApplication.InitiateWorkflow();
                                }
                            }
                        }
                        else if (!string.IsNullOrWhiteSpace(lbusPermitApplication.idoBase.principal_applicant_permit_number))
                        {
                            lbusPermit = dlBase.Select<busPermit>(new string[] { "IBMS_PERMIT_REF_NO" }, new string[] { "=" },
                                     new object[] { lbusPermitApplication.idoBase.principal_applicant_permit_number }).FirstOrDefault();

                            if (lbusPermit != null && lbusPermit.idoBase != null)
                            {
                                if (lbusPermit.idoBase.permit_status_value == "ACTVE" || lbusPermit.idoBase.permit_status_value == "ACTVE")
                                {
                                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                                    InternalBusinessLogics.blResidentPermitApplication lblResidentPermitApplication = new InternalBusinessLogics.blResidentPermitApplication(lbusPermitApplication);
                                    lblResidentPermitApplication.OpenResidentPermitToInsertIntoPermit();


                                    lbusPermitApplication.idoBase.status_value = ApplicationConstants.PermitApplicationConstants.PermitApplication.application_in_progress_status_value;
                                    lbusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                                    lbusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                                    lbusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                                    lbusPermitApplication.idoBase.submitted_date = DateTime.Now;
                                    lblPermitApplication.Save();
                                    lblPermitApplication.InitiateWorkflow();
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void ChangeStatusBasedonPrincipleApplicantNoByapplicationNo()
        {
            List<busPermitApplication> lstbusPermitApplication = new List<busPermitApplication>();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busPermit lbusPermit = new busPermit();
            List<int> ints = new List<int>();
            try
            {
                //   ints.Add(38024);
                //ints.Add(38134);
                //ints.Add(38244);
                //ints.Add(38980);
                 //ints.Add(6640);
                // ints.Add(6935);
                ints.Add(47165);


                //ints.Add(38241);
                //ints.Add(39223);

                foreach (var item in ints)
                {
                    lbusPermitApplication.idoBase.permit_application_id = item;
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();
                    //InternalBusinessLogics.blStudyPermitApplication lblStudyPermitApplication = new InternalBusinessLogics.blStudyPermitApplication(lbusPermitApplication);
                    // lblStudyPermitApplication.OpenStudyPermitApplication();
                    //  InternalBusinessLogics.blVisitorsVisaApplication lblVisitorsVisaApplication = new InternalBusinessLogics.blVisitorsVisaApplication(lbusPermitApplication);
                    //lblVisitorsVisaApplication.OpenVisitorVisaApplication();
                    //InternalBusinessLogics.blResidentPermitApplication lblResidentPermitApplication = new InternalBusinessLogics.blResidentPermitApplication(lbusPermitApplication);
                    //lblResidentPermitApplication.OpenResidentPermitApplication();
                    //InternalBusinessLogics.blWorkPermitApplication lblWorkPermitApplication = new InternalBusinessLogics.blWorkPermitApplication(lbusPermitApplication);
                    //  lblPermitApplication.Open();
                    //  lblWorkPermitApplication.LoadAllPermitApplicationChilds();

                    lbusPermitApplication.idoBase.status_value = ApplicationConstants.PermitApplicationConstants.PermitApplication.application_in_progress_status_value;
                    lbusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                    lbusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                    lbusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    //lbusPermitApplication.idoBase.submitted_date = DateTime.Now;
                    lblPermitApplication.Save();
                    lblPermitApplication.InitiateWorkflow();
                }
                
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void MovedToApplicationInProgressAfterPaymentSuccess()
        {
            List<busPermitApplication> lstbusPermitApplication = new List<busPermitApplication>();
            try
            {
                string query = "Select * from APP_PERMIT_APPLICATION AP with(nolock)\r\nleft join APP_IMMIGRATION_PAYMENT_TRANSACTION AIM WITH(NOLOCK) ON AIM.SOURCE_PRIMARY_KEY =AP.PERMIT_APPLICATION_ID\r\nWHERE STATUS_VALUE ='PAYIN' and PAYMENT_RESPONSE_CODE_VALUE ='SUCSS'";

                lstbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "" }, new object[] { "" }).ToList();

                if (lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                {
                    foreach (busPermitApplication lbusPermitApplication in lstbusPermitApplication)
                    {
                        if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.work_permit_category)
                        {
                            InternalBusinessLogics.blWorkPermitApplication lblWorkPermitApplication = new InternalBusinessLogics.blWorkPermitApplication(lbusPermitApplication);
                            lblWorkPermitApplication.LoadAllPermitApplicationChilds();
                        }
                        else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category)
                        {
                            InternalBusinessLogics.blInvestorPermitApplication lblInvestorPermitApplication = new InternalBusinessLogics.blInvestorPermitApplication(lbusPermitApplication);
                            lblInvestorPermitApplication.LoadAllInvestorPermitApplicationChilds();
                        }
                        else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                        {
                            InternalBusinessLogics.blVisitorsVisaApplication lblVisitorsVisaApplication = new InternalBusinessLogics.blVisitorsVisaApplication(lbusPermitApplication);
                            lblVisitorsVisaApplication.OpenVisitorVisaApplication();
                        }
                        else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                        {
                            InternalBusinessLogics.blStudyPermitApplication lblStudyPermitApplication = new InternalBusinessLogics.blStudyPermitApplication(lbusPermitApplication);
                            lblStudyPermitApplication.OpenStudyPermitApplication();
                        }
                        else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.resident_permit_category)
                        {
                            InternalBusinessLogics.blResidentPermitApplication lblResidentPermitApplication = new InternalBusinessLogics.blResidentPermitApplication(lbusPermitApplication);
                            lblResidentPermitApplication.OpenResidentPermitApplication();
                        }
                        else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.exemption_category)
                        {
                            InternalBusinessLogics.blExemptionApplication lblExemptionApplication = new InternalBusinessLogics.blExemptionApplication(lbusPermitApplication);
                            lblExemptionApplication.OpenExemptionApplication();
                        }
                        else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.citizenship_category)
                        {
                            InternalBusinessLogics.blCitizenshipApplication lblCitizenshipApplication = new InternalBusinessLogics.blCitizenshipApplication(lbusPermitApplication);
                            lblCitizenshipApplication.OpenCitizenshipPermitApplication();
                        }
                        else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.PIUplift_Category)
                        {
                            InternalBusinessLogics.blPIUpliftApplication lblPIUpliftApplication = new InternalBusinessLogics.blPIUpliftApplication(lbusPermitApplication);
                            lblPIUpliftApplication.OpenPIUpliftApplication();
                        }
                        else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Immigration_Search_Category)
                        {
                            InternalBusinessLogics.blImmigrationSearchApplication lblPIUpliftApplication = new InternalBusinessLogics.blImmigrationSearchApplication(lbusPermitApplication);
                            lblPIUpliftApplication.OpenImmigrationSearchApplication();
                        }

                        blReceipt lblReceipt = new blReceipt(new busReceipt());
                        lblReceipt.MovedToApplicationInProgressAfterPaymentSuccess(lbusPermitApplication.idoBase.permit_application_id);
                    }
                }
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        public void InsertIntoPermitTabaleForMissingRecords()
        {
            List<busPermitApplication> lstbusPermitApplication = new List<busPermitApplication>();
            try
            {
                string query = "SELECT APA.*FROM APP_PERMIT_APPLICATION APA WITH (NOLOCK)\r\n" +
                    "LEFT JOIN APP_EXEMPTION AX WITH (NOLOCK)  ON AX.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID \r\n" +
                    "WHERE APA.PERMIT_CATEGORY_VALUE = 'EXPTY'   AND AX.EXEMPTION_ID IS NULL   AND APA.STATUS_VALUE NOT IN " +
                    "('PENSU','APCAN','PAYIN')\r\nUNION ALL \r\nSELECT APA.*\r\nfROM APP_PERMIT_APPLICATION APA WITH (NOLOCK)\r\n" +
                    "LEFT JOIN APP_PI_UPLIFT AX WITH (NOLOCK) ON AX.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID " +
                    "WHERE APA.PERMIT_CATEGORY_VALUE = 'PIUPL'  \r\nAND AX.PERMIT_APPLICATION_ID IS NULL   AND APA.STATUS_VALUE NOT IN ('PENSU','APCAN','PAYIN') \r\nUNION ALL \r\nSELECT APA.* FROM APP_PERMIT_APPLICATION APA WITH (NOLOCK)\r\nLEFT JOIN APP_PERMIT AX WITH (NOLOCK)    \r\nON AX.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID WHERE APA.PERMIT_CATEGORY_VALUE in('WRKPR','VISPR','RESPR','INVPR','STUPR')  \r\nAND AX.PERMIT_APPLICATION_ID IS NULL   AND APA.STATUS_VALUE NOT IN ('PENSU','APCAN','PAYIN','OHPRA') \r\n  AND NOT (APA.PERMIT_CATEGORY_VALUE = 'VISPR' AND APA.APPLICATION_TYPE_VALUE = 'NEW')\r\n UNION ALL \r\nSELECT APA.*\r\nfROM APP_PERMIT_APPLICATION APA WITH (NOLOCK)\r\nLEFT JOIN APP_VISA AX WITH (NOLOCK) ON AX.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID WHERE APA.PERMIT_CATEGORY_VALUE = 'VISPR'   \r\nAND AX.PERMIT_APPLICATION_ID IS NULL   AND APA.STATUS_VALUE NOT IN ('PENSU','APCAN','PAYIN') and APA.APPLICATION_TYPE_VALUE = 'NEW'\r\nUNION ALL \r\nSELECT APA.* FROM APP_PERMIT_APPLICATION APA WITH (NOLOCK) LEFT JOIN APP_CITIZENSHIP AX WITH (NOLOCK)  \r\nON AX.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID WHERE APA.PERMIT_CATEGORY_VALUE = 'CITZN'   AND AX.CITIZENSHIP_ID IS NULL \r\nAND APA.STATUS_VALUE NOT IN ('PENSU','APCAN','PAYIN');\r\n";

                lstbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "" }, new object[] { "" }).ToList();

                if(lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                {
                    foreach(busPermitApplication lbusPermitApplication in lstbusPermitApplication)
                    {

                        ExternalBusinessLogics.blPermitApplication lblPermitApplication = new ExternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                        lblPermitApplication.SaveDetailsinPermit();
                    }
                }
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
            }


        }


        public void ChangeStatusforstudyPermit()
        {
            List<busPermitApplication> lstbusPermitApplication = new List<busPermitApplication>();
            busPermitApplication llbusPermitApplication = new busPermitApplication();
            busPermit lbusPermit = new busPermit();
            try
            {
                lstbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "STATUS_VALUE", "PERMIT_CATEGORY_VALUE" }, new string[] { "=","=" },
                       new object[] { "PAYIN", "STUPR" }).ToList();
                if (lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                {
                    foreach (busPermitApplication lbusPermitApplication in lstbusPermitApplication)
                    {
                        InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                        InternalBusinessLogics.blStudyPermitApplication lblStudyPermitApplication = new InternalBusinessLogics.blStudyPermitApplication(lbusPermitApplication);
                         lblStudyPermitApplication.OpenStudyPermitApplication();


                        if (lbusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_Balance
                        && lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                        {
                            lblPermitApplication.InitiateWorkflow();
                            lbusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "Y";

                        }
                        else
                        {
                            llbusPermitApplication = CheckWhetherThisApplicantIsExemptedForPayment(lbusPermitApplication);
                            if (llbusPermitApplication.errorMsgList == null)
                            {
                                llbusPermitApplication.errorMsgList = new List<uMessage>();
                            }

                            if (llbusPermitApplication.errorMsgList != null || llbusPermitApplication.errorMsgList.Count > 0)
                            {
                                if (llbusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment == "N" || (llbusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment == "Y" && lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.appeal_application_category))
                                {
                                   
                                }
                                else
                                {
                                    lbusPermitApplication.idoBase.status_value = ApplicationConstants.PermitApplicationConstants.PermitApplication.application_in_progress_status_value;
                                    lbusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                                    lbusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                                    lbusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                                    //lbusPermitApplication.idoBase.submitted_date = DateTime.Now;
                                    lblPermitApplication.Save();
                                    lblPermitApplication.InitiateWorkflow();
                                }

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public busPermitApplication CheckWhetherThisApplicantIsExemptedForPayment(busPermitApplication lbusPermitApplication)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            entConfigMetaDataList llentConfigMetaDataList = new entConfigMetaDataList();
            entconfigValueList lentconfigValueList = new entconfigValueList();
            entconfigValueList llentconfigValueList = new entconfigValueList();
            lbusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "N";
            try
            {
                if (lbusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value == "TERTY")
                {
                    lentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigIdConfigValue(IndividualUserConstants.IndividualRegistration.Natinality_Id, lbusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value);
                    if (lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                    {
                        entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == "IsExemptedForStudyPermitPayment").FirstOrDefault();

                        if (lentConfigMetaData != null)
                        {
                            if (lentConfigMetaData.MetaDataValue == "Y" && lbusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value == "TERTY")
                            {
                                if (lbusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.name_of_institution_value != "OTHER")
                                {
                                    lbusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "Y";


                                    llentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigIdConfigValue(lbusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.name_of_institution_id, lbusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.name_of_institution_value);
                                    if (llentConfigMetaDataList.IlistentConfigMetaData != null && llentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                                    {
                                        entConfigMetaData llentConfigMetaData = llentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == "IsExemptedForStudyPermitPayment").FirstOrDefault();

                                        if (llentConfigMetaData != null)
                                        {
                                            if (llentConfigMetaData.MetaDataValue == "Y" && lbusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value == "TERTY")
                                            {
                                                if (lbusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.name_of_institution_value != "OTHER")
                                                {
                                                    lbusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "Y";
                                                }
                                            }
                                            else
                                            {
                                                lbusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "N";
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else if (lbusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value == "SECDR")
                {
                    if (lbusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value == "TUV")
                    {
                        lbusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "Y";
                    }

                }

                blStudyPermitApplicationInformation lblStudyPermitApplicationInformation = new blStudyPermitApplicationInformation(lbusPermitApplication.ibusStudyPermitApplication);
                lblStudyPermitApplicationInformation.SaveStudyPermitApplicationApplication();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusPermitApplication;
        }
    }
}
