using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Presentation;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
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

        public bool ISSonandDaughterDOBValidation = false;

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.old_value = string.Empty;
            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.old_value = JsonUtility.SerializeObject(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase);
            return base.BeforeSave();
        }

        public void SaveResidentPermitApplicationPrimaryApplicantDependentDetail()
        {
            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.errorMsgList = new List<uMessage>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails != null || ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase != null)
                {
                    DateTime Applieddateplus3years = ApplicationWrapper.Applieddateplus3years(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.applied_date);
                    /// ValidateDependentDetailsWithPrincipleDependentDetails();
                    ValidateSpouseAlreadyExists();
                    ValidationforSonandDaughterDOB();

                    if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.errorMsgList == null || ibusResidentPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Count == 0)
                    {
                        
                        Save();
                        if (ISSonandDaughterDOBValidation == true)
                        {
                            DependentSonandDaughterInfoMessageSet(Applieddateplus3years);
                        }

                        if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.ilstbusResidentPermitApplicationCharactorDeclaration.Count > 0)
                        {
                            foreach (busResidentPermitApplicationCharactorDeclaration lbusResidentPermitApplicationCharactorDeclaration in ibusResidentPermitApplicationPrimaryApplicantDependentDetails.ilstbusResidentPermitApplicationCharactorDeclaration)
                            {
                                lbusResidentPermitApplicationCharactorDeclaration.idoBase.declaration_source_id = ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id;
                                lbusResidentPermitApplicationCharactorDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                                if (!string.IsNullOrEmpty(lbusResidentPermitApplicationCharactorDeclaration.idoBase.is_checked))
                                {
                                    if (string.IsNullOrWhiteSpace(lbusResidentPermitApplicationCharactorDeclaration.idoBase.is_checked))
                                    {
                                        lbusResidentPermitApplicationCharactorDeclaration.idoBase.is_checked = " ";
                                    }
                                    blResidentPermitApplicationCharactorDeclaration lblResidentPermitApplicationCharactorDeclaration = new blResidentPermitApplicationCharactorDeclaration(lbusResidentPermitApplicationCharactorDeclaration);
                                    lblResidentPermitApplicationCharactorDeclaration.SaveCharacterDeclaration();
                                }
                            }
                        }

                        //Dependent Character Declaration Comments
                        if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.ibusResidentPermitApplicationCharactorDeclarationComments != null &&
                           !string.IsNullOrWhiteSpace(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.ibusResidentPermitApplicationCharactorDeclarationComments.idoBase.comments))
                        {

                            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.ibusResidentPermitApplicationCharactorDeclarationComments.idoBase.resident_permit_application_primary_applicant_detail_id = ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id;

                            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.ibusResidentPermitApplicationCharactorDeclarationComments.idoBase.declaration_source_id = ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id;
                           
                          
                                blResidentPermitApplicationCharactorDeclarationComments lblResidentPermitApplicationCharactorDeclarationComments = new blResidentPermitApplicationCharactorDeclarationComments(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.ibusResidentPermitApplicationCharactorDeclarationComments);

                                lblResidentPermitApplicationCharactorDeclarationComments.SaveDeclarationComment();
                            
                            
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        public void ValidateDependentDetailsWithPrincipleDependentDetails()
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            busResidentPermitApplicationPrimaryApplicantDetail lbusResidentPermitApplicationPrimaryApplicantDetail = new busResidentPermitApplicationPrimaryApplicantDetail();
            try
            {
                lbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "PERMIT_APPLICATION_ID" },
                 new string[] { "=" }, new object[] { ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.permit_application_id }).LastOrDefault();

                if (!string.IsNullOrWhiteSpace(lbusPermitApplication.idoBase.principal_applicant_permit_number) && string.Equals(lbusPermitApplication.idoBase.principal_applicant_permit_type_value, "STUPR"))
                {

                    string Qruery = @"select APDD.* from APP_PERMIT AP WITH(NOLOCK)
LEFT JOIN APP_PERMIT_APPLICATION APA  WITH(NOLOCK) ON APA.PERMIT_APPLICATION_ID = AP.PERMIT_APPLICATION_ID
LEFT JOIN APP_STUDY_PERMIT_APPLICATION ARP WITH(NOLOCK) ON ARP.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID
LEFT JOIN APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL APP WITH(NOLOCK) ON APP.STUDY_PERMIT_APPLICATION_ID = ARP.STUDY_PERMIT_APPLICATION_ID
LEFT JOIN APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENT_DETAILS APDD WITH(NOLOCK) ON APDD.STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = 
APP.STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID
WHERE AP.IBMS_PERMIT_REF_NO = @IBMS_PERMIT_REF_NO and AP.PERMIT_CATEGORY_VALUE =@PERMIT_CATEGORY_VALUE and 
APDD.GIVEN_NAME =@GIVEN_NAME and APDD.RELATIONSHIP_VALUE =@RELATIONSHIP_VALUE and APDD.GENDER_VALUE =@GENDER_VALUE
and APDD.DATE_OF_BIRTH =@DATE_OF_BIRTH and APDD.PASSPORT_NO =@PASSPORT_NO";

                     lbusStudyPermitApplicationPrimaryApplicantDependentDetails = dlBase.Select<busStudyPermitApplicationPrimaryApplicantDependentDetails>(
                        Qruery, new string[] { "@IBMS_PERMIT_REF_NO", "@PERMIT_CATEGORY_VALUE", "@GIVEN_NAME", "@RELATIONSHIP_VALUE", "@GENDER_VALUE", "@DATE_OF_BIRTH", "@PASSPORT_NO" },
                        new object[] { lbusPermitApplication.idoBase.principal_applicant_permit_number,
                            lbusPermitApplication.idoBase.permit_category_value, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.given_name
                            ,ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.relationship_value, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.gender_value,
                         ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.passport_no} ).FirstOrDefault();

                    if (lbusStudyPermitApplicationPrimaryApplicantDependentDetails != null && lbusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase != null)
                    {
                         lbusResidentPermitApplicationPrimaryApplicantDetail = dlBase.Select<busResidentPermitApplicationPrimaryApplicantDetail>(new string[] { "PERMIT_APPLICATION_ID" },
                          new string[] { "=" }, new object[] { ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id }).LastOrDefault();

                        if(lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null && lbusResidentPermitApplicationPrimaryApplicantDetail != null)
                        {
                            lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_dependent_include_in_principal_applicant = "Y";
                        }
                       
                    }

                    if(lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null && lbusResidentPermitApplicationPrimaryApplicantDetail != null)
                    {
                        blResidentPermitApplicationPrimaryApplicantDetail lblResidentPermitApplicationPrimaryApplicantDetail = new blResidentPermitApplicationPrimaryApplicantDetail(lbusResidentPermitApplicationPrimaryApplicantDetail);
                        lblResidentPermitApplicationPrimaryApplicantDetail.SaveResidentPermitApplicationPrimaryApplicantDetail();
                    }
                }
                else if (!string.IsNullOrWhiteSpace(lbusPermitApplication.idoBase.principal_applicant_application_number))
                {
                    string Qruery = @"select APDD.* from APP_PERMIT_APPLICATION APA  WITH(NOLOCK)
LEFT JOIN APP_STUDY_PERMIT_APPLICATION ARP WITH(NOLOCK) ON ARP.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID
LEFT JOIN APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL APP WITH(NOLOCK) ON APP.STUDY_PERMIT_APPLICATION_ID = ARP.STUDY_PERMIT_APPLICATION_ID
LEFT JOIN APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENT_DETAILS APDD WITH(NOLOCK) ON APDD.STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = 
APP.STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID
WHERE APA.PERMIT_APPLICATION_NO = @PERMIT_APPLICATION_NO and AP.PERMIT_CATEGORY_VALUE =@PERMIT_CATEGORY_VALUE and 
APDD.GIVEN_NAME =@GIVEN_NAME and APDD.RELATIONSHIP_VALUE =@RELATIONSHIP_VALUE and APDD.GENDER_VALUE =@GENDER_VALUE
and APDD.DATE_OF_BIRTH =@DATE_OF_BIRTH and APDD.PASSPORT_NO =@DATE_OF_BIRTH";

                     lbusStudyPermitApplicationPrimaryApplicantDependentDetails = dlBase.Select<busStudyPermitApplicationPrimaryApplicantDependentDetails>(
                        Qruery, new string[] { "@PERMIT_APPLICATION_NO", "@PERMIT_CATEGORY_VALUE", "@GIVEN_NAME", "@RELATIONSHIP_VALUE", "@GENDER_VALUE", "@DATE_OF_BIRTH", "@PASSPORT_NO" },
                        new object[] { lbusPermitApplication.idoBase.principal_applicant_application_number,
                            lbusPermitApplication.idoBase.permit_category_value, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.given_name
                            ,ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.relationship_value, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.gender_value,
                         ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.passport_no}).FirstOrDefault();

                    if (lbusStudyPermitApplicationPrimaryApplicantDependentDetails != null && lbusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase != null)
                    {
                        lbusResidentPermitApplicationPrimaryApplicantDetail = dlBase.Select<busResidentPermitApplicationPrimaryApplicantDetail>(new string[] { "PERMIT_APPLICATION_ID" },
                         new string[] { "=" }, new object[] { ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id }).LastOrDefault();

                        if (lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null && lbusResidentPermitApplicationPrimaryApplicantDetail != null)
                        {
                            if (lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null && lbusResidentPermitApplicationPrimaryApplicantDetail != null)
                            {
                                lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_dependent_include_in_principal_applicant = "Y";
                            }
                        }

                    }

                    if (lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null && lbusResidentPermitApplicationPrimaryApplicantDetail != null)
                    {
                        blResidentPermitApplicationPrimaryApplicantDetail lblResidentPermitApplicationPrimaryApplicantDetail = new blResidentPermitApplicationPrimaryApplicantDetail(lbusResidentPermitApplicationPrimaryApplicantDetail);
                        lblResidentPermitApplicationPrimaryApplicantDetail.SaveResidentPermitApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        public List<busResidentPermitApplicationPrimaryApplicantDependentDetails> LoadResidentPermitApplicationPrimaryApplicantDependentDetails(busPermitApplication abusPermitApplication)
        {
            List<busResidentPermitApplicationCharactorDeclaration> lstbusResidentPermitApplicationCharactorDeclarations = new List<busResidentPermitApplicationCharactorDeclaration>();
            List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = dlBase.Select<busResidentPermitApplicationPrimaryApplicantDependentDetails>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id }).ToList();

                if(lstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null && lstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                {
                    foreach(var obj in lstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
                    {
                        if (obj.idoBase.resident_permit_application_primary_applicant_dependent_details_id > 0)
                        {
                            obj.ibusResidentPermitApplicationCharactorDeclarationComments = dlBase.Select<busResidentPermitApplicationCharactorDeclarationComments>(new string[]
                                    { "DECLARATION_SOURCE_ID" }, new string[] { "=" }, new object[]
                                    { obj.idoBase.resident_permit_application_primary_applicant_dependent_details_id }).FirstOrDefault();

                            abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase=obj.idoBase;

                            entResidentPermitApplicationCharactorDeclarationList lstentResidentPermitApplicationCharactorDeclarationList = 
                                new blResidentPermitApplication(abusPermitApplication).LoadResidentPermitCharactorDeclarationBasedonReferenceType();

                            if (lstentResidentPermitApplicationCharactorDeclarationList != null)
                            {
                                foreach (var objj in lstentResidentPermitApplicationCharactorDeclarationList.PstentResidentPermitApplicationCharactorDeclaration)
                                {
                                    busResidentPermitApplicationCharactorDeclaration lbusResidentPermitApplicationCharactorDeclaration = new busResidentPermitApplicationCharactorDeclaration();
                                    lbusResidentPermitApplicationCharactorDeclaration.GetBus(objj);
                                    obj.ilstbusResidentPermitApplicationCharactorDeclaration.Add(lbusResidentPermitApplicationCharactorDeclaration);
                                }
                            }


                            obj.ilstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
                            List<busResidentPermitApplicationDocuments> lstDependet = new List<busResidentPermitApplicationDocuments>();

                            lstDependet = new blResidentPermitApplication(abusPermitApplication).LoadbusDocumentBasedonReferenceType(abusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id);

                            if (lstDependet != null && lstDependet.Count > 0)
                            {
                                entDDL lentddl = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);

                                foreach (var document in lstDependet)
                                {
                                    if (lentddl != null)
                                    {
                                        document.ientDDLClass = lentddl.Value.Where(x => x.Constant == document.idoBase.document_type_value).FirstOrDefault();
                                    }

                                    obj.ilstbusResidentPermitApplicationDocuments.Add(document);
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
        //public void DeleteResidentPermitApplicationPrimaryApplicantDependentDetails()
        //{
        //    try
        //    {
        //        if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id > 0)
        //        {
        //            Open();
        //            long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id;

        //            HardDelete();
        //            //lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = LoadResidentPermitApplicationPrimaryApplicantDependentDetails(ResidentPermitPrimaryApplicantId);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //    }

        //   // return lstbusResidentPermitApplicationPrimaryApplicantDependentDetails;
        //}
        public List<busResidentPermitApplicationPrimaryApplicantDependentDetails> DeleteResidentPermitApplicationPrimaryApplicantDependentsDetail()
        {
            List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentsDetail = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id > 0)
                {
                    Open();

                    DataSet lstChilds = dlBase.SelectSP("APP_SP_DeleteResidentPermitDependentChilds",
             new string[] { "@RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL_ID" }, new object[] { ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id });

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busResidentPermitApplicationPrimaryApplicantDependentDetails>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusResidentPermitApplicationPrimaryApplicantDependentsDetail;
        }



        private void ValidateSpouseAlreadyExists()
        {
            try
            {
                List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = dlBase.Select<busResidentPermitApplicationPrimaryApplicantDependentDetails>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, 
                    new string[] { "=" }, new object[] { ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id }).ToList();

                if (lstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null && lstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                {
                    if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.relationship_value == MasterConstants.spouse_relationship_value)
                    {
                        lstbusResidentPermitApplicationPrimaryApplicantDependentDetails =
                        lstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Where(x => x.idoBase.relationship_value == ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.relationship_value
                        && x.idoBase.resident_permit_application_primary_applicant_detail_id == ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_detail_id
                        && x.idoBase.resident_permit_application_primary_applicant_dependent_details_id != ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id).ToList();

                        if (lstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null && lstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                        {
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3536);
                            luMessage.errorMsgType = messageType.Error;
                            //luMessage.errorMsg = "Spouse is Already added in the Dependent List";
                            ibusResidentPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Add(luMessage);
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
                if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.relationship_value == MasterConstants.son_relationship_value ||
                    ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.relationship_value == MasterConstants.daughter_relationship_value)
                {
                    bool isabove18 = false;
                    int age = 0;
                    isabove18 = ApplicationWrapper.IsAbove18(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth.Value);
                    age = ApplicationWrapper.CalculateAge(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth.Value);
                    DateTime Applieddateplus3years = ApplicationWrapper.Applieddateplus3years(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.applied_date);
                    if (isabove18)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3537);
                        luMessage.errorMsgType = messageType.Error;
                        //luMessage.errorMsg = "Son or Daughter Age is above 18.So Please apply the Special Purpose resident Permit";
                        ibusResidentPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Add(luMessage);
                    }
                    else
                    {
                        bool IsAbove18fromApplieddateplus3years = false;
                        IsAbove18fromApplieddateplus3years = ApplicationWrapper.IsAbove18fromApplieddateplus3years(ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.applied_date, ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth.Value);

                        if (IsAbove18fromApplieddateplus3years)
                        {
                            DependentSonandDaughterInfoMessageSet(Applieddateplus3years);
                            ISSonandDaughterDOBValidation = true;
                        }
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
                    luMessage.errorMsg = string.Format(luMessage.errorMsg, applieddateplus3years.ToString("yyyy-MM-dd"));

                //luMessage.errorMsg = "This dependent permit until this {0} for son or Daughter.After that you have to apply for the Special Purpose resident Permit.";
                ibusResidentPermitApplicationPrimaryApplicantDependentDetails.infoMessge = luMessage;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteResidentPermitApplicationPrimaryApplicantDependents()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDependentDetails != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id > 0)
                {
                    Open();
                    HardDelete();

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
