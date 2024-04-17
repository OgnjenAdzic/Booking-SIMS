using BookingApp.Doamin.Repository;
using BookingApp.Model;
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
            Location location = accommodation.location;
            location = _locationRepository.Save(location);

            if(accommodation.cancelationDays < 0)
            {
                accommodation.cancelationDays = 1;
            }

            accommodation.location = location;
            accommodation = _accommodationRepository.Save(accommodation);

            return accommodation;
            
        }
    }
}
