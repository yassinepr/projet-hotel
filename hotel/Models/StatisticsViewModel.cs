using System.Collections.Generic;

namespace hotel.Models
{
    public class StatisticsViewModel
    {
        public int TotalReservations { get; set; }
        public int TotalClients { get; set; }
        public int TotalRooms { get; set; }

        public List<string> Months { get; set; }
    }
}
