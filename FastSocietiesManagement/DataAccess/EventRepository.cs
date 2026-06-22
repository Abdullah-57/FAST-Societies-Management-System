using System;
using System.Data;
using Microsoft.Data.SqlClient;
using FastSocietiesManagement.Models;

namespace FastSocietiesManagement.DataAccess
{
    public class EventRepository
    {
        public DataTable GetUpcomingEvents()
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT E.EventID, S.Name AS SocietyName, E.Title, E.Description, E.EventDate 
                    FROM Events E
                    LEFT JOIN Societies S ON E.SocietyID = S.SocietyID
                    WHERE E.ApprovalStatus = 'Approved' 
                      AND E.EventDate >= GETDATE()
                    ORDER BY E.EventDate ASC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public bool HasExistingRegistration(int studentId, int eventId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM EventRegistrations WHERE StudentID = @StudentID AND EventID = @EventID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    cmd.Parameters.AddWithValue("@EventID", eventId);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public bool InsertEventRegistration(int studentId, int eventId, string passCode)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    INSERT INTO EventRegistrations (StudentID, EventID, TicketPassCode) 
                    VALUES (@StudentID, @EventID, @TicketPassCode)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    cmd.Parameters.AddWithValue("@EventID", eventId);
                    cmd.Parameters.AddWithValue("@TicketPassCode", passCode);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetMyTickets(int studentId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT E.Title AS 'Event Title', E.EventDate AS 'Event Date', ER.TicketPassCode AS 'Passcode'
                    FROM EventRegistrations ER
                    JOIN Events E ON ER.EventID = E.EventID
                    WHERE ER.StudentID = @StudentID
                    ORDER BY E.EventDate DESC";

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

        public DataTable GetEventsBySociety(int societyId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT EventID, Title, Description, EventDate, ApprovalStatus 
                    FROM Events 
                    WHERE SocietyID = @SocietyID
                    ORDER BY EventDate DESC";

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

        public bool InsertEvent(Event ev)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    INSERT INTO Events (SocietyID, Title, Description, EventDate, ApprovalStatus) 
                    VALUES (@SocietyID, @Title, @Description, @EventDate, 'Pending')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SocietyID", ev.SocietyID);
                    cmd.Parameters.AddWithValue("@Title", ev.Title);
                    cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(ev.Description) ? (object)DBNull.Value : ev.Description);
                    cmd.Parameters.AddWithValue("@EventDate", ev.EventDate ?? (object)DBNull.Value);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateEvent(Event ev)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    UPDATE Events 
                    SET Title = @Title, Description = @Description, EventDate = @EventDate 
                    WHERE EventID = @EventID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EventID", ev.EventID);
                    cmd.Parameters.AddWithValue("@Title", ev.Title);
                    cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(ev.Description) ? (object)DBNull.Value : ev.Description);
                    cmd.Parameters.AddWithValue("@EventDate", ev.EventDate ?? (object)DBNull.Value);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool CancelEvent(int eventId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "UPDATE Events SET ApprovalStatus = 'Cancelled' WHERE EventID = @EventID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EventID", eventId);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllGlobalEvents()
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT S.Name AS 'Society Name', E.Title AS 'Event Title', E.EventDate AS 'Event Date', E.ApprovalStatus
                    FROM Events E
                    JOIN Societies S ON E.SocietyID = S.SocietyID
                    ORDER BY E.EventDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable GetPendingGlobalEvents()
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    SELECT E.EventID, S.Name AS 'Society Name', E.Title, E.Description, E.EventDate 
                    FROM Events E
                    JOIN Societies S ON E.SocietyID = S.SocietyID
                    WHERE E.ApprovalStatus = 'Pending'
                    ORDER BY E.EventDate ASC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public bool UpdateEventStatus(int eventId, string newStatus)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "UPDATE Events SET ApprovalStatus = @Status WHERE EventID = @EventID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@EventID", eventId);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}