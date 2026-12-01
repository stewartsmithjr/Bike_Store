DROP PROCEDURE IF EXISTS dbo.usp_SalesReport_GetByDateRange;
GO

CREATE PROCEDURE dbo.usp_SalesReport_GetByDateRange
    @startDate DATE,
    @endDate   DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.SalesOrderID,
        h.SalesOrderNumber,
        p.ProductNumber,
        p.Name AS ProductName,
        d.OrderQty,
        h.OrderDate,
        d.LineTotal
    FROM SalesLT.SalesOrderHeader AS h
    INNER JOIN SalesLT.SalesOrderDetail AS d
        ON d.SalesOrderID = h.SalesOrderID
    INNER JOIN SalesLT.Product AS p
        ON p.ProductID = d.ProductID
    WHERE h.OrderDate >= @startDate
      AND h.OrderDate <  DATEADD(DAY, 1, @endDate)
    ORDER BY h.OrderDate, h.SalesOrderID, p.Name;
END
GO

