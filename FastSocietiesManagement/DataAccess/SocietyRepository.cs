using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using FastSocietiesManagement.Models;
using System.Data;

namespace FastSocietiesManagement.DataAccess
{
    public class SocietyRepository
    {
        public List<Society> GetApprovedSocieties()
        {
            List<Society> societies = new List<Society>();

            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "SELECT SocietyID, HeadUserID, Name, Description, ApprovalStatus FROM Societies WHERE ApprovalStatus = 'Approved'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            societies.Add(new Society
                            {
                                SocietyID = Convert.ToInt32(reader["SocietyID"]),
                                HeadUserID = reader["HeadUserID"] as int?,
                                Name = reader["Name"].ToString(),
                                Description = reader["Description"].ToString(),
                                ApprovalStatus = reader["ApprovalStatus"].ToString()
                            });
                        }
                    }
                }
            }
            return societies;
        }

        public Society GetSocietyByHeadId(int headUserId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "SELECT SocietyID, HeadUserID, Name, Description, ApprovalStatus FROM Societies WHERE HeadUserID = @HeadUserID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@HeadUserID", headUserId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Society
                            {
                                SocietyID = Convert.ToInt32(reader["SocietyID"]),
                                HeadUserID = reader["HeadUserID"] as int?,
                                Name = reader["Name"].ToString(),
                                Description = reader["Description"].ToString(),
                                ApprovalStatus = reader["ApprovalStatus"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool InsertSociety(Society society)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    INSERT INTO Societies (HeadUserID, Name, Description, ApprovalStatus) 
                    VALUES (@HeadUserID, @Name, @Description, 'Pending')";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // If HeadUserID is 0 (or null), explicitly tell SQL Server to insert a NULL value
                    if (society.HeadUserID != null && society.HeadUserID > 0)
                    {
                        cmd.Parameters.AddWithValue("@HeadUserID", society.HeadUserID);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@HeadUserID", DBNull.Value);
                    }
                    cmd.Parameters.AddWithValue("@Name", society.Name);
                    cmd.Parameters.AddWithValue("@Description", society.Description ?? (object)DBNull.Value);
                    
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateSocietyProfile(Society society)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"
                    UPDATE Societies 
                    SET Name = @Name, Description = @Description 
                    WHERE SocietyID = @SocietyID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", society.Name);
                    cmd.Parameters.AddWithValue("@Description", society.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@SocietyID", society.SocietyID);
                    
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllSocieties()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "SELECT SocietyID, HeadUserID, Name, Description, ApprovalStatus FROM Societies";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException)
                    {
                        throw;
                    }
                }
            }
            return dt;
        }

        public bool UpdateSocietyStatus(int societyId, string status)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "UPDATE Societies SET ApprovalStatus = @Status WHERE SocietyID = @SocietyID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@SocietyID", societyId);
                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException)
                    {
                        throw;
                    }
                }
            }
        }

        public bool DeleteSociety(int societyId)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = "DELETE FROM Societies WHERE SocietyID = @SocietyID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SocietyID", societyId);
                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547)
                        {
                            throw new Exception("Cannot delete this society because it has associated records.");
                        }
                        throw;
                    }
                }
            }
        }
    }
}