CREATE OR ALTER PROCEDURE dbo.usp_Invoice_GetDetails
    @SalesOrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.ProductNumber,
        P.Name AS ProductName,
        D.OrderQty,
        D.UnitPrice,
        D.UnitPriceDiscount,
        D.LineTotal
    FROM SalesLT.SalesOrderDetail D
    INNER JOIN SalesLT.Product P
        ON D.ProductID = P.ProductID
    WHERE D.SalesOrderID = @SalesOrderID
    ORDER BY D.SalesOrderDetailID;
END;