IF NOT EXISTS(select * from itg_group where GROUP_NAME = 'Processing Officer')
begin
insert into itg_group 
([GROUP_NAME],[BEGIN_DATE],[END_DATE],[STATUS_ID],[STATUS_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[CATEGORY_ID],[CATEGORY_VALUE])
values
('Processing Officer', GETDATE(), null, 1, 'ACTIV', 'Admin', GETDATE(), 'Admin', GETDATE(), 'N', 0, 0, 8, 'APP')
end

IF NOT EXISTS(select * from itg_group where GROUP_NAME = 'Senior Processing Officer')
begin
insert into itg_group 
([GROUP_NAME],[BEGIN_DATE],[END_DATE],[STATUS_ID],[STATUS_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[CATEGORY_ID],[CATEGORY_VALUE])
values
('Senior Processing Officer', GETDATE(), null, 1, 'ACTIV', 'Admin', GETDATE(), 'Admin', GETDATE(), 'N', 0, 0, 8, 'APP')
end

IF NOT EXISTS(select * from itg_group where GROUP_NAME = 'Immigration TL Manager')
begin
insert into itg_group 
([GROUP_NAME],[BEGIN_DATE],[END_DATE],[STATUS_ID],[STATUS_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[CATEGORY_ID],[CATEGORY_VALUE])
values
('Immigration TL Manager', GETDATE(), null, 1, 'ACTIV', 'Admin', GETDATE(), 'Admin', GETDATE(), 'N', 0, 0, 8, 'APP')
end

IF NOT EXISTS(select * from itg_group where GROUP_NAME = 'Immigration Manager')
begin
insert into itg_group 
([GROUP_NAME],[BEGIN_DATE],[END_DATE],[STATUS_ID],[STATUS_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[CATEGORY_ID],[CATEGORY_VALUE])
values
('Immigration Manager', GETDATE(), null, 1, 'ACTIV', 'Admin', GETDATE(), 'Admin', GETDATE(), 'N', 0, 0, 8, 'APP')
end

IF NOT EXISTS(select * from itg_group where GROUP_NAME = 'Director')
begin
insert into itg_group 
([GROUP_NAME],[BEGIN_DATE],[END_DATE],[STATUS_ID],[STATUS_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[CATEGORY_ID],[CATEGORY_VALUE])
values
('Director', GETDATE(), null, 1, 'ACTIV', 'Admin', GETDATE(), 'Admin', GETDATE(), 'N', 0, 0, 8, 'APP')
end

IF NOT EXISTS(select * from itg_group where GROUP_NAME = 'PS')
begin
insert into itg_group 
([GROUP_NAME],[BEGIN_DATE],[END_DATE],[STATUS_ID],[STATUS_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[CATEGORY_ID],[CATEGORY_VALUE])
values
('PS', GETDATE(), null, 1, 'ACTIV', 'Admin', GETDATE(), 'Admin', GETDATE(), 'N', 0, 0, 8, 'APP')
end

IF NOT EXISTS(select * from itg_group where GROUP_NAME = 'Minister')
begin
insert into itg_group 
([GROUP_NAME],[BEGIN_DATE],[END_DATE],[STATUS_ID],[STATUS_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[CATEGORY_ID],[CATEGORY_VALUE])
values
('Minister', GETDATE(), null, 1, 'ACTIV', 'Admin', GETDATE(), 'Admin', GETDATE(), 'N', 0, 0, 8, 'APP')
end