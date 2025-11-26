-- Database Setup Script for OriginalDatabase
-- Run this script on localhost\SQLEXPRESS

USE master;
GO

-- Drop database if it exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'OriginalDatabase')
BEGIN
    ALTER DATABASE [OriginalDatabase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [OriginalDatabase];
END
GO

-- Create database
CREATE DATABASE [OriginalDatabase];
GO

USE [OriginalDatabase];
GO

-- Create Customer table
CREATE TABLE [dbo].[Customer] (
    [CustomerId] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(255) NOT NULL,
    [Phone] NVARCHAR(20) NULL,
    [Address] NVARCHAR(500) NULL,
    [City] NVARCHAR(100) NULL,
    [Country] NVARCHAR(100) NULL,
    [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Create Product table
CREATE TABLE [dbo].[Product] (
    [ProductId] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(1000) NULL,
    [SKU] NVARCHAR(50) NOT NULL,
    [UnitPrice] DECIMAL(18,2) NOT NULL,
    [StockQuantity] INT NOT NULL DEFAULT 0,
    [Category] NVARCHAR(100) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1
);
GO

-- Create Order table
CREATE TABLE [dbo].[Order] (
    [OrderId] INT IDENTITY(1,1) PRIMARY KEY,
    [CustomerId] INT NOT NULL,
    [OrderDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [Status] NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    [TotalAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [ShippingAddress] NVARCHAR(500) NULL,
    [Notes] NVARCHAR(1000) NULL,
    CONSTRAINT [FK_Order_Customer] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customer]([CustomerId])
);
GO

-- Create OrderLine table
CREATE TABLE [dbo].[OrderLine] (
    [OrderLineId] INT IDENTITY(1,1) PRIMARY KEY,
    [OrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    [UnitPrice] DECIMAL(18,2) NOT NULL,
    [LineTotal] AS ([Quantity] * [UnitPrice]) PERSISTED,
    CONSTRAINT [FK_OrderLine_Order] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Order]([OrderId]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderLine_Product] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Product]([ProductId])
);
GO

-- Create indexes
CREATE INDEX [IX_Order_CustomerId] ON [dbo].[Order]([CustomerId]);
CREATE INDEX [IX_OrderLine_OrderId] ON [dbo].[OrderLine]([OrderId]);
CREATE INDEX [IX_OrderLine_ProductId] ON [dbo].[OrderLine]([ProductId]);
CREATE INDEX [IX_Product_SKU] ON [dbo].[Product]([SKU]);
GO

-- Insert demo data

-- Customers
INSERT INTO [dbo].[Customer] ([Name], [Email], [Phone], [Address], [City], [Country])
VALUES
    ('Acme Corporation', 'contact@acme.com', '555-0100', '123 Main Street', 'New York', 'USA'),
    ('Global Industries', 'info@globalind.com', '555-0101', '456 Oak Avenue', 'Los Angeles', 'USA'),
    ('Tech Solutions Ltd', 'sales@techsol.co.uk', '020-7946-0958', '78 High Street', 'London', 'UK'),
    ('Nordic Enterprises', 'hello@nordic.se', '+46-8-123-4567', 'Kungsgatan 44', 'Stockholm', 'Sweden'),
    ('Pacific Trading Co', 'orders@pacifictrade.com.au', '+61-2-9876-5432', '200 George Street', 'Sydney', 'Australia'),
    ('Mountain View LLC', 'support@mountainview.com', '555-0102', '789 Pine Road', 'Denver', 'USA'),
    ('Riverside Partners', 'info@riverside.com', '555-0103', '321 River Lane', 'Chicago', 'USA'),
    ('Sunset Distributors', 'contact@sunsetdist.com', '555-0104', '654 Sunset Blvd', 'Miami', 'USA'),
    ('Alpine Goods GmbH', 'verkauf@alpinegoods.de', '+49-89-123-456', 'Marienplatz 15', 'Munich', 'Germany'),
    ('Eastern Trade Corp', 'sales@easterntrade.com', '555-0105', '987 Eastern Parkway', 'Boston', 'USA');
GO

-- Products
INSERT INTO [dbo].[Product] ([Name], [Description], [SKU], [UnitPrice], [StockQuantity], [Category])
VALUES
    ('Widget Pro', 'Professional grade widget for industrial use', 'WDG-PRO-001', 29.99, 150, 'Widgets'),
    ('Widget Basic', 'Entry-level widget for general purposes', 'WDG-BAS-001', 14.99, 300, 'Widgets'),
    ('Gadget Deluxe', 'Premium gadget with advanced features', 'GDG-DLX-001', 89.99, 75, 'Gadgets'),
    ('Gadget Standard', 'Standard gadget for everyday use', 'GDG-STD-001', 49.99, 200, 'Gadgets'),
    ('Component Alpha', 'High-quality component for assembly', 'CMP-ALP-001', 12.50, 500, 'Components'),
    ('Component Beta', 'Secondary component for assembly', 'CMP-BET-001', 8.75, 750, 'Components'),
    ('Tool Kit Basic', 'Essential tools for maintenance', 'TLK-BAS-001', 39.99, 100, 'Tools'),
    ('Tool Kit Advanced', 'Complete toolkit for professionals', 'TLK-ADV-001', 129.99, 50, 'Tools'),
    ('Accessory Pack A', 'Assorted accessories bundle', 'ACC-PKA-001', 24.99, 250, 'Accessories'),
    ('Accessory Pack B', 'Premium accessories bundle', 'ACC-PKB-001', 44.99, 180, 'Accessories'),
    ('Module X1', 'Expandable module for systems', 'MOD-X01-001', 199.99, 30, 'Modules'),
    ('Module X2', 'Advanced expandable module', 'MOD-X02-001', 299.99, 20, 'Modules'),
    ('Connector Standard', 'Universal connector', 'CON-STD-001', 5.99, 1000, 'Connectors'),
    ('Connector Premium', 'High-speed premium connector', 'CON-PRM-001', 11.99, 600, 'Connectors'),
    ('Service Package', 'Annual service and support', 'SVC-PKG-001', 499.99, 999, 'Services');
GO

-- Orders
INSERT INTO [dbo].[Order] ([CustomerId], [OrderDate], [Status], [TotalAmount], [ShippingAddress], [Notes])
VALUES
    (1, '2025-01-15 10:30:00', 'Completed', 299.85, '123 Main Street, New York, USA', 'Rush delivery requested'),
    (2, '2025-01-18 14:45:00', 'Completed', 539.94, '456 Oak Avenue, Los Angeles, USA', NULL),
    (3, '2025-02-01 09:15:00', 'Shipped', 779.91, '78 High Street, London, UK', 'International shipping'),
    (4, '2025-02-10 16:20:00', 'Processing', 1249.95, 'Kungsgatan 44, Stockholm, Sweden', 'Bulk order discount applied'),
    (5, '2025-02-15 11:00:00', 'Pending', 164.94, '200 George Street, Sydney, Australia', NULL),
    (1, '2025-02-20 13:30:00', 'Completed', 89.97, '123 Main Street, New York, USA', 'Repeat customer'),
    (6, '2025-03-01 08:45:00', 'Shipped', 429.95, '789 Pine Road, Denver, USA', NULL),
    (7, '2025-03-05 15:10:00', 'Processing', 649.95, '321 River Lane, Chicago, USA', 'Gift wrapping requested'),
    (8, '2025-03-10 10:00:00', 'Pending', 224.94, '654 Sunset Blvd, Miami, USA', NULL),
    (9, '2025-03-12 12:30:00', 'Completed', 1499.97, 'Marienplatz 15, Munich, Germany', 'European distribution');
GO

-- OrderLines
INSERT INTO [dbo].[OrderLine] ([OrderId], [ProductId], [Quantity], [UnitPrice])
VALUES
    -- Order 1
    (1, 1, 5, 29.99),
    (1, 2, 10, 14.99),
    -- Order 2
    (2, 3, 6, 89.99),
    -- Order 3
    (3, 4, 10, 49.99),
    (3, 5, 20, 12.50),
    (3, 6, 5, 8.75),
    -- Order 4
    (4, 11, 5, 199.99),
    (4, 12, 1, 299.99),
    (4, 9, 2, 24.99),
    -- Order 5
    (5, 2, 11, 14.99),
    -- Order 6
    (6, 1, 3, 29.99),
    -- Order 7
    (7, 7, 3, 39.99),
    (7, 8, 2, 129.99),
    (7, 10, 2, 44.99),
    -- Order 8
    (8, 13, 25, 5.99),
    (8, 14, 15, 11.99),
    (8, 5, 5, 12.50),
    -- Order 9
    (9, 2, 15, 14.99),
    -- Order 10
    (10, 15, 3, 499.99);
GO

PRINT 'Database setup completed successfully!';
GO
