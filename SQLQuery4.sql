create database Uchet______weddingdresses
go
use Uchet______weddingdresses
go

create table Provider_d(
   ID_provider smallint check (ID_provider >= 10 and ID_provider < 100) primary key,
   provider_name varchar(30) not null,
   adress varchar(50) unique not null,
   telephone_number char(9) not null,
   current_account char(30) unique not null
);

create table Buyer(
   ID_buyer smallint primary key,
   buyer_name varchar(30) not null,
   adress_buyer varchar(50) not null,
   buyer_telephone_number char(9) unique not null,
   buyer_current_account char(30) unique not null
);

create table Manufacturer (
   ID_Manufacturer smallint check (ID_Manufacturer >= 10 and ID_Manufacturer < 100) primary key,
   Manufacturer varchar(30) unique not null
);

create table Dress_Material (
   ID_Material smallint check (ID_Material >= 10 and ID_Material < 100) primary key,
   Material varchar(50) unique not null
);

create table Type_of_dress (
   ID_Type_of_dress smallint check (ID_Type_of_dress >= 10 and ID_Type_of_dress < 100) primary key,
   Type_dress varchar(50) unique not null
);

create table Dress
(
   ID_dress smallint primary key,
   Name_dress varchar(50) not null,
   Price_dress decimal(10,2) check(Price_dress>=0) not null,
   ID_type_dress smallint foreign key references Type_of_dress(ID_Type_of_dress) not null,
   Date_of_manufactured date not null,
   ID_Material smallint foreign key references Dress_Material(ID_Material) not null,
   ID_Manufacturer smallint foreign key references Manufacturer(ID_Manufacturer) not null,
   Color_dress varchar(20) not null
);

create table Order_c (
   ID_order smallint primary key,
   ID_type_dress smallint foreign key references Type_of_dress(ID_Type_of_dress) not null,
   ID_buyer smallint foreign key references Buyer(ID_buyer) not null,
   Date_order date not null,
   Status_order varchar(30) check (Status_order in ('Arrived', 'On the road', 'In stock')) not null
);

create table Delivery_document (
   ID_document char(10) primary key,
   Delivery_date date not null,
   ID_dress smallint foreign key references Dress(ID_dress) not null,
   product_amount smallint check (product_amount > 0) not null,
   ID_provider smallint foreign key references Provider_d(ID_provider) not null
);

create table Accounting_journal (
   ID_dress smallint foreign key references Dress(ID_dress) not null,
   month_number tinyint check (month_number > 0 and month_number <= 12) not null,
   remainings smallint check (remainings >= 0) not null
);

create table Receipt (
   ID_number char(10) primary key,
   receipt_data date not null,
   receipt_time time not null,
   ID_dress smallint foreign key references Dress(ID_dress) not null,
   receipt_product_amount smallint check (receipt_product_amount > 0) not null,
   register_number tinyint check (register_number > 0) not null
);

insert into Provider_d (ID_provider, provider_name, adress, telephone_number, current_account) values
(10, 'Precious Stones', 'London Ruby St', '444567891', 'precious@email.com'),
(11, 'Global Gems', 'Toronto Emerald ', '333678902', 'global@email.com'),
(12, 'Elite Jewels', 'Sydney ar', '222789013', 'elite@email.com'),
(13, 'Luxury Gemcraft', 'Berlin Amethyst', '111890124', 'luxury@email.com'),
(14, 'Exquisite Stones', 'Paris Topaz St', '999901235', 'exquisite@email.com'),
(15, 'Opal Oasis', 'Rome Opal St', '888012346', 'opal@email.com'),
(16, 'Pearl Paradise', 'Barcelona Pearl St', '777123457', 'pearl@email.com'),
(17, 'Jade Jewels', 'Tokyo Jade St', '666234568', 'jade@email.com'),
(18, 'Crystal Clear', 'New York Diamond St', '555678901', 'crystal@email.com'),
(19, 'Sunset Jewels', 'Los Angeles Ruby Ave', '444789012', 'sunset@email.com');

insert into Buyer (ID_buyer, buyer_name, adress_buyer, buyer_telephone_number, buyer_current_account) values
(1, 'John Doe', 'New York Broadway St', '123456789', 'john.doe@email.com'),
(2, 'Jane Williams', 'London Oxford St', '987654321', 'jane.w@email.com'),
(3, 'Alex Johnson', 'Toronto Queen St', '345678901', 'alex.j@email.com'),
(4, 'Emily Brown', 'Sydney George St', '789012345', 'emily.b@email.com'),
(5, 'Michael Lee', 'Berlin Alexanderplatz', '234567890', 'michael.l@email.com'),
(6, 'Sophia Thomas', 'Paris Champs-Élysées', '890123456', 'sophia.t@email.com'),
(7, 'William Jones', 'Rome Via del Corso', '456789012', 'william.j@email.com'),
(8, 'Olivia Harris', 'Barcelona La Rambla', '012345678', 'olivia.d@email.com'),
(9, 'Liam Martinez', 'Tokyo Shibuya', '567890123', 'liam.m@email.com'),
(10, 'Emma Garcia', 'Mexico City Reforma', '678901234', 'emma.g@email.com');

insert into Manufacturer (ID_Manufacturer, Manufacturer) values
(10, 'Shining Star Corp.'),
(11, 'Aurora Gemstones Ltd.'),
(12, 'Luminous Crystals Inc.'),
(13, 'Radiant Jewel Crafts'),
(14, 'Golden Horizon Exports'),
(15, 'Stellar Stones Co.'),
(16, 'Brilliance Gemworks'),
(17, 'Glittering Treasure Supplies'),
(18, 'Diamond Dreams Ltd.'),
(19, 'Ethereal Gems');

insert into Dress_Material (ID_Material, Material) values
(10, 'Silk'),
(11, 'Satin'),
(12, 'Tulle'),
(13, 'Lace'),
(14, 'Organza'),
(15, 'Chiffon'),
(16, 'Crepe'),
(17, 'Mikado'),
(18, 'Velvet'),
(19, 'Taffeta');

insert into Type_of_dress (ID_Type_of_dress, Type_dress) values
(10, 'A-Line'),
(11, 'Ball Gown'),
(12, 'Mermaid'),
(13, 'Sheath'),
(14, 'Trumpet'),
(15, 'Tea-Length'),
(16, 'Empire Waist'),
(17, 'Fit and Flare'),
(18, 'Slip Dress'),
(19, 'Column');

insert into Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) values
(1, 'Graceful Elegance', 1500.00, 10, '2024-01-15', 10, 10, 'White'),
(2, 'Fairy Tale Princess', 2000.00, 11, '2023-11-01', 11, 11, 'Ivory'),
(3, 'Romantic Mermaid', 1800.00, 12, '2024-02-10', 12, 12, 'Champagne'),
(4, 'Modern Chic', 1300.00, 13, '2023-12-25', 13, 13, 'Blush'),
(5, 'Vintage Classic', 1700.00, 14, '2024-03-05', 14, 14, 'Cream'),
(6, 'Ethereal Dream', 2100.00, 15, '2023-10-15', 15, 15, 'White'),
(7, 'Royal Majesty', 2500.00, 16, '2024-04-20', 16, 16, 'Ivory'),
(8, 'Bohemian Beauty', 1400.00, 17, '2023-09-30', 17, 17, 'Off-White'),
(9, 'Minimalist Glam', 1200.00, 18, '2024-05-10', 18, 18, 'White'),
(10, 'Timeless Grace', 1900.00, 19, '2023-08-20', 19, 19, 'Pearl White');

insert into Order_c (ID_order, ID_type_dress, ID_buyer, Date_order, Status_order) values
(1, 10, 1, '2024-01-15', 'On the road'),
(2, 11, 2, '2024-01-20', 'Arrived'),
(3, 12, 3, '2024-02-05', 'On the road'),
(4, 13, 4, '2024-02-10', 'In stock'),
(5, 14, 5, '2024-02-15', 'Arrived'),
(6, 15, 6, '2024-02-20', 'On the road'),
(7, 16, 7, '2024-03-01', 'In stock'),
(8, 17, 8, '2024-03-05', 'Arrived'),
(9, 18, 9, '2024-03-10', 'On the road'),
(10, 19, 10, '2024-03-15', 'In stock');

insert into Delivery_document (ID_document, Delivery_date, ID_dress, product_amount, ID_provider) values
('D001', '2024-01-10', 1, 5, 10),
('D002', '2024-01-15', 2, 10, 11),
('D003', '2024-02-05', 3, 8, 12),
('D004', '2024-02-15', 4, 6, 13),
('D005', '2024-02-20', 5, 4, 14),
('D006', '2024-03-01', 1, 7, 10),
('D007', '2024-03-05', 2, 9, 11),
('D008', '2024-03-10', 3, 12, 12),
('D009', '2024-03-15', 4, 15, 13),
('D010', '2024-03-20', 5, 3, 14);

insert into Accounting_journal (ID_dress, month_number, remainings) values
(1, 1, 20),
(2, 1, 15),
(3, 1, 10),
(4, 2, 25),
(5, 2, 18),
(1, 3, 30),
(2, 3, 22),
(3, 3, 12),
(4, 4, 20),
(5, 4, 15);

insert into Receipt (ID_number, receipt_data, receipt_time, ID_dress, receipt_product_amount, register_number) values
('R001', '2024-01-15', '10:30:00', 1, 5, 1),
('R002', '2024-01-20', '14:45:00', 2, 10, 2),
('R003', '2024-02-05', '09:00:00', 3, 8, 3),
('R004', '2024-02-15', '11:00:00', 4, 6, 4),
('R005', '2024-02-20', '16:00:00', 5, 4, 5),
('R006', '2024-03-01', '09:15:00', 1, 7, 1),
('R007', '2024-03-05', '13:00:00', 2, 9, 2),
('R008', '2024-03-10', '15:30:00', 3, 12, 3),
('R009', '2024-03-15', '10:45:00', 4, 15, 4),
('R010', '2024-03-20', '08:20:00', 5, 3, 5);
go

-- Индекс для ускорения поиска платьев по материалу
CREATE INDEX idx_dress_material ON Dress(ID_Material);

-- Индекс для быстрого поиска платьев по типу
CREATE INDEX idx_dress_type ON Dress(ID_Type_of_dress);

-- Индекс для ускорения поиска платьев по производителю
CREATE INDEX idx_dress_manufacturer ON Dress(ID_Manufacturer);

-- Индекс для поиска заказов по типу платья
CREATE INDEX idx_order_type ON Order_c(ID_Type_of_dress);

-- Индекс для поиска заказов по покупателю
CREATE INDEX idx_order_buyer ON Order_c(ID_buyer);

-- Индекс для ускорения поиска документов доставки по платью
CREATE INDEX idx_delivery_dress ON Delivery_document(ID_dress);

-- Индекс для поиска документов доставки по поставщику
CREATE INDEX idx_delivery_provider ON Delivery_document(ID_provider);

-- Индекс для ускорения поиска записей учета по платью
CREATE INDEX idx_accounting_dress ON Accounting_journal(ID_dress);

-- Индекс для ускорения поиска чеков по платью
CREATE INDEX idx_receipt_dress ON Receipt(ID_dress);

-- Индекс для поиска чеков по номеру кассы
CREATE INDEX idx_receipt_register ON Receipt(register_number);


-- ========================
-- ПРЕДСТАВЛЕНИЯ (VIEW)
-- ========================

-- 1. Все заказы с информацией о покупателе
CREATE VIEW OrdersWithBuyers AS
SELECT O.ID_order, O.Date_order, O.Status_order, B.buyer_name, B.adress_buyer
FROM Order_c O
RIGHT JOIN Buyer B ON O.ID_buyer = B.ID_buyer;

-- 2. Покупатели и их заказы (включая тех, у кого заказов нет)
CREATE VIEW BuyersAndOrders AS
SELECT 
    B.buyer_name, 
    O.ID_order, 
    O.Date_order, 
    O.Status_order
FROM Buyer B
FULL OUTER JOIN Order_c O ON B.ID_buyer = O.ID_buyer;

-- 3. Платья, которые ещё не были куплены
CREATE VIEW UnsoldDresses AS
SELECT 
    D.Name_dress, 
    D.Price_dress, 
    D.Color_dress
FROM Dress D
LEFT JOIN Receipt R ON D.ID_dress = R.ID_dress
WHERE R.ID_dress IS NULL;

-- 4. Самый часто используемый материал
CREATE VIEW MostUsedMaterial AS
SELECT Material
FROM Dress_Material
WHERE ID_Material = (
    SELECT TOP 1 ID_Material
    FROM Dress
    GROUP BY ID_Material
    ORDER BY COUNT(*) DESC
);

-- 5. Топ продаваемых платьев
CREATE VIEW BestSellingDresses AS
SELECT D.Name_dress, COUNT(*) AS sales_count
FROM Receipt R
JOIN Dress D ON R.ID_dress = D.ID_dress
GROUP BY D.Name_dress
HAVING COUNT(*) = (
    SELECT MAX(sales)
    FROM (SELECT COUNT(*) AS sales FROM Receipt GROUP BY ID_dress) AS sales_data
);

-- 6. Сколько платьев заказано каждого типа 
CREATE VIEW OrdersCountByDressType AS
SELECT T.Type_dress, COUNT(O.ID_order) AS TotalOrders
FROM Order_c O
JOIN Type_of_dress T ON O.ID_type_dress = T.ID_Type_of_dress
GROUP BY T.Type_dress;

-- 7. Средняя цена платья по материалу
CREATE VIEW AvgDressPriceByMaterial AS
SELECT dm.Material, AVG(d.Price_dress) AS Avg_Price
FROM Dress d
JOIN Dress_Material dm ON d.ID_Material = dm.ID_Material
GROUP BY dm.Material;

-- 8. Количество заказов по статусу
CREATE VIEW OrdersCountByStatus AS
SELECT Status_order, COUNT(*) AS Order_Count
FROM Order_c
GROUP BY Status_order;

-- ========================
-- ОДИНОЧНЫЙ ПОДЗАПРОС (БЕЗ VIEW)
-- ========================

-- Платья, дороже средней цены 
SELECT Name_dress, Price_dress
FROM Dress
WHERE Price_dress > (SELECT AVG(Price_dress) FROM Dress)
ORDER BY Price_dress DESC;

-- 1. Посмотреть все заказы с покупателями
SELECT * FROM OrdersWithBuyers;

-- 2. Покупатели и их заказы, включая тех, у кого заказов нет
SELECT * FROM BuyersAndOrders;

-- 3. Платья, которые ещё не были куплены
SELECT * FROM UnsoldDresses;

-- 4. Самый часто используемый материал
SELECT * FROM MostUsedMaterial;

-- 5. Топ продаваемых платьев
SELECT * FROM BestSellingDresses;

-- 6. Количество заказов каждого типа платья
SELECT * FROM OrdersCountByDressType;

-- 7. Средняя цена платья по материалу
SELECT * FROM AvgDressPriceByMaterial;

-- 8. Количество заказов по статусу
SELECT * FROM OrdersCountByStatus;
GO
EXEC AddBuyerSafe
    @ID_buyer = 50,
    @buyer_name = 'Тест',
    @adress_buyer = 'Тест',
    @buyer_telephone_number = '123456789',
    @buyer_current_account = 'test@test.com'
	GO

CREATE PROCEDURE AddProviderSafe
    @ID_provider SMALLINT,
    @provider_name VARCHAR(30),
    @adress VARCHAR(50),
    @telephone_number CHAR(9),
    @current_account CHAR(30)
AS
BEGIN
    -- Проверка: уже есть поставщик с таким ID
    IF EXISTS (SELECT 1 FROM Provider_d WHERE ID_provider = @ID_provider)
    BEGIN
        PRINT 'Error: Provider with this ID_provider already exists.';
        RETURN;
    END

    -- Проверка: адрес должен быть уникальным
    IF EXISTS (SELECT 1 FROM Provider_d WHERE adress = @adress)
    BEGIN
        PRINT 'Error: Address already exists.';
        RETURN;
    END

    -- Проверка: текущий счёт должен быть уникальным
    IF EXISTS (SELECT 1 FROM Provider_d WHERE current_account = @current_account)
    BEGIN
        PRINT 'Error: Current account already exists.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Provider_d (ID_provider, provider_name, adress, telephone_number, current_account)
        VALUES (@ID_provider, @provider_name, @adress, @telephone_number, @current_account);

        PRINT 'Provider added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Failed to add provider due to an internal error.';
    END CATCH
END
GO

EXEC AddProviderSafe
    @ID_provider = 99,
    @provider_name = 'Diamond World',
    @adress = 'Dubai Diamond St',
    @telephone_number = '321654987',
    @current_account = 'diamond@world.com';

GO

CREATE PROCEDURE AddBuyerSafe
    @ID_buyer SMALLINT,
    @buyer_name VARCHAR(30),
    @adress_buyer VARCHAR(50),
    @buyer_telephone_number CHAR(9),
    @buyer_current_account CHAR(30)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Buyer WHERE ID_buyer = @ID_buyer)
    BEGIN
        PRINT 'Error: Buyer with this ID_buyer already exists.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Buyer WHERE buyer_telephone_number = @buyer_telephone_number)
    BEGIN
        PRINT 'Error: Telephone number already exists.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Buyer WHERE buyer_current_account = @buyer_current_account)
    BEGIN
        PRINT 'Error: Current account already exists.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Buyer (ID_buyer, buyer_name, adress_buyer, buyer_telephone_number, buyer_current_account)
        VALUES (@ID_buyer, @buyer_name, @adress_buyer, @buyer_telephone_number, @buyer_current_account);

        PRINT 'Buyer added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not add buyer due to an internal error.';
    END CATCH
END
GO
EXEC AddBuyerSafe
    @ID_buyer = 11,
    @buyer_name = 'Lara Smith',
    @adress_buyer = 'Vienna Opera House',
    @buyer_telephone_number = '987321654',
    @buyer_current_account = 'lara.smith@email.com';
GO

CREATE PROCEDURE AddManufacturerSafe
    @ID_Manufacturer SMALLINT,
    @Manufacturer VARCHAR(30)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Manufacturer WHERE ID_Manufacturer = @ID_Manufacturer)
    BEGIN
        PRINT 'Error: Manufacturer with this ID already exists.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Manufacturer WHERE Manufacturer = @Manufacturer)
    BEGIN
        PRINT 'Error: Manufacturer name must be unique.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Manufacturer (ID_Manufacturer, Manufacturer)
        VALUES (@ID_Manufacturer, @Manufacturer);

        PRINT 'Manufacturer added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not add manufacturer due to an internal error.';
    END CATCH
