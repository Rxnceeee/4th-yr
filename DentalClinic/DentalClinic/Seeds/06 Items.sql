-- 06 Items.sql
-- 100 inventory items: 50 consumables, 20 equipment and 30 retail items for the counter.
-- Sample data for testing and training. Read README.txt first. Safe to run again: it skips data that is already there.
USE DentalClinicDB;
GO
IF OBJECT_ID('dbo.SeedRows') IS NULL
    -- Remembers which rows are sample data, so "99 Remove seeds.sql" deletes exactly those and nothing else.
    CREATE TABLE dbo.SeedRows (TableName NVARCHAR(30) NOT NULL, SeedNo INT NOT NULL, RowID INT NOT NULL, PRIMARY KEY (TableName, SeedNo));
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Items') BEGIN PRINT '06 Items.sql: already added, skipped.'; RETURN; END;
IF NOT EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Units') BEGIN RAISERROR('06 Items.sql needs the Units sample data first. Run the files in number order.', 16, 1); RETURN; END;
DECLARE @today DATE = GETDATE();
DECLARE @day0 DATETIME = CAST(@today AS DATETIME); -- days in this file are counted back from today

BEGIN TRAN;
MERGE dbo.Items AS t USING (
    SELECT v.SeedNo, v.ItemName, u.UnitID, v.LowStockLevel, v.ItemType, v.Location, v.Price FROM (VALUES
    (1, N'Examination gloves - small', N'box', 7.00, 'Consumable', N'A1-07', 0.00),
    (2, N'Examination gloves - medium', N'box', 4.00, 'Consumable', N'A1-03', 0.00),
    (3, N'Examination gloves - large', N'box', 7.00, 'Consumable', N'A3-09', 0.00),
    (4, N'Surgical gloves - size 6.5', N'pair', 3.00, 'Consumable', N'A1-03', 0.00),
    (5, N'Surgical gloves - size 7', N'pair', 6.00, 'Consumable', N'A2-08', 0.00),
    (6, N'Surgical gloves - size 7.5', N'pair', 4.00, 'Consumable', N'A2-07', 0.00),
    (7, N'Face masks - 3 ply', N'box', 5.00, 'Consumable', N'A1-02', 0.00),
    (8, N'Disposable syringe 3 ml', N'pcs', 9.00, 'Consumable', N'A1-01', 0.00),
    (9, N'Disposable syringe 5 ml', N'pcs', 14.00, 'Consumable', N'A4-06', 0.00),
    (10, N'Dental needle 27G long', N'pcs', 9.00, 'Consumable', N'A2-04', 0.00),
    (11, N'Dental needle 30G short', N'pcs', 14.00, 'Consumable', N'A4-06', 0.00),
    (12, N'Lidocaine 2% with epinephrine', N'cartridge', 13.00, 'Consumable', N'A3-04', 0.00),
    (13, N'Articaine 4%', N'cartridge', 10.00, 'Consumable', N'A2-09', 0.00),
    (14, N'Mepivacaine 3%', N'cartridge', 18.00, 'Consumable', N'A1-12', 0.00),
    (15, N'Topical anesthetic gel', N'tube', 10.00, 'Consumable', N'A2-09', 0.00),
    (16, N'Cotton rolls', N'pack', 15.00, 'Consumable', N'A4-10', 0.00),
    (17, N'Gauze pads 2x2', N'pack', 18.00, 'Consumable', N'A1-11', 0.00),
    (18, N'Saliva ejectors', N'pack', 8.00, 'Consumable', N'A1-12', 0.00),
    (19, N'Patient bibs', N'pack', 15.00, 'Consumable', N'A4-11', 0.00),
    (20, N'Disposable cups', N'pack', 17.00, 'Consumable', N'A3-01', 0.00),
    (21, N'Composite resin A1', N'tube', 12.00, 'Consumable', N'A3-03', 0.00),
    (22, N'Composite resin A2', N'tube', 17.00, 'Consumable', N'A3-05', 0.00),
    (23, N'Composite resin A3', N'tube', 13.00, 'Consumable', N'A3-08', 0.00),
    (24, N'Composite resin B1', N'tube', 18.00, 'Consumable', N'A1-01', 0.00),
    (25, N'Glass ionomer cement', N'kit', 3.00, 'Consumable', N'A1-02', 0.00),
    (26, N'Etching gel 37%', N'tube', 11.00, 'Consumable', N'B3-11', 0.00),
    (27, N'Bonding agent', N'bottle', 7.00, 'Consumable', N'B4-02', 0.00),
    (28, N'Prophy paste', N'pcs', 13.00, 'Consumable', N'B4-03', 0.00),
    (29, N'Fluoride varnish', N'sachet', 14.00, 'Consumable', N'B2-07', 0.00),
    (30, N'Alginate impression material', N'pack', 13.00, 'Consumable', N'B2-09', 0.00),
    (31, N'Dental stone', N'pack', 16.00, 'Consumable', N'B4-09', 0.00),
    (32, N'Impression trays', N'pcs', 17.00, 'Consumable', N'B2-04', 0.00),
    (33, N'Sterilization pouches', N'box', 5.00, 'Consumable', N'B2-07', 0.00),
    (34, N'Disinfectant wipes', N'pack', 9.00, 'Consumable', N'B3-03', 0.00),
    (35, N'Surface disinfectant', N'bottle', 8.00, 'Consumable', N'B1-12', 0.00),
    (36, N'Silk suture 3-0', N'pcs', 19.00, 'Consumable', N'B1-01', 0.00),
    (37, N'Absorbable suture 4-0', N'pcs', 20.00, 'Consumable', N'B4-05', 0.00),
    (38, N'Polishing discs', N'pack', 20.00, 'Consumable', N'B2-11', 0.00),
    (39, N'Matrix bands', N'pack', 8.00, 'Consumable', N'B4-11', 0.00),
    (40, N'Wooden wedges', N'pack', 18.00, 'Consumable', N'B4-06', 0.00),
    (41, N'Endo files size 15', N'pack', 20.00, 'Consumable', N'B1-03', 0.00),
    (42, N'Endo files size 25', N'pack', 12.00, 'Consumable', N'B1-04', 0.00),
    (43, N'Gutta percha points', N'box', 8.00, 'Consumable', N'B1-09', 0.00),
    (44, N'Paper points', N'box', 4.00, 'Consumable', N'B2-02', 0.00),
    (45, N'Calcium hydroxide paste', N'tube', 20.00, 'Consumable', N'B4-05', 0.00),
    (46, N'Temporary filling material', N'bottle', 4.00, 'Consumable', N'B3-08', 0.00),
    (47, N'Diamond burs - round', N'pcs', 15.00, 'Consumable', N'B3-03', 0.00),
    (48, N'Carbide burs', N'pcs', 12.00, 'Consumable', N'B3-08', 0.00),
    (49, N'Hemostatic sponge', N'pcs', 18.00, 'Consumable', N'B2-08', 0.00),
    (50, N'Zinc oxide eugenol', N'kit', 5.00, 'Consumable', N'B3-06', 0.00),
    (51, N'Dental chair', N'pcs', 0.00, 'Equipment', N'OP3', 0.00),
    (52, N'LED curing light', N'pcs', 0.00, 'Equipment', N'OP2', 0.00),
    (53, N'Ultrasonic scaler', N'pcs', 0.00, 'Equipment', N'OP1', 0.00),
    (54, N'Autoclave', N'pcs', 0.00, 'Equipment', N'STER-1', 0.00),
    (55, N'Air compressor', N'pcs', 0.00, 'Equipment', N'OP1', 0.00),
    (56, N'Suction unit', N'pcs', 0.00, 'Equipment', N'OP3', 0.00),
    (57, N'Intraoral camera', N'pcs', 0.00, 'Equipment', N'OP1', 0.00),
    (58, N'Dental x-ray unit', N'pcs', 0.00, 'Equipment', N'OP1', 0.00),
    (59, N'Apex locator', N'pcs', 0.00, 'Equipment', N'OP3', 0.00),
    (60, N'Amalgamator', N'pcs', 0.00, 'Equipment', N'OP2', 0.00),
    (61, N'High-speed handpiece', N'pcs', 0.00, 'Equipment', N'OP3', 0.00),
    (62, N'Low-speed handpiece', N'pcs', 0.00, 'Equipment', N'OP2', 0.00),
    (63, N'Endodontic motor', N'pcs', 0.00, 'Equipment', N'OP1', 0.00),
    (64, N'Model trimmer', N'pcs', 0.00, 'Equipment', N'OP2', 0.00),
    (65, N'Ultrasonic cleaner', N'pcs', 0.00, 'Equipment', N'STER-1', 0.00),
    (66, N'UV sterilizer cabinet', N'pcs', 0.00, 'Equipment', N'STER-1', 0.00),
    (67, N'Dental loupes', N'set', 0.00, 'Equipment', N'OP1', 0.00),
    (68, N'Pulse oximeter', N'pcs', 0.00, 'Equipment', N'OP2', 0.00),
    (69, N'Blood pressure monitor', N'pcs', 0.00, 'Equipment', N'OP3', 0.00),
    (70, N'Oxygen tank', N'pcs', 0.00, 'Equipment', N'OP1', 0.00),
    (71, N'Toothbrush - soft', N'pcs', 6.00, 'Retail', N'R1-01', 75.00),
    (72, N'Toothbrush - medium', N'pcs', 10.00, 'Retail', N'R1-02', 75.00),
    (73, N'Kids toothbrush', N'pcs', 7.00, 'Retail', N'R1-03', 65.00),
    (74, N'Orthodontic toothbrush', N'pcs', 6.00, 'Retail', N'R1-04', 120.00),
    (75, N'Electric toothbrush', N'pcs', 6.00, 'Retail', N'R1-05', 1450.00),
    (76, N'Electric toothbrush heads', N'pack', 8.00, 'Retail', N'R1-06', 480.00),
    (77, N'Toothpaste - regular 150 g', N'tube', 8.00, 'Retail', N'R1-07', 135.00),
    (78, N'Toothpaste - sensitive', N'tube', 8.00, 'Retail', N'R1-08', 245.00),
    (79, N'Toothpaste - whitening', N'tube', 8.00, 'Retail', N'R1-09', 210.00),
    (80, N'Kids toothpaste', N'tube', 8.00, 'Retail', N'R1-10', 110.00),
    (81, N'Herbal fluoride toothpaste', N'tube', 8.00, 'Retail', N'R2-11', 160.00),
    (82, N'Mouthwash 250 ml', N'bottle', 8.00, 'Retail', N'R2-12', 180.00),
    (83, N'Mouthwash 500 ml', N'bottle', 6.00, 'Retail', N'R2-13', 320.00),
    (84, N'Alcohol-free mouthwash', N'bottle', 7.00, 'Retail', N'R2-14', 260.00),
    (85, N'Fluoride rinse', N'bottle', 9.00, 'Retail', N'R2-15', 230.00),
    (86, N'Dental floss 50 m', N'pcs', 9.00, 'Retail', N'R2-16', 95.00),
    (87, N'Floss picks', N'pack', 6.00, 'Retail', N'R2-17', 120.00),
    (88, N'Interdental brushes', N'pack', 7.00, 'Retail', N'R2-18', 185.00),
    (89, N'Orthodontic wax', N'pcs', 5.00, 'Retail', N'R2-19', 90.00),
    (90, N'Denture cleanser tablets', N'box', 10.00, 'Retail', N'R2-20', 280.00),
    (91, N'Denture adhesive', N'tube', 7.00, 'Retail', N'R3-21', 350.00),
    (92, N'Denture box', N'pcs', 7.00, 'Retail', N'R3-22', 85.00),
    (93, N'Retainer case', N'pcs', 7.00, 'Retail', N'R3-23', 150.00),
    (94, N'Whitening strips', N'box', 5.00, 'Retail', N'R3-24', 1200.00),
    (95, N'Tongue cleaner', N'pcs', 7.00, 'Retail', N'R3-25', 70.00),
    (96, N'Desensitizing gel', N'tube', 6.00, 'Retail', N'R3-26', 390.00),
    (97, N'Water flosser', N'pcs', 8.00, 'Retail', N'R3-27', 2850.00),
    (98, N'Travel dental kit', N'kit', 5.00, 'Retail', N'R3-28', 160.00),
    (99, N'Lip balm with SPF', N'pcs', 5.00, 'Retail', N'R3-29', 95.00),
    (100, N'Sugar-free gum', N'pack', 9.00, 'Retail', N'R3-30', 45.00)
    ) AS v (SeedNo, ItemName, UnitName, LowStockLevel, ItemType, Location, Price)
    JOIN dbo.Units u ON u.UnitName = v.UnitName
) AS s ON t.ItemName = s.ItemName
WHEN NOT MATCHED THEN INSERT (ItemName, UnitID, LowStockLevel, ItemType, Location, Price)
    VALUES (s.ItemName, s.UnitID, s.LowStockLevel, s.ItemType, s.Location, s.Price)
OUTPUT 'Items', s.SeedNo, inserted.ItemID INTO dbo.SeedRows (TableName, SeedNo, RowID);
IF (SELECT COUNT(*) FROM dbo.SeedRows WHERE TableName = 'Items') <> 100 THROW 50001, N'Some of these item names are already in the database, or a unit is missing. Nothing was added.', 1;

COMMIT;
PRINT '06 Items.sql: added.';
GO
