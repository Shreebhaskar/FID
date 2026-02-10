alter table APP_PERMIT
add IS_REMARK_TO_BE_IN_LETTER char(1),
LETTER_REMARKS nvarchar(max),
APPROVED_FROM_DATE datetime,
APPROVED_TO_DATE datetime;