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
    public class blPhotoFileLink : blBase
    {
        public busPhotoFileLink ibusPhotoFileLink { get; private set; }
        public blPhotoFileLink(busPhotoFileLink abusPhotoFileLink)
            : base(abusPhotoFileLink)
        {
            ibusPhotoFileLink = abusPhotoFileLink;
            iDLBase = new dlBase(abusPhotoFileLink.idoBase);
        }

        #region Save Photo File Link
        public override busBase BeforeSave()
        {
            ValidatePhotoFileLink();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

            return base.BeforeSave();
        }

        public void SavePhotoFileLink()
        {
            try
            {
                if (ibusPhotoFileLink != null && ibusPhotoFileLink.idoBase != null)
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
        private void ValidatePhotoFileLink()
        {
            try
            {
                if (ibusPhotoFileLink.idoBase.photo_file_id == 0)
                {
                    //Photo File Id cannot be empty.
                    AddPhotoFileLinkErrorMsg(333);
                }

                if (string.IsNullOrEmpty(ibusPhotoFileLink.idoBase.linked_table_name))
                {
                    //Linked table name cannot be empty.
                    AddPhotoFileLinkErrorMsg(337);
                }

                if (ibusPhotoFileLink.idoBase.linked_reference_id == 0)
                {
                    //Linked reference id cannot be empty.
                    AddPhotoFileLinkErrorMsg(338);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Open Photo File Link

        public void LoadPhotoFileLinkByPhotoFileLinkId()
        {
            try
            {
                if (ibusPhotoFileLink != null && ibusPhotoFileLink.idoBase != null &&
                    ibusPhotoFileLink.idoBase.photo_file_link_id > 0)
                {
                    cdoPhotoFileLink lcdoPhotoFileLink = dlBase.Select<cdoPhotoFileLink>(
    new string[] { "PHOTO_FILE_LINK_ID" }, new string[] { "=" },
    new object[] { ibusPhotoFileLink.idoBase.photo_file_link_id }).FirstOrDefault();
                    if (lcdoPhotoFileLink != null)
                    {
                        ibusPhotoFileLink.idoBase = lcdoPhotoFileLink;
                    }
                    else
                    {
                        //Photo File Link Id does not exists.Please enter valid Photo File Link Id.
                        AddPhotoFileLinkErrorMsg(339);
                    }
                }
                else
                {
                    //Photo File Link Id can not be empty.
                    AddPhotoFileLinkErrorMsg(340);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void LoadPhotoFileLinkByPhotoFileId()
        {
            try
            {
                if (ibusPhotoFileLink != null && ibusPhotoFileLink.idoBase != null &&
                    ibusPhotoFileLink.idoBase.photo_file_id > 0)
                {
                    cdoPhotoFileLink lcdoPhotoFileLink = dlBase.Select<cdoPhotoFileLink>(
    new string[] { "PHOTO_FILE_ID" }, new string[] { "=" },
    new object[] { ibusPhotoFileLink.idoBase.photo_file_id }).FirstOrDefault();
                    if (lcdoPhotoFileLink != null)
                    {
                        ibusPhotoFileLink.idoBase = lcdoPhotoFileLink;
                    }
                }
                else
                {
                    //Photo File Id cannot be empty.
                    AddPhotoFileLinkErrorMsg(333);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Delete Photo File Link
        internal bool DeletePhotoFileLink()
        {
            try
            {
                bool IsPhotoFileLinkDeleted = false;
                if (ibusPhotoFileLink != null && ibusPhotoFileLink.idoBase != null &&
                    ibusPhotoFileLink.idoBase.photo_file_link_id > 0)
                {
                    blPhotoFileLink lblPhotoFileLink = new blPhotoFileLink(ibusPhotoFileLink);
                    if (lblPhotoFileLink.HardDelete() >= 0)
                        IsPhotoFileLinkDeleted = true;
                }
                else
                {
                    IsPhotoFileLinkDeleted = true;
                }

                return IsPhotoFileLinkDeleted;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        public void AddPhotoFileLinkErrorMsg(int aMessageNo)
        {
            try
            {
                uMessage luMessage = ApplicationWrapper.GetuMessageByMessageNoForErrorMsgType(aMessageNo);

                if (ibusPhotoFileLink.errorMsgList == null)
                    ibusPhotoFileLink.errorMsgList = new List<uMessage>();

                ibusPhotoFileLink.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }



    }
}
