using ApplicationConstants;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busEmbassyRegistration
    {
        public void GetBus(entEmbassyRegistration aentEmbassyRegistration)
        {
            Mapper.GetBus(aentEmbassyRegistration, this.idoBase);

            if (aentEmbassyRegistration.BlnShowReAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_re_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_re_assign_btn = false;
            }

            if (aentEmbassyRegistration.BlnShowSelfAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_self_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_self_assign_btn = false;
            }

            if (aentEmbassyRegistration.BlnIsAssignedOfficer == MasterConstants.YesConst)
            {
                this.idoBase.bln_is_assigned_officer = true;
            }
            else
            {
                this.idoBase.bln_show_self_assign_btn = false;
            }

            if (aentEmbassyRegistration.PlstentEmbassyRegistrationAssignedOfficerHistory != null && aentEmbassyRegistration.PlstentEmbassyRegistrationAssignedOfficerHistory.Count > 0)
            {
                foreach (var lentEmbassyRegistrationAssignedOfficerHistory in aentEmbassyRegistration.PlstentEmbassyRegistrationAssignedOfficerHistory)
                {
                    busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = new busEmbassyRegistrationAssignedOfficerHistory();
                    lbusEmbassyRegistrationAssignedOfficerHistory.GetBus(lentEmbassyRegistrationAssignedOfficerHistory);
                    this.ilstbusEmbassyRegistrationAssignedOfficerHistory.Add(lbusEmbassyRegistrationAssignedOfficerHistory);
                }
            }

            if (aentEmbassyRegistration.PlstentEmbassyRegistrationDocument != null && aentEmbassyRegistration.PlstentEmbassyRegistrationDocument.Count > 0)
            {
                foreach (var lentEmbassyRegistrationDocument in aentEmbassyRegistration.PlstentEmbassyRegistrationDocument)
                {
                    busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument = new busEmbassyRegistrationDocument();
                    lbusEmbassyRegistrationDocument.GetBus(lentEmbassyRegistrationDocument);
                    this.ilstbusEmbassyRegistrationDocument.Add(lbusEmbassyRegistrationDocument);
                }
            }

            if (aentEmbassyRegistration.PlstentEmbassyRegistrationNotes != null && aentEmbassyRegistration.PlstentEmbassyRegistrationNotes.Count > 0)
            {
                foreach (var lentEmbassyRegistrationNotes in aentEmbassyRegistration.PlstentEmbassyRegistrationNotes)
                {
                    busEmbassyRegistrationNotes lbusEmbassyRegistrationNotes = new busEmbassyRegistrationNotes();
                    lbusEmbassyRegistrationNotes.GetBus(lentEmbassyRegistrationNotes);
                    this.ilstbusEmbassyRegistrationNotes.Add(lbusEmbassyRegistrationNotes);
                }
            }

            if (aentEmbassyRegistration.PlstentEmbassyRegistrationStatusHistory != null && aentEmbassyRegistration.PlstentEmbassyRegistrationStatusHistory.Count > 0)
            {
                foreach (var lentEmbassyRegistrationStatusHistory in aentEmbassyRegistration.PlstentEmbassyRegistrationStatusHistory)
                {
                    busEmbassyRegistrationStatusHistory lbusEmbassyRegistrationStatusHistory = new busEmbassyRegistrationStatusHistory();
                    lbusEmbassyRegistrationStatusHistory.GetBus(lentEmbassyRegistrationStatusHistory);
                    this.ilstbusEmbassyRegistrationStatusHistory.Add(lbusEmbassyRegistrationStatusHistory);
                }
            }

            if (aentEmbassyRegistration.PlstentEmbassyRegistrationEmailHistory != null && aentEmbassyRegistration.PlstentEmbassyRegistrationEmailHistory.Count > 0)
            {
                foreach (var lentEmbassyRegistrationEmailHistory in aentEmbassyRegistration.PlstentEmbassyRegistrationEmailHistory)
                {
                    busEmbassyRegistrationEmailHistory lbusEmbassyRegistrationEmailHistory = new busEmbassyRegistrationEmailHistory();
                    lbusEmbassyRegistrationEmailHistory.GetBus(lentEmbassyRegistrationEmailHistory);
                    this.ilstbusEmbassyRegistrationEmailHistory.Add(lbusEmbassyRegistrationEmailHistory);
                }
            }

            if (aentEmbassyRegistration.PlstentEmbassyRegistrationChecklist != null && aentEmbassyRegistration.PlstentEmbassyRegistrationChecklist.Count > 0)
            {
                foreach (var lentEmbassyRegistrationChecklist in aentEmbassyRegistration.PlstentEmbassyRegistrationChecklist)
                {
                    busEmbassyRegistrationChecklist lbusEmbassyRegistrationChecklist = new busEmbassyRegistrationChecklist();
                    lbusEmbassyRegistrationChecklist.GetBus(lentEmbassyRegistrationChecklist);
                    this.ilstbusEmbassyRegistrationChecklist.Add(lbusEmbassyRegistrationChecklist);
                }
            }

            if (aentEmbassyRegistration.PlstentEmbassyRegistrationSearch != null && aentEmbassyRegistration.PlstentEmbassyRegistrationSearch.Count > 0)
            {
                foreach (var lentEmbassyRegistrationSearch in aentEmbassyRegistration.PlstentEmbassyRegistrationSearch)
                {
                    busEmbassyRegistrationSearch lbusEmbassyRegistrationSearch = new busEmbassyRegistrationSearch();
                    lbusEmbassyRegistrationSearch.GetBus(lentEmbassyRegistrationSearch);
                    this.ilstbusEmbassyRegistrationSearch.Add(lbusEmbassyRegistrationSearch);
                }
            }

            if (aentEmbassyRegistration.PlstentEmbassyRegistrationContacts != null && aentEmbassyRegistration.PlstentEmbassyRegistrationContacts.Count > 0)
            {
                foreach (var lentEmbassyRegistrationContacts in aentEmbassyRegistration.PlstentEmbassyRegistrationContacts)
                {
                    busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts = new busEmbassyRegistrationContacts();
                    lbusEmbassyRegistrationContacts.GetBus(lentEmbassyRegistrationContacts);
                    this.ilstbusEmbassyRegistrationContacts.Add(lbusEmbassyRegistrationContacts);
                }
            }

            if(aentEmbassyRegistration.IentEmbassyRegistrationPrimaryContacts != null)
            {
                this.ibusEmbassyRegistrationPrimaryContact = new busEmbassyRegistrationContacts();
               this.ibusEmbassyRegistrationPrimaryContact.GetBus(aentEmbassyRegistration.IentEmbassyRegistrationPrimaryContacts);
            }

            if(aentEmbassyRegistration.IentAddress != null)
            {
                this.ientAddress = new Master.Entity.entAddress();
                this.ientAddress = aentEmbassyRegistration.IentAddress;
            }

        }

        public entEmbassyRegistration GetProto()
        {
            entEmbassyRegistration lentEmbassyRegistration = new entEmbassyRegistration();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistration);

            if(this.idoBase.bln_show_re_assign_btn==true)
            {
                lentEmbassyRegistration.BlnShowReAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentEmbassyRegistration.BlnShowReAssignBtn = MasterConstants.NoConst;
            }

            if (this.idoBase.bln_show_self_assign_btn == true)
            {
                lentEmbassyRegistration.BlnShowSelfAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentEmbassyRegistration.BlnShowSelfAssignBtn = MasterConstants.NoConst;
            }
            if (this.idoBase.bln_is_assigned_officer == true)
            {
                lentEmbassyRegistration.BlnIsAssignedOfficer = MasterConstants.YesConst;
            }
            else
            {
                lentEmbassyRegistration.BlnIsAssignedOfficer = MasterConstants.NoConst;
            }


            if (this.ilstbusEmbassyRegistrationAssignedOfficerHistory != null && this.ilstbusEmbassyRegistrationAssignedOfficerHistory.Count > 0)
            {
                foreach (busEmbassyRegistrationAssignedOfficerHistory obj in this.ilstbusEmbassyRegistrationAssignedOfficerHistory)
                {
                    lentEmbassyRegistration.PlstentEmbassyRegistrationAssignedOfficerHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmbassyRegistrationContacts != null && this.ilstbusEmbassyRegistrationContacts.Count > 0)
            {
                foreach (busEmbassyRegistrationContacts obj in this.ilstbusEmbassyRegistrationContacts)
                {
                    lentEmbassyRegistration.PlstentEmbassyRegistrationContacts.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmbassyRegistrationDocument != null && this.ilstbusEmbassyRegistrationDocument.Count > 0)
            {
                foreach (busEmbassyRegistrationDocument obj in this.ilstbusEmbassyRegistrationDocument)
                {
                    lentEmbassyRegistration.PlstentEmbassyRegistrationDocument.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmbassyRegistrationNotes != null && this.ilstbusEmbassyRegistrationNotes.Count > 0)
            {
                foreach (busEmbassyRegistrationNotes obj in this.ilstbusEmbassyRegistrationNotes)
                {
                    lentEmbassyRegistration.PlstentEmbassyRegistrationNotes.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmbassyRegistrationStatusHistory != null && this.ilstbusEmbassyRegistrationStatusHistory.Count > 0)
            {
                foreach (busEmbassyRegistrationStatusHistory obj in this.ilstbusEmbassyRegistrationStatusHistory)
                {
                    lentEmbassyRegistration.PlstentEmbassyRegistrationStatusHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmbassyRegistrationEmailHistory != null && this.ilstbusEmbassyRegistrationEmailHistory.Count > 0)
            {
                foreach (busEmbassyRegistrationEmailHistory obj in this.ilstbusEmbassyRegistrationEmailHistory)
                {
                    lentEmbassyRegistration.PlstentEmbassyRegistrationEmailHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmbassyRegistrationChecklist != null && this.ilstbusEmbassyRegistrationChecklist.Count > 0)
            {
                foreach (busEmbassyRegistrationChecklist obj in this.ilstbusEmbassyRegistrationChecklist)
                {
                    lentEmbassyRegistration.PlstentEmbassyRegistrationChecklist.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmbassyRegistrationSearch != null && this.ilstbusEmbassyRegistrationSearch.Count > 0)
            {
                foreach (busEmbassyRegistrationSearch obj in this.ilstbusEmbassyRegistrationSearch)
                {
                    lentEmbassyRegistration.PlstentEmbassyRegistrationSearch.Add(obj.GetProto());
                }
            }

            if (this.ibusEmbassyRegistrationPrimaryContact != null)
            {
                lentEmbassyRegistration.IentEmbassyRegistrationPrimaryContacts = new entEmbassyRegistrationContacts();
                lentEmbassyRegistration.IentEmbassyRegistrationPrimaryContacts = this.ibusEmbassyRegistrationPrimaryContact.GetProto();
            }

            if(this.ientAddress != null)
            {
                lentEmbassyRegistration.IentAddress = new Master.Entity.entAddress();   
                lentEmbassyRegistration.IentAddress = this.ientAddress;   
            }

            CommonMapper.SetMessages(this, lentEmbassyRegistration);
            return lentEmbassyRegistration;
        }
    }


    public partial class busEmbassyRegistrationSearchScreen
    {
        public void GetBus(entEmbassyRegistrationSearchscreen aentEmbassyRegistrationSearchscreen)
        {
            Mapper.GetBus(aentEmbassyRegistrationSearchscreen, this);

            SetSortByColumn(this);

            this.isortorder = aentEmbassyRegistrationSearchscreen.Isortorder;
            this.Ascending = aentEmbassyRegistrationSearchscreen.Isortorder;
            this.isortcolumn = aentEmbassyRegistrationSearchscreen.Isortcolumn;
        }
        private void SetSortByColumn(busEmbassyRegistrationSearchScreen abusEmbassyRegistrationSearchScreen)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusEmbassyRegistrationSearchScreen.isortcolumn) && !string.IsNullOrWhiteSpace(abusEmbassyRegistrationSearchScreen.isortcolumn))
                {
                    switch (abusEmbassyRegistrationSearchScreen.isortcolumn)
                    {
                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.REGISTRATION_REF_NO:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.REGISTRATION_REF_NO";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.ORGANIZATION_NAME:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.ORGANIZATION_NAME";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.ORGANIZATION_TYPE_VALUE:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.ORGANIZATION_TYPE_VALUE";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.INDUSTRY_TYPE_VALUE:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.INDUSTRY_TYPE_VALUE";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.EMAIL_ID:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.EMAIL_ID";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.CONTACT_NUMBER:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.CONTACT_NUMBER";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.STATUS_VALUE:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.STATUS_VALUE";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.APPROVED_DATE:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.APPROVED_DATE";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.CONTACT_FIRST_NAME:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EBC.CONTACT_FIRST_NAME";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.CONTACT_SUR_NAME:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EBC.CONTACT_SUR_NAME";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        case EmbassyRegistrationConstants.EmbassyRegistrationsearch.CONTACT_MAIL_ID:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EBC.CONTACT_MAIL_ID";
                            abusEmbassyRegistrationSearchScreen.Ascending = abusEmbassyRegistrationSearchScreen.isortorder;
                            break;

                        default:
                            abusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.EMPLOYER_REGISTRATION_ID";
                            abusEmbassyRegistrationSearchScreen.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entEmbassyRegistrationSearchscreen GetProto()
        {
            entEmbassyRegistrationSearchscreen lentEmbassyRegistrationSearchscreen = new entEmbassyRegistrationSearchscreen();
            Mapper.GetProto(this, lentEmbassyRegistrationSearchscreen);
            return lentEmbassyRegistrationSearchscreen;
        }
    }

    public partial class busEmbassyRegistrationSearchScreenSet
    {
        public entEmbassyRegistrationSearchResultset GetProto()
        {
            entEmbassyRegistrationSearchResultset lentEmbassyRegistrationSearchResultset = new entEmbassyRegistrationSearchResultset();
            Mapper.GetProto(this, lentEmbassyRegistrationSearchResultset);
            return lentEmbassyRegistrationSearchResultset;
        }
    }
}
