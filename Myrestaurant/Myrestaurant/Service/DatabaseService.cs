using Myrestaurant.Model;
using SQLite;

namespace Myrestaurant.Service
{
    /// <summary>
    /// The only class that talks to the SQLite database file.
    /// Creates the tables on first use and fills them with sample restaurants.
    /// </summary>
    public class DatabaseService
    {
        private const string DatabaseFileName = "myrestaurant.db3";

        private const SQLiteOpenFlags Flags =
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

        private SQLiteAsyncConnection? _connection;
        private readonly SemaphoreSlim _initLock = new(1, 1);

        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);

        /// <summary>Opens the connection and creates the tables (only once).</summary>
        private async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (_connection != null)
                return _connection;

            await _initLock.WaitAsync();
            try
            {
                if (_connection == null)
                {
                    var connection = new SQLiteAsyncConnection(DatabasePath, Flags);
                    await connection.CreateTableAsync<User>();
                    await connection.CreateTableAsync<Restaurant>();
                    await connection.CreateTableAsync<Rating>();
                    await SeedSampleDataAsync(connection);
                    _connection = connection;
                }
                return _connection;
            }
            finally
            {
                _initLock.Release();
            }
        }

        // ---------------- Users ----------------

        /// <summary>SELECT a user by username (case-insensitive). Returns null if not found.</summary>
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var db = await GetConnectionAsync();
            var users = await db.QueryAsync<User>(
                "SELECT * FROM Users WHERE lower(Username) = lower(?) LIMIT 1", username);
            return users.FirstOrDefault();
        }

        /// <summary>INSERT a new user.</summary>
        public async Task AddUserAsync(User user)
        {
            var db = await GetConnectionAsync();
            await db.InsertAsync(user);
        }

        // ---------------- Restaurants & ratings ----------------

        /// <summary>
        /// Finds a restaurant by name + location, or INSERTs it if it does not exist yet.
        /// </summary>
        public async Task<Restaurant> GetOrAddRestaurantAsync(string name, string location)
        {
            var db = await GetConnectionAsync();
            var existing = await db.QueryAsync<Restaurant>(
                "SELECT * FROM Restaurants WHERE lower(Name) = lower(?) AND lower(Location) = lower(?) LIMIT 1",
                name, location);

            if (existing.Count > 0)
                return existing[0];

            var restaurant = new Restaurant { Name = name, Location = location };
            await db.InsertAsync(restaurant); // sets restaurant.Id
            return restaurant;
        }

        /// <summary>INSERT a new rating.</summary>
        public async Task AddRatingAsync(Rating rating)
        {
            var db = await GetConnectionAsync();
            await db.InsertAsync(rating);
        }

        /// <summary>SELECT all ratings of one user (newest first), with the restaurant details.</summary>
        public async Task<List<RatingHistoryItem>> GetRatingsByUserAsync(int userId)
        {
            var db = await GetConnectionAsync();
            const string sql = @"
                SELECT t.Id         AS RatingId,
                       r.Name       AS RestaurantName,
                       r.Location   AS Location,
                       t.Food       AS Food,
                       t.Service    AS Service,
                       t.Price      AS Price,
                       t.CreatedAt  AS CreatedAt
                FROM Ratings t
                JOIN Restaurants r ON r.Id = t.RestaurantId
                WHERE t.UserId = ?
                ORDER BY t.CreatedAt DESC";

            return await db.QueryAsync<RatingHistoryItem>(sql, userId);
        }

        /// <summary>
        /// DELETE one rating. The UserId check makes sure a user can only delete their own ratings.
        /// Returns true if a row was deleted.
        /// </summary>
        public async Task<bool> DeleteRatingAsync(int ratingId, int userId)
        {
            var db = await GetConnectionAsync();
            int rows = await db.ExecuteAsync(
                "DELETE FROM Ratings WHERE Id = ? AND UserId = ?", ratingId, userId);
            return rows > 0;
        }

        /// <summary>
        /// Returns every rated restaurant whose location contains <paramref name="location"/>,
        /// with the average of each score (one row per restaurant).
        /// </summary>
        public async Task<List<RestaurantResult>> GetRestaurantAveragesAsync(string location)
        {
            var db = await GetConnectionAsync();
            const string sql = @"
                SELECT r.Id            AS Id,
                       r.Name          AS Name,
                       r.Location      AS Location,
                       AVG(t.Food)     AS AvgFood,
                       AVG(t.Service)  AS AvgService,
                       AVG(t.Price)    AS AvgPrice,
                       COUNT(t.Id)     AS RatingsCount
                FROM Restaurants r
                JOIN Ratings t ON t.RestaurantId = r.Id
                WHERE lower(r.Location) LIKE '%' || lower(?) || '%'
                GROUP BY r.Id, r.Name, r.Location";

            return await db.QueryAsync<RestaurantResult>(sql, location.Trim());
        }

        // ---------------- Sample data ----------------

        /// <summary>
        /// Adds sample restaurants and ratings the first time the app runs,
        /// so the "top 10" screen has something to show.
        /// </summary>
        private static async Task SeedSampleDataAsync(SQLiteAsyncConnection db)
        {
            if (await db.Table<Restaurant>().CountAsync() > 0)
                return;

            // name, location, typical food / service / price scores
            var samples = new (string Name, string Location, int Food, int Service, int Price)[]
            {
                ("הגריל של יוסי",   "תל אביב",  9, 7, 5),
                ("ביסטרו הים",       "תל אביב",  8, 9, 4),
                ("פיצה נונה",        "תל אביב",  7, 6, 9),
                ("סושי סאקורה",      "תל אביב",  9, 8, 3),
                ("שווארמה המלך",     "תל אביב",  8, 5, 10),
                ("קפה לימון",        "תל אביב",  6, 8, 7),
                ("טאקו לוקו",        "תל אביב",  7, 7, 8),
                ("המטבח של סבתא",    "ירושלים",  10, 8, 7),
                ("בורגר 10",         "ירושלים",  7, 6, 8),
                ("חומוס השוק",       "ירושלים",  9, 5, 10),
                ("גן הזיתים",        "ירושלים",  8, 9, 5),
                ("דגי המפרץ",        "חיפה",     9, 7, 6),
                ("פלאפל הכרמל",      "חיפה",     7, 6, 10),
                ("מסעדת הנמל",       "אילת",     8, 8, 4),
                ("Trattoria Sole",   "רומא",     10, 7, 6),
                ("Pasta Fresca",     "רומא",     8, 8, 8),
                ("Le Petit Coin",    "פריז",     9, 9, 3),
                ("Café Lumière",     "פריז",     7, 8, 6),
            };

            var random = new Random(42); // fixed seed = same sample data every time
            foreach (var s in samples)
            {
                var restaurant = new Restaurant { Name = s.Name, Location = s.Location };
                await db.InsertAsync(restaurant);

                int count = random.Next(2, 5);
                for (int i = 0; i < count; i++)
                {
                    await db.InsertAsync(new Rating
                    {
                        RestaurantId = restaurant.Id,
                        Food = Vary(s.Food, random),
                        Service = Vary(s.Service, random),
                        Price = Vary(s.Price, random),
                    });
                }
            }
        }

        /// <summary>Base score +/- 1, kept inside 1..10.</summary>
        private static int Vary(int baseScore, Random random) =>
            Math.Clamp(baseScore + random.Next(-1, 2), Rating.MinScore, Rating.MaxScore);
    }
}
