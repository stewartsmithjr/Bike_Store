CREATE OR ALTER PROCEDURE dbo.usp_Customer_Search
	@FirstName NVARCHAR(50) = '',
	@LastName NVARCHAR(50) = '',
	@EmailAddress NVARCHAR(50) = ''
AS
BEGIN
	SET NOCOUNT ON;
	SELECT
		CustomerID, FirstName, LastName, EmailAddress, Phone
	FROM SalesLT.Customer
	WHERE FirstName LIKE '%' + @FirstName + '%'
		AND LastName LIKE '%' + @LastName + '%'
		AND (@EmailAddress = '' OR EmailAddress LIKE '%' + @EmailAddress + '%')
	ORDER BY LastName, FirstName;
END;