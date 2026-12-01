CREATE OR ALTER PROCEDURE dbo.usp_Customer_Insert
    @FirstName NVARCHAR(50), @LastName NVARCHAR(50),
    @EmailAddress NVARCHAR(50), @Phone NVARCHAR(25),
    @PasswordHash VARCHAR(128), @PasswordSalt VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO SalesLT.Customer
    (
        FirstName, LastName,
        EmailAddress, Phone,
        PasswordHash, PasswordSalt
    )
    VALUES
    (
        @FirstName, @LastName,
        NULLIF(@EmailAddress, ''), NULLIF(@Phone, ''),
        @PasswordHash, @PasswordSalt
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CustomerID;
END;