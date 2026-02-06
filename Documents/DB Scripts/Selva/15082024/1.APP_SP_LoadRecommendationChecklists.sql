
CREATE OR ALTER       PROCEDURE [dbo].[APP_SP_LoadRecommendationChecklists]
(
@work_permit_application_id bigint
)
AS
BEGIN

select DISTINCT DOCUMENT_TYPE_ID, DOCUMENT_TYPE_VALUE, dbo.GetConfigDescriptionValues(DOCUMENT_TYPE_ID, DOCUMENT_TYPE_VALUE) DOCUMENT_TYPE_DESCRIPTION
from APP_WORK_PERMIT_APPLICATION_DOCUMENTS where WORK_PERMIT_APPLICATION_ID = @work_permit_application_id;


END