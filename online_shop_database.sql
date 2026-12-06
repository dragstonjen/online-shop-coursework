-- ============================================================================
-- Дисципліна: Технології проектування та адміністрування баз даних та сховищ даних
-- Практична робота № 1.1: Проектування і реалізація реляційних баз даних
-- Варіант № 2: «Онлайн-магазин»
-- Виконав: студент групи ТЦР-31 Драгой Євгеній Іванович
-- СКБД: Microsoft SQL Server 2022 (.\SQLEXPRESS)
-- ============================================================================

USE master;
GO

IF DB_ID(N'OnlineShop_Drahoi_TCR31') IS NOT NULL
BEGIN
    ALTER DATABASE OnlineShop_Drahoi_TCR31 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE OnlineShop_Drahoi_TCR31;
END;
GO

CREATE DATABASE OnlineShop_Drahoi_TCR31;
GO

USE OnlineShop_Drahoi_TCR31;
GO

-- 1. Позначаюча сутність: Категорії товарів (Categories)
CREATE TABLE dbo.Categories (
    CategoryID      INT IDENTITY(1,1) CONSTRAINT PK_Categories PRIMARY KEY,
    CategoryName    NVARCHAR(80)  NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE,
    Slug            VARCHAR(80)   NOT NULL CONSTRAINT UQ_Categories_Slug UNIQUE,
    Description     NVARCHAR(300) NULL
);
GO

-- 2. Позначаюча сутність: Бренди виробників (Brands)
CREATE TABLE dbo.Brands (
    BrandID         INT IDENTITY(1,1) CONSTRAINT PK_Brands PRIMARY KEY,
    BrandName       NVARCHAR(80)  NOT NULL CONSTRAINT UQ_Brands_Name UNIQUE,
    Country         NVARCHAR(60)  NOT NULL,
    Website         VARCHAR(150)  NULL
);
GO

-- 3. Стрижнева сутність: Клієнти онлайн-магазину (Customers)
CREATE TABLE dbo.Customers (
    CustomerID      INT IDENTITY(1,1) CONSTRAINT PK_Customers PRIMARY KEY,
    FullName        NVARCHAR(100) NOT NULL,
    Email           VARCHAR(120)  NOT NULL CONSTRAINT UQ_Customers_Email UNIQUE
                    CONSTRAINT CK_Customers_Email CHECK (Email LIKE '%_@_%._%'),
    Phone           VARCHAR(20)   NOT NULL CONSTRAINT UQ_Customers_Phone UNIQUE
                    CONSTRAINT CK_Customers_Phone CHECK (Phone LIKE '+380[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    City            NVARCHAR(60)  NOT NULL,
    RegisteredAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Customers_RegisteredAt DEFAULT (SYSDATETIME())
);
GO

-- 4. Стрижнева сутність: Товари каталогу (Products)
CREATE TABLE dbo.Products (
    ProductID       INT IDENTITY(1,1) CONSTRAINT PK_Products PRIMARY KEY,
    SKU             VARCHAR(30)   NOT NULL CONSTRAINT UQ_Products_SKU UNIQUE,
    ProductName     NVARCHAR(150) NOT NULL,
    CategoryID      INT           NOT NULL CONSTRAINT FK_Products_Categories
                    FOREIGN KEY REFERENCES dbo.Categories(CategoryID),
    BrandID         INT           NULL CONSTRAINT FK_Products_Brands
                    FOREIGN KEY REFERENCES dbo.Brands(BrandID) ON DELETE SET NULL,
    UnitPrice       DECIMAL(10,2) NOT NULL CONSTRAINT CK_Products_UnitPrice CHECK (UnitPrice > 0),
    StockQuantity   INT           NOT NULL CONSTRAINT DF_Products_Stock DEFAULT (0)
                    CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    WarrantyMonths  INT           NOT NULL CONSTRAINT DF_Products_Warranty DEFAULT (12)
                    CONSTRAINT CK_Products_Warranty CHECK (WarrantyMonths BETWEEN 0 AND 60),
    IsActive        BIT           NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1),
    CONSTRAINT UQ_Products_Brand_Name UNIQUE (BrandID, ProductName)
);
GO

