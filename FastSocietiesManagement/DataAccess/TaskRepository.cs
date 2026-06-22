using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FastSocietiesManagement.DataAccess
{
    public class TaskRepository
    {
        public DataTable GetTasksBySociety(int societyId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT T.TaskID, U.FullName AS 'Assigned To', T.Description, T.Status 
                    FROM Tasks T
                    JOIN Users U ON T.AssignedToStudentID = U.UserID
                    WHERE T.SocietyID = @SocietyID
                    ORDER BY T.TaskID DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SocietyID", societyId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public bool InsertTask(int societyId, int assignedToStudentId, string description)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    INSERT INTO Tasks (SocietyID, AssignedToStudentID, Description, Status) 
                    VALUES (@SocietyID, @AssignedToStudentID, @Description, 'Pending')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SocietyID", societyId);
                    cmd.Parameters.AddWithValue("@AssignedToStudentID", assignedToStudentId);
                    cmd.Parameters.AddWithValue("@Description", description);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllGlobalTasks()
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT S.Name AS 'Society Name', U.FullName AS 'Assigned Student Name', T.Description AS 'Task Description', T.Status AS 'Task Status'
                    FROM Tasks T
                    JOIN Users U ON T.AssignedToStudentID = U.UserID
                    JOIN Societies S ON T.SocietyID = S.SocietyID
                    ORDER BY S.Name ASC, T.TaskID DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }
}