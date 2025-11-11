using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busAgentContact
    {
        public void GetBus(entAgentContact aentAgentContact)
        {
            Mapper.GetBus(aentAgentContact, this.idoBase);
            this.idoBase.photo_file_id = aentAgentContact.PhotoFileId;

            this.ientAddress = new entAddress();
            if (aentAgentContact.PentAddress != null)
            {
                this.ientAddress = aentAgentContact.PentAddress;
            }

            this.ientPhotoFile = new entPhotoFile();
            if (aentAgentContact.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentAgentContact.PentPhotoFile;
            }
        }

        public entAgentContact GetProto()
        {
            entAgentContact lentAgentContact = new entAgentContact();
            Mapper.GetProto(this.idoBase, lentAgentContact);
            lentAgentContact.PhotoFileId = Convert.ToInt64(this.idoBase.photo_file_id);

            lentAgentContact.PentAddress = new entAddress();
            lentAgentContact.PentAddress = this?.ientAddress;
            if (this.ientPhotoFile != null)
            {
                lentAgentContact.PentPhotoFile = this.ientPhotoFile;
            }
            else
            {
                lentAgentContact.PentPhotoFile = new entPhotoFile();
            }

            CommonMapper.SetMessages(this, lentAgentContact);
            return lentAgentContact;
        }
    }

    public partial class busAgentContactSearch
    {
        public void GetBus(entAgentContactSearch aentAgentContactSearch)
        {
            Mapper.GetBus(aentAgentContactSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentAgentContactSearch.Isortorder;
            this.Ascending = aentAgentContactSearch.Isortorder;
            this.isortcolumn = aentAgentContactSearch.Isortcolumn;
        }

        private void SetSortByColumn(busAgentContactSearch abusAgentContactSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusAgentContactSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusAgentContactSearch.isortcolumn))
                {
                    switch (abusAgentContactSearch.isortcolumn)
                    {
                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_CODE:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_CODE";
                        //    abusPlanDraftSearch.Ascending = abusAgentContactSearch.isortorder;
                        //    break;

                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_NAME:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_NAME";
                        //    abusPlanDraftSearch.Ascending = abusAgentContactSearch.isortorder;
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

        public entAgentContactSearch GetProto()
        {
            entAgentContactSearch lentAgentContactSearch = new entAgentContactSearch();
            Mapper.GetProto(this, lentAgentContactSearch);
            return lentAgentContactSearch;
        }
    }

    public partial class busAgentContactSearchSet
    {
        public entAgentContactSearchResultset GetProto()
        {
            entAgentContactSearchResultset lentAgentContactSearchResultset = new entAgentContactSearchResultset();
            Mapper.GetProto(this, lentAgentContactSearchResultset);
            return lentAgentContactSearchResultset;
        }
    }
}
