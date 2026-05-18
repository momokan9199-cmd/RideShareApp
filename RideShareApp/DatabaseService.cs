using SQLite;

namespace RideShareApp
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "rideshares.db");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<RideRecord>().Wait();
        }

        public Task<List<RideRecord>> GetMyRidesAsync()
        {
            return _database.Table<RideRecord>().ToListAsync();
        }

        public Task<List<RideRecord>> GetAllRidesAsync()
        {
            return _database.Table<RideRecord>().ToListAsync();
        }

        public Task<int> AddRideAsync(RideRecord ride)
        {
            return _database.InsertAsync(ride);
        }

        public Task<int> DeleteRideAsync(RideRecord ride)
        {
            return _database.DeleteAsync(ride);
        }
    }
}