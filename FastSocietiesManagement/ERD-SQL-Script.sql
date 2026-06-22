CREATE DATABASE FASTSocietiesDB;
GO

USE FASTSocietiesDB;
GO

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(50) NOT NULL CHECK (Role IN ('Student', 'SocietyHead', 'Admin'))
);

CREATE TABLE Societies (
    SocietyID INT PRIMARY KEY IDENTITY(1,1),
    HeadUserID INT FOREIGN KEY REFERENCES Users(UserID),
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(MAX),
    ApprovalStatus VARCHAR(50) DEFAULT 'Pending' CHECK (ApprovalStatus IN ('Pending', 'Approved', 'Suspended'))
);

CREATE TABLE Memberships (
    MembershipID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT FOREIGN KEY REFERENCES Users(UserID),
    SocietyID INT FOREIGN KEY REFERENCES Societies(SocietyID),
    Status VARCHAR(50) DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Approved', 'Rejected'))
);

CREATE TABLE Events (
    EventID INT PRIMARY KEY IDENTITY(1,1),
    SocietyID INT FOREIGN KEY REFERENCES Societies(SocietyID),
    Title VARCHAR(200) NOT NULL,
    Description VARCHAR(MAX),
    EventDate DATETIME,
    ApprovalStatus VARCHAR(50) DEFAULT 'Pending' CHECK (ApprovalStatus IN ('Pending', 'Approved', 'Cancelled'))
);

CREATE TABLE EventRegistrations (
    RegistrationID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT FOREIGN KEY REFERENCES Users(UserID),
    EventID INT FOREIGN KEY REFERENCES Events(EventID),
    RegistrationDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    TicketPassCode VARCHAR(100) UNIQUE
);

CREATE TABLE Tasks (
    TaskID INT PRIMARY KEY IDENTITY(1,1),
    SocietyID INT FOREIGN KEY REFERENCES Societies(SocietyID),
    AssignedToStudentID INT FOREIGN KEY REFERENCES Users(UserID),
    Description VARCHAR(MAX) NOT NULL,
    Status VARCHAR(50) DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Completed'))
);

SELECT * FROM Users;
SELECT * FROM Societies;
SELECT * FROM Memberships;
SELECT * FROM Events;
SELECT * FROM EventRegistrations;
SELECT * FROM Tasks;

TRUNCATE TABLE Users;

DELETE FROM YourTableName;


DELETE FROM Users WHERE UserID = 2; -- e.g., WHERE ID = 5

INSERT INTO Societies (Name, Description, ApprovalStatus) 
VALUES ('FAST Coding Club', 'A society for aspiring software engineers.', 'Approved');


-- Add a second society to prove multiple joins
INSERT INTO Societies (Name, Description, ApprovalStatus) 
VALUES ('FAST Gaming Society', 'Competitive E-Sports and casual gaming.', 'Approved');

-- Manually approve your first application (Assuming MembershipID 1 is your FAST Coding Club app)
UPDATE Memberships SET Status = 'Approved' WHERE MembershipID = 1;

INSERT INTO Events (SocietyID, Title, Description, EventDate, ApprovalStatus) 
VALUES (1, 'AI & Future Tech Summit', 'A deep dive into LLMs and Software Engineering.', DATEADD(day, 14, GETDATE()), 'Approved');

-- 1. Approve the society so it's fully active
UPDATE Societies SET ApprovalStatus = 'Approved' WHERE SocietyID = 3;

-- 2. Create a pending membership request from Talha (UserID 3) to the Software Engineering Society (SocietyID 3)
INSERT INTO Memberships (StudentID, SocietyID, Status) VALUES (3, 3, 'Pending');

INSERT INTO Users (FullName, Email, PasswordHash, Role) 
VALUES ('Abdullah Nuski', 'abdullahnuski@nu.edu.pk', '123', 'Admin');