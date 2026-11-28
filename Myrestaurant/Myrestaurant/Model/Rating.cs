using SQLite;

namespace Myrestaurant.Model
{
    /// <summary>
    /// One rating of a restaurant (table: Ratings). Every score is between 1 and 10.
    /// For Price, 10 means "great value for money" and 1 means "very expensive".
    /// </summary>
    [Table("Ratings")]
    public class Rating
    {
        public const int MinScore = 1;
        public const int MaxScore = 10;

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed, NotNull]
        public int RestaurantId { get; set; }

        /// <summary>The user who rated, or null when a guest added the rating.</summary>
        public int? UserId { get; set; }

        public int Food { get; set; }

        public int Service { get; set; }

        public int Price { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