END
GO
EXEC AddManufacturerSafe
    @ID_Manufacturer = 99,
    @Manufacturer = 'Heavenly Dresses Inc.';
GO

CREATE PROCEDURE AddDressMaterialSafe
    @ID_Material SMALLINT,
    @Material VARCHAR(50)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Dress_Material WHERE ID_Material = @ID_Material)
    BEGIN
        PRINT 'Error: ID_Material already exists.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Dress_Material WHERE Material = @Material)
    BEGIN
        PRINT 'Error: Material already exists.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Dress_Material (ID_Material, Material)
        VALUES (@ID_Material, @Material);
        PRINT 'Material added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Failed to add material.';
    END CATCH
END
GO
EXEC AddDressMaterialSafe
    @ID_Material = 99,
    @Material = 'Brocade';
GO

CREATE PROCEDURE AddTypeOfDressSafe
    @ID_Type_of_dress SMALLINT,
    @Type_dress VARCHAR(50)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_Type_of_dress)
    BEGIN
        PRINT 'Error: ID_Type_of_dress already exists.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Type_of_dress WHERE Type_dress = @Type_dress)
    BEGIN
        PRINT 'Error: Type_dress already exists.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Type_of_dress (ID_Type_of_dress, Type_dress)
        VALUES (@ID_Type_of_dress, @Type_dress);
        PRINT 'Type of dress added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Failed to add type of dress.';
    END CATCH
END
GO
EXEC AddTypeOfDressSafe
    @ID_Type_of_dress = 99,
    @Type_dress = 'High-Low';

	GO

CREATE PROCEDURE AddDressSafe
    @ID_dress SMALLINT,
    @Name_dress VARCHAR(50),
    @Price_dress DECIMAL(10,2),
    @ID_type_dress SMALLINT,
    @Date_of_manufactured DATE,
    @ID_Material SMALLINT,
    @ID_Manufacturer SMALLINT,
    @Color_dress VARCHAR(20)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        PRINT 'Error: Dress ID already exists.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_type_dress)
    BEGIN
        PRINT 'Error: Type_of_dress does not exist.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Dress_Material WHERE ID_Material = @ID_Material)
    BEGIN
        PRINT 'Error: Dress_Material does not exist.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Manufacturer WHERE ID_Manufacturer = @ID_Manufacturer)
    BEGIN
        PRINT 'Error: Manufacturer does not exist.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress)
        VALUES (@ID_dress, @Name_dress, @Price_dress, @ID_type_dress, @Date_of_manufactured, @ID_Material, @ID_Manufacturer, @Color_dress);
        PRINT 'Dress added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not add dress.';
    END CATCH
END
GO
EXEC AddDressSafe
    @ID_dress = 99,
    @Name_dress = 'Royal Shine',
    @Price_dress = 2999.99,
    @ID_type_dress = 10,         -- A-Line (существует)
    @Date_of_manufactured = '2025-01-10',
    @ID_Material = 10,           -- Silk (существует)
    @ID_Manufacturer = 10,       -- Shining Star Corp. (существует)
    @Color_dress = 'Silver';
GO
CREATE PROCEDURE AddOrderSafe
    @ID_order SMALLINT,
    @ID_type_dress SMALLINT,
    @ID_buyer SMALLINT,
    @Date_order DATE,
    @Status_order VARCHAR(30)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order)
    BEGIN
        PRINT 'Error: Order ID already exists.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_type_dress)
    BEGIN
        PRINT 'Error: Type_of_dress not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Buyer WHERE ID_buyer = @ID_buyer)
    BEGIN
        PRINT 'Error: Buyer not found.';
        RETURN;
    END

    IF @Status_order NOT IN ('Arrived', 'On the road', 'In stock')
    BEGIN
        PRINT 'Error: Invalid status. Must be ''Arrived'', ''On the road'', or ''In stock''.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Order_c (ID_order, ID_type_dress, ID_buyer, Date_order, Status_order)
        VALUES (@ID_order, @ID_type_dress, @ID_buyer, @Date_order, @Status_order);
        PRINT 'Order added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not add order.';
    END CATCH
END
GO
EXEC AddOrderSafe
    @ID_order = 99,
    @ID_type_dress = 10,         -- A-Line
    @ID_buyer = 1,               -- John Doe
    @Date_order = '2025-01-12',
    @Status_order = 'On the road';
GO

CREATE PROCEDURE AddDeliveryDocumentSafe
    @ID_document CHAR(10),
    @Delivery_date DATE,
    @ID_dress SMALLINT,
    @product_amount SMALLINT,
    @ID_provider SMALLINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Delivery_document WHERE ID_document = @ID_document)
    BEGIN
        PRINT 'Error: Document ID already exists.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        PRINT 'Error: Dress not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Provider_d WHERE ID_provider = @ID_provider)
    BEGIN
        PRINT 'Error: Provider not found.';
        RETURN;
    END

    IF @product_amount <= 0
    BEGIN
        PRINT 'Error: Product amount must be > 0.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Delivery_document (ID_document, Delivery_date, ID_dress, product_amount, ID_provider)
        VALUES (@ID_document, @Delivery_date, @ID_dress, @product_amount, @ID_provider);
        PRINT 'Delivery document added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not add delivery document.';
    END CATCH
END
GO
EXEC AddDeliveryDocumentSafe
    @ID_document = 'D099',
    @Delivery_date = '2025-01-11',
    @ID_dress = 1,               -- Dress ID 1 существует
    @product_amount = 5,
    @ID_provider = 10;           -- Provider ID 10 существует
GO

CREATE PROCEDURE AddAccountingJournalSafe
    @ID_dress SMALLINT,
    @month_number TINYINT,
    @remainings SMALLINT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        PRINT 'Error: Dress not found.';
        RETURN;
    END

    IF @month_number < 1 OR @month_number > 12
    BEGIN
        PRINT 'Error: Invalid month number (1–12).';
        RETURN;
    END

    IF @remainings < 0
    BEGIN
        PRINT 'Error: Remainings must be >= 0.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
        VALUES (@ID_dress, @month_number, @remainings);
        PRINT 'Journal record added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Failed to add journal entry.';
    END CATCH
END
GO
EXEC AddAccountingJournalSafe
    @ID_dress = 1,               -- Dress ID 1 существует
    @month_number = 9,
    @remainings = 25;
GO

CREATE PROCEDURE AddReceiptSafe
    @ID_number CHAR(10),
    @receipt_data DATE,
    @receipt_time TIME,
    @ID_dress SMALLINT,
    @receipt_product_amount SMALLINT,
    @register_number TINYINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Receipt WHERE ID_number = @ID_number)
    BEGIN
        PRINT 'Error: Receipt ID already exists.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        PRINT 'Error: Dress not found.';
        RETURN;
    END

    IF @receipt_product_amount <= 0
    BEGIN
        PRINT 'Error: Product amount must be > 0.';
        RETURN;
    END

    IF @register_number <= 0
    BEGIN
        PRINT 'Error: Invalid register number.';
        RETURN;
    END

    BEGIN TRY
        INSERT INTO Receipt (ID_number, receipt_data, receipt_time, ID_dress, receipt_product_amount, register_number)
        VALUES (@ID_number, @receipt_data, @receipt_time, @ID_dress, @receipt_product_amount, @register_number);
        PRINT 'Receipt added successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Failed to add receipt.';
    END CATCH
END
GO
EXEC AddReceiptSafe
    @ID_number = 'R099',
    @receipt_data = '2025-01-12',
    @receipt_time = '14:00:00',
    @ID_dress = 1,               -- Dress ID 1 существует
    @receipt_product_amount = 5,
    @register_number = 1;
GO

CREATE PROCEDURE DeleteReceiptSafe
    @ID_number CHAR(10)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Receipt WHERE ID_number = @ID_number)
    BEGIN
        PRINT 'Error: Receipt not found.';
        RETURN;
    END
    BEGIN TRY
        DELETE FROM Receipt WHERE ID_number = @ID_number;
        PRINT 'Receipt deleted successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not delete receipt.';
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE ReturnDress
(
    @ID_receipt char(10)
)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @dress smallint;
        DECLARE @amount smallint;
        DECLARE @date date;
        DECLARE @month tinyint;

        SELECT 
            @dress = ID_dress,
            @amount = receipt_product_amount,
            @date = receipt_data
        FROM Receipt
        WHERE ID_number = @ID_receipt;

        IF @dress IS NULL
        BEGIN
            RAISERROR('Чек не найден', 16, 1);
            ROLLBACK;
            RETURN;
        END

        SET @month = MONTH(@date);

        IF NOT EXISTS (SELECT 1 FROM Accounting_journal 
                       WHERE ID_dress = @dress AND month_number = @month)
        BEGIN
            INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
            VALUES (@dress, @month, @amount);
        END
        ELSE
        BEGIN
            UPDATE Accounting_journal
            SET remainings = remainings + @amount
            WHERE ID_dress = @dress AND month_number = @month;
        END
        DELETE FROM Receipt WHERE ID_number = @ID_receipt;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

---------------------------------------------------------------------------------------------------------------------

CREATE PROCEDURE UpdateProviderSafe
    @ID_provider SMALLINT,
    @provider_name VARCHAR(30),
    @adress VARCHAR(50),
    @telephone_number CHAR(9),
    @current_account CHAR(30)
AS
BEGIN
    -- Проверка, существует ли поставщик
    IF NOT EXISTS (SELECT 1 FROM Provider_d WHERE ID_provider = @ID_provider)
    BEGIN
        PRINT 'Error: Provider with this ID does not exist.';
        RETURN;
    END

    -- Проверка на уникальность адреса (если он меняется)
    IF EXISTS (SELECT 1 FROM Provider_d WHERE adress = @adress AND ID_provider <> @ID_provider)
    BEGIN
        PRINT 'Error: Another provider already uses this address.';
        RETURN;
    END

    -- Проверка на уникальность счёта
    IF EXISTS (SELECT 1 FROM Provider_d WHERE current_account = @current_account AND ID_provider <> @ID_provider)
    BEGIN
        PRINT 'Error: Another provider already uses this current account.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Provider_d
        SET provider_name = @provider_name,
            adress = @adress,
            telephone_number = @telephone_number,
            current_account = @current_account
        WHERE ID_provider = @ID_provider;

        PRINT 'Provider updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Failed to update provider.';
    END CATCH
END
GO

ALTER TRIGGER trg_NoManualUpdateRemainings
ON Accounting_journal
FOR UPDATE
AS
BEGIN
    -- Разрешаем если вызов идёт из триггера или процедуры (уровень вложенности > 1)
    IF TRIGGER_NESTLEVEL() > 1
        RETURN;

    -- Разрешаем если обновление идёт из процедур ReturnDress или SellDress
    DECLARE @programName nvarchar(128) = APP_NAME();
    
    IF UPDATE(remainings)
    BEGIN
        -- Проверяем контекст — если это системный вызов разрешаем
        IF TRIGGER_NESTLEVEL(
            (SELECT object_id FROM sys.objects 
             WHERE name = 'ReturnDress'), 'AFTER', 'TRIGGER') > 0
            RETURN;
            
        RAISERROR ('Manual remainings update is forbidden!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

DISABLE TRIGGER trg_NoManualUpdateRemainings ON Accounting_journal;
GO


CREATE PROCEDURE UpdateBuyerSafe
    @ID_buyer SMALLINT,
    @buyer_name VARCHAR(30),
    @adress_buyer VARCHAR(50),
    @buyer_telephone_number CHAR(9),
    @buyer_current_account CHAR(30)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Buyer WHERE ID_buyer = @ID_buyer)
    BEGIN
        PRINT 'Error: Buyer with this ID does not exist.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Buyer WHERE buyer_telephone_number = @buyer_telephone_number AND ID_buyer <> @ID_buyer)
    BEGIN
        PRINT 'Error: Another buyer already uses this phone number.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Buyer WHERE buyer_current_account = @buyer_current_account AND ID_buyer <> @ID_buyer)
    BEGIN
        PRINT 'Error: Another buyer already uses this current account.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Buyer
        SET buyer_name = @buyer_name,
            adress_buyer = @adress_buyer,
            buyer_telephone_number = @buyer_telephone_number,
            buyer_current_account = @buyer_current_account
        WHERE ID_buyer = @ID_buyer;

        PRINT 'Buyer updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Failed to update buyer.';
    END CATCH
END
GO

CREATE PROCEDURE UpdateManufacturerSafe
    @ID_Manufacturer SMALLINT,
    @Manufacturer VARCHAR(30)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Manufacturer WHERE ID_Manufacturer = @ID_Manufacturer)
    BEGIN
        PRINT 'Error: Manufacturer with this ID does not exist.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Manufacturer WHERE Manufacturer = @Manufacturer AND ID_Manufacturer <> @ID_Manufacturer)
    BEGIN
        PRINT 'Error: Manufacturer name must be unique.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Manufacturer
        SET Manufacturer = @Manufacturer
        WHERE ID_Manufacturer = @ID_Manufacturer;

        PRINT 'Manufacturer updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Failed to update manufacturer.';
    END CATCH
END
GO
-- Редактирование Provider
EXEC UpdateProviderSafe
    @ID_provider = 10,
    @provider_name = 'Diamond Elite',
    @adress = 'Dubai Crystal Plaza',
    @telephone_number = '999888777',
    @current_account = 'diamond.elite@email.com';

-- Редактирование Buyer
EXEC UpdateBuyerSafe
    @ID_buyer = 1,
    @buyer_name = 'John Smith',
    @adress_buyer = 'NY Madison Ave',
    @buyer_telephone_number = '111222333',
    @buyer_current_account = 'john.smith@email.com';

-- Редактирование Manufacturer
EXEC UpdateManufacturerSafe
    @ID_Manufacturer = 10,
    @Manufacturer = 'Starlight Couture';
GO


	CREATE PROCEDURE UpdateDressMaterialSafe
    @ID_Material SMALLINT,
    @Material VARCHAR(50)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Dress_Material WHERE ID_Material = @ID_Material)
    BEGIN
        PRINT 'Error: Material ID not found.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Dress_Material WHERE Material = @Material AND ID_Material <> @ID_Material)
    BEGIN
        PRINT 'Error: Material name must be unique.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Dress_Material
        SET Material = @Material
        WHERE ID_Material = @ID_Material;
        PRINT 'Material updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not update material.';
    END CATCH
END
GO
EXEC UpdateDressMaterialSafe
    @ID_Material = 10,
    @Material = 'Luxury Silk';
GO

CREATE PROCEDURE UpdateTypeOfDressSafe
    @ID_Type_of_dress SMALLINT,
    @Type_dress VARCHAR(50)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_Type_of_dress)
    BEGIN
        PRINT 'Error: Type ID not found.';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Type_of_dress WHERE Type_dress = @Type_dress AND ID_Type_of_dress <> @ID_Type_of_dress)
    BEGIN
        PRINT 'Error: Type name must be unique.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Type_of_dress
        SET Type_dress = @Type_dress
        WHERE ID_Type_of_dress = @ID_Type_of_dress;
        PRINT 'Type of dress updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not update type of dress.';
    END CATCH
END
GO
EXEC UpdateTypeOfDressSafe
    @ID_Type_of_dress = 10,
    @Type_dress = 'Romantic A-Line';
GO

CREATE PROCEDURE UpdateDressSafe
    @ID_dress SMALLINT,
    @Name_dress VARCHAR(50),
    @Price_dress DECIMAL(10,2),
    @ID_type_dress SMALLINT,
    @Date_of_manufactured DATE,
    @ID_Material SMALLINT,
    @ID_Manufacturer SMALLINT,
    @Color_dress VARCHAR(20)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        PRINT 'Error: Dress ID not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_type_dress)
    BEGIN
        PRINT 'Error: Type of dress not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Dress_Material WHERE ID_Material = @ID_Material)
    BEGIN
        PRINT 'Error: Material not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Manufacturer WHERE ID_Manufacturer = @ID_Manufacturer)
    BEGIN
        PRINT 'Error: Manufacturer not found.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Dress
        SET Name_dress = @Name_dress,
            Price_dress = @Price_dress,
            ID_type_dress = @ID_type_dress,
            Date_of_manufactured = @Date_of_manufactured,
            ID_Material = @ID_Material,
            ID_Manufacturer = @ID_Manufacturer,
            Color_dress = @Color_dress
        WHERE ID_dress = @ID_dress;

        PRINT 'Dress updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not update dress.';
    END CATCH
END
GO
EXEC UpdateDressSafe
    @ID_dress = 1,
    @Name_dress = 'Heavenly Elegance',
    @Price_dress = 1750.00,
    @ID_type_dress = 10,          -- должен существовать
    @Date_of_manufactured = '2025-01-01',
    @ID_Material = 10,            -- должен существовать
    @ID_Manufacturer = 10,        -- должен существовать
    @Color_dress = 'Pearl White';
GO

CREATE PROCEDURE UpdateOrderSafe
    @ID_order SMALLINT,
    @ID_type_dress SMALLINT,
    @ID_buyer SMALLINT,
    @Date_order DATE,
    @Status_order VARCHAR(30)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order)
    BEGIN
        PRINT 'Error: Order ID not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_type_dress)
    BEGIN
        PRINT 'Error: Type of dress not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Buyer WHERE ID_buyer = @ID_buyer)
    BEGIN
        PRINT 'Error: Buyer not found.';
        RETURN;
    END

    IF @Status_order NOT IN ('Arrived', 'On the road', 'In stock')
    BEGIN
        PRINT 'Error: Invalid status value.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Order_c
        SET ID_type_dress = @ID_type_dress,
            ID_buyer = @ID_buyer,
            Date_order = @Date_order,
            Status_order = @Status_order
        WHERE ID_order = @ID_order;

        PRINT 'Order updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not update order.';
    END CATCH
END
GO
EXEC UpdateOrderSafe
    @ID_order = 1,
    @ID_type_dress = 10,          -- A-Line
    @ID_buyer = 1,                -- John Doe
    @Date_order = '2025-01-10',
    @Status_order = 'Arrived';    -- допустимые: Arrived, On the road, In stock
GO

