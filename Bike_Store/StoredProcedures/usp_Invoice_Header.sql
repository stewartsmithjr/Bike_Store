CREATE OR ALTER PROCEDURE dbo.usp_Invoice_GetHeader
    @SalesOrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        H.SalesOrderID,
        H.SalesOrderNumber,
        H.OrderDate,
        C.FirstName + ' ' + C.LastName AS CustomerName,
        H.SubTotal,
        H.TaxAmt,
        H.Freight,
        H.TotalDue
    FROM SalesLT.SalesOrderHeader H
    INNER JOIN SalesLT.Customer C
        ON H.CustomerID = C.CustomerID
    WHERE H.SalesOrderID = @SalesOrderID;
END;