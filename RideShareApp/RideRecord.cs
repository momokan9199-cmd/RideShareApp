using SQLite;

namespace RideShareApp
{
    [Table("RideRecords")]
    public class RideRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Route { get; set; } = "";
        public string Time { get; set; } = "";
        public string Driver { get; set; } = "";
        public int Seats { get; set; }
        public bool IsJoined { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.Now;
    }
}