-- 5. Характеристична сутність: Технічні характеристики товарів (ProductSpecs)
CREATE TABLE dbo.ProductSpecs (
    SpecID          INT IDENTITY(1,1) CONSTRAINT PK_ProductSpecs PRIMARY KEY,
    ProductID       INT           NOT NULL CONSTRAINT FK_ProductSpecs_Products
                    FOREIGN KEY REFERENCES dbo.Products(ProductID) ON DELETE CASCADE,
    SpecName        NVARCHAR(80)  NOT NULL,
    SpecValue       NVARCHAR(200) NOT NULL,
    CONSTRAINT UQ_ProductSpecs_Product_Name UNIQUE (ProductID, SpecName)
);
GO

-- 6. Стрижнева/асоціативна сутність: Замовлення клієнтів (Orders)
CREATE TABLE dbo.Orders (
    OrderID         INT IDENTITY(1,1) CONSTRAINT PK_Orders PRIMARY KEY,
    OrderNumber     VARCHAR(25)   NOT NULL CONSTRAINT UQ_Orders_OrderNumber UNIQUE,
    CustomerID      INT           NOT NULL CONSTRAINT FK_Orders_Customers
                    FOREIGN KEY REFERENCES dbo.Customers(CustomerID),
    OrderDate       DATETIME2(0)  NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT (SYSDATETIME()),
    Status          NVARCHAR(20)  NOT NULL CONSTRAINT DF_Orders_Status DEFAULT (N'Нове')
                    CONSTRAINT CK_Orders_Status CHECK (Status IN (N'Нове', N'Оплачено', N'Відправлено', N'Виконано', N'Скасовано')),
    PaymentMethod   NVARCHAR(25)  NOT NULL
                    CONSTRAINT CK_Orders_Payment CHECK (PaymentMethod IN (N'Картка', N'Післяплата', N'Безготівковий')),
    DeliveryAddress NVARCHAR(200) NOT NULL,
    TotalAmount     DECIMAL(12,2) NOT NULL CONSTRAINT DF_Orders_Total DEFAULT (0)
                    CONSTRAINT CK_Orders_Total CHECK (TotalAmount >= 0)
);
GO

-- 7. Асоціативна сутність: Позиції замовлення (OrderItems)
CREATE TABLE dbo.OrderItems (
    OrderItemID     INT IDENTITY(1,1) CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderID         INT           NOT NULL CONSTRAINT FK_OrderItems_Orders
                    FOREIGN KEY REFERENCES dbo.Orders(OrderID) ON DELETE CASCADE,
    ProductID       INT           NOT NULL CONSTRAINT FK_OrderItems_Products
                    FOREIGN KEY REFERENCES dbo.Products(ProductID),
    Quantity        INT           NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    UnitPrice       DECIMAL(10,2) NOT NULL CONSTRAINT CK_OrderItems_UnitPrice CHECK (UnitPrice > 0),
    DiscountPercent DECIMAL(5,2)  NOT NULL CONSTRAINT DF_OrderItems_Discount DEFAULT (0)
                    CONSTRAINT CK_OrderItems_Discount CHECK (DiscountPercent BETWEEN 0 AND 70),
    CONSTRAINT UQ_OrderItems_Order_Product UNIQUE (OrderID, ProductID)
);
GO

-- 8. Асоціативна/характеристична сутність: Відгуки та оцінки товарів (Reviews)
CREATE TABLE dbo.Reviews (
    ReviewID        INT IDENTITY(1,1) CONSTRAINT PK_Reviews PRIMARY KEY,
    ProductID       INT           NOT NULL CONSTRAINT FK_Reviews_Products
                    FOREIGN KEY REFERENCES dbo.Products(ProductID) ON DELETE CASCADE,
    CustomerID      INT           NULL CONSTRAINT FK_Reviews_Customers
                    FOREIGN KEY REFERENCES dbo.Customers(CustomerID) ON DELETE SET NULL,
    Rating          TINYINT       NOT NULL CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5),
    Comment         NVARCHAR(500) NULL,
    CreatedAt       DATETIME2(0)  NOT NULL CONSTRAINT DF_Reviews_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_Reviews_Product_Customer UNIQUE (ProductID, CustomerID)
);
GO

