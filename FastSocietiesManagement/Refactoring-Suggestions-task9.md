# Refactoring Suggestions & Architectural Improvements

## Methodology

Based on the comprehensive static code analysis—including Chidamber & Kemerer (CK) metrics, Cyclomatic Complexity calculations, and Fan-Out coupling scores—the following areas have been identified as primary candidates for refactoring. The goal of these suggestions is to improve the codebase's maintainability, enhance its structural cohesion, and optimize its runtime performance in line with modern C# software engineering standards.

---

## Module 1: Student Module

* **Identified Issue:** **Implicit UI State Mapping (High Cyclomatic Complexity in UI Layer)**
* **Analysis:** The `StudentDashboardForm` contains significant conditional logic for UI representation (e.g., `dgvMyMemberships_CellFormatting` with $CC=7$). Hardcoding business-related state visualization (mapping membership statuses to specific colors) within the UI layer violates the principle of separation between representation and state logic. This increases the fragility of the UI whenever a new status or business rule is added.
* **Refactoring Strategy:** **Introduce ViewModels and Value Converters.** Extract the status-to-style mapping logic into a dedicated `MembershipViewModel`. By calculating the "Visual State" at the service or model level, the UI can simply bind to pre-formatted properties, effectively lowering the WMC and LCOM of the `StudentDashboardForm`.

---

## Module 2: Society Head Module

* **Identified Issue:** **Synchronous Data Access Blocking the UI Thread**
* **Analysis:** The `SocietyHeadDashboardForm` and its associated services currently perform all database operations synchronously. As indicated by the high Response for Class ($RFC=61$) and extensive coupling to repository methods, any significant latency in the SQL Server connection will result in the Windows Forms UI thread "freezing." This leads to a poor user experience, especially during multi-step operations like Event Cancellation ($CC=6$).
* **Refactoring Strategy:** **Implement the Asynchronous Programming Model (TAP).** Refactor the `DataAccess` and `Services` layers to use `Task<T>` and the `async/await` keywords. Specifically, update `SocietyRepository` to utilize `ExecuteReaderAsync` and `ExecuteNonQueryAsync`, allowing the UI to remain responsive during long-running I/O operations.

---

## Module 3: Admin Module

* **Identified Issue:** **Violation of Single Responsibility Principle (God Service / High CBO)**
* **Analysis:** The `AdminService` exhibits a "God Service" code smell, with a Coupling Between Objects ($CBO=7$) and a very high Lack of Cohesion ($LCOM=50$). It serves as an aggregate for disparate domains (Students, Societies, Events, Tasks). This architectural bottleneck makes the Admin module difficult to test and highly fragile; an update to any single repository (e.g., `TaskRepository`) triggers a ripple effect through the entire `AdminService` and its dependent UI.
* **Refactoring Strategy:** **Interface Segregation and Service Decomposition.** Decompose the monolithic `AdminService` into granular, specialized services: `StudentManagementService`, `SocietyApprovalService`, and `GlobalReportService`. Each service should be injected into the `AdminDashboardForm` via **Dependency Injection (DI)**, significantly improving cohesion and reducing the maintenance risk of the administrative layer.
