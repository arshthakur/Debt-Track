using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MakeAppointment_DAL.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MakeAppointment_DAL.Services
{
    public class UserServices
    {
        private string connectionString;


        public UserServices(IConfiguration config)
        {
            this.connectionString = config.GetConnectionString("DefaultConnectionString");
        }

        public User LoginCredentials(User users)
        {
            try
            {
                User user = new();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    string query = @"SELECT l.Department,u.UserId, l.UserName, l.Password, l.Role FROM Login l JOIN Users u ON l.LoginId = u.LoginId WHERE UserName = @username AND Password = @password ";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {

                        cmd.Parameters.AddWithValue("@username", users.userName);
                        cmd.Parameters.AddWithValue("@password", users.password);
                        connection.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User
                                {
                                    role = reader["Role"] != DBNull.Value ? (int)reader["Role"] : 0,
                                    userId = reader["UserId"] != DBNull.Value ? (Guid)reader["UserId"] : Guid.Empty,
                                    userName = reader["UserName"] != DBNull.Value ? (string)reader["UserName"] : string.Empty,
                                    password = reader["Password"] != DBNull.Value ? (string)reader["Password"] : string.Empty,
                                    DepartmentId = reader["Department"] != DBNull.Value ? (int)reader["Department"] : 0
                                };

                            }
                        }
                    }
                }
                return user;
            }
            catch (Exception ex)
            {
                throw;
            }
        }



        public User HandleLogin(Guid SalesManagerID)
        {
            User admin = new User();
            using (var connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(@"SELECT l.UserName,a.UserId FROM Login l JOIN Users a ON l.LoginId = a.LoginId WHERE l.loginid = @SalesManagerID;", connection))
            {
                command.CommandType = CommandType.Text;
                command.Parameters.Add("@SalesManagerID", SqlDbType.UniqueIdentifier).Value = SalesManagerID;
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        while (reader.Read())
                        {

                            admin.userName = (string)reader["UserName"];
                            //admin.CompanyID = (Guid)reader["CompanyID"];
                            admin.userId = (Guid)reader["UserId"];
                            //admin.FullName = Convert.ToString((string)reader["FullName"]);


                        }
                    }
                }
                catch
                {
                    throw;
                }
            }
            return admin;
        }
        


        }
}