CREATE PROCEDURE UpdateDeliveryDocumentSafe
    @ID_document CHAR(10),
    @Delivery_date DATE,
    @ID_dress SMALLINT,
    @product_amount SMALLINT,
    @ID_provider SMALLINT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Delivery_document WHERE ID_document = @ID_document)
    BEGIN
        PRINT 'Error: Document ID not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        PRINT 'Error: Dress not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Provider_d WHERE ID_provider = @ID_provider)
    BEGIN
        PRINT 'Error: Provider not found.';
        RETURN;
    END

    IF @product_amount <= 0
    BEGIN
        PRINT 'Error: Product amount must be greater than 0.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Delivery_document
        SET Delivery_date = @Delivery_date,
            ID_dress = @ID_dress,
            product_amount = @product_amount,
            ID_provider = @ID_provider
        WHERE ID_document = @ID_document;

        PRINT 'Delivery document updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not update delivery document.';
    END CATCH
END
GO
EXEC UpdateDeliveryDocumentSafe
    @ID_document = 'D001',
    @Delivery_date = '2025-01-11',
    @ID_dress = 1,                -- должен существовать
    @product_amount = 10,
    @ID_provider = 10;            -- должен существовать
GO

CREATE PROCEDURE UpdateAccountingJournalSafe
    @ID_dress SMALLINT,
    @month_number TINYINT,
    @remainings SMALLINT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Accounting_journal WHERE ID_dress = @ID_dress AND month_number = @month_number)
    BEGIN
        PRINT 'Error: Record not found.';
        RETURN;
    END

    IF @month_number < 1 OR @month_number > 12
    BEGIN
        PRINT 'Error: Invalid month number.';
        RETURN;
    END

    IF @remainings < 0
    BEGIN
        PRINT 'Error: Remainings must be >= 0.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Accounting_journal
        SET remainings = @remainings
        WHERE ID_dress = @ID_dress AND month_number = @month_number;

        PRINT 'Journal record updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not update journal.';
    END CATCH
END
GO
EXEC UpdateAccountingJournalSafe
    @ID_dress = 1,                -- должен существовать
    @month_number = 1,
    @remainings = 35;
GO

CREATE PROCEDURE UpdateReceiptSafe
    @ID_number CHAR(10),
    @receipt_data DATE,
    @receipt_time TIME,
    @ID_dress SMALLINT,
    @receipt_product_amount SMALLINT,
    @register_number TINYINT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Receipt WHERE ID_number = @ID_number)
    BEGIN
        PRINT 'Error: Receipt ID not found.';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        PRINT 'Error: Dress not found.';
        RETURN;
    END

    IF @receipt_product_amount <= 0
    BEGIN
        PRINT 'Error: Product amount must be greater than 0.';
        RETURN;
    END

    IF @register_number <= 0
    BEGIN
        PRINT 'Error: Invalid register number.';
        RETURN;
    END

    BEGIN TRY
        UPDATE Receipt
        SET receipt_data = @receipt_data,
            receipt_time = @receipt_time,
            ID_dress = @ID_dress,
            receipt_product_amount = @receipt_product_amount,
            register_number = @register_number
        WHERE ID_number = @ID_number;

        PRINT 'Receipt updated successfully.';
    END TRY
    BEGIN CATCH
        PRINT 'Error: Could not update receipt.';
    END CATCH
END
GO
EXEC UpdateReceiptSafe
    @ID_number = 'R001',
    @receipt_data = '2025-01-11',
    @receipt_time = '15:30:00',
    @ID_dress = 1,                 -- должен существовать
    @receipt_product_amount = 6,
    @register_number = 1;
GO
-------------------------------------------------------------------------------------
CREATE PROCEDURE DeleteProviderSafe
    @ID_provider SMALLINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Provider_d WHERE ID_provider = @ID_provider)
    BEGIN
        IF EXISTS (SELECT 1 FROM Delivery_document WHERE ID_provider = @ID_provider)
        BEGIN
            PRINT 'Error: Cannot delete provider — it is used in Delivery_document.';
        END
        ELSE
        BEGIN
            BEGIN TRY
                DELETE FROM Provider_d WHERE ID_provider = @ID_provider;
                PRINT 'Provider deleted successfully.';
            END TRY
            BEGIN CATCH
                PRINT 'Error: Could not delete provider due to constraints or internal error.';
            END CATCH
        END
    END
    ELSE
    BEGIN
        PRINT 'Error: Provider not found.';
    END
END
GO


CREATE PROCEDURE DeleteBuyerSafe
    @ID_buyer SMALLINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Buyer WHERE ID_buyer = @ID_buyer)
    BEGIN
        IF EXISTS (SELECT 1 FROM Order_c WHERE ID_buyer = @ID_buyer)
        BEGIN
            PRINT 'Error: Cannot delete buyer — it is used in Order_c.';
        END
        ELSE
        BEGIN
            BEGIN TRY
                DELETE FROM Buyer WHERE ID_buyer = @ID_buyer;
                PRINT 'Buyer deleted successfully.';
            END TRY
            BEGIN CATCH
                PRINT 'Error: Could not delete buyer due to constraints or internal error.';
            END CATCH
        END
    END
    ELSE
    BEGIN
        PRINT 'Error: Buyer not found.';
    END
END
GO

CREATE PROCEDURE DeleteManufacturerSafe
    @ID_Manufacturer SMALLINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Manufacturer WHERE ID_Manufacturer = @ID_Manufacturer)
    BEGIN
        IF EXISTS (SELECT 1 FROM Dress WHERE ID_Manufacturer = @ID_Manufacturer)
        BEGIN
            PRINT 'Error: Cannot delete manufacturer — it is used in Dress.';
        END
        ELSE
        BEGIN
            BEGIN TRY
                DELETE FROM Manufacturer WHERE ID_Manufacturer = @ID_Manufacturer;
                PRINT 'Manufacturer deleted successfully.';
            END TRY
            BEGIN CATCH
                PRINT 'Error: Could not delete manufacturer due to constraints or internal error.';
            END CATCH
        END
    END
    ELSE
    BEGIN
        PRINT 'Error: Manufacturer not found.';
    END
END
GO

CREATE PROCEDURE DeleteDressMaterialSafe
    @ID_Material SMALLINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Dress_Material WHERE ID_Material = @ID_Material)
    BEGIN
        IF EXISTS (SELECT 1 FROM Dress WHERE ID_Material = @ID_Material)
        BEGIN
            PRINT 'Error: Cannot delete material — it is used in Dress.';
        END
        ELSE
        BEGIN
            BEGIN TRY
                DELETE FROM Dress_Material WHERE ID_Material = @ID_Material;
                PRINT 'Material deleted successfully.';
            END TRY
            BEGIN CATCH
                PRINT 'Error: Could not delete material due to constraints or internal error.';
            END CATCH
        END
    END
    ELSE
    BEGIN
        PRINT 'Error: Material not found.';
    END
END
GO

CREATE PROCEDURE DeleteTypeOfDressSafe
    @ID_Type_of_dress SMALLINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_Type_of_dress)
    BEGIN
        IF EXISTS (
            SELECT 1 FROM Dress WHERE ID_type_dress = @ID_Type_of_dress
            UNION
            SELECT 1 FROM Order_c WHERE ID_type_dress = @ID_Type_of_dress
        )
        BEGIN
            PRINT 'Error: Cannot delete type — it is used in Dress or Order_c.';
        END
        ELSE
        BEGIN
            BEGIN TRY
                DELETE FROM Type_of_dress WHERE ID_Type_of_dress = @ID_Type_of_dress;
                PRINT 'Type of dress deleted successfully.';
            END TRY
            BEGIN CATCH
                PRINT 'Error: Could not delete type of dress due to constraints or internal error.';
            END CATCH
        END
    END
    ELSE
    BEGIN
        PRINT 'Error: Type of dress not found.';
    END
END
GO

CREATE PROCEDURE DeleteDressSafe
    @ID_dress SMALLINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        IF EXISTS (
            SELECT 1 FROM Delivery_document WHERE ID_dress = @ID_dress
            UNION
            SELECT 1 FROM Accounting_journal WHERE ID_dress = @ID_dress
            UNION
            SELECT 1 FROM Receipt WHERE ID_dress = @ID_dress
        )
        BEGIN
            PRINT 'Error: Cannot delete dress — it is used in related tables.';
        END
        ELSE
        BEGIN
            BEGIN TRY
                DELETE FROM Dress WHERE ID_dress = @ID_dress;
                PRINT 'Dress deleted successfully.';
            END TRY
            BEGIN CATCH
                PRINT 'Error: Could not delete dress due to constraints or internal error.';
            END CATCH
        END
    END
    ELSE
    BEGIN
        PRINT 'Error: Dress not found.';
    END
END
GO

CREATE PROCEDURE DeleteOrderSafe
    @ID_order SMALLINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order)
    BEGIN
        BEGIN TRY
            DELETE FROM Order_c WHERE ID_order = @ID_order;
            PRINT 'Order deleted successfully.';
        END TRY
        BEGIN CATCH
            PRINT 'Error: Could not delete order.';
        END CATCH
    END
    ELSE
    BEGIN
        PRINT 'Error: Order not found.';
    END
END
GO

CREATE PROCEDURE DeleteDeliveryDocumentSafe
    @ID_document CHAR(10)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Delivery_document WHERE ID_document = @ID_document)
    BEGIN
        BEGIN TRY
            DELETE FROM Delivery_document WHERE ID_document = @ID_document;
            PRINT 'Delivery document deleted successfully.';
        END TRY
        BEGIN CATCH
            PRINT 'Error: Could not delete delivery document.';
        END CATCH
    END
    ELSE
    BEGIN
        PRINT 'Error: Document not found.';
    END
END
GO

CREATE PROCEDURE DeleteAccountingJournalSafe
    @ID_dress SMALLINT,
    @month_number TINYINT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Accounting_journal WHERE ID_dress = @ID_dress AND month_number = @month_number)
    BEGIN
        BEGIN TRY
            DELETE FROM Accounting_journal
            WHERE ID_dress = @ID_dress AND month_number = @month_number;
            PRINT 'Journal entry deleted successfully.';
        END TRY
        BEGIN CATCH
            PRINT 'Error: Could not delete journal entry.';
        END CATCH
    END
    ELSE
    BEGIN
        PRINT 'Error: Journal record not found.';
    END
END

IF OBJECT_ID('trg_AddDelivery', 'TR') IS NOT NULL
    DROP TRIGGER trg_AddDelivery;
GO

--------------------------------------------------------------------------------
CREATE TRIGGER trg_AddDelivery
ON Delivery_document
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
    SELECT i.ID_dress,
           MONTH(i.Delivery_date),
           i.product_amount
    FROM inserted i
    WHERE NOT EXISTS (
        SELECT 1 FROM Accounting_journal aj
        WHERE aj.ID_dress = i.ID_dress
          AND aj.month_number = MONTH(i.Delivery_date)
    );

    UPDATE aj
    SET aj.remainings = aj.remainings + i.product_amount
    FROM Accounting_journal aj
    JOIN inserted i
        ON aj.ID_dress = i.ID_dress
       AND aj.month_number = MONTH(i.Delivery_date);
END;
GO

-- Тест 1: Новая доставка для существующей записи в журнале
INSERT INTO Delivery_document (ID_document, Delivery_date, ID_dress, product_amount, ID_provider) 
VALUES ('D011', '2024-03-25', 1, 5, 10);

-- Проверка: остатки для платья 1 в марте должны увеличиться на 5
SELECT * FROM Accounting_journal WHERE ID_dress = 1 AND month_number = 3;

-- Тест 2: Новая доставка для нового месяца
INSERT INTO Delivery_document (ID_document, Delivery_date, ID_dress, product_amount, ID_provider) 
VALUES ('D012', '2024-04-01', 2, 8, 11);

-- Проверка: должна появиться новая запись за апрель
SELECT * FROM Accounting_journal WHERE ID_dress = 2 AND month_number = 4;
---------------------------------------------------------------------------------

IF OBJECT_ID('trg_ReceiptSale', 'TR') IS NOT NULL
    DROP TRIGGER trg_ReceiptSale;
GO

