using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationCharactorDeclarationComments : blBase
    {
        public blCitizenshipApplicationCharactorDeclarationComments(busCitizenshipApplicationCharactorDeclarationComments abusCitizenshipApplicationCharactorDeclarationComments) : base(abusCitizenshipApplicationCharactorDeclarationComments)
        {
            ibusCitizenshipApplicationCharactorDeclarationComments = abusCitizenshipApplicationCharactorDeclarationComments;
            iDLBase = new dlBase(abusCitizenshipApplicationCharactorDeclarationComments.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationCharactorDeclarationComments ibusCitizenshipApplicationCharactorDeclarationComments { get; private set; }

        internal void DeleteApplicationCharactorDeclarationComments()
        {
            if (ibusCitizenshipApplicationCharactorDeclarationComments == null)
                ibusCitizenshipApplicationCharactorDeclarationComments = new busCitizenshipApplicationCharactorDeclarationComments();
            try
            {
                ibusCitizenshipApplicationCharactorDeclarationComments = dlBase.Select<busCitizenshipApplicationCharactorDeclarationComments>(new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                 new string[] { "=" }, new object[] { ibusCitizenshipApplicationCharactorDeclarationComments.idoBase.citizenship_application_primary_applicant_detail_id }).FirstOrDefault();

                if (ibusCitizenshipApplicationCharactorDeclarationComments != null && ibusCitizenshipApplicationCharactorDeclarationComments.idoBase != null)
                {
                    if (ibusCitizenshipApplicationCharactorDeclarationComments.idoBase != null && ibusCitizenshipApplicationCharactorDeclarationComments.idoBase.citizenship_application_charactor_declaration_comments_id > 0)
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
