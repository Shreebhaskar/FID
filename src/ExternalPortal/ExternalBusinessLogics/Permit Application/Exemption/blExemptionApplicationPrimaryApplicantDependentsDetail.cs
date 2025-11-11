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

namespace ExternalBusinessLogics
{
    public class blExemptionApplicationPrimaryApplicantDependentsDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantDependentsDetail ibusExemptionApplicationPrimaryApplicantDependentsDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantDependentsDetail(busExemptionApplicationPrimaryApplicantDependentsDetail abusExemptionApplicationPrimaryApplicantDependentsDetail) : base(abusExemptionApplicationPrimaryApplicantDependentsDetail)
        {
            ibusExemptionApplicationPrimaryApplicantDependentsDetail = abusExemptionApplicationPrimaryApplicantDependentsDetail;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase);
        }
        public bool ISSonandDaughterDOBValidation = false;
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.old_value = string.Empty;
            ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase);
            return base.BeforeSave();
        }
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
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5509);
                        luMessage.errorMsgType = messageType.Error;
                        //luMessage.errorMsg = "Son or Daughter Age is above 18.So Please apply the Family Member of an Exempted Person category.;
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


        public List<busExemptionApplicationPrimaryApplicantDependentsDetail> LoadExemptionApplicationPrimaryApplicantDependentDetails(busPermitApplication abusPermitApplication)
        {
            List<busExemptionApplicationCharactorDeclaration> lstbusExemptionApplicationCharactorDeclaration = new List<busExemptionApplicationCharactorDeclaration>();
            List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                lstbusExemptionApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busExemptionApplicationPrimaryApplicantDependentsDetail>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id }).ToList();

                if (lstbusExemptionApplicationPrimaryApplicantDependentsDetail != null && lstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    foreach (var obj in lstbusExemptionApplicationPrimaryApplicantDependentsDetail)
                    {
                        if (obj.idoBase.exemption_application_primary_applicant_dependents_detail_id > 0)
                        {                           

                            obj.ilstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
                            List<busExemptionApplicationDocuments> lstDependet = new List<busExemptionApplicationDocuments>();

                            lstDependet = new blExemptionApplication(abusPermitApplication).LoadbusDocumentBasedonReferenceType(abusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id);

                            if (lstDependet != null && lstDependet.Count > 0)
                            {
                                entDDL lentddl = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);

                                foreach (var document in lstDependet)
                                {
                                    if (lentddl != null)
                                    {
                                        document.ientDDLClass = lentddl.Value.Where(x => x.Constant == document.idoBase.document_type_value).FirstOrDefault();
                                    }

                                    obj.ilstbusExemptionApplicationDocuments.Add(document);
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
