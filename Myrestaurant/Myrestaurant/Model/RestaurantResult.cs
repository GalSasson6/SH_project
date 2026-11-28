namespace Myrestaurant.Model
{
    /// <summary>
    /// One row of the "top 10" list: a restaurant with its average scores
    /// and the personal match score calculated for the current search.
    /// The first six properties are filled straight from the SQL query.
    /// </summary>
    public class RestaurantResult
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public double AvgFood { get; set; }

        public double AvgService { get; set; }

        public double AvgPrice { get; set; }

        public int RatingsCount { get; set; }

        /// <summary>Weighted score (1-10) for the current user's preferences.</summary>
        public double Score { get; set; }

        /// <summary>Position in the list (1 = best match).</summary>
        public int Rank { get; set; }

        public string ScoreText => Score.ToString("0.0");

        public string DetailsText =>
            $"אוכל {AvgFood:0.0} · שירות {AvgService:0.0} · מחיר {AvgPrice:0.0}";

        public string RatingsCountText =>
            RatingsCount == 1 ? "דירוג אחד" : $"{RatingsCount} דירוגים";
    }
}
