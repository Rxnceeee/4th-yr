-- 99 Remove seeds.sql
-- Deletes all the sample data added by the files in this folder, and nothing else.
-- If real records were made that use sample data (for example a real bill for a sample patient),
-- SQL Server stops with a REFERENCE constraint error and nothing is deleted.
USE DentalClinicDB;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF OBJECT_ID('dbo.SeedRows') IS NULL BEGIN PRINT 'There is no sample data to remove.'; RETURN; END;
BEGIN TRAN;
DELETE x FROM dbo.SaleItems x JOIN dbo.SeedRows r ON r.TableName = 'SaleItems' AND r.RowID = x.SaleItemID;
PRINT 'SaleItems: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.StockMoves x JOIN dbo.SeedRows r ON r.TableName = 'StockMoves' AND r.RowID = x.MoveID;
PRINT 'StockMoves: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.Sales x JOIN dbo.SeedRows r ON r.TableName = 'Sales' AND r.RowID = x.SaleID;
PRINT 'Sales: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.BillItems x JOIN dbo.SeedRows r ON r.TableName = 'BillItems' AND r.RowID = x.BillItemID;
PRINT 'BillItems: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.Bills x JOIN dbo.SeedRows r ON r.TableName = 'Bills' AND r.RowID = x.BillID;
PRINT 'Bills: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.AddedServices x JOIN dbo.SeedRows r ON r.TableName = 'AddedServices' AND r.RowID = x.AddedID;
PRINT 'AddedServices: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.HistoryRecords x JOIN dbo.SeedRows r ON r.TableName = 'HistoryRecords' AND r.RowID = x.RecordID;
PRINT 'HistoryRecords: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.PatientFiles x JOIN dbo.SeedRows r ON r.TableName = 'PatientFiles' AND r.RowID = x.FileID;
PRINT 'PatientFiles: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.QueueEntries x JOIN dbo.SeedRows r ON r.TableName = 'QueueEntries' AND r.RowID = x.QueueID;
PRINT 'QueueEntries: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.Users x JOIN dbo.SeedRows r ON r.TableName = 'Users' AND r.RowID = x.UserID;
PRINT 'Users: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.Patients x JOIN dbo.SeedRows r ON r.TableName = 'Patients' AND r.RowID = x.PatientID;
PRINT 'Patients: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.Items x JOIN dbo.SeedRows r ON r.TableName = 'Items' AND r.RowID = x.ItemID;
PRINT 'Items: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.Discounts x JOIN dbo.SeedRows r ON r.TableName = 'Discounts' AND r.RowID = x.DiscountID;
PRINT 'Discounts: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.Services x JOIN dbo.SeedRows r ON r.TableName = 'Services' AND r.RowID = x.ServiceID;
PRINT 'Services: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DELETE x FROM dbo.Units x JOIN dbo.SeedRows r ON r.TableName = 'Units' AND r.RowID = x.UnitID;
PRINT 'Units: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' removed';
DROP TABLE dbo.SeedRows;
COMMIT;
PRINT 'All sample data was removed.';
GO