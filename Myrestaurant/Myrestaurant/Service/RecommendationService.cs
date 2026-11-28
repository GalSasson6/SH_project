using Myrestaurant.Model;

namespace Myrestaurant.Service
{
    /// <summary>
    /// The core algorithm of the app: picks the restaurants that best match
    /// what the user cares about right now.
    /// </summary>
    public class RecommendationService
    {
        public const int TopCount = 10;

        private readonly DatabaseService _database;

        public RecommendationService(DatabaseService database)
        {
            _database = database;
        }

        /// <summary>
        /// 1. Get every restaurant in the requested location with its average scores.
        /// 2. Give each one a personal score - a weighted average where the weights are
        ///    how important food / service / price are to the user (1-10):
        ///
        ///        score = (wFood*avgFood + wService*avgService + wPrice*avgPrice)
        ///                / (wFood + wService + wPrice)
        ///
        /// 3. Sort from best to worst (ties: more ratings first) and keep the top 10.
        /// </summary>
        public async Task<List<RestaurantResult>> GetTopRestaurantsAsync(SearchCriteria criteria)
        {
            var restaurants = await _database.GetRestaurantAveragesAsync(criteria.Location);

            double wFood = criteria.FoodImportance;
            double wService = criteria.ServiceImportance;
            double wPrice = criteria.PriceImportance;
            double totalWeight = wFood + wService + wPrice; // always >= 3, weights are 1-10

            foreach (var r in restaurants)
            {
                r.Score = (wFood * r.AvgFood + wService * r.AvgService + wPrice * r.AvgPrice)
                          / totalWeight;
            }

            var top = restaurants
                .OrderByDescending(r => r.Score)
                .ThenByDescending(r => r.RatingsCount)
                .Take(TopCount)
                .ToList();

            for (int i = 0; i < top.Count; i++)
                top[i].Rank = i + 1;

            return top;
        }
    }
}
