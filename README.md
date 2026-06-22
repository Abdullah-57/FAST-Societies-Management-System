# FAST Societies Management System

## 📖 Overview
The FAST Societies Management System is a comprehensive, enterprise-grade desktop application designed to digitize and streamline the management of student societies at FAST University. Built with a robust 3-tier architecture, it provides a centralized platform for students, society heads, and university administrators to seamlessly handle memberships, events, task delegations, and reporting.

---

## ✨ Core Features

The system implements strict role-based access control with dedicated workflows for three primary user types:

### 🎓 Student Module
* **Account Management:** Secure registration and login authentication.
* **Society Discovery:** Browse and search through university-approved societies.
* **Membership Applications:** Apply to join societies and track approval statuses in real-time.
* **Event Registration:** View upcoming society events, register online, and track event tickets/passcodes.

### 👥 Society Head Module
* **Profile Management:** Update society descriptions and internal profile data.
* **Member Coordination:** Approve or reject pending membership requests and manage active member lists.
* **Event Coordination:** Create, update, and cancel society events.
* **Task Delegation:** Assign specific tasks to society members and monitor completion statuses.

### 🛡️ Admin Module
* **University Oversight:** Monitor and manage all student accounts across the university.
* **Society Moderation:** Create, approve, suspend, or permanently delete societies.
* **Activity Monitoring:** Global dashboard to monitor all active tasks, events, and memberships.
* **Event Approvals:** Act as the final authority for approving or rejecting proposed society events.
* **Global Reporting:** Generate and export university-wide data reports to CSV format.

---

## 🏗️ Architecture & Tech Stack

* **Language:** C#
* **Framework:** .NET Windows Forms (WinForms)
* **Database:** Microsoft SQL Server (ADO.NET)
* **Architecture:** 3-Tier Architecture
  * **Presentation Layer (UI):** Windows Forms dashboards.
  * **Business Logic Layer (BLL):** Service classes enforcing business rules and validations.
  * **Data Access Layer (DAL):** Repository classes handling SQL queries and database connections.

---

## 📊 Software Metrics & Engineering Analysis

In addition to the core application development, this project underwent rigorous software engineering analysis to evaluate its structural integrity, reliability, and usability. The complete findings are documented in the `FINAL_REPORT.pdf` included in this repository.

### 1. Cyclomatic Complexity & Testing
* Mapped the control flow graph for 35 system functions.
* Calculated an average Cyclomatic Complexity of 2.0.
* Developed comprehensive test cases (Boundary, Valid, Invalid, Business Rule) based on decision points.

### 2. Structural Metrics & Maintainability
* Evaluated all modules using the Maintainability Index (MI).
* The **Admin Management Module** achieved the highest score (MI: 93.4), demonstrating excellent code density and perfect simplicity (average CC of 1.0).

### 3. Chidamber & Kemerer (CK) Metrics Suite
* Performed deep Object-Oriented analysis calculating WMC (Weighted Methods per Class), DIT (Depth of Inheritance), NOC, CBO (Coupling), RFC, and LCOM.
* Identified highly coupled UI classes and provided actionable refactoring recommendations (e.g., implementing the MVP pattern).

### 4. Fault Injection & Reliability Analysis
* Simulated 5 injected faults per function to evaluate test suite robustness.
* Utilized Binomial Distribution to calculate the probability of bug detection.
* The `ReportService` proved most reliable, catching 90% of injected faults.

### 5. KLM Usability Evaluation
* Conducted a Keystroke-Level Model (KLM) Human-Computer Interaction analysis.
* Mapped micro-actions (K, M, P, H operators) to mathematically prove UI efficiency.
* Achieved an average task completion time of 14.23 seconds across the system.

### 6. COCOMO Cost Estimation
* Utilized the Intermediate COCOMO (Semi-Detached) mathematical model.
* Calculated exact codebase size (4.106 KLOC) to estimate project effort (12.93 Person-Months), development time (5.72 Months), and optimal team size.

### 7. Documentation Ratio Analysis
* Analyzed code maintainability by comparing comment density to effective lines of code.
* Achieved an acceptable documentation ratio of 10.57 (4,427 LOC / 419 Comments).

---

## 🚀 Setup & Installation

Follow these steps to run the application on your local machine:

### 1. Prerequisites
* **Visual Studio** (2019 or newer recommended) with the ".NET desktop development" workload installed.
* **Microsoft SQL Server** (Express or Developer edition) and **SQL Server Management Studio (SSMS)**.

### 2. Database Setup
1. Open SQL Server Management Studio (SSMS) and connect to your local database engine.
2. Locate the database schema script (e.g., `DatabaseSchema.sql` or similar) included in this repository.
3. Open the script in SSMS and execute it. This will automatically create the `FastSocietiesDB` database, complete with all required tables and foreign key relationships.

### 3. Application Configuration
1. Clone this repository to your local machine:
   ```bash
   git clone [https://github.com/YourUsername/fast-societies-management-system.git](https://github.com/YourUsername/fast-societies-management-system.git)

```

2. Navigate to the project folder and double-click the `FastSocietiesManagement.sln` file to open it in Visual Studio.
3. Update the Database Connection String:
* Open the configuration or repository class where the SQL connection is defined.
* Update the `Data Source` property in the connection string to match your local SQL Server instance name.
* Example: `Data Source=YOUR_PC_NAME\SQLEXPRESS;Initial Catalog=FastSocietiesDB;Integrated Security=True;`



### 4. Build and Run

1. In Visual Studio, go to **Build > Build Solution** (or press `Ctrl+Shift+B`) to restore packages and compile the code.
2. Press **Start** (or `F5`) to launch the application.
3. Use the student registration screen to create a new account, or log in using seeded administrator credentials.

## 👥 Team

* **Abdullah Daoud** * **Talha Mukhtiar** * **Zaid Masood** 