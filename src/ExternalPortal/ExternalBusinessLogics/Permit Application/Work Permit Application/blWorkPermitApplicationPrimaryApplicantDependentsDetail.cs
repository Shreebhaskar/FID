using AdminUtility;
using ApplicationEntity;
using ApplicationConstants;
using ApplicationObjects;
using ExternalBusinessLogics.Permit_Application.Work_Permit_Application;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ApplicationUtility;
using Galaxy.BaseObjects;
using ITGCommonServiceContract;
using ApplicationServiceUtility;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPrimaryApplicantDependentsDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantDependentsDetail(busWorkPermitApplicationPrimaryApplicantDependentsDetail abusWorkPermitApplicationPrimaryApplicantDependentsDetail) : base(abusWorkPermitApplicationPrimaryApplicantDependentsDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail = abusWorkPermitApplicationPrimaryApplicantDependentsDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantDependentsDetail ibusWorkPermitApplicationPrimaryApplicantDependentsDetail { get; private set; }

        public bool ISSonandDaughterDOBValidation = false;

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.old_value = string.Empty;
            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase);
            return base.BeforeSave();
        }

        public List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> DeleteWorkPermitApplicationPrimaryApplicantDependentsDetail()
        {
            List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new List<busWorkPermitApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id > 0)
                {
                    Open();

                    DataSet lstChilds = dlBase.SelectSP("APP_SP_DeleteWorkPermitDependentChilds",
             new string[] { "@WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL_ID" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id });


                    HardDelete();
                    lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantDependentsDetail>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail;
        }

        public void LoadDependentInformation(busPermitApplication abusPermitApplication)
        {
            try
            {
                if (abusPermitApplication != null)
                {
                    if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id > 0)
                    {
                        LoadDependentDeclarationcomments();
                        LoadDependentDeclaration(abusPermitApplication);

                        if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationCharactorDeclaration != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationCharactorDeclaration.Count > 0)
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
            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ibusWorkPermitApplicationDependentCharactorDeclarationComment = dlBase.Select<busWorkPermitApplicationDependentCharactorDeclarationComment>(new string[]
                    { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL_ID" }, new string[] { "=" }, new object[]
                    { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id }).FirstOrDefault();
        }

        //private void LoadDependentDeclaration()
        //{
        //    try
        //    {
        //        if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id > 0)
        //        {
        //            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationCharactorDeclaration = dlBase.Select<busWorkPermitApplicationCharactorDeclaration>(new string[] 
        //            { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=","=" }, new object[]
        //            { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id,"DEPEN" }).ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        private void LoadDependentDeclaration(busPermitApplication abusPermitApplication)
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id > 0)
                {

                    if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationCharactorDeclaration == null ||
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationCharactorDeclaration.Count == 0)
                    {
                        entWorkPermitApplicationCharactorDeclarationList lentWorkPermitApplicationCharactorDeclarationList = new blWorkPermitApplication(abusPermitApplication).LoadCharactorDeclarationBasedonReferenceType();

                        if (lentWorkPermitApplicationCharactorDeclarationList != null)
                        {
                            foreach (var obj in lentWorkPermitApplicationCharactorDeclarationList.PlstentWorkPermitApplicationCharactorDeclaration)
                            {
                                busWorkPermitApplicationCharactorDeclaration lbusWorkPermitApplicationCharactorDeclaration = new busWorkPermitApplicationCharactorDeclaration();
                                lbusWorkPermitApplicationCharactorDeclaration.GetBus(obj);
                                ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationCharactorDeclaration.Add(lbusWorkPermitApplicationCharactorDeclaration);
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

        private void LoadDependentDocuments(busPermitApplication abusPermitApplication)
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id > 0)
                {
                    ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();
                    List<busWorkPermitApplicationDocuments> lstDependet = new List<busWorkPermitApplicationDocuments>();

                    lstDependet = new blWorkPermitApplication(abusPermitApplication).LoadbusDocumentBasedonReferenceType(abusPermitApplication.ibusWorkPermitApplication.idoBase.work_permit_application_id);

                    if (lstDependet != null && lstDependet.Count > 0)
                    {
                        entDDL lentddl = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);

                        foreach (var document in lstDependet)
                        {
                            if (lentddl != null)
                            {
                                document.ientDDLClass = lentddl.Value.Where(x => x.Constant == document.idoBase.document_type_value).FirstOrDefault();
                            }

                            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationDocuments.Add(document);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //private busPermitApplication LoadApplicationWithDataSet()
        //{
        //    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadPermitApplicationByPrimaryApplicantId", new string[] { "@PrimaryApplicantId" },
        //                 new object[] { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_detail_id });
        //    busPermitApplication lbusPermitApplication = new busPermitApplication();
        //    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
        //    {

        //        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
        //        {
        //            if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
        //                lbusPermitApplication = blBase.GetList<busPermitApplication>(ldtset.Tables[0]).FirstOrDefault();

        //            if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
        //                lbusPermitApplication.ibusWorkPermitApplication = blBase.GetList<busWorkPermitApplication>(ldtset.Tables[0]).FirstOrDefault();

        //            if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
        //                lbusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail = blBase.GetList<busWorkPermitApplicationPrimaryApplicantDetail>(ldtset.Tables[0]).FirstOrDefault();

        //            lbusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail = ibusWorkPermitApplicationPrimaryApplicantDependentsDetail;
        //        }
        //    }

        //    return lbusPermitApplication;
        //}

        //private busPermitApplication LoadApplicationWithoutDATASET(ref busPermitApplication lbusPermitApplication)
        //{
        //    busWorkPermitApplicationPrimaryApplicantDetail lbusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationPrimaryApplicantDetail();
        //    lbusWorkPermitApplicationPrimaryApplicantDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantDetail>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_detail_id }).FirstOrDefault();

        //    busWorkPermitApplication lbusWorkPermitApplication = new busWorkPermitApplication();
        //    if (lbusWorkPermitApplicationPrimaryApplicantDetail != null && lbusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_id > 0)
        //    {

        //        lbusWorkPermitApplication = dlBase.Select<busWorkPermitApplication>(new string[] { "WORK_PERMIT_application_id" }, new string[] { "=" }, new object[] { lbusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_id }).FirstOrDefault();
        //    }
        //    lbusPermitApplication = new busPermitApplication();
        //    if (lbusWorkPermitApplication != null && lbusWorkPermitApplication.idoBase.permit_application_id > 0)
        //    {

        //        lbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.permit_application_id }).FirstOrDefault();
        //    }

        //    lbusPermitApplication.ibusWorkPermitApplication = lbusWorkPermitApplication;

        //    lbusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail = lbusWorkPermitApplicationPrimaryApplicantDetail;
        //    lbusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail = ibusWorkPermitApplicationPrimaryApplicantDependentsDetail;
        //    return lbusPermitApplication;
        //}

        public entWorkPermitApplicationPrimaryApplicantDependentsDetailList LoadDependentListByApplicantID()
        {
            entWorkPermitApplicationPrimaryApplicantDependentsDetailList lentWorkPermitApplicationPrimaryApplicantDependentsDetailList = new entWorkPermitApplicationPrimaryApplicantDependentsDetailList();
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_detail_id > 0)
                {
                    List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantDependentsDetail>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();

                    if (lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                    {
                        foreach (var obj in lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
                        {
                            lentWorkPermitApplicationPrimaryApplicantDependentsDetailList.PlstentWorkPermitApplicationPrimaryApplicantDependentsDetail.Add(obj.GetProto());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentWorkPermitApplicationPrimaryApplicantDependentsDetailList;
        }

        public void SaveWorkPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null)
                {
                    DateTime Applieddateplus3years = ApplicationWrapper.Applieddateplus3years(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.applied_date);
                    ValidateMandatoryFields();
                    ValidateSpouseAlreadyExists();
                    ValidationforSonandDaughterDOB();

                    if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ISSonandDaughterDOBValidation == true)
                        {
                            DependentSonandDaughterInfoMessageSet(Applieddateplus3years);
                        }

                        ////Dependent Document
                        //if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationDocuments.Count > 0)
                        //{
                        //    foreach (var document in ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationDocuments)
                        //    {
                        //        document.idoBase.document_for_source_id = ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id;
                        //        blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(document);
                        //        lblWorkPermitApplicationDocuments.SaveWorkPermitApplicationDocuments();
                        //    }
                        //}

                        //Dependent Character Declaration
                        if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationCharactorDeclaration.Count > 0)
                        {
                            foreach (var chardeclaration in ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ilstbusWorkPermitApplicationCharactorDeclaration)
                            {
                                chardeclaration.idoBase.declaration_source_id = ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id;
                                chardeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                                if (string.IsNullOrWhiteSpace(chardeclaration.idoBase.is_checked))
                                {
                                    chardeclaration.idoBase.is_checked = "";
                                }
                                blWorkPermitApplicationCharactorDeclaration lblWorkPermitApplicationCharactorDeclaration = new blWorkPermitApplicationCharactorDeclaration(chardeclaration);
                                lblWorkPermitApplicationCharactorDeclaration.SaveDependentCharacterDeclaration();
                            }
                        }

                        //Dependent Character Declaration Comments
                        if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ibusWorkPermitApplicationDependentCharactorDeclarationComment != null &&
                           !string.IsNullOrWhiteSpace(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ibusWorkPermitApplicationDependentCharactorDeclarationComment.idoBase.comments))
                        {
                            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ibusWorkPermitApplicationDependentCharactorDeclarationComment.idoBase.work_permit_application_primary_applicant_dependents_detail_id = ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id;
                            blWorkPermitApplicationDependentCharactorDeclarationComment lblWorkPermitApplicationDependentCharactorDeclarationComment = new blWorkPermitApplicationDependentCharactorDeclarationComment(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.ibusWorkPermitApplicationDependentCharactorDeclarationComment);
                            lblWorkPermitApplicationDependentCharactorDeclarationComment.SaveDeclarationComment();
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
                if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.son_relationship_value ||
                    ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.daughter_relationship_value)
                {
                    bool isabove18 = false;
                    int age = 0;
                    isabove18 = ApplicationWrapper.IsAbove18(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth.Value);
                    age = ApplicationWrapper.CalculateAge(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth.Value);
                    DateTime Applieddateplus3years = ApplicationWrapper.Applieddateplus3years(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.applied_date);
                    if (isabove18)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3537);
                        luMessage.errorMsgType = messageType.Error;
                        //luMessage.errorMsg = "Son or Daughter Age is above 18.So Please apply the Special Purpose resident Permit";
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    }
                    else
                    {
                        bool IsAbove18fromApplieddateplus3years = false;
                        IsAbove18fromApplieddateplus3years = ApplicationWrapper.IsAbove18fromApplieddateplus3years(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.applied_date, ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth.Value);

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
                ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.infoMessge = luMessage;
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
                List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantDependentsDetail>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();

                if (lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value == MasterConstants.spouse_relationship_value)
                    {
                        lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail =
                        lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Where(x => x.idoBase.relationship_value == ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value
                        && x.idoBase.work_permit_application_primary_applicant_detail_id == ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_detail_id
                        && x.idoBase.work_permit_application_primary_applicant_dependents_detail_id != ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id).ToList();

                        if (lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                        {
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3536);
                            luMessage.errorMsgType = messageType.Error;
                            //luMessage.errorMsg = "Spouse is Already added in the Dependent List";
                            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ValidateMandatoryFields()
        {
            if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList == null)
                ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList = new List<uMessage>();

            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null)
                {
                    if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.surname))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "SurName can not be empty";
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    }
                    if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.given_names))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "GivenName can not be empty";
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }

                    //if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.country_of_birth_value))
                    //{
                    //    uMessage luMessage = new uMessage();
                    //    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                    //    luMessage.errorMsgType = messageType.Error;
                    //    luMessage.errorMsg = "Country of Birth can not be empty";
                    //    ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    //    //AddError(6001);
                    //}
                    //if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.other_country_of_birth))
                    //{
                    //    uMessage luMessage = new uMessage();
                    //    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                    //    luMessage.errorMsgType = messageType.Error;
                    //    luMessage.errorMsg = "Other Country can not be empty";
                    //    ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                    //    //AddError(6001);
                    //}
                    if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.passport_number))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Passport Number can not be empty";
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.country_of_passport_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Country of Passport can not be empty";
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.other_country_of_passport) &&
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.other_country_of_passport == MasterConstants.other_nationality_value)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Other Country of Passport can not be empty";
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.gender_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Genader can not be empty";
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Relationship can not be empty";
                        ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
                        //AddError(6001);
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
