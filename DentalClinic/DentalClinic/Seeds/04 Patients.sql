-- 04 Patients.sql
-- 100 patients. Every 5th one is a senior citizen (61 and over), and some are children.
-- Sample data for testing and training. Read README.txt first. Safe to run again: it skips data that is already there.
USE DentalClinicDB;
GO
IF OBJECT_ID('dbo.SeedRows') IS NULL
    -- Remembers which rows are sample data, so "99 Remove seeds.sql" deletes exactly those and nothing else.
    CREATE TABLE dbo.SeedRows (TableName NVARCHAR(30) NOT NULL, SeedNo INT NOT NULL, RowID INT NOT NULL, PRIMARY KEY (TableName, SeedNo));
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF EXISTS (SELECT 1 FROM dbo.SeedRows WHERE TableName = 'Patients') BEGIN PRINT '04 Patients.sql: already added, skipped.'; RETURN; END;
DECLARE @today DATE = GETDATE();
DECLARE @day0 DATETIME = CAST(@today AS DATETIME); -- days in this file are counted back from today

BEGIN TRAN;
MERGE dbo.Patients AS t USING (VALUES
    (1, N'Ricardo Soriano', N'09388275077', 1973, N'Asthmatic'),
    (2, N'Daniel Villanueva', N'09714620985', 13764, N''),
    (3, N'Liza Ramos', N'09278144374', 15564, N'Sensitive teeth'),
    (4, N'Antonio Castillo', N'09416101818', 14476, N'Allergic to penicillin'),
    (5, N'Joshua Torres', N'09202705467', 23987, N'Prefers morning appointments'),
    (6, N'Camille Aquino', N'09737799807', 10446, N'Hypertensive, takes losartan'),
    (7, N'Juan Go', N'09448973006', 18132, N''),
    (8, N'Ramon Rivera', N'09235081838', 20245, N'Hypertensive, takes losartan'),
    (9, N'Michael Lim', N'09499956702', 19361, N''),
    (10, N'Maria Lim', N'09247725915', 29037, N'Hypertensive, takes losartan'),
    (11, N'Fernando Santos', N'09808945348', 3773, N'Asthmatic'),
    (12, N'Francis Castro', N'09219531735', 10339, N''),
    (13, N'Jasmine Yap', N'09939306168', 17568, N'Allergic to latex'),
    (14, N'Kristine Flores', N'09386603819', 18735, N''),
    (15, N'Emmanuel Castro', N'09901840068', 22468, N'Hypertensive, takes losartan'),
    (16, N'Rogelio Santiago', N'09211832120', 9246, N''),
    (17, N'Joy Flores', N'09963659031', 16241, N'Has braces'),
    (18, N'Rafael Andrada', N'09553656339', 12352, N'On blood thinners - check before extraction'),
    (19, N'Andrea Valdez', N'09272321223', 14363, N'Wears dentures'),
    (20, N'Maria Aquino', N'09566529845', 28878, N''),
    (21, N'Corazon Gonzales', N'09587387263', 2645, N'Hypertensive, takes losartan'),
    (22, N'Maria Garcia', N'09724971659', 7824, N'Allergic to latex'),
    (23, N'Angelica Fernandez', N'09128327787', 19798, N'Anxious with needles'),
    (24, N'Kristine Manalo', N'09672420630', 9178, N''),
    (25, N'Rowena Villanueva', N'09117439235', 29843, N'Diabetic'),
    (26, N'Fernando Fernandez', N'09774365731', 15833, N'Wears dentures'),
    (27, N'Lourdes Salazar', N'09558234390', 7932, N'Has braces'),
    (28, N'Ramon Valdez', N'09328625281', 11696, N'Anxious with needles'),
    (29, N'Angelica Lim', N'09158893357', 19449, N''),
    (30, N'Gabriel Valdez', N'09445468587', 24581, N'Diabetic'),
    (31, N'Corazon Ramos', N'09416446050', 3420, N'Hypertensive, takes losartan'),
    (32, N'Christian Garcia', N'09842826393', 13963, N'Prefers morning appointments'),
    (33, N'John Valdez', N'09387758635', 16667, N'Allergic to penicillin'),
    (34, N'Jasmine Manalo', N'09301416032', 6797, N''),
    (35, N'Ernesto Bautista', N'09815340911', 24013, N''),
    (36, N'Jose Mendoza', N'09227184002', 14118, N''),
    (37, N'Corazon Dela Cruz', N'09328581630', 10239, N''),
    (38, N'Camille Chua', N'09913943433', 16226, N''),
    (39, N'John Lopez', N'09141115588', 7731, N''),
    (40, N'Juan Fernandez', N'09375963430', 23306, N''),
    (41, N'Fernando Del Rosario', N'09402853930', 3328, N'Allergic to penicillin'),
    (42, N'Joy Fernandez', N'09885096256', 16997, N'Sensitive teeth'),
    (43, N'Carlo Salazar', N'09229783784', 17207, N'Asthmatic'),
    (44, N'Joshua Cruz', N'09526875488', 15861, N'Anxious with needles'),
    (45, N'Daniel Tomas', N'09918071009', 26915, N''),
    (46, N'Nicole Gutierrez', N'09795232021', 21076, N''),
    (47, N'Roberto Manalo', N'09626983801', 14390, N'Wears dentures'),
    (48, N'Christian Gonzales', N'09135246052', 8246, N'Allergic to latex'),
    (49, N'Joshua Navarro', N'09504228341', 21378, N'Diabetic'),
    (50, N'Daniel Mercado', N'09164831411', 30700, N'Allergic to latex'),
    (51, N'Jasmine Tomas', N'09698883690', 3439, N'Diabetic'),
    (52, N'Rafael Mercado', N'09599962891', 16872, N'Allergic to latex'),
    (53, N'Christian Mendoza', N'09464573451', 19256, N'Hypertensive, takes losartan'),
    (54, N'Gloria Yap', N'09523571518', 10026, N'Hypertensive, takes losartan'),
    (55, N'Rogelio Andrada', N'09103174138', 30458, N'Anxious with needles'),
    (56, N'Gabriel Soriano', N'09583117335', 19111, N''),
    (57, N'Christian Torres', N'09411719653', 19957, N'Hypertensive, takes losartan'),
    (58, N'Ana Fernandez', N'09742175984', 6823, N'Sensitive teeth'),
    (59, N'Mae Castillo', N'09141533508', 19403, N'Asthmatic'),
    (60, N'Jasmine Tan', N'09149230424', 23449, N'Allergic to penicillin'),
    (61, N'Roberto Gutierrez', N'09819524247', 3100, N'Hypertensive, takes losartan'),
    (62, N'Liza Go', N'09472783756', 7821, N'Wears dentures'),
    (63, N'Paolo Domingo', N'09387543390', 11166, N'Diabetic'),
    (64, N'Kristine Tomas', N'09389204089', 7462, N'Allergic to latex'),
    (65, N'Rogelio Pascual', N'09403627229', 25819, N'Asthmatic'),
    (66, N'Fernando Manalo', N'09956962819', 18026, N'Diabetic'),
    (67, N'Carmela Torres', N'09669171069', 15442, N'On blood thinners - check before extraction'),
    (68, N'Mae Rivera', N'09466474147', 11255, N'Allergic to latex'),
    (69, N'Roberto Valdez', N'09564948661', 14368, N'Wears dentures'),
    (70, N'Bea Tan', N'09385850734', 23991, N'Diabetic'),
    (71, N'Emmanuel Santos', N'09225381568', 3564, N'On blood thinners - check before extraction'),
    (72, N'Mark Salazar', N'09544052200', 14685, N'Wears dentures'),
    (73, N'Rowena Castro', N'09776790142', 16603, N''),
    (74, N'Mae Santos', N'09468642200', 20839, N''),
    (75, N'Nicole Tomas', N'09745694156', 22680, N'On blood thinners - check before extraction'),
    (76, N'Rosario Andrada', N'09916417851', 21281, N'Allergic to latex'),
    (77, N'Emmanuel Santiago', N'09462222293', 20487, N'Sensitive teeth'),
    (78, N'Jerome Tomas', N'09229764223', 16497, N'Allergic to penicillin'),
    (79, N'Fernando Rosales', N'09159139485', 7087, N'Wears dentures'),
    (80, N'Alfredo Dela Cruz', N'09884108680', 30879, N'Wears dentures'),
    (81, N'Eduardo Go', N'09523852886', 1953, N'Hypertensive, takes losartan'),
    (82, N'Fernando Andrada', N'09656158191', 13576, N'Sensitive teeth'),
    (83, N'Miguel Yap', N'09909151636', 9966, N'Has braces'),
    (84, N'Daniel Soriano', N'09657194846', 14655, N'Allergic to latex'),
    (85, N'Francis Salazar', N'09495721254', 29133, N''),
    (86, N'Elena Lopez', N'09828166278', 14990, N'Sensitive teeth'),
    (87, N'Erika Domingo', N'09608866163', 11457, N'Allergic to penicillin'),
    (88, N'Teresa Reyes', N'09187034335', 14072, N'Hypertensive, takes losartan'),
    (89, N'Miguel Go', N'09611170627', 13690, N''),
    (90, N'Kristine Mercado', N'09242215952', 28669, N''),
    (91, N'Andrea Gutierrez', N'09269361973', 4030, N'Sensitive teeth'),
    (92, N'Gabriel Manalo', N'09952267558', 9428, N'On blood thinners - check before extraction'),
    (93, N'Jasmine Del Rosario', N'09836547728', 12902, N'Anxious with needles'),
    (94, N'Roberto Flores', N'09116206759', 18135, N''),
    (95, N'Liza Lopez', N'09952931102', 30333, N'Sensitive teeth'),
    (96, N'Elena Castro', N'09474873887', 9239, N'Hypertensive, takes losartan'),
    (97, N'Bea Soriano', N'09706616333', 21087, N''),
    (98, N'Carlo Garcia', N'09669146696', 10672, N''),
    (99, N'Angelica Garcia', N'09957954501', 14453, N''),
    (100, N'Francis Rivera', N'09954443105', 22874, N'Allergic to penicillin')
) AS s (SeedNo, FullName, Phone, BirthAgo, Notes) ON 1 = 0
WHEN NOT MATCHED THEN INSERT (FullName, Phone, BirthDate, Notes) VALUES (s.FullName, s.Phone, DATEADD(DAY, -s.BirthAgo, @today), s.Notes)
OUTPUT 'Patients', s.SeedNo, inserted.PatientID INTO dbo.SeedRows (TableName, SeedNo, RowID);
COMMIT;
PRINT '04 Patients.sql: added.';
GO
