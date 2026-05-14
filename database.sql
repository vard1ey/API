CREATE TABLE IF NOT EXISTS "VendingMachines" (
    "Id"                        SERIAL PRIMARY KEY,
    "SerialNumber"              VARCHAR(50) UNIQUE NOT NULL,
    "InventoryNumber"           VARCHAR(50) UNIQUE NOT NULL,
    "Location"                  VARCHAR(250) NOT NULL,
    "Model"                     VARCHAR(100),
    "Manufacturer"              VARCHAR(100) NOT NULL,
    "ManufactureDate"           DATE NOT NULL,
    "DateOfCommissioning"       DATE,
    "PaymentType"               VARCHAR(50),
    "FullIncome"                DECIMAL(15, 2) DEFAULT 0,
    "LastVerificationDate"      DATE,
    "VerificationInterval"      INTEGER,
    "ResourceHours"             INTEGER,
    "DateOfNextFixing"          DATE,
    "MaintenanceTimeHours"      INTEGER,
    "MachineStatus"             VARCHAR(30),
    "Country"                   VARCHAR(50),
    "InventoryDate"             DATE,
    "LastCheckByUser"           VARCHAR(100),
    "CreatedAt"                 TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "chk_payment_type" CHECK ("PaymentType" IN ('с оплатой картой', 'с оплатой наличными', 'два вида оплаты')),
    CONSTRAINT "chk_commissioning_date" CHECK ("DateOfCommissioning" >= "ManufactureDate"),
    CONSTRAINT "chk_last_verification" CHECK ("LastVerificationDate" >= "ManufactureDate" AND "LastVerificationDate" <= CURRENT_DATE),
    CONSTRAINT "chk_verification_interval" CHECK ("VerificationInterval" > 0),
    CONSTRAINT "chk_resource_hours" CHECK ("ResourceHours" > 0),
    CONSTRAINT "chk_next_fixing" CHECK ("DateOfNextFixing" > "DateOfCommissioning"),
    CONSTRAINT "chk_maintenance_time" CHECK ("MaintenanceTimeHours" BETWEEN 1 AND 20),
    CONSTRAINT "chk_machine_status" CHECK ("MachineStatus" IN ('Работает', 'Вышел из строя', 'В ремонте/на обслуживании')),
    CONSTRAINT "chk_country" CHECK ("Country" IN ('Россия', 'Китай', 'Германия', 'США', 'Южная Корея', 'Италия', 'Турция', 'Япония', 'Польша', 'Тайвань')),
    CONSTRAINT "chk_inventory_date" CHECK ("InventoryDate" >= "ManufactureDate" AND "InventoryDate" <= CURRENT_DATE)
);

INSERT INTO "VendingMachines" (
    "Id", "Location", "Model", "PaymentType", "FullIncome",
    "SerialNumber", "InventoryNumber", "Manufacturer",
    "ManufactureDate", "DateOfCommissioning", "LastVerificationDate",
    "VerificationInterval", "ResourceHours", "DateOfNextFixing",
    "MaintenanceTimeHours", "MachineStatus", "Country",
    "InventoryDate", "LastCheckByUser"
) VALUES
(1, 'г. Санкт-Петербург, Невский пр., д. 50, ТЦ «Галерея», 2-й этаж.', 'VendCore X-200', 'с оплатой картой', 1250000,
    'SC123456789', 'INV-2025-001', 'ООО «ВендТех»',
    '2025-05-01', '2025-05-10', '2025-06-15',
    6, 2500, '2026-08-01',
    4, 'Работает', 'Россия',
    '2025-07-20', 'Иванов А. С.'),
(2, 'Московская обл., г. Химки, ул. Московская, д. 15, офис 301.', 'CoffeeMaster Pro 500', 'с оплатой наличными', 1250000,
    'SN987654321', 'INV-2025-002', 'АО «КофеМаш»',
    '2025-06-15', '2025-06-20', '2025-07-25',
    12, 1800, '2026-09-10',
    8, 'Вышел из строя', 'Китай',
    '2025-08-15', 'Петрова М. И.'),
(3, 'г. Казань, ул. Баумана, д. 20, кафетерий', 'SnackVend S-300', 'два вида оплаты', 1250000,
    'VCX200-001', 'INV-2025-003', 'ЗАО «СнекВенд»',
    '2025-07-20', '2025-07-22', '2025-08-05',
    24, 1801, '2026-10-20',
    12, 'В ремонте/на обслуживании', 'Германия',
    '2025-09-10', 'Сидоров Д. В.'),
