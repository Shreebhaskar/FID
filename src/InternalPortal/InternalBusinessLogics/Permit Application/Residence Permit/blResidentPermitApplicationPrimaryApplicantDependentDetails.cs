using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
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
    public class blResidentPermitApplicationPrimaryApplicantDependentDetails : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantDependentDetails(busResidentPermitApplicationPrimaryApplicantDependentDetails abusResidentPermitApplicationPrimaryApplicantDependentDetails) : base(abusResidentPermitApplicationPrimaryApplicantDependentDetails)
        {
            ibusResidentPermitApplicationPrimaryApplicantDependentDetails = abusResidentPermitApplicationPrimaryApplicantDependentDetails;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDependentDetails ibusResidentPermitApplicationPrimaryApplicantDependentDetails { get; private set; }

        public override busBase BeforeSave()
        {
            //ApplicationWrapper.SetUserInfo();
            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.old_value = string.Empty;
            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.old_value = JsonUtility.SerializeObject(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase);
            return base.BeforeSave();
        }

        public List<busResidentPermitApplicationPrimaryApplicantDependentDetails> SaveResidentPermitApplicationPrimaryApplicantDetail()
        {
            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Count == 0)
                    {
                        if (string.IsNullOrWhiteSpace(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.is_qualified))
                        {
                            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.is_qualified = "Y";
                        }
                        Save();

                        DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_UpdatePermitTableWhenPermitDetailsEditedinInternal,
                            new string[] { "@SOURCE_PRIMARY_ID", "@APPLICANT_TYPE_VALUE", "@PERMIT_CATEGORY_VALUE", "@IS_QUALIFIED", "@USER_LOGIN_ID" },
                            new object[] { ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id, PermitApplicationConstants.PermitApplication.document_for_dependent_value, PermitApplicationConstants.PermitApplication.resident_permit_category, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.is_qualified, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.userInfo.userLoginID });

                        if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = LoadResidentPermitApplicationPrimaryApplicantDependentDetails(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.permit_application_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantDependentDetails;
        }
        public List<busResidentPermitApplicationPrimaryApplicantDependentDetails> LoadResidentPermitApplicationPrimaryApplicantDependentDetails(long permit_application)
        {
            List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadPermitApplicationDependentDetailsForResident", new string[] { "@PERMIT_APPLICATION_ID" },
                         new object[] { permit_application });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    // Document and DocumentDetail
                    List<busResidentPermitApplicationDocuments> lstApplicantionDOc = new List<busResidentPermitApplicationDocuments>();
                    List<busResidentPermitApplicationDocumentDetail> lstApplicationDocDetail = new List<busResidentPermitApplicationDocumentDetail>();
                    List<busResidentPermitApplicationDocumentDetailRejectionReason> lstbusResidentPermitApplicationDocumentDetailRejectionReason = new List<busResidentPermitApplicationDocumentDetailRejectionReason>();

                    if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                    {
                        lstApplicantionDOc = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[3]).ToList();

                    }

                    if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                    {
                        lstApplicationDocDetail = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[4]).ToList();
                    }

                    if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                    {
                        lstbusResidentPermitApplicationDocumentDetailRejectionReason = blBase.GetList<busResidentPermitApplicationDocumentDetailRejectionReason>(ldtset.Tables[6]).ToList();
                    }
                    if (lstApplicationDocDetail != null && lstApplicationDocDetail.Count > 0)
                    {
                        foreach (var lbusResidentPermitApplicationDocumentsDetail in lstApplicationDocDetail)
                        {
                            if (!string.IsNullOrWhiteSpace(lbusResidentPermitApplicationDocumentsDetail.idoBase.changed_by))
                            {
                                lbusResidentPermitApplicationDocumentsDetail.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusResidentPermitApplicationDocumentsDetail.idoBase.changed_by);
                                //CalculateDocumentExpiryDaysr(lbusResidentPermitApplicationDocumentsDetail);
                            }
                        }
                    }

                    List<entDocumentFile> lstdocfile = new List<entDocumentFile>();

                    //ResidentPermit Application Primary Applicant Dependents Detail
                    List<busResidentPermitApplicationCharactorDeclaration> lstdeclaration = new List<busResidentPermitApplicationCharactorDeclaration>();
                    List<busResidentPermitApplicationCharactorDeclarationComments> lstdeclarationcmt = new List<busResidentPermitApplicationCharactorDeclarationComments>();

                    if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                    {

                        lstdeclaration = blBase.GetList<busResidentPermitApplicationCharactorDeclaration>(ldtset.Tables[1]).ToList();
                    }

                    if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                    {

                        lstdeclarationcmt = blBase.GetList<busResidentPermitApplicationCharactorDeclarationComments>(ldtset.Tables[2]).ToList();
                    }

                    // ResidentPermit Application Primary Applicant Dependents Detail
                    if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                    {
                        lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = blBase.GetList<busResidentPermitApplicationPrimaryApplicantDependentDetails>(ldtset.Tables[0]).ToList();

                        if (lstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null &&
                           lstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                        {
                            foreach (var Dependent in lstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
                            {

                                Dependent.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(Dependent.idoBase.modified_by);

                                if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                                {
                                    if (Dependent.ilstbusResidentPermitApplicationCharactorDeclaration == null)
                                        Dependent.ilstbusResidentPermitApplicationCharactorDeclaration = new List<busResidentPermitApplicationCharactorDeclaration>();

                                    if (lstdeclaration != null && lstdeclaration.Count > 0)
                                    {
                                        Dependent.ilstbusResidentPermitApplicationCharactorDeclaration = lstdeclaration.Where(x => x.idoBase.declaration_source_id == Dependent.idoBase.resident_permit_application_primary_applicant_dependent_details_id).ToList();
                                    }

                                    if (lstdeclarationcmt != null && lstdeclarationcmt.Count > 0)
                                    {
                                        Dependent.ibusResidentPermitApplicationCharactorDeclarationComments = lstdeclarationcmt.Where(x => x.idoBase.declaration_source_id == Dependent.idoBase.resident_permit_application_primary_applicant_dependent_details_id).FirstOrDefault();
                                    }

                                }

                                if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                {
                                    List<busResidentPermitApplicationDocuments> lstdependentdocument = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value &&
                                    x.idoBase.document_for_source_id == Dependent.idoBase.resident_permit_application_primary_applicant_dependent_details_id).ToList();

                                    if (lstdependentdocument.Any(x => x.idoBase.document_type_value == PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page))
                                    {
                                        Dependent.ilstbusResidentPermitApplicationDocuments.Add(lstdependentdocument.Where(x => x.idoBase.document_type_value == PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).FirstOrDefault());
                                    }

                                    Dependent.ilstbusResidentPermitApplicationDocuments.AddRange(lstdependentdocument.Where(x => x.idoBase.document_type_value != PermitApplicationConstants.DocumentType.Passport_Bio_Data_Page).ToList());





                                    if (Dependent.ilstbusResidentPermitApplicationDocuments != null && Dependent.ilstbusResidentPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                    {
                                        foreach (var document in Dependent.ilstbusResidentPermitApplicationDocuments)
                                        {
                                            document.ilstbusResidentPermitApplicationDocumentDetail = lstApplicationDocDetail
                                                .Where(x => x.idoBase.resident_permit_application_document_id == document.idoBase.resident_permit_application_document_id).ToList();

                                            //var DocFile = blBase.GetList<busResidentPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                            foreach (var docDetail in document.ilstbusResidentPermitApplicationDocumentDetail)
                                            {
                                                if (docDetail.ientDocumentFile == null)
                                                    docDetail.ientDocumentFile = new entDocumentFile();

                                                docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                if (lstbusResidentPermitApplicationDocumentDetailRejectionReason != null && lstbusResidentPermitApplicationDocumentDetailRejectionReason.Count > 0)
                                                {
                                                    docDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason = lstbusResidentPermitApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.resident_permit_application_document_detail_id == docDetail.idoBase.resident_permit_application_document_detail_id).ToList();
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

            return lstbusResidentPermitApplicationPrimaryApplicantDependentDetails;
        }
        public void OpenResidentPermitApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id > 0)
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
        public List<busResidentPermitApplicationPrimaryApplicantDependentDetails> DeleteResidentPermitApplicationPrimaryApplicantDependentDetails()
        {
            List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = LoadResidentPermitApplicationPrimaryApplicantDependentDetails(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantDependentDetails;
        }
        public void OpenResidentPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id > 0)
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


    }
}