-- Індекси зовнішніх ключів для пришвидшення з'єднань
CREATE NONCLUSTERED INDEX IX_Products_CategoryID ON dbo.Products(CategoryID);
CREATE NONCLUSTERED INDEX IX_Products_BrandID    ON dbo.Products(BrandID);
CREATE NONCLUSTERED INDEX IX_Orders_CustomerID   ON dbo.Orders(CustomerID);
CREATE NONCLUSTERED INDEX IX_OrderItems_ProductID ON dbo.OrderItems(ProductID);
GO

-- ============================================================================
-- НАПОВНЕННЯ БАЗИ ДАНИХ ТЕСТОВИМИ ДАНИМИ (DML INSERT)
-- ============================================================================

INSERT INTO dbo.Categories (CategoryName, Slug, Description) VALUES
(N'Ноутбуки',            'laptops',     N'Ультрабуки, робочі станції та ігрові ноутбуки'),
(N'Смартфони',           'smartphones', N'Мобільні телефони та флагманські смартфони'),
(N'Планшети',            'tablets',     N'Графічні та мультимедійні планшети'),
(N'Аудіотехніка',        'audio',       N'Бездротові навушники, гарнітури та акустика'),
(N'Комп''ютерна периферія', 'peripherals', N'Механічні клавіатури, миші та монітори'),
(N'Мережеве обладнання', 'networking',  N'Маршрутизатори Wi-Fi 6/7 та комутатори');

INSERT INTO dbo.Brands (BrandName, Country, Website) VALUES
(N'Apple',    N'США',             'https://www.apple.com'),
(N'Samsung',  N'Південна Корея',  'https://www.samsung.com'),
(N'ASUS',     N'Тайвань',         'https://www.asus.com'),
(N'Lenovo',   N'Китай',           'https://www.lenovo.com'),
(N'Logitech', N'Швейцарія',       'https://www.logitech.com'),
(N'Sony',     N'Японія',          'https://www.sony.com');

INSERT INTO dbo.Customers (FullName, Email, Phone, City, RegisteredAt) VALUES
(N'Коваленко Олександр Петрович', 'o.kovalenko@ukr.net',    '+380671234501', N'Київ',    '2026-02-10 10:15:00'),
(N'Мельник Ірина Сергіївна',      'i.melnyk@gmail.com',     '+380502345602', N'Львів',   '2026-03-05 14:30:00'),
(N'Шевченко Дмитро Андрійович',   'd.shevchenko@ukr.net',   '+380633456703', N'Дніпро',  '2026-04-12 09:45:00'),
(N'Бондаренко Наталія Ігорівна',  'n.bondarenko@gmail.com', '+380974567804', N'Одеса',   '2026-05-19 16:20:00'),
(N'Ткаченко Максим Вікторович',   'm.tkachenko@outlook.com','+380955678905', N'Харків',  '2026-06-25 11:10:00'),
(N'Кравчук Софія Романівна',      's.kravchuk@gmail.com',   '+380936789006', N'Вінниця', '2026-08-14 18:05:00'),
(N'Драгой Євгеній Іванович',      'st9260378@stud.duikt.edu.ua', '+380687890107', N'Київ', '2026-09-01 12:00:00');

