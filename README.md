# Bike_Store
Bike Store

A Windows desktop app for running a small bike shop. Staff sign in, manage customers and products, ring up orders, print receipts, and review sales and errors. A team of four built it in C# Windows Forms with a SQL Server database.

Features

• Secure sign-in and user accounts. Passwords are salted and hashed with SHA-256 before they are stored. Staff can create new accounts from the login screen or from the main menu.
• Main menu. Buttons and a menu bar lead to every screen. It also has logout and an About box.
• Customer maintenance. Add, search and update customers. Input is validated, including required fields, email format and complete phone numbers.
• Product maintenance. Add, search and update products, with lookups for product categories and models.
• Shopping cart. Pick a customer, search for products, change quantities and complete the order. 7% sales tax is applied. The order and its line items are saved in a single database transaction, so a failed order never leaves partial data behind.
• Invoice and receipt. This screen opens automatically after an order is completed. It shows each item, the subtotal, tax and total, and prints a receipt that continues onto extra pages for long orders.
• Sales report. Shows every sale in a chosen date range and the total sold. The report can be exported to a text file in the Documents folder.
• Error log. Every error is recorded in the database with the time, user, source and message. If the database can't be reached, the error goes to a backup file on the computer instead. Errors that no screen catches are handled app-wide, so the app shows a message instead of crashing silently. An Error Log screen lets managers filter errors by date and time.

Built with

• C# and Windows Forms on .NET Framework 4.8
• SQL Server Express LocalDB, with the database file included in the repository
• ADO.NET (SqlClient) and stored procedures for sign-in, customers, invoices, sales reports and error logging
• The AdventureWorksLT sample database (SalesLT schema) as the starting data
• Git and GitHub, using feature branches and pull requests merged into dev

Getting started

Requirements

• Windows
• Visual Studio 2022 or later with the .NET desktop development workload. The solution uses the newer .slnx solution format, so use an up-to-date version.
• SQL Server Express LocalDB, which you can add from the Visual Studio Installer

Run it

1. Clone the repository and open Bike_Store.slnx in Visual Studio.
2. Build and run the project. The app connects to the included BikeStore.mdf database on its own, so there is no database setup to do. Run it from Visual Studio: the app finds the database by going two folders up from its build output, which is the project folder.
3. On the login screen, type a username and password, click Create User, then log in.

All stored procedures are already in the included database. Scripts for most of them are in Bike_Store/StoredProcedures for reference.

Project structure

Area	Files
Sign-in and accounts	Login_Form, Login.cs, Create_User, Session.cs
Navigation	Main_Menu
Customers	Customer_Maintenance, Customer.cs
Products	Product_Maintenance, ProductData.cs
Orders	Shopping_Cart, ShoppingCartData.cs
Invoices and receipts	Invoice, InvoiceData.cs
Sales reporting	Sales_Report, SalesReport.cs
Error logging	Error_Log, ErrorLog.cs
Shared input checks	Validation_Helper.cs
Database	BikeStore.mdf, StoredProcedures/

Team and contributions

Yandro Agulla

• Designed the Sales Report and Error Log screens
• Built the error logging system. It saves errors to the database, falls back to a local file when the database is unavailable, and catches unhandled errors across the whole app.
• Built the working Error Log screen with date and time filtering
• Added error handling to the other screens, plus shared helpers for validating date and time ranges

Kyara Crews

• Designed and built the Shopping Cart and Product Maintenance screens, with input validation
• Wrote the product data layer: adding, updating and searching products, plus category and model lookups
• Built order saving, which writes the order and its line items in one transaction and calculates tax
• Connected the shopping cart to the invoice, so completing an order opens its receipt
• Added the stored procedure scripts to the build output, and reviewed and merged pull requests

Joao-Roberto Doering

• Built Customer Maintenance (add, search and update customers) and its stored procedures
• Created Validation_Helper, the shared input checks used across screens
• Built the Invoice and Receipt screen, its order header and line-item stored procedures, and receipt printing that handles multiple pages
• Fixed the LocalDB connection settings, and added the customer and invoice procedures to the shared database

Stewart Smith Jr

• Set up the repository, the Visual Studio solution and the starting database
• Built sign-in and account creation, with salted SHA-256 password hashing and the sign-in stored procedures
• Built the main menu navigation, the menu bar and the logout flow
• Built the sales report logic: the date-range stored procedure, the total sold, and export to a file
• Fixed a LocalDB database connection error
• Merged teammates' feature branches into dev and resolved merge conflicts
