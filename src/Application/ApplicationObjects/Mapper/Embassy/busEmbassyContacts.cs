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
    public partial class busEmbassyContacts
    {
        public void GetBus(entEmbassyContacts aentEmbassyContacts)
        {
            Mapper.GetBus(aentEmbassyContacts, this.idoBase);
            this.idoBase.photo_file_id = aentEmbassyContacts.PhotoFileId;
            this.ientAddress = new entAddress();
            if (aentEmbassyContacts.PentAddress != null)
            {
                this.ientAddress = aentEmbassyContacts.PentAddress;
            }

            this.ientPhotoFile = new entPhotoFile();
            if (aentEmbassyContacts.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentEmbassyContacts.PentPhotoFile;
            }

            if (aentEmbassyContacts.PlstentEmbassyContactPermitType != null && aentEmbassyContacts.PlstentEmbassyContactPermitType.Count > 0)
            {
                foreach (var lentEmbassyContactPermitType in aentEmbassyContacts.PlstentEmbassyContactPermitType)
                {
                    busEmbassyContactPermitType lbusEmbassyContactPermitType = new busEmbassyContactPermitType();
                    lbusEmbassyContactPermitType.GetBus(lentEmbassyContactPermitType);
                    this.ilstbusEmbassyContactPermitType.Add(lbusEmbassyContactPermitType);
                }
            }
        }

        public entEmbassyContacts GetProto()
              {
            entEmbassyContacts lentEmbassyContacts = new entEmbassyContacts();

            //if(this.idoBase.photo_file_id==null)
            //{
            //    lentEmbassyContacts.PentPhotoFile.PhotoFileId = 0;
            //}
            //else
            //{
            //    lentEmbassyContacts.PentPhotoFile.PhotoFileId = this.idoBase.photo_file_id.Value;
            //}
            //lentEmbassyContacts.PentPhotoFile.PhotoFileId = (this.idoBase.photo_file_id != null && this.idoBase.photo_file_id > 0) ? this.idoBase.photo_file_id.Value : 0;

            Mapper.GetProto(this.idoBase, lentEmbassyContacts);
            lentEmbassyContacts.PhotoFileId = Convert.ToInt64(this.idoBase.photo_file_id);

            if (this.ientAddress != null)
            {
                lentEmbassyContacts.PentAddress = new entAddress();
                lentEmbassyContacts.PentAddress = this?.ientAddress;
            }
            else
            {
                lentEmbassyContacts.PentAddress = new entAddress();
            }
            if (this.ientPhotoFile != null)
            {
                lentEmbassyContacts.PentPhotoFile = this.ientPhotoFile;
            }
            else
            {
                lentEmbassyContacts.PentPhotoFile = new entPhotoFile();
            }

            if (this.ilstbusEmbassyContactPermitType != null && this.ilstbusEmbassyContactPermitType.Count > 0)
            {
                foreach (busEmbassyContactPermitType obj in this.ilstbusEmbassyContactPermitType)
                {
                    lentEmbassyContacts.PlstentEmbassyContactPermitType.Add(obj.GetProto());
                }
            }


            CommonMapper.SetMessages(this, lentEmbassyContacts);
            return lentEmbassyContacts;
        }
    }
    public partial class busEmbassyContactsSearch
    {
        public void GetBus(entEmbassyContactsSearch aentEmbassyContactsSearch)
        {
            Mapper.GetBus(aentEmbassyContactsSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentEmbassyContactsSearch.Isortorder;
            this.Ascending = aentEmbassyContactsSearch.Isortorder;
            this.isortcolumn = aentEmbassyContactsSearch.Isortcolumn;
        }

        private void SetSortByColumn(busEmbassyContactsSearch abusEmbassyContactsSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusEmbassyContactsSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusEmbassyContactsSearch.isortcolumn))
                {
                    switch (abusEmbassyContactsSearch.isortcolumn)
                    {
                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_CODE:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_CODE";
                        //    abusPlanDraftSearch.Ascending = abusEmbassyContactsSearch.isortorder;
                        //    break;

                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_NAME:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_NAME";
                        //    abusPlanDraftSearch.Ascending = abusEmbassyContactsSearch.isortorder;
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

        public entEmbassyContactsSearch GetProto()
        {
            entEmbassyContactsSearch lentEmbassyContactsSearch = new entEmbassyContactsSearch();
            Mapper.GetProto(this, lentEmbassyContactsSearch);
            return lentEmbassyContactsSearch;
        }
    }

    public partial class busEmbassyContactsSearchSet
    {
        public entEmbassyContactsSearchResultset GetProto()
        {
            entEmbassyContactsSearchResultset lentEmbassyContactsSearchResultset = new entEmbassyContactsSearchResultset();
            Mapper.GetProto(this, lentEmbassyContactsSearchResultset);
            return lentEmbassyContactsSearchResultset;
        }
    }
}
