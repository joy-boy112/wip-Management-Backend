-- SQL script to add Category and Quantity columns to Products table
-- Run this in SSMS against your database if you prefer manual update instead of EF Core migration

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Category' AND Object_ID = Object_ID(N'dbo.Products'))
BEGIN
	ALTER TABLE dbo.Products
	ADD Category NVARCHAR(100) NOT NULL CONSTRAINT DF_Products_Category DEFAULT('');
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Quantity' AND Object_ID = Object_ID(N'dbo.Products'))
BEGIN
	ALTER TABLE dbo.Products
	ADD Quantity INT NOT NULL CONSTRAINT DF_Products_Quantity DEFAULT(0);
END

-- Optionally update existing rows with sample categories/quantities
-- UPDATE dbo.Products SET Category = 'Uncategorized', Quantity = 0 WHERE Category = '' OR Category IS NULL;