(4, 'г. Екатеринбург, ул. Ленина, д. 50, холл бизнес-центра.', 'AquaVend Water 2025', 'с оплатой картой', 1250000,
    'CM500-PRO-002', 'INV-2025-004', 'ООО «АкваВенд»',
    '2025-08-10', '2025-08-15', '2025-09-20',
    18, 1802, '2026-11-05',
    6, 'Работает', 'Южная Корея',
    '2025-09-10', 'Кузнецова Е. П.'),
(5, 'г. Новосибирск, Красный пр., д. 100, университетский кампус.', 'VendoTech Elite 400', 'два вида оплаты', 1250000,
    'SV300-SN003', 'INV-2025-005', 'ООО «ТехноВенд»',
    '2025-09-25', '2025-09-30', '2025-10-01',
    36, 1803, '2026-12-15',
    16, 'В ремонте/на обслуживании', 'США',
    '2025-11-10', 'Морозов Р. Н.'),
(6, 'г. Сочи, Курортный пр., д. 70, отель «Морская звезда», лобби.', 'QuickBite Mini 100', 'с оплатой наличными', 1250000,
    'AW2025-004', 'INV-2025-006', 'ИП «МиниВенд»',
    '2025-10-05', '2025-10-10', '2025-11-15',
    12, 1804, '2026-03-25',
    10, 'Вышел из строя', 'Италия',
    '2025-12-10', 'Волкова Т. Л.'),
(7, 'г. Нижний Новгород, ул. Большая Покровская, д. 40, торговый пассаж.', 'HotDrink Station 600', 'с оплатой картой', 1250000,
    'VT400-ELT-005', 'INV-2025-007', 'ООО «ГорячийНапиток»',
    '2025-11-12', '2025-11-15', '2025-12-22',
    6, 1805, '2026-03-03',
    3, 'Работает', 'Турция',
    '2025-12-10', 'Алексеев С. М.'),
(8, 'г. Самара, ул. Молодогвардейская, д. 120, ТЦ «Мега».', 'FreshFood Vend 700', 'два вида оплаты', 1250000,
    'QB100-MIN-006', 'INV-2025-008', 'АО «ФрэшФудВенд»',
    '2025-12-18', '2025-12-20', '2026-01-05',
    24, 1806, '2026-04-12',
    18, 'В ремонте/на обслуживании', 'Япония',
    '2026-01-10', 'Никитина О. А.'),
(9, 'г. Ростов-на-Дону, ул. Садовая, д. 80, административное здание.', 'IceCream Vend 250', 'с оплатой наличными', 1250000,
    'HDS600-007', 'INV-2025-009', 'ООО «АйсВенд»',
    '2026-01-03', '2026-01-10', '2026-01-12',
    18, 1807, '2026-05-22',
    7, 'Вышел из строя', 'Польша',
    '2026-01-13', 'Фёдоров И. Б.'),
(10, 'г. Владивосток, ул. Светланская, д. 60, морской вокзал.', 'Print&Go Kiosk 150', 'с оплатой картой', 1250000,
    'FF700-VND-008', 'INV-2025-010', 'ЗАО «ПринтВенд»',
    '2026-01-14', '2026-01-20', '2026-01-25',
    12, 1808, '2026-07-02',
    14, 'Работает', 'Тайвань',
    '2026-01-22', 'Григорьева Н. К.');

SELECT setval('"VendingMachines_Id_seq"', 10, true);

CREATE TABLE IF NOT EXISTS "Goodies" (
    "Id"               SERIAL PRIMARY KEY,
    "Name"             VARCHAR(200) NOT NULL UNIQUE,
    "Description"      VARCHAR(150) NOT NULL,
    "Price"            DECIMAL(10, 2) NOT NULL,
    "InStock"          INTEGER NOT NULL DEFAULT 0,
    "MinStock"         INTEGER NOT NULL DEFAULT 10,
    "PropensityToSell" DECIMAL(10, 2),

    CONSTRAINT "chk_price_positive" CHECK ("Price" > 0),
    CONSTRAINT "chk_instock_nonnegative" CHECK ("InStock" >= 0),
    CONSTRAINT "chk_minstock_positive" CHECK ("MinStock" > 0)
);

