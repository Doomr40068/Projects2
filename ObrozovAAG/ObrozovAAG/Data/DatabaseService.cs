using System;
using System.Threading.Tasks;
using MySqlConnector;
using System.Diagnostics;
using System.Collections.ObjectModel;
using System.Data;
using System.Net.Http;
using System.Collections.Generic;

namespace DiplomV3.Data
{
    public class DatabaseService
    {
        private readonly string _connectionString;
        public MySqlConnection connection = new("server=141.8.193.236;port=3306;username=f1081294_MyDB;password=dbrKkzO6;database=f1081294_MyDB");

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> RegisterUserAsync(string surname, string name, string email, string gender, string seriaPassport, string numberPassport, string numberPhone, string login, string password, string photo)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = "INSERT INTO Profile (Surname, Name, Email, Gender, SeriaPassport, NumberPassport, PhoneNumber, Login, Password, Photo) " +
                                "VALUES (@Surname, @Name, @Email, @Gender, @SeriaPassport, @NumberPassport, @PhoneNumber, @Login, @Password, @Photo)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Surname", surname);
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Gender", gender);
                        command.Parameters.AddWithValue("@SeriaPassport", seriaPassport);
                        command.Parameters.AddWithValue("@NumberPassport", numberPassport);
                        command.Parameters.AddWithValue("@PhoneNumber", numberPhone);
                        command.Parameters.AddWithValue("@Login", login);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@Photo", photo);

                        await command.ExecuteNonQueryAsync();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error registering user: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> RegisterUserAsync(string surname, string name, string gender, string numberPhone, string login, string password, string photo)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = "INSERT INTO Profile (Surname, Name, Gender, PhoneNumber, Login, Password, Photo) " +
                                "VALUES (@Surname, @Name, @Gender, @PhoneNumber, @Login, @Password, @Photo)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Surname", surname);
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Gender", gender);
                        command.Parameters.AddWithValue("@PhoneNumber", numberPhone);
                        command.Parameters.AddWithValue("@Login", login);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@Photo", photo);

                        await command.ExecuteNonQueryAsync();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error registering user: " + ex.Message);
                Debug.WriteLine("Ошибка тут");
                Debug.WriteLine(ex.StackTrace);
                return false;
            }
        }

        /*       public async Task<Profile?> AuthenticateUserAsync(string login, string password)
               {
                   try
                   {
                       using (var connection = new MySqlConnection(_connectionString))
                       {
                           await connection.OpenAsync();

                           var query = "SELECT Surname, Name, Patronymic, Gender, PhoneNumber, Login, Photo, Smoke, CountChild " +
                                       "FROM Users WHERE Login = @Login AND Password = @Password";

                           using (var command = new MySqlCommand(query, connection))
                           {
                               command.Parameters.AddWithValue("@Login", login);
                               command.Parameters.AddWithValue("@Password", password);

                               using (var reader = await command.ExecuteReaderAsync())
                               {
                                   if (await reader.ReadAsync())  // Если нашли пользователя
                                   {
                                       var userProfile = new Profile
                                       {
                                           Surname = reader.IsDBNull(reader.GetOrdinal("Surname")) ? string.Empty : reader.GetString(reader.GetOrdinal("Surname")),
                                           Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                                           Patronymic = reader.IsDBNull(reader.GetOrdinal("Patronymic")) ? string.Empty : reader.GetString(reader.GetOrdinal("Patronymic")),
                                           Login = reader.IsDBNull(reader.GetOrdinal("Login")) ? string.Empty : reader.GetString(reader.GetOrdinal("Login")),
                                       };

                                       // Логируем найденного пользователя
                                       Console.WriteLine($"User found: {userProfile.Name} {userProfile.Surname}");

                                       return userProfile;
                                   }
                                   else
                                   {
                                       Console.WriteLine("No user found with provided credentials.");
                                   }
                               }
                           }
                       }
                   }
                   catch (Exception ex)
                   {
                       Debug.WriteLine("Error authenticating user: " + ex.Message);
                       Debug.WriteLine("Ошибка тут");
                       Debug.WriteLine(ex.StackTrace);
                       return null;
                   }

                   return null;
               }
               public DataTable GetData(string request)
               {
                   MySqlDataAdapter adapter = new(request, connection);
                   DataTable dt = new();
                   adapter.Fill(dt);
                   return dt;
               }

           }*/
    }
}
