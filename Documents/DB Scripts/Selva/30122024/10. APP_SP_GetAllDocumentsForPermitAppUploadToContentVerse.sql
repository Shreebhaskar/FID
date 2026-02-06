
CREATE OR ALTER PROCEDURE APP_SP_GetAllDocumentsForPermitAppUploadToContentVerse
@PERMIT_APPLICATION_ID bigint
AS
BEGIN

-- Declaration --
	declare @PERMIT_CAT varchar(5);
	declare @CHILD_APPLICATION_ID bigint = 0;
	
-- Get and set Permit Category from the Permit Application

	set @PERMIT_CAT = (select PERMIT_CATEGORY_VALUE from APP_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID)

-- Check and return document, document detail and document file based on the permit category

	if (@PERMIT_CAT = 'WRKPR')
	begin
	-- Get and Set the Child Application id from work permit application --

		set @CHILD_APPLICATION_ID = (select WORK_PERMIT_APPLICATION_ID from APP_WORK_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID);

	-- Select all work permit application documents --

		select * from APP_WORK_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where WORK_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID;

	-- select all work permit application documents detail --

		select * from APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where WORK_PERMIT_APPLICATION_DOCUMENT_ID in (
		select WORK_PERMIT_APPLICATION_DOCUMENT_ID from APP_WORK_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where WORK_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID);

	-- select all document file --

		select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in (
		select DOCUMENT_FILE_ID from APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where WORK_PERMIT_APPLICATION_DOCUMENT_ID in (
		select WORK_PERMIT_APPLICATION_DOCUMENT_ID from APP_WORK_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where WORK_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID));
	end
	else if (@PERMIT_CAT = 'INVPR')
	begin
	-- Get and Set the Child Application id from investor permit application --

		set @CHILD_APPLICATION_ID = (select INVESTOR_PERMIT_APPLICATION_ID from APP_INVESTOR_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID)
		
	-- Select all investor permit application documents --

		select * from APP_INVESTOR_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where INVESTOR_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID;
		
	-- select all investor permit application documents detail --

		select * from APP_INVESTOR_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where INVESTOR_PERMIT_APPLICATION_DOCUMENT_ID in (
		select INVESTOR_PERMIT_APPLICATION_DOCUMENT_ID from APP_INVESTOR_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where INVESTOR_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID);
		
	-- select all document file --

		select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in (
		select DOCUMENT_FILE_ID from APP_INVESTOR_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where INVESTOR_PERMIT_APPLICATION_DOCUMENT_ID in (
		select INVESTOR_PERMIT_APPLICATION_DOCUMENT_ID from APP_INVESTOR_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where INVESTOR_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID));
	end
	else if (@PERMIT_CAT = 'STUPR')
	begin
	-- Get and Set the Child Application id from study permit application --

		set @CHILD_APPLICATION_ID = (select STUDY_PERMIT_APPLICATION_ID from APP_STUDY_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID)
		
	-- Select all study permit application documents --

		select * from APP_STUDY_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where STUDY_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID;
		
	-- select all study permit application documents detail --

		select * from APP_STUDY_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where STUDY_PERMIT_APPLICATION_DOCUMENT_ID in (
		select STUDY_PERMIT_APPLICATION_DOCUMENT_ID from APP_STUDY_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where STUDY_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID);
		
	-- select all document file --

		select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in (
		select DOCUMENT_FILE_ID from APP_STUDY_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where STUDY_PERMIT_APPLICATION_DOCUMENT_ID in (
		select STUDY_PERMIT_APPLICATION_DOCUMENT_ID from APP_STUDY_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where STUDY_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID));
	end
	else if (@PERMIT_CAT = 'RESPR')
	begin
	-- Get and Set the Child Application id from resident permit application --

		set @CHILD_APPLICATION_ID = (select RESIDENT_PERMIT_APPLICATION_ID from APP_RESIDENT_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID)
		
	-- Select all resident permit application documents --

		select * from APP_RESIDENT_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where RESIDENT_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID;
		
	-- select all resident permit application documents detail --

		select * from APP_RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where RESIDENT_PERMIT_APPLICATION_DOCUMENT_ID in (
		select RESIDENT_PERMIT_APPLICATION_DOCUMENT_ID from APP_RESIDENT_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where RESIDENT_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID);
		
	-- select all document file --

		select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in (
		select DOCUMENT_FILE_ID from APP_RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where RESIDENT_PERMIT_APPLICATION_DOCUMENT_ID in (
		select RESIDENT_PERMIT_APPLICATION_DOCUMENT_ID from APP_RESIDENT_PERMIT_APPLICATION_DOCUMENTS with(nolock)  where RESIDENT_PERMIT_APPLICATION_ID = @CHILD_APPLICATION_ID));
	end
	else if (@PERMIT_CAT = 'VISPR')
	begin
	-- Get and Set the Child Application id from visitor visa application --

		set @CHILD_APPLICATION_ID = (select VISITORS_VISA_APPLICATION_ID from APP_VISITORS_VISA_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID)
		
	-- Select all visitor visa application documents --

		select * from APP_VISITORS_VISA_APPLICATION_DOCUMENTS with(nolock)  where VISITORS_VISA_APPLICATION_ID = @CHILD_APPLICATION_ID;
		
	-- select all visitor visa application documents detail --

		select * from APP_VISITORS_VISA_APPLICATION_DOCUMENT_DETAIL with(nolock) where VISITORS_VISA_APPLICATION_DOCUMENTS_ID in (
		select VISITORS_VISA_APPLICATION_DOCUMENTS_ID from APP_VISITORS_VISA_APPLICATION_DOCUMENTS with(nolock)  where VISITORS_VISA_APPLICATION_ID = @CHILD_APPLICATION_ID);
		
	-- select all document file --

		select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in (
		select DOCUMENT_FILE_ID from APP_VISITORS_VISA_APPLICATION_DOCUMENT_DETAIL with(nolock) where VISITORS_VISA_APPLICATION_DOCUMENTS_ID in (
		select VISITORS_VISA_APPLICATION_DOCUMENTS_ID from APP_VISITORS_VISA_APPLICATION_DOCUMENTS with(nolock)  where VISITORS_VISA_APPLICATION_ID = @CHILD_APPLICATION_ID));
	end
END
