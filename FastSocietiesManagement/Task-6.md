# Task 6: KLM Usability Evaluation

## Methodology & Operators

The Keystroke-Level Model (KLM) is an established Human-Computer Interaction (HCI) framework used to predict the time it takes an expert user to complete a specific task on a computer system. By breaking down tasks into fundamental physical and mental operators, we can quantitatively evaluate the efficiency of the User Interface.

**Operators used in this evaluation:**
*   **K (Keystroke / Button Click):** 280 ms. This includes individual key presses on the keyboard and physical mouse button clicks.
*   **M (Mental Preparation):** 1350 ms. The time required for the user to think, read, or locate an element.
*   **P (Pointing):** 1100 ms. The time taken to move the mouse pointer to a target.
*   **H (Homing):** 400 ms. The time taken to move hands between the keyboard and mouse.

---

## UI Usability Evaluation Table

| Module & Feature | Scenario Description | KLM Sequence Map | Total Execution Time (ms) | Total Time (Seconds) |
| --- | --- | --- | --- | --- |
| **Auth: Login** | Enter email (15 chars), password (8 chars), and click login. | M + H + P + K + H + 15K + K(Tab) + 8K + H + P + K | 12,030 ms | 12.03 s |
| **Auth: Register** | Enter name (12 chars), email (18 chars), password (8 chars), click register. | M + H + P + K + H + 12K + K(Tab) + 18K + K(Tab) + 8K + H + P + K | 16,510 ms | 16.51 s |
| **Student: Apply** | Select a society in the grid and click "Apply". | M + P + K + M + P + K | 5,460 ms | 5.46 s |
| **Student: Event** | Select an event in the grid and click "Register". | M + P + K + M + P + K | 5,460 ms | 5.46 s |
| **Society Head: Profile** | Update society name (10 chars), description (20 chars), click "Save". | M + H + P + K + H + 10K + K(Tab) + 20K + H + P + K | 13,990 ms | 13.99 s |
| **Society Head: Task** | Select student from dropdown, type description (15 chars), click "Assign". | M + P + K + M + P + K + M + H + P + K + H + 15K + H + P + K | 15,250 ms | 15.25 s |
| **Admin: Approve** | Select a pending society in the grid and click "Approve". | M + P + K + M + P + K | 5,460 ms | 5.46 s |
| **Admin: Monitoring** | Select "Tasks Overview" from the activity filter dropdown. | M + P + K + M + P + K | 5,460 ms | 5.46 s |
| **Admin: Export** | Click "Export All Students" and click "Save" in the dialog. | M + P + K + M + P + K | 5,460 ms | 5.46 s |

---

## Usability Conclusions & UX Recommendations

### Most Efficient UI Flow

* **Feature:** **Grid-based Actions (Apply, Approve, Monitoring)**
* **Analysis:** These flows are the fastest (5.46s) because they rely purely on point-and-click interactions. They minimize the use of the **H (Homing)** operator as the user’s hand stays on the mouse throughout the entire sequence, reducing physical overhead and cognitive load.

### Most Tedious UI Flow

* **Feature:** **Account Registration**
* **Analysis:** This flow takes the longest (16.51s) due to the heavy volume of **K (Keystrokes)** required for multiple text fields. The sequence is interrupted by repeated **H (Homing)** actions to move between typing and clicking the final submission button, which significantly increases the total execution time.

### Architectural UX Recommendations

Based on the KLM analysis, the following architectural improvements are recommended for the WinForms UI:

1.  **Set AcceptButton Property:** For all forms (`LoginForm`, `RegisterForm`), set the form's `AcceptButton` property to the primary action button (e.g., `btnLogin`). This allows the user to submit the form by pressing **Enter** while their hands are already on the keyboard, eliminating the **H + P + K** sequence (saving ~1780ms per task).
2.  **Optimize TabIndex & Focused Controls:** Ensure that `txtFullName` or `txtEmail` is automatically focused on form load and that `TabIndex` values follow a logical flow ending on the submit button. This allows a power user to navigate the entire form using only the keyboard, completely removing the **P (Pointing)** and **H (Homing)** operators from the data entry sequence.
