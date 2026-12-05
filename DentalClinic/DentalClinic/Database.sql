-- Run this on the server PC: open it in SSMS, connect to .\SQL2019, then press F5.
-- Safe to run more than once: it never deletes existing data.
IF DB_ID('DentalClinicDB') IS NULL
    CREATE DATABASE DentalClinicDB;
GO
USE DentalClinicDB;
GO
IF OBJECT_ID('dbo.Patients') IS NULL
    CREATE TABLE dbo.Patients (
        PatientID INT IDENTITY(1,1) PRIMARY KEY,
        FullName  NVARCHAR(100) NOT NULL,
        Phone     NVARCHAR(30)  NOT NULL,
        BirthDate DATE          NOT NULL,
        Notes     NVARCHAR(500) NOT NULL
    );
GO
IF OBJECT_ID('dbo.Services') IS NULL
BEGIN
    CREATE TABLE dbo.Services (
        ServiceID   INT IDENTITY(1,1) PRIMARY KEY,
        ServiceName NVARCHAR(50) NOT NULL UNIQUE,
        Kind        NVARCHAR(20) NOT NULL CHECK (Kind IN ('Consultation', 'Treatment'))
    );
    INSERT INTO dbo.Services (ServiceName, Kind) VALUES
        (N'Consultation', 'Consultation'), (N'Cleaning', 'Treatment'), (N'Tooth filling', 'Treatment'), (N'Extraction', 'Treatment'),
        (N'Root canal', 'Treatment'), (N'Braces', 'Treatment'), (N'Whitening', 'Treatment');
END
GO
IF OBJECT_ID('dbo.QueueEntries') IS NULL
BEGIN
    CREATE TABLE dbo.QueueEntries (
        QueueID     INT IDENTITY(1,1) PRIMARY KEY,
        PatientID   INT          NOT NULL REFERENCES dbo.Patients(PatientID),
        ServiceID   INT          NOT NULL REFERENCES dbo.Services(ServiceID),
        QueueDate   DATE         NOT NULL,
        QueueNumber INT          NOT NULL,
        Status      NVARCHAR(20) NOT NULL CHECK (Status IN ('Waiting', 'In treatment', 'For billing', 'Done', 'Cancelled')),
        CONSTRAINT UX_QueueEntries_Number UNIQUE (QueueDate, QueueNumber)
    );
    -- A patient can only be in the queue once at a time each day.
    CREATE UNIQUE INDEX UX_QueueEntries_Open ON dbo.QueueEntries (PatientID, QueueDate)
        WHERE Status IN ('Waiting', 'In treatment', 'For billing');
END
GO
IF OBJECT_ID('dbo.Users') IS NULL
    CREATE TABLE dbo.Users (
        UserID       INT IDENTITY(1,1) PRIMARY KEY,
        FullName     NVARCHAR(100) NOT NULL,
        Username     NVARCHAR(50)  NOT NULL UNIQUE,
        PasswordHash VARBINARY(20) NOT NULL,
        PasswordSalt VARBINARY(16) NOT NULL,
        Role         NVARCHAR(20)  NOT NULL CHECK (Role IN ('Admin', 'Staff', 'Dentist', 'Patient')),
        PatientID    INT           NULL REFERENCES dbo.Patients(PatientID), -- only for the Patient role
        IsActive     BIT           NOT NULL DEFAULT 1,
        FailedLogins INT           NOT NULL DEFAULT 0,
        LockedUntil  DATETIME      NULL
    );
GO
IF OBJECT_ID('dbo.HistoryRecords') IS NULL
    CREATE TABLE dbo.HistoryRecords (
        RecordID  INT IDENTITY(1,1) PRIMARY KEY,
        PatientID INT            NOT NULL REFERENCES dbo.Patients(PatientID),
        ServiceID INT            NOT NULL REFERENCES dbo.Services(ServiceID),
        VisitDate DATE           NOT NULL,
        Notes     NVARCHAR(2000) NOT NULL,
        UserID    INT            NOT NULL REFERENCES dbo.Users(UserID) -- who recorded it
    );
