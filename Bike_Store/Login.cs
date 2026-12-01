using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bike_Store
{
    internal class Login
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public Login(string username, string password)
        {
            Username = username;
            Password = password;


        }


        static string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Bike_Store_DB"].ConnectionString;


        public bool CreateUser()
        {
            byte[] salt = GenerateSalt();
            string hashedPassword = HashPassword(Password, salt);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string procedureName = "dbo.usp_Login_UsernameExists";
                using (SqlCommand checkUsername = new SqlCommand(procedureName, connection))
                {
                    checkUsername.CommandType = CommandType.StoredProcedure;
                    checkUsername.Parameters.AddWithValue("@username", Username);

                    

                    using (SqlDataReader reader = checkUsername.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (reader.HasRows)
                        {
                            return false;
                        }
                    }
                }

                string procedureName2 = "dbo.usp_Login_CreateUser";

                using (SqlCommand sqlCommand = new SqlCommand(procedureName2, connection))
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Parameters.AddWithValue("@username", Username);
                    sqlCommand.Parameters.AddWithValue("@password", hashedPassword);


                    
                    sqlCommand.ExecuteNonQuery();

                    return true;
                }
            }
        }
         string HashPassword(string password, byte[] salt)
        {
            using (var sha256 = new SHA256Managed())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(Password);
                byte[] saltpassword = new byte[passwordBytes.Length + salt.Length];

                Buffer.BlockCopy(passwordBytes, 0, saltpassword,0, passwordBytes.Length);
                Buffer.BlockCopy(salt, 0, saltpassword, passwordBytes.Length, salt.Length);

                byte[] bytes_with_hash = sha256.ComputeHash(saltpassword);

                byte[] hashedPasswordAndSalt = new byte[bytes_with_hash.Length + salt.Length];
                Buffer.BlockCopy(salt, 0, hashedPasswordAndSalt, 0, salt.Length); 
                Buffer.BlockCopy(bytes_with_hash, 0, hashedPasswordAndSalt, salt.Length, bytes_with_hash.Length);


                return Convert.ToBase64String(hashedPasswordAndSalt);

            }
        }

        byte[] GenerateSalt()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] salt = new byte[16];
                rng.GetBytes(salt);
                return salt;
            }
           

        }
        public bool ValidateLogin()
        {
            if(String.IsNullOrEmpty(Username)|| String.IsNullOrEmpty(Password))
            {
                return false;
            }


            string passwordHash="";


            byte[] salt = new byte[16];
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string storedProcedure1 = "dbo.usp_Login_GetPasswordHash";

                using (SqlCommand getPasswordHash = new SqlCommand(storedProcedure1, connection))
                {
                    getPasswordHash.CommandType = CommandType.StoredProcedure;
                    getPasswordHash.Parameters.AddWithValue("@username", Username);

                   


                    
                    using(SqlDataReader reader = getPasswordHash.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (reader.Read()) 
                        { 
                        
                            passwordHash = reader.GetString(0);
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password");
                        }
                    
                        
                    }
                }

                if (!String.IsNullOrEmpty(passwordHash))
                {
                    byte[] storedPasswordSalt = Convert.FromBase64String(passwordHash);

                    

                    Buffer.BlockCopy(storedPasswordSalt, 0, salt, 0, 16);

                }
                else
                {
                    return false;
                }

                string inputPassword = HashPassword(Password, salt);

                string storeProcedure2 = "dbo.usp_Login_Verify";

                using (SqlCommand command = new SqlCommand(storeProcedure2, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@username", Username);
                    command.Parameters.AddWithValue("@password", inputPassword);

                    

                    using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (reader.HasRows)
                        {
                            return true;
                            

                        }
                        else
                        {
                           
                            MessageBox.Show("Invalid Username or Password");
                            return false;

                        }
                    }
                }
            }
        }


    }
}