INSERT INTO dbo.Products (SKU, ProductName, CategoryID, BrandID, UnitPrice, StockQuantity, WarrantyMonths) VALUES
('LAP-ASU-001', N'ASUS Zenbook 14 OLED UX3405',       1, 3, 48999.00, 14, 24),
('LAP-LEN-002', N'Lenovo Legion Slim 5 16IRH8',       1, 4, 56499.00,  9, 24),
('LAP-APP-003', N'Apple MacBook Air 13 M3 16/512',    1, 1, 61999.00, 11, 12),
('PHN-SAM-004', N'Samsung Galaxy S24 Ultra 12/256',   2, 2, 52999.00, 18, 12),
('PHN-APP-005', N'Apple iPhone 16 Pro 256GB',         2, 1, 57999.00, 15, 12),
('TAB-SAM-006', N'Samsung Galaxy Tab S9 11 Wi-Fi',    3, 2, 34999.00, 10, 12),
('AUD-SON-007', N'Sony WH-1000XM5 Black',             4, 6, 14999.00, 25, 12),
('AUD-APP-008', N'Apple AirPods Pro 2 USB-C',         4, 1, 10499.00, 32, 12),
('PER-LOG-009', N'Logitech MX Master 3S Graphite',    5, 5,  4599.00, 40, 24),
('PER-LOG-010', N'Logitech MX Keys S Wireless',       5, 5,  5199.00, 28, 24),
('NET-ASU-011', N'ASUS RT-AX86U Pro Wi-Fi 6 Router',  6, 3,  9299.00, 16, 36);

INSERT INTO dbo.ProductSpecs (ProductID, SpecName, SpecValue) VALUES
(1, N'Процесор',         N'Intel Core Ultra 7 155H (16 ядер)'),
(1, N'Оперативна пам''ять', N'16 ГБ LPDDR5X'),
(1, N'Дисплей',          N'14" 2.8K (2880x1800) OLED 120 Гц'),
(2, N'Відеокарта',       N'NVIDIA GeForce RTX 4060 8 ГБ'),
(4, N'Дисплей',          N'6.8" Dynamic AMOLED 2X 120 Гц'),
(4, N'Акумулятор',       N'5000 мА·год, швидка зарядка 45 Вт'),
(7, N'Шумозаглушення',   N'Активне ANC (процесор QN1 + V1)'),
(9, N'Сенсор',           N'Darkfield 8000 DPI, тихі кліки'),
(11, N'Стандарт Wi-Fi',  N'IEEE 802.11ax (Wi-Fi 6), AX5700');

INSERT INTO dbo.Orders (OrderNumber, CustomerID, OrderDate, Status, PaymentMethod, DeliveryAddress, TotalAmount) VALUES
('ORD-2026-0001', 1, '2026-09-10 11:20:00', N'Виконано',    N'Картка',        N'м. Київ, вул. Хрещатик, 22, НП №15',     53598.00),
('ORD-2026-0002', 2, '2026-09-15 15:40:00', N'Виконано',    N'Безготівковий', N'м. Львів, просп. Свободи, 10, НП №4',    61999.00),
('ORD-2026-0003', 3, '2026-10-02 09:15:00', N'Відправлено', N'Післяплата',    N'м. Дніпро, просп. Яворницького, 55',     67998.00),
('ORD-2026-0004', 4, '2026-10-18 17:50:00', N'Оплачено',    N'Картка',        N'м. Одеса, вул. Дерибасівська, 14',       19097.00),
('ORD-2026-0005', 7, '2026-11-05 13:10:00', N'Виконано',    N'Картка',        N'м. Київ, вул. Солом''янська, 7, НП №88', 66297.00),
('ORD-2026-0006', 5, '2026-11-20 10:05:00', N'Нове',        N'Картка',        N'м. Харків, вул. Сумська, 39, НП №12',    34999.00);

INSERT INTO dbo.OrderItems (OrderID, ProductID, Quantity, UnitPrice, DiscountPercent) VALUES
(1,  1, 1, 48999.00, 0.00),
(1,  9, 1,  4599.00, 0.00),
(2,  3, 1, 61999.00, 0.00),
(3,  4, 1, 52999.00, 0.00),
(3,  7, 1, 14999.00, 0.00),
(4, 11, 1,  9299.00, 0.00),
(4,  9, 1,  4599.00, 0.00),
(4, 10, 1,  5199.00, 0.00),
(5,  2, 1, 56499.00, 0.00),
(5,  9, 1,  4599.00, 0.00),
(5, 10, 1,  5199.00, 0.00),
(6,  6, 1, 34999.00, 0.00);

