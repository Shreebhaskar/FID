using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji(busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji) : base(abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
        {
            ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji { get; private set; }

        public List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> DeletePrimaryApplicantGuardianDetailsInFiji()
        {
            List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id > 0)
                {
                    Open();
                    long PermitPrimaryApplicantId = ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = LoadCitizenshipApplicantCriminalOffenceDetails(PermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
        }

        public void OpenPrimaryApplicantGuardianDetailsInFiji()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id > 0)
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

        public void SavePrimaryApplicantGuardianDetailsInFiji()
        {
            ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.errorMsgList = new List<uMessage>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.errorMsgList != null || ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.errorMsgList.Count == 0)
                    {
                        ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.ientResidentialAddress = SavePrimaryApplicantAddress(ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.ientResidentialAddress);


                        if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.ientResidentialAddress.AddressId > 0)
                        {
                            ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.residential_address_id = ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.ientResidentialAddress.AddressId;
                        }
                        else
                        {
                            ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.ientResidentialAddress = new Master.Entity.entAddress();
                        }
                        Save();


                        //if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_detail_id > 0)
                        //{
                        //    lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = LoadCitizenshipApplicantCriminalOffenceDetails(ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_detail_id);
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> LoadCitizenshipApplicantCriminalOffenceDetails(long citizenship_application_primary_applicant_detail_id)
        {
            List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            try
            {
                lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = dlBase.Select<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>(new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { citizenship_application_primary_applicant_detail_id }).ToList();

                foreach (var obj in lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
                {
                    if (obj.idoBase.residential_address_id > 0)
                    {
                        obj.ientResidentialAddress = OpenAddress(obj.idoBase.residential_address_id);
                    }
                    else
                    {
                        obj.ientResidentialAddress = new entAddress();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
        }

        public List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> LoadCitizenshipPrimaryApplicantGuardianDetailsInFiji(busPermitApplication abusPermitApplication)
        {
            List<busExemptionApplicationCharactorDeclaration> lstbusExemptionApplicationCharactorDeclaration = new List<busExemptionApplicationCharactorDeclaration>();
            List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            try
            {
                lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = dlBase.Select<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>(new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { abusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id }).ToList();

                if (lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Count > 0)
                {
                    foreach (var obj in lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
                    {
                        if (obj.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id > 0)
                        {
                            obj.ientResidentialAddress = OpenAddress(obj.idoBase.residential_address_id);
                            obj.ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
                            List<busCitizenshipApplicationDocuments> lstDependet = new List<busCitizenshipApplicationDocuments>();


                            lstDependet=new blCitizenshipApplication(abusPermitApplication).LoadbusDocumentBasedonReferenceType(abusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id);


                            if (lstDependet != null && lstDependet.Count > 0)
                            {
                                entDDL lentddl = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);

                                foreach (var document in lstDependet)
                                {
                                    if (lentddl != null)
                                    {
                                        document.ientDDLClass = lentddl.Value.Where(x => x.Constant == document.idoBase.document_type_value).FirstOrDefault();
                                    }

                                    obj.ilstbusCitizenshipApplicationDocuments.Add(document);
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
            return lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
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

        internal entAddress SavePrimaryApplicantAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    aentAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                    aentAddress = SaveAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
            return aentAddress;
        }

        public entAddress SaveAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    aentAddress = lExternalServiceLogics.SavePortalAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return aentAddress;
        }
    }
}