CREATE TRIGGER trg_ReceiptSale
ON Receipt
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN Accounting_journal aj
            ON aj.ID_dress = i.ID_dress
           AND aj.month_number = MONTH(i.receipt_data)
        WHERE aj.remainings < i.receipt_product_amount
    )
    BEGIN
        RAISERROR ('Not enough remainings for this dress!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    UPDATE aj
    SET aj.remainings = aj.remainings - i.receipt_product_amount
    FROM Accounting_journal aj
    JOIN inserted i
      ON aj.ID_dress = i.ID_dress
     AND aj.month_number = MONTH(i.receipt_data);
END;
GO


-- Тест 1: Успешная продажа (достаточно остатков)
INSERT INTO Receipt (ID_number, receipt_data, receipt_time, ID_dress, receipt_product_amount, register_number) 
VALUES ('R011', '2024-03-25', '10:00:00', 1, 3, 1);

-- Проверка: остатки уменьшились на 3
SELECT * FROM Accounting_journal WHERE ID_dress = 1 AND month_number = 3;

-- Тест 2: Продажа с недостаточными остатками (должна вызвать ошибку)
BEGIN TRY
    INSERT INTO Receipt (ID_number, receipt_data, receipt_time, ID_dress, receipt_product_amount, register_number) 
    VALUES ('R012', '2024-03-25', '11:00:00', 1, 100, 1); -- Слишком большое количество
END TRY
BEGIN CATCH
    PRINT 'Ошибка: ' + ERROR_MESSAGE();
END CATCH;
---------------------------------------------------------------------------------------------------------------------
CREATE TRIGGER trg_NoManualUpdateRemainings
ON Accounting_journal
FOR UPDATE
AS
BEGIN
    -- Разрешаем обновления, которые выполняются ТРИГГЕРОМ
    -- то есть когда вставляются/изменяются данные Delivery_document
    IF TRIGGER_NESTLEVEL() > 1
        RETURN;

    -- Запрещаем только РУЧНЫЕ UPDATE
    IF UPDATE(remainings)
    BEGIN
        RAISERROR ('Manual remainings update is forbidden!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO


 Тест 2: Проверка, что триггерные обновления работают (через Delivery_document)
INSERT INTO Delivery_document (ID_document, Delivery_date, ID_dress, product_amount, ID_provider) 
VALUES ('D013', '2024-03-26', 1, 2, 10);

-- Проверка: остатки должны увеличиться через триггер
SELECT * FROM Accounting_journal WHERE ID_dress = 1 AND month_number = 3;
-------------------------------------------------------------------------------------------------------
IF OBJECT_ID('trg_DressDateCheck', 'TR') IS NOT NULL
    DROP TRIGGER trg_DressDateCheck;
GO

CREATE TRIGGER trg_DressDateCheck
ON Dress
AFTER INSERT
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM inserted
        WHERE Date_of_manufactured > GETDATE()
    )
    BEGIN
        RAISERROR ('Date of manufacture cannot be in the future.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- Смотрим текущее состояние ДО теста
SELECT 'Состояние ДО теста:' as Info;
SELECT MAX(ID_dress) as MaxID FROM Dress;

-- Тест 1: Корректная дата (прошлое) - ДОЛЖЕН РАБОТАТЬ
PRINT 'Тест 1: Вставка с корректной датой (прошлое)';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (20, 'Test Dress Past', 1000.00, 10, '2024-03-01', 10, 10, 'White');
    PRINT '✓ Успешно: Корректная дата принята';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Тест 2: Дата в будущем - ДОЛЖЕН ОТКЛОНИТЬ
PRINT 'Тест 2: Вставка с датой в будущем';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (21, 'Test Dress Future', 1000.00, 10, '2025-01-01', 10, 10, 'White');
    PRINT '✗ ПРОБЛЕМА: Триггер не сработал - будущая дата была принята!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Триггер отклонил будущую дату - ' + ERROR_MESSAGE();
END CATCH;

-- Смотрим состояние ПОСЛЕ теста
SELECT 'Состояние ПОСЛЕ теста:' as Info;
SELECT * FROM Dress WHERE ID_dress >= 20;
-------------------------------------------------------------------------------------------------------------------------------------------
IF OBJECT_ID('trg_BuyerPhoneCheck', 'TR') IS NOT NULL
    DROP TRIGGER trg_BuyerPhoneCheck;
GO

CREATE TRIGGER trg_BuyerPhoneCheck
ON Buyer
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM inserted
        WHERE buyer_telephone_number NOT LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
    )
    BEGIN
        RAISERROR ('Phone number must contain exactly 9 digits.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- Быстрые тесты для триггера проверки телефона покупателя
PRINT '=== ТЕСТЫ ТРИГГЕРА ПРОВЕРКИ ТЕЛЕФОНА ПОКУПАТЕЛЯ ===';

-- Тест 1: UPDATE с корректным телефоном
BEGIN TRY
    UPDATE Buyer SET buyer_telephone_number = '111222333' WHERE ID_buyer = 1;
    PRINT '✓ Тест 1 пройден: Корректный телефон принят';
END TRY BEGIN CATCH PRINT '✗ Тест 1: ' + ERROR_MESSAGE(); END CATCH;

-- Тест 2: UPDATE с телефоном с буквами
BEGIN TRY
    UPDATE Buyer SET buyer_telephone_number = '111abc333' WHERE ID_buyer = 2;
    PRINT '✗ Тест 2 НЕ РАБОТАЕТ: Триггер не отклонил телефон с буквами!';
END TRY BEGIN CATCH PRINT '✓ Тест 2 пройден: ' + ERROR_MESSAGE(); END CATCH;

-- Тест 3: INSERT с неправильным телефоном
BEGIN TRY
    INSERT INTO Buyer VALUES (13, 'Test', 'Address', '123xx5678', 'test@email.com');
    PRINT '✗ Тест 3 НЕ РАБОТАЕТ: Триггер не отклонил INSERT с неправильным телефоном!';
END TRY BEGIN CATCH PRINT '✓ Тест 3 пройден: ' + ERROR_MESSAGE(); END CATCH;

-- Восстановление
UPDATE Buyer SET buyer_telephone_number = '123456789' WHERE ID_buyer = 1;
UPDATE Buyer SET buyer_telephone_number = '987654321' WHERE ID_buyer = 2;
DELETE FROM Buyer WHERE ID_buyer = 13;

SELECT 'Состояние ПОСЛЕ теста покупателей:' as Info;
SELECT * FROM Buyer WHERE ID_buyer >= 1;
---------------------------------------------------------------------------------
Provider:
IF OBJECT_ID('trg_ProviderPhoneCheck', 'TR') IS NOT NULL
    DROP TRIGGER trg_ProviderPhoneCheck;
GO

CREATE TRIGGER trg_ProviderPhoneCheck
ON Provider_d
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM inserted
        WHERE telephone_number NOT LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
    )
    BEGIN
        RAISERROR ('Provider phone number must contain exactly 9 digits.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- Быстрые тесты для триггера проверки телефона поставщика
PRINT '=== ТЕСТЫ ТРИГГЕРА ПРОВЕРКИ ТЕЛЕФОНА ПОСТАВЩИКА ===';

-- Тест 1: UPDATE с корректным телефоном
BEGIN TRY
    UPDATE Provider_d SET telephone_number = '111222333' WHERE ID_provider = 10;
    PRINT '✓ Тест 1 пройден: Корректный телефон принят';
END TRY BEGIN CATCH PRINT '✗ Тест 1: ' + ERROR_MESSAGE(); END CATCH;

-- Тест 2: UPDATE с телефоном с буквами
BEGIN TRY
    UPDATE Provider_d SET telephone_number = '111abc333' WHERE ID_provider = 11;
    PRINT '✗ Тест 2 НЕ РАБОТАЕТ: Триггер не отклонил телефон с буквами!';
END TRY BEGIN CATCH PRINT '✓ Тест 2 пройден: ' + ERROR_MESSAGE(); END CATCH;

-- Тест 3: INSERT с неправильным телефоном
BEGIN TRY
    INSERT INTO Provider_d VALUES (22, 'Test Provider', 'Address', '123xx5678', 'test@email.com');
    PRINT '✗ Тест 3 НЕ РАБОТАЕТ: Триггер не отклонил INSERT с неправильным телефоном!';
END TRY BEGIN CATCH PRINT '✓ Тест 3 пройден: ' + ERROR_MESSAGE(); END CATCH;

-- Восстановление данных
UPDATE Provider_d SET telephone_number = '444567891' WHERE ID_provider = 10;
UPDATE Provider_d SET telephone_number = '333678902' WHERE ID_provider = 11;
DELETE FROM Provider_d WHERE ID_provider IN (22, 21);

SELECT 'Состояние ПОСЛЕ теста поставщиков:' as Info;
SELECT ID_provider, provider_name, telephone_number FROM Provider_d ORDER BY ID_provider;

PRINT '=== ТЕСТЫ ЗАВЕРШЕНЫ ===';
-----------------------------------------------------------------------------------------
For Orders:
IF OBJECT_ID('trg_OrderDateCheck', 'TR') IS NOT NULL
    DROP TRIGGER trg_OrderDateCheck;
GO

CREATE TRIGGER trg_OrderDateCheck
ON Order_c
AFTER INSERT
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM inserted
        WHERE Date_order > GETDATE()
    )
    BEGIN
        RAISERROR ('Order date cannot be in the future.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO


-- Быстрые тесты для триггеров проверки дат заказов и чеков
PRINT '=== ТЕСТЫ ТРИГГЕРОВ ПРОВЕРКИ ДАТ ЗАКАЗОВ И ЧЕКОВ ===';

-- Тесты для заказов
PRINT '--- ТЕСТЫ ДЛЯ ЗАКАЗОВ ---';

-- Тест 1: UPDATE заказа с корректной датой
BEGIN TRY
    UPDATE Order_c SET Date_order = '2024-03-20' WHERE ID_order = 1;
    PRINT '✓ Тест 1 пройден: Корректная дата заказа принята';
END TRY BEGIN CATCH PRINT '✗ Тест 1: ' + ERROR_MESSAGE(); END CATCH;

-- Тест 2: UPDATE заказа с датой в будущем
BEGIN TRY
    UPDATE Order_c SET Date_order = '2025-01-01' WHERE ID_order = 2;
    PRINT '✗ Тест 2 НЕ РАБОТАЕТ: Триггер отклонил будущую дату заказа!';
END TRY BEGIN CATCH PRINT '✓ Тест 2 пройден: ' + ERROR_MESSAGE(); END CATCH;

-- Тест 3: INSERT заказа с датой в будущем
BEGIN TRY
    INSERT INTO Order_c VALUES (13, 10, 1, '2025-01-01', 'In stock');
    PRINT '✗ Тест 3 НЕ РАБОТАЕТ: Триггер не отклонил INSERT с будущей датой!';
END TRY BEGIN CATCH PRINT '✓ Тест 3 пройден: ' + ERROR_MESSAGE(); END CATCH;

-- Тесты для чеков
PRINT '--- ТЕСТЫ ДЛЯ ЧЕКОВ ---';

-- Тест 4: UPDATE чека с корректной датой
BEGIN TRY
    UPDATE Receipt SET receipt_data = '2024-03-20' WHERE ID_number = 'R001';
    PRINT '✓ Тест 4 пройден: Корректная дата чека принята';
END TRY BEGIN CATCH PRINT '✗ Тест 4: ' + ERROR_MESSAGE(); END CATCH;

-- Тест 5: UPDATE чека с датой в будущем
BEGIN TRY
    UPDATE Receipt SET receipt_data = '2026-01-01' WHERE ID_number = 'R002';
    PRINT '✗ Тест 5 НЕ РАБОТАЕТ: Триггер  отклонил будущую дату чека!';
END TRY BEGIN CATCH PRINT '✓ Тест 5 пройден: ' + ERROR_MESSAGE(); END CATCH;

-- Тест 6: INSERT чека с датой в будущем
BEGIN TRY
    INSERT INTO Receipt VALUES ('R013', '2025-01-01', '10:00:00', 2, 1, 1);
    PRINT '✗ Тест 6 НЕ РАБОТАЕТ: Триггер не отклонил INSERT с будущей датой чека!';
END TRY BEGIN CATCH PRINT '✓ Тест 6 пройден: ' + ERROR_MESSAGE(); END CATCH;

-- Восстановление данных
UPDATE Order_c SET Date_order = '2024-01-15' WHERE ID_order = 1;
UPDATE Order_c SET Date_order = '2024-01-20' WHERE ID_order = 2;
UPDATE Receipt SET receipt_data = '2024-01-15' WHERE ID_number = 'R001';
UPDATE Receipt SET receipt_data = '2024-01-20' WHERE ID_number = 'R002';
DELETE FROM Order_c WHERE ID_order IN (12, 13);
DELETE FROM Receipt WHERE ID_number IN ('R012', 'R013');

PRINT '=== ТЕСТЫ ЗАВЕРШЕНЫ ===';
-------------------------------------------------------------------------------------------------------
-- Создаем таблицу для истории цен
CREATE TABLE Price_history (
    ID_price INT IDENTITY PRIMARY KEY,
    ID_dress SMALLINT NOT NULL,
    Old_price DECIMAL(10,2) NOT NULL,
    New_price DECIMAL(10,2) NOT NULL,
    Change_date DATETIME NOT NULL DEFAULT GETDATE()
);
GO

IF OBJECT_ID('trg_AutoCreateJournalOnDress', 'TR') IS NOT NULL
    DROP TRIGGER trg_AutoCreateJournalOnDress;
GO
CREATE TRIGGER trg_AutoCreateJournalOnDress
ON Dress
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
    SELECT i.ID_dress, MONTH(GETDATE()), 0
    FROM inserted i
    WHERE NOT EXISTS (
        SELECT 1 FROM Accounting_journal aj
        WHERE aj.ID_dress = i.ID_dress
          AND aj.month_number = MONTH(GETDATE())
    );
END;
GO

PRINT '=== ТЕСТ 7: Автоматическое создание записи остатков при добавлении нового платья ===';

-- Состояние ДО теста
SELECT 'Состояние ДО теста (Accounting_journal):' as Info;
SELECT * FROM Accounting_journal ORDER BY ID_dress, month_number;

-- Тест: Добавление нового платья
PRINT 'Добавление нового платья...';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (15, 'New Test Dress', 1600.00, 10, '2024-03-20', 10, 10, 'Test Color');
    PRINT '✓ Новое платье добавлено';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем, создалась ли запись в журнале
SELECT 'Состояние ПОСЛЕ теста (Accounting_journal):' as Info;
SELECT * FROM Accounting_journal WHERE ID_dress = 15;

-- Очистка тестовых данных
DELETE FROM Accounting_journal WHERE ID_dress = 15;
DELETE FROM Dress WHERE ID_dress = 15;

--------------------------------------------------------------------------------------------------------------------------------------------
IF OBJECT_ID('trg_NewMonthAutoJournal', 'TR') IS NOT NULL
    DROP TRIGGER trg_NewMonthAutoJournal;
GO

CREATE TRIGGER trg_NewMonthAutoJournal
ON Accounting_journal
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @currentMonth INT = MONTH(GETDATE());

    INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
    SELECT aj.ID_dress, @currentMonth, aj.remainings
    FROM Accounting_journal aj
    WHERE aj.month_number = @currentMonth - 1
      AND NOT EXISTS (
          SELECT 1 FROM Accounting_journal aj2
          WHERE aj2.ID_dress = aj.ID_dress
            AND aj2.month_number = @currentMonth
      );
END;
GO

PRINT '=== ТЕСТ 8: Авто-создание новой записи для нового месяца ===';

-- Состояние ДО теста
SELECT 'Состояние ДО теста (Accounting_journal):' as Info;
SELECT ID_dress, month_number, remainings 
FROM Accounting_journal 
ORDER BY ID_dress, month_number;

-- Тест: Добавляем запись за предыдущий месяц (если текущий месяц - апрель, то добавляем за март)
DECLARE @prevMonth INT = MONTH(GETDATE()) - 1;
IF @prevMonth = 0 SET @prevMonth = 12;

PRINT 'Добавление тестовой записи за предыдущий месяц...';
BEGIN TRY
    INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
    VALUES (6, 10, 25);
    PRINT '✓ Запись за предыдущий месяц добавлена';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем, создалась ли запись за текущий месяц
SELECT 'Состояние ПОСЛЕ теста (Accounting_journal):' as Info;
SELECT * FROM Accounting_journal 
WHERE ID_dress = 6 
ORDER BY month_number;

-- Очистка тестовых данных
DELETE FROM Accounting_journal WHERE ID_dress = 6 AND month_number = 10;
DELETE FROM Accounting_journal WHERE ID_dress = 6 AND month_number = MONTH(GETDATE());
-----------------------------------------------------------------------------------------------------
PRINT '=== ТЕСТ 9: История изменения цены на платье ===';
-- Сначала создаем таблицу для истории цен
CREATE TABLE Price_history (
    ID_price INT IDENTITY PRIMARY KEY,
    ID_dress SMALLINT NOT NULL,
    Old_price DECIMAL(10,2) NOT NULL,
    New_price DECIMAL(10,2) NOT NULL,
    Change_date DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Удаляем старый триггер если существует
IF OBJECT_ID('trg_PriceHistory', 'TR') IS NOT NULL
    DROP TRIGGER trg_PriceHistory;
GO

-- Создаем исправленный триггер
CREATE TRIGGER trg_PriceHistory
ON Dress
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Price_history (ID_dress, Old_price, New_price)
    SELECT 
        i.ID_dress,
        d.Price_dress AS Old_price,  -- цена из deleted (старая)
        i.Price_dress AS New_price   -- цена из inserted (новая)
    FROM inserted i
    JOIN deleted d ON i.ID_dress = d.ID_dress
    WHERE i.Price_dress <> d.Price_dress;  -- только если цена изменилась
END;
GO

PRINT 'Триггер trg_PriceHistory успешно создан';

-- Состояние ДО теста
SELECT 'Состояние ДО теста (Price_history):' as Info;
SELECT * FROM Price_history;

SELECT 'Состояние ДО теста (Dress):' as Info;
SELECT ID_dress, Name_dress, Price_dress FROM Dress WHERE ID_dress = 1;

-- Тест 1: Изменение цены платья
PRINT 'Тест 1: Изменение цены платья...';
BEGIN TRY
    UPDATE Dress 
    SET Price_dress = 1550.00 
    WHERE ID_dress = 1;
    PRINT '✓ Цена платья обновлена';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем запись в истории цен
SELECT 'История цен ПОСЛЕ изменения:' as Info;
SELECT * FROM Price_history;

-- Тест 2: Еще одно изменение цены
PRINT 'Тест 2: Дополнительное изменение цены...';
BEGIN TRY
    UPDATE Dress 
    SET Price_dress = 1600.00 
    WHERE ID_dress = 1;
    PRINT '✓ Цена платья обновлена повторно';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем все записи в истории цен
SELECT 'Вся история изменений цен:' as Info;
SELECT * FROM Price_history ORDER BY Change_date;

-- Тест 3: Изменение других полей (не должно создавать запись в истории)
PRINT 'Тест 3: Изменение других полей (не цены)...';
BEGIN TRY
    UPDATE Dress 
    SET Color_dress = 'Snow White' 
    WHERE ID_dress = 2;
    PRINT '✓ Другие поля обновлены';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем, что запись не создалась для изменения не ценовых полей
SELECT 'Проверка, что изменение не ценовых полей не попало в историю:' as Info;
SELECT * FROM Price_history WHERE ID_dress = 2;

-- Восстанавливаем исходные цены
UPDATE Dress SET Price_dress = 1500.00 WHERE ID_dress = 1;
UPDATE Dress SET Color_dress = 'White' WHERE ID_dress = 2;
-------------------------------------------------------------------------------------------
IF OBJECT_ID('trg_NoDuplicateDress', 'TR') IS NOT NULL
    DROP TRIGGER trg_NoDuplicateDress;
GO

CREATE TRIGGER trg_NoDuplicateDress
ON Dress
INSTEAD OF INSERT
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM Dress d
        JOIN inserted i ON 
             d.Name_dress = i.Name_dress
         AND d.Color_dress = i.Color_dress
         AND d.ID_type_dress = i.ID_type_dress
         AND d.ID_Material = i.ID_Material
         AND d.ID_Manufacturer = i.ID_Manufacturer
    )
    BEGIN
        RAISERROR ('This dress already exists in catalog.', 16, 1);
        RETURN;
    END;

    INSERT INTO Dress
    SELECT * FROM inserted;
END;
GO

PRINT '=== ТЕСТ 10: Запрет дублирования платья по составу атрибутов ===';

-- Состояние ДО теста
SELECT 'Состояние ДО теста (Dress):' as Info;
SELECT ID_dress, Name_dress, Color_dress, ID_type_dress, ID_Material, ID_Manufacturer 
FROM Dress WHERE ID_dress = 1;

-- Тест 1: Попытка вставить точный дубликат (должен быть отклонен)
PRINT 'Тест 1: Попытка вставить точный дубликат существующего платья...';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (20, 'Graceful Elegance', 1700.00, 10, '2024-03-25', 10, 10, 'White');
    PRINT '✗ ПРОБЛЕМА: Триггер не сработал - дубликат был принят!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Триггер отклонил дубликат - ' + ERROR_MESSAGE();
END CATCH;

-- Тест 2: Вставка платья с другим цветом (должен быть принят)
PRINT 'Тест 2: Вставка платья с другим цветом...';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (12, 'Graceful Elegance', 1700.00, 10, '2024-03-25', 10, 10, 'Ivory');
    PRINT '✓ Успешно: Платье с другим цветом принято';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Тест 3: Вставка платья с другим типом (должен быть принят)
PRINT 'Тест 3: Вставка платья с другим типом...';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (22, 'Graceful Elegance', 1700.00, 11, '2024-03-25', 10, 10, 'White');
    PRINT '✓ Успешно: Платье с другим типом принято';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Тест 4: Вставка платья с другим материалом (должен быть принят)
PRINT 'Тест 4: Вставка платья с другим материалом...';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (23, 'Graceful Elegance', 1700.00, 10, '2024-03-25', 11, 10, 'White');
    PRINT '✓ Успешно: Платье с другим материалом принято';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Тест 5: Вставка платья с другим производителем (должен быть принят)
PRINT 'Тест 5: Вставка платья с другим производителем...';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (24, 'Graceful Elegance', 1700.00, 10, '2024-03-25', 10, 11, 'White');
    PRINT '✓ Успешно: Платье с другим производителем принято';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Тест 6: Вставка полностью уникального платья (должен быть принят)
PRINT 'Тест 6: Вставка полностью уникального платья...';
BEGIN TRY
    INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
    VALUES (25, 'Unique Test Dress', 1800.00, 12, '2024-03-25', 12, 12, 'Unique Color');
    PRINT '✓ Успешно: Уникальное платье принято';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Состояние ПОСЛЕ теста
SELECT 'Состояние ПОСЛЕ теста (Dress):' as Info;
SELECT ID_dress, Name_dress, Color_dress, ID_type_dress, ID_Material, ID_Manufacturer 
FROM Dress WHERE ID_dress IN (20, 21, 22, 23, 24, 25);

-- Очистка тестовых данных
DELETE FROM Dress WHERE ID_dress IN (21, 22, 23, 24, 25);

PRINT '=== ТЕСТ 10 ЗАВЕРШЕН ===';
------------------------------------------------------------------------------------------
IF OBJECT_ID('trg_NoDeleteBuyer', 'TR') IS NOT NULL
    DROP TRIGGER trg_NoDeleteBuyer;
GO

CREATE TRIGGER trg_NoDeleteBuyer
ON Buyer
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM Order_c o
        JOIN deleted d ON o.ID_buyer = d.ID_buyer
    )
    OR EXISTS (
        SELECT 1 FROM Receipt r
        JOIN deleted d ON r.ID_dress = d.ID_buyer
    )
    BEGIN
        RAISERROR ('Cannot delete buyer with existing orders or receipts.', 16, 1);
        RETURN;
    END;

    DELETE FROM Buyer WHERE ID_buyer IN (SELECT ID_buyer FROM deleted);
END;
GO


PRINT '=== ТЕСТ 12: Запрет удаления покупателя, если есть заказы или чеки ===';

-- Состояние ДО теста
SELECT 'Состояние ДО теста (Buyer):' as Info;
SELECT ID_buyer, buyer_name FROM Buyer ORDER BY ID_buyer;

SELECT 'Заказы покупателей:' as Info;
SELECT o.ID_order, o.ID_buyer, b.buyer_name 
FROM Order_c o 
JOIN Buyer b ON o.ID_buyer = b.ID_buyer 
ORDER BY o.ID_buyer;

-- Тест 1: Попытка удалить покупателя с заказами (должен быть отклонен)
PRINT 'Тест 1: Удаление покупателя с заказами...';
BEGIN TRY
    DELETE FROM Buyer WHERE ID_buyer = 1;
    PRINT '✗ ПРОБЛЕМА: Триггер не сработал - покупатель с заказами удален!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Триггер заблокировал удаление - ' + ERROR_MESSAGE();
END CATCH;

-- Тест 2: Попытка удалить покупателя без заказов (должен быть принят)
PRINT 'Тест 2: Удаление покупателя без заказов...';

-- Сначала создаем тестового покупателя без заказов
INSERT INTO Buyer (ID_buyer, buyer_name, adress_buyer, buyer_telephone_number, buyer_current_account) 
VALUES (99, 'Test Buyer No Orders', 'Test Address', '999999999', 'test_no_orders@email.com');

BEGIN TRY
    DELETE FROM Buyer WHERE ID_buyer = 99;
    PRINT '✓ Успешно: Покупатель без заказов удален';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Состояние ПОСЛЕ теста
SELECT 'Состояние ПОСЛЕ теста (Buyer):' as Info;
SELECT ID_buyer, buyer_name FROM Buyer ORDER BY ID_buyer;
--------------------------------------------------------------------------------
IF OBJECT_ID('trg_NoDeleteProvider', 'TR') IS NOT NULL
    DROP TRIGGER trg_NoDeleteProvider;
GO

CREATE TRIGGER trg_NoDeleteProvider
ON Provider_d
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS(
        SELECT 1
        FROM Delivery_document dd
        JOIN deleted d ON dd.ID_provider = d.ID_provider
    )
    BEGIN
        RAISERROR ('Cannot delete provider with deliveries.', 16, 1);
        RETURN;
    END;

    DELETE FROM Provider_d WHERE ID_provider IN (SELECT ID_provider FROM deleted);
END;
GO

PRINT '=== ТЕСТ 13: Запрет удаления поставщика, если есть поставки ===';

-- Состояние ДО теста
SELECT 'Состояние ДО теста (Provider_d):' as Info;
SELECT ID_provider, provider_name FROM Provider_d ORDER BY ID_provider;

SELECT 'Поставки поставщиков:' as Info;
SELECT dd.ID_document, dd.ID_provider, p.provider_name 
FROM Delivery_document dd 
JOIN Provider_d p ON dd.ID_provider = p.ID_provider 
ORDER BY dd.ID_provider;

-- Тест 1: Попытка удалить поставщика с поставками (должен быть отклонен)
PRINT 'Тест 1: Удаление поставщика с поставками...';
BEGIN TRY
    DELETE FROM Provider_d WHERE ID_provider = 10;
    PRINT '✗ ПРОБЛЕМА: Триггер не сработал - поставщик с поставками удален!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Триггер заблокировал удаление - ' + ERROR_MESSAGE();
END CATCH;

-- Тест 2: Попытка удалить поставщика без поставок (должен быть принят)
PRINT 'Тест 2: Удаление поставщика без поставок...';

-- Сначала создаем тестового поставщика без поставок
INSERT INTO Provider_d (ID_provider, provider_name, adress, telephone_number, current_account) 
VALUES (66, 'Test Provider No Deliveries', 'Test Address', '999999999', 'test_no_deliveries@email.com');

BEGIN TRY
    DELETE FROM Provider_d WHERE ID_provider = 66;
    PRINT '✓ Успешно: Поставщик без поставок удален';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Состояние ПОСЛЕ теста
SELECT 'Состояние ПОСЛЕ теста (Provider_d):' as Info;
SELECT ID_provider, provider_name FROM Provider_d ORDER BY ID_provider;
------------------------------------------------------------------------------------------------
IF OBJECT_ID('trg_NoDeleteDress', 'TR') IS NOT NULL
    DROP TRIGGER trg_NoDeleteDress;
GO

CREATE TRIGGER trg_NoDeleteDress
ON Dress
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Delivery_document dd JOIN deleted d ON dd.ID_dress = d.ID_dress)
        OR EXISTS (SELECT 1 FROM Receipt r JOIN deleted d ON r.ID_dress = d.ID_dress)
        OR EXISTS (SELECT 1 FROM Accounting_journal aj JOIN deleted d ON aj.ID_dress = d.ID_dress)
        OR EXISTS (SELECT 1 FROM Order_c o JOIN deleted d ON o.ID_type_dress = d.ID_dress)
    BEGIN
        RAISERROR ('Cannot delete dress with linked data.', 16, 1);
        RETURN;
    END;

    DELETE FROM Dress WHERE ID_dress IN (SELECT ID_dress FROM deleted);
