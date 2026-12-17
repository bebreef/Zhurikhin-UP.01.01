-- Выполнить в SSMS на новом экземпляре или в пустой базе [26.11]. Учетные записи демонстрационные.
IF DB_ID(N'26.11') IS NULL CREATE DATABASE [26.11];
GO
USE [26.11];
GO
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.[Roles$]') IS NOT NULL THROW 50001, N'База уже заполнена. Выберите пустую базу.', 1;
BEGIN TRANSACTION;
CREATE TABLE dbo.[Roles$] (
    [ID] float NOT NULL PRIMARY KEY,
    [RoleName] nvarchar(255) NULL
);
INSERT dbo.[Roles$] VALUES (1, N'Администратор');
INSERT dbo.[Roles$] VALUES (2, N'Менеджер');
INSERT dbo.[Roles$] VALUES (3, N'Авторизованный клиент');
CREATE TABLE dbo.[Users$] (
    [ID] float NOT NULL PRIMARY KEY,
    [RoleID] float NULL,
    [FullName] nvarchar(255) NULL,
    [Login] nvarchar(255) NULL,
    [Password] nvarchar(255) NULL
);
INSERT dbo.[Users$] VALUES (1, 1, N'Пользователь 1', N'demo1', N'Example-1');
INSERT dbo.[Users$] VALUES (2, 1, N'Пользователь 2', N'demo2', N'Example-2');
INSERT dbo.[Users$] VALUES (3, 1, N'Пользователь 3', N'demo3', N'Example-3');
INSERT dbo.[Users$] VALUES (4, 2, N'Пользователь 4', N'demo4', N'Example-4');
INSERT dbo.[Users$] VALUES (5, 2, N'Пользователь 5', N'demo5', N'Example-5');
INSERT dbo.[Users$] VALUES (6, 2, N'Пользователь 6', N'demo6', N'Example-6');
INSERT dbo.[Users$] VALUES (7, 3, N'Пользователь 7', N'demo7', N'Example-7');
INSERT dbo.[Users$] VALUES (8, 3, N'Пользователь 8', N'demo8', N'Example-8');
INSERT dbo.[Users$] VALUES (9, 3, N'Пользователь 9', N'demo9', N'Example-9');
INSERT dbo.[Users$] VALUES (10, 3, N'Пользователь 10', N'demo10', N'Example-10');
CREATE TABLE dbo.[Categories$] (
    [ID] float NOT NULL PRIMARY KEY,
    [CategoryName] nvarchar(255) NULL
);
INSERT dbo.[Categories$] VALUES (1, N'Женская обувь');
INSERT dbo.[Categories$] VALUES (2, N'Мужская обувь');
CREATE TABLE dbo.[Manufacturers$] (
    [ID] float NOT NULL PRIMARY KEY,
    [ManufacturerName] nvarchar(255) NULL
);
INSERT dbo.[Manufacturers$] VALUES (1, N'Kari');
INSERT dbo.[Manufacturers$] VALUES (2, N'Marco Tozzi');
INSERT dbo.[Manufacturers$] VALUES (3, N'Рос');
INSERT dbo.[Manufacturers$] VALUES (4, N'Rieker');
INSERT dbo.[Manufacturers$] VALUES (5, N'Alessio Nesca');
INSERT dbo.[Manufacturers$] VALUES (6, N'CROSBY');
CREATE TABLE dbo.[Types$] (
    [ID] float NOT NULL PRIMARY KEY,
    [TypeName] nvarchar(255) NULL
);
INSERT dbo.[Types$] VALUES (1, N'Ботинки');
INSERT dbo.[Types$] VALUES (2, N'Туфли');
INSERT dbo.[Types$] VALUES (3, N'Кроссовки');
INSERT dbo.[Types$] VALUES (4, N'Полуботинки');
INSERT dbo.[Types$] VALUES (5, N'Кеды');
INSERT dbo.[Types$] VALUES (6, N'Тапочки');
INSERT dbo.[Types$] VALUES (7, N'Сапоги');
CREATE TABLE dbo.[Suppliers$] (
    [ID] float NOT NULL PRIMARY KEY,
    [SupplierName] nvarchar(255) NULL
);
INSERT dbo.[Suppliers$] VALUES (1, N'Kari');
INSERT dbo.[Suppliers$] VALUES (2, N'Обувь для вас');
CREATE TABLE dbo.[Sizes$] (
    [ID] float NOT NULL PRIMARY KEY,
    [Size] float NULL
);
INSERT dbo.[Sizes$] VALUES (1, 36);
INSERT dbo.[Sizes$] VALUES (2, 36.5);
INSERT dbo.[Sizes$] VALUES (3, 37);
INSERT dbo.[Sizes$] VALUES (4, 37.5);
INSERT dbo.[Sizes$] VALUES (5, 38);
INSERT dbo.[Sizes$] VALUES (6, 38.5);
INSERT dbo.[Sizes$] VALUES (7, 39);
INSERT dbo.[Sizes$] VALUES (8, 39.5);
INSERT dbo.[Sizes$] VALUES (9, 40);
INSERT dbo.[Sizes$] VALUES (10, 40.5);
INSERT dbo.[Sizes$] VALUES (11, 41);
INSERT dbo.[Sizes$] VALUES (12, 41.5);
INSERT dbo.[Sizes$] VALUES (13, 42);
INSERT dbo.[Sizes$] VALUES (14, 42.5);
INSERT dbo.[Sizes$] VALUES (15, 43);
INSERT dbo.[Sizes$] VALUES (16, 43.5);
INSERT dbo.[Sizes$] VALUES (17, 44);
INSERT dbo.[Sizes$] VALUES (18, 44.5);
INSERT dbo.[Sizes$] VALUES (19, 45);
CREATE TABLE dbo.[Products$] (
    [ID] float NOT NULL PRIMARY KEY,
    [Article] nvarchar(255) NULL,
    [TypeID] float NULL,
    [MeasurementUnit] nvarchar(255) NULL,
    [Price] float NULL,
    [SupplierID] float NULL,
    [ManufacturerID] float NULL,
    [CategoryID] float NULL,
    [Discount] float NULL,
    [Description] nvarchar(255) NULL,
    [Photo] nvarchar(255) NULL
);
INSERT dbo.[Products$] VALUES (1, N'А112Т4', 1, N'шт.', 4990, 1, 1, 1, 3, N'Женские Ботинки демисезонные kari', N'1.jpg');
INSERT dbo.[Products$] VALUES (2, N'F635R4', 1, N'шт.', 3244, 2, 2, 1, 2, N'Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый', N'2.jpg');
INSERT dbo.[Products$] VALUES (3, N'H782T5', 2, N'шт.', 4499, 1, 1, 2, 4, N'Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный', N'3.jpg');
INSERT dbo.[Products$] VALUES (4, N'G783F5', 1, N'шт.', 5900, 1, 3, 2, 2, N'Мужские ботинки Рос-Обувь кожаные с натуральным мехом', N'4.jpg');
INSERT dbo.[Products$] VALUES (5, N'J384T6', 1, N'шт.', 3800, 2, 4, 2, 2, N'B3430/14 Полуботинки мужские Rieker', N'5.jpg');
INSERT dbo.[Products$] VALUES (6, N'D572U8', 3, N'шт.', 4100, 2, 3, 2, 3, N'129615-4 Кроссовки мужские', N'6.jpg');
INSERT dbo.[Products$] VALUES (7, N'F572H7', 2, N'шт.', 2700, 1, 2, 1, 2, N'Туфли Marco Tozzi женские летние, размер 39, цвет черный', N'7.jpg');
INSERT dbo.[Products$] VALUES (8, N'D329H3', 4, N'шт.', 1890, 2, 5, 1, 4, N'Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый', N'8.jpg');
INSERT dbo.[Products$] VALUES (9, N'B320R5', 2, N'шт.', 4300, 1, 4, 1, 2, N'Туфли Rieker женские демисезонные, размер 41, цвет коричневый', N'9.jpg');
INSERT dbo.[Products$] VALUES (10, N'G432E4', 2, N'шт.', 2800, 1, 1, 1, 3, N'Туфли kari женские TR-YR-413017, размер 37, цвет: черный', N'10.jpg');
INSERT dbo.[Products$] VALUES (11, N'S213E3', 4, N'шт.', 2156, 2, 6, 2, 3, N'407700/01-01 Полуботинки мужские CROSBY', NULL);
INSERT dbo.[Products$] VALUES (12, N'E482R4', 4, N'шт.', 1800, 1, 1, 1, 2, N'Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный', NULL);
INSERT dbo.[Products$] VALUES (13, N'S634B5', 5, N'шт.', 5500, 2, 6, 2, 3, N'Кеды Caprice мужские демисезонные, размер 42, цвет черный', NULL);
INSERT dbo.[Products$] VALUES (14, N'K345R4', 4, N'шт.', 2100, 2, 6, 2, 2, N'407700/01-02 Полуботинки мужские CROSBY', NULL);
INSERT dbo.[Products$] VALUES (15, N'O754F4', 2, N'шт.', 5400, 2, 4, 1, 4, N'Туфли женские демисезонные Rieker артикул 55073-68/37', NULL);
INSERT dbo.[Products$] VALUES (16, N'G531F4', 1, N'шт.', 6600, 1, 1, 1, 12, N'Ботинки женские зимние ROMER арт. 893167-01 Черный', NULL);
INSERT dbo.[Products$] VALUES (17, N'J542F5', 6, N'шт.', 500, 1, 1, 2, 13, N'Тапочки мужские Арт.70701-55-67син р.41', NULL);
INSERT dbo.[Products$] VALUES (18, N'B431R5', 1, N'шт.', 2700, 2, 4, 2, 2, N'Мужские кожаные ботинки/мужские ботинки', NULL);
INSERT dbo.[Products$] VALUES (19, N'P764G4', 2, N'шт.', 6800, 1, 6, 1, 15, N'Туфли женские, ARGO, размер 38', NULL);
INSERT dbo.[Products$] VALUES (20, N'C436G5', 1, N'шт.', 10200, 1, 5, 1, 15, N'Ботинки женские, ARGO, размер 40', NULL);
INSERT dbo.[Products$] VALUES (21, N'F427R5', 1, N'шт.', 11800, 2, 4, 1, 15, N'Ботинки на молнии с декоративной пряжкой FRAU', NULL);
INSERT dbo.[Products$] VALUES (22, N'N457T5', 4, N'шт.', 4600, 1, 6, 1, 3, N'Полуботинки Ботинки черные зимние, мех', N'11.jpg');
INSERT dbo.[Products$] VALUES (23, N'D364R4', 2, N'шт.', 12400, 1, 1, 1, 16, N'Туфли Luiza Belly женские Kate-lazo черные из натуральной замши', NULL);
INSERT dbo.[Products$] VALUES (24, N'S326R5', 6, N'шт.', 9900, 2, 6, 2, 17, N'Мужские кожаные тапочки "Профиль С.Дали"', NULL);
INSERT dbo.[Products$] VALUES (25, N'L754R4', 4, N'шт.', 1700, 1, 1, 1, 2, N'Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный', NULL);
INSERT dbo.[Products$] VALUES (26, N'M542T5', 3, N'шт.', 2800, 2, 4, 2, 18, N'Кроссовки мужские TOFA', NULL);
INSERT dbo.[Products$] VALUES (27, N'D268G5', 2, N'шт.', 4399, 2, 4, 1, 3, N'Туфли Rieker женские демисезонные, размер 36, цвет коричневый', NULL);
INSERT dbo.[Products$] VALUES (28, N'T324F5', 7, N'шт.', 4699, 1, 6, 1, 2, N'Сапоги замша Цвет: синий', N'12.jpg');
INSERT dbo.[Products$] VALUES (29, N'K358H6', 6, N'шт.', 599, 1, 4, 2, 20, N'Тапочки мужские син р.41', NULL);
INSERT dbo.[Products$] VALUES (30, N'H535R5', 1, N'шт.', 2300, 2, 4, 1, 2, N'Женские Ботинки демисезонные', NULL);
CREATE TABLE dbo.[ProductSizes$] (
    [ID] float NOT NULL PRIMARY KEY,
    [ProductID] float NULL,
    [SizeID] float NULL,
    [StockQuantity] float NULL
);
INSERT dbo.[ProductSizes$] VALUES (1, 1, 3, 2);
INSERT dbo.[ProductSizes$] VALUES (2, 1, 5, 4);
INSERT dbo.[ProductSizes$] VALUES (3, 1, 1, 10);
INSERT dbo.[ProductSizes$] VALUES (4, 1, 2, 5);
INSERT dbo.[ProductSizes$] VALUES (5, 2, 5, 5);
INSERT dbo.[ProductSizes$] VALUES (6, 2, 7, 8);
INSERT dbo.[ProductSizes$] VALUES (7, 2, 3, 5);
INSERT dbo.[ProductSizes$] VALUES (8, 2, 4, 5);
INSERT dbo.[ProductSizes$] VALUES (9, 3, 13, 2);
INSERT dbo.[ProductSizes$] VALUES (10, 3, 15, 3);
INSERT dbo.[ProductSizes$] VALUES (11, 3, 9, 5);
INSERT dbo.[ProductSizes$] VALUES (12, 3, 17, 5);
INSERT dbo.[ProductSizes$] VALUES (13, 4, 11, 3);
INSERT dbo.[ProductSizes$] VALUES (14, 4, 13, 5);
INSERT dbo.[ProductSizes$] VALUES (15, 4, 14, 5);
INSERT dbo.[ProductSizes$] VALUES (16, 4, 19, 5);
INSERT dbo.[ProductSizes$] VALUES (17, 5, 13, 6);
INSERT dbo.[ProductSizes$] VALUES (18, 5, 15, 10);
INSERT dbo.[ProductSizes$] VALUES (19, 5, 17, 5);
INSERT dbo.[ProductSizes$] VALUES (20, 5, 19, 10);
INSERT dbo.[ProductSizes$] VALUES (21, 6, 11, 2);
INSERT dbo.[ProductSizes$] VALUES (22, 6, 17, 4);
INSERT dbo.[ProductSizes$] VALUES (23, 6, 9, 5);
INSERT dbo.[ProductSizes$] VALUES (24, 6, 14, 10);
INSERT dbo.[ProductSizes$] VALUES (25, 7, 5, 6);
INSERT dbo.[ProductSizes$] VALUES (26, 7, 7, 8);
INSERT dbo.[ProductSizes$] VALUES (27, 7, 6, 5);
INSERT dbo.[ProductSizes$] VALUES (28, 7, 8, 5);
INSERT dbo.[ProductSizes$] VALUES (29, 8, 3, 4);
INSERT dbo.[ProductSizes$] VALUES (30, 8, 2, 5);
INSERT dbo.[ProductSizes$] VALUES (31, 8, 7, 10);
INSERT dbo.[ProductSizes$] VALUES (32, 9, 9, 2);
INSERT dbo.[ProductSizes$] VALUES (33, 9, 11, 4);
INSERT dbo.[ProductSizes$] VALUES (34, 9, 2, 10);
INSERT dbo.[ProductSizes$] VALUES (35, 9, 6, 10);
INSERT dbo.[ProductSizes$] VALUES (36, 10, 3, 10);
INSERT dbo.[ProductSizes$] VALUES (37, 10, 5, 5);
INSERT dbo.[ProductSizes$] VALUES (38, 10, 1, 5);
INSERT dbo.[ProductSizes$] VALUES (39, 10, 10, 10);
INSERT dbo.[ProductSizes$] VALUES (40, 11, 11, 3);
INSERT dbo.[ProductSizes$] VALUES (41, 11, 13, 3);
INSERT dbo.[ProductSizes$] VALUES (42, 11, 10, 10);
INSERT dbo.[ProductSizes$] VALUES (43, 11, 15, 5);
INSERT dbo.[ProductSizes$] VALUES (44, 12, 9, 6);
INSERT dbo.[ProductSizes$] VALUES (45, 12, 11, 8);
INSERT dbo.[ProductSizes$] VALUES (46, 12, 1, 5);
INSERT dbo.[ProductSizes$] VALUES (47, 12, 2, 10);
INSERT dbo.[ProductSizes$] VALUES (48, 13, 13, 0);
INSERT dbo.[ProductSizes$] VALUES (49, 13, 10, 5);
INSERT dbo.[ProductSizes$] VALUES (50, 13, 12, 10);
INSERT dbo.[ProductSizes$] VALUES (51, 14, 15, 3);
INSERT dbo.[ProductSizes$] VALUES (52, 14, 13, 10);
INSERT dbo.[ProductSizes$] VALUES (53, 14, 17, 5);
INSERT dbo.[ProductSizes$] VALUES (54, 15, 3, 9);
INSERT dbo.[ProductSizes$] VALUES (55, 15, 5, 9);
INSERT dbo.[ProductSizes$] VALUES (56, 15, 8, 5);
INSERT dbo.[ProductSizes$] VALUES (57, 15, 11, 10);
INSERT dbo.[ProductSizes$] VALUES (58, 16, 5, 4);
INSERT dbo.[ProductSizes$] VALUES (59, 16, 7, 5);
INSERT dbo.[ProductSizes$] VALUES (60, 16, 2, 5);
INSERT dbo.[ProductSizes$] VALUES (61, 16, 3, 5);
INSERT dbo.[ProductSizes$] VALUES (62, 17, 11, 0);
INSERT dbo.[ProductSizes$] VALUES (63, 17, 16, 10);
INSERT dbo.[ProductSizes$] VALUES (64, 17, 17, 5);
INSERT dbo.[ProductSizes$] VALUES (65, 18, 13, 5);
INSERT dbo.[ProductSizes$] VALUES (66, 18, 9, 5);
INSERT dbo.[ProductSizes$] VALUES (67, 18, 15, 5);
INSERT dbo.[ProductSizes$] VALUES (68, 19, 5, 10);
INSERT dbo.[ProductSizes$] VALUES (69, 19, 7, 5);
INSERT dbo.[ProductSizes$] VALUES (70, 19, 8, 10);
INSERT dbo.[ProductSizes$] VALUES (71, 19, 9, 5);
INSERT dbo.[ProductSizes$] VALUES (72, 20, 7, 4);
INSERT dbo.[ProductSizes$] VALUES (73, 20, 9, 5);
INSERT dbo.[ProductSizes$] VALUES (74, 20, 4, 5);
INSERT dbo.[ProductSizes$] VALUES (75, 20, 6, 10);
INSERT dbo.[ProductSizes$] VALUES (76, 21, 3, 5);
INSERT dbo.[ProductSizes$] VALUES (77, 21, 5, 6);
INSERT dbo.[ProductSizes$] VALUES (78, 21, 9, 5);
INSERT dbo.[ProductSizes$] VALUES (79, 21, 10, 10);
INSERT dbo.[ProductSizes$] VALUES (80, 22, 5, 6);
INSERT dbo.[ProductSizes$] VALUES (81, 22, 7, 7);
INSERT dbo.[ProductSizes$] VALUES (82, 22, 3, 10);
INSERT dbo.[ProductSizes$] VALUES (83, 22, 4, 10);
INSERT dbo.[ProductSizes$] VALUES (84, 23, 3, 5);
INSERT dbo.[ProductSizes$] VALUES (85, 23, 8, 10);
INSERT dbo.[ProductSizes$] VALUES (86, 23, 11, 5);
INSERT dbo.[ProductSizes$] VALUES (87, 24, 13, 7);
INSERT dbo.[ProductSizes$] VALUES (88, 24, 15, 8);
INSERT dbo.[ProductSizes$] VALUES (89, 24, 11, 5);
INSERT dbo.[ProductSizes$] VALUES (90, 24, 18, 5);
INSERT dbo.[ProductSizes$] VALUES (91, 25, 5, 7);
INSERT dbo.[ProductSizes$] VALUES (92, 25, 2, 5);
INSERT dbo.[ProductSizes$] VALUES (93, 25, 3, 10);
INSERT dbo.[ProductSizes$] VALUES (94, 26, 13, 3);
INSERT dbo.[ProductSizes$] VALUES (95, 26, 10, 10);
INSERT dbo.[ProductSizes$] VALUES (96, 26, 19, 10);
INSERT dbo.[ProductSizes$] VALUES (97, 27, 1, 6);
INSERT dbo.[ProductSizes$] VALUES (98, 27, 3, 6);
INSERT dbo.[ProductSizes$] VALUES (99, 27, 7, 5);
INSERT dbo.[ProductSizes$] VALUES (100, 27, 10, 5);
INSERT dbo.[ProductSizes$] VALUES (101, 28, 5, 5);
INSERT dbo.[ProductSizes$] VALUES (102, 28, 6, 10);
INSERT dbo.[ProductSizes$] VALUES (103, 28, 10, 5);
INSERT dbo.[ProductSizes$] VALUES (104, 29, 11, 2);
INSERT dbo.[ProductSizes$] VALUES (105, 29, 14, 5);
INSERT dbo.[ProductSizes$] VALUES (106, 29, 16, 10);
INSERT dbo.[ProductSizes$] VALUES (107, 30, 3, 3);
INSERT dbo.[ProductSizes$] VALUES (108, 30, 5, 4);
INSERT dbo.[ProductSizes$] VALUES (109, 30, 1, 5);
INSERT dbo.[ProductSizes$] VALUES (110, 30, 7, 5);
CREATE TABLE dbo.[Statuses$] (
    [ID] float NOT NULL PRIMARY KEY,
    [StatusName] nvarchar(255) NULL
);
INSERT dbo.[Statuses$] VALUES (1, N'Завершен');
INSERT dbo.[Statuses$] VALUES (2, N'Новый');
CREATE TABLE dbo.[PVZs$] (
    [ID] float NOT NULL PRIMARY KEY,
    [Postcode] float NULL,
    [Address] nvarchar(255) NULL
);
INSERT dbo.[PVZs$] VALUES (1, 420151, N'г. Лесной, ул. Вишневая, 32');
INSERT dbo.[PVZs$] VALUES (2, 125061, N'г. Лесной, ул. Подгорная, 8');
INSERT dbo.[PVZs$] VALUES (3, 630370, N'г. Лесной, ул. Шоссейная, 24');
INSERT dbo.[PVZs$] VALUES (4, 400562, N'г. Лесной, ул. Зеленая, 32');
INSERT dbo.[PVZs$] VALUES (5, 614510, N'г. Лесной, ул. Маяковского, 47');
INSERT dbo.[PVZs$] VALUES (6, 410542, N'г. Лесной, ул. Светлая, 46');
INSERT dbo.[PVZs$] VALUES (7, 620839, N'г. Лесной, ул. Цветочная, 8');
INSERT dbo.[PVZs$] VALUES (8, 443890, N'г. Лесной, ул. Коммунистическая, 1');
INSERT dbo.[PVZs$] VALUES (9, 603379, N'г. Лесной, ул. Спортивная, 46');
INSERT dbo.[PVZs$] VALUES (10, 603721, N'г. Лесной, ул. Гоголя, 41');
INSERT dbo.[PVZs$] VALUES (11, 410172, N'г. Лесной, ул. Северная, 13');
INSERT dbo.[PVZs$] VALUES (12, 614611, N'г. Лесной, ул. Молодежная, 50');
INSERT dbo.[PVZs$] VALUES (13, 454311, N'г.Лесной, ул. Новая, 19');
INSERT dbo.[PVZs$] VALUES (14, 660007, N'г.Лесной, ул. Октябрьская, 19');
INSERT dbo.[PVZs$] VALUES (15, 603036, N'г. Лесной, ул. Садовая, 4');
INSERT dbo.[PVZs$] VALUES (16, 394060, N'г.Лесной, ул. Фрунзе, 43');
INSERT dbo.[PVZs$] VALUES (17, 410661, N'г. Лесной, ул. Школьная, 50');
INSERT dbo.[PVZs$] VALUES (18, 625590, N'г. Лесной, ул. Коммунистическая, 20');
INSERT dbo.[PVZs$] VALUES (19, 625683, N'г. Лесной, ул. 8 Марта');
INSERT dbo.[PVZs$] VALUES (20, 450983, N'г.Лесной, ул. Комсомольская, 26');
INSERT dbo.[PVZs$] VALUES (21, 394782, N'г. Лесной, ул. Чехова, 3');
INSERT dbo.[PVZs$] VALUES (22, 603002, N'г. Лесной, ул. Дзержинского, 28');
INSERT dbo.[PVZs$] VALUES (23, 450558, N'г. Лесной, ул. Набережная, 30');
INSERT dbo.[PVZs$] VALUES (24, 344288, N'г. Лесной, ул. Чехова, 1');
INSERT dbo.[PVZs$] VALUES (25, 614164, N'г.Лесной,  ул. Степная, 30');
INSERT dbo.[PVZs$] VALUES (26, 394242, N'г. Лесной, ул. Коммунистическая, 43');
INSERT dbo.[PVZs$] VALUES (27, 660540, N'г. Лесной, ул. Солнечная, 25');
INSERT dbo.[PVZs$] VALUES (28, 125837, N'г. Лесной, ул. Шоссейная, 40');
INSERT dbo.[PVZs$] VALUES (29, 125703, N'г. Лесной, ул. Партизанская, 49');
INSERT dbo.[PVZs$] VALUES (30, 625283, N'г. Лесной, ул. Победы, 46');
INSERT dbo.[PVZs$] VALUES (31, 614753, N'г. Лесной, ул. Полевая, 35');
INSERT dbo.[PVZs$] VALUES (32, 426030, N'г. Лесной, ул. Маяковского, 44');
INSERT dbo.[PVZs$] VALUES (33, 450375, N'г. Лесной ул. Клубная, 44');
INSERT dbo.[PVZs$] VALUES (34, 625560, N'г. Лесной, ул. Некрасова, 12');
INSERT dbo.[PVZs$] VALUES (35, 630201, N'г. Лесной, ул. Комсомольская, 17');
INSERT dbo.[PVZs$] VALUES (36, 190949, N'г. Лесной, ул. Мичурина, 26');
CREATE TABLE dbo.[Orders$] (
    [ID] float NOT NULL PRIMARY KEY,
    [OrderDate] datetime NULL,
    [DeliverDate] datetime NULL,
    [PVZID] float NULL,
    [UserID] float NULL,
    [Code] float NULL,
    [StatusID] float NULL
);
INSERT dbo.[Orders$] VALUES (1, '2025-02-27T00:00:00.000', '2025-04-20T00:00:00.000', 1, 4, 901, 1);
INSERT dbo.[Orders$] VALUES (2, '2022-09-28T00:00:00.000', '2025-04-21T00:00:00.000', 11, 1, 902, 1);
INSERT dbo.[Orders$] VALUES (3, '2025-03-21T00:00:00.000', '2025-04-22T00:00:00.000', 2, 2, 903, 1);
INSERT dbo.[Orders$] VALUES (4, '2025-02-20T00:00:00.000', '2025-04-23T00:00:00.000', 11, 3, 904, 1);
INSERT dbo.[Orders$] VALUES (5, '2025-03-17T00:00:00.000', '2025-04-24T00:00:00.000', 2, 4, 905, 1);
INSERT dbo.[Orders$] VALUES (6, '2025-03-01T00:00:00.000', '2025-04-25T00:00:00.000', 15, 1, 906, 1);
INSERT dbo.[Orders$] VALUES (7, '2025-02-28T00:00:00.000', '2025-04-26T00:00:00.000', 3, 2, 907, 1);
INSERT dbo.[Orders$] VALUES (8, '2025-03-31T00:00:00.000', '2025-04-27T00:00:00.000', 19, 3, 908, 2);
INSERT dbo.[Orders$] VALUES (9, '2025-04-02T00:00:00.000', '2025-04-28T00:00:00.000', 5, 4, 909, 2);
INSERT dbo.[Orders$] VALUES (10, '2025-04-03T00:00:00.000', '2025-04-29T00:00:00.000', 19, 4, 910, 2);
CREATE TABLE dbo.[OrderProducts$] (
    [ID] float NOT NULL PRIMARY KEY,
    [OrderID] float NULL,
    [ProductID] float NULL,
    [Quantity] float NULL
);
INSERT dbo.[OrderProducts$] VALUES (1, 1, 1, 2);
INSERT dbo.[OrderProducts$] VALUES (2, 1, 2, 2);
INSERT dbo.[OrderProducts$] VALUES (3, 2, 3, 1);
INSERT dbo.[OrderProducts$] VALUES (4, 2, 4, 1);
INSERT dbo.[OrderProducts$] VALUES (5, 3, 5, 10);
INSERT dbo.[OrderProducts$] VALUES (6, 3, 6, 10);
INSERT dbo.[OrderProducts$] VALUES (7, 4, 7, 5);
INSERT dbo.[OrderProducts$] VALUES (8, 4, 8, 4);
INSERT dbo.[OrderProducts$] VALUES (9, 5, 9, 2);
INSERT dbo.[OrderProducts$] VALUES (10, 5, 10, 2);
INSERT dbo.[OrderProducts$] VALUES (11, 6, 11, 1);
INSERT dbo.[OrderProducts$] VALUES (12, 6, 12, 1);
INSERT dbo.[OrderProducts$] VALUES (13, 7, 13, 10);
INSERT dbo.[OrderProducts$] VALUES (14, 7, 14, 10);
INSERT dbo.[OrderProducts$] VALUES (15, 8, 15, 5);
INSERT dbo.[OrderProducts$] VALUES (16, 8, 16, 4);
INSERT dbo.[OrderProducts$] VALUES (17, 9, 17, 5);
INSERT dbo.[OrderProducts$] VALUES (18, 9, 18, 1);
INSERT dbo.[OrderProducts$] VALUES (19, 10, 19, 5);
INSERT dbo.[OrderProducts$] VALUES (20, 10, 20, 5);
ALTER TABLE dbo.[OrderProducts$] ADD FOREIGN KEY ([ProductID]) REFERENCES dbo.[Products$](ID);
ALTER TABLE dbo.[ProductSizes$] ADD FOREIGN KEY ([ProductID]) REFERENCES dbo.[Products$](ID);
ALTER TABLE dbo.[Products$] ADD FOREIGN KEY ([TypeID]) REFERENCES dbo.[Types$](ID);
ALTER TABLE dbo.[Products$] ADD FOREIGN KEY ([SupplierID]) REFERENCES dbo.[Suppliers$](ID);
ALTER TABLE dbo.[Orders$] ADD FOREIGN KEY ([StatusID]) REFERENCES dbo.[Statuses$](ID);
ALTER TABLE dbo.[ProductSizes$] ADD FOREIGN KEY ([SizeID]) REFERENCES dbo.[Sizes$](ID);
ALTER TABLE dbo.[Users$] ADD FOREIGN KEY ([RoleID]) REFERENCES dbo.[Roles$](ID);
ALTER TABLE dbo.[Orders$] ADD FOREIGN KEY ([UserID]) REFERENCES dbo.[Users$](ID);
ALTER TABLE dbo.[Orders$] ADD FOREIGN KEY ([PVZID]) REFERENCES dbo.[PVZs$](ID);
ALTER TABLE dbo.[OrderProducts$] ADD FOREIGN KEY ([OrderID]) REFERENCES dbo.[Orders$](ID);
ALTER TABLE dbo.[Products$] ADD FOREIGN KEY ([ManufacturerID]) REFERENCES dbo.[Manufacturers$](ID);
ALTER TABLE dbo.[Products$] ADD FOREIGN KEY ([CategoryID]) REFERENCES dbo.[Categories$](ID);
COMMIT;