INSERT INTO dbo.Reviews (ProductID, CustomerID, Rating, Comment, CreatedAt) VALUES
(1, 1, 5, N'Чудовий OLED-екран і автономність понад 11 годин роботи.', '2026-09-18 19:00:00'),
(3, 2, 5, N'Безшумний, легкий і надзвичайно швидкий у компіляції проєктів.', '2026-09-22 12:30:00'),
(4, 3, 5, N'Камера з 5х оптичним зумом та стилус S-Pen працюють бездоганно.', '2026-10-10 20:15:00'),
(7, 3, 4, N'Найкраще шумозаглушення, проте кейс міг би бути компактнішим.', '2026-10-11 08:40:00'),
(2, 7, 5, N'Потужний ноутбук для розробки ПЗ, Docker та віртуальних машин.', '2026-11-12 16:45:00'),
(9, 7, 5, N'Ідеальна ергономіка та магнітне колесо прокрутки MagSpeed.', '2026-11-12 16:50:00');
GO

-- ============================================================================
-- КОНТРОЛЬНІ ЗАПИТИ ПЕРЕВІРКИ СТВОРЕНОЇ БАЗИ ДАНИХ
-- ============================================================================

-- Перевірка кількості записів у кожній таблиці
SELECT 'Categories' AS TableName, COUNT(*) AS RowsCount FROM dbo.Categories
UNION ALL SELECT 'Brands',       COUNT(*) FROM dbo.Brands
UNION ALL SELECT 'Customers',    COUNT(*) FROM dbo.Customers
UNION ALL SELECT 'Products',     COUNT(*) FROM dbo.Products
UNION ALL SELECT 'ProductSpecs', COUNT(*) FROM dbo.ProductSpecs
UNION ALL SELECT 'Orders',       COUNT(*) FROM dbo.Orders
UNION ALL SELECT 'OrderItems',   COUNT(*) FROM dbo.OrderItems
UNION ALL SELECT 'Reviews',      COUNT(*) FROM dbo.Reviews;

-- Перевірка вітрини товарів з категоріями, брендами та середнім рейтингом
SELECT
    p.ProductID,
    p.SKU,
    p.ProductName,
    c.CategoryName,
    b.BrandName,
    p.UnitPrice,
    p.StockQuantity,
    CAST(AVG(CAST(r.Rating AS DECIMAL(4,2))) AS DECIMAL(4,2)) AS AvgRating
FROM dbo.Products p
INNER JOIN dbo.Categories c ON p.CategoryID = c.CategoryID
LEFT JOIN dbo.Brands b      ON p.BrandID = b.BrandID
LEFT JOIN dbo.Reviews r     ON p.ProductID = r.ProductID
GROUP BY p.ProductID, p.SKU, p.ProductName, c.CategoryName, b.BrandName, p.UnitPrice, p.StockQuantity
ORDER BY p.ProductID;

-- Перевірка замовлень клієнтів з деталізацією кількості позицій
SELECT
    o.OrderNumber,
    cu.FullName AS CustomerName,
    cu.City,
    o.OrderDate,
    o.Status,
    COUNT(oi.OrderItemID) AS DistinctItems,
    SUM(oi.Quantity * oi.UnitPrice) AS CalculatedTotal
FROM dbo.Orders o
INNER JOIN dbo.Customers cu  ON o.CustomerID = cu.CustomerID
INNER JOIN dbo.OrderItems oi ON o.OrderID = oi.OrderID
GROUP BY o.OrderNumber, cu.FullName, cu.City, o.OrderDate, o.Status
ORDER BY o.OrderDate;
GO
