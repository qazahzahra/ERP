USE WholesaleRetailERP;

/* =========================================================
   SAFE DROP ORDER
========================================================= */

IF OBJECT_ID('dbo.CustomerPayments', 'U') IS NOT NULL DROP TABLE dbo.CustomerPayments;
IF OBJECT_ID('dbo.VendorPayments', 'U') IS NOT NULL DROP TABLE dbo.VendorPayments;
IF OBJECT_ID('dbo.SaleItems', 'U') IS NOT NULL DROP TABLE dbo.SaleItems;
IF OBJECT_ID('dbo.PurchaseItems', 'U') IS NOT NULL DROP TABLE dbo.PurchaseItems;
IF OBJECT_ID('dbo.StockMovements', 'U') IS NOT NULL DROP TABLE dbo.StockMovements;
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL DROP TABLE dbo.Sales;
IF OBJECT_ID('dbo.Purchases', 'U') IS NOT NULL DROP TABLE dbo.Purchases;
IF OBJECT_ID('dbo.Products', 'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID('dbo.Categories', 'U') IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID('dbo.Customers', 'U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID('dbo.Vendors', 'U') IS NOT NULL DROP TABLE dbo.Vendors;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;

/* =========================================================
   USERS TABLE
========================================================= */

CREATE TABLE Users
(
    UserID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL
);

/* =========================================================
   CATEGORIES TABLE
========================================================= */

CREATE TABLE Categories
(
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

/* =========================================================
   PRODUCTS TABLE
========================================================= */

CREATE TABLE Products
(
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    ProductName NVARCHAR(150) NOT NULL,
    CategoryID INT NOT NULL,
    Barcode NVARCHAR(100),
    StockQuantity INT NOT NULL DEFAULT 0,
    Unit NVARCHAR(20) DEFAULT 'PCS',
    ProductDescription NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

/* =========================================================
   CUSTOMERS TABLE
========================================================= */

CREATE TABLE Customers
(
    CustomerID INT PRIMARY KEY IDENTITY(1,1),
    CustomerName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(250),
    CreatedDate DATETIME DEFAULT GETDATE()
);

/* =========================================================
   VENDORS TABLE
========================================================= */

CREATE TABLE Vendors
(
    VendorID INT PRIMARY KEY IDENTITY(1,1),
    VendorName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(250),
    CreatedDate DATETIME DEFAULT GETDATE()
);

/* =========================================================
   SALES TABLE
========================================================= */

CREATE TABLE Sales
(
    SaleID INT PRIMARY KEY IDENTITY(1,1),
    InvoiceNo NVARCHAR(50) UNIQUE NOT NULL,
    CustomerID INT NOT NULL,
    SaleDate DATETIME DEFAULT GETDATE(),
    SubTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    GrandTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    RemainingAmount AS (GrandTotal - PaidAmount),
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending',
    UserID INT NOT NULL,
    Notes NVARCHAR(500),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

/* =========================================================
   SALE ITEMS TABLE
========================================================= */

CREATE TABLE SaleItems
(
    SaleItemID INT PRIMARY KEY IDENTITY(1,1),
    SaleID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (SaleID) REFERENCES Sales(SaleID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

/* =========================================================
   PURCHASES TABLE
========================================================= */

CREATE TABLE Purchases
(
    PurchaseID INT PRIMARY KEY IDENTITY(1,1),
    PurchaseInvoiceNo NVARCHAR(50) UNIQUE NOT NULL,
    VendorID INT NOT NULL,
    PurchaseDate DATETIME DEFAULT GETDATE(),
    SubTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    GrandTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    RemainingAmount AS (GrandTotal - PaidAmount),
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending',
    UserID INT NOT NULL,
    Notes NVARCHAR(500),
    FOREIGN KEY (VendorID) REFERENCES Vendors(VendorID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

/* =========================================================
   PURCHASE ITEMS TABLE
========================================================= */

CREATE TABLE PurchaseItems
(
    PurchaseItemID INT PRIMARY KEY IDENTITY(1,1),
    PurchaseID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitCost DECIMAL(18,2) NOT NULL,
    TotalCost DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (PurchaseID) REFERENCES Purchases(PurchaseID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

/* =========================================================
   CUSTOMER PAYMENTS TABLE
========================================================= */

CREATE TABLE CustomerPayments
(
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    CustomerID INT NOT NULL,
    SaleID INT NULL,
    PaymentDate DATETIME DEFAULT GETDATE(),
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(50),
    Notes NVARCHAR(250),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (SaleID) REFERENCES Sales(SaleID)
);

/* =========================================================
   VENDOR PAYMENTS TABLE
========================================================= */

CREATE TABLE VendorPayments
(
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    VendorID INT NOT NULL,
    PurchaseID INT NULL,
    PaymentDate DATETIME DEFAULT GETDATE(),
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(50),
    Notes NVARCHAR(250),
    FOREIGN KEY (VendorID) REFERENCES Vendors(VendorID),
    FOREIGN KEY (PurchaseID) REFERENCES Purchases(PurchaseID)
);

/* =========================================================
   STOCK MOVEMENT TABLE
========================================================= */

CREATE TABLE StockMovements
(
    MovementID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT NOT NULL,
    MovementType NVARCHAR(20) NOT NULL,
    Quantity INT NOT NULL,
    MovementDate DATETIME DEFAULT GETDATE(),
    ReferenceID INT NULL,
    Notes NVARCHAR(250),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

/* =========================================================
   INSERT DEFAULT ADMIN USER
========================================================= */

INSERT INTO Users (FullName, Username, Password, Role)
VALUES ('Bilal Admin', 'admin', '123', 'Admin');

/* =========================================================
   INSERT SAMPLE CATEGORIES
========================================================= */

INSERT INTO Categories (CategoryName)
VALUES
('Electronics'),
('Accessories'),
('Computer Parts'),
('Networking'),
('Mobile Accessories');

/* =========================================================
   INSERT SAMPLE CUSTOMER
========================================================= */

INSERT INTO Customers (CustomerName, Phone, Address)
VALUES ('Walk-in Customer', '0000000000', 'Default Customer');

/* =========================================================
   INSERT SAMPLE VENDOR
========================================================= */

INSERT INTO Vendors (VendorName, Phone, Address)
VALUES ('Default Vendor', '0000000000', 'Lahore');
