using System.Data.SQLite;
using MusicServer.Data; // Изменено с MusicCloud.Server.Data
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MusicServer.Services // Изменено с MusicCloud.Server.Services
{
    public class AuthService
    {
        private readonly string _connectionString;

        public AuthService(ConnectionStringHolder connectionStringHolder)
        {
            _connectionString = connectionStringHolder.ConnectionString;
        }

        private static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 600000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        private static bool VerifyPassword(string password, string stored)
        {
            var parts = stored.Split('.');
            if (parts.Length != 2) return false;
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(parts[0]), 600000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(parts[1]));
        }

        private string GenerateSimpleToken()
        {
            //простой токен
            return Guid.NewGuid().ToString();
        }

        public async Task<(bool Success, string Message, User? User)> RegisterAsync(string nickname, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(nickname) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return (false, "Nickname, email, and password cannot be empty.", null);
            }

            var passwordHash = HashPassword(password);

            using (var connection = new SQLiteConnection(_connectionString))
            {
                await connection.OpenAsync();

                // проверка, существует ли пользователь с таким Nickname или Email
                var checkUserCommand = connection.CreateCommand();
                checkUserCommand.CommandText = "SELECT COUNT(1) FROM Users WHERE Nickname = $nickname OR Email = $email";
                checkUserCommand.Parameters.AddWithValue("$nickname", nickname);
                checkUserCommand.Parameters.AddWithValue("$email", email);
                var userExists = Convert.ToInt32(await checkUserCommand.ExecuteScalarAsync()) > 0;

                if (userExists)
                {
                
                    return (false, "User with this nickname or email already exists.", null);
                }

                // Создание нового пользователя
                var command = connection.CreateCommand();
                command.CommandText =
                @"
                    INSERT INTO Users (Nickname, Email, PasswordHash)
                    VALUES ($nickname, $email, $passwordHash);
                    SELECT last_insert_rowid();
                ";
                command.Parameters.AddWithValue("$nickname", nickname);
                command.Parameters.AddWithValue("$email", email);
                command.Parameters.AddWithValue("$passwordHash", passwordHash);
                
                var userId = Convert.ToInt32(await command.ExecuteScalarAsync());

                var newUser = new User { Id = userId, Nickname = nickname, Email = email, PasswordHash = passwordHash };
                return (true, "Пользователь зарегистрирован успешно.", newUser);
            }
        }

        public async Task<(bool Success, string Message, string? Token, User? User)> LoginAsync(string nickname, string password)
        {
            if (string.IsNullOrWhiteSpace(nickname) || string.IsNullOrWhiteSpace(password))
            {
                return (false, "Nickname and password cannot be empty.", null, null);
            }

            

            using (var connection = new SQLiteConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Nickname, Email, PasswordHash, AuthToken FROM Users WHERE Nickname = $nickname";
                command.Parameters.AddWithValue("$nickname", nickname);
                

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        if (!VerifyPassword(password, reader.GetString(3))) return (false, "Invalid credentials.", null, null);
                        var user = new User
                        {
                            Id = reader.GetInt32(0),
                            Nickname = reader.GetString(1),
                            Email = reader.GetString(2),
                            PasswordHash = reader.GetString(3),
                            AuthToken = reader.IsDBNull(4) ? null : reader.GetString(4)
                        };

                        // Генерация и сохранение (или обновление) токена
                        var token = GenerateSimpleToken();
                        var updateTokenCommand = connection.CreateCommand();
                        updateTokenCommand.CommandText = "UPDATE Users SET AuthToken = $authToken WHERE Id = $id";
                        updateTokenCommand.Parameters.AddWithValue("$authToken", token);
                        updateTokenCommand.Parameters.AddWithValue("$id", user.Id);
                        await updateTokenCommand.ExecuteNonQueryAsync();
                        
                        user.AuthToken = token; // Обновляем токен в объекте пользователя

                        return (true, "Login successful.", token, user);
                    }
                }
            }
            return (false, "Неверный никнейм или пароль.", null, null);
        }

        public async Task<User?> GetUserByTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;

            using (var connection = new SQLiteConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Nickname, Email, PasswordHash, AuthToken FROM Users WHERE AuthToken = $token";
                command.Parameters.AddWithValue("$token", token);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new User
                        {
                            Id = reader.GetInt32(0),
                            Nickname = reader.GetString(1),
                            Email = reader.GetString(2),
                            PasswordHash = reader.GetString(3),
                            AuthToken = reader.GetString(4)
                        };
                    }
                }
            }
            return null;
        }
    }
} 