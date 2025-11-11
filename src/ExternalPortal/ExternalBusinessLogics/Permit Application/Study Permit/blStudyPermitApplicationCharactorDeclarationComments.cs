using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationCharactorDeclarationComments : blBase
    {
        public blStudyPermitApplicationCharactorDeclarationComments(busStudyPermitApplicationCharactorDeclarationComments abusStudyPermitApplicationCharactorDeclarationComments) : base(abusStudyPermitApplicationCharactorDeclarationComments)
        {
            ibusStudyPermitApplicationCharactorDeclarationComments = abusStudyPermitApplicationCharactorDeclarationComments;
            iDLBase = new dlBase(abusStudyPermitApplicationCharactorDeclarationComments.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationCharactorDeclarationComments ibusStudyPermitApplicationCharactorDeclarationComments { get; private set; }


        public void DeleteVisitorsVisaApplicationCharactorDeclarationComments()
        {
            if (ibusStudyPermitApplicationCharactorDeclarationComments == null)
                ibusStudyPermitApplicationCharactorDeclarationComments = new busStudyPermitApplicationCharactorDeclarationComments();
            try
            {
                ibusStudyPermitApplicationCharactorDeclarationComments = dlBase.Select<busStudyPermitApplicationCharactorDeclarationComments>(new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                 new string[] { "=" }, new object[] { ibusStudyPermitApplicationCharactorDeclarationComments.idoBase.study_permit_application_primary_applicant_detail_id }).FirstOrDefault();

                if (ibusStudyPermitApplicationCharactorDeclarationComments != null && ibusStudyPermitApplicationCharactorDeclarationComments.idoBase != null)
                {
                    if (ibusStudyPermitApplicationCharactorDeclarationComments.idoBase != null && ibusStudyPermitApplicationCharactorDeclarationComments.idoBase.study_permit_application_charactor_declaration_comments_id > 0)
                    {
                        Open();

                        HardDelete();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        internal busStudyPermitApplicationCharactorDeclarationComments LoadCharactorDeclarationComments()
        {
            try
            {
                return ibusStudyPermitApplicationCharactorDeclarationComments = dlBase.Select<busStudyPermitApplicationCharactorDeclarationComments>(new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
    new string[] { "=" }, new object[] { ibusStudyPermitApplicationCharactorDeclarationComments.idoBase.study_permit_application_primary_applicant_detail_id }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        internal void SaveDeclarationComment()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
    }
}
