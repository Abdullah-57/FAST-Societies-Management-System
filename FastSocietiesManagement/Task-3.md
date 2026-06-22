# Task 3: Structural Metric Analysis & Module Justification

## Selected Metric: Coupling (Fan-Out)

Coupling, specifically Fan-Out, is a structural metric that measures the number of distinct external classes or components a particular module depends on. In professional software architecture, high coupling (high Fan-Out) indicates a "fragile" design where changes in one component can cause cascading failures across many others. Conversely, low coupling is a critical structural indicator of a high-quality system; it ensures that modules are self-contained, easier to test in isolation, and significantly more maintainable over time. By minimizing Fan-Out, we create a decoupled architecture that allows for independent evolution of the DataAccess, Business Logic, and UI layers.

## Comparative Analysis

| Module | Feature | Coupling Score (Fan-Out) | Dependent Classes Identified |
| --- | --- | --- | --- |
| **Student** | Register Account | 3 | `AuthService`, `UserRepository`, `User` |
| **Student** | Login & Routing | 6 | `AuthService`, `UserRepository`, `User`, `StudentDashboardForm`, `SocietyHeadDashboardForm`, `AdminDashboardForm` |
| **Student** | Browse Societies | 4 | `SocietyService`, `SocietyRepository`, `Society`, `User` |
| **Student** | Apply for Memberships | 3 | `MembershipService`, `MembershipRepository`, `User` |
| **Student** | View Events | 3 | `EventService`, `EventRepository`, `User` |
| **Student** | Register for Events | 3 | `EventService`, `EventRepository`, `User` |
| **Society Head** | Manage Profile | 4 | `SocietyService`, `SocietyRepository`, `Society`, `User` |
| **Society Head** | Approve/Reject Memberships | 3 | `MembershipService`, `MembershipRepository`, `User` |
| **Society Head** | Manage Members | 3 | `MembershipService`, `MembershipRepository`, `User` |
| **Society Head** | Manage Events | 4 | `EventService`, `EventRepository`, `Event`, `User` |
| **Society Head** | Assign Tasks | 3 | `TaskService`, `TaskRepository`, `User` |
| **Society Head** | Generate Reports | 4 | `ReportService`, `DataTable`, `File`, `User` |
| **Admin** | Manage Students | 3 | `AdminService`, `UserRepository`, `User` |
| **Admin** | Manage Societies | 4 | `AdminService`, `SocietyRepository`, `Society`, `User` |
| **Admin** | Monitor Activity | 6 | `AdminService`, `EventRepository`, `MembershipRepository`, `TaskRepository`, `User`, `DataTable` |
| **Admin** | Approve Events | 3 | `AdminService`, `EventRepository`, `User` |
| **Admin** | Generate Global Reports | 6 | `AdminService`, `ReportService`, `DataTable`, `File`, `User`, `StringBuilder` |

## Module Averages

* **Student Module Average Coupling:** 3.67
* **Society Head Module Average Coupling:** 3.50
* **Admin Module Average Coupling:** 4.40

## Conclusion & Justification

Based on the structural analysis of Fan-Out scores, the **Society Head Module** is identified as the structurally superior module of the FAST Societies Management System.

### **Architectural Defense:**

1.  **Lowest Average Coupling (3.50):** The Society Head module maintains the most consistent and localized dependency graph. Unlike the Student module, which is heavily coupled to multiple UI forms for routing during Login (Score: 6), or the Admin module, which suffers from "Facade Coupling" through the generalized `AdminService`, the Society Head module interacts with granular, domain-specific services.
2.  **High Functional Cohesion:** Each feature within the Society Head module (e.g., Manage Members, Manage Events) is tightly mapped to a specific service that follows the Single Responsibility Principle. For instance, Member management only depends on the `MembershipService` and its repository, ensuring that changes to the Event or Task domains do not impact membership logic.
3.  **Resilience to Change:** Because the Society Head features are self-contained and decoupled from the global administrative facade, this module is the least fragile. A database schema change in the `Users` table or a UI overhaul in the `AdminDashboard` will have minimal to no impact on the Society Head's ability to manage society-specific data.
4.  **Superior Modularity:** The module effectively balances the use of business models (`Society`, `Event`) and utility services (`ReportService`) without over-extending its dependency surface area. This makes it the ideal candidate for potential extraction into a micro-service or a separate library in future iterations.

In summary, the Society Head module represents the pinnacle of clean architectural design in this application, adhering strictly to the principles of separation of concerns and minimal dependency.
