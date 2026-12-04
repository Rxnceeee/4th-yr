-- Run this on the SERVER PC: open SSMS, paste everything into a New Query, and click Execute.
-- Safe to run again. It only adds what is missing.

IF DB_ID('StudentDB') IS NULL
    CREATE DATABASE StudentDB;
GO
USE StudentDB;
GO
IF OBJECT_ID('dbo.students') IS NULL
    CREATE TABLE dbo.students (
        student_id INT IDENTITY(1,1) PRIMARY KEY,
        name       NVARCHAR(100)  NOT NULL,
        age        INT            NOT NULL,
        gender     NVARCHAR(10)   NOT NULL,
        address    NVARCHAR(200)  NOT NULL,
        contact    NVARCHAR(30)   NOT NULL,
        course     NVARCHAR(50)   NOT NULL,
        year_level NVARCHAR(20)   NOT NULL,
        photo      VARBINARY(MAX) NOT NULL -- the picture itself, so both PCs can see it
    );
GO