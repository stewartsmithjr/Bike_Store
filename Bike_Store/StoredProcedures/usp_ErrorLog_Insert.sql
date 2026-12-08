DROP PROCEDURE IF EXISTS dbo.usp_ErrorLog_Insert;
GO

CREATE PROCEDURE dbo.usp_ErrorLog_Insert
    @UserName       SYSNAME,
    @ErrorNumber    INT,
    @ErrorSeverity  INT            = NULL,
    @ErrorState     INT            = NULL,
    @ErrorProcedure NVARCHAR(126)  = NULL,
    @ErrorLine      INT            = NULL,
    @ErrorMessage   NVARCHAR(4000),
    @ErrorLogID     INT            = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT dbo.ErrorLog
        (UserName, ErrorNumber, ErrorSeverity, ErrorState,
         ErrorProcedure, ErrorLine, ErrorMessage)
    VALUES
        (@UserName, @ErrorNumber, @ErrorSeverity, @ErrorState,
         @ErrorProcedure, @ErrorLine, @ErrorMessage);

    SET @ErrorLogID = SCOPE_IDENTITY();
END
GO
