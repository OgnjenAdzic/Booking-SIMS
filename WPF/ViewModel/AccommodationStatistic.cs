using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.WPF.ViewModel
{
    public class AccommodationStatistic
    {
        public int Year { get; set; }
        public int NumberOfReservations { get; set; }
        public int NumberOfCanceledReservations { get; set; }
        public int NumberOfRescheduledReservations { get; set; }
        public int NumberOfRecomendationsOfRenovations { get; set; }

    }
}