END;
GO
PRINT '=== ТЕСТ 14: Запрет удаления платья, если оно участвовало в операциях ===';

-- Состояние ДО теста
SELECT 'Состояние ДО теста (Dress):' as Info;
SELECT ID_dress, Name_dress FROM Dress ORDER BY ID_dress;

-- Проверяем связи платьев
SELECT 'Связи платьев в системе:' as Info;
SELECT 
    d.ID_dress,
    d.Name_dress,
    (SELECT COUNT(*) FROM Delivery_document WHERE ID_dress = d.ID_dress) as delivery_count,
    (SELECT COUNT(*) FROM Receipt WHERE ID_dress = d.ID_dress) as receipt_count,
    (SELECT COUNT(*) FROM Accounting_journal WHERE ID_dress = d.ID_dress) as journal_count
FROM Dress d
ORDER BY d.ID_dress;

-- Тест 1: Попытка удалить платье с поставками (должен быть отклонен)
PRINT 'Тест 1: Удаление платья с поставками...';
BEGIN TRY
    DELETE FROM Dress WHERE ID_dress = 1;
    PRINT '✗ ПРОБЛЕМА: Триггер не сработал - платье с поставками удалено!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Триггер заблокировал удаление - ' + ERROR_MESSAGE();
END CATCH;

-- Тест 2: Попытка удалить платье с чеками (должен быть отклонен)
PRINT 'Тест 2: Удаление платья с чеками...';
BEGIN TRY
    DELETE FROM Dress WHERE ID_dress = 2;
    PRINT '✗ ПРОБЛЕМА: Триггер не сработал - платье с чеками удалено!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Триггер заблокировал удаление - ' + ERROR_MESSAGE();
END CATCH;

-- Тест 3: Попытка удалить платье с записями в журнале (должен быть отклонен)
PRINT 'Тест 3: Удаление платья с записями в журнале...';
BEGIN TRY
    DELETE FROM Dress WHERE ID_dress = 3;
    PRINT '✗ ПРОБЛЕМА: Триггер не сработал - платье с записями в журнале удалено!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Триггер заблокировал удаление - ' + ERROR_MESSAGE();
END CATCH;

-- Тест 4: Удаление платья без связей (должен быть принят)
PRINT 'Тест 4: Удаление платья без связей...';

-- Сначала создаем тестовое платье без связей
INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress) 
VALUES (89, 'Test Dress No Links', 1000.00, 10, '2024-03-25', 10, 10, 'Test Color');

BEGIN TRY
    DELETE FROM Dress WHERE ID_dress = 69;
    PRINT '✓ Успешно: Платье без связей удалено';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Состояние ПОСЛЕ теста
SELECT 'Состояние ПОСЛЕ теста (Dress):' as Info;
SELECT ID_dress, Name_dress FROM Dress ORDER BY ID_dress;
--------------------------------------------------------------------------------
CREATE TABLE ErrorLog (
    ID INT IDENTITY PRIMARY KEY,
    ErrorMessage NVARCHAR(400),
    ErrorDate DATETIME DEFAULT GETDATE(),
    Operation NVARCHAR(100)
);
GO

IF OBJECT_ID('trg_LogRemainingsUpdate', 'TR') IS NOT NULL
    DROP TRIGGER trg_LogRemainingsUpdate;
GO

CREATE TRIGGER trg_LogRemainingsUpdate
ON Accounting_journal
AFTER UPDATE
AS
BEGIN
    IF UPDATE(remainings)
    BEGIN
        INSERT INTO ErrorLog (ErrorMessage, Operation)
        VALUES ('Attempted manual remainings update', 'UPDATE Accounting_journal');
    END
END;
GO

PRINT '=== ТЕСТ: Логирование попыток обновления остатков ===';

-- Состояние ДО теста
SELECT 'Состояние ДО теста (ErrorLog):' as Info;
SELECT * FROM ErrorLog;

SELECT 'Состояние ДО теста (Accounting_journal):' as Info;
SELECT * FROM Accounting_journal WHERE ID_dress = 21 AND month_number = 3;

-- Тест 1: Попытка ручного обновления остатков (должен залогировать)
PRINT 'Тест 1: Попытка ручного обновления остатков...';
BEGIN TRY
    UPDATE Accounting_journal 
    SET remainings = 50 
    WHERE ID_dress = 1 AND month_number = 3;
    PRINT '✗ ПРОБЛЕМА: Обновление прошло, но должно было быть заблокировано!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Обновление заблокировано - ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем лог
SELECT 'Состояние ПОСЛЕ теста (ErrorLog):' as Info;
SELECT * FROM ErrorLog;

-- Тест 2: Проверяем, что триггер срабатывает только при изменении remainings
PRINT 'Тест 2: Проверка других операций с Accounting_journal...';

-- Попробуем вставить новую запись (не должно логироваться)
PRINT 'Вставка новой записи в Accounting_journal...';
BEGIN TRY
    INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
    VALUES (6, 5, 10);
    PRINT '✓ Новая запись добавлена';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем лог после вставки
SELECT 'Лог после INSERT (не должно быть записей):' as Info;
SELECT * FROM ErrorLog WHERE Operation = 'INSERT Accounting_journal';

-- Тест 3: Еще одна попытка обновления (должен добавить новую запись в лог)
PRINT 'Тест 3: Еще одна попытка обновления остатков...';
BEGIN TRY
    UPDATE Accounting_journal 
    SET remainings = 60 
    WHERE ID_dress = 2 AND month_number = 3;
    PRINT '✗ ПРОБЛЕМА: Обновление прошло!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: Обновление заблокировано - ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем лог снова
SELECT 'Финальное состояние лога:' as Info;
SELECT * FROM ErrorLog ORDER BY ErrorDate;

-- Тест 4: Проверяем, что обновление других полей не логируется
PRINT 'Тест 4: Проверка обновления других полей...';

-- Сначала создадим тестовую запись
INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
VALUES (7, 5, 15);

-- Пробуем обновить month_number (не должно логироваться)
BEGIN TRY
    UPDATE Accounting_journal 
    SET month_number = 6 
    WHERE ID_dress = 7 AND month_number = 5;
    PRINT '✓ Обновление month_number выполнено';
END TRY
BEGIN CATCH
    PRINT '✗ Ошибка: ' + ERROR_MESSAGE();
END CATCH;

-- Проверяем, что в логе нет записей об этом обновлении
SELECT 'Проверка, что обновление month_number не залогировано:' as Info;
SELECT * FROM ErrorLog WHERE ID_dress IS NOT NULL; -- Эта проверка не сработает, т.к. в ErrorLog нет ID_dress

-- Очистка тестовых данных
DELETE FROM Accounting_journal WHERE ID_dress IN (6, 7);
----------------------------------------------------------------------------------------------------------------
-- Улучшенная версия SellDress с полной обработкой ошибок
CREATE OR ALTER PROCEDURE SellDress
(
    @ID_number char(10),
    @receipt_date date,
    @receipt_time time,
    @ID_dress smallint,
    @amount smallint,
    @register tinyint
)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @month tinyint = MONTH(@receipt_date);
        DECLARE @stock smallint;

        -- Проверка существования платья
        IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
        BEGIN
            RAISERROR('Платье не найдено', 16, 1);
            ROLLBACK;
            RETURN;
        END

        -- Если записи за месяц нет - создаем с нулевыми остатками
        IF NOT EXISTS (SELECT 1 FROM Accounting_journal WHERE ID_dress = @ID_dress AND month_number = @month)
        BEGIN
            INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
            VALUES (@ID_dress, @month, 0);
        END

        SELECT @stock = remainings
        FROM Accounting_journal
        WHERE ID_dress = @ID_dress AND month_number = @month;

        IF @stock < @amount
        BEGIN
            RAISERROR('Недостаточно платьев на складе', 16, 1);
            ROLLBACK;
            RETURN;
        END

        -- Проверка уникальности номера чека
        IF EXISTS (SELECT 1 FROM Receipt WHERE ID_number = @ID_number)
        BEGIN
            RAISERROR('Чек с таким номером уже существует', 16, 1);
            ROLLBACK;
            RETURN;
        END

        -- Создание чека
        INSERT INTO Receipt
        VALUES (@ID_number, @receipt_date, @receipt_time, @ID_dress, @amount, @register);

        -- Уменьшение остатков
        UPDATE Accounting_journal
        SET remainings = remainings - @amount
        WHERE ID_dress = @ID_dress AND month_number = @month;

        COMMIT TRANSACTION;
        
        PRINT 'Продажа успешно завершена. Создан чек: ' + @ID_number;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE ReturnDress
(
    @ID_receipt char(10)
)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @dress smallint;
        DECLARE @amount smallint;
        DECLARE @date date;
        DECLARE @month tinyint;

        SELECT 
            @dress = ID_dress,
            @amount = receipt_product_amount,
            @date = receipt_data
        FROM Receipt
        WHERE ID_number = @ID_receipt;

        IF @dress IS NULL
        BEGIN
            RAISERROR('Чек не найден', 16, 1);
            ROLLBACK;
            RETURN;
        END

        SET @month = MONTH(@date);

        -- Проверяем существование записи в Accounting_journal
        IF NOT EXISTS (SELECT 1 FROM Accounting_journal WHERE ID_dress = @dress AND month_number = @month)
        BEGIN
            -- Создаем запись если ее нет
            INSERT INTO Accounting_journal (ID_dress, month_number, remainings)
            VALUES (@dress, @month, @amount);
        END
        ELSE
        BEGIN
            -- Возврат товара на склад
            UPDATE Accounting_journal
            SET remainings = remainings + @amount
            WHERE ID_dress = @dress AND month_number = @month;
        END

        -- Удаление чека
        DELETE FROM Receipt WHERE ID_number = @ID_receipt;

        COMMIT TRANSACTION;
        
        PRINT 'Возврат успешно завершен. Чек ' + @ID_receipt + ' удален.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END;
GO

-- Проверим текущее состояние данных
PRINT '=== ТЕКУЩЕЕ СОСТОЯНИЕ ДАННЫХ ===';

SELECT 'Остатки в Accounting_journal:' as Info;
SELECT * FROM Accounting_journal ORDER BY ID_dress, month_number;

SELECT 'Существующие чеки:' as Info;
SELECT * FROM Receipt ORDER BY ID_number;

-- ТЕСТ 1: Продажа платья, которое ЕСТЬ в остатках
PRINT '=== ТЕСТ 1: ПРОДАЖА ПЛАТЬЯ С СУЩЕСТВУЮЩИМИ ОСТАТКАМИ ===';

EXEC SellDress 
    @ID_number = 'R011',
    @receipt_date = '2024-03-25',  -- Март (есть остатки)
    @receipt_time = '10:00:00',
    @ID_dress = 1,                 -- Платье с остатками в марте
    @amount = 5,
    @register = 1;

-- Проверяем результат
SELECT 'После продажи - чеки:' as Info;
SELECT * FROM Receipt WHERE ID_number = 'R011';

SELECT 'После продажи - остатки:' as Info;
SELECT * FROM Accounting_journal WHERE ID_dress = 1 AND month_number = 3;

-- ТЕСТ 2: Продажа платья, которого НЕТ в остатках за текущий месяц
PRINT '=== ТЕСТ 2: ПРОДАЖА ПЛАТЬЯ БЕЗ ЗАПИСИ В ОСТАТКАХ ===';

EXEC SellDress 
    @ID_number = 'R012',
    @receipt_date = '2024-03-25',
    @receipt_time = '11:00:00',
    @ID_dress = 6,                 -- Платье 6 нет в Accounting_journal за март
    @amount = 2,
    @register = 2;

-- Проверяем результат
SELECT 'После продажи платья 6 - чеки:' as Info;
SELECT * FROM Receipt WHERE ID_number = 'R012';

SELECT 'После продажи платья 6 - остатки:' as Info;
SELECT * FROM Accounting_journal WHERE ID_dress = 6 AND month_number = 3;

-- ТЕСТ 3: Возврат товара
PRINT '=== ТЕСТ 3: ВОЗВРАТ ТОВАРА ===';

EXEC ReturnDress @ID_receipt = 'R011';

-- Проверяем результат
SELECT 'После возврата - чеки (R011 должен быть удален):' as Info;
SELECT * FROM Receipt WHERE ID_number = 'R011';

SELECT 'После возврата - остатки (должны вернуться):' as Info;
SELECT * FROM Accounting_journal WHERE ID_dress = 1 AND month_number = 3;

-- ТЕСТ 4: Попытка продажи с недостаточным количеством
PRINT '=== ТЕСТ 4: ПРОДАЖА С НЕДОСТАТОЧНЫМ КОЛИЧЕСТВОМ ===';

BEGIN TRY
    EXEC SellDress 
        @ID_number = 'R013',
        @receipt_date = '2024-03-25',
        @receipt_time = '12:00:00',
        @ID_dress = 1,
        @amount = 100,              -- Слишком много
        @register = 1;
    PRINT '✗ Ошибка: продажа с недостаточным количеством прошла!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: ' + ERROR_MESSAGE();
END CATCH

-- ТЕСТ 5: Попытка продажи несуществующего платья
PRINT '=== ТЕСТ 5: ПРОДАЖА НЕСУЩЕСТВУЮЩЕГО ПЛАТЬЯ ===';

BEGIN TRY
    EXEC SellDress 
        @ID_number = 'R014',
        @receipt_date = '2024-03-25',
        @receipt_time = '13:00:00',
        @ID_dress = 999,            -- Не существует
        @amount = 1,
        @register = 1;
    PRINT '✗ Ошибка: продажа несуществующего платья прошла!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: ' + ERROR_MESSAGE();
END CATCH

-- ТЕСТ 6: Попытка возврата несуществующего чека
PRINT '=== ТЕСТ 6: ВОЗВРАТ НЕСУЩЕСТВУЮЩЕГО ЧЕКА ===';

BEGIN TRY
    EXEC ReturnDress @ID_receipt = 'R999';
    PRINT '✗ Ошибка: возврат несуществующего чека прошел!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: ' + ERROR_MESSAGE();
