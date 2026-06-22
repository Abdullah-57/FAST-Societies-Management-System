# FAST Societies Management System - AI Development Guidelines

## Project Context
This is a C# .NET Windows Forms application backed by a SQL Server database. 
The application manages university student societies, handling three user roles: Student, SocietyHead, and Admin.

## STRICT Architectural Rules
To maintain high Object-Oriented design metrics (Coupling, Cohesion, Complexity), this project STRICTLY follows a 3-Tier Architecture. 
**DO NOT write database connections or business logic directly inside Windows Forms (`Form.cs`) files.**

The solution is divided into the following namespaces/folders:
1.  **Models:** Plain C# classes mirroring the database tables.
2.  **DataAccess:** Classes handling SQL Server connections using `Microsoft.Data.SqlClient`. Must utilize the centralized `DatabaseConfig.GetConnection()` method.
3.  **Services:** Business logic layer that validates rules before calling DataAccess.
4.  **UI (Forms):** The presentation layer. Forms should only collect user input, pass it to Services, and display the result.

## The Standard Development Flow
When asked to implement a new feature (e.g., "Student Login" or "Create Event"), the AI must follow this exact sequence:

1.  **Model:** Verify or create the necessary C# class in the `Models` folder.
2.  **DataAccess:** Create or update a repository class (e.g., `UserRepository.cs`) to handle the SQL `INSERT`, `UPDATE`, `SELECT`, or `DELETE`.
3.  **Service:** Create or update a service class (e.g., `AuthService.cs`) to handle validation, password hashing, and business rules.
4.  **UI:** Provide the C# code needed to wire the Form's button click events to the Service layer. (Note: Do not attempt to write or modify `Form.Designer.cs` code unless explicitly requested, as the developer will build the UI manually using the Visual Studio drag-and-drop designer).

---

## Database Schema (Single Source of Truth)
The following SQL schema is the definitive structure for the `FASTSocietiesDB` database. All C# Models and DataAccess queries must strictly adhere to these table names, column names, and foreign key relationships.

```sql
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