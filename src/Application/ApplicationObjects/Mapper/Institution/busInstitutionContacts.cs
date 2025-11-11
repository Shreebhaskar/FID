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
    public partial class busInstitutionContacts
    {
        public void GetBus(entInstitutionContacts aentInstitutionContacts)
        {
            Mapper.GetBus(aentInstitutionContacts, this.idoBase);
            this.idoBase.photo_file_id = aentInstitutionContacts.PhotoFileId;
            this.ientAddress = new entAddress();
            if (aentInstitutionContacts.PentAddress != null)
            {
                this.ientAddress = aentInstitutionContacts.PentAddress;
            }

            this.ientPhotoFile = new entPhotoFile();
            if (aentInstitutionContacts.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentInstitutionContacts.PentPhotoFile;
            }
            if (aentInstitutionContacts.PlstentInstitutionContactPermitType != null && aentInstitutionContacts.PlstentInstitutionContactPermitType.Count > 0)
            {
                foreach (var lentEmbassyContactPermitType in aentInstitutionContacts.PlstentInstitutionContactPermitType)
                {
                    busInstitutionContactPermitType lbusInstitutionContactPermitType = new busInstitutionContactPermitType();
                    lbusInstitutionContactPermitType.GetBus(lentEmbassyContactPermitType);
                    this.ilstbusInstitutionContactPermitType.Add(lbusInstitutionContactPermitType);
                }
            }
        }

        public entInstitutionContacts GetProto()
              {
            entInstitutionContacts lentInstitutionContacts = new entInstitutionContacts();

            //if(this.idoBase.photo_file_id==null)
            //{
            //    lentInstitutionContacts.PentPhotoFile.PhotoFileId = 0;
            //}
            //else
            //{
            //    lentInstitutionContacts.PentPhotoFile.PhotoFileId = this.idoBase.photo_file_id.Value;
            //}
            //lentInstitutionContacts.PentPhotoFile.PhotoFileId = (this.idoBase.photo_file_id != null && this.idoBase.photo_file_id > 0) ? this.idoBase.photo_file_id.Value : 0;

            Mapper.GetProto(this.idoBase, lentInstitutionContacts);
            lentInstitutionContacts.PhotoFileId = Convert.ToInt64(this.idoBase.photo_file_id);

            if (this.ientAddress != null)
            {
                lentInstitutionContacts.PentAddress = new entAddress();
                lentInstitutionContacts.PentAddress = this?.ientAddress;
            }
            else
            {
                lentInstitutionContacts.PentAddress = new entAddress();
            }
            if (this.ientPhotoFile != null)
            {
                lentInstitutionContacts.PentPhotoFile = this.ientPhotoFile;
            }
            else
            {
                lentInstitutionContacts.PentPhotoFile = new entPhotoFile();
            }
            if (this.ilstbusInstitutionContactPermitType != null && this.ilstbusInstitutionContactPermitType.Count > 0)
            {
                foreach (busInstitutionContactPermitType obj in this.ilstbusInstitutionContactPermitType)
                {
                    lentInstitutionContacts.PlstentInstitutionContactPermitType.Add(obj.GetProto());
                }
            }


            CommonMapper.SetMessages(this, lentInstitutionContacts);
            return lentInstitutionContacts;
        }
    }
    public partial class busInstitutionContactsSearch
    {
        public void GetBus(entInstitutionContactsSearch aentInstitutionContactsSearch)
        {
            Mapper.GetBus(aentInstitutionContactsSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentInstitutionContactsSearch.Isortorder;
            this.Ascending = aentInstitutionContactsSearch.Isortorder;
            this.isortcolumn = aentInstitutionContactsSearch.Isortcolumn;
        }

        private void SetSortByColumn(busInstitutionContactsSearch abusInstitutionContactsSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusInstitutionContactsSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusInstitutionContactsSearch.isortcolumn))
                {
                    switch (abusInstitutionContactsSearch.isortcolumn)
                    {
                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_CODE:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_CODE";
                        //    abusPlanDraftSearch.Ascending = abusInstitutionContactsSearch.isortorder;
                        //    break;

                        //case FundConstants.PlanDraft.plandraftsearch.PLAN_NAME:
                        //    abusPlanDraftSearch.OrderByColumnName = "apd.PLAN_NAME";
                        //    abusPlanDraftSearch.Ascending = abusInstitutionContactsSearch.isortorder;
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

        public entInstitutionContactsSearch GetProto()
        {
            entInstitutionContactsSearch lentInstitutionContactsSearch = new entInstitutionContactsSearch();
            Mapper.GetProto(this, lentInstitutionContactsSearch);
            return lentInstitutionContactsSearch;
        }
    }

    public partial class busInstitutionContactsSearchSet
    {
        public entInstitutionContactsSearchResultset GetProto()
        {
            entInstitutionContactsSearchResultset lentInstitutionContactsSearchResultset = new entInstitutionContactsSearchResultset();
            Mapper.GetProto(this, lentInstitutionContactsSearchResultset);
            return lentInstitutionContactsSearchResultset;
        }
    }
}
