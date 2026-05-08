using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using IBMSIntegrationEntity;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blVisitorsVisaApplication : blPermitApplication
    {
        public busPermitApplication ibusPermitApplication { get; set; }
        public blVisitorsVisaApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(ibusPermitApplication.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void CreateNewVisitorsVisaPermitApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;

                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientHomeAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientPostalHomeAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientOccupaionAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientIntendedEntensionResidentialFijiAddress = new srvMasterServiceUtility().CreateNewAddress();



            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveVisitorVisaApplication()
        {
            try
            {
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(ibusPermitApplication);

                if (lblVisitorsVisaApplication != null)
                {
                    lblVisitorsVisaApplication.SavePermitApplication();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SavePermitApplication()
        {
            try
            {
                if (ibusPermitApplication.idoBase.application_type_value == "NEW")
                {
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.step_no))
                    {

                        switch (ibusPermitApplication.idoBase.step_no)
                        {
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimryApplicant:
                                {
                                    SavePrimaryApplicantDetail();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PassportrDetail:
                                {
                                    SavePrimaryApplicantpassportDetail();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.ApplicantOccupationDetails:
                                {
                                    //  SaveVisitorVisaPrimaryApplicantOccupationDetails();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.ApplicantDependentsDetails:
                                {
                                    // SaveApplicantDependentsDetails();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.StayDetailsInfiji:
                                {
                                    // SaveVisitorsVisaApplicantStayDetailsInFiji();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimaryApplicantTravelDetails:
                                {
                                    // SaveVisitorsVisaApplicantTravelDetails();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimaryApplicantContactMemberinFiji:
                                {
                                    // SaveVisitorsVisaApplicantContactDetailsInFijiFlag();
                                    break;
                                }
                        }
                    }
                }
                else if (ibusPermitApplication.idoBase.application_type_value == "EXTEN")
                {
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.step_no))
                    {

                        switch (ibusPermitApplication.idoBase.step_no)
                        {
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimryApplicant:
                                {
                                    SavePrimaryApplicantDetail();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PassportrDetail:
                                {
                                    SavePrimaryApplicantpassportDetail();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.PrimaryApplicantAddressinFiji:
                                {
                                    // SavePrimaryApplicantAddressInFiji();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.ExtensionPermitDetails:
                                {
                                    // SaveVisitorsVisaExtensionPermitDetails();
                                    break;
                                }
                            case PermitApplicationConstants.VisitorsVisaPermitSteps.ExtensionFinancialDetails:
                                {
                                    //SaveVisitorsVisaExtensionFinancialDetails();
                                    break;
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

        public virtual void SavePrimaryApplicantDetail()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    //base.SaveVisitorsVisaPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SavePrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                //ValidateDatawithIBMS(); Emplimented later by kathir


                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null)


                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        //base.SaveVisitorsVisaPrimaryApplicantpassportDetail();
                        //base.SaveVisitorsVisaPreviousPassportDetail();
                    }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public entDDLData LoadVisitorVisaDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string Is_qualified = "N";
                string Permit_type_value = string.Empty;
                if (ibusPermitApplication.idoBase.permit_type_value == "HOLVV")
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CREWM")
                    {
                        Permit_type_value = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value;
                    }
                    else
                    {
                        Permit_type_value = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.sponsorship_value;
                    }
                }
                else
                {
                    Permit_type_value = ibusPermitApplication.idoBase.permit_type_value;
                }

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisitorsVisaDocumentsBasedOnReferTypefromMaster",
               new string[] { "@PERMIT_TYPE", "@PERMIT_SUBTYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED" },
                    new object[] { Permit_type_value, ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("primaryApplicant", ldtset.Tables[0]);
                    lentDDLData.Data.Add(lentDDL);

                    //lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("dependentDocument", ldtset.Tables[1]);
                    //lentDDLData.Data.Add(lentDDL);

                    //lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("employerDocument", ldtset.Tables[2]);
                    //lentDDLData.Data.Add(lentDDL);
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentDDLData;
        }

        public entStringData checktheNationalityIsExemptedforVisitorsVisa(entStringData request)
        {
            entStringData lentStringData = new entStringData();
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            try
            {
                lentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigIdConfigValue(IndividualUserConstants.IndividualRegistration.Natinality_Id, request.Data);
                if (lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == "IsExemptedForVisitorsVisa").FirstOrDefault();

                    if (lentConfigMetaData != null)
                    {
                        if (lentConfigMetaData.MetaDataValue == "Y")
                        {
                            string Msg = AdminWrapper.GetMessageBasedOnMessageNo(3541);
                            lentStringData.Msg = new entIEMessage();

                            entMsgDetail lentMsgDetail = new entMsgDetail();
                            lentMsgDetail.MsgDescription = Msg;
                            lentMsgDetail.MsgID = 2;
                            lentMsgDetail.MsgType = entMessageType.Information;
                            lentStringData.Msg.ErrorMessage.Add(lentMsgDetail);

                            if (lentStringData.Msg.ErrorMessage != null && lentStringData.Msg.ErrorMessage.Count > 0)
                            {
                                lentStringData.Msg.HasError = true;
                            }

                            lentStringData.Data = lentConfigMetaData.MetaDataValue;

                        }
                        else
                        {
                            lentStringData.Data = lentConfigMetaData.MetaDataValue;
                        }
                    }

                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentStringData;
        }


        public entVisitorsVisaApplicationCharactorDeclarationList LoadCharactorDeclarationBasedonReferenceType()
        {
            long sourceid = 0;
            string sourcetype = string.Empty;
            entVisitorsVisaApplicationCharactorDeclarationList lentVisitorsVisaApplicationCharactorDeclarationList = new entVisitorsVisaApplicationCharactorDeclarationList();
            try
            {
                List<busVisitorsVisaApplicationCharactorDeclaration> lstbusVisitorsVisaApplicationCharactorDeclaration = new List<busVisitorsVisaApplicationCharactorDeclaration>();

                if (ibusPermitApplication.ibusVisitorsVisaApplication != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }



                    lstbusVisitorsVisaApplicationCharactorDeclaration = dlBase.Select<busVisitorsVisaApplicationCharactorDeclaration>(
                                new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { sourceid, sourcetype }).ToList();
                }

                if (lstbusVisitorsVisaApplicationCharactorDeclaration == null || lstbusVisitorsVisaApplicationCharactorDeclaration.Count == 0)
                {
                    string Is_qualified = "N";

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllCharactorDeclarationBasedOnReferenceTypefromMaster", new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                                {
                                    busVisitorsVisaApplicationCharactorDeclaration lbusVisitorsVisaApplicationCharactorDeclaration = new busVisitorsVisaApplicationCharactorDeclaration();

                                    if (lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"] != DBNull.Value)
                                    {
                                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.permit_master_character_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"].ToString());
                                    }
                                    if (lDataRow["DECLARATION"] != DBNull.Value)
                                    {
                                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    }
                                    if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                    {
                                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                    }
                                    lstbusVisitorsVisaApplicationCharactorDeclaration.Add(lbusVisitorsVisaApplicationCharactorDeclaration);
                                }
                            }
                        }
                    }
                }


                if (lstbusVisitorsVisaApplicationCharactorDeclaration != null && lstbusVisitorsVisaApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusVisitorsVisaApplicationCharactorDeclaration)
                    {
                        lentVisitorsVisaApplicationCharactorDeclarationList.PlstentVisitorsVisaApplicationCharactorDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentVisitorsVisaApplicationCharactorDeclarationList;
        }

        public void SaveCharactorDeclarationWithComments()
        {
            try
            {
                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationCharactorDeclaration != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (busVisitorsVisaApplicationCharactorDeclaration lbusVisitorsVisaApplicationCharactorDeclaration in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationCharactorDeclaration)
                    {
                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        lbusVisitorsVisaApplicationCharactorDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                        blVisitorsVisaApplicationCharactorDeclaration lblVisitorsVisaApplicationCharactorDeclaration = new blVisitorsVisaApplicationCharactorDeclaration(lbusVisitorsVisaApplicationCharactorDeclaration);
                        lblVisitorsVisaApplicationCharactorDeclaration.SaveCharacterDeclaration();
                    }
                }


                //Character Declaration Comments
                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments != null && !string.IsNullOrWhiteSpace(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.comments))
                {
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                    blVisitorsVisaApplicationCharactorDeclarationComments lblVisitorsVisaApplicationCharactorDeclarationComments = new blVisitorsVisaApplicationCharactorDeclarationComments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments);
                    lblVisitorsVisaApplicationCharactorDeclarationComments.SaveDeclarationComment();

                }
                else
                {
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                    blVisitorsVisaApplicationCharactorDeclarationComments lblVisitorsVisaApplicationCharactorDeclarationComments = new blVisitorsVisaApplicationCharactorDeclarationComments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments);
                    lblVisitorsVisaApplicationCharactorDeclarationComments.DeleteVisitorsVisaApplicationCharactorDeclarationComments();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entVisitorsVisaApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entVisitorsVisaApplicationDeclarationList lstentVisitorsVisaApplicationDeclarationList = new entVisitorsVisaApplicationDeclarationList();
            List<busVisitorsVisaApplicationDeclaration> lstbusVisitorsVisaApplicationDeclaration = new List<busVisitorsVisaApplicationDeclaration>();
            try
            {
                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                {
                    if (ibusPermitApplication.ibusVisitorsVisaApplication != null &&
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null
                        && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null &&
                        ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                    {
                        lstbusVisitorsVisaApplicationDeclaration = dlBase.Select<busVisitorsVisaApplicationDeclaration>(
                                    new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();

                    }
                }
                if (lstbusVisitorsVisaApplicationDeclaration == null || lstbusVisitorsVisaApplicationDeclaration.Count == 0)
                {
                    string Is_qualified = "N";
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllApplicationDeclarationBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                       new object[] { ibusPermitApplication.idoBase.Reference_Type,ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified,
                           ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            List<busMasterApplicationDeclaration> lstbusMasterApplicationDeclaration = blBase.GetList<busMasterApplicationDeclaration>(ldtset.Tables[0]).ToList();


                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busVisitorsVisaApplicationDeclaration lbusVisitorsVisaApplicationDeclaration = new busVisitorsVisaApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();


                                    // if (lbusInvestorPermitApplicationDeclaration.idoBase.declaration != null && lbusInvestorPermitApplicationDeclaration.idoBase.declaration.Contains("{0}") && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null &&
                                    //ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                                    //ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null &&
                                    //ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                                    // {
                                    //     string FUllName = "<b>" + ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                    //         ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname + "</b>";
                                    //     lbusInvestorPermitApplicationDeclaration.idoBase.declaration = string.Format(lbusInvestorPermitApplicationDeclaration.idoBase.declaration, FUllName);
                                    // }
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusVisitorsVisaApplicationDeclaration.Add(lbusVisitorsVisaApplicationDeclaration);
                            }

                        }
                    }
                }

                if (lstbusVisitorsVisaApplicationDeclaration != null && lstbusVisitorsVisaApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusVisitorsVisaApplicationDeclaration)
                    {
                        lstentVisitorsVisaApplicationDeclarationList.PentVisitorsVisaApplicationDeclaration.Add(obj.GetProto());
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentVisitorsVisaApplicationDeclarationList;
        }

        public void OpenVisitorVisaApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    if (ibusPermitApplication.idoBase.application_type_value == "EXTEN")
                    {
                        ibusPermitApplication.idoBase.permit_type_value = "VEXTN";

                    }
                    
                     iDLBase.UpdateConfigValueDescription();

                    if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Visitors_Visa_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
                            new object[] { ibusPermitApplication.idoBase.permit_application_id });
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                        {
                            ibusPermitApplication.idoBase.appeal_submit_extended_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplication.idoBase.appeal_submit_extended_by);
                            // Assigned Officer History
                            if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                            {
                                ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory = blBase.GetList<busPermitApplicationAssignedOfficerHistory>(ldtset.Tables[1]).ToList();
                                foreach (var officerHistory in ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory)
                                {
                                    officerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_by);
                                    officerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_to);
                                }
                            }

                            // Status History
                            if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                            {
                                ibusPermitApplication.ilstbusPermitApplicationStatusHistory = blBase.GetList<busPermitApplicationStatusHistory>(ldtset.Tables[2]).ToList();
                                if (ibusPermitApplication.ilstbusPermitApplicationStatusHistory != null && ibusPermitApplication.ilstbusPermitApplicationStatusHistory.Count > 0)
                                {
                                    foreach (var statusHistory in ibusPermitApplication.ilstbusPermitApplicationStatusHistory)
                                    {
                                        statusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(statusHistory.idoBase.changed_by);
                                    }
                                }
                            }
                            //visiitor visa application
                            if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication = blBase.GetList<busVisitorsVisaApplication>(ldtset.Tables[4]).FirstOrDefault();
                                
                                if (ibusPermitApplication.idoBase.application_type_value == "EXTEN")
                                {
                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "MEDCL" || ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_value == "CREFI")
                                    {
                                        ibusPermitApplication.idoBase.internal_header_permit_type = ibusPermitApplication.idoBase.permit_type_description + "-" + ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.purpose_of_visit_description;
                                    }
                                    else
                                    {
                                        ibusPermitApplication.idoBase.internal_header_permit_type = ibusPermitApplication.idoBase.permit_type_description + "-" + "Holiday";
                                    }
                                }
                            }


                            List<busVisitorsVisaApplicationDocuments> lstApplicantionDOc = new List<busVisitorsVisaApplicationDocuments>();
                            List<busVisitorsVisaApplicationDocumentDetail> lstApplicationDocDetail = new List<busVisitorsVisaApplicationDocumentDetail>();

                            if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                            {
                                lstApplicantionDOc = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[5]).ToList();

                            }

                            if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                            {
                                lstApplicationDocDetail = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[6]).ToList();
                            }

                            // Primary Applicant details
                            if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantDetail>(ldtset.Tables[7]).FirstOrDefault();

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.modified_by != null)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.modified_by);
                                }



                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientHomeAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientHomeAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.current_residential_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientPostalHomeAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.current_residential_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientPostalHomeAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.occupation_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientOccupaionAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.occupation_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientOccupaionAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.extension_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientIntendedEntensionResidentialFijiAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.extension_fiji_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientIntendedEntensionResidentialFijiAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.residing_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientResidingResidentialAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.residing_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientResidingResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.residing_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientResidingPostalAddress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.residing_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ientResidingPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null)
                                {
                                    //Document
                                    if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                                    {
                                        if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                        {
                                            ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationDocument = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                            if (ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationDocument != null && ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationDocument.Count > 0 && lstApplicationDocDetail != null)
                                            {
                                                foreach (var documents in ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationDocument)
                                                {
                                                    documents.ilstbusVisitorsVisaApplicationDocumentDetails = lstApplicationDocDetail.Where(x => x.idoBase.visitors_visa_application_documents_id == documents.idoBase.visitors_visa_application_documents_id).ToList();
                                                    // && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id).ToList();

                                                    foreach (var docDetail in documents.ilstbusVisitorsVisaApplicationDocumentDetails)
                                                    {
                                                        if (docDetail.idoBase.changed_by != null)
                                                        {
                                                            docDetail.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(docDetail.idoBase.changed_by);
                                                        }
                                                        if (docDetail.ientDocumentFile == null)
                                                            docDetail.ientDocumentFile = new entDocumentFile();
                                                        docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                                    }
                                                }

                                            }
                                        }
                                    }

                                }
                            }
                            // Primary Applicant details dependent
                            if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[8]).ToList();
                            }

                            if (ldtset.Tables[9] != null && ldtset.Tables[9].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationGroup = blBase.GetList<busVisitorsVisaApplicationGroup>(ldtset.Tables[9]).FirstOrDefault();
                            }

                            if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantStayDetail>(ldtset.Tables[10]).FirstOrDefault();

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.stay_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.ientStayAddressInFiji = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase.stay_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.ientStayAddressInFiji = new entAddress();
                                }
                            }

                            if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>(ldtset.Tables[11]).ToList();
                            }

                            if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionApplicationDetail = blBase.GetList<busVisitorsPermitEntensionApplicationDetail>(ldtset.Tables[12]).FirstOrDefault();
                            }

                            if (ldtset.Tables[13] != null && ldtset.Tables[13].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionFinancialDetail = blBase.GetList<busVisitorsPermitEntensionFinancialDetail>(ldtset.Tables[13]).FirstOrDefault();

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionFinancialDetail.idoBase.financial_datails_value != null)
                                {
                                    string[] values = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionFinancialDetail.idoBase.financial_datails_value.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

                                    entConfigValue lentConfigValue = new entConfigValue();
                                    List<string> strings = new List<string>();

                                    // Iterate over each value
                                    foreach (string value in values)
                                    {
                                        lentConfigValue = new entConfigValue();
                                        lentConfigValue = AdminWrapper.GetConfigValueByConfigIdandConfigConst(4057, value);

                                        if (lentConfigValue != null)
                                        {
                                            string description = lentConfigValue.ConfigConstDescription;
                                            strings.Add(description);


                                        }
                                    }
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionFinancialDetail.idoBase.financial_datails_description = string.Join(", ", strings);
                                }

                            }

                            if (ldtset.Tables[14] != null && ldtset.Tables[14].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = blBase.GetList<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>(ldtset.Tables[14]).ToList();


                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
                                {
                                    foreach (var obj in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
                                    {
                                        if (obj.idoBase.contact_person_residential_address_id > 0)
                                        {

                                            obj.icontact_person_residential_address = OpenAddress(obj.idoBase.contact_person_residential_address_id);
                                        }
                                    }
                                }
                            }

                            if (ldtset.Tables[15] != null && ldtset.Tables[15].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationDeclaration = blBase.GetList<busVisitorsVisaApplicationDeclaration>(ldtset.Tables[15]).ToList();
                            }

                            if (ldtset.Tables[16] != null && ldtset.Tables[16].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationCharactorDeclaration = blBase.GetList<busVisitorsVisaApplicationCharactorDeclaration>(ldtset.Tables[16]).ToList();
                            }

                            if (ldtset.Tables[17] != null && ldtset.Tables[17].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments = blBase.GetList<busVisitorsVisaApplicationCharactorDeclarationComments>(ldtset.Tables[17]).FirstOrDefault();
                            }

                            if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusReceipt = blBase.GetList<busReceipt>(ldtset.Tables[18]).FirstOrDefault();
                            }

                            if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                            {
                                ibusPermitApplication.ilstbusPermitApplicationEmailHistory = blBase.GetList<busPermitApplicationEmailHistory>(ldtset.Tables[19]).ToList();

                                if (ibusPermitApplication.ilstbusPermitApplicationEmailHistory != null && ibusPermitApplication.ilstbusPermitApplicationEmailHistory.Count > 0)
                                {
                                    foreach (busPermitApplicationEmailHistory lbusPermitApplicationEmailHistory in ibusPermitApplication.ilstbusPermitApplicationEmailHistory)
                                    {
                                        if (lbusPermitApplicationEmailHistory.idoBase != null && lbusPermitApplicationEmailHistory.idoBase.email_tracking_id > 0)
                                        {
                                            lbusPermitApplicationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(lbusPermitApplicationEmailHistory.idoBase.email_tracking_id);
                                        }
                                    }
                                }
                            }

                            if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[20]).FirstOrDefault();

                            }

                            if (ldtset.Tables[21] != null && ldtset.Tables[21].Rows.Count > 0)
                            {
                                List<busVisitorsVisaApplicationDocumentDetail> lstApplicationDocDetaill = new List<busVisitorsVisaApplicationDocumentDetail>();
                                lstApplicationDocDetaill = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[21]).ToList();

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments != null && lstApplicationDocDetaill != null)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails = lstApplicationDocDetaill
                                        .Where(x => x.idoBase.visitors_visa_application_documents_id == ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id).ToList();

                                    foreach (var docDetail in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                    {
                                        if (docDetail.ientDocumentFile == null)
                                            docDetail.ientDocumentFile = new entDocumentFile();
                                        docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                    }
                                }
                            }

                            if (ldtset.Tables[22] != null && ldtset.Tables[22].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusAppealApplicationRequiredInformation = blBase.GetList<busAppealApplicationRequiredInformation>(ldtset.Tables[22]).FirstOrDefault();
                            }

                            if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[23]).FirstOrDefault();

                            }

                            if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                            {
                                List<busVisitorsVisaApplicationDocumentDetail> lstApplicationDocDetaill = new List<busVisitorsVisaApplicationDocumentDetail>();
                                lstApplicationDocDetaill = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[24]).ToList();

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments != null && lstApplicationDocDetaill != null)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments.ilstbusVisitorsVisaApplicationDocumentDetails = lstApplicationDocDetaill.Where(x => x.idoBase.visitors_visa_application_documents_id == ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments.idoBase.visitors_visa_application_documents_id).ToList();

                                    foreach (var docDetail in ibusPermitApplication.ibusVisitorsVisaApplication.ibusrequiredinfovisitorspermitdocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                    {
                                        if (docDetail.ientDocumentFile == null)
                                            docDetail.ientDocumentFile = new entDocumentFile();
                                        docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                    }
                                }
                            }


                            if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail = blBase.GetList<busVisitorsPermitEntensionMedicalDetail>(ldtset.Tables[25]).FirstOrDefault();

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.idoBase.hospital_address_id > 0)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress = OpenAddress(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.idoBase.hospital_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsPermitEntensionMedicalDetail.ihospitalAdress = new entAddress();
                                }
                            }


                            if (ldtset.Tables[26] != null && ldtset.Tables[26].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason = blBase.GetList<busPermitApplicationRecommendationRejectReason>(ldtset.Tables[26]).ToList();
                            }



                            if (ldtset.Tables[28] != null && ldtset.Tables[28].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[28]).FirstOrDefault();

                            }

                            if (ldtset.Tables[29] != null && ldtset.Tables[29].Rows.Count > 0)
                            {
                                List<busVisitorsVisaApplicationDocumentDetail> lstApplicationDocDetaillReq = new List<busVisitorsVisaApplicationDocumentDetail>();
                                lstApplicationDocDetaillReq = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[29]).ToList();

                                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments != null && lstApplicationDocDetaillReq != null)
                                {
                                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.ilstbusVisitorsVisaApplicationDocumentDetails = lstApplicationDocDetaillReq
                                        .Where(x => x.idoBase.visitors_visa_application_documents_id == ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.idoBase.visitors_visa_application_documents_id).ToList();

                                    foreach (var docDetail in ibusPermitApplication.ibusVisitorsVisaApplication.ibusPIUpliftDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                    {
                                        if (docDetail.ientDocumentFile == null)
                                            docDetail.ientDocumentFile = new entDocumentFile();
                                        docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                    }
                                }
                            }
                        }
                        CheckPermitStatusValue();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entAddress OpenAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentAddress = lPortalRegistrationLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadCharactorDeclarationComments()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments != null &&
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments.
                        idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                    blVisitorsVisaApplicationCharactorDeclarationComments lblVisitorsVisaApplicationCharactorDeclarationComments = new blVisitorsVisaApplicationCharactorDeclarationComments(ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments);
                    ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ibusVisitorsVisaApplicationCharactorDeclarationComments = lblVisitorsVisaApplicationCharactorDeclarationComments.LoadCharactorDeclarationComments();
                }



            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entVisitorsVisaApplicationDocumentsList LoadDocumentBasedonReferenceType(long primary_Applicant_Id)
        {
            entVisitorsVisaApplicationDocumentsList lentVisitorsVisaApplicationDocumentsList = new entVisitorsVisaApplicationDocumentsList();
            lentVisitorsVisaApplicationDocumentsList.PlstentVisitorsVisaApplicationDocuments.Clear();
            try
            {
                List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();

                if (primary_Applicant_Id > 0)
                {
                    lstbusVisitorsVisaApplicationDocuments = LoadbusDocumentBasedonReferenceType(primary_Applicant_Id);
                    if (lstbusVisitorsVisaApplicationDocuments != null && lstbusVisitorsVisaApplicationDocuments.Count > 0)
                    {
                        foreach (var obj in lstbusVisitorsVisaApplicationDocuments)
                        {
                            lentVisitorsVisaApplicationDocumentsList.PlstentVisitorsVisaApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentVisitorsVisaApplicationDocumentsList;
        }

        public List<busVisitorsVisaApplicationDocuments> LoadbusDocumentBasedonReferenceType(long primary_Applicant_Id)
        {
            List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();

            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (primary_Applicant_Id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    lstbusVisitorsVisaApplicationDocuments = LoadPermitApplicationDocument(primary_Applicant_Id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusVisitorsVisaApplicationDocuments);


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusVisitorsVisaApplicationDocuments;
        }

        private List<busVisitorsVisaApplicationDocuments> LoadPermitApplicationDocument(long alngInvestorPermitApplicationID, long alngEmployeerSourceId, string astrSourceType)
        {
            List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_VISITORS_VISA_LoadDocumentsAndChild_New", new string[] { "@VISITORS_PERMIT_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { alngInvestorPermitApplicationID, alngEmployeerSourceId, astrSourceType });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusVisitorsVisaApplicationDocuments = blBase.GetList<busVisitorsVisaApplicationDocuments>(ldtset.Tables[0]).ToList();


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busVisitorsVisaApplicationDocumentDetail> lstbusVisitorsVisaApplicationDocumentDetail = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusVisitorsVisaApplicationDocuments != null && lstbusVisitorsVisaApplicationDocuments.Count > 0)
                        {
                            if (lstbusVisitorsVisaApplicationDocumentDetail != null && lstbusVisitorsVisaApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments in lstbusVisitorsVisaApplicationDocuments)
                                {
                                    List<busVisitorsVisaApplicationDocumentDetail> lsstbusVisitorsVisaApplicationDocumentDetail = lstbusVisitorsVisaApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.visitors_visa_application_documents_id == lbusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id).ToList();


                                    if (lsstbusVisitorsVisaApplicationDocumentDetail != null && lsstbusVisitorsVisaApplicationDocumentDetail.Count > 0)
                                    {
                                        lbusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails = lsstbusVisitorsVisaApplicationDocumentDetail;


                                        foreach (busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail in lbusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                                        {
                                            lbusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusVisitorsVisaApplicationDocumentDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }
            return lstbusVisitorsVisaApplicationDocuments;
        }



        private void LoadDocumentfromMasterConfig(List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments)
        {
            try
            {

                string Is_qualified = "N";

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { ibusPermitApplication.idoBase.Reference_Type, ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {

                    if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                        {
                            string DocumentTypeValue = string.Empty;
                            string Mandatory = string.Empty;
                            if (lDataRow["DOCUMENT_TYPE_VALUE"] != DBNull.Value)
                            {
                                DocumentTypeValue = lDataRow["DOCUMENT_TYPE_VALUE"].ToString();
                            }
                            if (lDataRow["DOCUMENT_TYPE_VALUE"] != DBNull.Value)
                            {
                                DocumentTypeValue = lDataRow["DOCUMENT_TYPE_VALUE"].ToString();
                            }
                            if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                            {
                                Mandatory = lDataRow["IS_MANDATORY"].ToString();
                            }
                            if (!CheckTheDocumentAlreadyExists(lstbusVisitorsVisaApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
                                lbusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_id = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id;
                                lbusVisitorsVisaApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusVisitorsVisaApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusVisitorsVisaApplicationDocuments.Add(lbusVisitorsVisaApplicationDocuments);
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

        private bool CheckTheDocumentAlreadyExists(List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments, string strDocumentTypeValue, string mandatory)
        {
            bool Result = false;
            if (lstbusVisitorsVisaApplicationDocuments != null && lstbusVisitorsVisaApplicationDocuments.Count > 0)
            {
                busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = lstbusVisitorsVisaApplicationDocuments.Where(x => x.
                idoBase.document_type_value == strDocumentTypeValue).FirstOrDefault();

                if (lbusVisitorsVisaApplicationDocuments != null)
                {
                    lbusVisitorsVisaApplicationDocuments.idoBase.is_mandatory = mandatory;
                    Result = true;
                }

            }
            return Result;
        }

        public void SaveApplicationDeclaration()
        {
            try
            {
                if (ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationDeclaration != null && ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationDeclaration.Count > 0)
                {
                    foreach (busVisitorsVisaApplicationDeclaration lbusVisitorsVisaApplicationDeclaration in ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationDeclaration)
                    {
                        lbusVisitorsVisaApplicationDeclaration.idoBase.visitors_visa_application_primary_applicant_detail_id = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;
                        lbusVisitorsVisaApplicationDeclaration.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;

                        blVisitorsVisaApplicationDeclaration LblVisitorsVisaApplicationDeclaration = new blVisitorsVisaApplicationDeclaration(lbusVisitorsVisaApplicationDeclaration);
                        LblVisitorsVisaApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SubmitVisitorsVisaPermitApplication()
        {
            if (ibusPermitApplication.userInfo == null)
                ibusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;
                    ibusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                    ibusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                    ibusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    ibusPermitApplication.idoBase.submitted_date = DateTime.Now;
                    JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                    ibusPermitApplication.idoBase.submitted_by_source_value = lJWTUserData.Login_Type;
                    ibusPermitApplication.idoBase.submitted_by_source_primary_key = lJWTUserData.user_serial_id;
                    Save();

                    LoadandSaveApplicationFees();

                    SendEmailForSucessfullSubmission();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        private void SendEmailForSucessfullSubmission()
        {
            try
            {
                string PrimaryContactMail = "";

                busIndividualUser lbusIndividualUser = new busIndividualUser();


                string ccmailids = ibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.email_id;

                if (ibusPermitApplication.idoBase.applied_by_value == "INDIL")
                {
                    lbusIndividualUser = new busIndividualUser()
                    {
                        idoBase = new cdoIndividualUser()
                        {
                            individual_user_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blIndividualUser(lbusIndividualUser).Refresh();

                    PrimaryContactMail = lbusIndividualUser.idoBase.verified_email_id;
                }

                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null && !string.IsNullOrWhiteSpace(PrimaryContactMail))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail(ibusPermitApplication, lbusIndividualUser);


                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.visitorsVisaApplicationSubmmitted, ibusPermitApplication.userInfo, null, ccmailids);
                    InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, ibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void InsertPermitApplicationEmailHistory(cdoCommunicationTracking abusWorkflowElementStepEmailHistory, busPermitApplication aibusPermitApplication)
        {
            try
            {
                if (abusWorkflowElementStepEmailHistory != null)
                {
                    if (abusWorkflowElementStepEmailHistory != null)
                    {
                        busPermitApplicationEmailHistory lbusPermitApplicationEmailHistory = new busPermitApplicationEmailHistory();
                        lbusPermitApplicationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusPermitApplicationEmailHistory.idoBase.permit_application_id = aibusPermitApplication.idoBase.permit_application_id;
                        lbusPermitApplicationEmailHistory.idoBase.email_tracking_id = abusWorkflowElementStepEmailHistory.communication_tracking_id;
                        lbusPermitApplicationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusPermitApplicationEmailHistory.idoBase.sent_date = DateTime.Now;
                        lbusPermitApplicationEmailHistory.idoBase.status_value = abusWorkflowElementStepEmailHistory.sent_status_value;
                        blPermitApplicationEmailHistory lblPermitApplicationEmailHistory = new blPermitApplicationEmailHistory(lbusPermitApplicationEmailHistory);
                        lblPermitApplicationEmailHistory.SavePermitApplicationEmailHistory();

                        if (aibusPermitApplication.ilstbusPermitApplicationEmailHistory == null)
                            aibusPermitApplication.ilstbusPermitApplicationEmailHistory = new List<busPermitApplicationEmailHistory>();

                        aibusPermitApplication.ilstbusPermitApplicationEmailHistory.Add(lbusPermitApplicationEmailHistory);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForApplicationSumbissionEmail(busPermitApplication aibusPermitApplication, busIndividualUser abusIndividualUser)
        {
            List<string> lststring = new List<string>();
            try
            {

                string individual_User_Name = "";
                if (abusIndividualUser != null)
                {

                    individual_User_Name = string.Concat(abusIndividualUser.idoBase.first_name, abusIndividualUser.idoBase.last_name);
                }

                string permitType = "";
                if (!string.IsNullOrWhiteSpace(aibusPermitApplication.idoBase.permit_type_description))
                {
                    permitType = aibusPermitApplication.idoBase.permit_type_description;
                }
                else
                {
                    blPermitApplication lblPermitApplication = new blPermitApplication(aibusPermitApplication);
                    lblPermitApplication.iDLBase.UpdateConfigValueDescription();
                    permitType = aibusPermitApplication.idoBase.permit_type_description;
                }
                string dependentCount = "0";

                if (aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail != null &&
                    aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    dependentCount = aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Count().ToString();
                }

                lststring.Add(permitType);
                string fullname = aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.given_names + aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(fullname);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                lststring.Add(individual_User_Name);
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(aibusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.passport_number);
                lststring.Add(dependentCount);
                lststring.Add("");

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return lststring;
        }


        private void LoadandSaveApplicationFees()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    string Is_qualified = "N";
                    //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisistorVisaFeesBasedOnRefTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID", "@ENTRY_TYPE_VALUE" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.entry_type_value});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationFees = new List<busVisitorsVisaApplicationFees>();

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busVisitorsVisaApplicationFees lbusVisitorsVisaApplicationFees = new busVisitorsVisaApplicationFees();

                                lbusVisitorsVisaApplicationFees.idoBase.visitors_visa_application_id = ibusPermitApplication.ibusVisitorsVisaApplication.idoBase.visitors_visa_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusVisitorsVisaApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }



                                blVisitorsVisaApplicationFees lblVisitorsVisaApplicationFees = new blVisitorsVisaApplicationFees(lbusVisitorsVisaApplicationFees);
                                lblVisitorsVisaApplicationFees.SaveVisitorsVisaApplicationFees();

                                ibusPermitApplication.ibusVisitorsVisaApplication.ilstbusVisitorsVisaApplicationFees.Add(lbusVisitorsVisaApplicationFees);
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

        public busPermitApplication LoadPermitApplicationByVisitorsVisaApplicationId(long visitorsVisaApplicationId)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock)\r\njoin APP_VISITORS_VISA_APPLICATION wrk with(nolock) on wrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID where VISITORS_VISA_APPLICATION_ID=@VISITORS_VISA_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@VISITORS_VISA_APPLICATION_ID" }, new object[] { visitorsVisaApplicationId }).FirstOrDefault();
            }

            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplication;
        }


        public entVisitorsVisaApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long Visitors_visa_Application_Id, long sourceid = 0, string sourcetype = null)
        {
            entVisitorsVisaApplicationDocumentsList lstentVisitorsVisaApplicationDocumentsList = new entVisitorsVisaApplicationDocumentsList();
            List<busVisitorsVisaApplicationDocuments> lstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();
            try
            {
                if (Visitors_visa_Application_Id > 0)
                {
                    lstbusVisitorsVisaApplicationDocuments = LoadPermitApplicationDocument(Visitors_visa_Application_Id, sourceid, sourcetype);
                }
                //ibusPermitApplication.idoBase.permit_application_id= 
                ibusPermitApplication.idoBase.Reference_Type = sourcetype;
                LoadDocumentfromMasterConfig(lstbusVisitorsVisaApplicationDocuments);

                if (lstbusVisitorsVisaApplicationDocuments != null && lstbusVisitorsVisaApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusVisitorsVisaApplicationDocuments)
                    {
                        lstentVisitorsVisaApplicationDocumentsList.PlstentVisitorsVisaApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentVisitorsVisaApplicationDocumentsList;
        }

        /// <summary>
        /// Newly Added.....s
        /// </summary>
        private void CheckPermitStatusValue()
        {
            var category = ibusPermitApplication.idoBase.permit_category_value;
            var permitApplicationId = ibusPermitApplication.idoBase.permit_application_id;

            if (category == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
            {
                var visa = dlBase.Select<busVisa>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.visa_id).FirstOrDefault();

                if (visa?.idoBase?.visa_id > 0) SetPermitStatus(visa.idoBase.permit_status_value, visa.idoBase.ibms_permit_ref_no, visa.idoBase.permit_number);
            }
            else if (category == PermitApplicationConstants.PermitApplication.exemption_category)
            {
                var exemption = dlBase.Select<busExemption>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.exemption_id).FirstOrDefault();

                if (exemption?.idoBase?.exemption_id > 0) SetPermitStatus(exemption.idoBase.exemption_status_value, exemption.idoBase.ibms_exemption_ref_no, exemption.idoBase.exemption_number);
            }
            else if (category == PermitApplicationConstants.PermitApplication.citizenship_category)
            {
                var citizenship = dlBase.Select<busCitizenship>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.citizenship_id).FirstOrDefault();

                if (citizenship?.idoBase?.citizenship_id > 0) SetPermitStatus(citizenship.idoBase.permit_status_value, citizenship.idoBase.ibms_permit_ref_no, citizenship.idoBase.permit_number);
            }
            else
            {
                var permit = dlBase.Select<busPermit>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.permit_id).FirstOrDefault();

                if (permit?.idoBase?.permit_id > 0) SetPermitStatus(permit.idoBase.permit_status_value, permit.idoBase.ibms_permit_ref_no, permit.idoBase.permit_number);
            }
        }

        private void SetPermitStatus(string status, string refNo, string permitNumber)
        {
            ibusPermitApplication.idoBase.permit_status_value = status;

            ibusPermitApplication.idoBase.is_permit_active = (status == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit && !string.IsNullOrEmpty(refNo) && !string.IsNullOrEmpty(permitNumber)) ? "Y" : "N";
        }
    }
}
