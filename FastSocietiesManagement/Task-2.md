# Task 2: Cyclomatic Complexity & Test Case Generation

## Methodology

This report presents a static code analysis of the FAST Societies Management System, focusing on the DataAccess, Services, and UI layers. The analysis evaluates the internal logic of each method through Cyclomatic Complexity (CC) and defines comprehensive test cases.

**Cyclomatic Complexity Calculation:**
Cyclomatic Complexity is calculated by counting the number of decision points in the source code. The formula used is:
`CC = (Number of control flow statements) + 1`
Control flow statements included in the count are: `if`, `else if`, `switch`, `case`, `for`, `foreach`, `while`, `catch`, `&&`, `||`, and ternary operators (`?`).

**Testing Strategy:**
The test cases are generated using a combination of the following strategies:
*   **Equivalence Partitioning:** Dividing input data into valid and invalid partitions to ensure all types of inputs are handled.
*   **Boundary Value Analysis:** Testing the edges of input ranges (e.g., empty strings, null values, future vs. past dates).
*   **Error Guessing:** Identifying potential failure points such as database connection issues or role-based access violations.

---

## Analysis Results

| Class.Function Name | Cyclomatic Complexity | Test Case Inputs (Positive & Negative paths) |
| --- | --- | --- |
| `EventRepository.GetUpcomingEvents` | 1 | **TC1 (Success):** No inputs required. Returns list of approved future events. |
| `EventRepository.HasExistingRegistration` | 1 | **TC1 (Positive):** studentId=1, eventId=101 (Registered) <br> **TC2 (Negative):** studentId=1, eventId=999 (Not registered) |
| `EventRepository.InsertEventRegistration` | 1 | **TC1 (Success):** studentId=1, eventId=101, passCode="XYZ123" <br> **TC2 (Failure):** Duplicate primary key or invalid FK. |
| `EventRepository.GetMyTickets` | 1 | **TC1 (Success):** studentId=1 <br> **TC2 (Empty):** studentId=999 (No tickets) |
| `EventRepository.GetEventsBySociety` | 1 | **TC1 (Success):** societyId=5 <br> **TC2 (Empty):** societyId=0 |
| `EventRepository.InsertEvent` | 3 | **TC1 (Valid):** ev={SocietyID=1, Title="Annual Dinner", EventDate=NextWeek} <br> **TC2 (Null Description):** ev.Description=null <br> **TC3 (Null Date):** ev.EventDate=null |
| `EventRepository.UpdateEvent` | 3 | **TC1 (Success):** ev={EventID=1, Title="Updated Title"} <br> **TC2 (Null Desc):** ev.Description="" <br> **TC3 (Failure):** EventID=0 |
| `EventRepository.CancelEvent` | 1 | **TC1 (Success):** eventId=101 <br> **TC2 (Failure):** eventId=-1 |
| `EventRepository.GetAllGlobalEvents` | 1 | **TC1 (Success):** No inputs required. |
| `EventRepository.GetPendingGlobalEvents` | 1 | **TC1 (Success):** No inputs required. |
| `EventRepository.UpdateEventStatus` | 1 | **TC1 (Approve):** eventId=10, status="Approved" <br> **TC2 (Reject):** eventId=10, status="Rejected" |
| `MembershipRepository.InsertMembership` | 1 | **TC1 (Success):** studentId=1, societyId=5 <br> **TC2 (Failure):** Invalid IDs |
| `MembershipRepository.GetMembershipsByStudent` | 1 | **TC1 (Success):** studentId=1 |
| `MembershipRepository.HasExistingMembership` | 1 | **TC1 (Found):** studentId=1, societyId=5 <br> **TC2 (Not Found):** studentId=2, societyId=5 |
| `MembershipRepository.GetPendingRequests` | 1 | **TC1 (Success):** societyId=5 |
| `MembershipRepository.GetActiveMembers` | 1 | **TC1 (Success):** societyId=5 |
| `MembershipRepository.UpdateMembershipStatus` | 1 | **TC1 (Success):** membershipId=100, status="Approved" |
| `MembershipRepository.GetAllGlobalMemberships` | 1 | **TC1 (Success):** No inputs required. |
| `SocietyRepository.GetApprovedSocieties` | 2 | **TC1 (Success):** Multiple societies in DB <br> **TC2 (Empty):** No approved societies |
| `SocietyRepository.GetSocietyByHeadId` | 2 | **TC1 (Found):** headUserId=10 <br> **TC2 (NotFound):** headUserId=999 |
| `SocietyRepository.InsertSociety` | 4 | **TC1 (Valid Head):** headUserId=5, Name="ACM" <br> **TC2 (Null Head):** headUserId=0 <br> **TC3 (Empty Description):** Description=null |
| `SocietyRepository.UpdateSocietyProfile` | 2 | **TC1 (Success):** society={SocietyID=1, Name="IEEE"} <br> **TC2 (Empty Description):** Description=null |
| `SocietyRepository.GetAllSocieties` | 2 | **TC1 (Success):** Valid connection <br> **TC2 (Catch):** Database offline (SqlException) |
| `SocietyRepository.UpdateSocietyStatus` | 2 | **TC1 (Success):** societyId=1, status="Suspended" <br> **TC2 (Catch):** Connection timeout |
| `SocietyRepository.DeleteSociety` | 3 | **TC1 (Success):** societyId=10 <br> **TC2 (FK Conflict):** societyId has existing events (Error 547) |
| `TaskRepository.GetTasksBySociety` | 1 | **TC1 (Success):** societyId=5 |
| `TaskRepository.InsertTask` | 1 | **TC1 (Success):** societyId=5, assignedTo=10, desc="Buy pizza" |
| `TaskRepository.GetAllGlobalTasks` | 1 | **TC1 (Success):** No inputs required. |
| `UserRepository.InsertUser` | 2 | **TC1 (Success):** Valid User object <br> **TC2 (Catch):** Duplicate Email (SqlException) |
| `UserRepository.GetUserByEmail` | 3 | **TC1 (Valid):** email="test@nu.edu.pk" <br> **TC2 (NotFound):** email="ghost@nu.edu.pk" <br> **TC3 (Catch):** Database error |
| `UserRepository.GetAllStudents` | 2 | **TC1 (Success):** Returns list <br> **TC2 (Catch):** SQL error |
| `UserRepository.UpdateStudent` | 2 | **TC1 (Success):** userId=1, Name="New Name" <br> **TC2 (Catch):** DB error |
| `UserRepository.DeleteStudent` | 3 | **TC1 (Success):** userId=1 <br> **TC2 (Constraint):** Student has memberships (Error 547) |
| `AuthService.RegisterStudent` | 4 | **TC1 (Valid):** All fields present <br> **TC2 (Invalid):** Name="" <br> **TC3 (Invalid):** Email="" <br> **TC4 (Invalid):** Password="" |
| `AuthService.HashPassword` | 2 | **TC1 (Success):** password="admin" <br> **TC2 (Success):** password="" |
| `AuthService.AuthenticateUser` | 5 | **TC1 (Valid):** correct email/pass <br> **TC2 (Wrong Pass):** correct email, wrong pass <br> **TC3 (Wrong Email):** invalid email <br> **TC4 (Null):** email="" <br> **TC5 (Null):** pass="" |
| `EventService.RegisterForEvent` | 3 | **TC1 (Valid):** Not registered yet <br> **TC2 (Already Registered):** Throws InvalidOperationException <br> **TC3 (DB Error):** Throws Exception on insert fail |
| `EventService.CreateEvent` | 5 | **TC1 (Valid):** Title="Seminar", Date=Future <br> **TC2 (Empty Title):** Title="" (Throws ArgumentException) <br> **TC3 (Past Date):** Date=Yesterday <br> **TC4 (Null Date):** Date=null |
| `EventService.UpdateEvent` | 3 | **TC1 (Valid):** ID=1, Title="Workshop" <br> **TC2 (Invalid ID):** ID=0 <br> **TC3 (Empty Title):** Title="" |
| `EventService.CancelEvent` | 2 | **TC1 (Valid):** ID=1 <br> **TC2 (Invalid ID):** ID=0 |
| `MembershipService.ApplyForMembership` | 2 | **TC1 (New):** studentId=1, societyId=2 <br> **TC2 (Duplicate):** Already has application (Throws Exception) |
| `MembershipService.ProcessMembershipRequest` | 3 | **TC1 (Approve):** status="Approved" <br> **TC2 (Reject):** status="Rejected" <br> **TC3 (Invalid):** status="Spam" (Throws Exception) |
| `ReportService.GenerateCsvFromDataTable` | 6 | **TC1 (Valid):** DataTable with 5 rows <br> **TC2 (Empty Table):** Table=null or Columns=0 <br> **TC3 (Empty Rows):** Table with headers but no data |
| `ReportService.EscapeCsvField` | 6 | **TC1 (Simple):** field="Hello" <br> **TC2 (Empty):** field="" <br> **TC3 (Comma):** field="Hi, there" <br> **TC4 (Quote):** field="He said \"Hi\"" <br> **TC5 (Newline):** field="Line 1\nLine 2" |
| `SocietyService.SaveSocietyProfile` | 3 | **TC1 (Update):** existingSociety != null <br> **TC2 (Insert):** existingSociety == null <br> **TC3 (Invalid):** Name="" (Throws ArgumentException) |
| `TaskService.AssignTask` | 2 | **TC1 (Valid):** desc="Prepare report" <br> **TC2 (Empty):** desc="" (Throws ArgumentException) |
| `AdminDashboardForm.btnUpdateStudent_Click` | 4 | **TC1 (Valid):** Selected student, filled fields <br> **TC2 (No Selection):** _selectedStudentId == -1 <br> **TC3 (Fail):** Update fails in service <br> **TC4 (Error):** Catch block |
| `AdminDashboardForm.btnDeleteStudent_Click` | 5 | **TC1 (Valid):** Selected student, clicks Yes <br> **TC2 (No Selection):** _selectedStudentId == -1 <br> **TC3 (No Click):** Selected student, clicks No <br> **TC4 (Fail):** Delete fails in service <br> **TC5 (Error):** Catch block |
| `AdminDashboardForm.LoadActivityMonitor` | 5 | **TC1 (Events):** "Events Overview" selected <br> **TC2 (Members):** "Memberships Overview" selected <br> **TC3 (Tasks):** "Tasks Overview" selected <br> **TC4 (Null Selection):** cmbActivityFilter.SelectedItem is null <br> **TC5 (Error):** Catch block |
| `AdminDashboardForm.ExportToCsv` | 5 | **TC1 (Valid):** Data present, Dialog OK <br> **TC2 (No Data):** dt=null or rows=0 <br> **TC3 (Cancel):** Dialog Cancel <br> **TC4 (Write Error):** File locked (Catch block) |
| `LoginForm.btnLogin_Click` | 6 | **TC1 (Student):** Valid student credentials <br> **TC2 (SocietyHead):** Valid head credentials <br> **TC3 (Admin):** Valid admin credentials <br> **TC4 (Invalid):** Wrong credentials <br> **TC5 (Unknown Role):** Role not implemented <br> **TC6 (Error):** Catch block |
| `SocietyHeadDashboardForm.btnRemoveMember_Click` | 6 | **TC1 (Valid):** Member selected, clicks Yes, success <br> **TC2 (No selection):** dgvActiveMembers.SelectedRows.Count == 0 <br> **TC3 (Clicks No):** DialogResult == No <br> **TC4 (Fail):** Service returns false <br> **TC5 (Society null):** _currentSocietyId is null <br> **TC6 (Error):** Catch block |
| `SocietyHeadDashboardForm.btnCancelEvent_Click` | 6 | **TC1 (Valid):** Society/Event selected, clicks Yes <br> **TC2 (No Society):** _currentSocietyId == null <br> **TC3 (No Event):** _selectedEventId == null <br> **TC4 (Clicks No):** result == No <br> **TC5 (Service fail):** Service returns false <br> **TC6 (Error):** Catch block |
| `StudentDashboardForm.dgvMyMemberships_CellFormatting` | 7 | **TC1 (Approved):** Cell value "Approved" (Green) <br> **TC2 (Pending):** Cell value "Pending" (Yellow) <br> **TC3 (Rejected):** Cell value "Rejected" (Pink) <br> **TC4 (Other):** Cell value "Cancelled" <br> **TC5 (Null):** Cell value is null <br> **TC6 (Invalid Column):** Column name mismatch <br> **TC7 (Negative row):** row index < 0 |

---

## Conclusion

The FAST Societies Management System exhibits a well-balanced complexity across its architectural layers. 

1.  **DataAccess Layer:** Methods generally maintain a low CC (1 to 4), which is ideal for repositories. The complexity slightly increases when handling database exceptions or ternary logic for SQL parameters, but remains well within acceptable limits (CC < 10).
2.  **Services Layer:** Business logic methods (e.g., `AuthService`, `EventService`) show moderate complexity (CC 4 to 6). This is expected as they enforce validation rules and handle multiple return paths (e.g., `AuthenticateUser`). These are the core logical engines and are well-structured.
3.  **UI Layer:** The highest complexity is observed in the code-behind event handlers (CC 5 to 7). This is typical for WinForms applications where a single button click manages user confirmation dialogs, multi-step service calls, UI refreshes, and exception handling. 

**Summary:** The overall Cyclomatic Complexity across the codebase is very healthy. Most methods fall below the industry-standard threshold of 10. Functions such as `dgvMyMemberships_CellFormatting` and `btnLogin_Click` have higher CC values due to the inherent nature of UI state management and role-based routing, which is standard practice for this architecture. The system is highly maintainable and testable.
