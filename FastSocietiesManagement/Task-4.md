# Task 4: Chidamber & Kemerer (CK) Metrics Analysis

## 1. Methodology & Metric Definitions

The Chidamber & Kemerer (CK) metric suite is a industry-standard set of metrics used to evaluate the design and quality of Object-Oriented software. By measuring inheritance, complexity, and coupling, we can identify architectural risks such as "God Objects" or fragile inheritance structures.

*   **WMC (Weighted Methods per Class):** The sum of the cyclomatic complexity of all methods in a class. It indicates the total cognitive load required to maintain the class.
*   **DIT (Depth of Inheritance Tree):** The distance of a class from the root of the hierarchy (`Object`). Higher DIT increases complexity due to inherited behaviors.
*   **NOC (Number of Children):** The number of immediate subclasses. It measures the breadth of the class's impact on the hierarchy.
*   **CBO (Coupling Between Objects):** The count of other classes a class is coupled to. High CBO indicates low modularity.
*   **RFC (Response for Class):** The set of methods that can be executed in response to a message, including local and external method calls.
*   **LCOM (Lack of Cohesion in Methods):** Measures how many methods do NOT share class-level fields. High LCOM suggests the class may be doing too many unrelated things.

## 2. CK Metrics Data Table

| Class Name | Layer | WMC | DIT | NOC | CBO | RFC | LCOM |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `User` | Model | 0 | 1 | 0 | 0 | 0 | 0 |
| `Society` | Model | 0 | 1 | 0 | 0 | 0 | 0 |
| `Event` | Model | 0 | 1 | 0 | 0 | 0 | 0 |
| `Task` | Model | 0 | 1 | 0 | 0 | 0 | 0 |
| `Membership` | Model | 0 | 1 | 0 | 0 | 0 | 0 |
| `EventRegistration` | Model | 0 | 1 | 0 | 0 | 0 | 0 |
| `EventRepository` | Data | 15 | 1 | 0 | 3 | 19 | 11 |
| `MembershipRepository` | Data | 7 | 1 | 0 | 2 | 13 | 7 |
| `SocietyRepository` | Data | 17 | 1 | 0 | 5 | 17 | 7 |
| `TaskRepository` | Data | 3 | 1 | 0 | 2 | 8 | 3 |
| `UserRepository` | Data | 12 | 1 | 0 | 4 | 13 | 5 |
| `DatabaseConfig` | Data | 1 | 1 | 0 | 1 | 2 | 0 |
| `AdminService` | Service | 12 | 1 | 0 | 7 | 24 | 50 |
| `AuthService` | Service | 11 | 1 | 0 | 4 | 13 | 1 |
| `EventService` | Service | 16 | 1 | 0 | 4 | 17 | 6 |
| `MembershipService` | Service | 9 | 1 | 0 | 2 | 12 | 5 |
| `ReportService` | Service | 12 | 1 | 0 | 3 | 12 | 1 |
| `SocietyService` | Service | 5 | 1 | 0 | 3 | 7 | 2 |
| `TaskService` | Service | 3 | 1 | 0 | 2 | 5 | 1 |
| `AdminDashboardForm` | UI | 58 | 8 | 0 | 6 | 53 | 20 |
| `LoginForm` | UI | 8 | 8 | 0 | 5 | 18 | 3 |
| `RegisterForm` | UI | 6 | 8 | 0 | 2 | 12 | 4 |
| `SocietyHeadDashboardForm` | UI | 74 | 8 | 0 | 7 | 61 | 15 |
| `StudentDashboardForm` | UI | 32 | 8 | 0 | 5 | 23 | 7 |
| `Form1` | UI | 3 | 8 | 0 | 2 | 6 | 2 |
| `Program` | Root | 1 | 1 | 0 | 2 | 4 | 0 |

## 3. Architectural Analysis & Key Findings

*   **Maximum Depth of Inheritance (DIT):** All Form classes (e.g., `SocietyHeadDashboardForm`, `AdminDashboardForm`) have the highest DIT of 8. This is due to the deep standard .NET hierarchy where WinForms components inherit through `Control`, `ScrollableControl`, and `Form`.
*   **Highest and Lowest WMC:** `SocietyHeadDashboardForm` has the highest WMC (74) due to managing complex society workflows (members, events, tasks). The lowest WMC (0) belongs to the `Models` classes, which are pure data containers with no logic.
*   **Class with the Greatest Number of Children (NOC):** All classes have an NOC of 0. This indicates that the application architecture prioritizes composition over inheritance for its internal logic, which is a modern best practice.
*   **Most Complex Class:** `SocietyHeadDashboardForm` is the most complex class based on its high WMC (74) and RFC (61). It acts as the primary orchestrator for all society head operations, leading to a high response set.
*   **Most Coupled Class (Highest CBO):** `AdminService` and `SocietyHeadDashboardForm` share the highest CBO (7). `AdminService` is coupled to every repository in the system, while the Society Head UI depends on all business services to fulfill its multi-faceted role.
*   **Least Cohesive Class (Highest LCOM):** `AdminService` has the highest LCOM (50) because its methods are delegates to unrelated repositories (Students, Societies, Tasks), meaning each method operates on a different internal field without sharing state.
