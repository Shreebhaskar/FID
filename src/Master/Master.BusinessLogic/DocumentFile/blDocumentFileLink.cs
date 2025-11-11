using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.BusinessObject;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Master.BusinessLogic
{
    public partial class blDocumentFileLink : blBase
    {
        public busDocumentFileLink ibusDocumentFileLink { get; private set; }

        public blDocumentFileLink(busDocumentFileLink abusDocumentFileLink)
            : base(abusDocumentFileLink)
        {
            ibusDocumentFileLink = abusDocumentFileLink;
            iDLBase = new dlBase(abusDocumentFileLink.idoBase);
        }

        #region Save Document File Link
        public override busBase BeforeSave()
        {
            ValidateDocumentFileLink();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

            return base.BeforeSave();
        }
        public void SaveDocumentFileLink()
        {
            try
            {
                if (ibusDocumentFileLink != null && ibusDocumentFileLink.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        private void ValidateDocumentFileLink()
        {
            try
            {
                if(ibusDocumentFileLink.idoBase.document_file_id == 0)
                {
                    //Document File Id cannot be empty.
                    AddDocumentFileLinkErrorMsg(322);
                }

                if (string.IsNullOrEmpty(ibusDocumentFileLink.idoBase.linked_table_name))
                {
                    //Linked table name cannot be empty.
                    AddDocumentFileLinkErrorMsg(324);
                }

                if (ibusDocumentFileLink.idoBase.linked_reference_id == 0)
                {
                    //Linked reference id cannot be empty.
                    AddDocumentFileLinkErrorMsg(325);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Open Document File Link

        public void LoadDocumentFileLinkByDocumentFileLinkId()
        {
            try
            {
                if (ibusDocumentFileLink != null && ibusDocumentFileLink.idoBase != null &&
                    ibusDocumentFileLink.idoBase.document_file_link_id > 0)
                {

                    cdoDocumentFileLink lcdoDocumentFileLink = dlBase.Select<cdoDocumentFileLink>(
  new string[] { "DOCUMENT_FILE_LINK_ID" }, new string[] { "=" },
  new object[] { ibusDocumentFileLink.idoBase.document_file_id }).FirstOrDefault();
                    if (lcdoDocumentFileLink != null)
                    {
                        ibusDocumentFileLink.idoBase = lcdoDocumentFileLink;
                    }
                    else
                    {
                        //Document File Link Id does not exists.Please enter valid Document File Link Id.
                        AddDocumentFileLinkErrorMsg(326);
                    }
                }
                else
                {
                    //Document File Link Id can not be empty.
                    AddDocumentFileLinkErrorMsg(327);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void LoadDocumentFileLinkByDocumentFileId()
        {
            try
            {
                if(ibusDocumentFileLink != null && ibusDocumentFileLink.idoBase != null &&
                    ibusDocumentFileLink.idoBase.document_file_id > 0)
                {
                    cdoDocumentFileLink lcdoDocumentFileLink = dlBase.Select<cdoDocumentFileLink>(
    new string[] { "DOCUMENT_FILE_ID" }, new string[] { "=" },
    new object[] { ibusDocumentFileLink.idoBase.document_file_id }).FirstOrDefault();
                    if (lcdoDocumentFileLink != null)
                    {
                        ibusDocumentFileLink.idoBase = lcdoDocumentFileLink;
                    }
                }
                else
                {
                    //Document File Id cannot be empty.
                    AddDocumentFileLinkErrorMsg(322);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Delete Document File Link
        internal bool DeleteDocumentFileLink()
        {
            try
            {
                bool IsDocumentFileLinkDeleted = false;
                if(ibusDocumentFileLink != null && ibusDocumentFileLink.idoBase != null &&
                    ibusDocumentFileLink.idoBase.document_file_link_id > 0)
                {
                    blDocumentFileLink lblDocumentFileLink = new blDocumentFileLink(ibusDocumentFileLink);
                    if(lblDocumentFileLink.HardDelete() >= 0)
                        IsDocumentFileLinkDeleted = true;
                }
                else
                {
                    IsDocumentFileLinkDeleted = true;
                }

                return IsDocumentFileLinkDeleted;
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        public void AddDocumentFileLinkErrorMsg(int aMessageNo)
        {
            try
            {
                uMessage luMessage = ApplicationWrapper.GetuMessageByMessageNoForErrorMsgType(aMessageNo);

                if (ibusDocumentFileLink.errorMsgList == null)
                    ibusDocumentFileLink.errorMsgList = new List<uMessage>();

                ibusDocumentFileLink.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
    }
}