GO
IF OBJECT_ID('dbo.PatientFiles') IS NULL
    CREATE TABLE dbo.PatientFiles (
        FileID    INT IDENTITY(1,1) PRIMARY KEY,
        PatientID INT            NOT NULL REFERENCES dbo.Patients(PatientID),
        FileName  NVARCHAR(260)  NOT NULL,
        Content   VARBINARY(MAX) NOT NULL, -- the PDF itself
        AddedAt   DATETIME       NOT NULL DEFAULT GETDATE(),
        UserID    INT            NOT NULL REFERENCES dbo.Users(UserID) -- who added it
    );
GO
IF COL_LENGTH('dbo.Services', 'Price') IS NULL
    ALTER TABLE dbo.Services ADD Price DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (Price >= 0);
GO
IF OBJECT_ID('dbo.Discounts') IS NULL
BEGIN
    -- With a code it is a coupon; without one it is a sale. EndsAt NULL means no expiry.
    CREATE TABLE dbo.Discounts (
        DiscountID      INT IDENTITY(1,1) PRIMARY KEY,
        DiscountName    NVARCHAR(50)  NOT NULL,
        Code            NVARCHAR(30)  NOT NULL,
        DiscountPercent DECIMAL(5,2)  NOT NULL CHECK (DiscountPercent > 0 AND DiscountPercent <= 100),
        MinimumSpend    DECIMAL(12,2) NOT NULL CHECK (MinimumSpend >= 0),
        StartsAt        DATETIME      NOT NULL,
        EndsAt          DATETIME      NULL,
        IsActive        BIT           NOT NULL
    );
    CREATE UNIQUE INDEX UX_Discounts_Code ON dbo.Discounts (Code) WHERE Code <> '';
END
GO
IF OBJECT_ID('dbo.Bills') IS NULL
    -- One bill per visit, and one discount per bill.
    CREATE TABLE dbo.Bills (
        BillID          INT IDENTITY(1,1) PRIMARY KEY,
        QueueID         INT           NOT NULL UNIQUE REFERENCES dbo.QueueEntries(QueueID),
        Subtotal        DECIMAL(12,2) NOT NULL,
        DiscountKind    NVARCHAR(10)  NOT NULL CHECK (DiscountKind IN ('None', 'Senior', 'PWD', 'Promo')),
        DiscountID      INT           NULL REFERENCES dbo.Discounts(DiscountID),
        Reference       NVARCHAR(50)  NOT NULL, -- Senior/PWD ID number or coupon code
        DiscountPercent DECIMAL(5,2)  NOT NULL,
        DiscountAmount  DECIMAL(12,2) NOT NULL,
        Total           DECIMAL(12,2) NOT NULL,
        PaidAt          DATETIME      NOT NULL DEFAULT GETDATE(),
        UserID          INT           NOT NULL REFERENCES dbo.Users(UserID),
        CHECK (Total = Subtotal - DiscountAmount AND Total >= 0),
        CHECK ((DiscountKind = 'Promo' AND DiscountID IS NOT NULL) OR (DiscountKind <> 'Promo' AND DiscountID IS NULL))
    );
GO
IF OBJECT_ID('dbo.BillItems') IS NULL
    -- The name and price are copied, so later price changes do not change old bills.
    CREATE TABLE dbo.BillItems (
        BillItemID  INT IDENTITY(1,1) PRIMARY KEY,
        BillID      INT           NOT NULL REFERENCES dbo.Bills(BillID),
        ServiceID   INT           NOT NULL REFERENCES dbo.Services(ServiceID),
        ServiceName NVARCHAR(50)  NOT NULL,
        Price       DECIMAL(12,2) NOT NULL
    );
