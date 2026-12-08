-- HostelDB setup for the UET Hostel Management System desktop app.
-- Run this complete script in SQL Server Management Studio (SSMS).
-- It creates the HostelDB database, the Students and Rooms tables,
-- and five test rows. Run it once. Safe to run again, it skips
-- anything that already exists.

IF DB_ID('HostelDB') IS NULL
BEGIN
    CREATE DATABASE HostelDB;
END
GO

USE HostelDB;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        roll   INT PRIMARY KEY,
        name   NVARCHAR(100) NOT NULL,
        sem    INT NOT NULL,
        matric REAL NOT NULL,
        fsc    REAL NOT NULL,
        ecat   REAL NOT NULL,
        gpa    REAL NOT NULL,
        merit  REAL NOT NULL,
        pref   INT NOT NULL,
        room   NVARCHAR(50) NOT NULL,
        mess   INT NOT NULL,
        bill   REAL NOT NULL
    );
END
GO

IF OBJECT_ID('dbo.Rooms', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Rooms
    (
        RoomType  NVARCHAR(50) PRIMARY KEY,
        Capacity  INT NULL,
        RoomPrice INT NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Rooms)
BEGIN
    INSERT INTO dbo.Rooms (RoomType, Capacity, RoomPrice) VALUES
        ('Executive Cubicle', 2, 6000),
        ('Standard Cubicle', 5, 4500),
        ('Shared Dorm', NULL, 3000);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (roll, name, sem, matric, fsc, ecat, gpa, merit, pref, room, mess, bill) VALUES
        (3,  'Ali',     1, 1023, 1015, 320, 0,    88.77, 1, 'Executive Cubicle', 1, 15000),
        (9,  'Bilal',   1, 950,  900,  280, 0,    79.41, 1, 'Standard Cubicle',  2, 18000),
        (14, 'Hassan',  2, 0,    0,    0,   3.5,  87.5,  1, 'Executive Cubicle', 1, 15000),
        (19, 'Shumail', 2, 0,    0,    0,   2.63, 65.75, 2, 'Shared Dorm',       1, 12000),
        (27, 'Usman',   2, 0,    0,    0,   3.0,  75,    2, 'Standard Cubicle',  2, 18000);
END
GO

-- Check it worked. You should see 5 students and 3 room types.
SELECT COUNT(*) AS StudentCount FROM dbo.Students;
SELECT roll, name, ROUND(merit, 2) AS merit, room, bill FROM dbo.Students ORDER BY roll;
SELECT * FROM dbo.Rooms;
GO
