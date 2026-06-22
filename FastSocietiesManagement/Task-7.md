# Task 7: COCOMO Cost Estimation Model

## Model Selection & Justification

* **Selected Model:** Basic COCOMO (Organic Mode)
* **Justification:** The FAST Societies Management System is categorized under the **Organic Mode** because it is a relatively small project being developed in a familiar software environment. The team consists of 4 university students who are well-versed in the C# and .NET Windows Forms technology stack. The requirements are clearly defined, and there are no extreme hardware or operational constraints. The communication overhead is low due to the small team size, making the Organic mode the most mathematically accurate choice for this estimation.

## Codebase Size Estimation (KLOC)

* **Total Lines of Code (LOC):** 2,705
* **KLOC:** 2.705
* **Breakdown:** 
    * **UI Layer:** ~1,280 LOC (Code-behind logic for 5 main dashboard and auth forms)
    * **DataAccess Layer:** ~770 LOC (SQL command building and repository patterns)
    * **Services Layer:** ~510 LOC (Business logic, validation, and CSV processing)
    * **Models Layer:** ~73 LOC (Data transfer objects and properties)
    * **Infrastructure:** ~72 LOC (Main entry point and database configuration)

## COCOMO Calculations

The following calculations use the standard constants for the Basic COCOMO Organic Mode.

* **Constants Used (Organic):** $a = 2.4$, $b = 1.05$, $c = 2.5$, $d = 0.38$
* **Effort ($E$):** $2.4 \cdot (2.705)^{1.05} = 2.4 \cdot 2.844 = \mathbf{6.83 \text{ Person-Months}}$
* **Development Time ($T$):** $2.5 \cdot (6.826)^{0.38} = 2.5 \cdot 2.072 = \mathbf{5.18 \text{ Months}}$
* **Average Staff Size ($S$):** $6.826 / 5.181 = \mathbf{1.32 \text{ Persons}}$

---

## Conclusion & Reality Check

The COCOMO model estimates that this project requires approximately **6.83 person-months** of effort, spanning a development timeline of roughly **5.18 months** with an average staff size of **1.32 persons**. 

While the actual project team consists of **4 members**, the model's staff size of **1.32** aligns perfectly with the reality of a university environment. Student teams do not work on projects full-time (40 hours/week) due to other academic commitments. A 4-person student team typically provides the equivalent of 1.0 to 1.5 full-time developers. Furthermore, the 5-month timeline is highly consistent with a standard academic semester. This indicates that the Basic COCOMO model provides a robust and realistic baseline for the planning and resource allocation of this software system.
