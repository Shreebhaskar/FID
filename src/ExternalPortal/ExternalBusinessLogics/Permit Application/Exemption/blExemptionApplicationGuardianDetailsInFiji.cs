using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using ITGCommonServiceContract;
using Master.Entity;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationGuardianDetailsInFiji : blBase
    {
        public busExemptionApplicationGuardianDetailsInFiji ibusExemptionApplicationGuardianDetailsInFiji { get; set; }
        public blExemptionApplicationGuardianDetailsInFiji(busExemptionApplicationGuardianDetailsInFiji abusExemptionApplicationGuardianDetailsInFiji) : base(abusExemptionApplicationGuardianDetailsInFiji)
        {
            ibusExemptionApplicationGuardianDetailsInFiji = abusExemptionApplicationGuardianDetailsInFiji;
            iDLBase = new dlBase(ibusExemptionApplicationGuardianDetailsInFiji.idoBase);
        }

        [DataMember]
        public busPermitApplication ibusPermitApplication { get; private set; }
        public busExemptionApplicationGuardianDetailsInFiji SaveExemptionApplicationGuardianDetailsInFiji()
        {
            ibusExemptionApplicationGuardianDetailsInFiji.errorMsgList = new List<uMessage>();
            busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            try
            {
                if (ibusExemptionApplicationGuardianDetailsInFiji != null && ibusExemptionApplicationGuardianDetailsInFiji.idoBase != null)
                {
                 
                    if (ibusExemptionApplicationGuardianDetailsInFiji.errorMsgList != null || ibusExemptionApplicationGuardianDetailsInFiji.errorMsgList.Count == 0)
                    {
                        ibusExemptionApplicationGuardianDetailsInFiji.ientResidentialAddress = SavePrimaryApplicantAddress(ibusExemptionApplicationGuardianDetailsInFiji.ientResidentialAddress);
                        if (ibusExemptionApplicationGuardianDetailsInFiji.ientResidentialAddress.AddressId > 0)
                        {
                            ibusExemptionApplicationGuardianDetailsInFiji.idoBase.residential_id = ibusExemptionApplicationGuardianDetailsInFiji.ientResidentialAddress.AddressId;

                        }
                        Save();
                        if (ibusExemptionApplicationGuardianDetailsInFiji.idoBase.exemption_application_primary_applicant_detail_id > 0)
                        {
                            lbusExemptionApplicationGuardianDetailsInFiji = LoadExemptionApplicationGuardianDetailsInFiji(ibusExemptionApplicationGuardianDetailsInFiji.idoBase.exemption_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusExemptionApplicationGuardianDetailsInFiji;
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



        public void SaveExemptionApplicationPrimaryApplicantDetail()
        {
            try
            {
                //ValidateMandatoryFieldsOfExemptionApplicationPrimaryApplicantDetail();
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blExemptionApplicationPrimaryApplicantDetail lblExemptionApplicationPrimaryApplicantDetail = new blExemptionApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail);
                    lblExemptionApplicationPrimaryApplicantDetail.SaveExemptionApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private busExemptionApplicationGuardianDetailsInFiji LoadExemptionApplicationGuardianDetailsInFiji(long exemption_application_primary_applicant_detail_id)
        {
            busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            try
            {
                lbusExemptionApplicationGuardianDetailsInFiji = dlBase.Select<busExemptionApplicationGuardianDetailsInFiji>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { exemption_application_primary_applicant_detail_id }).FirstOrDefault();
                if (lbusExemptionApplicationGuardianDetailsInFiji !=null && lbusExemptionApplicationGuardianDetailsInFiji.idoBase.residential_id !=null)
                {
                    ibusExemptionApplicationGuardianDetailsInFiji.ientResidentialAddress = OpenAddress(lbusExemptionApplicationGuardianDetailsInFiji.idoBase.residential_id);

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lbusExemptionApplicationGuardianDetailsInFiji;
        }
        private List<busExemptionApplicationGuardianDetailsInFiji> LoadExemptionApplicationGuardianDetailsInFijiForDelete(long exemption_application_primary_applicant_detail_id)
        {
            List<busExemptionApplicationGuardianDetailsInFiji> lstbusExemptionApplicationGuardianDetailsInFiji = new List<busExemptionApplicationGuardianDetailsInFiji>();
            try
            {
                lstbusExemptionApplicationGuardianDetailsInFiji = dlBase.Select<busExemptionApplicationGuardianDetailsInFiji>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { exemption_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionApplicationGuardianDetailsInFiji;
        }
        public void OpenExemptionApplicationGuardianDetailsInFiji()
        {
            try
            {
                if (ibusExemptionApplicationGuardianDetailsInFiji.idoBase != null && ibusExemptionApplicationGuardianDetailsInFiji.idoBase.exemption_application_guardian_details_in_fiji_id > 0)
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
        public List<busExemptionApplicationGuardianDetailsInFiji> DeleteExemptionApplicationGuardianDetailsInFiji()
        {
            List<busExemptionApplicationGuardianDetailsInFiji> lstbusExemptionApplicationGuardianDetailsInFiji = new List<busExemptionApplicationGuardianDetailsInFiji>();
            try
            {
                if (ibusExemptionApplicationGuardianDetailsInFiji != null && ibusExemptionApplicationGuardianDetailsInFiji.idoBase != null && ibusExemptionApplicationGuardianDetailsInFiji.idoBase.exemption_application_guardian_details_in_fiji_id > 0)
                {
                    Open();
                    long exemptionPrimaryApplicantId = ibusExemptionApplicationGuardianDetailsInFiji.idoBase.exemption_application_primary_applicant_detail_id;

                    HardDelete();
                   lstbusExemptionApplicationGuardianDetailsInFiji = LoadExemptionApplicationGuardianDetailsInFijiForDelete(exemptionPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionApplicationGuardianDetailsInFiji;
        }
        public List<busExemptionApplicationGuardianDetailsInFiji> LoadExemptionApplicationPrimaryApplicantGuardianDetailsInFiji(busPermitApplication abusPermitApplication)
        {
            List<busExemptionApplicationCharactorDeclaration> lstbusExemptionApplicationCharactorDeclaration = new List<busExemptionApplicationCharactorDeclaration>();
            List<busExemptionApplicationGuardianDetailsInFiji> lstbusExemptionApplicationGuardianDetailsInFiji = new List<busExemptionApplicationGuardianDetailsInFiji>();
            try
            {
                lstbusExemptionApplicationGuardianDetailsInFiji = dlBase.Select<busExemptionApplicationGuardianDetailsInFiji>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id }).ToList();

                if (lstbusExemptionApplicationGuardianDetailsInFiji != null && lstbusExemptionApplicationGuardianDetailsInFiji.Count > 0)
                {
                    foreach (var obj in lstbusExemptionApplicationGuardianDetailsInFiji)
                    {
                        if (obj.idoBase.exemption_application_guardian_details_in_fiji_id > 0)
                        {
                            obj.ientResidentialAddress = OpenAddress(obj.idoBase.residential_id);
                            obj.ilstbusExemptionApplicationGuardianDocuments = new List<busExemptionApplicationDocuments>();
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

                                    obj.ilstbusExemptionApplicationGuardianDocuments.Add(document);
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

            return lstbusExemptionApplicationGuardianDetailsInFiji;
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
        //public List<busExemptionApplicationGuardianDetailsInFiji> LoadExemptionApplicationPrimaryApplicantGuardianDetailsInFiji(busPermitApplication abusPermitApplication)
        //{
        //    List<busExemptionApplicationCharactorDeclaration> lstbusExemptionApplicationCharactorDeclaration = new List<busExemptionApplicationCharactorDeclaration>();
        //    List<busExemptionApplicationGuardianDetailsInFiji> lstbusExemptionApplicationGuardianDetailsInFiji = new List<busExemptionApplicationGuardianDetailsInFiji>();
        //    try
        //    {
        //        lstbusExemptionApplicationGuardianDetailsInFiji = dlBase.Select<busExemptionApplicationGuardianDetailsInFiji>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
        //             new string[] { "=" }, new object[] { abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id }).ToList();

        //        if (lstbusExemptionApplicationGuardianDetailsInFiji != null && lstbusExemptionApplicationGuardianDetailsInFiji.Count > 0)
        //        {
        //            foreach (var obj in lstbusExemptionApplicationGuardianDetailsInFiji)
        //            {
        //                if (obj.idoBase.exemption_application_guardian_details_in_fiji_id > 0)
        //                {

        //                    obj.ilstbusExemptionApplicationGuardianDocuments = new List<busExemptionApplicationDocuments>();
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

        //                            obj.ilstbusExemptionApplicationGuardianDocuments.Add(document);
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

        //    return lstbusExemptionApplicationGuardianDetailsInFiji;
        //}







    }
}