END CATCH
--------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE CancelOrder
(
    @ID_order smallint
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;

    -- Проверка существования заказа
    IF NOT EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order)
    BEGIN
        RAISERROR('Заказ не найден', 16, 1);
        ROLLBACK;
        RETURN;
    END

    -- Если нужно вернуть остатки по продажам, связанные с заказом,
    -- сюда можно добавить вызов ReturnDress для каждого соответствующего чека

    DELETE FROM Order_c WHERE ID_order = @ID_order;

    COMMIT TRANSACTION;
END;
GO

-- Проверим текущие заказы
PRINT '=== ТЕКУЩИЕ ЗАКАЗЫ ===';
SELECT * FROM Order_c ORDER BY ID_order;

-- ТЕСТ 1: Успешная отмена заказа
PRINT '=== ТЕСТ 1: УСПЕШНАЯ ОТМЕНА ЗАКАЗА ===';

EXEC CancelOrder @ID_order = 1;

-- Проверяем результат
SELECT 'Заказы после отмены заказа 1:' as Info;
SELECT * FROM Order_c ORDER BY ID_order;

-- ТЕСТ 2: Отмена несуществующего заказа
PRINT '=== ТЕСТ 2: ОТМЕНА НЕСУЩЕСТВУЮЩЕГО ЗАКАЗА ===';

BEGIN TRY
    EXEC CancelOrder @ID_order = 999;
    PRINT '✗ Ошибка: отмена несуществующего заказа прошла!';
END TRY
BEGIN CATCH
    PRINT '✓ Успешно: ' + ERROR_MESSAGE();
END CATCH

-- ТЕСТ 3: Массовая отмена нескольких заказов
PRINT '=== ТЕСТ 3: ОТМЕНА НЕСКОЛЬКИХ ЗАКАЗОВ ===';

-- Отменяем заказы 2 и 3
EXEC CancelOrder @ID_order = 2;
EXEC CancelOrder @ID_order = 3;

-- Проверяем результат
SELECT 'Заказы после отмены 2 и 3:' as Info;
SELECT * FROM Order_c ORDER BY ID_order;

-- ТЕСТ 4: Проверка транзакционной целостности
PRINT '=== ТЕСТ 4: ПРОВЕРКА ТРАНЗАКЦИОННОЙ ЦЕЛОСТНОСТИ ===';

-- Запоминаем количество заказов до теста
DECLARE @OrderCountBefore INT;
SELECT @OrderCountBefore = COUNT(*) FROM Order_c;
PRINT 'Заказов до теста: ' + CAST(@OrderCountBefore AS VARCHAR);

-- Пытаемся отменить заказ, которого нет (должна быть ошибка)
BEGIN TRY
    BEGIN TRANSACTION;
    
    -- Отменяем существующий заказ
    DELETE FROM Order_c WHERE ID_order = 4;
    
    -- Пытаемся отменить несуществующий (вызовет ошибку)
    DELETE FROM Order_c WHERE ID_order = 999;
    
    COMMIT TRANSACTION;
    PRINT '✗ Ошибка: транзакция завершилась успешно!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '✓ Успешно: транзакция откатилась из-за ошибки';
    
    -- Проверяем что заказ 4 не удалился
    DECLARE @OrderCountAfter INT;
    SELECT @OrderCountAfter = COUNT(*) FROM Order_c;
    
    IF @OrderCountBefore = @OrderCountAfter
        PRINT '✓ Целостность данных сохранена: количество заказов не изменилось';
    ELSE
        PRINT '✗ Ошибка целостности: количество заказов изменилось!';
END CATCH

-- Проверяем что заказ 4 действительно остался
SELECT 'Проверка заказа 4:' as Info;
SELECT * FROM Order_c WHERE ID_order = 4;
---------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_OrderCost
(
    @ID_dress smallint,
    @amount smallint
)
RETURNS decimal(10,2)
AS
BEGIN
    DECLARE @price decimal(10,2);

    SELECT @price = Price_dress
    FROM Dress
    WHERE ID_dress = @ID_dress;

    RETURN @price * @amount;
END;
GO


CREATE OR ALTER FUNCTION dbo.fn_OrderCost
(
    @ID_dress smallint,
    @amount smallint
)
RETURNS decimal(10,2)
AS
BEGIN
    DECLARE @price decimal(10,2);

    SELECT @price = Price_dress
    FROM Dress
    WHERE ID_dress = @ID_dress;

    RETURN @price * @amount;
END;
GO
PRINT '=== ТЕСТ 1.1: ФУНКЦИЯ СТОИМОСТИ ЗАКАЗА ===';

-- Тестируем для разных платьев и количеств
SELECT 
    d.ID_dress,
    d.Name_dress,
    d.Price_dress,
    dbo.fn_OrderCost(d.ID_dress, 1) as Cost1,
    dbo.fn_OrderCost(d.ID_dress, 2) as Cost2,
    dbo.fn_OrderCost(d.ID_dress, 5) as Cost5
FROM Dress d
WHERE d.ID_dress IN (1, 2, 3);

-- Тест с несуществующим платьем
SELECT dbo.fn_OrderCost(999, 1) as CostNonExistent;

CREATE OR ALTER FUNCTION dbo.fn_CheckStock
(
    @ID_dress smallint
)
RETURNS bit
AS
BEGIN
    DECLARE @stock smallint;
    
    SELECT @stock = ISNULL(SUM(remainings), 0)
    FROM Accounting_journal 
    WHERE ID_dress = @ID_dress;

    -- Используем CASE вместо IF
    RETURN CASE WHEN @stock > 0 THEN 1 ELSE 0 END;
END;
GO

PRINT '1. Функция проверки остатков:';
SELECT 
    d.ID_dress,
    d.Name_dress,
    dbo.fn_CheckStock(d.ID_dress) as InStock,
    (SELECT ISNULL(SUM(remainings), 0) FROM Accounting_journal WHERE ID_dress = d.ID_dress) as ActualStock
FROM Dress d
WHERE d.ID_dress IN (1, 2, 3, 6, 9)
ORDER BY d.ID_dress;

CREATE OR ALTER FUNCTION dbo.fn_BuyerOrders
(
    @ID_buyer smallint
)
RETURNS TABLE
AS
RETURN
(
    SELECT o.ID_order,
           o.Date_order,
           o.Status_order,
           d.Name_dress,
           d.Price_dress,
           d.Color_dress
    FROM Order_c o
    JOIN Dress d ON d.ID_type_dress = o.ID_type_dress
    WHERE o.ID_buyer = @ID_buyer
);
GO

PRINT '3. Функция заказов покупателя:';
SELECT * FROM dbo.fn_BuyerOrders(1);
SELECT * FROM dbo.fn_BuyerOrders(2);

CREATE OR ALTER FUNCTION dbo.fn_ProviderDeliveries
(
    @ID_provider smallint
)
RETURNS TABLE
AS
RETURN
(
    SELECT dd.ID_document,
           dd.Delivery_date,
           d.Name_dress,
           dd.product_amount
    FROM Delivery_document dd
    JOIN Dress d ON d.ID_dress = dd.ID_dress
    WHERE dd.ID_provider = @ID_provider
);
GO

PRINT '4. Функция поставок поставщика:';
SELECT * FROM dbo.fn_ProviderDeliveries(10);
SELECT * FROM dbo.fn_ProviderDeliveries(11);
-----------------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_DressSalesReport
(
    @ID_dress smallint,
    @startDate date,
    @endDate date
)
RETURNS @Result TABLE
(
    ReceiptID char(10),
    SaleDate date,
    Quantity smallint,
    TotalCost decimal(10,2)
)
AS
BEGIN
    INSERT INTO @Result
    SELECT r.ID_number,
           r.receipt_data,
           r.receipt_product_amount,
           dbo.fn_OrderCost(r.ID_dress, r.receipt_product_amount) AS TotalCost
    FROM Receipt r
    WHERE r.ID_dress = @ID_dress
      AND r.receipt_data BETWEEN @startDate AND @endDate;

    RETURN;
END;
GO

PRINT '5. Функция отчета по продажам:';
SELECT * FROM dbo.fn_DressSalesReport(1, '2024-01-01', '2024-03-31');
SELECT * FROM dbo.fn_DressSalesReport(2, '2024-03-01', '2024-03-31');
-------------------------------------------------------------------------------------------

-- Роль менеджера (полный доступ)
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'ManagerRole' AND type = 'R')
    CREATE ROLE ManagerRole;

-- Роль продавца
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'SellerRole' AND type = 'R')
    CREATE ROLE SellerRole;

-- Роль бухгалтера
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'AccountantRole' AND type = 'R')
    CREATE ROLE AccountantRole;

-- Роль аналитика (только чтение)
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'AnalystRole' AND type = 'R')
    CREATE ROLE AnalystRole;

PRINT 'Роли созданы успешно';

SELECT name FROM sys.procedures ORDER BY name

CREATE OR ALTER PROCEDURE AddProviderSafe
    @ID_provider SMALLINT, @provider_name VARCHAR(30),
    @adress VARCHAR(50), @telephone_number CHAR(9), @current_account CHAR(30)
AS BEGIN
    IF EXISTS (SELECT 1 FROM Provider_d WHERE ID_provider = @ID_provider)
        RAISERROR('Поставщик с таким ID уже существует.', 16, 1);
    ELSE IF EXISTS (SELECT 1 FROM Provider_d WHERE adress = @adress)
        RAISERROR('Такой адрес уже используется.', 16, 1);
    ELSE IF EXISTS (SELECT 1 FROM Provider_d WHERE current_account = @current_account)
        RAISERROR('Такой email/счёт уже используется.', 16, 1);
    ELSE
        INSERT INTO Provider_d VALUES
            (@ID_provider, @provider_name, @adress, @telephone_number, @current_account);
END
GO
 
CREATE OR ALTER PROCEDURE AddBuyerSafe
    @ID_buyer SMALLINT, @buyer_name VARCHAR(30), @adress_buyer VARCHAR(50),
    @buyer_telephone_number CHAR(9), @buyer_current_account CHAR(30)
AS BEGIN
    IF EXISTS (SELECT 1 FROM Buyer WHERE ID_buyer = @ID_buyer)
        RAISERROR('Покупатель с таким ID уже существует.', 16, 1);
    ELSE IF EXISTS (SELECT 1 FROM Buyer WHERE buyer_telephone_number = @buyer_telephone_number)
        RAISERROR('Такой телефон уже используется.', 16, 1);
    ELSE IF EXISTS (SELECT 1 FROM Buyer WHERE buyer_current_account = @buyer_current_account)
        RAISERROR('Такой email/счёт уже используется.', 16, 1);
    ELSE
        INSERT INTO Buyer VALUES
            (@ID_buyer, @buyer_name, @adress_buyer, @buyer_telephone_number, @buyer_current_account);
END
GO
 
CREATE OR ALTER PROCEDURE AddManufacturerSafe
    @ID_Manufacturer SMALLINT, @Manufacturer VARCHAR(30)
AS BEGIN
    IF EXISTS (SELECT 1 FROM Manufacturer WHERE ID_Manufacturer = @ID_Manufacturer)
        RAISERROR('Производитель с таким ID уже существует.', 16, 1);
    ELSE IF EXISTS (SELECT 1 FROM Manufacturer WHERE Manufacturer = @Manufacturer)
        RAISERROR('Такое название производителя уже существует.', 16, 1);
    ELSE
        INSERT INTO Manufacturer VALUES (@ID_Manufacturer, @Manufacturer);
END
GO
 
CREATE OR ALTER PROCEDURE AddDressMaterialSafe
    @ID_Material SMALLINT, @Material VARCHAR(50)
AS BEGIN
    IF EXISTS (SELECT 1 FROM Dress_Material WHERE ID_Material = @ID_Material)
        RAISERROR('Материал с таким ID уже существует.', 16, 1);
    ELSE IF EXISTS (SELECT 1 FROM Dress_Material WHERE Material = @Material)
        RAISERROR('Такой материал уже существует.', 16, 1);
    ELSE
        INSERT INTO Dress_Material VALUES (@ID_Material, @Material);
END
GO
 
CREATE OR ALTER PROCEDURE AddTypeOfDressSafe
    @ID_Type_of_dress SMALLINT, @Type_dress VARCHAR(50)
AS BEGIN
    IF EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_Type_of_dress)
        RAISERROR('Тип платья с таким ID уже существует.', 16, 1);
    ELSE IF EXISTS (SELECT 1 FROM Type_of_dress WHERE Type_dress = @Type_dress)
        RAISERROR('Такой тип платья уже существует.', 16, 1);
    ELSE
        INSERT INTO Type_of_dress VALUES (@ID_Type_of_dress, @Type_dress);
END
GO
 
CREATE OR ALTER PROCEDURE AddDressSafe
    @ID_dress SMALLINT, @Name_dress VARCHAR(50), @Price_dress DECIMAL(10,2),
    @ID_type_dress SMALLINT, @Date_of_manufactured DATE,
    @ID_Material SMALLINT, @ID_Manufacturer SMALLINT, @Color_dress VARCHAR(20)
AS BEGIN
    IF EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
        RAISERROR('Платье с таким ID уже существует.', 16, 1);
    ELSE IF NOT EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_type_dress)
        RAISERROR('Выбранный тип платья не найден.', 16, 1);
    ELSE IF NOT EXISTS (SELECT 1 FROM Dress_Material WHERE ID_Material = @ID_Material)
        RAISERROR('Выбранный материал не найден.', 16, 1);
    ELSE IF NOT EXISTS (SELECT 1 FROM Manufacturer WHERE ID_Manufacturer = @ID_Manufacturer)
        RAISERROR('Выбранный производитель не найден.', 16, 1);
    ELSE
        INSERT INTO Dress VALUES
            (@ID_dress, @Name_dress, @Price_dress, @ID_type_dress,
             @Date_of_manufactured, @ID_Material, @ID_Manufacturer, @Color_dress);
END
GO
 
CREATE OR ALTER PROCEDURE AddOrderSafe
    @ID_order SMALLINT, @ID_type_dress SMALLINT, @ID_buyer SMALLINT,
    @Date_order DATE, @Status_order VARCHAR(30)
AS BEGIN
    IF EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order)
        RAISERROR('Заказ с таким ID уже существует.', 16, 1);
    ELSE IF NOT EXISTS (SELECT 1 FROM Type_of_dress WHERE ID_Type_of_dress = @ID_type_dress)
        RAISERROR('Выбранный тип платья не найден.', 16, 1);
    ELSE IF NOT EXISTS (SELECT 1 FROM Buyer WHERE ID_buyer = @ID_buyer)
        RAISERROR('Выбранный покупатель не найден.', 16, 1);
    ELSE IF @Status_order NOT IN ('Arrived', 'On the road', 'In stock')
        RAISERROR('Недопустимый статус заказа.', 16, 1);
    ELSE
        INSERT INTO Order_c VALUES
            (@ID_order, @ID_type_dress, @ID_buyer, @Date_order, @Status_order);
END
GO
 
CREATE OR ALTER PROCEDURE AddDeliveryDocumentSafe
    @ID_document CHAR(10), @Delivery_date DATE, @ID_dress SMALLINT,
    @product_amount SMALLINT, @ID_provider SMALLINT
AS BEGIN
    IF EXISTS (SELECT 1 FROM Delivery_document WHERE ID_document = @ID_document)
        RAISERROR('Документ с таким номером уже существует.', 16, 1);
    ELSE IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
        RAISERROR('Выбранное платье не найдено.', 16, 1);
    ELSE IF NOT EXISTS (SELECT 1 FROM Provider_d WHERE ID_provider = @ID_provider)
        RAISERROR('Выбранный поставщик не найден.', 16, 1);
    ELSE IF @product_amount <= 0
        RAISERROR('Количество должно быть больше 0.', 16, 1);
    ELSE
        INSERT INTO Delivery_document VALUES
            (@ID_document, @Delivery_date, @ID_dress, @product_amount, @ID_provider);
END
GO
 
CREATE OR ALTER PROCEDURE AddAccountingJournalSafe
    @ID_dress SMALLINT, @month_number TINYINT, @remainings SMALLINT
AS BEGIN
    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
        RAISERROR('Выбранное платье не найдено.', 16, 1);
    ELSE IF @month_number < 1 OR @month_number > 12
        RAISERROR('Номер месяца должен быть от 1 до 12.', 16, 1);
    ELSE IF @remainings < 0
        RAISERROR('Остаток не может быть отрицательным.', 16, 1);
    ELSE
        INSERT INTO Accounting_journal VALUES (@ID_dress, @month_number, @remainings);
END
GO
 
CREATE OR ALTER PROCEDURE AddReceiptSafe
    @ID_number CHAR(10), @receipt_data DATE, @receipt_time TIME,
    @ID_dress SMALLINT, @receipt_product_amount SMALLINT, @register_number TINYINT
AS BEGIN
    IF EXISTS (SELECT 1 FROM Receipt WHERE ID_number = @ID_number)
        RAISERROR('Чек с таким номером уже существует.', 16, 1);
    ELSE IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
        RAISERROR('Выбранное платье не найдено.', 16, 1);
    ELSE IF @receipt_product_amount <= 0
        RAISERROR('Количество должно быть больше 0.', 16, 1);
    ELSE IF @register_number <= 0
        RAISERROR('Недопустимый номер кассы.', 16, 1);
    ELSE
        INSERT INTO Receipt VALUES
            (@ID_number, @receipt_data, @receipt_time,
             @ID_dress, @receipt_product_amount, @register_number);
END
GO

CREATE OR ALTER TRIGGER trg_NoDeleteDress
ON Dress
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Delivery_document dd JOIN deleted d ON dd.ID_dress = d.ID_dress)
    OR EXISTS (SELECT 1 FROM Receipt r JOIN deleted d ON r.ID_dress = d.ID_dress)
    OR EXISTS (SELECT 1 FROM Accounting_journal aj JOIN deleted d ON aj.ID_dress = d.ID_dress)
    BEGIN
        RAISERROR ('Невозможно удалить платье — оно используется в поставках, чеках или журнале.', 16, 1);
        RETURN;
    END;

    DELETE FROM Dress WHERE ID_dress IN (SELECT ID_dress FROM deleted);
END;
GO

-- 1. Создаём таблицу пользователей
CREATE TABLE users (
    id_user   INT PRIMARY KEY IDENTITY(1,1),
    username  NVARCHAR(50)  NOT NULL UNIQUE,
    password  NVARCHAR(100) NOT NULL,
    id_role   INT NOT NULL DEFAULT 2,
    CONSTRAINT FK_users_roles FOREIGN KEY (id_role) REFERENCES roles(id_role)
);

