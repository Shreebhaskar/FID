using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using ApplicationEntity;
using ApplicationConstants;

namespace ApplicationObjects
{
    public partial class busAgentRegistration
    {
        public void GetBus(entAgentRegistration aentAgentRegistration)
        {
            Mapper.GetBus(aentAgentRegistration, this.idoBase);
            if (aentAgentRegistration.BlnShowReAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_re_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_re_assign_btn = false;
            }

            if (aentAgentRegistration.BlnShowSelfAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_self_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_self_assign_btn = false;
            }

            if (aentAgentRegistration.BlnIsAssignedOfficer == MasterConstants.YesConst)
            {
                this.idoBase.bln_is_assigned_officer = true;
            }
            else
            {
                this.idoBase.bln_is_assigned_officer = false;
            }

            if (aentAgentRegistration.PlstentAgentRegistrationAssignedOfficerHistory != null && aentAgentRegistration.PlstentAgentRegistrationAssignedOfficerHistory.Count > 0)
            {
                foreach (var lentAgentRegistrationAssignedOfficerHistory in aentAgentRegistration.PlstentAgentRegistrationAssignedOfficerHistory)
                {
                    busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = new busAgentRegistrationAssignedOfficerHistory();
                    lbusAgentRegistrationAssignedOfficerHistory.GetBus(lentAgentRegistrationAssignedOfficerHistory);
                    this.ilstbusAgentRegistrationAssignedOfficerHistory.Add(lbusAgentRegistrationAssignedOfficerHistory);
                }
            }

            if (aentAgentRegistration.PlstentAgentRegistrationDocument != null && aentAgentRegistration.PlstentAgentRegistrationDocument.Count > 0)
            {
                foreach (var lentAgentRegistrationDocument in aentAgentRegistration.PlstentAgentRegistrationDocument)
                {
                    busAgentRegistrationDocument lbusAgentRegistrationDocument = new busAgentRegistrationDocument();
                    lbusAgentRegistrationDocument.GetBus(lentAgentRegistrationDocument);
                    this.ilstbusAgentRegistrationDocument.Add(lbusAgentRegistrationDocument);
                }
            }

            if (aentAgentRegistration.PlstentAgentRegistrationNotes != null && aentAgentRegistration.PlstentAgentRegistrationNotes.Count > 0)
            {
                foreach (var lentAgentRegistrationNotes in aentAgentRegistration.PlstentAgentRegistrationNotes)
                {
                    busAgentRegistrationNotes lbusAgentRegistrationNotes = new busAgentRegistrationNotes();
                    lbusAgentRegistrationNotes.GetBus(lentAgentRegistrationNotes);
                    this.ilstbusAgentRegistrationNotes.Add(lbusAgentRegistrationNotes);
                }
            }

            if (aentAgentRegistration.PlstentAgentRegistrationStatusHistory != null && aentAgentRegistration.PlstentAgentRegistrationStatusHistory.Count > 0)
            {
                foreach (var lentAgentRegistrationStatusHistory in aentAgentRegistration.PlstentAgentRegistrationStatusHistory)
                {
                    busAgentRegistrationStatusHistory lbusAgentRegistrationStatusHistory = new busAgentRegistrationStatusHistory();
                    lbusAgentRegistrationStatusHistory.GetBus(lentAgentRegistrationStatusHistory);
                    this.ilstbusAgentRegistrationStatusHistory.Add(lbusAgentRegistrationStatusHistory);
                }
            }

            if (aentAgentRegistration.PlstentAgentRegistrationEmailHistory != null && aentAgentRegistration.PlstentAgentRegistrationEmailHistory.Count > 0)
            {
                foreach (var lentAgentRegistrationEmailHistory in aentAgentRegistration.PlstentAgentRegistrationEmailHistory)
                {
                    busAgentRegistrationEmailHistory lbusAgentRegistrationEmailHistory = new busAgentRegistrationEmailHistory();
                    lbusAgentRegistrationEmailHistory.GetBus(lentAgentRegistrationEmailHistory);
                    this.ilstbusAgentRegistrationEmailHistory.Add(lbusAgentRegistrationEmailHistory);
                }
            }

            if (aentAgentRegistration.PlstentAgentRegistrationChecklist != null && aentAgentRegistration.PlstentAgentRegistrationChecklist.Count > 0)
            {
                foreach (var lentAgentRegistrationChecklist in aentAgentRegistration.PlstentAgentRegistrationChecklist)
                {
                    busAgentRegistrationChecklist lbusAgentRegistrationChecklist = new busAgentRegistrationChecklist();
                    lbusAgentRegistrationChecklist.GetBus(lentAgentRegistrationChecklist);
                    this.ilstbusAgentRegistrationChecklist.Add(lbusAgentRegistrationChecklist);
                }
            }

            if (aentAgentRegistration.PlstentAgentRegistrationSearch != null && aentAgentRegistration.PlstentAgentRegistrationSearch.Count > 0)
            {
                foreach (var lentAgentRegistrationSearch in aentAgentRegistration.PlstentAgentRegistrationSearch)
                {
                    busAgentRegistrationSearch lbusAgentRegistrationSearch = new busAgentRegistrationSearch();
                    lbusAgentRegistrationSearch.GetBus(lentAgentRegistrationSearch);
                    this.ilstbusAgentRegistrationSearch.Add(lbusAgentRegistrationSearch);
                }
            }

            if (aentAgentRegistration.PlstentAgentRegistrationContact != null && aentAgentRegistration.PlstentAgentRegistrationContact.Count > 0)
            {
                foreach (var lentAgentRegistrationContacts in aentAgentRegistration.PlstentAgentRegistrationContact)
                {
                    busAgentRegistrationContact lbusAgentRegistrationContacts = new busAgentRegistrationContact();
                    lbusAgentRegistrationContacts.GetBus(lentAgentRegistrationContacts);
                    this.ilstbusAgentRegistrationContact.Add(lbusAgentRegistrationContacts);
                }
            }

            if (aentAgentRegistration.IentAgentRegistrationPrimaryContact != null)
            {
                this.ibusAgentRegistrationPrimaryContact = new busAgentRegistrationContact();
                this.ibusAgentRegistrationPrimaryContact.GetBus(aentAgentRegistration.IentAgentRegistrationPrimaryContact);
            }

            if (aentAgentRegistration.IentAddress != null)
            {
                this.ientAddress = new Master.Entity.entAddress();
                this.ientAddress = aentAgentRegistration.IentAddress;
            }

        }

