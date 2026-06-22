# Task 1: Application Generation & Database Schema

## 1. System Architecture & Tech Stack

The FAST Societies Management System was developed using an AI-assisted generation process, leveraging powerful coding agents to transform high-level functional requirements into a production-ready desktop application. The system is built on a modern, robust tech stack designed for high reliability and data integrity.

**Tech Stack:**
*   **Language:** C# .NET
*   **Framework:** Windows Forms (WinForms)
*   **Database:** SQL Server
*   **Data Access:** ADO.NET with SQL Client

The application implements a strict **3-Tier Architecture** to ensure a clean separation of concerns and maintainability:
1.  **Presentation Layer (UI):** Manages user interaction and data visualization via responsive Windows Forms.
2.  **Business Logic Layer (Services):** Enforces business rules, handles complex logic, and serves as an intermediary between the UI and data layers.
3.  **Data Access Layer (DataAccess):** Directly interacts with the SQL Server database using repository patterns to perform CRUD operations.

---

## 2. Entity Relationship Diagram (ERD)

The system's relational data model, which defines how users, societies, and events interact, is visually represented below.

![Database ERD](./ERD.png) 

---

## 3. Database Schema Definitions

### **Table: USERS**
| Column Name | Data Type | Constraints / Description |
| --- | --- | --- |
| UserID | int | Primary Key, Identity (1,1) |
| FullName | nvarchar(100) | Not Null |
| Email | nvarchar(100) | Not Null, Unique |
| PasswordHash | nvarchar(255) | Not Null |
| Role | nvarchar(20) | Not Null (Student, SocietyHead, Admin) |

### **Table: SOCIETIES**
| Column Name | Data Type | Constraints / Description |
| --- | --- | --- |
| SocietyID | int | Primary Key, Identity (1,1) |
| HeadUserID | int | Foreign Key (USERS.UserID), Nullable |
| Name | nvarchar(100) | Not Null |
| Description | nvarchar(max) | Nullable |
| ApprovalStatus | nvarchar(20) | Not Null (Pending, Approved, Rejected) |

### **Table: MEMBERSHIPS**
| Column Name | Data Type | Constraints / Description |
| --- | --- | --- |
| MembershipID | int | Primary Key, Identity (1,1) |
| StudentID | int | Foreign Key (USERS.UserID), Not Null |
| SocietyID | int | Foreign Key (SOCIETIES.SocietyID), Not Null |
| Status | nvarchar(20) | Not Null (Pending, Approved, Rejected) |

### **Table: EVENTS**
| Column Name | Data Type | Constraints / Description |
| --- | --- | --- |
| EventID | int | Primary Key, Identity (1,1) |
| SocietyID | int | Foreign Key (SOCIETIES.SocietyID), Not Null |
| Title | nvarchar(100) | Not Null |
| Description | nvarchar(max) | Nullable |
| EventDate | datetime | Not Null |
| ApprovalStatus | nvarchar(20) | Not Null (Pending, Approved, Rejected) |

### **Table: EVENT_REGISTRATIONS**
| Column Name | Data Type | Constraints / Description |
| --- | --- | --- |
| RegistrationID | int | Primary Key, Identity (1,1) |
| StudentID | int | Foreign Key (USERS.UserID), Not Null |
| EventID | int | Foreign Key (EVENTS.EventID), Not Null |
| RegistrationDate | datetime | Not Null, Default: GETDATE() |
| TicketPassCode | nvarchar(50) | Not Null |

### **Table: TASKS**
| Column Name | Data Type | Constraints / Description |
| --- | --- | --- |
| TaskID | int | Primary Key, Identity (1,1) |
| SocietyID | int | Foreign Key (SOCIETIES.SocietyID), Not Null |
| AssignedToStudentID | int | Foreign Key (USERS.UserID), Not Null |
| Description | nvarchar(max) | Not Null |
| Status | nvarchar(20) | Not Null (Pending, Completed) |

---

## 4. Code Deliverables Summary

The full source code for the FAST Societies Management System, encompassing the UI, Services, and DataAccess layers, has been successfully generated and tested. The implementation strictly adheres to the database schema defined above, with all foreign key relationships and data constraints enforced at both the code and database levels. This documentation serves as the foundational blueprint for the system's architecture and relational integrity.
