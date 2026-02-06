
CREATE OR ALTER PROCEDURE [dbo].[APP_INT_SP_GetAllChildsOfEmployer]    
(@EMPLOYER_ID bigint
)    
AS    
BEGIN

	-- Employer Contact --
	select * from APP_EMPLOYER_CONTACTS with(nolock) where EMPLOYER_ID = @EMPLOYER_ID;

	-- Documents -- 
	select * from APP_EMPLOYER_DOCUMENTS with(nolock) where EMPLOYER_ID = @EMPLOYER_ID;

	-- Agentlink -- 
	select * from APP_EMPLOYER_AGENT_LINK with(nolock) where EMPLOYER_ID = @EMPLOYER_ID;

	-- Agent --
	select * from APP_AGENT with(nolock) where AGENT_ID in (select AGENT_ID from APP_EMPLOYER_AGENT_LINK with(nolock) where EMPLOYER_ID = @EMPLOYER_ID);
 
END    
    