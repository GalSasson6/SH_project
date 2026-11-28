using SQLite;

namespace Myrestaurant.Model
{
    /// <summary>
    /// A restaurant (table: Restaurants). A restaurant is identified by its name + location,
    /// so the same restaurant name can exist in two different cities.
    /// </summary>
    [Table("Restaurants")]
    public class Restaurant
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [NotNull, MaxLength(50), Indexed]
        public string Location { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
