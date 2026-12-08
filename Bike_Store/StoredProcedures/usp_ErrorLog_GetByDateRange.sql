DROP PROCEDURE IF EXISTS dbo.usp_ErrorLog_GetByDateRange;
GO

CREATE PROCEDURE dbo.usp_ErrorLog_GetByDateRange
    @StartTime DATETIME,
    @EndTime   DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ErrorLogID,
        ErrorTime,
        UserName,
        ErrorNumber,
        ErrorSeverity,
        ErrorState,
        ErrorProcedure,
        ErrorLine,
        ErrorMessage
    FROM dbo.ErrorLog
    WHERE ErrorTime >= @StartTime
      AND ErrorTime <  @EndTime
    ORDER BY ErrorTime DESC, ErrorLogID DESC;
END
GO
