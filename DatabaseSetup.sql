IF DB_ID(N'StudentRecordsDB') IS NULL
BEGIN
    CREATE DATABASE StudentRecordsDB;
END;
GO

USE StudentRecordsDB;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Course NVARCHAR(20) NOT NULL,
        YearLevel INT NOT NULL,
        CONSTRAINT CK_Students_YearLevel
            CHECK (YearLevel BETWEEN 1 AND 4)
    );
END;
GO

SELECT * FROM dbo.Students;
GO