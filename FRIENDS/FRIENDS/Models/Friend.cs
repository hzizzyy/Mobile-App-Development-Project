using SQLite;

namespace FRIENDS.Models
{
    public class Friend
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [SQLite.MaxLength(50), NotNull]
        public string Name { get; set; } = string.Empty;

        [SQLite.MaxLength(100)]
        public string Interests { get; set; } = string.Empty;

        [SQLite.MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
    }
}
