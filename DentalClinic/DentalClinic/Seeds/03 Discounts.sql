-- 03 Discounts.sql
-- 100 discounts: 60 coupons with a code and 40 sales. Some are running, some ended, some start later, some are disabled.
-- Sample data for testing and training. Read README.txt first. Safe to run again: it skips data that is already there.
USE DentalClinicDB;
GO
IF OBJECT_ID('dbo.SeedRows') IS NULL
    -- Remembers which rows are sample data, so "99 Remove seeds.sql" deletes exactly those and nothing else.
    CREATE TABLE dbo.SeedRows (TableName NVARCHAR(30) NOT NULL, SeedNo INT NOT NULL, RowID INT NOT NULL, PRIMARY KEY (TableName, SeedNo));
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Discounts') BEGIN PRINT '03 Discounts.sql: already added, skipped.'; RETURN; END;
DECLARE @today DATE = GETDATE();
DECLARE @day0 DATETIME = CAST(@today AS DATETIME); -- days in this file are counted back from today

BEGIN TRAN;
MERGE dbo.Discounts AS t USING (VALUES
    (1, N'Smile coupon', N'SMILE-001', 10.00, 500.00, 153, 62, 1),
    (2, N'New patient welcome', N'WELCOME-002', 25.00, 0.00, 79, -135, 1),
    (3, N'Birthday treat', N'BDAY-003', 15.00, 1500.00, 67, -18, 1),
    (4, N'Family coupon', N'FAMILY-004', 10.00, 0.00, 131, NULL, 1),
    (5, N'Student coupon', N'STUDENT-005', 15.00, 500.00, 119, NULL, 1),
    (6, N'Bright smile coupon', N'BRIGHT-006', 10.00, 500.00, 75, -60, 1),
    (7, N'Cleaning coupon', N'CLEAN-007', 30.00, 1000.00, 78, NULL, 0),
    (8, N'Fresh start coupon', N'FRESH-008', 10.00, 0.00, 34, -28, 1),
    (9, N'Grin coupon', N'GRIN-009', 5.00, 500.00, 151, -90, 1),
    (10, N'Loyalty coupon', N'LOYAL-010', 5.00, 0.00, 193, -71, 1),
    (11, N'Smile coupon', N'SMILE-011', 30.00, 0.00, 182, -173, 1),
    (12, N'New patient welcome', N'WELCOME-012', 20.00, 0.00, 67, NULL, 1),
    (13, N'Birthday treat', N'BDAY-013', 30.00, 2000.00, 59, 54, 1),
    (14, N'Family coupon', N'FAMILY-014', 25.00, 0.00, 161, -83, 1),
    (15, N'Student coupon', N'STUDENT-015', 30.00, 0.00, 137, NULL, 1),
    (16, N'Bright smile coupon', N'BRIGHT-016', 30.00, 2000.00, 87, NULL, 1),
    (17, N'Cleaning coupon', N'CLEAN-017', 10.00, 0.00, 156, -106, 1),
    (18, N'Fresh start coupon', N'FRESH-018', 20.00, 0.00, 193, 71, 1),
    (19, N'Grin coupon', N'GRIN-019', 10.00, 1500.00, 80, NULL, 1),
    (20, N'Loyalty coupon', N'LOYAL-020', 10.00, 500.00, 46, -93, 1),
    (21, N'Smile coupon', N'SMILE-021', 25.00, 300.00, 83, -106, 1),
    (22, N'New patient welcome', N'WELCOME-022', 10.00, 0.00, 165, -102, 1),
    (23, N'Birthday treat', N'BDAY-023', 10.00, 0.00, 116, NULL, 1),
    (24, N'Family coupon', N'FAMILY-024', 15.00, 0.00, 118, -114, 1),
    (25, N'Student coupon', N'STUDENT-025', 5.00, 500.00, 173, 110, 1),
    (26, N'Bright smile coupon', N'BRIGHT-026', 20.00, 500.00, 159, -69, 1),
    (27, N'Cleaning coupon', N'CLEAN-027', 10.00, 2000.00, 86, 71, 1),
    (28, N'Fresh start coupon', N'FRESH-028', 25.00, 2000.00, 134, NULL, 1),
    (29, N'Grin coupon', N'GRIN-029', 10.00, 0.00, 169, -50, 1),
    (30, N'Loyalty coupon', N'LOYAL-030', 25.00, 2000.00, 65, 28, 0),
    (31, N'Smile coupon', N'SMILE-031', 25.00, 0.00, 124, -71, 1),
    (32, N'New patient welcome', N'WELCOME-032', 10.00, 300.00, 149, 122, 1),
    (33, N'Birthday treat', N'BDAY-033', 15.00, 2000.00, 111, 80, 1),
    (34, N'Family coupon', N'FAMILY-034', 20.00, 0.00, 75, NULL, 1),
    (35, N'Student coupon', N'STUDENT-035', 15.00, 500.00, 79, -62, 1),
    (36, N'Bright smile coupon', N'BRIGHT-036', 25.00, 500.00, 106, -93, 1),
    (37, N'Cleaning coupon', N'CLEAN-037', 10.00, 0.00, 70, -70, 1),
    (38, N'Fresh start coupon', N'FRESH-038', 10.00, 500.00, 114, NULL, 1),
    (39, N'Grin coupon', N'GRIN-039', 10.00, 300.00, 94, NULL, 1),
    (40, N'Loyalty coupon', N'LOYAL-040', 10.00, 500.00, 196, -177, 1),
    (41, N'Smile coupon', N'SMILE-041', 5.00, 2000.00, 41, 7, 1),
    (42, N'New patient welcome', N'WELCOME-042', 30.00, 0.00, 98, NULL, 1),
    (43, N'Birthday treat', N'BDAY-043', 15.00, 2000.00, 105, -33, 1),
    (44, N'Family coupon', N'FAMILY-044', 20.00, 0.00, 140, NULL, 1),
    (45, N'Student coupon', N'STUDENT-045', 10.00, 500.00, 80, 45, 1),
    (46, N'Bright smile coupon', N'BRIGHT-046', 10.00, 500.00, 118, 32, 1),
    (47, N'Cleaning coupon', N'CLEAN-047', 30.00, 300.00, 107, -172, 1),
    (48, N'Fresh start coupon', N'FRESH-048', 15.00, 0.00, 177, NULL, 0),
    (49, N'Grin coupon', N'GRIN-049', 30.00, 0.00, 161, 65, 0),
    (50, N'Loyalty coupon', N'LOYAL-050', 10.00, 1000.00, 86, 48, 1),
    (51, N'Smile coupon', N'SMILE-051', 5.00, 0.00, 71, -150, 1),
    (52, N'New patient welcome', N'WELCOME-052', 5.00, 1500.00, 107, -98, 1),
    (53, N'Birthday treat', N'BDAY-053', 5.00, 2000.00, 65, -50, 1),
    (54, N'Family coupon', N'FAMILY-054', 10.00, 0.00, 98, 20, 1),
    (55, N'Student coupon', N'STUDENT-055', 30.00, 1500.00, 60, -162, 1),
    (56, N'Bright smile coupon', N'BRIGHT-056', 10.00, 2000.00, 165, -54, 0),
    (57, N'Cleaning coupon', N'CLEAN-057', 25.00, 1000.00, 113, 10, 1),
    (58, N'Fresh start coupon', N'FRESH-058', 20.00, 500.00, 102, 72, 1),
    (59, N'Grin coupon', N'GRIN-059', 20.00, 2000.00, 115, 85, 1),
    (60, N'Loyalty coupon', N'LOYAL-060', 5.00, 1000.00, 95, NULL, 1),
    (61, N'July kids sale', N'', 15.00, 0.00, 70, 42, 1),
    (62, N'July braces sale', N'', 10.00, 1000.00, 68, 34, 1),
    (63, N'April kids sale', N'', 15.00, 0.00, 38, 27, 1),
    (64, N'August senior sale', N'', 10.00, 300.00, 88, 65, 1),
    (65, N'September cleaning sale', N'', 15.00, 0.00, 101, 53, 1),
    (66, N'April family sale', N'', 20.00, 1500.00, 50, 31, 0),
    (67, N'June family sale', N'', 20.00, 2000.00, 101, 53, 1),
    (68, N'June whitening sale', N'', 10.00, 0.00, 194, 61, 1),
    (69, N'June kids sale', N'', 20.00, 1500.00, 52, 14, 1),
    (70, N'March braces sale', N'', 15.00, 500.00, 46, 18, 1),
    (71, N'July whitening sale', N'', 20.00, 2000.00, 127, 82, 0),
    (72, N'January senior sale', N'', 15.00, 0.00, 150, 1, 1),
    (73, N'October whitening sale', N'', 15.00, 1500.00, 122, 98, 1),
    (74, N'June senior sale', N'', 15.00, 1500.00, 118, 63, 1),
    (75, N'September check-up sale', N'', 10.00, 500.00, 30, 3, 1),
    (76, N'May fillings sale', N'', 20.00, 1000.00, 46, 38, 1),
    (77, N'February kids sale', N'', 10.00, 0.00, 150, 3, 1),
    (78, N'August kids sale', N'', 25.00, 0.00, 159, 17, 1),
    (79, N'June check-up sale', N'', 30.00, 1000.00, 193, 164, 1),
    (80, N'July fillings sale', N'', 30.00, 300.00, 80, 62, 1),
    (81, N'November cleaning sale', N'', 20.00, 0.00, 124, 25, 1),
    (82, N'January family sale', N'', 5.00, 0.00, 110, 99, 1),
    (83, N'October kids sale', N'', 25.00, 1000.00, 157, 131, 1),
    (84, N'March family sale', N'', 5.00, 2000.00, 119, 9, 1),
    (85, N'August cleaning sale', N'', 15.00, 2000.00, 98, 57, 1),
    (86, N'May kids sale', N'', 15.00, 500.00, 52, 8, 1),
    (87, N'July check-up sale', N'', 10.00, 1500.00, 75, 16, 1),
    (88, N'August fillings sale', N'', 25.00, 500.00, 112, 97, 1),
    (89, N'December check-up sale', N'', 20.00, 0.00, 168, 56, 1),
    (90, N'November check-up sale', N'', 10.00, 300.00, 36, 24, 1),
    (91, N'October cleaning sale', N'', 30.00, 1500.00, 66, 25, 1),
    (92, N'September family sale', N'', 25.00, 1500.00, 193, 128, 1),
    (93, N'January braces sale', N'', 15.00, 0.00, 16, -43, 1),
    (94, N'September whitening sale', N'', 30.00, 0.00, 24, -11, 1),
    (95, N'May cleaning sale', N'', 15.00, 1000.00, 27, -32, 1),
    (96, N'March senior sale', N'', 10.00, 500.00, 8, -25, 1),
    (97, N'January whitening sale', N'', 5.00, 0.00, -26, -47, 1),
    (98, N'October braces sale', N'', 15.00, 500.00, -55, -83, 1),
    (99, N'September fillings sale', N'', 5.00, 0.00, -51, -75, 1),
    (100, N'August braces sale', N'', 10.00, 300.00, -13, -39, 1)
) AS s (SeedNo, DiscountName, Code, DiscountPercent, MinimumSpend, StartAgo, EndAgo, IsActive) ON s.Code <> '' AND t.Code = s.Code
WHEN NOT MATCHED THEN INSERT (DiscountName, Code, DiscountPercent, MinimumSpend, StartsAt, EndsAt, IsActive)
    VALUES (s.DiscountName, s.Code, s.DiscountPercent, s.MinimumSpend, DATEADD(DAY, -s.StartAgo, @day0), DATEADD(DAY, -s.EndAgo, @day0), s.IsActive)
OUTPUT 'Discounts', s.SeedNo, inserted.DiscountID INTO dbo.SeedRows (TableName, SeedNo, RowID);
IF (SELECT COUNT(*) FROM dbo.SeedRows WHERE TableName = 'Discounts') <> 100 THROW 50001, N'Some of these coupon codes are already in the database. Nothing was added.', 1;

COMMIT;
PRINT '03 Discounts.sql: added.';
GO
