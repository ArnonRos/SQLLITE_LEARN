using SQLite;

namespace Models
{

    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int UserId { get; set; }

        [Unique, NotNull]
        public string Username { get; set; } = string.Empty;

        [NotNull]
        public string UserPassword { get; set; } = string.Empty;

        [NotNull]
        public string UserRole { get; set; } = "Customer";
    }
}
