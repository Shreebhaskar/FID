using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blVisitorsVisaApplicationCharactorDeclarationComments : blBase
    {
        public busVisitorsVisaApplicationCharactorDeclarationComments ibusVisitorsVisaApplicationCharactorDeclarationComments { get; set; }
        public blVisitorsVisaApplicationCharactorDeclarationComments(busVisitorsVisaApplicationCharactorDeclarationComments abusVisitorsVisaApplicationCharactorDeclarationComments) : base(abusVisitorsVisaApplicationCharactorDeclarationComments)
        {
            ibusVisitorsVisaApplicationCharactorDeclarationComments = abusVisitorsVisaApplicationCharactorDeclarationComments;
            iDLBase = new dlBase(abusVisitorsVisaApplicationCharactorDeclarationComments.idoBase);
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

        public busVisitorsVisaApplicationCharactorDeclarationComments LoadCharactorDeclarationComments()
        {
            try
            {
               return ibusVisitorsVisaApplicationCharactorDeclarationComments = dlBase.Select<busVisitorsVisaApplicationCharactorDeclarationComments>(new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
   new string[] { "=" }, new object[] { ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.visitors_visa_application_primary_applicant_detail_id }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteVisitorsVisaApplicationCharactorDeclarationComments()
        {
            if(ibusVisitorsVisaApplicationCharactorDeclarationComments == null)
            ibusVisitorsVisaApplicationCharactorDeclarationComments = new busVisitorsVisaApplicationCharactorDeclarationComments();
            try
            {
                ibusVisitorsVisaApplicationCharactorDeclarationComments = dlBase.Select<busVisitorsVisaApplicationCharactorDeclarationComments>(new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                 new string[] { "=" }, new object[] { ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.visitors_visa_application_primary_applicant_detail_id }).FirstOrDefault();

                if (ibusVisitorsVisaApplicationCharactorDeclarationComments != null && ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase != null)
                {
                    if (ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase != null && ibusVisitorsVisaApplicationCharactorDeclarationComments.idoBase.visitors_visa_application_charactor_declaration_comments_id > 0)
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
    }
}
