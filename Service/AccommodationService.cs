using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class AccommodationService
    {

        private AccommodationRepository _accommodationRepository;

        private LocationRepository _locationRepository;
        public AccommodationService() {
            _accommodationRepository = new AccommodationRepository();
            _locationRepository = new LocationRepository();
        }

        

        public Accommodation Create(Accommodation accommodation)
        {
            Location location = accommodation.Location;
            location = _locationRepository.Save(location);

            if(accommodation.CancelationDays < 0)
            {
                accommodation.CancelationDays = 1;
            }

            accommodation.Location = location;
            accommodation = _accommodationRepository.Save(accommodation);

            return accommodation;
            
        }
    }
}
