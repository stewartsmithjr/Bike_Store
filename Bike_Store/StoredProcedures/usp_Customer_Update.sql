CREATE OR ALTER PROCEDURE dbo.usp_Customer_Update
    @CustomerID INT,
    @FirstName NVARCHAR(50), @LastName NVARCHAR(50),
    @EmailAddress NVARCHAR(50), @Phone NVARCHAR(25)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE SalesLT.Customer
    SET
        FirstName = @FirstName, LastName = @LastName,
        EmailAddress = NULLIF(@EmailAddress, ''), Phone = NULLIF(@Phone, ''),
        ModifiedDate = GETDATE()
    WHERE CustomerID = @CustomerID;

    SELECT @@ROWCOUNT;
END;