-- 2. Добавляем админа и обычного пользователя
INSERT INTO users (username, password, id_role) VALUES
    ('admin', 'admin123', 1),  -- роль admin
    ('user',  'user123',  2);  -- роль user

-- 3. Проверка
SELECT u.username, r.role_name
FROM users u
JOIN roles r ON u.id_role = r.id_role;

-- 1. Таблица ролей
CREATE TABLE roles (
    id_role   INT PRIMARY KEY IDENTITY(1,1),
    role_name VARCHAR(20) NOT NULL UNIQUE  -- 'admin' или 'user'
);

-- 2. Заполняем роли
INSERT INTO roles (role_name) VALUES ('admin'), ('user');

-- 3. Добавляем поле роли в таблицу users
ALTER TABLE users
ADD id_role INT NOT NULL DEFAULT 2;  -- по умолчанию 'user'

-- 4. Внешний ключ
ALTER TABLE users
ADD CONSTRAINT FK_users_roles
FOREIGN KEY (id_role) REFERENCES roles(id_role);

-- 5. Назначаем первого пользователя (id=1) администратором
UPDATE users SET id_role = 1 WHERE id_user = 1;

-- 6. Проверка
SELECT u.name, u.email, r.role_name
FROM users u
JOIN roles r ON u.id_role = r.id_role;



SELECT ID_dress, Name_dress FROM Dress ORDER BY ID_dress;

ALTER TABLE Dress
ADD ImagePath VARCHAR(200) NULL;

UPDATE Dress SET ImagePath = 'Images/1.jpg' WHERE ID_dress = 1;
UPDATE Dress SET ImagePath = 'Images/2.jpg' WHERE ID_dress = 2;
UPDATE Dress SET ImagePath = 'Images/3.jpg' WHERE ID_dress = 3;
UPDATE Dress SET ImagePath = 'Images/4.jpg' WHERE ID_dress = 4;
UPDATE Dress SET ImagePath = 'Images/5.jpg' WHERE ID_dress = 5;
UPDATE Dress SET ImagePath = 'Images/6.jpg' WHERE ID_dress = 6;
UPDATE Dress SET ImagePath = 'Images/7.jpg' WHERE ID_dress = 7;
UPDATE Dress SET ImagePath = 'Images/8.jpg' WHERE ID_dress = 8;
UPDATE Dress SET ImagePath = 'Images/9.jpg' WHERE ID_dress = 9;
UPDATE Dress SET ImagePath = 'Images/10.jpg' WHERE ID_dress = 10;




DELETE FROM Accounting_journal WHERE ID_dress IN (
    SELECT ID_dress FROM Dress WHERE Name_dress LIKE 'Test%' OR Name_dress = 'Royal Shine'
);
DELETE FROM Dress WHERE Name_dress LIKE 'Test%' OR Name_dress = 'Royal Shine';
SELECT ID_dress, Name_dress, ImagePath FROM Dress ORDER BY ID_dress;

DELETE FROM Accounting_journal WHERE ID_dress IN (
    SELECT ID_dress FROM Dress WHERE Name_dress IN ('Unique Test Dress', 'Ribka')
);
DELETE FROM Receipt WHERE ID_dress IN (
    SELECT ID_dress FROM Dress WHERE Name_dress IN ('Unique Test Dress', 'Ribka')
);
DELETE FROM Delivery_document WHERE ID_dress IN (
    SELECT ID_dress FROM Dress WHERE Name_dress IN ('Unique Test Dress', 'Ribka')
);
DELETE FROM Dress WHERE Name_dress IN ('Unique Test Dress', 'Ribka');

SELECT ID_dress, Name_dress, ImagePath FROM Dress WHERE ID_dress = 1;

UPDATE Dress SET Name_dress = 'Royal Majesty' WHERE ID_dress = 7;
UPDATE Dress SET Name_dress = 'Graceful Elegance' WHERE ID_dress = 1;

SELECT ID_dress, Name_dress, ImagePath FROM Dress ORDER BY ID_dress;

-- Удаляем дубли
DELETE FROM Accounting_journal WHERE ID_dress IN (12, 22, 23, 24);
DELETE FROM Dress WHERE ID_dress IN (12, 22, 23, 24);

-- Восстанавливаем Royal Majesty
INSERT INTO Dress (ID_dress, Name_dress, Price_dress, ID_type_dress, Date_of_manufactured, ID_Material, ID_Manufacturer, Color_dress, ImagePath)
VALUES (7, 'Royal Majesty', 2500.00, 16, '2024-04-20', 16, 16, 'Ivory', 'Images/7.jpg');

CREATE TABLE Payment (
    ID_payment   INT IDENTITY PRIMARY KEY,
    ID_order     SMALLINT NOT NULL FOREIGN KEY REFERENCES Order_c(ID_order),
    Amount       DECIMAL(10,2) NOT NULL,
    Method       VARCHAR(10) NOT NULL CHECK (Method IN ('Cash', 'Card')),
    Status       VARCHAR(20) NOT NULL DEFAULT 'Pending'
                 CHECK (Status IN ('Pending', 'Paid', 'Cancelled')),
    Payment_date DATETIME NOT NULL DEFAULT GETDATE()
);

SELECT * FROM Payment;

-- Проверь тип ID_order в таблице Order_c
SELECT COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Order_c' AND COLUMN_NAME = 'ID_order';

SELECT * FROM Payment;



SELECT * FROM Payment;

SELECT DB_NAME();

USE Uchet______weddingdresses;
GO

CREATE TABLE Payment (
    ID_payment   INT IDENTITY PRIMARY KEY,
    ID_order     SMALLINT NOT NULL FOREIGN KEY REFERENCES Order_c(ID_order),
    Amount       DECIMAL(10,2) NOT NULL,
    Method       VARCHAR(10) NOT NULL CHECK (Method IN ('Cash', 'Card')),
    Status       VARCHAR(20) NOT NULL DEFAULT 'Pending'
                 CHECK (Status IN ('Pending', 'Paid', 'Cancelled')),
    Payment_date DATETIME NOT NULL DEFAULT GETDATE()
);
GO

SELECT * FROM Payment;

USE Uchet______weddingdresses;
GO
SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME IN ('Order_c', 'Buyer')
ORDER BY TABLE_NAME, ORDINAL_POSITION;

SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME IN ('Dress', 'Type_dress')
ORDER BY TABLE_NAME, ORDINAL_POSITION;

SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME LIKE '%type%' OR TABLE_NAME LIKE '%Type%';

SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Type_of_dress';

-- Поставки для всех платьев (по 10 штук каждого)
INSERT INTO Delivery_document (ID_document, Delivery_date, ID_dress, product_amount, ID_provider)
VALUES 
('D_R01', GETDATE(), 1,  10, 10),
('D_R02', GETDATE(), 2,  10, 11),
('D_R03', GETDATE(), 3,  10, 12),
('D_R04', GETDATE(), 4,  10, 13),
('D_R05', GETDATE(), 5,  10, 14),
('D_R06', GETDATE(), 6,  10, 15),
('D_R07', GETDATE(), 7,  10, 16),
('D_R08', GETDATE(), 8,  10, 17),
('D_R09', GETDATE(), 9,  10, 18),
('D_R10', GETDATE(), 10, 10, 19);

SELECT d.Name_dress, aj.month_number, aj.remainings
FROM Accounting_journal aj
JOIN Dress d ON d.ID_dress = aj.ID_dress
ORDER BY aj.ID_dress;

-- Проверь есть ли уже админ
SELECT * FROM users WHERE id_role = 1;


USE Uchet______weddingdresses;
GO
SELECT ID_order, Status_order, Date_order
FROM Order_c
WHERE ID_buyer = 12
ORDER BY ID_order;

-- Удаляем платежи для мусорных заказов
DELETE FROM Payment WHERE ID_order IN (
    101,102,103,104,105,106,107,108,109,110,
    111,112,113,115,116,118,119,120,124,126
);

-- Удаляем сами заказы
DELETE FROM Order_c WHERE ID_order IN (
    101,102,103,104,105,106,107,108,109,110,
    111,112,113,115,116,118,119,120,124,126
);

SELECT ID_order, Status_order FROM Order_c WHERE ID_buyer = 12;
-- Удаляем платежи
DELETE FROM Payment WHERE ID_order IN (100, 117);

-- Удаляем заказы
DELETE FROM Order_c WHERE ID_order IN (100, 117);

-- ============================================
-- 1. СОЗДАНИЕ РЕЗЕРВНОЙ КОПИИ
-- ============================================

-- Создаём папку для бэкапа (если не существует)
EXEC xp_cmdshell 'mkdir "C:\Projects\WeddingDresses\Backup"';

-- Создаём резервную копию
BACKUP DATABASE Uchet______weddingdresses
TO DISK = 'C:\Projects\WeddingDresses\Backup\WeddingDresses_backup.bak'
WITH 
    FORMAT,                          -- перезаписать если файл существует
    MEDIANAME = 'WeddingDressesBackup',
    NAME = 'Full Backup of Uchet______weddingdresses',
    DESCRIPTION = 'Резервная копия базы данных свадебных платьев',
    STATS = 10;                      -- показывать прогресс каждые 10%

GO

-- ============================================
-- 2. ПРОВЕРКА ЦЕЛОСТНОСТИ РЕЗЕРВНОЙ КОПИИ
-- ============================================

RESTORE VERIFYONLY
FROM DISK = 'C:\Projects\WeddingDresses\Backup\WeddingDresses_backup.bak';

GO

-- ============================================
-- 3. ПРОСМОТР СОДЕРЖИМОГО ФАЙЛА БЭКАПА
-- ============================================

RESTORE HEADERONLY
FROM DISK = 'C:\Projects\WeddingDresses\Backup\WeddingDresses_backup.bak';

GO

-- ============================================
-- 4. ВОССТАНОВЛЕНИЕ (если понадобится)
-- ============================================

-- Сначала переключаемся на master
USE master;
GO

-- Отключаем все активные подключения к БД
ALTER DATABASE Uchet______weddingdresses
SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

-- Восстанавливаем из бэкапа
RESTORE DATABASE Uchet______weddingdresses
FROM DISK = 'C:\Projects\WeddingDresses\Backup\WeddingDresses_backup.bak'
WITH REPLACE,    -- заменить существующую БД
     RECOVERY,   -- перевести БД в рабочий режим после восстановления
     STATS = 10;
GO

-- Возвращаем многопользовательский режим
ALTER DATABASE Uchet______weddingdresses
SET MULTI_USER;
GO

-- Проверяем что всё восстановилось
USE Uchet______weddingdresses;
SELECT 'Таблица' = TABLE_NAME, 
       'Записей' = (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = t.TABLE_NAME)
FROM INFORMATION_SCHEMA.TABLES t
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

BACKUP DATABASE Uchet______weddingdresses
TO DISK = 'C:\Backup\WeddingDresses_backup.bak'
WITH FORMAT, STATS = 10;
GO

-- 1. Проверка что файл не повреждён
RESTORE VERIFYONLY
FROM DISK = 'C:\Backup\WeddingDresses_backup.bak';
GO

-- 2. Просмотр информации о бэкапе
RESTORE HEADERONLY
FROM DISK = 'C:\Backup\WeddingDresses_backup.bak';
GO

-- 1. Переключаемся на master
USE master;
GO

-- 2. Отключаем все подключения к БД
ALTER DATABASE Uchet______weddingdresses
SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

-- 3. Восстанавливаем
RESTORE DATABASE Uchet______weddingdresses
FROM DISK = 'C:\Backup\WeddingDresses_backup.bak'
WITH REPLACE, RECOVERY, STATS = 10;
GO

-- 4. Возвращаем обычный режим
ALTER DATABASE Uchet______weddingdresses
SET MULTI_USER;
GO

-- 5. Проверяем что всё на месте
USE Uchet______weddingdresses;
GO

SELECT TABLE_NAME, 
       (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = t.TABLE_NAME) AS Columns_count
FROM INFORMATION_SCHEMA.TABLES t
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;


use Uchet______weddingdresses
go
-- Добавляем поставки для всех 10 платьев по 10 штук
INSERT INTO Delivery_document (ID_document, Delivery_date, ID_dress, product_amount, ID_provider)
VALUES 
('D_N01', GETDATE(), 1,  10, 10),
('D_N02', GETDATE(), 2,  10, 11),
('D_N03', GETDATE(), 3,  10, 12),
('D_N04', GETDATE(), 4,  10, 13),
('D_N05', GETDATE(), 5,  10, 14),
('D_N06', GETDATE(), 6,  10, 15),
('D_N07', GETDATE(), 7,  10, 16),
('D_N08', GETDATE(), 8,  10, 17),
('D_N09', GETDATE(), 9,  10, 18),
('D_N10', GETDATE(), 10, 10, 19);

SELECT d.Name_dress, aj.month_number, aj.remainings
FROM Accounting_journal aj
JOIN Dress d ON d.ID_dress = aj.ID_dress
ORDER BY aj.ID_dress;

SELECT d.Name_dress, ISNULL(SUM(aj.remainings), 0) AS stock
FROM Dress d
LEFT JOIN Accounting_journal aj ON aj.ID_dress = d.ID_dress
GROUP BY d.ID_dress, d.Name_dress
ORDER BY d.ID_dress;

INSERT INTO Delivery_document (ID_document, Delivery_date, ID_dress, product_amount, ID_provider)
VALUES ('D_N11', GETDATE(), 6, 10, 15);














USE Uchet______weddingdresses;
GO

-- =============================================
-- 1. Добавить колонку ID_receipt в Order_c
--    (нужна для привязки чека к заказу)
-- =============================================
ALTER TABLE Order_c
ADD ID_receipt CHAR(10) NULL
    FOREIGN KEY REFERENCES Receipt(ID_number);
GO

-- =============================================
-- 2. Обновить SellDress — добавить параметр @ID_order
--    (у тебя старая версия без него)
-- =============================================
CREATE OR ALTER PROCEDURE SellDress
    @ID_number    NVARCHAR(10),
    @receipt_date DATE,
    @receipt_time NVARCHAR(8),
    @ID_dress     SMALLINT,
    @amount       SMALLINT,
    @register     TINYINT,
    @ID_order     SMALLINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        RAISERROR(N'Выбранное платье не найдено в базе.', 16, 1);
        RETURN;
    END

    IF @ID_order IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order)
        BEGIN
            RAISERROR(N'Выбранный заказ не найден в базе.', 16, 1);
            RETURN;
        END
        IF EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order AND ID_receipt IS NOT NULL)
        BEGIN
            RAISERROR(N'Этот заказ уже закрыт чеком.', 16, 1);
            RETURN;
        END
    END

    INSERT INTO Receipt (ID_number, receipt_data, receipt_time,
                         ID_dress, receipt_product_amount, register_number)
    VALUES (@ID_number, @receipt_date, @receipt_time,
            @ID_dress, @amount, @register);

    IF @ID_order IS NOT NULL
    BEGIN
        UPDATE Order_c
        SET ID_receipt = @ID_number
        WHERE ID_order = @ID_order;
    END
END
GO

USE Uchet______weddingdresses;
GO

CREATE OR ALTER PROCEDURE SellDress
    @ID_number    NVARCHAR(10),
    @receipt_date DATE,
    @receipt_time NVARCHAR(8),
    @ID_dress     SMALLINT,
    @amount       SMALLINT,
    @register     TINYINT,
    @ID_order     SMALLINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        RAISERROR(N'Выбранное платье не найдено в базе.', 16, 1);
        RETURN;
    END

    IF @ID_order IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order)
        BEGIN
            RAISERROR(N'Выбранный заказ не найден в базе.', 16, 1);
            RETURN;
        END
        IF EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order AND ID_receipt IS NOT NULL)
        BEGIN
            RAISERROR(N'Этот заказ уже закрыт чеком.', 16, 1);
            RETURN;
        END
    END

    INSERT INTO Receipt (ID_number, receipt_data, receipt_time,
                         ID_dress, receipt_product_amount, register_number)
    VALUES (@ID_number, @receipt_date, @receipt_time,
            @ID_dress, @amount, @register);

    IF @ID_order IS NOT NULL
    BEGIN
        UPDATE Order_c
        SET ID_receipt = @ID_number
        WHERE ID_order = @ID_order;
    END
END
GO

USE Uchet______weddingdresses;
GO

CREATE OR ALTER PROCEDURE GetAllDressesWithStock
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.ID_dress,
           d.Name_dress,
           d.Price_dress,
           d.Date_of_manufactured,
           d.Color_dress,
           m.Manufacturer,
           mat.Material,
           t.Type_dress,
           ISNULL(d.ImagePath, ''),
           ISNULL((SELECT SUM(remainings)
                   FROM Accounting_journal
                   WHERE ID_dress = d.ID_dress), 0) AS Stock
    FROM Dress d
    LEFT JOIN Manufacturer   m   ON d.ID_Manufacturer = m.ID_Manufacturer
    LEFT JOIN Dress_Material mat ON d.ID_Material      = mat.ID_Material
    LEFT JOIN Type_of_dress  t   ON d.ID_type_dress    = t.ID_Type_of_dress;
END
GO


USE Uchet______weddingdresses;
GO

-- Авторизация: возвращает role_name если логин/пароль совпадают
CREATE OR ALTER PROCEDURE LoginUser
    @login    NVARCHAR(50),
    @password NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.role_name, u.id_user
    FROM users u
    JOIN roles r ON u.id_role = r.id_role
    WHERE u.username = @login AND u.password = @password;
END
GO

-- Получить ID покупателя по email/логину
CREATE OR ALTER PROCEDURE GetBuyerIdByEmail
    @email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID_buyer
    FROM Buyer
    WHERE buyer_current_account = @email;
END
GO

USE Uchet______weddingdresses;
GO

CREATE OR ALTER PROCEDURE GetDressView AS BEGIN
    SELECT d.ID_dress, d.Name_dress, d.Price_dress, d.Date_of_manufactured,
           d.Color_dress, m.Manufacturer, mat.Material AS Dress_Material, t.Type_dress
    FROM Dress d
    LEFT JOIN Manufacturer   m   ON d.ID_Manufacturer = m.ID_Manufacturer
    LEFT JOIN Dress_Material mat ON d.ID_Material      = mat.ID_Material
    LEFT JOIN Type_of_dress  t   ON d.ID_type_dress    = t.ID_Type_of_dress
END
GO

