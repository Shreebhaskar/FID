using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGCommonServiceContract;
using Master.Entity;

namespace InternalBusinessLogics
{
    public class blExemptionApplicationPrimaryApplicantDependentsDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantDependentsDetail ibusExemptionApplicationPrimaryApplicantDependentsDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantDependentsDetail(busExemptionApplicationPrimaryApplicantDependentsDetail abusExemptionApplicationPrimaryApplicantDependentsDetail) : base(abusExemptionApplicationPrimaryApplicantDependentsDetail)
        {
            ibusExemptionApplicationPrimaryApplicantDependentsDetail = abusExemptionApplicationPrimaryApplicantDependentsDetail;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public bool ISSonandDaughterDOBValidation = false;
        public void SaveExemptionApplicationPrimaryApplicantDependentDetail()
        {
            ibusExemptionApplicationPrimaryApplicantDependentsDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDependentsDetail != null || ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase != null)
                {
                    /// ValidateDependentDetailsWithPrincipleDependentDetails();
                    ValidateSpouseAlreadyExists();
                    ValidationforSonandDaughterDOB();

                    if (ibusExemptionApplicationPrimaryApplicantDependentsDetail.errorMsgList == null || ibusExemptionApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0)
                    {
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        private void ValidateSpouseAlreadyExists()
        {
            try
            {
                List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busExemptionApplicationPrimaryApplicantDependentsDetail>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                    new string[] { "=" }, new object[] { ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id }).ToList();

                if (ibusExemptionApplicationPrimaryApplicantDependentsDetail != null && lstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    if (ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.spouse_relationship_value)
                    {
                        lstbusExemptionApplicationPrimaryApplicantDependentsDetail =
                        lstbusExemptionApplicationPrimaryApplicantDependentsDetail.Where(x => x.idoBase.relationship_value == ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value
                        && x.idoBase.exemption_application_primary_applicant_detail_id == ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_detail_id
                        && x.idoBase.exemption_application_primary_applicant_dependents_detail_id != ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id).ToList();

                        if (lstbusExemptionApplicationPrimaryApplicantDependentsDetail != null && lstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
                        {
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3536);
                            luMessage.errorMsgType = messageType.Error;
                            //luMessage.errorMsg = "Spouse is Already added in the Dependent List";
                            ibusExemptionApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ValidationforSonandDaughterDOB()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.son_relationship_value ||
                    ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.daughter_relationship_value)
                {
                    bool isabove18 = false;
                    int age = 0;
                    isabove18 = ApplicationWrapper.IsAbove18(ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth.Value);
                    age = ApplicationWrapper.CalculateAge(ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth.Value);
                    DateTime Applieddateplus3years = ApplicationWrapper.Applieddateplus3years(ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.applied_date);
                    if (isabove18)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3537);
                        luMessage.errorMsgType = messageType.Error;
                        //luMessage.errorMsg = "Son or Daughter Age is above 18.So Please apply the Special Purpose resident Permit";
                        ibusExemptionApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        private void DependentSonandDaughterInfoMessageSet(DateTime applieddateplus3years)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3538);
                luMessage.errorMsgType = messageType.Information;

                if (luMessage.errorMsg.Contains("{0}"))
                    luMessage.errorMsg = string.Format(luMessage.errorMsg, applieddateplus3years);

                //luMessage.errorMsg = "This dependent permit until this {0} for son or Daughter.After that you have to apply for the Special Purpose resident Permit.";
                ibusExemptionApplicationPrimaryApplicantDependentsDetail.infoMessge = luMessage;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void OpenExemptionApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id > 0)
                {
                    Open();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public List<busExemptionApplicationPrimaryApplicantDependentsDetail> DeleteExemptionApplicationPrimaryApplicantDependentsDetail()
        {
            List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDependentsDetail != null && ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id > 0)
                {
                    Open();

                    DataSet lstChilds = dlBase.SelectSP("APP_SP_DeleteExemptionDependentChilds",
             new string[] { "@EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL_ID" }, new object[] { ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id });

                    HardDelete();
                    lstbusExemptionApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busExemptionApplicationPrimaryApplicantDependentsDetail>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusExemptionApplicationPrimaryApplicantDependentsDetail;
        }


        //public List<busExemptionApplicationPrimaryApplicantDependentsDetail> LoadExemptionApplicationPrimaryApplicantDependentDetails(busPermitApplication abusPermitApplication)
        //{
        //    List<busExemptionApplicationCharactorDeclaration> lstbusExemptionApplicationCharactorDeclaration = new List<busExemptionApplicationCharactorDeclaration>();
        //    List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
        //    try
        //    {
        //        lstbusExemptionApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busExemptionApplicationPrimaryApplicantDependentsDetail>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
        //             new string[] { "=" }, new object[] { abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id }).ToList();

        //        if (lstbusExemptionApplicationPrimaryApplicantDependentsDetail != null && lstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
        //        {
        //            foreach (var obj in lstbusExemptionApplicationPrimaryApplicantDependentsDetail)
        //            {
        //                if (obj.idoBase.exemption_application_primary_applicant_dependents_detail_id > 0)
        //                {                           

        //                    obj.ilstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
        //                    List<busExemptionApplicationDocuments> lstDependet = new List<busExemptionApplicationDocuments>();

        //                    lstDependet = new blExemptionApplication(abusPermitApplication).LoadbusDocumentBasedonReferenceType(abusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id);

        //                    if (lstDependet != null && lstDependet.Count > 0)
        //                    {
        //                        entDDL lentddl = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);

        //                        foreach (var document in lstDependet)
        //                        {
        //                            if (lentddl != null)
        //                            {
        //                                document.ientDDLClass = lentddl.Value.Where(x => x.Constant == document.idoBase.document_type_value).FirstOrDefault();
        //                            }

        //                            obj.ilstbusExemptionApplicationDocuments.Add(document);
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //    }

        //    return lstbusExemptionApplicationPrimaryApplicantDependentsDetail;
        //}

        public void OpenExemptionApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id > 0)
                {
                    Open();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busExemptionApplicationPrimaryApplicantDependentsDetail> SaveExemptionApplicationPrimaryApplicantDependentsDetail()
        {
            ibusExemptionApplicationPrimaryApplicantDependentsDetail.errorMsgList = new List<uMessage>();
            List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDependentsDetail != null && ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusExemptionApplicationPrimaryApplicantDependentsDetail.errorMsgList != null || ibusExemptionApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0)
                    {
                        if (string.IsNullOrWhiteSpace(ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.is_qualified))
                        {
                            ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.is_qualified = "Y";
                        }
                        Save();

                        DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_UpdateExemptionTableWhenExemptionDetailsEditedinInternal,
                            new string[] { "@SOURCE_PRIMARY_ID", "@APPLICANT_TYPE_VALUE", "@PERMIT_CATEGORY_VALUE", "@IS_QUALIFIED", "@USER_LOGIN_ID" },
                            new object[] { ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id, PermitApplicationConstants.PermitApplication.document_for_dependent_value, PermitApplicationConstants.PermitApplication.exemption_category, ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.is_qualified, ibusExemptionApplicationPrimaryApplicantDependentsDetail.userInfo.userLoginID });

                        if (ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_detail_id > 0)
                        {
                            lstbusExemptionApplicationPrimaryApplicantDependentsDetail = LoadExemptionApplicationPrimaryApplicantDependentDetails(ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.permit_application_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusExemptionApplicationPrimaryApplicantDependentsDetail;
        }
        public List<busExemptionApplicationPrimaryApplicantDependentsDetail> LoadExemptionApplicationPrimaryApplicantDependentDetails(long permit_application)
        {
            List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadPermitApplicationDependentDetailsForExemption", new string[] { "@PERMIT_APPLICATION_ID" },
                         new object[] { permit_application });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    // Document and DocumentDetail
                    List<busExemptionApplicationDocuments> lstApplicantionDOc = new List<busExemptionApplicationDocuments>();
                    List<busExemptionApplicationDocumentDetail> lstApplicationDocDetail = new List<busExemptionApplicationDocumentDetail>();
                    List<busExemptionApplicationDocumentDetailRejectionReason> lstbusExemptionApplicationDocumentDetailRejectionReason = new List<busExemptionApplicationDocumentDetailRejectionReason>();

                    if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        lstApplicantionDOc = blBase.GetList<busExemptionApplicationDocuments>(ldtset.Tables[1]).ToList();

                    }

                    if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                    {
                        lstApplicationDocDetail = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[2]).ToList();
                    }

                    if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                    {
                        lstbusExemptionApplicationDocumentDetailRejectionReason = blBase.GetList<busExemptionApplicationDocumentDetailRejectionReason>(ldtset.Tables[4]).ToList();
                    }
                    if (lstApplicationDocDetail != null && lstApplicationDocDetail.Count > 0)
                    {
                        foreach (var lbusExemptionApplicationDocumentsDetail in lstApplicationDocDetail)
                        {
                            if (!string.IsNullOrWhiteSpace(lbusExemptionApplicationDocumentsDetail.idoBase.changed_by))
                            {
                                lbusExemptionApplicationDocumentsDetail.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusExemptionApplicationDocumentsDetail.idoBase.changed_by);
                                //CalculateDocumentExpiryDaysr(lbusExemptionApplicationDocumentsDetail);
                            }
                        }
                    }

                    List<entDocumentFile> lstdocfile = new List<entDocumentFile>();
               
                    // Exemption Application Primary Applicant Dependents Detail
                    if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                    {
                        lstbusExemptionApplicationPrimaryApplicantDependentsDetail = blBase.GetList<busExemptionApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[0]).ToList();

                        if (lstbusExemptionApplicationPrimaryApplicantDependentsDetail != null &&
                           lstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
                        {
                            foreach (var Dependent in lstbusExemptionApplicationPrimaryApplicantDependentsDetail)
                            {

                                Dependent.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(Dependent.idoBase.modified_by);                           

                                if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                {
                                    List<busExemptionApplicationDocuments> lstdependentdocument = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value &&
                                    x.idoBase.document_for_source_id == Dependent.idoBase.exemption_application_primary_applicant_dependents_detail_id).ToList();

                                    if (lstdependentdocument.Any(x => x.idoBase.document_type_value == PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page))
                                    {
                                        Dependent.ilstbusExemptionApplicationDocuments.Add(lstdependentdocument.Where(x => x.idoBase.document_type_value == PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).FirstOrDefault());
                                    }

                                    Dependent.ilstbusExemptionApplicationDocuments.AddRange(lstdependentdocument.Where(x => x.idoBase.document_type_value != PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).ToList());

                                    if (Dependent.ilstbusExemptionApplicationDocuments != null && Dependent.ilstbusExemptionApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                    {
                                        foreach (var document in Dependent.ilstbusExemptionApplicationDocuments)
                                        {
                                            document.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                                .Where(x => x.idoBase.exemption_application_document_id == document.idoBase.exemption_application_document_id).ToList();

                                            //var DocFile = blBase.GetList<busExemptionApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                            foreach (var docDetail in document.ilstbusExemptionApplicationDocumentDetail)
                                            {
                                                if (docDetail.ientDocumentFile == null)
                                                    docDetail.ientDocumentFile = new entDocumentFile();

                                                docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                if (lstbusExemptionApplicationDocumentDetailRejectionReason != null && lstbusExemptionApplicationDocumentDetailRejectionReason.Count > 0)
                                                {
                                                    docDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason = lstbusExemptionApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.exemption_application_document_detail_id == docDetail.idoBase.exemption_application_document_detail_id).ToList();
                                                }
                                            }
                                        }

                                    }
                                }

                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionApplicationPrimaryApplicantDependentsDetail;
        }




    }
}
