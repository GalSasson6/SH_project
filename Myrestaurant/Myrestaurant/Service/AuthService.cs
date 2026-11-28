using System.Security.Cryptography;
using System.Text;
using Myrestaurant.Model;

namespace Myrestaurant.Service
{
    /// <summary>
    /// Registration, login and logout. Remembers who is logged in while the app runs.
    /// </summary>
    public class AuthService
    {
        private readonly DatabaseService _database;

        public AuthService(DatabaseService database)
        {
            _database = database;
        }

        /// <summary>The logged-in user, or null for a guest.</summary>
        public User? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        /// <summary>
        /// Creates a new user. Returns null on success, or an error message
        /// (for example when the username is already taken).
        /// </summary>
        public async Task<string?> RegisterAsync(string username, string password)
        {
            username = username.Trim();

            if (await _database.GetUserByUsernameAsync(username) != null)
                return "שם המשתמש כבר תפוס, נסו שם אחר";

            string salt = CreateSalt();
            var user = new User
            {
                Username = username,
                Salt = salt,
                PasswordHash = HashPassword(password, salt),
                Role = "User",
            };

            await _database.AddUserAsync(user);
            return null;
        }

        /// <summary>Checks the username and password. Returns true and logs in on success.</summary>
        public async Task<bool> LoginAsync(string username, string password)
        {
            var user = await _database.GetUserByUsernameAsync(username.Trim());
            if (user == null || HashPassword(password, user.Salt) != user.PasswordHash)
                return false;

            CurrentUser = user;
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        private static string CreateSalt() =>
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));

        /// <summary>SHA-256 of salt + password, as Base64 text.</summary>
        private static string HashPassword(string password, string salt)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + password));
            return Convert.ToBase64String(bytes);
        }
    }
}
