using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;

namespace ExternalBusinessLogics
{

    public class blExemptionFamilyLineageForPrincipalCitizenFamilyMember : blBase
    {
        public busExemptionFamilyLineageForPrincipalCitizenFamilyMember ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember { get; set; }
        public blExemptionFamilyLineageForPrincipalCitizenFamilyMember(busExemptionFamilyLineageForPrincipalCitizenFamilyMember abusExemptionFamilyLineageForPrincipalCitizenFamilyMember) : base(abusExemptionFamilyLineageForPrincipalCitizenFamilyMember)
        {
            ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember = abusExemptionFamilyLineageForPrincipalCitizenFamilyMember;
            iDLBase = new dlBase(ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember.idoBase);
        }
        public List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember> DeleteExemptionFamilyLineageForPrincipalCitizenFamilyMember()
        {
            List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember> lstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = new List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember>();
            try
            {
                if (ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember != null && ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember.idoBase != null && ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember.idoBase.exemption_family_lineage_for_principal_citizen_family_member_id > 0)
                {
                    Open();
                    long exemption_application_primary_applicant_family_member_detail_id = ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember.idoBase.exemption_application_primary_applicant_family_member_detail_id;

                    HardDelete();
                    lstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = LoadExemptionFamilyLineageForPrincipalCitizenFamilyMember(exemption_application_primary_applicant_family_member_detail_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember;
        }
        private List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember> LoadExemptionFamilyLineageForPrincipalCitizenFamilyMember(long exemption_application_primary_applicant_family_member_detail_id)
        {
            List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember> lstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = new List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember>();
            try
            {
                lstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = dlBase.Select<busExemptionFamilyLineageForPrincipalCitizenFamilyMember>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_FAMILY_MEMBER_DETAIL_ID" },
                     new string[] { "=" }, new object[] { exemption_application_primary_applicant_family_member_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember;
        }
        internal void SaveExemptionApplicationFamilyLineageForPrincipalCitizenFamilyMember()
        {
            try
            {
                if (ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember != null && ibusExemptionFamilyLineageForPrincipalCitizenFamilyMember.idoBase != null)
                {
                    DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    Save();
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
