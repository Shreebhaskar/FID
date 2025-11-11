using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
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
    public class blWorkPermitApplicationLocalPersonAndPositionDetail : blBase
    {
        public blWorkPermitApplicationLocalPersonAndPositionDetail(busWorkPermitApplicationLocalPersonAndPositionDetail abusWorkPermitApplicationLocalPersonAndPositionDetail) : base(abusWorkPermitApplicationLocalPersonAndPositionDetail)
        {
            ibusWorkPermitApplicationLocalPersonAndPositionDetail = abusWorkPermitApplicationLocalPersonAndPositionDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationLocalPersonAndPositionDetail ibusWorkPermitApplicationLocalPersonAndPositionDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public List<busWorkPermitApplicationLocalPersonAndPositionDetail> DeleteWorkPermitApplicationLocalPersonAndPositionDetail()
        {
            List<busWorkPermitApplicationLocalPersonAndPositionDetail> lstbusWorkPermitApplicationLocalPersonAndPositionDetail = new List<busWorkPermitApplicationLocalPersonAndPositionDetail>();
            try
            {
                if (ibusWorkPermitApplicationLocalPersonAndPositionDetail != null && ibusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase != null && ibusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase.work_permit_application_local_person_detail_id > 0)
                {
                    Open();

                    DataSet ldtset = dlBase.SelectSP("APP_SP_DELETEWORKPERMTDOCUMENTbyPERMIT_DOCUMENT_ID", new string[] { "@WORK_PERMIT_APPLICATION_DOCUMENT_ID" },
                        new object[] { ibusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase.proof_document_id });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0 && ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0 && ldtset.Tables[0].Rows[0][0] != DBNull.Value)
                    {
                        if (Convert.ToString(ldtset.Tables[0].Rows[0][0]) == "true")
                            HardDelete();
                    }

                    HardDelete();
                    lstbusWorkPermitApplicationLocalPersonAndPositionDetail = dlBase.Select<busWorkPermitApplicationLocalPersonAndPositionDetail>(new string[] { "WORK_PERMIT_APPLICATION_ID" },
                        new string[] { "=" }, new object[] { ibusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase.work_permit_application_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationLocalPersonAndPositionDetail;
        }

        internal void SaveWorkPermitApplicationLocalPersonAndPositionDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationLocalPersonAndPositionDetail != null && ibusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase != null)
                {
                    Save();

                    if (ibusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase.work_permit_application_local_person_detail_id > 0 && ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments != null &&
                        ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                    {
                        ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.Proof_Document.Document_for_LocalPerson_Proof;
                        ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments.idoBase.document_for_source_id = ibusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase.work_permit_application_local_person_detail_id;
                        ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments.idoBase.is_mandatory = MasterConstants.YesConst;
                        blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments);
                        lblWorkPermitApplicationDocuments.UploadDocumentusingReferenceType();

                        if (ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id > 0)
                        {
                            ibusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase.proof_document_id = ibusWorkPermitApplicationLocalPersonAndPositionDetail.ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id;
                            Save();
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
    }
}
