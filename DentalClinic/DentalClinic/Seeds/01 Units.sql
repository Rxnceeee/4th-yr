-- 01 Units.sql
-- Extra units for the inventory (pcs, ml, bottle and tablets come with Database.sql).
-- Sample data for testing and training. Read README.txt first. Safe to run again: it skips data that is already there.
USE DentalClinicDB;
GO
IF OBJECT_ID('dbo.SeedRows') IS NULL
    -- Remembers which rows are sample data, so "99 Remove seeds.sql" deletes exactly those and nothing else.
    CREATE TABLE dbo.SeedRows (TableName NVARCHAR(30) NOT NULL, SeedNo INT NOT NULL, RowID INT NOT NULL, PRIMARY KEY (TableName, SeedNo));
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Units') BEGIN PRINT '01 Units.sql: already added, skipped.'; RETURN; END;
DECLARE @today DATE = GETDATE();
DECLARE @day0 DATETIME = CAST(@today AS DATETIME); -- days in this file are counted back from today

BEGIN TRAN;
MERGE dbo.Units AS t USING (VALUES
    (1, N'box'),
    (2, N'pack'),
    (3, N'tube'),
    (4, N'pair'),
    (5, N'roll'),
    (6, N'set'),
    (7, N'cartridge'),
    (8, N'kit'),
    (9, N'sachet'),
    (10, N'vial')
) AS s (SeedNo, UnitName) ON t.UnitName = s.UnitName
WHEN NOT MATCHED THEN INSERT (UnitName) VALUES (s.UnitName)
OUTPUT 'Units', s.SeedNo, inserted.UnitID INTO dbo.SeedRows (TableName, SeedNo, RowID);
-- Units that are already there are kept and used as they are.
COMMIT;
PRINT '01 Units.sql: added.';
GO