GO
IF OBJECT_ID('dbo.AddedServices') IS NULL
    -- Services added to a visit on the Billing page, besides the booked one.
    CREATE TABLE dbo.AddedServices (
        AddedID   INT IDENTITY(1,1) PRIMARY KEY,
        QueueID   INT NOT NULL REFERENCES dbo.QueueEntries(QueueID),
        ServiceID INT NOT NULL REFERENCES dbo.Services(ServiceID)
    );
GO
IF COL_LENGTH('dbo.QueueEntries', 'DentistID') IS NULL
    -- The dentist who started the treatment. NULL when staff or admin started it.
    ALTER TABLE dbo.QueueEntries ADD DentistID INT NULL REFERENCES dbo.Users(UserID);
GO
IF COL_LENGTH('dbo.Bills', 'Cash') IS NULL
    -- The cash the patient handed over. Empty on bills paid before the program asked for it.
    ALTER TABLE dbo.Bills ADD Cash DECIMAL(12,2) NULL;
GO
IF OBJECT_ID('dbo.CK_Bills_Cash') IS NULL
    ALTER TABLE dbo.Bills ADD CONSTRAINT CK_Bills_Cash CHECK (Cash IS NULL OR Cash >= Total);
GO
IF OBJECT_ID('dbo.Units') IS NULL
BEGIN
    CREATE TABLE dbo.Units (
        UnitID   INT IDENTITY(1,1) PRIMARY KEY,
        UnitName NVARCHAR(20) NOT NULL UNIQUE
    );
    INSERT INTO dbo.Units (UnitName) VALUES ('pcs'), ('ml'), ('bottle'), ('tablets');
END
GO
IF OBJECT_ID('dbo.Items') IS NULL
    CREATE TABLE dbo.Items (
        ItemID        INT IDENTITY(1,1) PRIMARY KEY,
        ItemName      NVARCHAR(100) NOT NULL UNIQUE,
        UnitID        INT           NOT NULL REFERENCES dbo.Units(UnitID),
        LowStockLevel DECIMAL(12,2) NOT NULL CHECK (LowStockLevel >= 0) -- 0 = no low stock alert
    );
GO
IF OBJECT_ID('dbo.StockMoves') IS NULL
BEGIN
    -- Stock in is positive, stock out is negative. ExpiryDate NULL means no expiry.
    CREATE TABLE dbo.StockMoves (
        MoveID     INT IDENTITY(1,1) PRIMARY KEY,
        ItemID     INT           NOT NULL REFERENCES dbo.Items(ItemID),
        Quantity   DECIMAL(12,2) NOT NULL CHECK (Quantity <> 0),
        ExpiryDate DATE          NULL,
        Reason     NVARCHAR(20)  NOT NULL CHECK (Reason IN ('Stock in', 'Used', 'Expired or damaged', 'Correction')),
        MovedAt    DATETIME      NOT NULL DEFAULT GETDATE(),
        UserID     INT           NOT NULL REFERENCES dbo.Users(UserID)
    );
    CREATE INDEX IX_StockMoves_Item ON dbo.StockMoves (ItemID, ExpiryDate) INCLUDE (Quantity);
END
GO
IF COL_LENGTH('dbo.Items', 'ItemType') IS NULL
    -- Location is the code of the shelf or cabinet. Retail items are sold over the counter and need a price.
    ALTER TABLE dbo.Items ADD
        ItemType NVARCHAR(20)  NOT NULL DEFAULT 'Consumable' CHECK (ItemType IN ('Consumable', 'Equipment', 'Retail')),
        Location NVARCHAR(20)  NOT NULL DEFAULT '',
        Price    DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (Price >= 0),
        CONSTRAINT CK_Items_RetailPrice CHECK (ItemType <> 'Retail' OR Price > 0);
