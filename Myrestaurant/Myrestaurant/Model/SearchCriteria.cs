namespace Myrestaurant.Model
{
    /// <summary>
    /// What the logged-in user is looking for: where, and how important (1-10)
    /// food, service and price are to them right now. Not stored in the database.
    /// </summary>
    public class SearchCriteria
    {
        public string Location { get; set; } = string.Empty;

        public int FoodImportance { get; set; } = 5;

        public int ServiceImportance { get; set; } = 5;

        public int PriceImportance { get; set; } = 5;
    }
}