INSERT INTO "Goodies" (
    "Id", "Name", "Description", "Price",
    "InStock", "MinStock", "PropensityToSell"
) VALUES
(1, 'Кофе «Эспрессо»', 'Эспрессо из 100% арабики, без добавок. Объём: 250 мл', 120,
    18, 5, 3.5),
(2, 'Чипсы «Сыр & Лук»', 'Картофельные чипсы с ароматом сыра и лука. Без ГМО', 95,
    25, 8, 2.1),
(3, 'Вода минеральная негазированная', 'Природная минеральная вода, низкоминерализованная. Без газа', 60,
    40, 10, 4.8),
(4, 'Шоколадный батончик «Ореховый восторг»', 'Молочный шоколад с цельным фундуком и карамельной начинкой', 85,
    30, 7, 1.9),
(5, 'Газированный напиток «Кола»', 'Газированный напиток со вкусом колы, с кофеином', 75,
    22, 6, 2.7),
(6, 'Смесь орехов «Классика»', 'Смесь миндаля, фундука и грецкого ореха, слегка подсоленная', 150,
    15, 4, 1.2),
(7, 'Леденцы «Мятные»', 'Мятные леденцы без сахара, с натуральным ароматизатором', 45,
    50, 12, 5.3),
(8, 'Попкорн «Сливочный»', 'Воздушный попкорн со сливочным маслом и солью', 70,
    28, 9, 1.8),
(9, 'Энергетический напиток «Turbo»', 'Энергетический напиток с таурином, кофеином и витаминами группы B', 130,
    12, 3, 2.4);

SELECT setval('"Goodies_Id_seq"', 9, true);

CREATE TABLE IF NOT EXISTS "Sales" (
    "Id"            SERIAL PRIMARY KEY,
    "MachineId"     INTEGER NOT NULL,
    "ProductId"     INTEGER NOT NULL,
    "Quantity"      INTEGER NOT NULL,
    "SaleSum"       DECIMAL(10, 2) NOT NULL,
    "SaleDateTime"  TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "PaymentType"   VARCHAR(20),

    CONSTRAINT "fk_sales_machine" FOREIGN KEY ("MachineId") REFERENCES "VendingMachines"("Id") ON DELETE CASCADE,
    CONSTRAINT "fk_sales_product" FOREIGN KEY ("ProductId") REFERENCES "Goodies"("Id") ON DELETE CASCADE,
    CONSTRAINT "chk_quantity_positive" CHECK ("Quantity" > 0),
    CONSTRAINT "chk_salesum_positive" CHECK ("SaleSum" > 0),
    CONSTRAINT "chk_payment_type_sales" CHECK ("PaymentType" IN ('Наличные', 'Карта', 'QR-код'))
);

INSERT INTO "Sales" (
    "Id", "MachineId", "ProductId", "Quantity",
    "SaleSum", "SaleDateTime", "PaymentType"
) VALUES
(1, 2, 9, 1, 120, '2026-01-22 08:15:30', 'Карта'),
(2, 5, 2, 3, 285, '2026-01-22 10:45:12', 'Наличные'),
(3, 9, 6, 2, 120, '2026-01-22 12:30:45', 'QR-код'),
(4, 8, 5, 1, 85, '2026-01-22 14:20:05', 'Карта'),
(5, 6, 7, 4, 300, '2026-01-22 16:55:22', 'Наличные'),
(6, 1, 1, 1, 150, '2026-01-22 18:03:17', 'QR-код'),
(7, 3, 4, 5, 225, '2026-01-22 19:40:50', 'Карта'),
(8, 10, 2, 2, 140, '2026-01-22 21:10:33', 'Наличные'),
(9, 4, 8, 1, 130, '2026-01-22 22:50:47', 'QR-код'),
(10, 7, 7, 3, 165, '2026-01-22 23:59:01', 'Карта');

SELECT setval('"Sales_Id_seq"', 10, true);

CREATE TABLE IF NOT EXISTS "Users" (
    "Id"           SERIAL PRIMARY KEY,
    "FullName"     VARCHAR(100) NOT NULL,
    "Contacts"     VARCHAR(200) NOT NULL,
    "Password"     VARCHAR(255) NOT NULL,
    "Role"         VARCHAR(50) NOT NULL,
    "DateOfCreate" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "chk_user_role" CHECK ("Role" IN ('Администратор', 'Оператор', 'Пользователь'))
);

