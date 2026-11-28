using SQLite;

namespace Myrestaurant.Model
{
    /// <summary>
    /// A registered user of the app (table: Users).
    /// The password is never stored as plain text - only a salted SHA-256 hash.
    /// </summary>
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique, NotNull, MaxLength(20)]
        public string Username { get; set; } = string.Empty;

        [NotNull]
        public string PasswordHash { get; set; } = string.Empty;

        [NotNull]
        public string Salt { get; set; } = string.Empty;

        /// <summary>"User" or "Admin".</summary>
        [NotNull]
        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
