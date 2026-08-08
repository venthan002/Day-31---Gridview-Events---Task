CREATE DATABASE StudentDB;
GO

USE StudentDB;
GO

CREATE TABLE Students
(
    Id INT PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Age INT NOT NULL
);
GO

INSERT INTO Students (Id, FirstName, LastName, Age)
VALUES
(1, 'Arun', 'Kumar', 21),
(2, 'Priya', 'Raj', 22);
GO
