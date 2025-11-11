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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    public class blInvestorPermitApplicationPrimaryApplicantDependentsDetail : blBase
    {
        public busInvestorPermitApplicationPrimaryApplicantDependentsDetail ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail { get; set; }
        public blInvestorPermitApplicationPrimaryApplicantDependentsDetail(busInvestorPermitApplicationPrimaryApplicantDependentsDetail abusInvestorPermitApplicationPrimaryApplicantDependentsDetail) : base(abusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
        {
            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail = abusInvestorPermitApplicationPrimaryApplicantDependentsDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase);
        }

        public bool ISSonandDaughterDOBValidation = false;

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.old_value = string.Empty;
            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase);
            return base.BeforeSave();
        }
        public void SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null)
                {


                    DateTime Applieddateplus3years = ApplicationWrapper.Applieddateplus3years(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.applied_date);
                    ValidateMandatoryFields();
                    ValidateSpouseAlreadyExists();
                    ValidationforSonandDaughterDOB();

                    //ValidateExistingPermitNumberForInvestorBalancedApplication();
                    if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ISSonandDaughterDOBValidation == true)
                        {
                            DependentSonandDaughterInfoMessageSet(Applieddateplus3years);
                        }

                        ////Dependent Document
                        //if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments.Count > 0)
                        //{
                        //    foreach (busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments in ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments)
                        //    {
                        //        lbusInvestorPermitApplicationDocuments.idoBase.document_for_source_id = ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id;
                        //        blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(lbusInvestorPermitApplicationDocuments);
                        //        lblInvestorPermitApplicationDocuments.SaveInvestorPermitApplicationDocuments();
                        //    }
                        //}

                        //Dependent Character Declaration
                        if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration.Count > 0)
                        {
                            foreach (busInvestorPermitApplicationCharacterDeclaration lbusInvestorPermitApplicationCharactorDeclaration in ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration)
                            {
                                lbusInvestorPermitApplicationCharactorDeclaration.idoBase.declaration_source_id = ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id;
                                lbusInvestorPermitApplicationCharactorDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                                if (string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationCharactorDeclaration.idoBase.is_checked))
                                {
                                    lbusInvestorPermitApplicationCharactorDeclaration.idoBase.is_checked = " ";
                                }
                                blInvestorPermitApplicationCharacterDeclaration lblInvestorPermitApplicationCharactorDeclaration = new blInvestorPermitApplicationCharacterDeclaration(lbusInvestorPermitApplicationCharactorDeclaration);
                                lblInvestorPermitApplicationCharactorDeclaration.SaveDependentCharacterDeclaration();
                            }
                        }

                        //Dependent Character Declaration Comments
                        if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ibusInvestorPermitApplicationDependentCharactorDeclarationComment != null &&
                           !string.IsNullOrWhiteSpace(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ibusInvestorPermitApplicationDependentCharactorDeclarationComment.idoBase.comments))
                        {
                            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ibusInvestorPermitApplicationDependentCharactorDeclarationComment.idoBase.investor_permit_application_primary_applicant_dependents_detail_id = ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id;
                            blInvestorPermitApplicationDependentCharactorDeclarationComment lblInvestorPermitApplicationDependentCharactorDeclarationComment = new blInvestorPermitApplicationDependentCharactorDeclarationComment(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ibusInvestorPermitApplicationDependentCharactorDeclarationComment);
                            lblInvestorPermitApplicationDependentCharactorDeclarationComment.SaveDeclarationComment();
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

        private void ValidationforSonandDaughterDOB()
        {

            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.son_relationship_value ||
                    ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.daughter_relationship_value)
                {
                    bool isabove18 = false;
                    int age = 0;
                    isabove18 = ApplicationWrapper.IsAbove18(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth.Value);
                    age = ApplicationWrapper.CalculateAge(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth.Value);
                    DateTime Applieddateplus3years = ApplicationWrapper.Applieddateplus3years(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.applied_date);
                    if (isabove18)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3537);
                        luMessage.errorMsgType = messageType.Error;
                        //luMessage.errorMsg = "Son or Daughter Age is above 18.So Please apply the Special Purpose resident Permit";
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    }
                    else
                    {
                        bool IsAbove18fromApplieddateplus3years = false;
                        IsAbove18fromApplieddateplus3years = ApplicationWrapper.IsAbove18fromApplieddateplus3years(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.applied_date, ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth.Value);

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
                ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.infoMessge = luMessage;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ValidateSpouseAlreadyExists()
        {
            try
            {
                List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>(new string[] { "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_detail_id }).ToList();

                if (lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.spouse_relationship_value)
                    {
                        lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail =
                        lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Where(x => x.idoBase.relationship_value == ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value
                        && x.idoBase.investor_permit_application_primary_applicant_detail_id == ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_detail_id
                        && x.idoBase.investor_permit_application_primary_applicant_dependents_detail_id != ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id).ToList();

                        if (lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                        {
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3536);
                            luMessage.errorMsgType = messageType.Error;
                            //luMessage.errorMsg = "Spouse is Already added in the Dependent List";
                            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ValidateExistingPermitNumberForInvestorBalancedApplication()
        {
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList == null)
                    ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList = new List<uMessage>();
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_detail_id > 0)
                {
                    cdoInvestorPermitApplicationPrimaryApplicantDetail lcdoInvestorPermitApplicationPrimaryApplicantDetail = dlBase.Select<cdoInvestorPermitApplicationPrimaryApplicantDetail>(new string[] { "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_detail_id }).FirstOrDefault();
                    if (lcdoInvestorPermitApplicationPrimaryApplicantDetail != null)
                    {
                        cdoInvestorPermitApplication lcdoInvestorPermitApplication = dlBase.Select<cdoInvestorPermitApplication>(new string[] { "INVESTOR_PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { lcdoInvestorPermitApplicationPrimaryApplicantDetail.investor_permit_application_id }).FirstOrDefault();
                        if (lcdoInvestorPermitApplication != null)
                        {
                            cdoPermitApplication lcdoPermitApplication = dlBase.Select<cdoPermitApplication>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { lcdoInvestorPermitApplication.permit_application_id }).FirstOrDefault();
                            if (lcdoPermitApplication != null)
                            {
                                if (lcdoPermitApplication.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category && lcdoPermitApplication.application_type_value == PermitApplicationConstants.PermitApplication.Application_Balance)
                                {
                                    if (string.IsNullOrWhiteSpace(lcdoPermitApplication.exisiting_permit_number))
                                    {
                                        // Please enter the Existing Permit Number for Investor Balanced Application.
                                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3533) });
                                    }
                                    else
                                    {
                                        cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "IBMS_PERMIT_REF_NO" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.exisiting_permit_number }).FirstOrDefault();
                                        if (lcdoPermit != null)
                                        {
                                            DateTime? laftertwomonthdate = DateTime.Now.AddMonths(2);
                                            if (lcdoPermit.valid_to_date != null && lcdoPermit.valid_to_date != DateTime.MinValue)
                                            {
                                                if (lcdoPermit.valid_to_date > laftertwomonthdate)
                                                {
                                                    // You can apply for Investor Balanced Application before two months by the Investor New Application End Date. 
                                                    ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3534) });
                                                }
                                            }
                                        }
                                        else
                                        {
                                            // Please enter the valid Existing Permit Number for Investor Balanced Application.
                                            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3535) });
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
                throw ex;
            }
        }

        private void ValidateMandatoryFields()
        {
            if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList == null)
                ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList = new List<uMessage>();

            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null)
                {
                    if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.surname))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "SurName can not be empty";
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    }
                    if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.given_names))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "GivenName can not be empty";
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }

                    //if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.country_of_birth_value))
                    //{
                    //    uMessage luMessage = new uMessage();
                    //    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                    //    luMessage.errorMsgType = messageType.Error;
                    //    luMessage.errorMsg = "Country of Birth can not be empty";
                    //    ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    //    //AddError(6001);
                    //}
                    //if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.other_country_of_birth))
                    //{
                    //    uMessage luMessage = new uMessage();
                    //    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                    //    luMessage.errorMsgType = messageType.Error;
                    //    luMessage.errorMsg = "Other Country can not be empty";
                    //    ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    //    //AddError(6001);
                    //}
                    if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.passport_number))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Passport Number can not be empty";
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.country_of_passport_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Country of Passport can not be empty";
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.other_country_of_passport) &&
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.other_country_of_passport == MasterConstants.other_nationality_value)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Other Country of Passport can not be empty";
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.gender_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Genader can not be empty";
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Relationship can not be empty";
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetail()
        {
            List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id > 0)
                {
                    Open();

                    DataSet lstChilds = dlBase.SelectSP("APP_SP_DeleteInvestorPermitDependentChilds",
             new string[] { "@INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL_ID" }, new object[] { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id });

                    HardDelete();
                    lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>(new string[] { "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail;
        }

        public entInvestorPermitApplicationPrimaryApplicantDependentsDetailList LoadDependentListByApplicantID()
        {
            entInvestorPermitApplicationPrimaryApplicantDependentsDetailList lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList = new entInvestorPermitApplicationPrimaryApplicantDependentsDetailList();
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_detail_id > 0)
                {
                    List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>(new string[] { "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_detail_id }).ToList();

                    if (lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                    {
                        foreach (var obj in lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                        {
                            lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList.PlstentInvestorPermitApplicationPrimaryApplicantDependentsDetail.Add(obj.GetProto());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList;
        }

        public void LoadDependentInformation(busPermitApplication abusPermitApplication)
        {
            try
            {
                if (abusPermitApplication != null)
                {
                    if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id > 0)
                    {
                        LoadDependentDeclarationcomments();
                        LoadDependentDeclaration(abusPermitApplication);

                        if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration.Count > 0)
                        {
                            LoadDependentDocuments(abusPermitApplication);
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

        private void LoadDependentDeclarationcomments()
        {
            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ibusInvestorPermitApplicationDependentCharactorDeclarationComment = dlBase.Select<busInvestorPermitApplicationDependentCharactorDeclarationComment>(new string[]
                    { "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL_ID" }, new string[] { "=" }, new object[]
                    { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id }).FirstOrDefault();
        }

        private void LoadDependentDeclaration(busPermitApplication abusPermitApplication)
        {
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id > 0)
                {
                    if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration == null ||
                        ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration.Count == 0)
                    {
                        entInvestorPermitApplicationCharacterDeclarationList lentInvestorPermitApplicationCharacterDeclarationList = new blInvestorPermitApplication(abusPermitApplication).LoadCharactorDeclarationBasedonReferenceType();

                        if (lentInvestorPermitApplicationCharacterDeclarationList != null)
                        {
                            foreach (var obj in lentInvestorPermitApplicationCharacterDeclarationList.PlstentInvestorPermitApplicationCharacterDeclaration)
                            {
                                busInvestorPermitApplicationCharacterDeclaration lbusInvestorPermitApplicationCharacterDeclaration = new busInvestorPermitApplicationCharacterDeclaration();
                                lbusInvestorPermitApplicationCharacterDeclaration.GetBus(obj);
                                ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration.Add(lbusInvestorPermitApplicationCharacterDeclaration);
                            }
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //private void LoadDependentDeclaration()
        //{
        //    try
        //    {
        //        if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id > 0)
        //        {
        //            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration = dlBase.Select<busInvestorPermitApplicationCharacterDeclaration>(new string[]
        //            { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" }, new object[]
        //            { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id,"DEPEN" }).ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        private void LoadDependentDocuments(busPermitApplication abusPermitApplication)
        {
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id > 0)
                {
                    ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();

                    List<busInvestorPermitApplicationDocuments> lstDependet = new List<busInvestorPermitApplicationDocuments>();

                    lstDependet = new blInvestorPermitApplication(abusPermitApplication).LoadbusDocumentBasedonReferenceType(abusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id);

                    if (lstDependet != null && lstDependet.Count > 0)
                    {
                        entDDL lentddl = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);

                        foreach (var document in lstDependet)
                        {
                            if (lentddl != null)
                            {
                                document.ientDDLClass = lentddl.Value.Where(x => x.Constant == document.idoBase.document_type_value).FirstOrDefault();
                            }

                            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments.Add(document);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
