using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.WPF.DTO
{
    public class AccommodationMonthStatistics
    {
        public int Month { get; set; }
        public int NumberOfReservations { get; set; }
        public int NumberOfCanceledReservations { get; set; }
        public int NumberOfRescheduledReservations { get; set; }
        public int NumberOfRecomendationsOfRenovations { get; set; }

        public AccommodationMonthStatistics(int month)
        {
            Month = month;
            NumberOfReservations = 0;
            NumberOfCanceledReservations = 0;    
            NumberOfRescheduledReservations = 0;

        }

    }
}
