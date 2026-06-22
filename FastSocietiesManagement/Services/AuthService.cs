using System;
using System.Security.Cryptography;
using System.Text;
using FastSocietiesManagement.Models;
using FastSocietiesManagement.DataAccess;

namespace FastSocietiesManagement.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService()
        {
            _userRepository = new UserRepository();
        }

        public bool RegisterStudent(string fullName, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) || 
                string.IsNullOrWhiteSpace(email) || 
                string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("All fields are required.");
            }

            // Hash the password securely
            string passwordHash = HashPassword(password);

            // Construct Model
            User newUser = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = passwordHash,
                Role = "Student"
            };

            // Pass to DataAccess layer
            return _userRepository.InsertUser(newUser);
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
            public User? AuthenticateUser(string email, string password)
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return null;
                }

                var user = _userRepository.GetUserByEmail(email);

                if (user != null)
                {
                    string hashedPassword = HashPassword(password);
                    if (user.PasswordHash == hashedPassword)
                    {
                        return user;
                    }
                }

                return null;
            }
        }
    }