GO
IF OBJECT_ID('dbo.CK_StockMoves_Reason') IS NULL
BEGIN
    -- Stock can now also go out because it was sold.
    DECLARE @old NVARCHAR(128);
    SELECT @old = name FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID('dbo.StockMoves') AND definition LIKE '%Reason%';
    EXEC ('ALTER TABLE dbo.StockMoves DROP CONSTRAINT [' + @old + ']');
    ALTER TABLE dbo.StockMoves ADD CONSTRAINT CK_StockMoves_Reason CHECK (Reason IN ('Stock in', 'Used', 'Expired or damaged', 'Correction', 'Sold'));
END
GO
IF OBJECT_ID('dbo.Sales') IS NULL
    -- Counter sales. No patient is recorded, and there is one discount per sale.
    CREATE TABLE dbo.Sales (
        SaleID          INT IDENTITY(1,1) PRIMARY KEY,
        Subtotal        DECIMAL(12,2) NOT NULL,
        DiscountKind    NVARCHAR(10)  NOT NULL CHECK (DiscountKind IN ('None', 'Senior', 'PWD', 'Promo')),
        DiscountID      INT           NULL REFERENCES dbo.Discounts(DiscountID),
        Reference       NVARCHAR(50)  NOT NULL, -- Senior/PWD ID number or coupon code
        DiscountPercent DECIMAL(5,2)  NOT NULL,
        DiscountAmount  DECIMAL(12,2) NOT NULL,
        Total           DECIMAL(12,2) NOT NULL,
        Cash            DECIMAL(12,2) NOT NULL,
        SoldAt          DATETIME      NOT NULL DEFAULT GETDATE(),
        UserID          INT           NOT NULL REFERENCES dbo.Users(UserID),
        CHECK (Total = Subtotal - DiscountAmount AND Total >= 0 AND Cash >= Total),
        CHECK ((DiscountKind = 'Promo' AND DiscountID IS NOT NULL) OR (DiscountKind <> 'Promo' AND DiscountID IS NULL))
    );
GO
IF OBJECT_ID('dbo.DiscountStubs') IS NULL
    -- Printed discount stubs. Each has its own code (as a QR code and a barcode), is printed once and works once.
    CREATE TABLE dbo.DiscountStubs (
        StubID     INT IDENTITY(1,1) PRIMARY KEY,
        DiscountID INT         NOT NULL REFERENCES dbo.Discounts(DiscountID),
        StubNo     INT         NOT NULL,
        StubCode   VARCHAR(20) NOT NULL UNIQUE,
        PrintedAt  DATETIME    NULL,
        PrintedBy  INT         NULL REFERENCES dbo.Users(UserID),
        UsedAt     DATETIME    NULL,
        BillID     INT         NULL REFERENCES dbo.Bills(BillID),
        SaleID     INT         NULL REFERENCES dbo.Sales(SaleID),
        UNIQUE (DiscountID, StubNo),
        CHECK ((PrintedAt IS NULL AND PrintedBy IS NULL) OR (PrintedAt IS NOT NULL AND PrintedBy IS NOT NULL)),
        CHECK (UsedAt IS NULL OR PrintedAt IS NOT NULL),
        CHECK (BillID IS NULL OR SaleID IS NULL)
    );
GO
IF OBJECT_ID('dbo.SaleItems') IS NULL
    -- The name and price are copied, so later changes do not change old receipts.
    CREATE TABLE dbo.SaleItems (
        SaleItemID INT IDENTITY(1,1) PRIMARY KEY,
        SaleID     INT           NOT NULL REFERENCES dbo.Sales(SaleID),
        ItemID     INT           NOT NULL REFERENCES dbo.Items(ItemID),
        ItemName   NVARCHAR(100) NOT NULL,
        UnitName   NVARCHAR(20)  NOT NULL,
        Quantity   DECIMAL(12,2) NOT NULL CHECK (Quantity > 0),
        Price      DECIMAL(12,2) NOT NULL,
        Amount     DECIMAL(12,2) NOT NULL
    );
GO
