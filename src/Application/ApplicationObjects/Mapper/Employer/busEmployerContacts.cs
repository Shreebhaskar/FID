using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Master.Entity;
using Microsoft.Extensions.Logging;

namespace ApplicationObjects
{
    public partial class busEmployerContacts
    {
        public void GetBus(entEmployerContacts aentEmployerContacts)
        {
            Mapper.GetBus(aentEmployerContacts, this.idoBase);
            this.idoBase.photo_file_id = aentEmployerContacts.PhotoFileId;
            this.ientAddress = new entAddress();
            if (aentEmployerContacts.PentAddress != null)
            {
                this.ientAddress = aentEmployerContacts.PentAddress;
            }

            this.ientPhotoFile = new entPhotoFile();
            if (aentEmployerContacts.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentEmployerContacts.PentPhotoFile;
            }

            if (aentEmployerContacts.PlstentEmployerContactPermitType != null && aentEmployerContacts.PlstentEmployerContactPermitType.Count > 0)
            {
                foreach (var lentEmployerContactPermitType in aentEmployerContacts.PlstentEmployerContactPermitType)
                {
                    busEmployerContactPermitType lbusEmployerPermitType = new busEmployerContactPermitType();
                    lbusEmployerPermitType.GetBus(lentEmployerContactPermitType);
                    this.ilstbusEmployerContactPermitType.Add(lbusEmployerPermitType);
                }
            }
        }

        public entEmployerContacts GetProto()
              {
            entEmployerContacts lentEmployerContacts = new entEmployerContacts();

            //if(this.idoBase.photo_file_id==null)
            //{
            //    lentEmployerContacts.PentPhotoFile.PhotoFileId = 0;
            //}
            //else
            //{
            //    lentEmployerContacts.PentPhotoFile.PhotoFileId = this.idoBase.photo_file_id.Value;
            //}
            //lentEmployerContacts.PentPhotoFile.PhotoFileId = (this.idoBase.photo_file_id != null && this.idoBase.photo_file_id > 0) ? this.idoBase.photo_file_id.Value : 0;

            Mapper.GetProto(this.idoBase, lentEmployerContacts);
            lentEmployerContacts.PhotoFileId = Convert.ToInt64(this.idoBase.photo_file_id);

            if (this.ientAddress != null)
            {
                lentEmployerContacts.PentAddress = new entAddress();
                lentEmployerContacts.PentAddress = this?.ientAddress;
            }
            else
            {
                lentEmployerContacts.PentAddress = new entAddress();
            }
            if (this.ientPhotoFile != null)
            {
                lentEmployerContacts.PentPhotoFile = this.ientPhotoFile;
            }
            else
            {
                lentEmployerContacts.PentPhotoFile = new entPhotoFile();
            }

            if (this.ilstbusEmployerContactPermitType != null && this.ilstbusEmployerContactPermitType.Count > 0)
            {
                foreach (busEmployerContactPermitType obj in this.ilstbusEmployerContactPermitType)
                {
                    lentEmployerContacts.PlstentEmployerContactPermitType.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentEmployerContacts);
            return lentEmployerContacts;
        }
    }
    public partial class busEmployerContactsSearch
    {
        public void GetBus(entEmployerContactsSearch aentEmployerContactsSearch)
        {
            Mapper.GetBus(aentEmployerContactsSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentEmployerContactsSearch.Isortorder;
            this.Ascending = aentEmployerContactsSearch.Isortorder;
            this.isortcolumn = aentEmployerContactsSearch.Isortcolumn;
        }

        private void SetSortByColumn(busEmployerContactsSearch abusEmployerContactsSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusEmployerContactsSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusEmployerContactsSearch.isortcolumn))
                {
                    switch (abusEmployerContactsSearch.isortcolumn)
                    {
                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_CODE:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_CODE";
                        //    abusPlanDraftSearch.Ascending = abusEmployerContactsSearch.isortorder;
                        //    break;

                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_NAME:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_NAME";
                        //    abusPlanDraftSearch.Ascending = abusEmployerContactsSearch.isortorder;
                        //    break;

                        //default:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_DRAFT_ID";
                        //    abusPlanDraftSearch.Ascending = false;
                        //    break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entEmployerContactsSearch GetProto()
        {
            entEmployerContactsSearch lentEmployerContactsSearch = new entEmployerContactsSearch();
            Mapper.GetProto(this, lentEmployerContactsSearch);
            return lentEmployerContactsSearch;
        }
    }

    public partial class busEmployerContactsSearchSet
    {
        public entEmployerContactsSearchResultset GetProto()
        {
            entEmployerContactsSearchResultset lentEmployerContactsSearchResultset = new entEmployerContactsSearchResultset();
            Mapper.GetProto(this, lentEmployerContactsSearchResultset);
            return lentEmployerContactsSearchResultset;
        }
    }
}
