using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FastSocietiesManagement.DataAccess
{
    public class MembershipRepository
    {
        public bool InsertMembership(int studentId, int societyId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "INSERT INTO Memberships (StudentID, SocietyID) VALUES (@StudentID, @SocietyID)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    cmd.Parameters.AddWithValue("@SocietyID", societyId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public DataTable GetMembershipsByStudent(int studentId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT S.Name AS 'Society Name', M.Status 
                    FROM Memberships M 
                    JOIN Societies S ON M.SocietyID = S.SocietyID 
                    WHERE M.StudentID = @StudentID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public bool HasExistingMembership(int studentId, int societyId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM Memberships 
                    WHERE StudentID = @StudentID 
                      AND SocietyID = @SocietyID 
                      AND Status IN ('Pending', 'Approved')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    cmd.Parameters.AddWithValue("@SocietyID", societyId);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public DataTable GetPendingRequests(int societyId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT M.MembershipID, U.FullName, U.Email, M.Status 
                    FROM Memberships M 
                    JOIN Users U ON M.StudentID = U.UserID 
                    WHERE M.SocietyID = @SocietyID AND M.Status = 'Pending'";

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

        public DataTable GetActiveMembers(int societyId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                // Updated to include U.UserID AS StudentID
                string query = @"
                    SELECT M.MembershipID, U.UserID AS StudentID, U.FullName, U.Email 
                    FROM Memberships M 
                    JOIN Users U ON M.StudentID = U.UserID 
                    WHERE M.SocietyID = @SocietyID AND M.Status = 'Approved'";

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

        public bool UpdateMembershipStatus(int membershipId, string newStatus)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "UPDATE Memberships SET Status = @Status WHERE MembershipID = @MembershipID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@MembershipID", membershipId);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllGlobalMemberships()
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT U.FullName AS 'Student Name', S.Name AS 'Society Name', M.Status AS 'Membership Status'
                    FROM Memberships M
                    JOIN Users U ON M.StudentID = U.UserID
                    JOIN Societies S ON M.SocietyID = S.SocietyID
                    ORDER BY S.Name ASC, U.FullName ASC";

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