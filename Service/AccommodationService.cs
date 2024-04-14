using BookingApp.Domain.Model;
using BookingApp.Repository;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service
{
    public class AccommodationService
    {

        private AccommodationRepository _accommodationRepository;
        private List<Accommodation> _accommodations;

        private LocationRepository _locationRepository;
        public AccommodationService()
        {
            _accommodationRepository = new AccommodationRepository();
            _locationRepository = new LocationRepository();
        }


       


        public Accommodation Create(Accommodation accommodation)
        {
            Location location = accommodation.location;
            location = _locationRepository.Save(location);

            if (accommodation.cancelationDays < 0)
            {
                accommodation.cancelationDays = 1;
            }

            accommodation.location = location;
            accommodation = _accommodationRepository.Save(accommodation);

            return accommodation;

        }

        public List<Accommodation> SearchAccommodation(string name, string location, string type, int numGuests,
           int minDays)
        {
            return _accommodations.Where(a =>
                (string.IsNullOrEmpty(name) || a.name.ToLower().Contains(name.ToLower())) &&
                (string.IsNullOrEmpty(location) || a.location.ToString().ToLower().Contains(location.ToLower())) &&
                (string.IsNullOrEmpty(type) || a.type.ToString().ToLower() == type.ToLower()) &&
                (numGuests == 0 || a.maxGuests >= numGuests) &&
                (minDays == 0 || a.minReservationDays <= minDays)
            ).ToList();
        }

        
    }
}
