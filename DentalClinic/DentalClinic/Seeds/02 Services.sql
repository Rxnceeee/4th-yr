-- 02 Services.sql
-- 100 services with prices (8 consultations, 92 treatments).
-- Sample data for testing and training. Read README.txt first. Safe to run again: it skips data that is already there.
USE DentalClinicDB;
GO
IF OBJECT_ID('dbo.SeedRows') IS NULL
    -- Remembers which rows are sample data, so "99 Remove seeds.sql" deletes exactly those and nothing else.
    CREATE TABLE dbo.SeedRows (TableName NVARCHAR(30) NOT NULL, SeedNo INT NOT NULL, RowID INT NOT NULL, PRIMARY KEY (TableName, SeedNo));
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Services') BEGIN PRINT '02 Services.sql: already added, skipped.'; RETURN; END;
DECLARE @today DATE = GETDATE();
DECLARE @day0 DATETIME = CAST(@today AS DATETIME); -- days in this file are counted back from today

BEGIN TRAN;
MERGE dbo.Services AS t USING (VALUES
    (1, N'Consultation - general', 'Consultation', 500.00),
    (2, N'Consultation - pediatric', 'Consultation', 450.00),
    (3, N'Consultation - orthodontic', 'Consultation', 800.00),
    (4, N'Consultation - follow-up', 'Consultation', 300.00),
    (5, N'Consultation - emergency', 'Consultation', 1000.00),
    (6, N'Consultation - second opinion', 'Consultation', 600.00),
    (7, N'Consultation - implant', 'Consultation', 1000.00),
    (8, N'Consultation - oral surgery', 'Consultation', 800.00),
    (9, N'Oral prophylaxis - light', 'Treatment', 800.00),
    (10, N'Oral prophylaxis - moderate', 'Treatment', 1200.00),
    (11, N'Oral prophylaxis - heavy', 'Treatment', 1800.00),
    (12, N'Deep scaling - per quadrant', 'Treatment', 2000.00),
    (13, N'Root planing - per quadrant', 'Treatment', 2500.00),
    (14, N'Fluoride treatment', 'Treatment', 600.00),
    (15, N'Sealant - per tooth', 'Treatment', 700.00),
    (16, N'Composite filling - 1 surface', 'Treatment', 1200.00),
    (17, N'Composite filling - 2 surfaces', 'Treatment', 1800.00),
    (18, N'Composite filling - 3 surfaces', 'Treatment', 2400.00),
    (19, N'Amalgam filling - 1 surface', 'Treatment', 900.00),
    (20, N'Amalgam filling - 2 surfaces', 'Treatment', 1400.00),
    (21, N'Glass ionomer filling', 'Treatment', 1000.00),
    (22, N'Temporary filling', 'Treatment', 500.00),
    (23, N'Simple extraction - front tooth', 'Treatment', 1000.00),
    (24, N'Simple extraction - back tooth', 'Treatment', 1500.00),
    (25, N'Surgical extraction', 'Treatment', 5000.00),
    (26, N'Wisdom tooth removal - erupted', 'Treatment', 4000.00),
    (27, N'Wisdom tooth removal - impacted', 'Treatment', 12000.00),
    (28, N'Baby tooth extraction', 'Treatment', 700.00),
    (29, N'Root canal - front tooth', 'Treatment', 7000.00),
    (30, N'Root canal - premolar', 'Treatment', 9000.00),
    (31, N'Root canal - molar', 'Treatment', 12000.00),
    (32, N'Root canal retreatment', 'Treatment', 14000.00),
    (33, N'Pulpotomy - baby tooth', 'Treatment', 2500.00),
    (34, N'Pulp capping', 'Treatment', 1500.00),
    (35, N'Porcelain crown', 'Treatment', 12000.00),
    (36, N'Zirconia crown', 'Treatment', 20000.00),
    (37, N'Metal crown', 'Treatment', 7000.00),
    (38, N'Porcelain fused to metal crown', 'Treatment', 10000.00),
    (39, N'Temporary crown', 'Treatment', 1500.00),
    (40, N'Crown re-cementing', 'Treatment', 1000.00),
    (41, N'Dental bridge - 3 units', 'Treatment', 30000.00),
    (42, N'Maryland bridge', 'Treatment', 15000.00),
    (43, N'Complete denture - upper', 'Treatment', 15000.00),
    (44, N'Complete denture - lower', 'Treatment', 15000.00),
    (45, N'Partial denture - acrylic', 'Treatment', 8000.00),
    (46, N'Partial denture - flexible', 'Treatment', 14000.00),
    (47, N'Denture repair', 'Treatment', 1500.00),
    (48, N'Denture reline', 'Treatment', 3500.00),
    (49, N'Dental implant - single', 'Treatment', 60000.00),
    (50, N'Implant crown', 'Treatment', 25000.00),
    (51, N'Bone graft', 'Treatment', 18000.00),
    (52, N'Sinus lift', 'Treatment', 35000.00),
    (53, N'Metal braces - full', 'Treatment', 45000.00),
    (54, N'Ceramic braces - full', 'Treatment', 65000.00),
    (55, N'Self-ligating braces', 'Treatment', 75000.00),
    (56, N'Clear aligners', 'Treatment', 150000.00),
    (57, N'Braces adjustment', 'Treatment', 1500.00),
    (58, N'Retainer - removable', 'Treatment', 5000.00),
    (59, N'Retainer - fixed', 'Treatment', 6000.00),
    (60, N'Space maintainer', 'Treatment', 4000.00),
    (61, N'Teeth whitening - in-clinic', 'Treatment', 12000.00),
    (62, N'Teeth whitening - take-home kit', 'Treatment', 8000.00),
    (63, N'Veneer - composite', 'Treatment', 5000.00),
    (64, N'Veneer - porcelain', 'Treatment', 18000.00),
    (65, N'Gum contouring', 'Treatment', 8000.00),
    (66, N'Tooth bonding', 'Treatment', 3000.00),
    (67, N'Gum treatment - per quadrant', 'Treatment', 2500.00),
    (68, N'Gum graft', 'Treatment', 15000.00),
    (69, N'Frenectomy', 'Treatment', 6000.00),
    (70, N'Abscess drainage', 'Treatment', 2000.00),
    (71, N'Dry socket treatment', 'Treatment', 1000.00),
    (72, N'Mouth guard - sports', 'Treatment', 3500.00),
    (73, N'Night guard', 'Treatment', 5000.00),
    (74, N'TMJ splint', 'Treatment', 9000.00),
    (75, N'Periapical x-ray', 'Treatment', 300.00),
    (76, N'Panoramic x-ray', 'Treatment', 1200.00),
    (77, N'Cephalometric x-ray', 'Treatment', 1500.00),
    (78, N'Bitewing x-ray', 'Treatment', 400.00),
    (79, N'Intraoral photos', 'Treatment', 500.00),
    (80, N'Study models', 'Treatment', 1500.00),
    (81, N'Desensitizing treatment', 'Treatment', 800.00),
    (82, N'Tooth polishing', 'Treatment', 500.00),
    (83, N'Stain removal', 'Treatment', 1000.00),
    (84, N'Tongue tie release', 'Treatment', 5000.00),
    (85, N'Oral biopsy', 'Treatment', 6000.00),
    (86, N'Cyst removal', 'Treatment', 15000.00),
    (87, N'Apicoectomy', 'Treatment', 12000.00),
    (88, N'Inlay - porcelain', 'Treatment', 9000.00),
    (89, N'Onlay - porcelain', 'Treatment', 11000.00),
    (90, N'Post and core', 'Treatment', 3500.00),
    (91, N'Splinting of loose teeth', 'Treatment', 4000.00),
    (92, N'Emergency pain relief', 'Treatment', 800.00),
    (93, N'Suture removal', 'Treatment', 300.00),
    (94, N'Post-operative check', 'Treatment', 300.00),
    (95, N'Bracket replacement', 'Treatment', 500.00),
    (96, N'Orthodontic wire replacement', 'Treatment', 800.00),
    (97, N'Habit breaking appliance', 'Treatment', 6000.00),
    (98, N'Fluoride varnish - child', 'Treatment', 500.00),
    (99, N'Dental check-up - child', 'Treatment', 400.00),
    (100, N'Mouth sore treatment', 'Treatment', 600.00)
) AS s (SeedNo, ServiceName, Kind, Price) ON t.ServiceName = s.ServiceName
WHEN NOT MATCHED THEN INSERT (ServiceName, Kind, Price) VALUES (s.ServiceName, s.Kind, s.Price)
OUTPUT 'Services', s.SeedNo, inserted.ServiceID INTO dbo.SeedRows (TableName, SeedNo, RowID);
IF (SELECT COUNT(*) FROM dbo.SeedRows WHERE TableName = 'Services') <> 100 THROW 50001, N'Some of these service names are already in the database. Nothing was added.', 1;

COMMIT;
PRINT '02 Services.sql: added.';
GO
