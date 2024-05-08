using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace BookingApp.Service
{
    public class AccommodationService
    {

        private IAccommodationRepository _accommodationRepository;

        private ILocationRepository _locationRepository;
        public AccommodationService(IAccommodationRepository accommodationRepository, ILocationRepository locationRepository)
        {
            _accommodationRepository = accommodationRepository;
            _locationRepository = locationRepository;
        }

        public List<Accommodation> GetAllByOwnerId(int ownerId)
        {
            return _accommodationRepository.GetAllByOwnerId(ownerId);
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

        public List<Accommodation> GetAll()
        {
            return _accommodationRepository.GetAll();
        }

        public List<Accommodation> SearchAccommodation(string name, string location, string type, int numGuests,
            int minDays)
        {
            return _accommodationRepository.SearchAccommodation(name, location, type, numGuests, minDays);
        }
    }
}