INSERT INTO "Users" ("Id", "FullName", "Contacts", "Password", "Role") VALUES
(1, 'Иванов Алексей Петрович', 'alex.ivanov@example.com, +7 916 123-45-67', '$2a$10$temporaryhashedpassword', 'Администратор'),
(2, 'Петрова Мария Ивановна', 'maria.petrova@mail.ru, +7 903 234-56-78', '$2a$10$temporaryhashedpassword', 'Оператор'),
(3, 'Сидоров Дмитрий Викторович', 'dmitry.sidorov@yandex.ru, +7 926 345-67-89', '$2a$10$temporaryhashedpassword', 'Оператор'),
(4, 'Кузнецова Елена Павловна', 'elena.kuznetsova@gmail.com, +7 915 456-78-90', '$2a$10$temporaryhashedpassword', 'Оператор'),
(5, 'Морозов Роман Николаевич', 'roman.morozov@company.org, +7 909 567-89-01', '$2a$10$temporaryhashedpassword', 'Администратор'),
(6, 'Волкова Татьяна Леонидовна', 'tatyana.volkova@example.net, +7 925 678-90-12', '$2a$10$temporaryhashedpassword', 'Оператор'),
(7, 'Алексеев Сергей Михайлович', 'sergey.alekseev@biz.ru, +7 910 789-01-23', '$2a$10$temporaryhashedpassword', 'Оператор'),
(8, 'Никитина Ольга Александровна', 'olga.nikitina@proton.me, +7 905 890-12-34', '$2a$10$temporaryhashedpassword', 'Оператор'),
(9, 'Фёдоров Игорь Борисович', 'igor.fedorov@outlook.com, +7 927 901-23-45', '$2a$10$temporaryhashedpassword', 'Администратор'),
(10, 'Григорьева Наталья Константиновна', 'natalia.grigorieva@mail.com, +7 901 012-34-56', '$2a$10$temporaryhashedpassword', 'Администратор');

SELECT setval('"Users_Id_seq"', 10, true);

CREATE TABLE IF NOT EXISTS "Maintenance" (
    "Id"              SERIAL PRIMARY KEY,
    "MachineId"       INTEGER NOT NULL,
    "MaintenanceDate" DATE NOT NULL,
    "Description"     TEXT NOT NULL,
    "Problems"        TEXT,
    "DoneByUser"      INTEGER,

    CONSTRAINT "fk_maintenance_machine" FOREIGN KEY ("MachineId") REFERENCES "VendingMachines"("Id") ON DELETE CASCADE,
    CONSTRAINT "fk_maintenance_user" FOREIGN KEY ("DoneByUser") REFERENCES "Users"("Id") ON DELETE SET NULL
);

INSERT INTO "Maintenance" (
    "Id", "MachineId", "MaintenanceDate",
    "Description", "Problems", "DoneByUser"
) VALUES
(1, 3, '2026-01-22', 'Плановое ТО: очистка камер, проверка датчиков, смазка механизмов',
    'Загрязнение датчиков наличия товара, ложные срабатывания', 1),
(2, 2, '2026-01-21', 'Пополнение запасов: загружены 50 шт. воды, 30 шт. снеков',
    'Низкий уровень запасов: осталось 5 бутылок воды, 2 батончика', 2),
(3, 1, '2026-01-20', 'Замена вышедшего из строя дисплея управления',
    'Экран не реагирует на касания, вероятный обрыв шлейфа', 3),
(4, 7, '2026-01-19', 'Чистка системы подачи напитков, промывка трубок',
    'Протечка в системе подачи воды, износ уплотнителя', 4),
(5, 6, '2026-01-18', 'Обновление ПО до версии 2.1.5, перезагрузка системы',
    'Ошибка связи с платёжным терминалом (код 105)', 5),
(6, 5, '2026-01-17', 'Регулировка механизма выдачи товара, калибровка сенсоров',
    'Заедание механизма выдачи, скопление мусора в лотке', 6),
(7, 9, '2026-01-16', 'Замена аккумулятора резервного питания',
    'Разряд резервного аккумулятора ниже 20 %', 7),
(8, 10, '2026-01-15', 'Пополнение монетного механизма, инкассация наличных',
    'Некорректное отображение цен на экране (сбой кэша)', 8),
(9, 8, '2026-01-14', 'Установка нового модуля безналичной оплаты',
    'Повреждение кабеля питания, оголение контактов', 9),
(10, 4, '2026-01-13', 'Проверка герметичности корпуса, устранение зазоров',
    'Повышенный шум вентилятора охлаждения, износ подшипников', 10);

SELECT setval('"Maintenance_Id_seq"', 10, true);