        public entAgentRegistration GetProto()
        {
            entAgentRegistration lentAgentRegistration = new entAgentRegistration();
            Mapper.GetProto(this.idoBase, lentAgentRegistration);


            if (this.idoBase.bln_show_re_assign_btn == true)
            {
                lentAgentRegistration.BlnShowReAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentAgentRegistration.BlnShowReAssignBtn = MasterConstants.NoConst;
            }

            if (this.idoBase.bln_show_self_assign_btn == true)
            {
                lentAgentRegistration.BlnShowSelfAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentAgentRegistration.BlnShowSelfAssignBtn = MasterConstants.NoConst;
            }

            if (this.idoBase.bln_is_assigned_officer == true)
            {
                lentAgentRegistration.BlnIsAssignedOfficer = MasterConstants.YesConst;
            }
            else
            {
                lentAgentRegistration.BlnIsAssignedOfficer = MasterConstants.NoConst;
            }


            if (this.ilstbusAgentRegistrationAssignedOfficerHistory != null && this.ilstbusAgentRegistrationAssignedOfficerHistory.Count > 0)
            {
                foreach (busAgentRegistrationAssignedOfficerHistory obj in this.ilstbusAgentRegistrationAssignedOfficerHistory)
                {
                    lentAgentRegistration.PlstentAgentRegistrationAssignedOfficerHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAgentRegistrationContact != null && this.ilstbusAgentRegistrationContact.Count > 0)
            {
                foreach (busAgentRegistrationContact obj in this.ilstbusAgentRegistrationContact)
                {
                    lentAgentRegistration.PlstentAgentRegistrationContact.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAgentRegistrationDocument != null && this.ilstbusAgentRegistrationDocument.Count > 0)
            {
                foreach (busAgentRegistrationDocument obj in this.ilstbusAgentRegistrationDocument)
                {
                    lentAgentRegistration.PlstentAgentRegistrationDocument.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAgentRegistrationNotes != null && this.ilstbusAgentRegistrationNotes.Count > 0)
            {
                foreach (busAgentRegistrationNotes obj in this.ilstbusAgentRegistrationNotes)
                {
                    lentAgentRegistration.PlstentAgentRegistrationNotes.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAgentRegistrationStatusHistory != null && this.ilstbusAgentRegistrationStatusHistory.Count > 0)
            {
                foreach (busAgentRegistrationStatusHistory obj in this.ilstbusAgentRegistrationStatusHistory)
                {
                    lentAgentRegistration.PlstentAgentRegistrationStatusHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAgentRegistrationEmailHistory != null && this.ilstbusAgentRegistrationEmailHistory.Count > 0)
            {
                foreach (busAgentRegistrationEmailHistory obj in this.ilstbusAgentRegistrationEmailHistory)
                {
                    lentAgentRegistration.PlstentAgentRegistrationEmailHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAgentRegistrationChecklist != null && this.ilstbusAgentRegistrationChecklist.Count > 0)
            {
                foreach (busAgentRegistrationChecklist obj in this.ilstbusAgentRegistrationChecklist)
                {
                    lentAgentRegistration.PlstentAgentRegistrationChecklist.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAgentRegistrationSearch != null && this.ilstbusAgentRegistrationSearch.Count > 0)
            {
                foreach (busAgentRegistrationSearch obj in this.ilstbusAgentRegistrationSearch)
                {
                    lentAgentRegistration.PlstentAgentRegistrationSearch.Add(obj.GetProto());
                }
            }

            if (this.ibusAgentRegistrationPrimaryContact != null && this.ibusAgentRegistrationPrimaryContact.idoBase != null)
            {
                lentAgentRegistration.IentAgentRegistrationPrimaryContact = new entAgentRegistrationContact();
                lentAgentRegistration.IentAgentRegistrationPrimaryContact = this.ibusAgentRegistrationPrimaryContact.GetProto();
            }

            if (this.ientAddress != null)
            {
                lentAgentRegistration.IentAddress = new entAddress();
                lentAgentRegistration.IentAddress = this.ientAddress;
            }

            CommonMapper.SetMessages(this, lentAgentRegistration);
            return lentAgentRegistration;
        }
    }

    public partial class busAgentRegistrationSearchScreen
    {
        public void GetBus(entAgentRegistrationSearchscreen aentAgentRegistrationSearchscreen)
        {
            Mapper.GetBus(aentAgentRegistrationSearchscreen, this);

            SetSortByColumn(this);

            this.isortorder = aentAgentRegistrationSearchscreen.Isortorder;
            this.Ascending = aentAgentRegistrationSearchscreen.Isortorder;
            this.isortcolumn = aentAgentRegistrationSearchscreen.Isortcolumn;
        }

        private void SetSortByColumn(busAgentRegistrationSearchScreen abusAgentRegistrationSearchScreen)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusAgentRegistrationSearchScreen.isortcolumn) && !string.IsNullOrWhiteSpace(abusAgentRegistrationSearchScreen.isortcolumn))
                {
                    switch (abusAgentRegistrationSearchScreen.isortcolumn)
                    {
                        case AgentRegistrationConstants.AgentRegistrationsearch.REGISTRATION_REF_NO:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.AGENT_REGISTRATION_REF_NO";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.ORGANIZATION_NAME:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.ORGANIZATION_NAME";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.ORGANIZATION_TYPE_VALUE:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.ORGANIZATION_TYPE_VALUE";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.INDUSTRY_TYPE_VALUE:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.INDUSTRY_TYPE_VALUE";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.EMAIL_ID:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.EMAIL_ID";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.CONTACT_NUMBER:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.CONTACT_NUMBER";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.STATUS_VALUE:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.STATUS_VALUE";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.APPROVED_DATE:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.APPROVED_DATE";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.CONTACT_FIRST_NAME:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "ARC.CONTACT_FIRST_NAME";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.CONTACT_SUR_NAME:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "ARC.CONTACT_SUR_NAME";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        case AgentRegistrationConstants.AgentRegistrationsearch.CONTACT_MAIL_ID:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "ARC.CONTACT_MAIL_ID";
                            abusAgentRegistrationSearchScreen.Ascending = abusAgentRegistrationSearchScreen.isortorder;
                            break;

                        default:
                            abusAgentRegistrationSearchScreen.OrderByColumnName = "AR.AGENT_REGISTRATION_ID";
                            abusAgentRegistrationSearchScreen.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entAgentRegistrationSearchscreen GetProto()
        {
            entAgentRegistrationSearchscreen lentAgentRegistrationSearchscreen = new entAgentRegistrationSearchscreen();
            Mapper.GetProto(this, lentAgentRegistrationSearchscreen);
            return lentAgentRegistrationSearchscreen;
        }
    }

    public partial class busAgentRegistrationSearchScreenSet
    {
        public entAgentRegistrationSearchResultset GetProto()
        {
            entAgentRegistrationSearchResultset lentAgentRegistrationSearchResultset = new entAgentRegistrationSearchResultset();
            Mapper.GetProto(this, lentAgentRegistrationSearchResultset);
            return lentAgentRegistrationSearchResultset;
        }
    }
}
