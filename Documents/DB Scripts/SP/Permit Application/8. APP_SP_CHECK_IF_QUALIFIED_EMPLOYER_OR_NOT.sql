CREATE or ALTER     PROCEDURE [dbo].[APP_SP_CHECK_IF_QUALIFIED_EMPLOYER_OR_NOT]
(
@employer_id bigint
)
AS
BEGIN
declare @TIN NVARChar(100),@employer_no NVARChar(100), @IS_QUALIFIED char(1),@QUALIFIER_ID bigint;


set @employer_no = (select EMPLOYER_NO from APP_EMPLOYER with(nolock) where EMPLOYER_ID = @employer_id )
set  @TIN = (select isnull(dc.DOCUMENT_REF_NO,'') as TIN  from APP_EMPLOYER_DOCUMENTS DC with(nolock) where EMPLOYER_ID = @employer_id 
and DOCUMENT_TYPE_VALUE = 'TINLT')

if(@TIN !='')
begin
	set @QUALIFIER_ID= 
	( select  distinct top 1 isnull(QUALIFIED_EMPLOYER_ID,0) QUALIFIED_EMPLOYER_ID from APP_QUALIFIED_EMPLOYER where EMPLOYER_NO = @employer_no and TIN_NUMBER = @TIN)
end

if(@QUALIFIER_ID >0)
begin
set @IS_QUALIFIED = 'Y'
end
else
begin
set @IS_QUALIFIED = 'N'
end

select @IS_QUALIFIED


end