CREATE OR ALTER PROCEDURE GetOrderView AS BEGIN
    SELECT o.ID_order, b.buyer_name, t.Type_dress, o.Date_order, o.Status_order
    FROM Order_c o
    LEFT JOIN Buyer         b ON o.ID_buyer      = b.ID_buyer
    LEFT JOIN Type_of_dress t ON o.ID_type_dress = t.ID_Type_of_dress
END
GO

CREATE OR ALTER PROCEDURE GetDeliveryView AS BEGIN
    SELECT dd.ID_document, dd.Delivery_date, d.Name_dress,
           dd.product_amount, p.provider_name
    FROM Delivery_document dd
    LEFT JOIN Dress      d ON dd.ID_dress    = d.ID_dress
    LEFT JOIN Provider_d p ON dd.ID_provider = p.ID_provider
END
GO

CREATE OR ALTER PROCEDURE GetAccountingJournalView AS BEGIN
    SELECT d.Name_dress, aj.month_number, aj.remainings
    FROM Accounting_journal aj
    LEFT JOIN Dress d ON aj.ID_dress = d.ID_dress
END
GO

CREATE OR ALTER PROCEDURE GetReceiptView AS BEGIN
    SELECT r.ID_number, r.receipt_data, r.receipt_time,
           d.Name_dress, r.receipt_product_amount, r.register_number
    FROM Receipt r
    LEFT JOIN Dress d ON r.ID_dress = d.ID_dress
END
GO

CREATE OR ALTER PROCEDURE GetPaymentView AS BEGIN
    SELECT p.ID_payment, o.ID_order, b.buyer_name,
           p.Amount, p.Method, p.Status, p.Payment_date
    FROM Payment p
    JOIN Order_c o ON p.ID_order = o.ID_order
    JOIN Buyer   b ON o.ID_buyer = b.ID_buyer
END
GO


-- Получить тип платья по ID
CREATE OR ALTER PROCEDURE GetDressTypeId
    @id SMALLINT
AS
BEGIN
    SELECT ID_type_dress FROM Dress WHERE ID_dress = @id
END
GO

-- Следующий ID для заказа
CREATE OR ALTER PROCEDURE GetNextOrderId
AS
BEGIN
    SELECT ISNULL(MAX(ID_order), 0) + 1 FROM Order_c
END
GO

-- Создать заказ
CREATE OR ALTER PROCEDURE CreateOrder
    @id    SMALLINT,
    @type  SMALLINT,
    @buyer SMALLINT,
    @date  DATE
AS
BEGIN
    INSERT INTO Order_c (ID_order, ID_type_dress, ID_buyer, Date_order, Status_order)
    VALUES (@id, @type, @buyer, @date, 'On the road')
END
GO

-- Создать запись оплаты
CREATE OR ALTER PROCEDURE CreatePayment
    @order  SMALLINT,
    @amount DECIMAL(10,2),
    @method VARCHAR(10)
AS
BEGIN
    INSERT INTO Payment (ID_order, Amount, Method, Status)
    VALUES (@order, @amount, @method, 'Paid')
END
GO


CREATE OR ALTER PROCEDURE GetBuyerInfo @id SMALLINT AS
BEGIN
    SELECT buyer_name, buyer_current_account,
           buyer_telephone_number, adress_buyer
    FROM Buyer WHERE ID_buyer = @id
END
GO

CREATE OR ALTER PROCEDURE GetBuyerOrders @id SMALLINT AS
BEGIN
    SELECT o.ID_order, t.Type_dress AS DressName, t.Type_dress,
           o.Date_order, o.Status_order,
           ISNULL(p.Method, '—') AS Method,
           ISNULL(p.Amount, 0)   AS Amount
    FROM Order_c o
    LEFT JOIN Type_of_dress t ON t.ID_Type_of_dress = o.ID_type_dress
    LEFT JOIN Payment       p ON p.ID_order         = o.ID_order
    WHERE o.ID_buyer = @id
    ORDER BY o.Date_order DESC
END
GO

CREATE OR ALTER PROCEDURE UpdateBuyerProfile
    @id SMALLINT, @name VARCHAR(30), @phone CHAR(9), @address VARCHAR(50)
AS
BEGIN
    UPDATE Buyer
    SET buyer_name = @name, buyer_telephone_number = @phone, adress_buyer = @address
    WHERE ID_buyer = @id
END
GO


-- Проверка занятости логина
CREATE OR ALTER PROCEDURE CheckUsernameExists
    @username NVARCHAR(50)
AS
BEGIN
    SELECT COUNT(*) FROM users WHERE username = @username
END
GO

-- Следующий ID покупателя
CREATE OR ALTER PROCEDURE GetNextBuyerId
AS
BEGIN
    SELECT ISNULL(MAX(ID_buyer), 0) + 1 FROM Buyer
END
GO

-- Регистрация пользователя
CREATE OR ALTER PROCEDURE RegisterUser
    @username NVARCHAR(50),
    @password NVARCHAR(100)
AS
BEGIN
    INSERT INTO users (username, password, id_role)
    VALUES (@username, @password, 2)
END
GO

use Uchet______weddingdresses
go

EXEC sp_helptext 'GetBuyerIdByEmail'

CREATE OR ALTER PROCEDURE GetBuyerIdByEmail
    @email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID_buyer
    FROM Buyer
    WHERE buyer_current_account = @email
       OR buyer_current_account = (
           SELECT TOP 1 username 
           FROM users 
           WHERE username = @email
       )
END

CREATE OR ALTER PROCEDURE GetBuyerIdByEmail
    @email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Сначала пробуем найти напрямую по email
    IF EXISTS (SELECT 1 FROM Buyer WHERE buyer_current_account = @email)
    BEGIN
        SELECT ID_buyer FROM Buyer WHERE buyer_current_account = @email;
        RETURN;
    END
    
    -- Если не нашли — ищем через users по логину
    -- users.username = логин, связь через порядок регистрации
    SELECT TOP 1 b.ID_buyer
    FROM Buyer b
    INNER JOIN users u ON u.id_user = (
        SELECT TOP 1 id_user FROM users 
        WHERE username = @email
    )
    WHERE b.ID_buyer = (
        SELECT ISNULL(MAX(ID_buyer), 0) 
        FROM Buyer 
        WHERE ID_buyer <= u.id_user + 10
    )
END
use Uchet______weddingdresses
go

ALTER TABLE users ADD ID_buyer SMALLINT NULL
FOREIGN KEY REFERENCES Buyer(ID_buyer);
CREATE OR ALTER PROCEDURE RegisterUser
    @username NVARCHAR(50),
    @password NVARCHAR(100),
    @id_buyer SMALLINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO users (username, password, id_role, ID_buyer)
    VALUES (@username, @password, 2, @id_buyer);
END

using var cmdUser = new SqlCommand("RegisterUser", conn, tx);
cmdUser.CommandType = System.Data.CommandType.StoredProcedure;
cmdUser.Parameters.AddWithValue("@username", username);
cmdUser.Parameters.AddWithValue("@password", password);
cmdUser.Parameters.AddWithValue("@id_buyer", (short)newId);
cmdUser.ExecuteNonQuery();

CREATE OR ALTER PROCEDURE GetBuyerIdByEmail
    @email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID_buyer FROM users WHERE username = @email;
END

CREATE OR ALTER PROCEDURE GetBuyerIdByEmail
    @email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(u.ID_buyer, 0)
    FROM users u
    WHERE u.username = @email;
END

use Uchet______weddingdresses
go

-- Замени 'твой_логин' на реальный логин нового пользователя
SELECT u.username, u.id_role, u.ID_buyer, b.buyer_name
FROM users u
LEFT JOIN Buyer b ON b.ID_buyer = u.ID_buyer
WHERE u.username = 'anaiva1';

use Uchet______weddingdresses
go


CREATE OR ALTER PROCEDURE RegisterUser
    @username NVARCHAR(50),
    @password NVARCHAR(100),
    @id_buyer SMALLINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO users (username, password, id_role, ID_buyer)
    VALUES (@username, @password, 2, @id_buyer);
END

use Uchet______weddingdresses
go

-- Найди его ID_buyer
SELECT ID_buyer FROM Buyer WHERE buyer_current_account = (
    SELECT TOP 1 buyer_current_account FROM Buyer 
    WHERE buyer_name = 'anaiva'  -- или какое имя вводила при регистрации
);

-- Потом обнови
UPDATE users SET ID_buyer = (
    SELECT ID_buyer FROM Buyer WHERE buyer_name = 'anaiva'
) WHERE username = 'anaiva1';

SELECT u.username, u.ID_buyer, b.buyer_name
FROM users u
LEFT JOIN Buyer b ON b.ID_buyer = u.ID_buyer
WHERE u.username = 'anaiva1';

-- 1. Посмотри что в users
SELECT username, ID_buyer FROM users WHERE username = 'anaiva1';

-- 2. Посмотри ID покупателя
SELECT ID_buyer, buyer_name, buyer_current_account FROM Buyer WHERE buyer_name LIKE '%ana%';

-- 3. Исправь (подставь нужный ID)
UPDATE users SET ID_buyer = 12 WHERE username = 'anaiva1';

CREATE PROCEDURE DeletePaymentSafe
    @ID_payment INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Payment WHERE ID_payment = @ID_payment)
    BEGIN RAISERROR('Платёж не найден.', 16, 1); RETURN; END
    DELETE FROM Payment WHERE ID_payment = @ID_payment;
END
GO

CREATE OR ALTER PROCEDURE DeletePaymentSafe
    @ID_payment INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Payment WHERE ID_payment = @ID_payment)
    BEGIN
        RAISERROR('Платёж не найден.', 16, 1);
        RETURN;
    END

    -- Проверяем статус заказа
    IF EXISTS (
        SELECT 1 FROM Payment p
        JOIN Order_c o ON o.ID_order = p.ID_order
        WHERE p.ID_payment = @ID_payment
          AND o.Status_order = 'Arrived'
    )
    BEGIN
        RAISERROR('Нельзя удалить платёж — заказ уже получен.', 16, 1);
        RETURN;
    END

    DELETE FROM Payment WHERE ID_payment = @ID_payment;
    PRINT 'Платёж удалён.';
END
GO

ALTER TABLE Buyer ADD PhotoPath VARCHAR(200) NULL;
GO

CREATE OR ALTER PROCEDURE UpdateBuyerProfile
    @id SMALLINT, @name VARCHAR(30), @phone CHAR(9), 
    @address VARCHAR(50), @photo VARCHAR(200) = NULL
AS
BEGIN
    UPDATE Buyer
    SET buyer_name = @name,
        buyer_telephone_number = @phone,
        adress_buyer = @address,
        PhotoPath = ISNULL(@photo, PhotoPath)
    WHERE ID_buyer = @id
END
GO

CREATE OR ALTER PROCEDURE GetBuyerInfo @id SMALLINT AS
BEGIN
    SELECT buyer_name, buyer_current_account,
           buyer_telephone_number, adress_buyer, PhotoPath
    FROM Buyer WHERE ID_buyer = @id
END
GO


ALTER TABLE Buyer ADD PhotoPath VARCHAR(200) NULL;
GO

CREATE OR ALTER PROCEDURE GetBuyerInfo @id SMALLINT AS
BEGIN
    SELECT buyer_name, buyer_current_account,
           buyer_telephone_number, adress_buyer, PhotoPath
    FROM Buyer WHERE ID_buyer = @id
END
GO


-- Смотрим какие типы есть в заказах
SELECT DISTINCT o.ID_type_dress, t.Type_dress
FROM Order_c o
JOIN Type_of_dress t ON t.ID_Type_of_dress = o.ID_type_dress
ORDER BY t.Type_dress;

-- Смотрим есть ли платья с этими типами
SELECT t.Type_dress, COUNT(d.ID_dress) as dress_count, AVG(d.Price_dress) as avg_price
FROM Type_of_dress t
LEFT JOIN Dress d ON d.ID_type_dress = t.ID_Type_of_dress
GROUP BY t.Type_dress
ORDER BY t.Type_dress;


SELECT d.ID_dress, d.Name_dress, d.ID_type_dress, t.Type_dress
FROM Dress d
JOIN Type_of_dress t ON t.ID_Type_of_dress = d.ID_type_dress
ORDER BY d.ID_dress;


-- Обновляем типы платьев согласно их названиям
UPDATE Dress SET ID_type_dress = 10 WHERE ID_dress = 1;   -- Heavenly Elegance → Romantic A-Line
UPDATE Dress SET ID_type_dress = 11 WHERE ID_dress = 2;  -- Fairy Tale Princess → Ball Gown
UPDATE Dress SET ID_type_dress = 12 WHERE ID_dress = 3;  -- Romantic Mermaid → Mermaid
UPDATE Dress SET ID_type_dress = 13 WHERE ID_dress = 4;  -- Modern Chic → Sheath
UPDATE Dress SET ID_type_dress = 14 WHERE ID_dress = 5;  -- Vintage Classic → Trumpet
UPDATE Dress SET ID_type_dress = 15 WHERE ID_dress = 6;  -- Ethereal Dream → Tea-Length
UPDATE Dress SET ID_type_dress = 16 WHERE ID_dress = 7;  -- Royal Majesty → Empire Waist
UPDATE Dress SET ID_type_dress = 17 WHERE ID_dress = 8;  -- Bohemian Beauty → Fit and Flare
UPDATE Dress SET ID_type_dress = 18 WHERE ID_dress = 9;  -- Minimalist Glam → Slip Dress
UPDATE Dress SET ID_type_dress = 19 WHERE ID_dress = 10; -- Timeless Grace → Column

SELECT * FROM Receipt ORDER BY receipt_data DESC;
SELECT * FROM Order_c ORDER BY Date_order DESC;


USE Uchet______weddingdresses;
GO

-- 1. Таблица позиций заказа
CREATE TABLE Order_Item (
    ID_item  INT IDENTITY PRIMARY KEY,
    ID_order SMALLINT NOT NULL FOREIGN KEY REFERENCES Order_c(ID_order),
    ID_dress SMALLINT NOT NULL FOREIGN KEY REFERENCES Dress(ID_dress),
    Quantity SMALLINT NOT NULL DEFAULT 1 CHECK (Quantity > 0),
    Price    DECIMAL(10,2) NOT NULL CHECK (Price >= 0)
);
GO

-- 2. Индекс для быстрого поиска позиций по заказу
CREATE INDEX idx_orderitem_order ON Order_Item(ID_order);
GO

CREATE OR ALTER PROCEDURE GetBuyerOrders
    @id SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    -- Заголовки заказов
    SELECT
        o.ID_order,
        o.Date_order,
        o.Status_order,
        ISNULL(p.Method, '—') AS Method,
        ISNULL(p.Amount, 0)   AS Amount
    FROM Order_c o
    LEFT JOIN Payment p ON p.ID_order = o.ID_order
    WHERE o.ID_buyer = @id
    ORDER BY o.Date_order DESC;
END
GO

-- Позиции конкретного заказа (новая)
CREATE OR ALTER PROCEDURE GetOrderItems
    @id_order SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        oi.ID_item,
        d.Name_dress  AS DressName,
        t.Type_dress  AS TypeName,
        oi.Quantity,
        oi.Price,
        oi.Quantity * oi.Price AS Subtotal
    FROM Order_Item oi
    JOIN Dress          d ON d.ID_dress          = oi.ID_dress
    JOIN Type_of_dress  t ON t.ID_Type_of_dress  = d.ID_type_dress
    WHERE oi.ID_order = @id_order;
END
GO


use Uchet______weddingdresses
go

CREATE OR ALTER PROCEDURE SellDress
    @ID_number    NVARCHAR(10),
    @receipt_date DATE,
    @receipt_time NVARCHAR(8),
    @ID_dress     SMALLINT,
    @amount       SMALLINT,
    @register     TINYINT,
    @ID_order     SMALLINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Dress WHERE ID_dress = @ID_dress)
    BEGIN
        RAISERROR(N'Выбранное платье не найдено в базе.', 16, 1);
        RETURN;
    END

    IF @ID_order IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Order_c WHERE ID_order = @ID_order)
        BEGIN
            RAISERROR(N'Выбранный заказ не найден в базе.', 16, 1);
            RETURN;
        END
    END

    -- чек создаётся только если его ещё нет
    IF NOT EXISTS (
        SELECT 1
        FROM Receipt
        WHERE ID_number = @ID_number
    )
    BEGIN
        INSERT INTO Receipt
        (
            ID_number,
            receipt_data,
            receipt_time,
            ID_dress,
            receipt_product_amount,
            register_number
        )
        VALUES
        (
            @ID_number,
            @receipt_date,
            @receipt_time,
            @ID_dress,
            @amount,
            @register
        );

        IF @ID_order IS NOT NULL
        BEGIN
            UPDATE Order_c
            SET ID_receipt = @ID_number
            WHERE ID_order = @ID_order;
        END
    END
END
GO


DROP TABLE Receipt;

EXEC sp_help 'Receipt';

use Uchet______weddingdresses
go

use Uchet______weddingdresses
go

CREATE OR ALTER PROCEDURE AddOrderSafe
(
    @ID_order SMALLINT,
    @ID_type_dress SMALLINT,
    @ID_buyer SMALLINT,
    @ID_dress SMALLINT,
    @Quantity INT,
    @Date_order DATE,
    @Status_order VARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    -- создаем заказ
    INSERT INTO Order_c
    (
        ID_order,
        ID_type_dress,
        ID_buyer,
        Date_order,
        Status_order
    )
    VALUES
    (
        @ID_order,
        @ID_type_dress,
        @ID_buyer,
        @Date_order,
        @Status_order
    );

    -- добавляем товар
    INSERT INTO Order_Item
    (
        ID_order,
        ID_dress,
        Quantity,
        Price
    )
    VALUES
    (
        @ID_order,
        @ID_dress,
        @Quantity,
        (
            SELECT Price_dress
            FROM Dress
            WHERE ID_dress = @ID_dress
        )
    );
END

CREATE OR ALTER PROCEDURE GetBuyerOrders
    @id SMALLINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        o.ID_order,
        o.Date_order,
        o.Status_order,
        ISNULL(p.Method, '—')                        AS Method,
        ISNULL(p.Amount, SUM(oi.Quantity * oi.Price)) AS Amount
    FROM Order_c o
    LEFT JOIN Payment    p  ON p.ID_order  = o.ID_order
    LEFT JOIN Order_Item oi ON oi.ID_order = o.ID_order
    WHERE o.ID_buyer = @id
    GROUP BY o.ID_order, o.Date_order, o.Status_order, p.Method, p.Amount
    ORDER BY o.Date_order DESC;
END

EXEC GetOrderView;