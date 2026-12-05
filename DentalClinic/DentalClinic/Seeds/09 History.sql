-- 09 History.sql
-- 100 history records, one for each paid visit, written by the dentist who treated the patient.
-- Sample data for testing and training. Read README.txt first. Safe to run again: it skips data that is already there.
USE DentalClinicDB;
GO
IF OBJECT_ID('dbo.SeedRows') IS NULL
    -- Remembers which rows are sample data, so "99 Remove seeds.sql" deletes exactly those and nothing else.
    CREATE TABLE dbo.SeedRows (TableName NVARCHAR(30) NOT NULL, SeedNo INT NOT NULL, RowID INT NOT NULL, PRIMARY KEY (TableName, SeedNo));
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'HistoryRecords') BEGIN PRINT '09 History.sql: already added, skipped.'; RETURN; END;
IF NOT EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Patients') BEGIN RAISERROR('09 History.sql needs the Patients sample data first. Run the files in number order.', 16, 1); RETURN; END;
IF NOT EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Services') BEGIN RAISERROR('09 History.sql needs the Services sample data first. Run the files in number order.', 16, 1); RETURN; END;
IF NOT EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Users') BEGIN RAISERROR('09 History.sql needs the Users sample data first. Run the files in number order.', 16, 1); RETURN; END;
DECLARE @today DATE = GETDATE();
DECLARE @day0 DATETIME = CAST(@today AS DATETIME); -- days in this file are counted back from today

