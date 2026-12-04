-- Run this once in SQL Server before opening Activity 1 (Default.aspx)
IF DB_ID('asp_website') IS NULL
    CREATE DATABASE asp_website;
GO

USE asp_website;
GO

IF OBJECT_ID('users') IS NULL
    CREATE TABLE users (
        user_id      INT IDENTITY(1,1) PRIMARY KEY,
        username     VARCHAR(255),
        password     VARCHAR(255),
        display_name VARCHAR(255),
        user_type    INT
    );
GO
