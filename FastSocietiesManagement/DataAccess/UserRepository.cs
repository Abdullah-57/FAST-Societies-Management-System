using System;
using Microsoft.Data.SqlClient;
using FastSocietiesManagement.Models;
using System.Data;namespace FastSocietiesManagement.DataAccess
{
    public class UserRepository
    {
        public bool InsertUser(User user)
        {
            using (SqlConnection conn = DatabaseConfig.GetConnection())
            {
                string query = @"INSERT INTO Users (FullName, Email, PasswordHash, Role) 
                                 VALUES (@FullName, @Email, @PasswordHash, 'Student')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", user.FullName);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (SqlException)
                    {
                        // Handle or log exception
                        throw;
                    }
                }
            }
        }
            public User? GetUserByEmail(string email)
            {
                using (SqlConnection conn = DatabaseConfig.GetConnection())
                {
                    string query = "SELECT UserID, FullName, Email, PasswordHash, Role FROM Users WHERE Email = @Email";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);

                        try
                        {
                            conn.Open();
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    return new User
                                    {
                                        UserID = Convert.ToInt32(reader["UserID"]),
                                        FullName = reader["FullName"].ToString(),
                                        Email = reader["Email"].ToString(),
                                        PasswordHash = reader["PasswordHash"].ToString(),
                                        Role = reader["Role"].ToString()
                                    };
                                }
                            }
                        }
                        catch (SqlException)
                        {
                            throw;
                        }
                    }
                }
                return null;
            }

            public DataTable GetAllStudents()
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn = DatabaseConfig.GetConnection())
                {
                    string query = "SELECT UserID, FullName, Email FROM Users WHERE Role = 'Student'";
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

            public bool UpdateStudent(int userId, string fullName, string email)
            {
                using (SqlConnection conn = DatabaseConfig.GetConnection())
                {
                    string query = "UPDATE Users SET FullName = @FullName, Email = @Email WHERE UserID = @UserID AND Role = 'Student'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        try
                        {
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            return rowsAffected > 0;
                        }
                        catch (SqlException)
                        {
                            throw;
                        }
                    }
                }
            }

            public bool DeleteStudent(int userId)
            {
                using (SqlConnection conn = DatabaseConfig.GetConnection())
                {
                    string query = "DELETE FROM Users WHERE UserID = @UserID AND Role = 'Student'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        try
                        {
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            return rowsAffected > 0;
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Number == 547) // Foreign Key Violation
                            {
                                throw new Exception("Cannot delete this student because they have associated records.");
                            }
                            return false;
                        }
                    }
                }
            }
        }
    }