BEGIN TRAN;
MERGE dbo.HistoryRecords AS t USING (
    SELECT v.SeedNo, p.RowID AS PatientID, sv.RowID AS ServiceID, DATEADD(DAY, -v.Day, @today) AS VisitDate, v.Notes, u.RowID AS UserID FROM (VALUES
    (1, 86, 62, 119, N'Teeth whitening - take-home kit done on tooth 31. No complications. Advised warm salt water rinse twice a day.', 29),
    (2, 74, 65, 118, N'Gum contouring done on tooth 36. No complications. Advised avoid hard and sticky food.', 23),
    (3, 34, 100, 117, N'Mouth sore treatment done on tooth 25. No complications. Advised return in 1 week for checking.', 29),
    (4, 82, 6, 117, N'Check-up. Impacted 38. Plan discussed with the patient; advised return in 1 week for checking.', 25),
    (5, 69, 49, 117, N'Dental implant - single done on tooth 32. No complications. Advised return in 1 week for checking.', 26),
    (6, 70, 1, 116, N'Check-up. Sensitive 14 and 15. Plan discussed with the patient; advised return in 6 months.', 27),
    (7, 96, 3, 114, N'Check-up. Mild gingivitis. Plan discussed with the patient; advised take the prescribed pain reliever as needed.', 25),
    (8, 42, 33, 114, N'Pulpotomy - baby tooth done on tooth 21. No complications. Advised avoid hard and sticky food.', 24),
    (9, 34, 84, 112, N'Tongue tie release done on tooth 41. No complications. Advised soft diet for 24 hours.', 23),
    (10, 92, 6, 112, N'Check-up. No caries found. Plan discussed with the patient; advised take the prescribed pain reliever as needed.', 22),
    (11, 6, 70, 111, N'Abscess drainage done on tooth 26. No complications. Advised no hot drinks for 2 hours.', 26),
    (12, 20, 47, 110, N'Denture repair done on tooth 33. No complications. Advised warm salt water rinse twice a day.', 26),
    (13, 66, 96, 109, N'Orthodontic wire replacement done on tooth 45. No complications. Advised return in 1 week for checking.', 27),
    (14, 18, 4, 109, N'Check-up. Early caries on 36 and 46. Plan discussed with the patient; advised take the prescribed pain reliever as needed.', 22),
    (15, 46, 47, 109, N'Denture repair done on tooth 43. No complications. Advised no hot drinks for 2 hours.', 24),
    (16, 84, 1, 109, N'Check-up. Impacted 38. Plan discussed with the patient; advised soft diet for 24 hours.', 29),
    (17, 15, 1, 108, N'Check-up. Heavy plaque and calculus. Plan discussed with the patient; advised return in 6 months.', 28),
    (18, 72, 2, 106, N'Check-up. Early caries on 36 and 46. Plan discussed with the patient; advised take the prescribed pain reliever as needed.', 23),
    (19, 86, 4, 105, N'Check-up. Sensitive 14 and 15. Plan discussed with the patient; advised take the prescribed pain reliever as needed.', 25),
    (20, 65, 37, 104, N'Metal crown done on tooth 15. No complications. Advised soft diet for 24 hours.', 27),
    (21, 68, 2, 103, N'Check-up. Sensitive 14 and 15. Plan discussed with the patient; advised soft diet for 24 hours.', 26),
    (22, 53, 5, 102, N'Check-up. Impacted 38. Plan discussed with the patient; advised avoid hard and sticky food.', 26),
    (23, 1, 37, 102, N'Metal crown done on tooth 38. No complications. Advised warm salt water rinse twice a day.', 24),
    (24, 16, 41, 100, N'Dental bridge - 3 units done on tooth 38. No complications. Advised return in 1 week for checking.', 26),
    (25, 25, 11, 100, N'Oral prophylaxis - heavy done on tooth 32. No complications. Advised warm salt water rinse twice a day.', 23),
    (26, 70, 45, 99, N'Partial denture - acrylic done on tooth 14. No complications. Advised take the prescribed pain reliever as needed.', 25),
    (27, 11, 50, 97, N'Implant crown done on tooth 31. No complications. Advised take the prescribed pain reliever as needed.', 26),
    (28, 27, 92, 95, N'Emergency pain relief done on tooth 35. No complications. Advised brush gently and floss daily.', 24),
    (29, 54, 1, 95, N'Check-up. No caries found. Plan discussed with the patient; advised brush gently and floss daily.', 28),
    (30, 38, 23, 94, N'Simple extraction - front tooth done on tooth 45. No complications. Advised brush gently and floss daily.', 29),
    (31, 23, 4, 94, N'Check-up. Fractured filling on 26. Plan discussed with the patient; advised no hot drinks for 2 hours.', 21),
    (32, 96, 60, 92, N'Space maintainer done on tooth 44. No complications. Advised brush gently and floss daily.', 28),
    (33, 5, 2, 91, N'Check-up. Fractured filling on 26. Plan discussed with the patient; advised brush gently and floss daily.', 25),
    (34, 96, 83, 90, N'Stain removal done on tooth 22. No complications. Advised warm salt water rinse twice a day.', 28),
    (35, 8, 94, 90, N'Post-operative check done on tooth 38. No complications. Advised warm salt water rinse twice a day.', 27),
    (36, 2, 77, 88, N'Cephalometric x-ray done on tooth 32. No complications. Advised brush gently and floss daily.', 26),
    (37, 55, 85, 88, N'Oral biopsy done on tooth 38. No complications. Advised take the prescribed pain reliever as needed.', 25),
    (38, 84, 67, 87, N'Gum treatment - per quadrant done on tooth 13. No complications. Advised take the prescribed pain reliever as needed.', 28),
    (39, 48, 88, 86, N'Inlay - porcelain done on tooth 13. No complications. Advised take the prescribed pain reliever as needed.', 24),
    (40, 10, 29, 86, N'Root canal - front tooth done on tooth 27. No complications. Advised return in 6 months.', 24),
    (41, 95, 48, 86, N'Denture reline done on tooth 31. No complications. Advised soft diet for 24 hours.', 29),
    (42, 94, 3, 85, N'Check-up. No caries found. Plan discussed with the patient; advised warm salt water rinse twice a day.', 22),
    (43, 16, 50, 81, N'Implant crown done on tooth 34. No complications. Advised warm salt water rinse twice a day.', 22),
    (44, 87, 5, 79, N'Check-up. Sensitive 14 and 15. Plan discussed with the patient; advised warm salt water rinse twice a day.', 24),
    (45, 47, 85, 79, N'Oral biopsy done on tooth 24. No complications. Advised take the prescribed pain reliever as needed.', 26),
    (46, 48, 44, 75, N'Complete denture - lower done on tooth 43. No complications. Advised return in 6 months.', 23),
    (47, 79, 92, 74, N'Emergency pain relief done on tooth 11. No complications. Advised return in 6 months.', 28),
    (48, 27, 8, 74, N'Check-up. No caries found. Plan discussed with the patient; advised no hot drinks for 2 hours.', 22),
    (49, 62, 6, 73, N'Check-up. Sensitive 14 and 15. Plan discussed with the patient; advised brush gently and floss daily.', 24),
    (50, 69, 5, 72, N'Check-up. Impacted 38. Plan discussed with the patient; advised avoid hard and sticky food.', 27),
    (51, 64, 92, 71, N'Emergency pain relief done on tooth 21. No complications. Advised avoid hard and sticky food.', 28),
    (52, 84, 84, 69, N'Tongue tie release done on tooth 25. No complications. Advised return in 1 week for checking.', 27),
    (53, 16, 36, 68, N'Zirconia crown done on tooth 18. No complications. Advised avoid hard and sticky food.', 25),
    (54, 31, 30, 60, N'Root canal - premolar done on tooth 41. No complications. Advised soft diet for 24 hours.', 26),
    (55, 31, 28, 57, N'Baby tooth extraction done on tooth 27. No complications. Advised return in 1 week for checking.', 27),
    (56, 74, 56, 54, N'Clear aligners done on tooth 28. No complications. Advised brush gently and floss daily.', 23),
    (57, 17, 31, 49, N'Root canal - molar done on tooth 25. No complications. Advised brush gently and floss daily.', 21),
    (58, 47, 91, 47, N'Splinting of loose teeth done on tooth 25. No complications. Advised return in 6 months.', 24),
    (59, 77, 86, 47, N'Cyst removal done on tooth 22. No complications. Advised return in 1 week for checking.', 21),
    (60, 85, 13, 47, N'Root planing - per quadrant done on tooth 47. No complications. Advised warm salt water rinse twice a day.', 22),
    (61, 6, 1, 46, N'Check-up. Crowding of lower front teeth. Plan discussed with the patient; advised return in 1 week for checking.', 25),
    (62, 68, 5, 45, N'Check-up. Impacted 38. Plan discussed with the patient; advised warm salt water rinse twice a day.', 29),
    (63, 48, 44, 44, N'Complete denture - lower done on tooth 44. No complications. Advised brush gently and floss daily.', 23),
    (64, 88, 41, 43, N'Dental bridge - 3 units done on tooth 44. No complications. Advised return in 6 months.', 23),
    (65, 31, 52, 41, N'Sinus lift done on tooth 25. No complications. Advised take the prescribed pain reliever as needed.', 28),
    (66, 98, 3, 40, N'Check-up. No caries found. Plan discussed with the patient; advised warm salt water rinse twice a day.', 26),
    (67, 83, 49, 38, N'Dental implant - single done on tooth 26. No complications. Advised no hot drinks for 2 hours.', 27),
    (68, 42, 2, 37, N'Check-up. Fractured filling on 26. Plan discussed with the patient; advised return in 1 week for checking.', 29),
    (69, 33, 80, 36, N'Study models done on tooth 24. No complications. Advised avoid hard and sticky food.', 29),
    (70, 88, 26, 33, N'Wisdom tooth removal - erupted done on tooth 45. No complications. Advised avoid hard and sticky food.', 25),
    (71, 54, 28, 33, N'Baby tooth extraction done on tooth 34. No complications. Advised avoid hard and sticky food.', 26),
    (72, 64, 60, 32, N'Space maintainer done on tooth 21. No complications. Advised warm salt water rinse twice a day.', 22),
    (73, 87, 31, 31, N'Root canal - molar done on tooth 17. No complications. Advised warm salt water rinse twice a day.', 28),
    (74, 55, 2, 30, N'Check-up. Heavy plaque and calculus. Plan discussed with the patient; advised return in 6 months.', 29),
    (75, 1, 13, 29, N'Root planing - per quadrant done on tooth 21. No complications. Advised no hot drinks for 2 hours.', 27),
    (76, 78, 6, 28, N'Check-up. Fractured filling on 26. Plan discussed with the patient; advised soft diet for 24 hours.', 22),
    (77, 55, 5, 27, N'Check-up. No caries found. Plan discussed with the patient; advised avoid hard and sticky food.', 28),
    (78, 18, 36, 27, N'Zirconia crown done on tooth 27. No complications. Advised return in 6 months.', 24),
    (79, 76, 51, 27, N'Bone graft done on tooth 23. No complications. Advised soft diet for 24 hours.', 24),
    (80, 53, 89, 26, N'Onlay - porcelain done on tooth 33. No complications. Advised soft diet for 24 hours.', 26),
    (81, 29, 2, 20, N'Check-up. No caries found. Plan discussed with the patient; advised return in 1 week for checking.', 23),
    (82, 66, 12, 19, N'Deep scaling - per quadrant done on tooth 16. No complications. Advised return in 6 months.', 28),
    (83, 7, 67, 17, N'Gum treatment - per quadrant done on tooth 37. No complications. Advised take the prescribed pain reliever as needed.', 28),
    (84, 11, 40, 17, N'Crown re-cementing done on tooth 11. No complications. Advised avoid hard and sticky food.', 21),
    (85, 53, 3, 17, N'Check-up. Impacted 38. Plan discussed with the patient; advised warm salt water rinse twice a day.', 25),
    (86, 35, 71, 17, N'Dry socket treatment done on tooth 21. No complications. Advised take the prescribed pain reliever as needed.', 24),
    (87, 3, 45, 16, N'Partial denture - acrylic done on tooth 47. No complications. Advised no hot drinks for 2 hours.', 29),
    (88, 91, 39, 16, N'Temporary crown done on tooth 25. No complications. Advised avoid hard and sticky food.', 29),
    (89, 46, 5, 14, N'Check-up. Heavy plaque and calculus. Plan discussed with the patient; advised no hot drinks for 2 hours.', 22),
    (90, 67, 5, 12, N'Check-up. No caries found. Plan discussed with the patient; advised return in 1 week for checking.', 28),
    (91, 64, 65, 12, N'Gum contouring done on tooth 44. No complications. Advised soft diet for 24 hours.', 26),
    (92, 34, 85, 11, N'Oral biopsy done on tooth 17. No complications. Advised avoid hard and sticky food.', 29),
    (93, 46, 42, 11, N'Maryland bridge done on tooth 31. No complications. Advised soft diet for 24 hours.', 21),
    (94, 19, 2, 7, N'Check-up. No caries found. Plan discussed with the patient; advised avoid hard and sticky food.', 25),
    (95, 93, 98, 5, N'Fluoride varnish - child done on tooth 41. No complications. Advised take the prescribed pain reliever as needed.', 26),
    (96, 3, 58, 3, N'Retainer - removable done on tooth 15. No complications. Advised take the prescribed pain reliever as needed.', 29),
    (97, 52, 63, 1, N'Veneer - composite done on tooth 12. No complications. Advised no hot drinks for 2 hours.', 27),
    (98, 39, 83, 0, N'Stain removal done on tooth 14. No complications. Advised brush gently and floss daily.', 24),
    (99, 75, 62, 0, N'Teeth whitening - take-home kit done on tooth 35. No complications. Advised warm salt water rinse twice a day.', 23),
    (100, 40, 65, 0, N'Gum contouring done on tooth 11. No complications. Advised brush gently and floss daily.', 28)
    ) AS v (SeedNo, PatientNo, ServiceNo, Day, Notes, UserNo)
    JOIN dbo.SeedRows p ON p.TableName = 'Patients' AND p.SeedNo = v.PatientNo
    JOIN dbo.SeedRows sv ON sv.TableName = 'Services' AND sv.SeedNo = v.ServiceNo
    JOIN dbo.SeedRows u ON u.TableName = 'Users' AND u.SeedNo = v.UserNo
) AS s ON 1 = 0
WHEN NOT MATCHED THEN INSERT (PatientID, ServiceID, VisitDate, Notes, UserID) VALUES (s.PatientID, s.ServiceID, s.VisitDate, s.Notes, s.UserID)
OUTPUT 'HistoryRecords', s.SeedNo, inserted.RecordID INTO dbo.SeedRows (TableName, SeedNo, RowID);
IF (SELECT COUNT(*) FROM dbo.SeedRows WHERE TableName = 'HistoryRecords') <> 100 THROW 50001, N'A patient, service or user of the sample data is missing. Nothing was added.', 1;

COMMIT;
PRINT '09 History.sql: added.';
GO
