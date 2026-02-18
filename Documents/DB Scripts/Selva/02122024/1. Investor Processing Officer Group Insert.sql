IF NOT EXISTS(select * from itg_group where GROUP_NAME = 'Investor Processing Officer')
begin
insert into itg_group 
([GROUP_NAME],[BEGIN_DATE],[END_DATE],[STATUS_ID],[STATUS_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[CATEGORY_ID],[CATEGORY_VALUE])
values
('Investor Processing Officer', GETDATE(), null, 1, 'ACTIV', 'Admin', GETDATE(), 'Admin', GETDATE(), 'N', 0, 0, 8, 'APP')
end